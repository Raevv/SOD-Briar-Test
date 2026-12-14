// Briar's VFX (docs/VFX_GUIDE.md, docs/vfx): bundle assets/briar_vfx.bundle, built by tools/build-vfx.ps1 from the sheets.
//
// Generic API, to wire any new effect (spell, frenzy...):
//   - Play(effect, pos, rot, parent)        local, on this machine only (call it from code that runs everywhere,
//                                           e.g. an AbilityInstance's OnCreate, or a ClientRpc of the game);
//   - AddNetworkedEffect(slot, effect, ...)  puts the effect INSIDE an effect object of a game prefab (startEffect,
//                                           endEffect, fxHitMain...): when the server plays that slot, every client
//                                           plays it too (DewEffect, by path in the prefab);
//   - StripVisuals(slot)                     turns off the cloned skill's own visuals (keeps sound, shake, network path);
//   - Effects / Attach(effect)               what the bundle contains (manifest written by the generator).
// Console: briar_fx_list, briar_fx_play <effect>, briar_fx (the 3 attack FX), briar_fx_shader.
//
// Auto-attacks (validated 2026-12-13): one FX per attack animation (BriarAnimations): trail on Briar + impact on the target.
// - UV scrolling (LoL particleUVScrollRate) is done on a copy of each particle mesh (FxUvScroll), because the
//   particle shaders ignore _BaseMap_ST; settings come from briar_vfx_uv.txt in the bundle.
// - Shader: the bundle's materials use URP Particles/Unlit. If the game does not draw them, briar_fx_shader
//   switches them to the game's own copy, Dew/Dew Particles Unlit (same properties and keywords).
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

namespace BriarMod
{
    internal static class BriarVfx
    {
        public const string BundleFile = "assets/briar_vfx.bundle";
        public const string GameShaderName = "Dew/Dew Particles Unlit";

        // FX per attack animation (keep in sync with docs/vfx/README.md)
        public static readonly (string anim, string trail, string impact)[] AttackFx =
        {
            ("Attack1_AB", "Briar_Base_BA_Swipe_01", "Briar_Base_Basic_Attack_Hit_01"),
            ("Attack2_AB", "Briar_Base_BA_Swipe_02", "Briar_Base_Basic_Attack_Hit_01"),
            ("Crit", "Briar_Base_BA_Swipe_Crit_01", "Briar_Base_Crit_Attack_Hit_01"),
        };

        // W Blood Frenzy: FX per frenzied attack animation (BriarAnimations: Attack1/2/3_Frenzy in turn, crit = Crit_Frenzy).
        public static readonly (string anim, string trail, string impact)[] FrenzyFx =
        {
            ("Attack1_Frenzy", "Briar_Base_BA_Frenzy_Trail_01", "Briar_Base_BA_Frenzy_Tar_01"),
            ("Attack2_Frenzy", "Briar_Base_BA_Frenzy_Trail_02", "Briar_Base_BA_Frenzy_Tar_02"),
            ("Attack3_Frenzy", "Briar_Base_BA_Frenzy_Trail_03", "Briar_Base_BA_Frenzy_Tar_03"),
            ("Crit_Frenzy", "Briar_Base_BA_Frenzy_Trail_Crit_01", "Briar_Base_BA_Frenzy_Tar_Crit_01"),
        };
        public static int FrenzyIndex(string clip) => System.Array.FindIndex(FrenzyFx, f => f.anim == clip);

        private static AssetBundle _bundle;
        private static readonly Dictionary<string, GameObject> Prefabs = new Dictionary<string, GameObject>();
        private static readonly Dictionary<string, UvData> Uv = new Dictionary<string, UvData>(); // "prefab/emitter"
        private static readonly Dictionary<Material, Shader> BundleShaders = new Dictionary<Material, Shader>();
        public static bool UsingGameShader { get; private set; }

        // From briar_vfx_manifest.txt: effect -> (attach "caster"/"target"/..., animations of the mod).
        public static readonly Dictionary<string, (string attach, string[] anims)> Effects = new Dictionary<string, (string, string[])>();
        public static string Attach(string effect) => Effects.TryGetValue(effect, out var e) ? e.attach : "caster";

        public class UvData
        {
            public Vector2 offset, scale;
            public bool flipV;
            public float lifetime;
            public float[] times;
            public Vector2[] rates;

            public Vector2 Rate(float t)
            {
                if (times.Length == 0) return Vector2.zero;
                if (t <= times[0]) return rates[0];
                for (int i = 1; i < times.Length; i++)
                    if (t <= times[i]) return Vector2.Lerp(rates[i - 1], rates[i], (t - times[i - 1]) / Mathf.Max(times[i] - times[i - 1], 1e-5f));
                return rates[rates.Length - 1];
            }
        }

        public static bool Load(string modPath)
        {
            if (_bundle != null) return true;
            string path = Path.Combine(modPath, BundleFile);
            if (!File.Exists(path)) { BriarLog.Warn("No VFX bundle at " + path); return false; }
            foreach (AssetBundle loaded in AssetBundle.GetAllLoadedAssetBundles().ToList())
                if (loaded != null && loaded.GetAllAssetNames().Any(n => n.EndsWith("briar_vfx_uv.txt")))
                {
                    BriarLog.Info("Unloading a previous copy of the VFX bundle (mod reload)");
                    loaded.Unload(true);
                }
            _bundle = AssetBundle.LoadFromFile(path);
            if (_bundle == null) { BriarLog.Error("AssetBundle.LoadFromFile failed: " + path); return false; }

            foreach (GameObject go in _bundle.LoadAllAssets<GameObject>()) Prefabs[go.name] = go;
            TextAsset uv = _bundle.LoadAsset<TextAsset>("briar_vfx_uv");
            if (uv != null) ParseUv(uv.text);
            TextAsset manifest = _bundle.LoadAsset<TextAsset>("briar_vfx_manifest");
            if (manifest != null)
                foreach (string line in manifest.text.Split('\n'))
                {
                    string[] p = line.Trim().Split('|');
                    if (p.Length >= 2) Effects[p[0]] = (p[1], p.Length > 2 ? p[2].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries) : new string[0]);
                }
            foreach (Material m in Prefabs.Values.SelectMany(p => p.GetComponentsInChildren<Renderer>(true)).Select(r => r.sharedMaterial).Where(m => m != null).Distinct())
                BundleShaders[m] = m.shader;

            Shader s = BundleShaders.Values.FirstOrDefault();
            BriarLog.Info($"VFX bundle loaded: {Prefabs.Count} prefabs ({string.Join(", ", Prefabs.Keys)}), {Uv.Count} UV-scroll emitters, " +
                          $"{BundleShaders.Count} materials, shader '{(s != null ? s.name : "null")}' supported={(s != null && s.isSupported)}");
            return true;
        }

        public static void Unload()
        {
            if (UsingGameShader) SetGameShader(false);
            BundleShaders.Clear();
            Prefabs.Clear();
            Uv.Clear();
            Effects.Clear();
            if (_bundle != null) _bundle.Unload(true);
            _bundle = null;
        }

        public static UvData GetUv(string key) => key != null && Uv.TryGetValue(key, out UvData d) ? d : null;

        private static void ParseUv(string text)
        {
            foreach (string line in text.Split('\n'))
            {
                string[] p = line.Trim().Split('|');
                if (p.Length < 7) continue;
                float[] Pair(string s) => s.Split(' ').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                var keys = p[6].Split(';').Where(k => k.Contains("=")).Select(k => k.Split('=')).ToArray();
                var d = new UvData
                {
                    offset = new Vector2(Pair(p[2])[0], Pair(p[2])[1]),
                    scale = new Vector2(Pair(p[3])[0], Pair(p[3])[1]),
                    flipV = p[4] == "1",
                    lifetime = float.Parse(p[5], CultureInfo.InvariantCulture),
                    times = keys.Select(k => float.Parse(k[0], CultureInfo.InvariantCulture)).ToArray(),
                    rates = keys.Select(k => { float[] v = Pair(k[1]); return new Vector2(v[0], v[1]); }).ToArray(),
                };
                Uv[p[0] + "/" + p[1]] = d;
            }
        }

        // Switches every VFX material between the bundle's shader (URP Particles/Unlit) and the game's copy.
        public static void SetGameShader(bool on)
        {
            Shader game = on ? Resources.FindObjectsOfTypeAll<Shader>().FirstOrDefault(x => x.name == GameShaderName) ?? Shader.Find(GameShaderName) : null;
            if (on && game == null) { BriarLog.Warn($"Shader '{GameShaderName}' not found (not loaded yet? try in a run)"); return; }
            foreach (var kv in BundleShaders)
            {
                int queue = kv.Key.renderQueue;
                kv.Key.shader = on ? game : kv.Value;
                kv.Key.renderQueue = queue;
            }
            UsingGameShader = on;
            BriarLog.Info($"VFX shader -> {(on ? GameShaderName : "bundle (URP Particles/Unlit)")}, supported={(on ? game.isSupported : BundleShaders.Values.First().isSupported)}");
        }

        // Plays one attack FX around 'hero': trail on Briar, impact 1.2 m in front at chest height (test only, local).
        public static void PlayAttackFx(Hero hero, int index)
        {
            var fx = AttackFx[index];
            Transform t = hero.transform;
            GameObject trail = Spawn(fx.trail, t.position, t.rotation, t);
            Vector3 hit = t.position + t.forward * 1.2f + Vector3.up * 0.9f;
            GameObject impact = Spawn(fx.impact, hit, Quaternion.LookRotation(-t.forward), null);
            BriarLog.Info($"FX {fx.anim}: trail={(trail != null)}, impact={(impact != null)}, hero at {t.position}, facing {t.forward}");
        }

        // Plays an effect locally (this machine only). Destroyed when its longest particle is over (at least 2.5 s).
        public static GameObject Play(string name, Vector3 pos, Quaternion rot, Transform parent)
        {
            if (!Prefabs.TryGetValue(name, out GameObject prefab)) { BriarLog.Warn("VFX prefab not found: " + name); return null; }
            GameObject go = Object.Instantiate(prefab, pos, rot, parent);
            go.name = name;
            foreach (ParticleSystem ps in go.GetComponentsInChildren<ParticleSystem>(true))
                if (Uv.TryGetValue(name + "/" + ps.name, out UvData d)) ps.gameObject.AddComponent<FxUvScroll>().key = name + "/" + ps.name;
            float life = 0f;
            foreach (ParticleSystem ps in go.GetComponentsInChildren<ParticleSystem>(true))
            {
                var main = ps.main;
                life = Mathf.Max(life, main.startDelay.constantMax + main.duration + main.startLifetime.constantMax);
                ps.Play(false);
            }
            Object.Destroy(go, Mathf.Max(2.5f, life + 0.5f));
            return go;
        }

        private static GameObject Spawn(string name, Vector3 pos, Quaternion rot, Transform parent) => Play(name, pos, rot, parent);

        // Plays an effect on the local hero, placed like its sheet says (test: console briar_fx_play <effect>):
        // "caster" = on the hero; "target" = on a target 1.2 m in front, chest height, facing the hero.
        public static void PlayOnHero(Hero hero, string effect)
        {
            Transform t = hero.transform;
            if (Attach(effect) == "target")
                Play(effect, t.position + t.forward * 1.2f + Vector3.up * 0.9f, Quaternion.LookRotation(-t.forward), null);
            else
                Play(effect, t.position, t.rotation, t);
            BriarLog.Info($"FX {effect} played ({Attach(effect)}), hero at {t.position}");
        }

        // Puts an effect INSIDE an effect object ('slot') of a game prefab (startEffect, endEffect, fxHitMain...),
        // at registration time. When the server plays the slot (FxPlayNetworked), every client plays it: networked
        // for free. attachToEntity: add FxAttachToEntity (Center) so DewEffect moves it onto the entity it is
        // played on (needed for impacts; the cloned skill's own attach components may sit on stripped children).
        public static GameObject AddNetworkedEffect(GameObject slot, string effect, bool attachToEntity)
        {
            if (slot == null) return null;
            if (!Prefabs.TryGetValue(effect, out GameObject prefab)) { BriarLog.Warn($"VFX: {effect} missing in the bundle"); return null; }
            GameObject child = Object.Instantiate(prefab, slot.transform, false);
            child.name = effect; // the name is also the UV-scroll key (FxUvScroll)
            child.transform.localPosition = Vector3.zero;
            child.transform.localRotation = Quaternion.identity;
            foreach (ParticleSystem ps in child.GetComponentsInChildren<ParticleSystem>(true))
            {
                // Only DewEffect may start it. With playOnAwake it also fired by itself each time the game
                // object was activated (in-game test 2026-12-13: impact in double, on Briar).
                var main = ps.main;
                main.playOnAwake = false;
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                if (Uv.ContainsKey(effect + "/" + ps.name)) ps.gameObject.AddComponent<FxUvScroll>().key = effect + "/" + ps.name;
            }
            if (attachToEntity && slot.GetComponent<FxAttachToEntity>() == null)
            {
                var attach = child.AddComponent<FxAttachToEntity>();
                attach.position = FxAttachToEntity.PositionType.Center;
                attach.rotation = FxAttachToEntity.RotationType.DoNothing;
            }
            return child;
        }

        // ---------------------------------------------------------------- wiring into Briar's attack (registration time)
        // The attack instances are runtime clones of Vesper's (BriarRegistry). Their effect objects stay (sounds,
        // FxAttachToEntity, camera shake, network path), but Vesper's visuals are switched off:
        //  - startEffect / startEffectNoStop / endEffect: Vesper's swing; Briar's trail is played by PlayTrail instead,
        //    because it depends on the animation (Attack1_AB / Attack2_AB / crit);
        //  - fxHitMain / fxHitSub: impact on the target, played by the server for everyone (DewEffect, by path in the
        //    prefab): our impact prefab is added inside them, so it is networked like Vesper's.
        public static void ReplaceAttackVisuals(MeleeAttackInstance inst, string impactPrefab)
        {
            if (inst == null) return;
            if (!Prefabs.TryGetValue(impactPrefab, out GameObject prefab)) { BriarLog.Warn($"VFX: {impactPrefab} missing, {inst.name} keeps Vesper's visuals"); return; }
            var stripped = new List<string>();
            foreach (GameObject fx in new[] { inst.startEffect, inst.startEffectNoStop, inst.endEffect, inst.fxHitMain, inst.fxHitSub }.Where(g => g != null).Distinct())
                stripped.Add(fx.name + ":" + StripVisuals(fx));
            foreach (GameObject hit in new[] { inst.fxHitMain, inst.fxHitSub }.Where(g => g != null).Distinct())
            {
                // The game moves an effect onto its target through IAttachableToEntity components (FxAttachToEntity).
                // Vesper's are on the visual children we switched off, not on 'Hit' itself: without our own, the
                // impact stayed where the attack instance is, i.e. on Briar (in-game test 2026-12-13).
                var existing = hit.GetComponentsInChildren<FxAttachToEntity>(true);
                BriarLog.Info($"VFX: {inst.name}/{hit.name} attach components: " +
                              (existing.Length == 0 ? "none" : string.Join(", ", existing.Select(a => $"{a.name}({a.position}, {a.rotation})"))));
                AddNetworkedEffect(hit, impactPrefab, attachToEntity: true);
            }
            BriarLog.Info($"VFX: {inst.name}: Vesper's visuals off ({string.Join(", ", stripped)}), impact {impactPrefab} in " +
                          $"{(inst.fxHitMain != null ? inst.fxHitMain.name : "-")}/{(inst.fxHitSub != null ? inst.fxHitSub.name : "-")}");
        }

        // Turns off particles, renderers and lights of one of Vesper's effect objects; keeps everything else (sound, shake...).
        public static string StripVisuals(GameObject fx)
        {
            int ps = 0, r = 0, l = 0;
            foreach (ParticleSystem p in fx.GetComponentsInChildren<ParticleSystem>(true))
            {
                var em = p.emission; em.enabled = false;
                ps++;
            }
            foreach (Renderer rd in fx.GetComponentsInChildren<Renderer>(true)) { rd.enabled = false; r++; }
            foreach (Light li in fx.GetComponentsInChildren<Light>(true)) { li.enabled = false; l++; }
            return $"{ps} ps/{r} renderers/{l} lights";
        }

        // ---------------------------------------------------------------- trail at each attack (every machine)
        // Last ability clip played by each Briar animator (recorded by the patch below, on every machine).
        private static readonly Dictionary<EntityAnimation, string> LastClip = new Dictionary<EntityAnimation, string>();
        public static void RecordClip(EntityAnimation anim, string clip) { if (anim != null) LastClip[anim] = clip; }
        public static string LastClipOf(Entity e) => e != null && e.Animation != null && LastClip.TryGetValue(e.Animation, out string c) ? c : null;

        // ---------------------------------------------------------------- frenzied impacts (registration time)
        // One extra hit slot per frenzy impact, next to fxHitMain in the attack prefab: a copy of it (Vesper's sound and
        // shake kept, our normal impact removed) holding the frenzy impact. The server plays the slot that matches the
        // animation (Ai_Briar_Attack.OnHit): networked by the game like fxHitMain (DewEffect finds it by its path).
        public static void AddFrenzyHitSlots(MeleeAttackInstance inst)
        {
            if (inst == null || inst.fxHitMain == null) return;
            foreach (var fx in FrenzyFx)
            {
                GameObject slot = Object.Instantiate(inst.fxHitMain, inst.fxHitMain.transform.parent, false);
                slot.name = "Hit_" + fx.impact;
                // our normal impact is a direct child (AddNetworkedEffect); destroying it also destroys its own children,
                // so only direct children are visited (a deep list kept destroyed objects: registration failed, 2026-12-13)
                for (int c = slot.transform.childCount - 1; c >= 0; c--)
                {
                    Transform child = slot.transform.GetChild(c);
                    if (child.name.StartsWith("Briar_Base_")) Object.DestroyImmediate(child.gameObject);
                }
                AddNetworkedEffect(slot, fx.impact, attachToEntity: true);
            }
            BriarLog.Info($"VFX: {inst.name}: {FrenzyFx.Length} frenzy hit slots added");
        }

        // The frenzy hit slot of 'inst' for the animation 'clip' (null: not a frenzy animation, or slot missing).
        public static GameObject FrenzyHitSlot(MeleeAttackInstance inst, string clip)
        {
            int i = FrenzyIndex(clip);
            if (i < 0 || inst == null || inst.fxHitMain == null) return null;
            Transform t = inst.fxHitMain.transform.parent.Find("Hit_" + FrenzyFx[i].impact);
            return t != null ? t.gameObject : null;
        }

        // Trail for the animation just played; with no target, also the impact 1.2 m in front at chest height
        // (with a target, the server plays the impact on it through fxHitMain/fxHitSub).
        public static void PlayAttack(Entity caster, Entity target, Quaternion attackRotation, bool crit)
        {
            if (caster == null || Prefabs.Count == 0) return;
            string clip = caster.Animation != null && LastClip.TryGetValue(caster.Animation, out string c) ? c : null;
            int index = crit ? 2 : clip == "Attack2_AB" ? 1 : 0;
            var fx = AttackFx[index];
            int fi = FrenzyIndex(clip); // W Blood Frenzy: the frenzied animations have their own trail and impact
            if (fi >= 0) { fx = FrenzyFx[fi]; BriarWVfx.PlayDaggers(caster); }
            Transform t = caster.transform;
            GameObject trailGo = Spawn(fx.trail, t.position, t.rotation, t);
            // frenzied attacks are sped up (W attack speed): the trail follows, delays included (in-game test 2026-12-13:
            // trails started late and ended after the animation)
            float speed = fi >= 0 ? SetSpeed(trailGo, caster) : 1f;
            if (target == null)
            {
                Vector3 fwd = attackRotation * Vector3.forward;
                fwd.y = 0;
                if (fwd.sqrMagnitude < 0.01f) fwd = t.forward;
                fwd.Normalize();
                Spawn(fx.impact, t.position + fwd * 1.2f + Vector3.up * 0.9f, Quaternion.LookRotation(-fwd), null);
            }
            if (fi >= 0 ? _frenzyLogs++ < 8 : _trailLogs++ < 6) BriarLog.Info($"VFX attack {fx.anim}: trail {fx.trail}, impact {(target == null ? "in front (no target)" : "on target")} (last clip {clip ?? "?"}, crit={crit}, speed x{speed:0.00})");
        }
        private static int _trailLogs, _frenzyLogs;

        // Plays a whole effect at the caster's attack speed (Status is synced: same speed on every machine).
        public static float SetSpeed(GameObject go, Entity caster)
        {
            float k = caster != null && caster.Status != null ? Mathf.Clamp(caster.Status.attackSpeedMultiplier, 1f, 4f) : 1f;
            if (go != null)
                foreach (ParticleSystem ps in go.GetComponentsInChildren<ParticleSystem>(true)) { var main = ps.main; main.simulationSpeed = k; }
            return k;
        }

        // Plays the 3 attack FX one after the other.
        public static IEnumerator PlayAll(Hero hero)
        {
            for (int i = 0; i < AttackFx.Length; i++)
            {
                if (hero == null) yield break;
                PlayAttackFx(hero, i);
                yield return new WaitForSeconds(1.5f);
            }
        }
    }

    // Effect that vanishes at once when the game stops it (DewEffect.Stop calls every IEffectComponent), instead of
    // letting its live particles finish (the R missile's gem lives 10 s): it leaves its moving parent where it is,
    // shrinks to zero over `duration`, then clears its particles and goes back under its parent (or is destroyed
    // with nothing left to go back to). Particles use Hierarchy scaling (generator), so the transform scale shrinks them.
    internal class FxShrinkOnStop : MonoBehaviour, IEffectComponent
    {
        public float duration = 0.2f;
        private Vector3 _scale = Vector3.one;
        private Transform _parent;
        private Vector3 _localPos;
        private Quaternion _localRot;
        private float _t = -1f;

        public bool isPlaying => _t >= 0f;

        public void Play()
        {
            if (_t >= 0f) Restore();
        }

        public void Stop()
        {
            if (_t >= 0f || !isActiveAndEnabled) return;
            _scale = transform.localScale;
            _parent = transform.parent;
            _localPos = transform.localPosition;
            _localRot = transform.localRotation;
            transform.SetParent(null, true); // stays at the hit point; survives the projectile
            _t = 0f;
        }

        private void Update()
        {
            if (_t < 0f) return;
            _t += Time.deltaTime;
            float k = Mathf.Clamp01(_t / Mathf.Max(0.01f, duration));
            transform.localScale = _scale * (1f - k * k); // ease-in: slow start, then gone
            if (k < 1f) return;
            foreach (ParticleSystem ps in GetComponentsInChildren<ParticleSystem>(true)) ps.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            Restore();
        }

        private void Restore()
        {
            _t = -1f;
            if (_parent == null) { Object.Destroy(gameObject); return; }
            transform.SetParent(_parent, false);
            transform.localPosition = _localPos;
            transform.localRotation = _localRot;
            transform.localScale = _scale;
        }
    }

    // Runtime twin of the Unity project's BriarFxUvScroll: scrolls the UVs of a per-instance copy of the particle mesh.
    internal class FxUvScroll : MonoBehaviour
    {
        public string key;           // "prefab/emitter" in BriarVfx.Uv (a string survives Instantiate, used by the game's FX pool)
        private BriarVfx.UvData data;
        private ParticleSystem _ps;
        private ParticleSystemRenderer _renderer;
        private Mesh _copy;
        private Vector2[] _baseUv, _uv;

        private void Start()
        {
            _ps = GetComponent<ParticleSystem>();
            _renderer = GetComponent<ParticleSystemRenderer>();
            data = BriarVfx.GetUv(key);
            if (data == null) // fallback from the names: .../Briar_Base_<effect>/<emitter> (names survive any copy)
                for (Transform p = transform.parent; p != null && data == null; p = p.parent)
                    if (p.name.StartsWith("Briar_Base_")) data = BriarVfx.GetUv(p.name.Replace("(Clone)", "").Trim() + "/" + name);
            if (_renderer == null || _renderer.mesh == null || data == null) { enabled = false; return; }
            _copy = Instantiate(_renderer.mesh);
            _baseUv = _copy.uv;
            _uv = new Vector2[_baseUv.Length];
            _renderer.mesh = _copy;
        }

        private void LateUpdate()
        {
            float age = _ps.time;
            Vector2 off = data.offset;
            const int steps = 32;
            float dt = age / steps;
            for (int i = 0; i < steps; i++)
                off += data.Rate(Mathf.Clamp01((i + 0.5f) * dt / Mathf.Max(data.lifetime, 1e-4f))) * dt;
            float sy = data.flipV ? -data.scale.y : data.scale.y;
            // LoL UV space (v down); the .scb meshes store v' = 1 - v
            for (int i = 0; i < _uv.Length; i++)
                _uv[i] = new Vector2(_baseUv[i].x * data.scale.x + off.x, 1f - ((1f - _baseUv[i].y) * sy + off.y));
            _copy.uv = _uv;
        }

        private void OnDestroy()
        {
            if (_copy != null) Destroy(_copy);
        }
    }
}

namespace BriarMod
{
    // Records which clip Briar's animator plays (every machine runs this RPC), so PlayTrail picks the matching trail.
    [HarmonyLib.HarmonyPatch(typeof(EntityAnimation), "UserCode_RpcPlayAbilityAnimation__DewAnimationClip__Int32__Single")]
    internal static class Patch_EntityAnimation_RecordAbilityClip
    {
        private static void Postfix(EntityAnimation __instance, DewAnimationClip clip, int index)
        {
            if (clip == null || !BriarAnimations.IsBriarAnimator(__instance)) return;
            DewAnimationClip resolved = BriarAnimations.ConvertedFor(__instance, clip); // the frenzy variant really played (Convert(clip) alone = normal clip, in-game test 2026-12-13)
            if (resolved?.entries == null || resolved.entries.Length == 0) return;
            DewAnimationEntry e = resolved.entries[Mathf.Clamp(index, 0, resolved.entries.Length - 1)];
            if (e?.rawClip == null) return;
            BriarVfx.RecordClip(__instance, e.rawClip.name);
            BriarRFx.OnAbilityClip(__instance, e.rawClip.name); // R Certain Death: effects tied to its clips (every machine)
            BriarSfx.OnAbilityClip(__instance, e.rawClip.name); // attack whoosh (every machine)
        }
    }
}
