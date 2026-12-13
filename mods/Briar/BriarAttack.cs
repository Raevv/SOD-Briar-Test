// Briar's basic attack (step 2). Global namespace like the game's actors: the game identifies them by Type.Name.
//
// Chain (same as every hero, see decompiled/Dew.Core/AttackTrigger.cs, MeleeAttackInstance.cs):
//   EntityAbility.attackAbilityPreset -> At_Briar_Attack (AttackTrigger, lives on the hero, networked)
//     configs[0].spawnedInstanceRef -> Ai_Briar_Attack       (normal hit)
//     configs[1].spawnedInstanceRef -> Ai_Briar_Attack_Crit  (critical hit, chosen by UpdateConfigIndexForCrit)
// The prefabs are runtime clones of Vesper's mace attack (At_Atk_VesperMace / Ai_Atk_VesperMace[_Crit]),
// so hit area, timing, animations and VFX are Vesper's for now. Only the damage tuning and logging are ours.

using BriarMod;
using UnityEngine;

public class At_Briar_Attack : AttackTrigger
{
}

public class Ai_Briar_Attack : MeleeAttackInstance
{
    public override bool reuseInRoom => true; // pooled between attacks, like Vesper's

    // Runs on every machine when the attack lands (the game plays Vesper's swing trail, startEffect, at this moment):
    // we play Briar's trail for the animation she just played (Attack1_AB, Attack2_AB or the crit), locally,
    // and, when the attack has no target, the impact in front of her (with a target, the server plays it on the target).
    protected override void OnCreate()
    {
        try { BriarVfx.PlayAttack(info.caster, info.target, info.rotation, this is Ai_Briar_Attack_Crit); }
        catch (System.Exception e) { BriarLog.Error("PlayTrail failed", e); }
        base.OnCreate();
    }

    private static int _hits;

    // Runs on the server only (MeleeAttackInstance.OnCreate returns early on clients).
    public override void OnHit(Entity entity, bool isMain)
    {
        // W Blood Frenzy: a frenzied main hit plays the frenzy impact of the animation (extra hit slot, BriarVfx.AddFrenzyHitSlots)
        // instead of the normal one; base.OnHit plays fxHitMain, so it is swapped for this hit only.
        GameObject normal = fxHitMain;
        GameObject frenzy = isMain && BriarW.IsFrenzied(info.caster) ? BriarVfx.FrenzyHitSlot(this, BriarVfx.LastClipOf(info.caster)) : null;
        if (frenzy != null) fxHitMain = frenzy;
        try { base.OnHit(entity, isMain); } // W Blood Frenzy hooks every hero's attacks in Actor.DoBasicAttackHit (BriarW.cs)
        finally { fxHitMain = normal; }
        _hits++;
        if (_hits <= 5 || _hits % 25 == 0)
        {
            BriarLog.Info($"{GetType().Name} hit #{_hits} on {entity.GetType().Name} (main={isMain}, crit={isCrit}, " +
                          $"dmgMult={(isMain ? mainTargetDamage : subTargetDamage)})");
        }
    }
}

public class Ai_Briar_Attack_Crit : Ai_Briar_Attack
{
}
