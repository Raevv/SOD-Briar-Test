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
        private static readonly Dictionary<DewAnimationClip, DewAnimationClip> _converted = new Dictionary<DewAnimationClip, DewAnimationClip>();
        // LoL attack = A (strike) + B (recovery), joined at build time (BriarBuild.Concat).
        private static readonly string[] AttackClips = { "Attack1_AB", "Attack2_AB", "Attack3_AB" };

        // Clips played over a fixed duration (seconds) instead of the game animation's duration.
        // Q: Chomp's animation lasts 0.5s (Spell1_mid + Spell1_Exit = 1.23s would play at x2.5);
        //    0.75s chosen in game (x1.64 compared to LoL).
        private static readonly Dictionary<string, float> FixedDuration = new Dictionary<string, float> { { "Spell1_MidExit", 0.75f } };

        public static bool IsBriarAnimator(EntityAnimation anim) =>
            anim != null && anim.animator != null && anim.animator.gameObject.name == BriarModel.BriarAsset;

        public static DewAnimationClip Convert(DewAnimationClip src)
        {
            if (src == null || src.entries == null || src.entries.Length == 0) return src;
            if (_converted.TryGetValue(src, out DewAnimationClip done) && done != null) return done;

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
                AnimationClip clip = Pick(src.name, i);
                picked.Add(clip != null ? clip.name : "null");
                dst.entries[i] = new DewAnimationEntry
                {
                    rawClip = clip != null ? clip : e?.rawClip,
                    trimRange = clip != null ? new Vector2(0f, clip.length) : (e?.trimRange ?? Vector2.zero),
                    // Most clips keep the game's timing (synced with the cast); some have their own duration.
                    duration = clip != null && FixedDuration.TryGetValue(clip.name, out float d) ? d : (e?.duration ?? 1f),
                    timeCurve = e != null ? e.timeCurve : default
                };
            }
            _converted[src] = dst;
            BriarLog.Info($"Ability animation '{src.name}' ({src.entries.Length} entries, {src.entries[0]?.duration:0.00}s) -> Briar: {string.Join(", ", picked)} (played over {dst.entries[0].duration:0.00}s)");
            return dst;
        }

        // Which of Briar's clips for a game animation, from its name. Logged once per animation: refine from the log.
        private static AnimationClip Pick(string source, int entryIndex)
        {
            string n = source.ToLowerInvariant();
            string name;
            // Vesper's crit = "...CritSwingStart" (windup, 0.5s) then "...CritSwingEnd" (swing, 1.2s).
            if (n.Contains("crit")) name = n.Contains("end") ? "Crit_B" : "Crit_A";
            else if (n.Contains("chomp") || n.Contains("briar_q")) name = "Spell1_MidExit";              // Q Head Rush: leap + landing
            else if (n.Contains("atk") || n.Contains("attack") || n.Contains("mace")) name = AttackClips[entryIndex % AttackClips.Length];
            else if (n.Contains("dash") || n.Contains("dodge") || n.Contains("step") || n.Contains("flash") || n.Contains("sprint") || n.Contains("charge") || n.Contains("waltz")) name = "Run_Fast";
            else if (n.Contains("_r_") || n.Contains("ult")) name = "spell4_cast_in";
            else name = "Spell2";
            return BriarModel.Clip(name) ?? BriarModel.Clip(name.Replace("_AB", "_A")) ?? BriarModel.Clip(name.Replace("_MidExit", "_mid")) ?? BriarModel.Clip("Attack1_A");
        }

        public static void Clear()
        {
            foreach (DewAnimationClip c in _converted.Values) if (c != null) Object.Destroy(c);
            _converted.Clear();
        }
    }

    [HarmonyPatch(typeof(EntityAnimation), "ResolveAbilityClip")]
    internal static class Patch_EntityAnimation_ResolveAbilityClip
    {
        private static void Postfix(EntityAnimation __instance, ref DewAnimationClip __result)
        {
            if (__result != null && BriarAnimations.IsBriarAnimator(__instance)) __result = BriarAnimations.Convert(__result);
        }
    }
}
