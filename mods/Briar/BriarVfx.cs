// Briar's VFX (docs/vfx): bundle assets/briar_vfx.bundle, built by tools/build-vfx.ps1 from the validated sheets.
// Step 8 of the VFX session: test only (console command briar_fx), not yet wired to the attacks.
//
// - One FX per attack animation of the mod (BriarAnimations): trail on Briar + impact on the target.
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

        private static AssetBundle _bundle;
        private static readonly Dictionary<string, GameObject> Prefabs = new Dictionary<string, GameObject>();
        private static readonly Dictionary<string, UvData> Uv = new Dictionary<string, UvData>(); // "prefab/emitter"
        private static readonly Dictionary<Material, Shader> BundleShaders = new Dictionary<Material, Shader>();
        public static bool UsingGameShader { get; private set; }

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
            if (_bundle != null) _bundle.Unload(true);
            _bundle = null;
        }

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

        private static GameObject Spawn(string name, Vector3 pos, Quaternion rot, Transform parent)
        {
            if (!Prefabs.TryGetValue(name, out GameObject prefab)) { BriarLog.Warn("VFX prefab not found: " + name); return null; }
            GameObject go = Object.Instantiate(prefab, pos, rot, parent);
            go.name = name;
            foreach (ParticleSystem ps in go.GetComponentsInChildren<ParticleSystem>(true))
                if (Uv.TryGetValue(name + "/" + ps.name, out UvData d)) ps.gameObject.AddComponent<FxUvScroll>().data = d;
            foreach (ParticleSystem ps in go.GetComponentsInChildren<ParticleSystem>(true)) ps.Play(false);
            Object.Destroy(go, 2.5f);
            return go;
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

    // Runtime twin of the Unity project's BriarFxUvScroll: scrolls the UVs of a per-instance copy of the particle mesh.
    internal class FxUvScroll : MonoBehaviour
    {
        public BriarVfx.UvData data;
        private ParticleSystem _ps;
        private ParticleSystemRenderer _renderer;
        private Mesh _copy;
        private Vector2[] _baseUv, _uv;

        private void Start()
        {
            _ps = GetComponent<ParticleSystem>();
            _renderer = GetComponent<ParticleSystemRenderer>();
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
