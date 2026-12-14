using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace BriarMod
{
    // Ability animations on Briar's own rig.
    //
    // Abilities play a DewAnimationClip (Dew.Core/DewAnimationClip.cs: entries of {rawClip, trimRange, duration,
    // timeCurve}) sent by RPC; every machine resolves it in EntityAnimation.ResolveAbilityClip before playing.
    // The game's clips are humanoid (made for Vesper's rig) and do nothing on Briar's generic rig, so for Briar's
    // model we return a copy with Briar's clips, keeping the original timing (duration/curve) so the animation
    // still matches the cast. Runs locally on each client: nothing extra goes over the network.
    internal static class BriarAnimations
    {
        private static readonly Dictionary<(DewAnimationClip, int, int), DewAnimationClip> _converted = new Dictionary<(DewAnimationClip, int, int), DewAnimationClip>();
        // W Blood Frenzy (BriarW): frenzied attacks = these 3 clips in turn (strike + recovery joined at build time),
        // crit = Crit_Frenzy, Snack Attack = Spell2_Attack. Mode from St_Briar_W.currentConfigIndex (synced).
        private static readonly string[] FrenzyAttackClips = { "Attack1_Frenzy", "Attack2_Frenzy", "Attack3_Frenzy" };
        private static readonly Dictionary<EntityAnimation, int> _frenzyCounter = new Dictionary<EntityAnimation, int>();
        // Last conversion per animator (with its frenzy mode and variant), so the VFX know the clip really played.
        private static readonly Dictionary<EntityAnimation, (DewAnimationClip src, DewAnimationClip dst)> _last = new Dictionary<EntityAnimation, (DewAnimationClip, DewAnimationClip)>();
        public static DewAnimationClip ConvertedFor(EntityAnimation anim, DewAnimationClip src) =>
            anim != null && _last.TryGetValue(anim, out var l) && l.dst != null ? l.dst : Convert(src); // same RPC call, just converted (the game may swap src first)
        // LoL attack = A (strike) + B (recovery), joined at build time (BriarBuild.Concat).
        private static readonly string[] AttackClips = { "Attack1_AB", "Attack2_AB", "Attack3_AB" };

        // Clips played over a fixed duration (seconds) instead of the game animation's duration.
        // Q: Chomp's animation lasts 0.5s (Spell1_mid + Spell1_Exit = 1.23s would play at x2.5);
        //    0.75s chosen in game (x1.64 compared to LoL).
        private static readonly Dictionary<string, float> FixedDuration = new Dictionary<string, float> { { "Spell1_MidExit", 0.75f } };
        // E Chilling Scream: release clips at their own length (scream or blast + back to idle, LoL speed).
        private static readonly HashSet<string> NaturalDuration = new HashSet<string> { "Spell3_ScreamToIdle", "Spell3_BlastToIdle" };

        public static bool IsBriarAnimator(EntityAnimation anim) =>
            anim != null && anim.animator != null && anim.animator.gameObject.name == BriarModel.BriarAsset;

        public static bool IsAttackClip(DewAnimationClip src)
        {
            string n = src != null ? src.name.ToLowerInvariant() : "";
            return n.Contains("atk") || n.Contains("attack") || n.Contains("mace") || n.Contains("crit");
        }

        // mode: 0 = normal, 1 = frenzy, 2 = Snack Attack (attack clips only); variant = which frenzy attack (0-2).
        public static DewAnimationClip Convert(DewAnimationClip src, EntityAnimation anim = null)
        {
            if (src == null || src.entries == null || src.entries.Length == 0) return src;
            int mode = 0, variant = 0;
            if (anim != null && IsAttackClip(src)) mode = BriarW.AnimModeOf(anim.GetComponent<Entity>()); // W frenzy, Snack, or R Hematomania
            if (mode == 1)
            {
                _frenzyCounter.TryGetValue(anim, out int c);
                variant = c % FrenzyAttackClips.Length;
                _frenzyCounter[anim] = c + 1;
            }
            if (_converted.TryGetValue((src, mode, variant), out DewAnimationClip done) && done != null) { if (anim != null) _last[anim] = (src, done); return done; }

            DewAnimationClip dst = ScriptableObject.CreateInstance<DewAnimationClip>();
            dst.name = src.name + " (Briar)";
            dst.onlyUpperBody = false; // upper-body masks are humanoid; Briar's rig is generic
            dst.overrideWalk = src.overrideWalk == DewAnimationClip.OverrideWalkBehavior.UpperBody ? DewAnimationClip.OverrideWalkBehavior.Full : src.overrideWalk;
            dst.overrideWalkNormalizedDuration = src.overrideWalkNormalizedDuration;
            dst.hideWeaponOnHeroes = src.hideWeaponOnHeroes;
            dst.entries = new DewAnimationEntry[src.entries.Length];
            List<string> picked = new List<string>();
            for (int i = 0; i < src.entries.Length; i++)
            {
                DewAnimationEntry e = src.entries[i];
                AnimationClip clip = Pick(src.name, i, mode, variant);
                picked.Add(clip != null ? clip.name : "null");
                dst.entries[i] = new DewAnimationEntry
                {
                    rawClip = clip != null ? clip : e?.rawClip,
                    trimRange = clip != null ? new Vector2(0f, clip.length) : (e?.trimRange ?? Vector2.zero),
                    // Most clips keep the game's timing (synced with the cast); some have their own duration.
                    duration = clip != null && FixedDuration.TryGetValue(clip.name, out float d) ? d
                             : clip != null && NaturalDuration.Contains(clip.name) ? clip.length
                             : clip != null && clip.name == "Spell3_Windup" ? Mathf.Max(0.1f, BriarE.S.chargeTime) // E charge = charge time
                             : (e?.duration ?? 1f),
                    timeCurve = e != null ? e.timeCurve : default
                };
            }
            _converted[(src, mode, variant)] = dst;
            if (anim != null) _last[anim] = (src, dst);
            BriarLog.Info($"Ability animation '{src.name}'{(mode == 0 ? "" : mode == 1 ? " [frenzy " + variant + "]" : " [snack]")} ({src.entries.Length} entries, {src.entries[0]?.duration:0.00}s) -> Briar: {string.Join(", ", picked)} (played over {dst.entries[0].duration:0.00}s)");
            return dst;
        }

        // Which of Briar's clips for a game animation, from its name. Logged once per animation: refine from the log.
        private static AnimationClip Pick(string source, int entryIndex, int mode = 0, int variant = 0)
        {
            string n = source.ToLowerInvariant();
            string name;
            // R Certain Death: our own clips (BriarRegistry.CreateR), named after Briar's LoL clips.
            if (n.StartsWith("briar_r_"))
            {
                AnimationClip rc = BriarModel.Clip(RClip(n));
                if (rc != null) return rc;
            }
            if (mode == 2) return BriarModel.Clip("Spell2_Attack") ?? BriarModel.Clip("Attack1_AB");
            if (mode == 1)
            {
                // Vesper crit = start (windup) + end (swing): the joined Crit_Frenzy on the swing, normal windup before.
                if (n.Contains("crit")) return BriarModel.Clip(n.Contains("end") ? "Crit_Frenzy" : "Crit_A");
                return BriarModel.Clip(FrenzyAttackClips[(variant + entryIndex) % FrenzyAttackClips.Length]) ?? BriarModel.Clip("Attack1_AB");
            }
            // Vesper's crit = "...CritSwingStart" (windup, 0.5s) then "...CritSwingEnd" (swing, 1.2s).
            // E Chilling Scream: our own clips (BriarRegistry.CreateE), checked first.
            if (n == "briar_e_charge") return BriarModel.Clip("Spell3_Windup");
            if (n == "briar_e_releasemax") return BriarModel.Clip("Spell3_BlastToIdle") ?? BriarModel.Clip("Spell3_blast");
            if (n == "briar_e_release") return BriarModel.Clip("Spell3_ScreamToIdle") ?? BriarModel.Clip("spell3_scream");
            if (n.Contains("crit")) name = n.Contains("end") ? "Crit_B" : "Crit_A";
            else if (n.Contains("chomp") || n.Contains("briar_q")) name = "Spell1_MidExit";              // Q Head Rush: leap + landing
            else if (n.Contains("atk") || n.Contains("attack") || n.Contains("mace")) name = AttackClips[entryIndex % AttackClips.Length];
            else if (n.Contains("dash") || n.Contains("dodge") || n.Contains("step") || n.Contains("flash") || n.Contains("sprint") || n.Contains("charge") || n.Contains("waltz")) name = "Run_Fast";
            else if (n.Contains("_r_") || n.Contains("ult")) name = "spell4_cast_in";
            else name = "Spell2";
            return BriarModel.Clip(name) ?? BriarModel.Clip(name.Replace("_AB", "_A")) ?? BriarModel.Clip(name.Replace("_MidExit", "_mid")) ?? BriarModel.Clip("Attack1_A");
        }

        // R: windup (cast time), kick (+ follow-through), transformation, dash, landing.
        private static string RClip(string n) =>
            n == "briar_r_castin" ? "spell4_cast_in" : n == "briar_r_kick" ? "Spell4_Cast_torun0" : n == "briar_r_transform" ? "Spell4_Transform"
            : n == "briar_r_dash" ? "spell4_dash_enter" : n == "briar_r_land" ? "spell4_dash_exit" : "spell4_cast_in";

        public static void Clear()
        {
            foreach (DewAnimationClip c in _converted.Values) if (c != null) Object.Destroy(c);
            _converted.Clear();
            _frenzyCounter.Clear();
            _last.Clear();
        }
    }

    [HarmonyPatch(typeof(EntityAnimation), "ResolveAbilityClip")]
    internal static class Patch_EntityAnimation_ResolveAbilityClip
    {
        private static void Postfix(EntityAnimation __instance, ref DewAnimationClip __result)
        {
            long t = BriarPerf.Begin();
            if (__result != null && BriarAnimations.IsBriarAnimator(__instance)) __result = BriarAnimations.Convert(__result, __instance);
            BriarPerf.End(BriarPerf.ResolveClip, t);
        }
    }
}
