// Briar's sounds (docs/SFX_GUIDE.md, docs/sfx/): bundle assets/briar_sfx.bundle, built by tools/build-sfx.ps1 from
// docs/sfx/briar_sfx_clips.txt. Clips are named <group>_varN: one group = one Wwise random container (a variant
// is picked at random each time, by the game's DewAudioClip).
//
// How the game plays sounds: a DewAudioSource (IEffectComponent) inside an effect object; when the effect plays,
// the game's DewAudioManager plays it on a pooled Unity AudioSource, routed to the mixer group of its type
// (GameSelf / GameOtherPlayers / GameOthers...), which follows the "sound effects" volume of the options; 3D
// placement and distance roll-off are set by the game (AudioManager.SetupAudioSource).
//
// Auto-attacks (normal + crit, not frenzy):
//  - OnCast (whoosh, start of the swing): played locally on every machine when the attack animation starts
//    (RpcPlayAbilityAnimation runs everywhere, see BriarVfx's RecordAbilityClip patch): everyone hears it.
//  - OnHit (impact, 5 layers played together): DewAudioSources added inside fxHitMain of the attack prefabs;
//    the server plays fxHitMain on the target and the game replays it on every client (networked for free).
//  - Vesper's own attack sounds (inherited from the cloned prefabs) are switched off. The frenzy hit slots are
//    copied from fxHitMain BEFORE this (BriarVfx.AddFrenzyHitSlots), so frenzied hits keep Vesper's for now.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace BriarMod
{
    internal static class BriarSfx
    {
        public const string BundleFile = "assets/briar_sfx.bundle";

        // Groups (see docs/sfx/briar_sfx_clips.txt) and their volume (DewAudioClip.volume; the game's default is 0.45).
        public const string AttackCast = "attack_cast_whoosh";
        public static readonly string[] AttackHitLayers = { "attack_hit_layerA", "attack_hit_layerB", "attack_hit_layerC", "attack_hit_layerD", "attack_hit_layerE" };
        private static readonly Dictionary<string, float> DefaultVolume = new Dictionary<string, float>
        {
            { AttackCast, 0.45f },
            { "attack_hit_layerA", 0.3f }, { "attack_hit_layerB", 0.3f }, { "attack_hit_layerC", 0.3f },
            { "attack_hit_layerD", 0.3f }, { "attack_hit_layerE", 0.3f },
        };

        public static readonly Dictionary<string, AudioClip> Clips = new Dictionary<string, AudioClip>();
        public static readonly Dictionary<string, DewAudioClip> Groups = new Dictionary<string, DewAudioClip>();
        private static AssetBundle _bundle;

        public static bool Load(string modPath)
        {
            if (_bundle != null) return true;
            string path = Path.Combine(modPath, BundleFile);
            if (!File.Exists(path)) { BriarLog.Warn("No SFX bundle at " + path + " (tools/build-sfx.ps1): Briar keeps Vesper's sounds"); return false; }
            foreach (AssetBundle loaded in AssetBundle.GetAllLoadedAssetBundles().ToList())
                if (loaded != null && loaded.name == "briar_sfx") { BriarLog.Info("Unloading a previous copy of the SFX bundle (mod reload)"); loaded.Unload(true); }
            _bundle = AssetBundle.LoadFromFile(path);
            if (_bundle == null) { BriarLog.Error("AssetBundle.LoadFromFile failed: " + path); return false; }
            foreach (AudioClip c in _bundle.LoadAllAssets<AudioClip>()) Clips[c.name] = c;
            foreach (var g in Clips.Values.GroupBy(c => GroupOf(c.name)))
            {
                var dc = ScriptableObject.CreateInstance<DewAudioClip>();
                dc.name = "Briar_" + g.Key;
                dc.clips = g.OrderBy(c => c.name).ToArray();
                dc.volume = DefaultVolume.TryGetValue(g.Key, out float v) ? v : 0.45f;
                dc.pitch = 1f;
                dc.randomizePitch = false;
                Groups[g.Key] = dc;
            }
            BriarLog.Info($"SFX bundle loaded: {Clips.Count} clips in {Groups.Count} groups ({string.Join(", ", Groups.Select(g => $"{g.Key} x{g.Value.clips.Length}"))})");
            return true;
        }

        public static void Unload()
        {
            foreach (DewAudioClip dc in Groups.Values) if (dc != null) Object.Destroy(dc);
            Groups.Clear();
            Clips.Clear();
            if (_bundle != null) _bundle.Unload(true);
            _bundle = null;
        }

        // "attack_hit_layerA_var3" -> "attack_hit_layerA"
        public static string GroupOf(string clip)
        {
            int i = clip.LastIndexOf("_var");
            return i > 0 ? clip.Substring(0, i) : clip;
        }

        // ---------------------------------------------------------------- registration time (attack prefabs)
        // Switches off Vesper's sounds in the attack's effect objects and puts Briar's impact layers in fxHitMain.
        // Call after BriarVfx.ReplaceAttackVisuals and AddFrenzyHitSlots.
        public static void WireAttack(MeleeAttackInstance inst)
        {
            if (inst == null || Groups.Count == 0) return;
            var muted = new List<string>();
            foreach (GameObject fx in new[] { inst.startEffect, inst.startEffectNoStop, inst.endEffect, inst.fxHitMain, inst.fxHitSub }.Where(g => g != null).Distinct())
                foreach (DewAudioSource s in fx.GetComponentsInChildren<DewAudioSource>(true))
                {
                    if (s.name.StartsWith("Briar_Sfx_")) continue;
                    s.enabled = false; // DewAudioSource.Play does nothing while disabled
                    muted.Add($"{fx.name}/{s.name}({(s.clip != null ? s.clip.name : s.rawClip != null ? s.rawClip.name : "-")})");
                }
            int added = 0;
            if (inst.fxHitMain != null)
            {
                // under our impact VFX (moved onto the target by its FxAttachToEntity), else in the slot itself
                Transform parent = inst.fxHitMain.transform.Cast<Transform>().FirstOrDefault(t => t.name.StartsWith("Briar_Base_")) ?? inst.fxHitMain.transform;
                foreach (string layer in AttackHitLayers)
                    if (AddSound(parent.gameObject, layer) != null) added++;
            }
            BriarLog.Info($"SFX: {inst.name}: Vesper's sounds off [{string.Join(", ", muted)}], {added} impact layers in {(inst.fxHitMain != null ? inst.fxHitMain.name : "-")}");
        }

        // Adds a DewAudioSource playing 'group' inside an effect object: played (networked) whenever the game plays it.
        public static DewAudioSource AddSound(GameObject parent, string group)
        {
            if (parent == null || !Groups.TryGetValue(group, out DewAudioClip dc)) { BriarLog.Warn("SFX group missing: " + group); return null; }
            var go = new GameObject("Briar_Sfx_" + group);
            go.transform.SetParent(parent.transform, false);
            go.SetActive(false); // configured before OnEnable
            var src = go.AddComponent<DewAudioSource>();
            src.clip = dc;
            src.space = AudioSpaceType.Normal;      // 3D, like the game's combat sounds
            src.rolloff = DewAudioRollOffType.Default;
            src.type = AudioType.GameOthers;        // set again by the game from the effect's owner (SetOwnerContext)
            src.playOnEnable = false;
            src.fadeOutTime = 0.1f;
            go.SetActive(true);
            return src;
        }

        // ---------------------------------------------------------------- local playback (every machine)
        // Plays 'group' (random variant) or one exact clip on 'entity'; the voice follows the entity.
        public static void PlayOn(Entity entity, string groupOrClip, float delay = 0f)
        {
            if (entity == null) return;
            DewAudioClip dc = Groups.TryGetValue(groupOrClip, out DewAudioClip g) ? g : null;
            AudioClip raw = dc == null && Clips.TryGetValue(groupOrClip, out AudioClip c) ? c : null;
            if (dc == null && raw == null) { BriarLog.Warn("SFX not found: " + groupOrClip); return; }
            var go = new GameObject("Briar_Sfx_" + groupOrClip);
            go.transform.SetParent(entity.transform, false);
            go.transform.localPosition = Vector3.up;
            go.SetActive(false);
            var src = go.AddComponent<DewAudioSource>();
            src.clip = dc;
            src.rawClip = raw;
            src.space = AudioSpaceType.Normal;
            src.rolloff = DewAudioRollOffType.Default;
            src.delay = delay;
            src.volumeMultiplier = raw != null && Groups.TryGetValue(GroupOf(raw.name), out DewAudioClip rg) ? rg.volume : 1f; // raw clips skip DewAudioClip.volume
            src.SetOwnerContext(ContextOf(entity));
            go.SetActive(true);
            src.Play();
            float len = dc != null ? dc.clips.Max(x => x != null ? x.length : 0f) : raw.length;
            Object.Destroy(go, delay + len + 0.5f); // destroying the source releases its voice
        }

        // Same rule as DewEffect.ApplyOwnerContextAndPlay: decides the mixer group (self / other players / others).
        private static EffectOwnerContext ContextOf(Entity e)
        {
            if (e.IsAnyBoss()) return EffectOwnerContext.Boss;
            CameraManager cam = ManagerBase<CameraManager>.softInstance;
            Entity focused = cam != null ? cam.focusedEntity : null;
            DewPlayer me = focused != null ? focused.owner : DewPlayer.local;
            DewPlayer owner = e.owner;
            if (owner == me) return EffectOwnerContext.Self;
            return owner != null && owner.isHumanPlayer ? EffectOwnerContext.OtherPlayers : EffectOwnerContext.Others;
        }

        // Called on every machine when Briar's animator starts an ability clip (BriarVfx's RecordAbilityClip patch).
        // LoL's OnCast = start of the attack: normal attacks (Attack*_AB) and the crit's windup (Crit_A).
        public static void OnAbilityClip(EntityAnimation anim, string clip)
        {
            if (anim == null || clip == null || Groups.Count == 0) return;
            if (BriarRFx.OnAbilityClipSound(anim, clip)) return; // R Certain Death clips
            if (clip == BriarQFx.Clip) // Q Head Rush: LoL's BriarQ_OnCast at the start of the leap
            {
                PlayOn(anim.entity, BriarQFx.CastSound);
                if (_castLogs++ < 8) BriarLog.Info($"SFX {BriarQFx.CastSound} on {clip}");
                return;
            }
            bool normal = clip.StartsWith("Attack") && !clip.Contains("Frenzy");
            if (!normal && clip != "Crit_A") return;
            if (BriarW.IsFrenzied(anim.entity)) return; // W Blood Frenzy: its own sounds later (the frenzied crit reuses Crit_A)
            PlayOn(anim.entity, AttackCast);
            if (_castLogs++ < 4) BriarLog.Info($"SFX {AttackCast} on {clip}");
        }
        private static int _castLogs;

        // Sounds played with an effect sent by the host to everyone (BriarWVfx.Play runs on the host and on every client).
        // W Blood Frenzy cast: the little leap only (with no enemy in range after it, the frenzy does not start).
        public static readonly Dictionary<string, string[]> FxSounds = new Dictionary<string, string[]>
        {
            { BriarWVfx.Cast, new[] { "w_cast_jump" } },
            { BriarQFx.ChestTar, new[] { BriarQFx.ImpactSound } }, // Q impact (LoL: sound of Briar_Base_Q_Tar)
            // R Certain Death (docs/sfx/briar_sound_map.md): missile hit on the prey, explosion at the arrival.
            { BriarRFx.MissileTar, new[] { "r_hit_other", "r_victim" } },
            { BriarRFx.Tar, new[] { "r_onhit" } },
            // E Chilling Scream (docs/sfx/briar_sound_map.md). "_*" = "_self" for your own Briar, "_other" for another player's.
            { BriarEFx.ChargeUp, new[] { "e_cast", "e_charge" } },                          // start of the charge (OnCast + charge sound of E_Charge_Up)
            { BriarEFx.Missile, new[] { "e_scream", "e_scream_small_*", "e_launch" } },      // release, partial charge
            { BriarEFx.MissileMax, new[] { "e_scream", "e_scream_large_*", "e_launch_max" } }, // release, full charge
            { BriarEFx.HitTar, new[] { "e_hit" } },
            { BriarEFx.HitTar + BriarEFx.MaxTag, new[] { "e_hit_max" } },
            { BriarEFx.Wall, new[] { "e_wall" } },                                           // knocked into a wall
        };

        // W Blood Frenzy: when Briar turns frenzied (synced W state, seen by BriarW.ClientTick on every machine):
        // LoL's OnCast + chains breaking (FrenzyBuff_OnBuffCast) together; when it ends: FrenzyStateBuff_OnBuffDeactivate.
        public static readonly string[] FrenzyStart = { "w_cast", "w_frenzy_chains" };
        public static readonly string[] FrenzyEnd = { "w_frenzy_end" };

        // R Hematomania (isR): its own buff sounds (BriarRFx.FrenzyStart/End) instead of Blood Frenzy's.
        public static void OnFrenzyChange(Hero hero, bool frenzied, bool isR = false)
        {
            if (hero == null || Groups.Count == 0) return;
            string[] groups = isR ? (frenzied ? BriarRFx.FrenzyStart : BriarRFx.FrenzyEnd) : frenzied ? FrenzyStart : FrenzyEnd;
            foreach (string g in groups) PlayOn(hero, g);
            if (_fxLogs++ < 12) BriarLog.Info($"SFX {string.Join(" + ", groups)} (frenzy {(frenzied ? "start" : "end")})");
        }

        public static void OnFx(string effect, Entity parent)
        {
            if (parent == null || Groups.Count == 0 || !FxSounds.TryGetValue(effect, out string[] groups)) return;
            bool self = ContextOf(parent) == EffectOwnerContext.Self;
            foreach (string g in groups) PlayOn(parent, g.EndsWith("_*") ? g.Substring(0, g.Length - 1) + (self ? "self" : "other") : g);
            if (_fxLogs++ < 16) BriarLog.Info($"SFX {string.Join(" + ", groups)} with {effect}");
        }
        private static int _fxLogs;

        // ---------------------------------------------------------------- console tests
        // A full attack (whoosh, then the 5 impact layers 0.25 s later), 3 times: the variants change each time.
        public static IEnumerator TestAttack(Hero hero)
        {
            for (int i = 0; i < 3 && hero != null; i++)
            {
                PlayOn(hero, AttackCast);
                foreach (string l in AttackHitLayers) PlayOn(hero, l, 0.25f);
                BriarLog.Info($"briar_sfx_test: attack {i + 1}/3");
                yield return new WaitForSeconds(1.5f);
            }
        }

        // Every clip of the bundle, one by one (name in the log).
        public static IEnumerator PlayEach(Hero hero)
        {
            foreach (string name in Clips.Keys.OrderBy(n => n).ToList())
            {
                if (hero == null) yield break;
                PlayOn(hero, name);
                BriarLog.Info("briar_sfx_each: " + name);
                yield return new WaitForSeconds(1.2f);
            }
        }

        public static void SetVolume(string group, float volume)
        {
            var hit = Groups.Where(g => g.Key == group || (group == "attack_hit" && g.Key.StartsWith("attack_hit_"))).ToList();
            if (hit.Count == 0) { BriarLog.Warn($"briar_sfx_volume: unknown group {group} (groups: {string.Join(", ", Groups.Keys)}, or attack_hit)"); return; }
            foreach (var g in hit) g.Value.volume = volume; // shared by every source: applies at once, until the mod reloads
            BriarLog.Info($"briar_sfx_volume: {string.Join(", ", hit.Select(g => g.Key))} = {volume:0.00}");
        }
    }
}

namespace BriarMod
{
    // The game's hit/heal feedback sounds (FeedbackManager: dealDmg, dealDmgCrit, healNormal... played for the local
    // player's own damage and heals, from lambdas subscribed in Start) fired at every bleed tick of the passive and
    // drowned the other sounds (in-game test 2026-12-13). Bleed ticks are dealt and healed by St_Briar_P
    // (BriarPassive.Tick), so they are recognised here on every machine and get no feedback sound.
    [HarmonyLib.HarmonyPatch]
    internal static class Patch_FeedbackManager_SkipBleedTicks
    {
        private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            var types = new List<System.Type> { typeof(FeedbackManager) };
            types.AddRange(typeof(FeedbackManager).GetNestedTypes(HarmonyLib.AccessTools.all));
            foreach (System.Type t in types)
                foreach (System.Reflection.MethodInfo m in HarmonyLib.AccessTools.GetDeclaredMethods(t))
                {
                    var ps = m.GetParameters();
                    if (m.Name.Contains("<Start>") && ps.Length == 1 && (ps[0].ParameterType == typeof(EventInfoDamage) || ps[0].ParameterType == typeof(EventInfoHeal)))
                        yield return m;
                }
        }

        private static bool Prefix(object[] __args)
        {
            Actor actor = __args.Length == 0 ? null : __args[0] is EventInfoDamage d ? d.actor : __args[0] is EventInfoHeal h ? h.actor : null;
            return !(actor is St_Briar_P);
        }
    }
}
