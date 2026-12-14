// VFX, SFX and ability animations of the E Chilling Scream (docs/vfx: Briar_Base_E_*, docs/sfx/briar_sound_map.md).
// Every server event is played by the host and sent to every client (BriarWVfx.Broadcast / BriarFxMessage); the sounds go
// with the effects (BriarSfx.FxSounds). Animations: the game's ability animation RPC with our own DewAnimationClips
// (registered by BriarRegistry.CreateE, converted to Briar's clips by BriarAnimations on every machine).
//  - charge start: E_Charge_Up (body + ground direction marks) + E_Mouth_Charge (orb at the mouth), sounds e_cast + e_charge;
//    animation Spell3_Windup (channel chargeAnim). Both effects are stopped when the charge ends ("-" message).
//  - full charge: E_Ready_Flash.
//  - release (recast or 1 s): E_Charge_Release; animation spell3_scream (partial) or Spell3_blast (full) + Spell3_ToIdle.
//  - scream (0.15 s later): E_mis / E_Mis_Max moving forward at the missile speed over the range, with the scream and launch
//    sounds (small/large, self/other).
//  - each enemy hit: E_Mis_Tar (+ e_hit or e_hit_max); knocked into a wall: E_Mis_Collision_Tar (+ e_wall).
using System.Collections;
using UnityEngine;

namespace BriarMod
{
    internal static class BriarEFx
    {
        public const string ChargeUp = "Briar_Base_E_Charge_Up";
        public const string MouthCharge = "Briar_Base_E_Mouth_Charge";
        public const string ReadyFlash = "Briar_Base_E_Ready_Flash";
        public const string ChargeRelease = "Briar_Base_E_Charge_Release";
        public const string Missile = "Briar_Base_E_mis";
        public const string MissileMax = "Briar_Base_E_Mis_Max";
        public const string HitTar = "Briar_Base_E_Mis_Tar";
        public const string Wall = "Briar_Base_E_Mis_Collision_Tar";
        public const string MaxTag = "#max";

        // Names of our DewAnimationClips (BriarAnimations.Pick maps them to Briar's clips).
        public const string AnimCharge = "Briar_E_Charge", AnimRelease = "Briar_E_Release", AnimReleaseMax = "Briar_E_ReleaseMax";

        private static Quaternion Rot(Entity hero) => hero.transform.rotation;

        public static void OnChargeStart(Entity hero)
        {
            BriarWVfx.Broadcast(ChargeUp, hero.position, Rot(hero), hero);
            BriarWVfx.Broadcast(MouthCharge, hero.position, Rot(hero), hero);
        }

        public static void OnChargeFull(Entity hero) => BriarWVfx.Broadcast(ReadyFlash, hero.position, Rot(hero), hero);

        public static void OnChargeEnd(Entity hero)
        {
            BriarWVfx.Broadcast("-" + ChargeUp, hero.position, Rot(hero), hero);
            BriarWVfx.Broadcast("-" + MouthCharge, hero.position, Rot(hero), hero);
        }

        public static void OnRelease(Entity hero, bool full)
        {
            DewAnimationClip clip = full ? BriarRegistry.EAnimReleaseMax : BriarRegistry.EAnimRelease;
            if (clip != null && hero.Animation != null) hero.Animation.PlayAbilityAnimation(clip);
            BriarWVfx.Broadcast(ChargeRelease, hero.position, Rot(hero), hero);
        }

        public static void OnFire(Entity hero, Vector3 origin, Vector3 dir, float range, bool full)
        {
            // parent = Briar: the moving effect doesn't follow her, but its sounds play on her (self / other players)
            BriarWVfx.Broadcast(full ? MissileMax : Missile, origin, Quaternion.LookRotation(dir), hero, BriarE.S.missileSpeed, range);
        }

        public static void OnHit(Entity hero, Entity e, bool full) =>
            BriarWVfx.Broadcast(HitTar + (full ? MaxTag : ""), BriarWVfx.Center(e), BriarWVfx.Facing(e.position, hero.position), e);

        public static void OnWall(Entity hero, Entity e) =>
            BriarWVfx.Broadcast(Wall, BriarWVfx.Center(e), BriarWVfx.Facing(e.position, hero.position), e);

        // Console test (local only, nothing networked): every E effect and sound in order, 3 m in front of the hero.
        public static IEnumerator Test(Hero hero)
        {
            Transform t = hero.transform;
            Quaternion rot = t.rotation;
            Vector3 target = t.position + t.forward * 3f + Vector3.up * 0.9f;
            BriarVfx.Play(ChargeUp, t.position, rot, t);
            GameObject mouth = BriarVfx.Play(MouthCharge, t.position, rot, t);
            BriarSfx.PlayOn(hero, "e_cast"); BriarSfx.PlayOn(hero, "e_charge");
            BriarLog.Info("E FX test: charge");
            yield return new WaitForSeconds(1f);
            BriarVfx.Play(ReadyFlash, t.position, rot, t);
            if (mouth != null) Object.Destroy(mouth, 0.3f);
            BriarVfx.Play(ChargeRelease, t.position, rot, t);
            yield return new WaitForSeconds(0.15f);
            var mover = new GameObject("Briar_FxMover_test");
            mover.transform.SetPositionAndRotation(t.position, rot);
            GameObject mis = BriarVfx.Play(MissileMax, t.position, rot, mover.transform);
            mover.AddComponent<BriarWVfx.FxMover>().Init(BriarE.S.missileSpeed, BriarE.S.rangeMax, mis);
            BriarSfx.PlayOn(hero, "e_scream"); BriarSfx.PlayOn(hero, "e_scream_large_self"); BriarSfx.PlayOn(hero, "e_launch_max");
            BriarLog.Info("E FX test: full-charge scream");
            yield return new WaitForSeconds(3f / Mathf.Max(1f, BriarE.S.missileSpeed));
            BriarVfx.Play(HitTar, target, Quaternion.LookRotation(-t.forward), null);
            BriarSfx.PlayOn(hero, "e_hit_max");
            yield return new WaitForSeconds(0.3f);
            BriarVfx.Play(Wall, target, Quaternion.LookRotation(-t.forward), null);
            BriarSfx.PlayOn(hero, "e_wall");
            BriarLog.Info("E FX test: hit + wall");
        }
    }
}
