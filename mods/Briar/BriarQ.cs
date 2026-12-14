// Briar's Q, "Head Rush". Global namespace like the game's actors (identified by Type.Name).
//
// LoL: costs 5% current Health; Briar leaps to a target enemy, deals physical damage, stuns it and reduces its
// armor (and MR, which Shape of Dreams doesn't have) for a few seconds. No heal (Chomp's heal is removed).
// Here: St_Briar_Q (SkillTrigger, castMethod = Target) -> Ai_Briar_Q (AbilityInstance, server logic below).
// Both prefabs are runtime clones of the common memory "Chomp" (St_R_Chomp / Ai_R_Chomp, a dash-to-target bite),
// so cast animation, range indicator and hit VFX are Chomp's for now (temporary visuals).
// LoL's values per rank 1-5 = here per skill level (level 1 + perLevel * (level - 1), beyond 5 it keeps growing).
// Every number: BriarQSettings (mod settings menu in game).

using BriarMod;
using UnityEngine;

public class St_Briar_Q : SkillTrigger
{
    // Shown by the description ("St_Briar_Q::<field>", BriarTexts) and used by Ai_Briar_Q. Rebuilt by BriarQTuning.Apply.
    public static ScalingValue qDamage;      // physical damage (AD, AP)
    public static ScalingValue qArmorShred;  // fraction of armor removed
    public static ScalingValue qCooldown;    // seconds

    // Cooldown per level from the settings, instead of Chomp's fixed one.
    public override float GetCooldownTimeOffset(int configIndex)
    {
        float wanted = Mathf.Max(0f, qCooldown.GetValue(level, 0f, 0f, 0f, 0f, 0f));
        return wanted - configs[configIndex].cooldownTime;
    }

    public override float ProcessRange(float original)
    {
        return BriarQTuning.S.range > 0f ? BriarQTuning.S.range : original;
    }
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
        // Cost: % of current Health (never kills).
        BriarQSettings s = BriarQTuning.S;
        Entity caster = info.caster;
        if (s.healthCostPercent > 0f && caster.currentHealth > 1f)
            caster.Status.SetHealth(Mathf.Max(1f, caster.currentHealth * (1f - s.healthCostPercent / 100f)));

        BriarQFx.OnCast(caster, target); // Q_Tell on the target, for every player

        // Same dash as Chomp: follow the target until goalDistance, then OnFinish.
        caster.Control.StartDisplacement(new DispByTarget
        {
            target = target,
            speed = s.dashSpeed > 0f ? s.dashSpeed : dashSpeed,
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

        BriarQSettings s = BriarQTuning.S;
        int lvl = Mathf.Max(1, skillLevel);
        info.caster.Control.StartDaze(postDaze);
        BriarQFx.OnImpact(info.caster, target); // Q_Tar + Q_Chest_Tar + impact sound, for every player (replaces Chomp's FX)

        float dmg = St_Briar_Q.qDamage.GetValue(lvl, info.caster);
        float shred = St_Briar_Q.qArmorShred.GetValue(lvl, info.caster) * 100f;
        DamageData d = info.caster.PhysicalDamage(dmg, 1f).SetOriginPosition(info.caster.position);
        if (s.appliesOnHit) d = d.DoAttackEffect(AttackEffectType.BasicAttackMain);
        d.Dispatch(target);
        if (s.stunDuration > 0f) CreateBasicEffect(target, new StunEffect(), s.stunDuration, "briar_q_stun");
        if (shred > 0f && s.armorShredDuration > 0f)
            CreateBasicEffect(target, new ArmorReductionEffect { strength = shred }, s.armorShredDuration, "briar_q_armor");

        BriarLog.Info($"Q Head Rush (lvl {lvl}) hit {target.GetType().Name}: {dmg:0} dmg, stun {s.stunDuration}s, armor -{shred:0.#}% for {s.armorShredDuration}s");
        Destroy();
    }
}

namespace BriarMod
{
    // Mod settings, section "Head Rush" (Mods -> Briar -> gear). Field names are the JSON keys: keep them.
    public class BriarQSettings : ModConfig
    {
        [Header("Head Rush (Q)")]
        [LabelText("Dégâts au niveau 1")]
        [Description("Dégâts physiques. LoL : 60 (rang 1)")]
        public float damageLevel1 = 60f;

        [LabelText("Dégâts : gain par niveau du sort")]
        [Description("LoL : +25 par rang (60 / 85 / 110 / 135 / 160)")]
        public float damagePerLevel = 25f;

        [LabelText("Dégâts : % de l'attaque")]
        [Description("% de la Puissance d'attaque totale (LoL : 60 % de l'AD bonus)")]
        public float damageAdPercent = 60f;

        [LabelText("Dégâts : % de la puissance")]
        [Description("% de la Puissance de compétence. LoL : 60")]
        public float damageApPercent = 60f;

        [LabelText("Durée de l'étourdissement (s)")]
        [Description("LoL : 1")]
        public float stunDuration = 1f;

        [LabelText("Réduction d'armure au niveau 1 (%)")]
        [Description("LoL : 10 (rang 1)")]
        public float armorShredLevel1 = 10f;

        [LabelText("Réduction d'armure : gain par niveau (%)")]
        [Description("LoL : +2,5 par rang (10 -> 20)")]
        public float armorShredPerLevel = 2.5f;

        [LabelText("Durée de la réduction d'armure (s)")]
        [Description("LoL : 4")]
        public float armorShredDuration = 4f;

        [LabelText("Temps de recharge au niveau 1 (s)")]
        [Description("Avant la hâte. LoL : 13")]
        public float cooldownLevel1 = 13f;

        [LabelText("Temps de recharge : gain par niveau (s)")]
        [Description("Négatif = plus court. LoL : -1 par rang (13 -> 9)")]
        public float cooldownPerLevel = -1f;

        [LabelText("Coût : % des PV actuels")]
        [Description("LoL : 5. Ne tue jamais.")]
        public float healthCostPercent = 5f;

        [LabelText("Portée (m)")]
        [Description("0 = portée du souvenir Chomp (LoL : 475 unités)")]
        public float range = 0f;

        [LabelText("Vitesse du bond")]
        [Description("0 = vitesse de Chomp (LoL : 600 à 900 unités/s)")]
        public float dashSpeed = 0f;

        [LabelText("Applique les effets à l'impact")]
        [Description("Comme une attaque de base (LoL : oui)")]
        public bool appliesOnHit = true;
    }

    public static class BriarQTuning
    {
        public static BriarQSettings S = new BriarQSettings();

        public static void Apply(BriarQSettings settings)
        {
            S = settings ?? new BriarQSettings();
            St_Briar_Q.qDamage = Leveled(S.damageLevel1, S.damagePerLevel, ad: S.damageAdPercent / 100f, ap: S.damageApPercent / 100f);
            St_Briar_Q.qArmorShred = Leveled(S.armorShredLevel1 / 100f, S.armorShredPerLevel / 100f);
            St_Briar_Q.qCooldown = Leveled(S.cooldownLevel1, S.cooldownPerLevel);
            BriarTexts.RefreshQText();
            BriarLog.Info($"Q settings: dmg {S.damageLevel1} +{S.damagePerLevel}/lvl +{S.damageAdPercent}% AD +{S.damageApPercent}% AP, " +
                          $"stun {S.stunDuration}s, armor -{S.armorShredLevel1}% +{S.armorShredPerLevel}/lvl for {S.armorShredDuration}s, " +
                          $"cd {S.cooldownLevel1} {S.cooldownPerLevel:+0.##;-0.##}/lvl, cost {S.healthCostPercent}% HP, range {S.range}, dash {S.dashSpeed}, onHit {S.appliesOnHit}");
        }

        public static ScalingValue Leveled(float atLevel1, float perLevel, float ad = 0f, float ap = 0f, float ahp = 0f)
        {
            return new ScalingValue(atLevel1 - perLevel, ad, ap, perLevel, 0f, ahp, 0f, LevelScaling.NoScaling);
        }
    }
}
