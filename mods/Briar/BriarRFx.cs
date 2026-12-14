// VFX and SFX of the R Certain Death (docs/vfx: Briar_Base_R_*, docs/sfx/briar_sound_map.md), seen and heard by every player.
//  - Tied to Briar's R clips (BriarVfx's RecordAbilityClip patch, every machine, so no network code):
//      spell4_cast_in (cast time)  : sound r_cast
//      Spell4_Cast_torun0 (kick)   : R_cas, R_Cas_GemShine, R_Cas_Mis + r_missile_cast, r_missile_launch, r_warning (2 layers)
//      Spell4_Transform            : R_Cas_Ignition, R_Cas_Jets, R_EyeGlow + r_cast2 (2 layers)
//      spell4_dash_enter (dash)    : R_Cas_BackJets_BlastOff, R_BackJets, R_BackJets_ChildParticle + r_oml2
//  - Missile flight: R_Mis inside the missile's effectOnFly slot (BriarRegistry.CreateR, played by the game everywhere).
//  - Server events, host -> clients (BriarWVfx.Broadcast): missile hit (R_Mis_Tar, R_warning, R_Global_Warning on the prey,
//    sounds r_hit_other + r_victim through BriarSfx.FxSounds), missile expired (R_Mis_Expire), arrival (R_AoE on the
//    ground, R_tar on the prey + r_onhit).
//  - Mark: R_Berserk_Target replayed on the prey as long as Se_Briar_R_Mark exists (replicated status effect).
//  - Hematomania start/end: r_buff_rampup / r_buff_end (BriarW.ClientTick -> BriarSfx.OnFrenzyChange).
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BriarMod
{
    internal static class BriarRFx
    {
        public const string Cas = "Briar_Base_R_cas", GemShine = "Briar_Base_R_Cas_GemShine", CasMis = "Briar_Base_R_Cas_Mis";
        public const string Missile = "Briar_Base_R_Mis", MissileTar = "Briar_Base_R_Mis_Tar", MissileExpire = "Briar_Base_R_Mis_Expire";
        public const string Warning = "Briar_Base_R_warning", GlobalWarning = "Briar_Base_R_Global_Warning";
        public const string Ignition = "Briar_Base_R_Cas_Ignition", Jets = "Briar_Base_R_Cas_Jets", EyeGlow = "Briar_Base_R_EyeGlow";
        public const string BlastOff = "Briar_Base_R_Cas_BackJets_BlastOff", BackJets = "Briar_Base_R_BackJets", BackJetsChild = "Briar_Base_R_BackJets_ChildParticle";
        public const string AoE = "Briar_Base_R_AoE", Tar = "Briar_Base_R_tar", Mark = "Briar_Base_R_Berserk_Target";

        public const string ClipCastIn = "spell4_cast_in", ClipKick = "Spell4_Cast_torun0", ClipTransform = "Spell4_Transform", ClipDash = "spell4_dash_enter";
        public static readonly string[] FrenzyStart = { "r_buff_rampup", "w_frenzy_chains" };
        public static readonly string[] FrenzyEnd = { "r_buff_end", "w_frenzy_end" };

        private static int _logs;

        // ---------------------------------------------------------------- clips (every machine)

        public static void OnAbilityClip(EntityAnimation anim, string clip)
        {
            if (anim == null || clip == null) return;
            Entity e = anim.entity;
            if (e == null) return;
            string[] fx = clip == ClipKick ? new[] { Cas, GemShine, CasMis }
                        : clip == ClipTransform ? new[] { Ignition, Jets, EyeGlow }
                        : clip == ClipDash ? new[] { BlastOff, BackJets, BackJetsChild } : null;
            if (clip == ClipDashExit) { StopDash(e); return; }
            if (fx == null) return;
            var played = new List<GameObject>();
            foreach (string f in fx)
            {
                try { GameObject go = BriarVfx.Play(f, e.position, e.transform.rotation, e.transform); if (go != null) played.Add(go); }
                catch (System.Exception ex) { BriarLog.Error("R FX " + f + " failed", ex); }
            }
            if (clip == ClipDash)
            {
                // The jets have LoL "lifetime -1" emitters (R_BackJets Wing_1/2: persistent, 1 h) and smoke emitting
                // for 50 s: LoL kills them when the dash ends. Here: on spell4_dash_exit, at the landing (R_AoE) or at the latest after MaxDashFx.
                StopDash(e);
                _dash[e] = played;
                e.StartCoroutine(StopDashLater(e, played));
            }
            if (_logs++ < 12) BriarLog.Info($"R FX on {clip}: {string.Join(", ", fx)}");
        }

        public const string ClipDashExit = "spell4_dash_exit";
        public const float MaxDashFx = 6f; // safety; normally stopped by spell4_dash_exit or the landing (R_AoE, BriarWVfx.Play)
        private static readonly Dictionary<Entity, List<GameObject>> _dash = new Dictionary<Entity, List<GameObject>>();

        private static IEnumerator StopDashLater(Entity e, List<GameObject> fx)
        {
            yield return new WaitForSeconds(MaxDashFx);
            if (e != null && _dash.TryGetValue(e, out List<GameObject> cur) && cur == fx) StopDash(e);
            else StopAll(fx);
        }

        private static void StopDash(Entity e)
        {
            if (e == null || !_dash.TryGetValue(e, out List<GameObject> fx)) return;
            _dash.Remove(e);
            StopAll(fx);
        }

        // Stops emitting, lets the short particles fade, then removes the effect (persistent particles included).
        private static void StopAll(List<GameObject> fx)
        {
            foreach (GameObject go in fx)
            {
                if (go == null) continue;
                foreach (ParticleSystem ps in go.GetComponentsInChildren<ParticleSystem>(true))
                    ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                go.transform.SetParent(null, true); // stays where the dash ended
                Object.Destroy(go, 0.6f);
            }
        }

        public static void Clear()
        {
            foreach (List<GameObject> fx in _dash.Values) StopAll(fx);
            _dash.Clear();
        }

        // Sounds of the R clips; true = the clip was one of the R's (BriarSfx.OnAbilityClip stops there).
        public static bool OnAbilityClipSound(EntityAnimation anim, string clip)
        {
            string[] groups = clip == ClipCastIn ? new[] { "r_cast" }
                            : clip == ClipKick ? new[] { "r_missile_cast", "r_missile_launch", "r_warning_a", "r_warning_b" }
                            : clip == ClipTransform ? new[] { "r_cast2_a", "r_cast2_b" }
                            : clip == ClipDash ? new[] { "r_oml2" }
                            : clip == "spell4_dash_exit" ? new string[0] : null;
            if (groups == null) return false;
            foreach (string g in groups) if (BriarSfx.Groups.ContainsKey(g)) BriarSfx.PlayOn(anim.entity, g);
            return true;
        }

        // ---------------------------------------------------------------- server events

        public static void OnMissileHit(Entity caster, Entity prey)
        {
            if (caster == null || prey == null) return;
            Quaternion rot = BriarWVfx.Facing(prey.position, caster.position);
            BriarWVfx.Broadcast(MissileTar, BriarWVfx.Center(prey), rot, prey); // + sounds r_hit_other, r_victim (FxSounds)
            BriarWVfx.Broadcast(Warning, prey.position, rot, prey);
            BriarWVfx.Broadcast(GlobalWarning, prey.position, rot, prey);
        }

        public static void OnMissileExpire(Entity caster, Vector3 pos, Quaternion rot)
        {
            BriarWVfx.Broadcast(MissileExpire, pos, rot, null);
        }

        public static void OnLand(Entity caster, Entity prey, Vector3 center)
        {
            if (caster == null) return;
            Quaternion rot = BriarWVfx.Facing(center, caster.position);
            BriarWVfx.Broadcast(AoE, center, rot, null);
            if (prey != null) BriarWVfx.Broadcast(Tar, BriarWVfx.Center(prey), rot, prey); // + sound r_onhit (FxSounds)
            else if (BriarSfx.Groups.ContainsKey("r_onhit")) BriarSfx.PlayOn(caster, "r_onhit");
        }

        // ---------------------------------------------------------------- mark (every machine, Se_Briar_R_Mark)

        // A holder on the prey that replays the mark effect until it is destroyed (with the status effect).
        public static GameObject PlayMark(Entity victim)
        {
            if (victim == null) return null;
            var holder = new GameObject("Briar_R_MarkLoop");
            holder.transform.SetParent(victim.transform, false);
            holder.AddComponent<RMarkLoop>().effect = Mark;
            return holder;
        }

        private class RMarkLoop : MonoBehaviour
        {
            public string effect;
            private float _next;

            private void Update()
            {
                if (Time.time < _next) return;
                GameObject go = null;
                try { go = BriarVfx.Play(effect, transform.position, transform.rotation, transform); }
                catch (System.Exception e) { BriarLog.Error("R mark FX failed", e); }
                float life = 2f;
                if (go != null)
                {
                    float l = go.GetComponentsInChildren<ParticleSystem>(true).Select(p => p.main.startDelay.constantMax + p.main.duration).DefaultIfEmpty(2f).Max();
                    life = Mathf.Clamp(l, 0.5f, 4f);
                }
                _next = Time.time + life;
            }
        }

        // ---------------------------------------------------------------- console test (local)
        public static IEnumerator Test(Hero hero)
        {
            Transform t = hero.transform;
            Vector3 prey = t.position + t.forward * 4f;
            Quaternion toBriar = Quaternion.LookRotation(-t.forward);
            foreach (string f in new[] { Cas, GemShine, CasMis }) BriarVfx.Play(f, t.position, t.rotation, t);
            BriarSfx.OnAbilityClip(hero.Animation, ClipKick);
            yield return new WaitForSeconds(0.6f);
            BriarVfx.Play(MissileTar, prey + Vector3.up * 0.9f, toBriar, null);
            BriarVfx.Play(Warning, prey, toBriar, null);
            yield return new WaitForSeconds(0.8f);
            foreach (string f in new[] { Ignition, Jets, EyeGlow }) BriarVfx.Play(f, t.position, t.rotation, t);
            BriarSfx.OnAbilityClip(hero.Animation, ClipTransform);
            yield return new WaitForSeconds(1.2f);
            foreach (string f in new[] { BlastOff, BackJets, BackJetsChild }) BriarVfx.Play(f, t.position, t.rotation, t);
            BriarSfx.OnAbilityClip(hero.Animation, ClipDash);
            yield return new WaitForSeconds(0.5f);
            BriarVfx.Play(AoE, prey, toBriar, null);
            BriarVfx.Play(Tar, prey + Vector3.up * 0.9f, toBriar, null);
            BriarVfx.Play(Mark, prey + Vector3.up * 0.9f, toBriar, null);
            if (BriarSfx.Groups.ContainsKey("r_onhit")) BriarSfx.PlayOn(hero, "r_onhit");
            BriarLog.Info("R FX test done (cast, hit, transformation, dash, explosion, mark)");
        }
    }
}
