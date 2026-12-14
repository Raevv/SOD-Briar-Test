// VFX and SFX of the Q Head Rush (docs/vfx: Briar_Base_Q_*, docs/sfx/briar_sound_map.md), seen and heard by every player.
//  - Cast (server, Ai_Briar_Q.OnCreate): Q_Tell on the target (centre, follows it), sent by the host to every client
//    (BriarWVfx.Broadcast / BriarFxMessage).
//  - Cast sound q_cast: when Briar's animator starts the Q clip (Spell1_MidExit), on every machine (BriarSfx.OnAbilityClip).
//  - Impact (server, Ai_Briar_Q.OnFinish): Q_Tar on the ground under the target + Q_Chest_Tar on its centre; the impact
//    sound q_impact goes with Q_Chest_Tar (BriarSfx.FxSounds), on every machine.
// Chomp's own effects (the cloned memory) are switched off at registration (StripChompFx).
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BriarMod
{
    internal static class BriarQFx
    {
        public const string Tell = "Briar_Base_Q_Tell";
        public const string Tar = "Briar_Base_Q_Tar";
        public const string ChestTar = "Briar_Base_Q_Chest_Tar";
        public const string CastSound = "q_cast", ImpactSound = "q_impact";
        public const string Clip = "Spell1_MidExit";

        // Server: start of the leap.
        public static void OnCast(Entity caster, Entity target)
        {
            if (caster == null || target == null) return;
            BriarWVfx.Broadcast(Tell, BriarWVfx.Center(target), BriarWVfx.Facing(target.position, caster.position), target);
        }

        // Server: Briar lands on the target.
        public static void OnImpact(Entity caster, Entity target)
        {
            if (caster == null || target == null) return;
            Quaternion rot = BriarWVfx.Facing(target.position, caster.position);
            BriarWVfx.Broadcast(Tar, target.position, rot, null);
            BriarWVfx.Broadcast(ChestTar, BriarWVfx.Center(target), rot, target);
        }

        // Registration: Chomp's visuals off and its sounds muted (all its effect objects), so only Briar's FX remain.
        public static void StripChompFx(Ai_Briar_Q ai, SkillTrigger st)
        {
            var objs = new List<GameObject> { ai.startEffect, ai.startEffectNoStop, ai.endEffect, ai.chompHitEffect, ai.chompCasterEffect, st.startEffect, st.endEffect };
            objs.AddRange(st.configs.Select(c => c.effectOnCast));
            var done = new List<string>();
            foreach (GameObject fx in objs.Where(g => g != null).Distinct())
            {
                int muted = 0;
                foreach (DewAudioSource s in fx.GetComponentsInChildren<DewAudioSource>(true)) { s.enabled = false; muted++; }
                done.Add($"{fx.name}({BriarVfx.StripVisuals(fx)}, {muted} sounds)");
            }
            BriarLog.Info($"Q FX: Chomp's effects off: {(done.Count == 0 ? "none" : string.Join(", ", done))}");
        }

        // Console test (local only): cast sound + Q_Tell on a point 2.5 m in front of the hero, impact 0.35 s later.
        public static IEnumerator Test(Hero hero)
        {
            Transform t = hero.transform;
            Vector3 ground = t.position + t.forward * 2.5f;
            Quaternion rot = Quaternion.LookRotation(-t.forward);
            BriarSfx.PlayOn(hero, CastSound);
            BriarVfx.Play(Tell, ground + Vector3.up * 0.9f, rot, null);
            BriarLog.Info($"Q FX test: {CastSound} + {Tell} at {ground}");
            yield return new WaitForSeconds(0.35f);
            BriarVfx.Play(Tar, ground, rot, null);
            BriarVfx.Play(ChestTar, ground + Vector3.up * 0.9f, rot, null);
            BriarSfx.PlayOn(hero, ImpactSound);
            BriarLog.Info($"Q FX test: {Tar} + {ChestTar} + {ImpactSound}");
        }
    }
}
