// Briar's R, "Certain Death" (LoL values, wiki V26.24, docs/spells/briar_r_lol.md). Global namespace (Type.Name).
//
// Built on Shell's Q "Death Mark" (Dew.Contents: St_Q_DeathMark fires Ai_Q_DeathMark_Projectile, the last enemy hit
// gets Se_Q_DeathMark_Marked, and RECASTING teleports Shell to it). Briar's version has no recast: the dash starts on
// its own when the missile hits.
//   St_Briar_R          clone of St_Q_DeathMark. 3 configs, state = currentConfigIndex (a SyncVar of the game):
//                       0 = ready, 1 = busy (cast, missile, dash), 2 = Hematomania. Only 0 can be cast.
//                       Config 0: cast time 1 s (the trigger's own channel, unstoppable), kick animation at the end.
//   Ai_Briar_R          clone of Mist's Q dash instance (Ai_Q_Fleche_Dash: "channel then dash to the target"): fires
//                       the missile, then on its hit: mark, 1.25 s transformation (crowd-control immune), dash that
//                       follows the target and speeds up, explosion (magic damage + fear around), Hematomania.
//   Ai_Briar_R_Missile  clone of Ai_Q_DeathMark_Projectile (a StandardProjectile): flies in the aimed direction and
//                       stops at the FIRST enemy hit (Death Mark pierces and marks the last one).
//   Se_Briar_R_Mark     clone of Se_Q_DeathMark_Marked (a replicated status effect): the prey's mark, alive as long as
//                       Hematomania; every machine shows its looping effect while it exists.
// Hematomania = its own frenzy state (BriarW.StartFrenzy, independent of Blood Frenzy's): no time limit, the prey first
// at any distance, life steal, more move speed, armor. It ends when the prey dies (mark gone), when Briar dies, or
// when Chilling Scream (E) is cast (BriarW.End, branch feature/briar-e).
// Every number: BriarRSettings (mod settings menu, BriarModBehaviour.certainDeath.json), sent to co-op clients by BriarNet.

using System.Collections.Generic;
using DewInternal;
using System.Linq;
using System.Reflection;
using BriarMod;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

public class St_Briar_R : SkillTrigger
{
    public const int Ready = 0, Busy = 1, Hematomania = 2;

    // Shown by the description ("St_Briar_R::<field>", BriarTexts) and used by the server. Rebuilt by BriarR.Apply.
    public static ScalingValue rDamage;     // magic damage of the explosion (AP)
    public static ScalingValue rLifeSteal;  // fraction of basic attack damage healed during Hematomania
    public static ScalingValue rMoveSpeed;  // extra bonus move speed during Hematomania (fraction)
    public static ScalingValue rCooldown;   // seconds

    public override float GetCooldownTimeOffset(int configIndex)
    {
        if (configIndex != 0) return 0f;
        float wanted = Mathf.Max(BriarR.S.cooldownMin, rCooldown.GetValue(level, 0f, 0f, 0f, 0f, 0f));
        return wanted - configs[0].cooldownTime;
    }

    // LoL: Certain Death is disabled while the missile flies, during the dash and during Hematomania.
    public override bool CanBeCast() => currentConfigIndex == Ready && base.CanBeCast();
    public override bool CanBeReserved() => currentConfigIndex == Ready && base.CanBeReserved();
}

public class Ai_Briar_R : AbilityInstance
{
    public override bool reuseInRoom => false;

    private Entity _target;
    private Vector3 _lastTargetPos;
    private Se_Briar_R_Mark _mark;
    private DispByTarget _disp;
    private Se_GenericEffectContainer _unstoppable;
    private float _dashMax, _dashAccel, _missileDeadline;
    private bool _done;

    private St_Briar_R R => firstTrigger as St_Briar_R;

    protected override void OnCreate()
    {
        base.OnCreate();
        if (!isServer) return;
        BriarRSettings s = BriarR.S;
        Entity caster = info.caster;
        if (caster.IsNullInactiveDeadOrKnockedOut()) { Finish(false, "caster gone"); return; }
        St_Briar_R r = R;
        if (r != null) r.currentConfigIndex = St_Briar_R.Busy;
        if (s.healthCostPercent > 0f && caster.currentHealth > 1f) // LoL: 5% of current Health, never kills
            caster.Status.SetHealth(Mathf.Max(1f, caster.currentHealth * (1f - s.healthCostPercent / 100f)));

        Vector3 dir = info.forward;
        if (info.point != default) { Vector3 d = info.point - caster.position; d.y = 0f; if (d.sqrMagnitude > 0.01f) dir = d.normalized; }
        float range = Mathf.Max(1f, s.range), speed = Mathf.Max(1f, s.missileSpeed);
        Ai_Briar_R_Missile m = CreateAbilityInstance<Ai_Briar_R_Missile>(caster.position, Quaternion.LookRotation(dir), new CastInfo(caster, Quaternion.LookRotation(dir).eulerAngles.y), mis =>
        {
            mis.controller = this;
            mis.mode = Projectile.ProjectileMode.Direction;
            mis.endDistance = range;
            mis.collisionRadius = Mathf.Max(0.1f, s.width / 2f);
            mis.canCollideMidFlight = true;
            mis.dissipateOnTerrain = false;
            mis.initialSpeed = speed;
            mis.targetSpeed = speed;
            mis.acceleration = 0f;
        });
        _missileDeadline = Time.time + range / speed + 2f;
        BriarLog.Info($"R Certain Death cast (lvl {skillLevel}): missile {range}m at {speed}m/s, width {s.width}m{(m == null ? " (MISSILE NOT CREATED)" : "")}");
        if (m == null) Finish(false, "no missile");
    }

    protected override void ActiveLogicUpdate(float dt)
    {
        base.ActiveLogicUpdate(dt);
        if (!isServer || _done) return;
        if (_target == null && _missileDeadline > 0f && Time.time > _missileDeadline) { Finish(false, "missile lost"); return; }
        if (_target != null && !_target.IsNullInactiveDeadOrKnockedOut()) _lastTargetPos = _target.agentPosition;
        if (_disp != null) _disp.speed = Mathf.MoveTowards(_disp.speed, _dashMax, _dashAccel * dt); // LoL: 2500 -> 5000 units/s
    }

    // ---------------------------------------------------------------- missile result (server)

    internal void OnMissileMiss()
    {
        if (_done || _target != null) return;
        BriarLog.Info("R missile: nothing hit");
        Finish(false, "missed");
    }

    internal void OnMissileHit(Entity target)
    {
        if (_done || _target != null || target == null) return;
        Entity caster = info.caster;
        if (caster.IsNullInactiveDeadOrKnockedOut()) { Finish(false, "caster gone"); return; }
        BriarRSettings s = BriarR.S;
        _target = target;
        _lastTargetPos = target.agentPosition;
        _missileDeadline = 0f;
        // The prey's mark (replicated status effect: every machine shows it).
        if (caster is Hero hero) BriarR.ClearMark(hero);
        _mark = CreateStatusEffect<Se_Briar_R_Mark>(target, new CastInfo(caster, target));
        if (caster is Hero h2) BriarR.SetMark(h2, _mark);
        BriarRFx.OnMissileHit(caster, target);
        // Cleanse + crowd-control immunity for the transformation and the dash (Unstoppable masks every CC).
        _unstoppable = CreateBasicEffect(caster, new UnstoppableEffect(), s.transformTime + s.maxDashTime + 0.5f, "briar_r_unstoppable");
        caster.Control.CancelOngoingChannels();
        caster.Control.RotateTowards(target, immediately: true, 1f);
        caster.Animation.PlayAbilityAnimation(BriarR.AnimTransform);
        BriarLog.Info($"R missile hit {target.GetType().Name}: mark, transformation {s.transformTime}s then dash");
        caster.Control.StartChannel(new Channel
        {
            duration = Mathf.Max(0.05f, s.transformTime),
            blockedActions = Channel.BlockedAction.Everything,
            onComplete = StartDash,
            onCancel = () => Finish(false, "transformation canceled")
        });
    }

    // ---------------------------------------------------------------- dash (server)

    private void StartDash()
    {
        if (_done) return;
        Entity caster = info.caster;
        if (caster.IsNullInactiveDeadOrKnockedOut()) { Finish(false, "caster gone"); return; }
        BriarRSettings s = BriarR.S;
        _dashMax = Mathf.Max(1f, s.dashSpeedEnd);
        _dashAccel = Mathf.Max(0f, s.dashAcceleration);
        CreateBasicEffect(caster, new UncollidableEffect(), s.maxDashTime, "briar_r_uncollidable");
        caster.Animation.PlayAbilityAnimation(BriarR.AnimDash);
        bool alive = !_target.IsNullInactiveDeadOrKnockedOut();
        Vector3 goal = alive ? _target.agentPosition : _lastTargetPos;
        if (alive && Dew.GetNavMeshPathStatus(caster.agentPosition, goal) == NavMeshPathStatus.PathComplete)
        {
            // Follows the prey if it moves (LoL: no maximum tracking distance), lands in front of it.
            _disp = new DispByTarget
            {
                target = _target, speed = Mathf.Max(1f, s.dashSpeedStart), goalDistance = Mathf.Max(0.1f, s.landDistance),
                cancelTime = Mathf.Max(0.5f, s.maxDashTime), affectedByMovementSpeed = false, isCanceledByCC = false,
                isFriendly = true, rotateForward = true, onFinish = Land, onCancel = OnDashCanceled
            };
            caster.Control.StartDisplacement(_disp);
        }
        else DashTo(goal); // prey dead (LoL: she still dashes) or no walkable path: straight line, over terrain
    }

    private void DashTo(Vector3 goal)
    {
        Entity caster = info.caster;
        BriarRSettings s = BriarR.S;
        Vector3 from = caster.agentPosition;
        Vector3 end = goal + (from - goal).Flattened().normalized * Mathf.Max(0.1f, s.landDistance);
        end = Dew.GetValidAgentDestination_Closest(from, end);
        float avg = Mathf.Max(1f, (s.dashSpeedStart + s.dashSpeedEnd) / 2f);
        _disp = null;
        caster.Control.StartDisplacement(new DispByDestination
        {
            destination = end, duration = Mathf.Max(0.05f, Vector3.Distance(from, end) / avg), ease = DewEase.EaseInQuad,
            isFriendly = true, rotateForward = true, canGoOverTerrain = true, isCanceledByCC = false, affectedByMovementSpeed = false,
            onFinish = Land, onCancel = Land
        });
    }

    private void OnDashCanceled()
    {
        if (_done) return;
        // The prey died or vanished during the dash: LoL keeps dashing to where it was.
        if (_target.IsNullInactiveDeadOrKnockedOut() && !info.caster.IsNullInactiveDeadOrKnockedOut()) { DashTo(_lastTargetPos); return; }
        Land();
    }

    // ---------------------------------------------------------------- arrival (server)

    private void Land()
    {
        if (_done) return;
        Entity caster = info.caster;
        if (caster.IsNullInactiveDeadOrKnockedOut()) { Finish(false, "caster gone"); return; }
        BriarRSettings s = BriarR.S;
        St_Briar_R r = R;
        int lvl = Mathf.Max(1, skillLevel);
        bool alive = !_target.IsNullInactiveDeadOrKnockedOut();
        Vector3 center = alive ? _target.agentPosition : _lastTargetPos;
        caster.Animation.StopAbilityAnimation(BriarR.AnimDash);
        caster.Animation.PlayAbilityAnimation(BriarR.AnimLand);
        if (_unstoppable != null && _unstoppable.isActive) _unstoppable.Destroy();
        caster.Control.RotateTowards(center, immediately: true, 1f);
        BriarRFx.OnLand(caster, alive ? _target : null, center);

        // Explosion: magic damage to the prey and the enemies around it; fear on the others (LoL: 1.5 s, slowed 35%).
        float dmg = St_Briar_R.rDamage.GetValue(lvl, caster);
        Actor actor = (Actor)r ?? caster;
        int hits = 0, feared = 0;
        var list = DewPhysics.OverlapCircleAllEntities(out var handle, center, Mathf.Max(0.1f, s.explosionRadius));
        try
        {
            foreach (Entity e in list)
            {
                if (e == null || e.IsNullInactiveDeadOrKnockedOut() || caster.GetRelation(e) != EntityRelation.Enemy) continue;
                actor.MagicDamage(dmg, 1f).SetOriginPosition(center).Dispatch(e);
                hits++;
                if (e != _target && s.fearDuration > 0f && BriarR.Fear(caster, e, center)) feared++;
            }
        }
        finally { handle.Return(); }
        if (alive && !list.Contains(_target)) { actor.MagicDamage(dmg, 1f).SetOriginPosition(center).Dispatch(_target); hits++; }
        BriarLog.Info($"R lands (lvl {lvl}): {dmg:0} magic damage to {hits} enemies in {s.explosionRadius}m, {feared} feared {s.fearDuration}s");

        if (alive && !_target.IsNullInactiveDeadOrKnockedOut() && caster is Hero hero && r != null)
        {
            _done = true;
            BriarR.StartHematomania(hero, r, _target);
            Destroy();
        }
        else Finish(false, "prey dead on arrival");
    }

    // Ends the cast without Hematomania (missed, canceled, prey dead): mark off, R back to ready (cooldown already runs).
    private void Finish(bool keepState, string why)
    {
        if (_done) return;
        _done = true;
        if (isServer)
        {
            if (_unstoppable != null && _unstoppable.isActive) _unstoppable.Destroy();
            if (info.caster is Hero hero) BriarR.ClearMark(hero);
            St_Briar_R r = R;
            if (!keepState && r != null && r.currentConfigIndex == St_Briar_R.Busy) r.currentConfigIndex = St_Briar_R.Ready;
            BriarLog.Info($"R ends without Hematomania ({why})");
        }
        if (isActive) Destroy();
    }

    protected override void OnDestroyActor()
    {
        base.OnDestroyActor();
        if (isServer && !_done) Finish(false, "instance destroyed");
    }
}

public class Ai_Briar_R_Missile : StandardProjectile
{
    // From Ai_Q_DeathMark_Projectile (copied by name at registration; unused)
    public ScalingValue damage;
    public GameObject fxAmpGain;
    public GameObject fxAmpLoss;

    [System.NonSerialized] public Ai_Briar_R controller;
    private bool _hit;

    public override bool reuseInRoom => false;

    protected override void OnEntity(EntityHit hit)
    {
        if (_hit) return;
        _hit = true;
        base.OnEntity(hit); // effectOnEntity on every client (RPC of the game)
        if (!isServer) return;
        StopFlying();
        if (controller != null) controller.OnMissileHit(hit.entity);
        Destroy();
    }

    protected override void OnComplete()
    {
        if (isServer && !_hit)
        {
            BriarRFx.OnMissileExpire(info.caster, transform.position, transform.rotation);
            if (controller != null) controller.OnMissileMiss();
        }
        base.OnComplete();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        controller = null;
        _hit = false;
    }
}

public class Se_Briar_R_Mark : StatusEffect
{
    // From Se_Q_DeathMark_Marked (copied by name at registration): Shell's tether is not used (LoL has none).
    public DewBeamRenderer beam;
    public GameObject fxBlinkOnCaster;

    private GameObject _fx;

    public override bool reuseInRoom => false;

    protected override void OnCreate()
    {
        base.OnCreate();
        if (beam != null) beam.enabled = false;
        _fx = BriarRFx.PlayMark(victim); // every machine: the looping mark on the prey
    }

    protected override void OnDestroyActor()
    {
        base.OnDestroyActor();
        if (beam != null) beam.enabled = false;
        if (_fx != null) Object.Destroy(_fx);
        _fx = null;
    }
}

namespace BriarMod
{
    // Mod settings, section "Certain Death" (Mods -> Briar -> gear). Field names are the JSON keys: keep them.
    public class BriarRSettings : ModConfig
    {
        [Header("Certain Death (R)")]
        [LabelText("Coût : % des PV actuels")] [Description("LoL : 5. Ne tue jamais.")]
        public float healthCostPercent = 5f;
        [LabelText("Temps de lancement (s)")] [Description("Avant le coup de pied, insensible aux contrôles. LoL : 1")]
        public float castTime = 1f;
        [LabelText("Portée du projectile (m)")] [Description("LoL : 12000 unités = 120 m")]
        public float range = 120f;
        [LabelText("Largeur du projectile (m)")] [Description("LoL : 320 unités")]
        public float width = 3.2f;
        [LabelText("Vitesse du projectile (m/s)")] [Description("LoL : 2000 unités/s")]
        public float missileSpeed = 20f;
        [LabelText("Longueur de l'indicateur de visée (m)")] [Description("Affichage seulement (la portée réelle est au-dessus)")]
        public float indicatorLength = 20f;
        [LabelText("Transformation avant le bond (s)")] [Description("2e temps de lancement, insensible aux contrôles. LoL : 1,25")]
        public float transformTime = 1.25f;
        [LabelText("Vitesse du bond au départ (m/s)")] [Description("LoL : 2500 unités/s")]
        public float dashSpeedStart = 25f;
        [LabelText("Vitesse du bond max (m/s)")] [Description("LoL : 5000 unités/s")]
        public float dashSpeedEnd = 50f;
        [LabelText("Accélération du bond (m/s²)")]
        public float dashAcceleration = 50f;
        [LabelText("Distance d'arrivée devant la cible (m)")] [Description("LoL : 100 unités")]
        public float landDistance = 1f;
        [LabelText("Durée max du bond (s)")] [Description("Sécurité si la cible est inaccessible")]
        public float maxDashTime = 4f;
        [LabelText("Dégâts au niveau 1")] [Description("Dégâts magiques de l'explosion. LoL : 150")]
        public float damageLevel1 = 150f;
        [LabelText("Dégâts : gain par niveau")] [Description("LoL : +100 par rang (150 / 250 / 350)")]
        public float damagePerLevel = 100f;
        [LabelText("Dégâts : % de la puissance")] [Description("LoL : 130")]
        public float damageApPercent = 130f;
        [LabelText("Dégâts : % de l'attaque")] [Description("LoL : 0 (retiré en V25.18)")]
        public float damageAdPercent = 0f;
        [LabelText("Rayon de l'explosion (m)")] [Description("LoL : 575 unités")]
        public float explosionRadius = 5.75f;
        [LabelText("Durée de la peur (s)")] [Description("Ennemis proches non marqués. LoL : 1,5")]
        public float fearDuration = 1.5f;
        [LabelText("Ralentissement pendant la peur (%)")] [Description("LoL : 35")]
        public float fearSlowPercent = 35f;
        [LabelText("Distance de fuite (m)")] [Description("La peur n'existe pas dans le jeu : les ennemis reculent de cette distance")]
        public float fearDistance = 2.5f;

        [Header("Hématomanie (frénésie du R)")]
        [LabelText("Vol de vie au niveau 1 (%)")] [Description("LoL : 10")]
        public float lifeStealLevel1 = 10f;
        [LabelText("Vol de vie : gain par niveau (%)")] [Description("LoL : +5 par rang (10 / 15 / 20)")]
        public float lifeStealPerLevel = 5f;
        [LabelText("Vitesse de déplacement en plus au niveau 1 (%)")] [Description("En plus de celle de Blood Frenzy. LoL : 10")]
        public float moveSpeedLevel1 = 10f;
        [LabelText("Vitesse en plus : gain par niveau (%)")] [Description("LoL : +10 par rang (10 / 20 / 30)")]
        public float moveSpeedPerLevel = 10f;
        [LabelText("Armure bonus : % de l'attaque")] [Description("LoL : 20 % de l'AD en armure et en résistance magique")]
        public float armorAdPercent = 20f;
        [LabelText("Rayon de recherche hors cible marquée (m)")] [Description("LoL : rayon global")]
        public float fallbackSearchRadius = 100f;
        [LabelText("Fin sans coup porté (s)")] [Description("Sécurité (pas dans LoL) : fin si aucun coup pendant ce temps. 0 = jamais")]
        public float idleTimeout = 10f;
        [LabelText("Durée max de l'Hématomanie (s)")] [Description("LoL : aucune, dure jusqu'à la mort de la proie (ou de Briar). 0 = aucune limite. Indépendante de la durée de Blood Frenzy")]
        public float hematomaniaMaxDuration = 0f;
        [LabelText("Niveau des effets de Blood Frenzy")] [Description("Vrai : niveau du W si Briar l'a, sinon celui du R. Faux : toujours celui du R")]
        public bool frenzyLevelFromW = true;

        [Header("Recharge du R")]
        [LabelText("Temps de recharge au niveau 1 (s)")] [Description("Commence au lancement. LoL : 120")]
        public float cooldownLevel1 = 120f;
        [LabelText("Temps de recharge : gain par niveau (s)")] [Description("LoL : -20 par rang (120 / 100 / 80)")]
        public float cooldownPerLevel = -20f;
        [LabelText("Temps de recharge minimum (s)")] [Description("LoL : 80 (rang 3)")]
        public float cooldownMin = 80f;
    }

    public static class BriarR
    {
        public static BriarRSettings S = new BriarRSettings();
        public const string RName = "St_Briar_R";
        public const string SourceTrigger = "St_Q_DeathMark";            // Shell's Q: missile + mark (+ recast teleport)
        public const string SourceMissile = "Ai_Q_DeathMark_Projectile";
        public const string SourceMark = "Se_Q_DeathMark_Marked";
        public const string SourceInstance = "Ai_Q_Fleche_Dash";         // Mist's Q: channel then dash to the target
        public const string SourceInstanceFallback = "Ai_R_Chomp";

        public static DewAnimationClip AnimCastIn, AnimKick, AnimTransform, AnimDash, AnimLand;
        private static readonly Dictionary<Hero, Se_Briar_R_Mark> Marks = new Dictionary<Hero, Se_Briar_R_Mark>();

        public static void Apply(BriarRSettings settings)
        {
            S = settings ?? new BriarRSettings();
            St_Briar_R.rDamage = BriarQTuning.Leveled(S.damageLevel1, S.damagePerLevel, ad: S.damageAdPercent / 100f, ap: S.damageApPercent / 100f);
            St_Briar_R.rLifeSteal = BriarQTuning.Leveled(S.lifeStealLevel1 / 100f, S.lifeStealPerLevel / 100f);
            St_Briar_R.rMoveSpeed = BriarQTuning.Leveled(S.moveSpeedLevel1 / 100f, S.moveSpeedPerLevel / 100f);
            St_Briar_R.rCooldown = BriarQTuning.Leveled(S.cooldownLevel1, S.cooldownPerLevel);
            BriarTexts.RefreshRText();
            BriarRegistry.RefreshRConfig();
            BriarLog.Info($"R settings: dmg {S.damageLevel1}(+{S.damagePerLevel}) +{S.damageApPercent}% AP +{S.damageAdPercent}% AD in {S.explosionRadius}m, cast {S.castTime}s, " +
                          $"missile {S.range}m x {S.width}m at {S.missileSpeed}m/s, transform {S.transformTime}s, dash {S.dashSpeedStart}->{S.dashSpeedEnd}m/s, " +
                          $"fear {S.fearDuration}s (slow {S.fearSlowPercent}%), life steal {S.lifeStealLevel1}%(+{S.lifeStealPerLevel}), MS +{S.moveSpeedLevel1}%(+{S.moveSpeedPerLevel}), " +
                          $"armor {S.armorAdPercent}% AD, cd {S.cooldownLevel1}({S.cooldownPerLevel:+0.##;-0.##}) min {S.cooldownMin}");
        }

        // ---------------------------------------------------------------- state (every machine: synced config index)

        public static St_Briar_R ROf(Entity e) => e is Hero h && h.Skill != null ? h.Skill.R as St_Briar_R : null;
        public static bool IsHematomania(Entity e) { St_Briar_R r = ROf(e); return r != null && r.currentConfigIndex == St_Briar_R.Hematomania; }
        public static bool Owns(Hero hero, SkillTrigger skill) => skill != null && ROf(hero) == skill;

        // ---------------------------------------------------------------- Hematomania (server)

        public static void StartHematomania(Hero hero, St_Briar_R r, Entity prey)
        {
            int Lvl()
            {
                St_Briar_W w = BriarW.WOf(hero);
                return S.frenzyLevelFromW && w != null ? w.level : (r != null ? r.level : 1);
            }
            int rl = Mathf.Max(1, r.level);
            var src = new FrenzySource
            {
                name = "Hematomania", skill = r, level = Lvl, duration = Mathf.Max(0f, S.hematomaniaMaxDuration), searchRadius = Mathf.Max(1f, S.fallbackSearchRadius),
                priority = prey, endWithoutTarget = false, endWhenPriorityDies = true, idleTimeout = S.idleTimeout,
                lifeSteal = Mathf.Max(0f, St_Briar_R.rLifeSteal.GetValue(rl, hero)),
                extraBonus = (h, b) =>
                {
                    b.armorFlat = h.Status.attackDamage * S.armorAdPercent / 100f;
                    b.movementSpeedPercentage = St_Briar_R.rMoveSpeed.GetValue(rl, h) * 100f;
                },
                onEnd = (h, why) => EndHematomania(h, r, why)
            };
            r.currentConfigIndex = St_Briar_R.Hematomania;
            if (!BriarW.StartFrenzy(hero, src, prey)) EndHematomania(hero, r, "frenzy refused");
        }

        private static void EndHematomania(Hero hero, St_Briar_R r, string why)
        {
            ClearMark(hero);
            if (r != null && r.isActive && r.currentConfigIndex != St_Briar_R.Ready) r.currentConfigIndex = St_Briar_R.Ready;
            BriarLog.Info($"R Hematomania over ({why})");
        }

        internal static void SetMark(Hero hero, Se_Briar_R_Mark mark) { if (hero != null && mark != null) Marks[hero] = mark; }

        internal static void ClearMark(Hero hero)
        {
            if (hero == null || !Marks.TryGetValue(hero, out Se_Briar_R_Mark m)) return;
            Marks.Remove(hero);
            if (m != null && m.isActive) m.Destroy();
        }

        // LoL's fear (Shape of Dreams has none): the victim walks away from the explosion (a displacement, so it can
        // neither attack nor cast), slowed. Not on crowd-control immune enemies (bosses...).
        public static bool Fear(Entity caster, Entity victim, Vector3 from)
        {
            if (victim.Status.hasCrowdControlImmunity) return false;
            float dur = S.fearDuration;
            if (S.fearSlowPercent > 0f) caster.CreateBasicEffect(victim, new SlowEffect { strength = S.fearSlowPercent }, dur, "briar_r_fear_slow");
            Vector3 away = (victim.agentPosition - from).Flattened();
            if (away.sqrMagnitude < 0.01f) away = Random.insideUnitSphere.Flattened();
            Vector3 dest = Dew.GetValidAgentDestination_Closest(victim.agentPosition, victim.agentPosition + away.normalized * Mathf.Max(0f, S.fearDistance));
            victim.Control.StartDisplacement(new DispByDestination
            {
                destination = dest, duration = Mathf.Max(0.1f, dur), ease = DewEase.Linear, isFriendly = false, rotateForward = true,
                canGoOverTerrain = false, isCanceledByCC = false, affectedByMovementSpeed = false
            });
            return true;
        }

        // Safety (server): a Hematomania state left without its frenzy (mod reload, host change) goes back to ready.
        public static void Tick()
        {
            if (!Mirror.NetworkServer.active) { Marks.Clear(); return; }
            ActorManager am = NetworkedManagerBase<ActorManager>.softInstance;
            if (am == null) return;
            foreach (Hero hero in am.allHeroes)
            {
                St_Briar_R r = ROf(hero);
                if (r != null && r.currentConfigIndex == St_Briar_R.Hematomania && !BriarW.IsHematomaniaActive(hero))
                {
                    r.currentConfigIndex = St_Briar_R.Ready;
                    ClearMark(hero);
                    BriarLog.Warn("R: Hematomania state without its frenzy, reset");
                }
            }
        }

        public static void Clear()
        {
            foreach (Hero h in Marks.Keys.ToList()) { try { ClearMark(h); } catch { } }
            Marks.Clear();
        }

        public static void ResetCooldown(St_Briar_R r)
        {
            if (r == null) return;
            if (r.currentConfigIndex == St_Briar_R.Busy) r.currentConfigIndex = St_Briar_R.Ready;
            r.SetCooldownTime(0, 0f);
            r.SetCharge(0, Mathf.Max(1, r.configs[0].maxCharges));
        }

        public static string Describe()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            St_Briar_R r = ROf(hero);
            if (r == null) return hero == null ? "no hero" : $"no Certain Death (R={hero.Skill?.R?.GetType().Name})";
            string frenzy = BriarW.FrenzyStatus(hero);
            return $"R lvl {r.level} state={r.currentConfigIndex} charges=[{string.Join(",", r.currentCharges)}] cd={r.currentUnscaledCooldownTimes[0]:0.0}s " +
                   $"mark={(Marks.TryGetValue(hero, out var m) && m != null ? m.victim?.GetType().Name : "none")} " +
                   "| " + frenzy;
        }
    }

    // ---------------------------------------------------------------- registration (BriarRegistry, same tools as Q/W)
    internal static partial class BriarRegistry
    {
        public const uint RTriggerAssetId = 0x42524990;  // R: after the E range (0x4252498x)
        public const uint RInstanceAssetId = 0x42524991;
        public const uint RMissileAssetId = 0x42524992;
        public const uint RMarkAssetId = 0x42524993;
        public static readonly uint[] RAssetIds = { RTriggerAssetId, RInstanceAssetId, RMissileAssetId, RMarkAssetId };
        public static St_Briar_R RPrefab { get; private set; }

        // Hero R "Certain Death": St_Briar_R (clone of Shell's Death Mark) + Ai_Briar_R + Ai_Briar_R_Missile + Se_Briar_R_Mark.
        private static St_Briar_R CreateR()
        {
            BriarRSettings s = BriarR.S;
            var muted = new List<string>();
            void Mute(GameObject fx)
            {
                if (fx == null) return;
                foreach (DewAudioSource a in fx.GetComponentsInChildren<DewAudioSource>(true)) a.enabled = false;
                muted.Add($"{fx.name}({BriarVfx.StripVisuals(fx)})");
            }

            // Missile: Death Mark's spike, visuals and sounds off, ours in its flight slot.
            Ai_Briar_R_Missile mis = CloneAs<Ai_Briar_R_Missile>(DewResources.GetByShortTypeName<AbilityInstance>(BriarR.SourceMissile), typeof(StandardProjectile), RMissileAssetId);
            foreach (GameObject fx in new[] { mis.effectOnFly, mis.effectOnEntity, mis.effectOnComplete, mis.effectOnDissipate, mis.fxAmpGain, mis.fxAmpLoss, mis.startEffect, mis.startEffectNoStop, mis.endEffect }.Where(g => g != null).Distinct()) Mute(fx);
            if (mis.effectOnFly == null)
            {
                var slot = new GameObject("Briar_R_Fly");
                slot.transform.SetParent(mis.transform, false);
                mis.effectOnFly = slot;
            }
            GameObject fly = BriarVfx.AddNetworkedEffect(mis.effectOnFly, BriarRFx.Missile, false);
            if (fly != null) fly.AddComponent<FxShrinkOnStop>().duration = 0.2f; // hit: the gem shrinks away at once
            BriarLog.Info($"Ai_Briar_R_Missile from {BriarR.SourceMissile}: speed {mis.initialSpeed}->{mis.targetSpeed}, mode {mis.mode}, end {mis.endDistance}m, radius {mis.collisionRadius}m");
            Register(GuidPrefix + "r.missile.v1", mis.name, typeof(Ai_Briar_R_Missile), mis.gameObject, RMissileAssetId);

            // Mark: Death Mark's marked status effect (replicated), its tether and blink FX off.
            Se_Briar_R_Mark mark = CloneAs<Se_Briar_R_Mark>(DewResources.GetByShortTypeName<StatusEffect>(BriarR.SourceMark), typeof(StatusEffect), RMarkAssetId);
            if (mark.beam != null) mark.beam.enabled = false;
            Mute(mark.fxBlinkOnCaster);
            foreach (GameObject fx in new[] { mark.startEffect, mark.startEffectNoStop, mark.endEffect }.Where(g => g != null).Distinct()) Mute(fx);
            Register(GuidPrefix + "r.mark.v1", mark.name, typeof(Se_Briar_R_Mark), mark.gameObject, RMarkAssetId);

            // Controller: a game instance with a dash (Mist's Q), emptied.
            AbilityInstance srcAi = DewResources.GetByShortTypeName<AbilityInstance>(BriarR.SourceInstance) ?? DewResources.GetByShortTypeName<AbilityInstance>(BriarR.SourceInstanceFallback);
            Ai_Briar_R ai = CloneAs<Ai_Briar_R>(srcAi, typeof(AbilityInstance), RInstanceAssetId);
            foreach (GameObject fx in new[] { ai.startEffect, ai.startEffectNoStop, ai.endEffect }.Where(g => g != null).Distinct()) Mute(fx);
            foreach (Transform child in ai.transform) Mute(child.gameObject);
            Register(GuidPrefix + "r.instance.v1", ai.name, typeof(Ai_Briar_R), ai.gameObject, RInstanceAssetId);

            // Animations (our DewAnimationClips, registered by guid for the animation RPC; BriarAnimations plays Briar's clips).
            BriarR.AnimCastIn = MakeRAnimClip("briar_r_castin", "spell4_cast_in", Mathf.Max(0.1f, s.castTime), 1f);
            BriarR.AnimKick = MakeRAnimClip("briar_r_kick", "Spell4_Cast_torun0", 0f, 0.45f);
            BriarR.AnimTransform = MakeRAnimClip("briar_r_transform", "Spell4_Transform", Mathf.Max(0.1f, s.transformTime), 1f);
            BriarR.AnimDash = MakeRAnimClip("briar_r_dash", "spell4_dash_enter", 0f, 1f);
            BriarR.AnimLand = MakeRAnimClip("briar_r_land", "spell4_dash_exit", 0f, 1f);

            // Trigger.
            St_Briar_R st = CloneAs<St_Briar_R>(DewResources.GetByShortTypeName<SkillTrigger>(BriarR.SourceTrigger), typeof(SkillTrigger), RTriggerAssetId);
            st.rarity = Rarity.Character;   // hero skill: never offered as a memory
            st.excludeFromPool = true;
            st.type = SkillType.Ultimate;
            MethodInfo clone = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo cd = typeof(TriggerConfig).GetField("_cooldownTime", BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo mana = typeof(TriggerConfig).GetField("_manaCost", BindingFlags.Instance | BindingFlags.NonPublic);
            TriggerConfig c0 = st.configs[0];
            BriarLog.Info($"St_Briar_R from {BriarR.SourceTrigger}: {st.configs.Length} config(s), castMethod={c0.castMethod.type} len={c0.castMethod._length} width={c0.castMethod._width}, " +
                          $"cooldown={c0.cooldownTime}s, channel={c0.channel?.duration}s, spawns {c0.spawnedInstanceRef.typeName}, startAnim={c0.startAnim?.name}, endAnim={c0.endAnim?.name}");
            foreach (TriggerConfig c in st.configs) Mute(c.effectOnCast);
            foreach (GameObject fx in new[] { st.startEffect, st.endEffect }.Where(g => g != null).Distinct()) Mute(fx);
            c0.spawnedInstanceRef = new AssetRef<AbilityInstance>(ai);
            c0.appliedStatusEffectRef = null;
            c0.effectOnCast = null;
            c0.startAnim = BriarR.AnimCastIn;
            c0.endAnim = BriarR.AnimKick;
            c0.unstoppableWhileCasting = true;    // LoL: the cast time is not interrupted by crowd control
            c0.channel = new TriggerChannelData { duration = Mathf.Max(0.05f, s.castTime), blockedActions = Channel.BlockedAction.Everything };
            c0.castMethod = new CastMethodData { type = CastMethodType.Arrow, _length = Mathf.Max(1f, Mathf.Min(s.range, s.indicatorLength)), _width = s.width };
            c0.startCharges = 1;
            mana?.SetValue(c0, 0f);               // LoL cost is Health (Ai_Briar_R)
            Sprite icon = BriarModel.GetIcon("briarr");
            if (icon != null) c0.triggerIcon = icon;
            var configs = new List<TriggerConfig> { c0 };
            for (int i = 1; i <= 2; i++) // 1 = busy, 2 = Hematomania: never cast (St_Briar_R.CanBeCast)
            {
                TriggerConfig c = (TriggerConfig)clone.Invoke(c0, null);
                c.castMethod = new CastMethodData { type = CastMethodType.None };
                c.spawnedInstanceRef = default;
                c.startAnim = c.endAnim = null;
                c.effectOnCast = null;
                c.channel = new TriggerChannelData { duration = 0f, blockedActions = Channel.BlockedAction.None };
                cd?.SetValue(c, 0f);
                c.startCharges = 1;
                configs.Add(c);
            }
            st.configs = configs.ToArray();
            BriarLog.Info($"St_Briar_R ready: icon={(icon != null ? icon.name : "Shell's")}, stock FX off: {(muted.Count == 0 ? "none" : string.Join(", ", muted))}");
            Register(GuidPrefix + "r.trigger.v1", st.name, typeof(St_Briar_R), st.gameObject, RTriggerAssetId);
            return st;
        }

        // Settings changed in game: cast time, aim indicator and transformation follow.
        public static void RefreshRConfig()
        {
            St_Briar_R st = RPrefab;
            if (st == null || st.configs == null || st.configs.Length == 0) return;
            BriarRSettings s = BriarR.S;
            TriggerConfig c0 = st.configs[0];
            c0.channel = new TriggerChannelData { duration = Mathf.Max(0.05f, s.castTime), blockedActions = Channel.BlockedAction.Everything };
            c0.castMethod = new CastMethodData { type = CastMethodType.Arrow, _length = Mathf.Max(1f, Mathf.Min(s.range, s.indicatorLength)), _width = s.width };
            SetDuration(BriarR.AnimCastIn, Mathf.Max(0.1f, s.castTime));
            SetDuration(BriarR.AnimTransform, Mathf.Max(0.1f, s.transformTime));
        }

        private static void SetDuration(DewAnimationClip c, float d)
        {
            if (c?.entries == null) return;
            foreach (DewAnimationEntry e in c.entries) if (e != null) e.duration = d;
            BriarAnimations.Clear(); // converted copies keep the old duration
        }

        // A DewAnimationClip of ours with Briar's clip (duration 0 = the clip's own length), registered by guid
        // (ILinkedByGuid.resourceId) so the animation RPC finds it on every machine.
        private static DewAnimationClip MakeRAnimClip(string name, string briarClip, float duration, float walkPart)
        {
            var c = ScriptableObject.CreateInstance<DewAnimationClip>();
            c.name = name;
            c.hideFlags = HideFlags.HideAndDontSave;
            c.overrideWalk = DewAnimationClip.OverrideWalkBehavior.Full;
            c.overrideWalkNormalizedDuration = walkPart;
            c.hideWeaponOnHeroes = true;
            c.onlyUpperBody = false;
            AnimationClip raw = BriarModel.Clip(briarClip);
            float len = raw != null ? raw.length : 1f;
            c.entries = new[] { new DewAnimationEntry { rawClip = raw, trimRange = new Vector2(0f, len), duration = duration > 0f ? duration : len } };
            if (raw == null) BriarLog.Warn($"R animation: clip {briarClip} missing in briar.bundle (tools/build-assets)");
            string guid = GuidPrefix + "anim." + name + ".v1";
            c.resourceId = guid;
            Register(guid, name, typeof(DewAnimationClip), c, 0);
            _rAnims.Add(c);
            return c;
        }

        private static readonly List<DewAnimationClip> _rAnims = new List<DewAnimationClip>();

        private static void DestroyRAnims()
        {
            foreach (DewAnimationClip c in _rAnims) if (c != null) Object.Destroy(c);
            _rAnims.Clear();
            BriarR.AnimCastIn = BriarR.AnimKick = BriarR.AnimTransform = BriarR.AnimDash = BriarR.AnimLand = null;
        }
    }

    // ---------------------------------------------------------------- texts (same format as Q/W)
    internal static partial class BriarTexts
    {
        public const string RKey = "Briar_R";

        private static void EnsureRText(PerLanguageLocalizationData d)
        {
            if (d?.skills == null || d.skills.ContainsKey(RKey)) return;
            RegisterRFields();
            d.skills[RKey] = BuildRText();
            if (!_injected.Contains(d.skills)) _injected.Add(d.skills);
        }

        public static void RefreshRText()
        {
            foreach (Dictionary<string, SkillData> skills in _injected)
                if (skills != null && skills.ContainsKey(RKey)) skills[RKey] = BuildRText();
        }

        private static SkillData BuildRText()
        {
            BriarRSettings s = BriarR.S;
            string Y(string t) => "<color=yellow>" + t + "</color>";
            string N(float v) => v.ToString("0.##");
            List<LocaleNode> Main()
            {
                var n = new List<LocaleNode>();
                void T(string t) => n.Add(new LocaleNode { type = LocaleNodeType.Text, textData = t });
                void E(string f, string fmt) => n.Add(Expr("St_Briar_R::" + f, fmt));
                if (s.healthCostPercent > 0f) T($"Costs {N(s.healthCostPercent)}% of current {Y("Health")}. ");
                T($"{Y("Briar")} kicks her hemolith forward, marking the first enemy hit as her prey. She then becomes {Y("Unstoppable")}, " +
                  $"dashes to it and explodes on arrival, dealing ");
                E("rDamage", "#,##0");
                T($" {Y("magic damage")} to it and nearby enemies");
                if (s.fearDuration > 0f) T($" and {Y("fearing")} the others for {N(s.fearDuration)} seconds");
                T($". She then enters {Y("Hematomania")}: all the effects of {Y("Blood Frenzy")}, plus ");
                E("rLifeSteal", "P0");
                T($" {Y("Life Steal")}, ");
                E("rMoveSpeed", "P0");
                T($" more {Y("Movement Speed")} and {Y("Armor")} equal to {N(s.armorAdPercent)}% of her {Y("Attack Damage")}. " +
                  $"She attacks her prey first, wherever it is, until it or she dies. {Y("Chilling Scream")} ends {Y("Hematomania")}.");
                return n;
            }
            List<LocaleNode> Locked(string what)
            {
                var n = new List<LocaleNode> { new LocaleNode { type = LocaleNodeType.Text, textData = what } };
                return n;
            }
            var data = new SkillData { memory = "Briar never lets her prey go.", configs = new List<SkillConfigData>() };
            data.configs.Add(new SkillConfigData { name = "Certain Death", description = Main(), shortDescription = "Mark the first enemy hit, dash to it, explode, then frenzy on it until death." });
            data.configs.Add(new SkillConfigData { name = "Certain Death", description = Locked($"{Y("Briar")} is on her way to her prey."), shortDescription = "Hunting the prey." });
            data.configs.Add(new SkillConfigData { name = "Hematomania", description = Locked($"{Y("Hematomania")}: {Y("Briar")} hunts her prey until it or she dies. {Y("Chilling Scream")} ends it."), shortDescription = "Hunting the prey until death." });
            return data;
        }

        private static bool _rFieldsRegistered;
        private static void RegisterRFields()
        {
            if (_rFieldsRegistered) return;
            try
            {
                var dict = HarmonyLib.AccessTools.Field(typeof(DewLocalizationBuildData), "_fieldInfos").GetValue(DewLocalization.buildData) as Dictionary<string, DewFieldInfo>;
                if (dict == null) { BriarLog.Warn("R text: no fieldInfos (values will show as errors)"); return; }
                foreach (string f in new[] { "rDamage", "rLifeSteal", "rMoveSpeed", "rCooldown" })
                {
                    FieldInfo fi = typeof(St_Briar_R).GetField(f);
                    dict["St_Briar_R::" + f] = new DewFieldInfo { requiresTarget = false, valueGetters = new System.Func<object, object>[] { _ => fi.GetValue(null) }, isProperty = false };
                }
                _rFieldsRegistered = true;
            }
            catch (System.Exception e) { BriarLog.Error("R text: field registration failed", e); }
        }
    }
}
