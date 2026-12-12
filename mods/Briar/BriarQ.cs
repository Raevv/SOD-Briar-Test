// Briar's Q, "Head Rush" (step 3). Global namespace like the game's actors (identified by Type.Name).
//
// LoL: Briar leaps to a target unit, stuns it, reduces its armor and damages it.
// Here: St_Briar_Q (SkillTrigger, castMethod = Target, cooldown/range from the trigger config)
//   -> Ai_Briar_Q (AbilityInstance, server logic below).
// Both prefabs are runtime clones of the common memory "Chomp" (St_R_Chomp / Ai_R_Chomp, a dash-to-target
// bite), so cast animation, cast range indicator and hit VFX are Chomp's for now (temporary visuals).
// Field names dashSpeed/dashGoalDist/chompHitEffect/chompCasterEffect/damage/healAmount/postDaze match
// Ai_R_Chomp on purpose: BriarRegistry copies them from the clone, and the skill description (copied
// from Chomp's text) computes its numbers from "damage" and "healAmount".

using BriarMod;
using UnityEngine;

public class St_Briar_Q : SkillTrigger
{
}

public class Ai_Briar_Q : AbilityInstance
{
    // From Ai_R_Chomp (copied by name at registration)
    public float dashSpeed;
    public float dashGoalDist;
    public GameObject chompHitEffect;
    public GameObject chompCasterEffect;
    public ScalingValue damage;
    public ScalingValue healAmount;
    public float postDaze;

    // Briar's additions (tuned in BriarRegistry.CreateQ)
    public float stunDuration = 1f;
    public float armorReductionPercent = 20f;
    public float armorReductionDuration = 4f;

    public override bool reuseInRoom => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        if (!isServer) return; // gameplay is server-side; clients only see the networked result

        Entity target = info.target;
        if (target.IsNullInactiveDeadOrKnockedOut())
        {
            Destroy();
            return;
        }
        // Same dash as Chomp: follow the target until goalDistance, then OnFinish.
        info.caster.Control.StartDisplacement(new DispByTarget
        {
            target = target,
            speed = dashSpeed,
            goalDistance = dashGoalDist,
            cancelTime = 3f,
            affectedByMovementSpeed = false,
            isCanceledByCC = false,
            isFriendly = true,
            rotateForward = true,
            onFinish = OnFinish,
            onCancel = Destroy
        });
    }

    private void OnFinish()
    {
        Entity target = info.target;
        if (info.caster.IsNullInactiveDeadOrKnockedOut() || target.IsNullInactiveDeadOrKnockedOut())
        {
            Destroy();
            return;
        }

        info.caster.Control.StartDaze(postDaze);
        FxPlayNetworked(chompHitEffect, target);
        FxPlayNetworked(chompCasterEffect, info.caster);

        float dmg = GetValue(damage);
        Damage(damage).SetOriginPosition(info.caster.position).Dispatch(target);
        CreateBasicEffect(target, new StunEffect(), stunDuration, "briar_q_stun");
        CreateBasicEffect(target, new ArmorReductionEffect { strength = armorReductionPercent }, armorReductionDuration, "briar_q_armor");
        float heal = GetValue(healAmount);
        DoHeal(new HealData(heal), info.caster);

        BriarLog.Info($"Q Head Rush hit {target.GetType().Name}: ~{dmg:0} dmg, stun {stunDuration}s, armor -{armorReductionPercent}% for {armorReductionDuration}s, heal {heal:0}");
        Destroy();
    }
}
