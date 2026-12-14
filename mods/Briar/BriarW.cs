// Briar's W, "Blood Frenzy" / recast "Snack Attack" (raw LoL mechanics), as a common MEMORY: found in the run
// pool by any Traveler, equipped in the W or E slot (user's choice, 2026-12-13). Global namespace (Type.Name).
// Works for every hero: attacks are hooked in Actor.DoBasicAttackHit (Patch_Actor_DoBasicAttackHit below);
// Briar's own frenzy animations and frenzy mesh are only used when the wielder has Briar's model.
//
// State = St_Briar_W.currentConfigIndex (a SyncVar of the game, so every machine knows it, no new network code):
//   0 = ready: cast = Blood Frenzy: costs % current HP, short dash in the aimed direction, then frenzy if an enemy
//       is within the search radius on arrival (otherwise the cooldown starts at once).
//   1 = frenzy: +attack speed, +move speed, attacks deal X% damage and cleave around the target (cleave applies no
//       bleed). Briar chases and attacks the nearest enemy (server: Control.Attack), player move/attack inputs are
//       ignored (ControlManager patches). Ends after the duration or when no enemy is left in the radius.
//       Cast again = Snack Attack -> state 2.
//   2 = Snack Attack pending: the next frenzied attack is empowered (bonus damage + % missing HP, heal % of the
//       damage, animation Spell2_Attack) and ends the frenzy (setting).
// Frenzy end -> state 0, cooldown starts (LoL starts it when the frenzy ends).
// Animations (every machine, local): run = Run_Frenzya while frenzied, attacks = Attack1/2/3_Frenzy in turn,
// crit = Crit_Frenzy, Snack = Spell2_Attack (BriarAnimations, BriarW.ClientTick).
// Every number: BriarWSettings (mod settings menu). Co-op: frenzy chase is driven by the server; a remote
// client's own movement is client-side in this game, so only the host is fully supported for now.

using System.Collections.Generic;
using System.Text;
using BriarMod;
using HarmonyLib;
using Mirror;
using UnityEngine;

public class St_Briar_W : SkillTrigger
{
    public static ScalingValue wAttackSpeed;   // % bonus attack speed
    public static ScalingValue wMoveSpeed;     // % bonus move speed
    public static ScalingValue wAttackDamage;  // fraction of normal attack damage while frenzied
    public static ScalingValue wSnackDamage;   // Snack Attack bonus damage (AD)
    public static ScalingValue wSnackHeal;     // fraction of Snack damage healed
    public static ScalingValue wCooldown;      // seconds

    public override float GetCooldownTimeOffset(int configIndex)
    {
        if (configIndex != 0) return 0f;
        return Mathf.Max(0f, wCooldown.GetValue(level, 0f, 0f, 0f, 0f, 0f)) - configs[0].cooldownTime;
    }

    // Cooldown and charge are handled by BriarW (cooldown starts when the frenzy ends).
    public override void OnCastCompleteSetCooldownTime(int configIndex, CastInfo info) { }
    public override void OnCastCompleteSetCharge(int configIndex, CastInfo info) { }

    public override AbilityInstance OnCastComplete(int configIndex, CastInfo info)
    {
        AbilityInstance ai = base.OnCastComplete(configIndex, info);
        if (isServer)
        {
            try { BriarW.OnCast(this, configIndex, info); }
            catch (System.Exception e) { BriarLog.Error("W cast failed", e); }
        }
        return ai;
    }
}

namespace BriarMod
{
    public class BriarWSettings : ModConfig
    {
        [Header("Blood Frenzy (souvenir commun, W ou E)")]
        [LabelText("Coût : % des PV actuels")] [Description("LoL : 5. Ne tue jamais.")]
        public float healthCostPercent = 5f;
        [LabelText("Distance du bond (m)")] [Description("LoL : bond court (~300 unités)")]
        public float dashDistance = 3f;
        [LabelText("Durée du bond (s)")]
        public float dashDuration = 0.25f;
        [LabelText("Durée de la frénésie (s)")] [Description("LoL : 5")]
        public float frenzyDuration = 5f;
        [LabelText("Rayon de recherche des cibles (m)")] [Description("Frénésie : cible la plus proche dans ce rayon ; aucune = fin. LoL : 1000 unités")]
        public float searchRadius = 10f;
        [LabelText("Vitesse d'attaque bonus au niveau 1 (%)")] [Description("LoL : 55")]
        public float attackSpeedLevel1 = 55f;
        [LabelText("Vitesse d'attaque : gain par niveau (%)")] [Description("LoL : +10 par rang (55 -> 95)")]
        public float attackSpeedPerLevel = 10f;
        [LabelText("Vitesse de déplacement bonus au niveau 1 (%)")] [Description("LoL : 24")]
        public float moveSpeedLevel1 = 24f;
        [LabelText("Vitesse de déplacement : gain par niveau (%)")] [Description("LoL : +9 par rang (24 -> 60)")]
        public float moveSpeedPerLevel = 9f;
        [LabelText("Dégâts des attaques en frénésie au niveau 1 (%)")] [Description("% des dégâts normaux. LoL : 60 % de l'AD")]
        public float attackDamageLevel1 = 60f;
        [LabelText("Dégâts en frénésie : gain par niveau (%)")] [Description("LoL : +10 par rang (60 -> 100)")]
        public float attackDamagePerLevel = 10f;
        [LabelText("Rayon de la zone autour de la cible (m)")] [Description("Dégâts physiques autour de la cible, sans saignement. 0 = aucun")]
        public float cleaveRadius = 2.5f;
        [LabelText("Temps de recharge au niveau 1 (s)")] [Description("Commence à la fin de la frénésie. LoL : 14")]
        public float cooldownLevel1 = 14f;
        [LabelText("Temps de recharge : gain par niveau (s)")] [Description("LoL : -1 par rang (14 -> 10)")]
        public float cooldownPerLevel = -1f;

        [Header("Snack Attack (recast du W)")]
        [LabelText("Dégâts bonus au niveau 1")] [Description("LoL : 5")]
        public float snackDamageLevel1 = 5f;
        [LabelText("Dégâts bonus : gain par niveau")] [Description("LoL : +15 par rang (5 -> 65)")]
        public float snackDamagePerLevel = 15f;
        [LabelText("Dégâts bonus : % de l'attaque")] [Description("LoL : 5")]
        public float snackDamageAdPercent = 5f;
        [LabelText("% des PV manquants de la cible")] [Description("LoL : 9")]
        public float snackMissingHpPercent = 9f;
        [LabelText("% des PV manquants : bonus par 100 d'attaque")] [Description("LoL : 2,5 (par 100 AD bonus)")]
        public float snackMissingHpPer100Ad = 2.5f;
        [LabelText("Multiplicateur contre les monstres (%)")] [Description("LoL : 110 (non-champions)")]
        public float snackMonsterMultiplier = 110f;
        [LabelText("Plafond de la partie PV manquants")] [Description("Contre les monstres. LoL : 400")]
        public float snackMissingHpCap = 400f;
        [LabelText("Soin au niveau 1 (% des dégâts)")] [Description("LoL : 24")]
        public float snackHealLevel1 = 24f;
        [LabelText("Soin : gain par niveau (%)")] [Description("LoL : +4 par rang (24 -> 40)")]
        public float snackHealPerLevel = 4f;
        [LabelText("Snack Attack met fin à la frénésie")]
        public bool snackEndsFrenzy = true;
    }

    // Who started a frenzy and its own rules. Blood Frenzy (W) builds one in TryStartFrenzy; Certain Death (R,
    // BriarR.cs) builds another for its empowered frenzy, Hematomania: same frenzy code, other parameters.
    public sealed class FrenzySource
    {
        public string name = "Blood Frenzy";       // for the log
        public SkillTrigger skill;                 // actor of the cleave damage, gets the essences' damage events
        public System.Func<int> level;             // Blood Frenzy values (attack speed, damage...) at this level
        public float duration;                     // seconds; <= 0 = no time limit
        public float searchRadius;                 // nearest enemy within this radius
        public Entity priority;                    // attacked first, at any distance, while it can be attacked (R mark)
        public bool endWithoutTarget = true;       // W: ends when no enemy is left; R: waits
        public bool endWhenPriorityDies;           // R: the mark goes with its target
        public float idleTimeout;                  // > 0: ends after this long without a frenzied hit (safety, R)
        public float lifeSteal;                    // fraction of basic attack damage healed (R)
        public System.Action<Hero, StatBonus> extraBonus; // fills a second bonus, refreshed every 0.5 s (R: armor, speed)
        public System.Action<Hero, string> onEnd;  // called after the frenzy ended (R: mark, state)
        public bool isW => skill is St_Briar_W;
    }

    public static class BriarW
    {
        public static BriarWSettings S = new BriarWSettings();
        public const int Ready = 0, Frenzy = 1, SnackPending = 2;

        // w = the Blood Frenzy memory tied to this frenzy: the one that started it, or the one cast during Hematomania
        // (LoL: no extra bonus, but Snack Attack can be used; both end with Hematomania).
        private class State
        {
            public FrenzySource src; public St_Briar_W w; public float endTime; public Entity target;
            public StatBonus bonus, extra; public System.Action<EventInfoDamage> onDeal; public float lastHit, nextRefresh;
        }

        // Essences socketed in the memory only see damage dealt by the memory itself (Gem: skill.ActorEvent_OnDealDamage).
        // Frenzied basic attacks belong to the attack ability, so while one hits (Patch_Actor_DoBasicAttackHit sets
        // this) its damage event is forwarded to the frenzy's skill: its essences proc on frenzy attacks.
        internal static SkillTrigger ForwardTo;
        private static readonly Dictionary<Hero, State> Active = new Dictionary<Hero, State>();

        public static void Apply(BriarWSettings settings)
        {
            S = settings ?? new BriarWSettings();
            St_Briar_W.wAttackSpeed = BriarQTuning.Leveled(S.attackSpeedLevel1 / 100f, S.attackSpeedPerLevel / 100f);
            St_Briar_W.wMoveSpeed = BriarQTuning.Leveled(S.moveSpeedLevel1 / 100f, S.moveSpeedPerLevel / 100f);
            St_Briar_W.wAttackDamage = BriarQTuning.Leveled(S.attackDamageLevel1 / 100f, S.attackDamagePerLevel / 100f);
            St_Briar_W.wSnackDamage = BriarQTuning.Leveled(S.snackDamageLevel1, S.snackDamagePerLevel, ad: S.snackDamageAdPercent / 100f);
            St_Briar_W.wSnackHeal = BriarQTuning.Leveled(S.snackHealLevel1 / 100f, S.snackHealPerLevel / 100f);
            St_Briar_W.wCooldown = BriarQTuning.Leveled(S.cooldownLevel1, S.cooldownPerLevel);
            BriarTexts.RefreshWText();
            BriarLog.Info($"W settings: frenzy {S.frenzyDuration}s, radius {S.searchRadius}m, AS +{S.attackSpeedLevel1}%(+{S.attackSpeedPerLevel}), " +
                          $"MS +{S.moveSpeedLevel1}%(+{S.moveSpeedPerLevel}), dmg {S.attackDamageLevel1}%(+{S.attackDamagePerLevel}), cleave {S.cleaveRadius}m, " +
                          $"cd {S.cooldownLevel1}({S.cooldownPerLevel:+0.##;-0.##}), snack {S.snackDamageLevel1}(+{S.snackDamagePerLevel}) +{S.snackMissingHpPercent}% missing HP, heal {S.snackHealLevel1}%(+{S.snackHealPerLevel})");
        }

        // The memory in the W or E slot (null if the hero doesn't have it).
        public static St_Briar_W WOf(Entity e)
        {
            if (!(e is Hero h) || h.Skill == null) return null;
            return h.Skill.W as St_Briar_W ?? h.Skill.E as St_Briar_W;
        }
        public static int StateOf(Entity e) { St_Briar_W w = WOf(e); return w != null ? w.currentConfigIndex : Ready; }
        // Every machine (synced states): W frenzy / Snack pending, or R's Hematomania (St_Briar_R.currentConfigIndex).
        public static bool IsFrenzied(Entity e) => StateOf(e) != Ready || BriarR.IsHematomania(e);
        // Attack animation mode (BriarAnimations): W state, else frenzy while in Hematomania.
        public static int AnimModeOf(Entity e) { int s = StateOf(e); return s != Ready ? s : BriarR.IsHematomania(e) ? Frenzy : Ready; }
        public static bool IsActive(Hero hero) => hero != null && Active.ContainsKey(hero);
        public static FrenzySource SourceOf(Hero hero) => hero != null && Active.TryGetValue(hero, out State st) ? st.src : null;

        // ---------------------------------------------------------------- server

        public static void OnCast(St_Briar_W w, int configIndex, CastInfo info)
        {
            Hero hero = w.owner as Hero;
            if (hero == null) return;
            if (configIndex == Ready)
            {
                if (S.healthCostPercent > 0f && hero.currentHealth > 1f)
                    hero.Status.SetHealth(Mathf.Max(1f, hero.currentHealth * (1f - S.healthCostPercent / 100f)));
                Vector3 dir = Quaternion.Euler(0f, info.angle, 0f) * Vector3.forward;
                if (info.point != default) { Vector3 d = info.point - hero.position; d.y = 0f; if (d.sqrMagnitude > 0.01f) dir = d.normalized; }
                Vector3 dest = hero.position + dir * S.dashDistance;
                BriarLog.Info($"W Blood Frenzy cast (lvl {w.level}): dash {S.dashDistance}m");
                BriarWVfx.OnCast(hero);
                if (S.dashDistance > 0.05f)
                {
                    hero.Control.StartDisplacement(new DispByDestination
                    {
                        destination = dest, duration = Mathf.Max(0.05f, S.dashDuration), ease = DewEase.EaseOutQuad,
                        isFriendly = true, rotateForward = true, isCanceledByCC = false, canGoOverTerrain = false,
                        onFinish = () => TryStartFrenzy(hero, w), onCancel = () => TryStartFrenzy(hero, w)
                    });
                }
                else TryStartFrenzy(hero, w);
            }
            else if (configIndex == Frenzy)
            {
                w.currentConfigIndex = SnackPending;
                BriarLog.Info("W Snack Attack: next frenzied attack is empowered");
            }
        }

        private static void TryStartFrenzy(Hero hero, St_Briar_W w)
        {
            if (hero.IsNullInactiveDeadOrKnockedOut() || w == null) return;
            if (Active.TryGetValue(hero, out State cur))
            {
                // Blood Frenzy cast during Hematomania (R): no extra bonus, does not replace it, but Snack Attack can be
                // used; the memory goes back to ready (and its cooldown starts) when Hematomania ends.
                if (!cur.src.isW && cur.w == null)
                {
                    cur.w = w;
                    w.SetCharge(Frenzy, 1);
                    w.currentConfigIndex = Frenzy;
                    w.fillAmount = 1f;
                    BriarLog.Info($"W cast during {cur.src.name}: no extra bonus, Snack Attack available until it ends");
                }
                return;
            }
            Entity target = FindTarget(hero, null, null, S.searchRadius);
            if (target == null) { BriarLog.Info("W: no enemy in range after the dash -> no frenzy"); StartCooldown(w); return; }
            St_Briar_W wRef = w;
            var src = new FrenzySource { name = "Blood Frenzy", skill = w, level = () => wRef != null ? wRef.level : 1, duration = S.frenzyDuration, searchRadius = S.searchRadius };
            if (StartFrenzy(hero, src, target))
            {
                w.SetCharge(Frenzy, 1);
                w.currentConfigIndex = Frenzy;
                w.fillAmount = 1f;
            }
        }

        // Starts a frenzy on the server (W, or R's Hematomania). A frenzy already running: W never replaces one;
        // R replaces Blood Frenzy (LoL: "gaining Hematomania while Blood Frenzy is active overrides it").
        public static bool StartFrenzy(Hero hero, FrenzySource src, Entity firstTarget)
        {
            if (hero.IsNullInactiveDeadOrKnockedOut() || src == null || src.skill == null) return false;
            if (Active.TryGetValue(hero, out State old))
            {
                if (src.isW) return false;
                End(hero, "replaced by " + src.name);
            }
            int lvl = Mathf.Max(1, src.level != null ? src.level() : 1);
            var st = new State
            {
                src = src, w = src.skill as St_Briar_W, target = firstTarget, lastHit = Time.time,
                endTime = src.duration > 0f ? Time.time + src.duration : float.PositiveInfinity
            };
            st.bonus = new StatBonus
            {
                attackSpeedPercentage = St_Briar_W.wAttackSpeed.GetValue(lvl, hero) * 100f,
                movementSpeedPercentage = St_Briar_W.wMoveSpeed.GetValue(lvl, hero) * 100f
            };
            hero.Status.AddStatBonus(st.bonus);
            if (src.extraBonus != null)
            {
                st.extra = new StatBonus();
                src.extraBonus(hero, st.extra);
                hero.Status.AddStatBonus(st.extra);
            }
            SkillTrigger fwd = src.skill;
            Hero h = hero;
            st.onDeal = info =>
            {
                if (ForwardTo != fwd || fwd == null) return; // only frenzied basic attacks (set by the hit patch)
                fwd.ActorEvent_OnDealDamage?.Invoke(info);
                if (src.lifeSteal > 0f && info.damage.amount > 0f && !h.IsNullInactiveDeadOrKnockedOut())
                    fwd.Heal(info.damage.amount * src.lifeSteal).Dispatch(h); // life steal (R), amplified by the passive
            };
            hero.ActorEvent_OnDealDamage += st.onDeal;
            Active[hero] = st;
            if (firstTarget != null) hero.Control.Attack(firstTarget, true);
            BriarLog.Info($"{src.name} frenzy start (lvl {lvl}) on {(firstTarget != null ? firstTarget.GetType().Name : "nothing")}: AS +{st.bonus.attackSpeedPercentage:0}%, " +
                          $"MS +{st.bonus.movementSpeedPercentage + (st.extra != null ? st.extra.movementSpeedPercentage : 0f):0}%" +
                          (st.extra != null ? $", armor +{st.extra.armorFlat:0}" : "") + (src.lifeSteal > 0f ? $", life steal {src.lifeSteal * 100f:0}%" : "") +
                          $", {(src.duration > 0f ? src.duration + "s" : "no time limit")}");
            return true;
        }

        public static void End(Hero hero, string why)
        {
            if (hero == null || !Active.TryGetValue(hero, out State st)) return;
            Active.Remove(hero);
            if (st.bonus != null) hero.Status.RemoveStatBonus(st.bonus);
            if (st.extra != null) hero.Status.RemoveStatBonus(st.extra);
            if (st.onDeal != null) hero.ActorEvent_OnDealDamage -= st.onDeal;
            if (!hero.IsNullInactiveDeadOrKnockedOut()) hero.Control.Attack(null, false);
            // W's own frenzy, or W cast during Hematomania: back to ready, cooldown starts (LoL: when the frenzy ends).
            if (st.w != null && (st.src.isW || st.w.currentConfigIndex != Ready)) { st.w.fillAmount = 0f; st.w.currentConfigIndex = Ready; StartCooldown(st.w); }
            BriarLog.Info($"{st.src.name} frenzy end ({why})");
            try { st.src.onEnd?.Invoke(hero, why); }
            catch (System.Exception e) { BriarLog.Error("frenzy end callback failed", e); }
        }

        private static void StartCooldown(St_Briar_W w)
        {
            w.SetCharge(Ready, 0);
            w.SetCooldownTime(Ready, w.GetMaxCooldownTime(Ready, scaled: false), scaled: false);
        }

        public static void ResetCooldown(St_Briar_W w)
        {
            w.SetCooldownTime(Ready, 0f);
            w.SetCharge(Ready, 1);
        }

        // A marked target (R) that can be attacked: any distance.
        private static bool Attackable(Hero hero, Entity e)
        {
            if (e == null || e.IsNullInactiveDeadOrKnockedOut() || hero.GetRelation(e) != EntityRelation.Enemy) return false;
            AbilityTrigger atk = hero.Ability.attackAbility;
            return atk == null || atk.currentConfig.targetValidator == null || atk.currentConfig.targetValidator.Evaluate(hero, e);
        }

        // Priority target first (R mark, any distance), then the nearest enemy (the attack's own target rules) within
        // the radius; keeps the current one while valid.
        private static Entity FindTarget(Hero hero, Entity current, Entity priority, float r)
        {
            if (priority != null && Attackable(hero, priority)) return priority;
            if (current != null && current != priority && !current.IsNullInactiveDeadOrKnockedOut() && hero.GetRelation(current) == EntityRelation.Enemy
                && (current.position - hero.position).sqrMagnitude <= r * r) return current;
            AbilityTrigger atk = hero.Ability.attackAbility;
            if (atk == null) return null;
            List<Entity> list = DewPhysics.OverlapCircleAllEntities(out var handle, hero.position, r, atk.currentConfig.targetValidator, hero);
            Entity best = null; float bestD = float.MaxValue;
            foreach (Entity e in list)
            {
                if (e == null || e.IsNullInactiveDeadOrKnockedOut() || hero.GetRelation(e) != EntityRelation.Enemy) continue;
                float d = (e.position - hero.position).sqrMagnitude;
                if (d < bestD) { bestD = d; best = e; }
            }
            handle.Return();
            return best;
        }

        public static void Tick()
        {
            if (!NetworkServer.active) { Active.Clear(); return; }
            if (Active.Count == 0) return;
            List<Hero> end = null; List<string> why = null;
            foreach (KeyValuePair<Hero, State> kv in Active)
            {
                Hero hero = kv.Key; State st = kv.Value; FrenzySource src = st.src;
                string reason = null;
                if (hero == null || hero.IsNullInactiveDeadOrKnockedOut()) reason = "hero gone";
                else if (src.isW ? WOf(hero) != st.w : (st.w != null && WOf(hero) != st.w) || !BriarR.Owns(hero, src.skill)) reason = "skill changed";
                else if (Time.time >= st.endTime) reason = "duration";
                else if (src.endWhenPriorityDies && (src.priority == null || src.priority.IsNullInactiveDeadOrKnockedOut())) reason = "mark gone";
                else if (src.idleTimeout > 0f && Time.time - st.lastHit > src.idleTimeout) reason = $"no hit for {src.idleTimeout:0}s";
                else
                {
                    if (src.isW && st.w != null) st.w.fillAmount = Mathf.Clamp01((st.endTime - Time.time) / Mathf.Max(0.01f, src.duration)); // golden ring = time left (synced)
                    if (st.extra != null && Time.time >= st.nextRefresh) // R: armor follows the attack damage
                    {
                        st.nextRefresh = Time.time + 0.5f;
                        src.extraBonus(hero, st.extra);
                    }
                    Entity t = FindTarget(hero, st.target, src.priority, src.searchRadius);
                    if (t == null) { if (src.endWithoutTarget) reason = "no target"; }
                    else if (t != st.target || hero.Control.attackTarget != t)
                    {
                        st.target = t;
                        hero.Control.Attack(t, true);
                    }
                }
                if (reason != null) { (end ??= new List<Hero>()).Add(hero); (why ??= new List<string>()).Add(reason); }
            }
            if (end != null) for (int i = 0; i < end.Count; i++) End(end[i], why[i]);
        }

        public static void Clear()
        {
            foreach (Hero h in new List<Hero>(Active.Keys)) { try { End(h, "unload"); } catch { } }
            BriarWVfx.Clear();
            Active.Clear();
        }

        // Called by Ai_Briar_Attack.OnHit on the server, before the hit is dealt. Returns the damage multiplier.
        private static int LevelOf(State st) => Mathf.Max(1, st.src.level != null ? st.src.level() : 1);

        public static float BeforeAttackHit(Entity caster, bool isMain)
        {
            if (!(caster is Hero hero) || !Active.TryGetValue(hero, out State st)) return 1f;
            return St_Briar_W.wAttackDamage.GetValue(LevelOf(st), hero);
        }

        // The skill that gets the essences' damage events of a frenzied hit (null = not frenzied on the server).
        public static SkillTrigger ForwardTarget(Entity e) => e is Hero h && Active.TryGetValue(h, out State st) ? st.src.skill : null;

        // After the main hit of a frenzied attack: cleave (no bleed), then Snack Attack if pending.
        public static void AfterAttackHit(Entity caster, Entity target, bool isMain)
        {
            if (!isMain || !(caster is Hero hero) || !Active.TryGetValue(hero, out State st)) return;
            st.lastHit = Time.time;
            SkillTrigger actor = st.src.skill;
            if (actor == null) return;
            float mult = St_Briar_W.wAttackDamage.GetValue(LevelOf(st), hero);
            float attackDmg = hero.Status.attackDamage * mult;
            BriarWVfx.OnZone(hero, target);

            if (S.cleaveRadius > 0f)
            {
                List<Entity> list = DewPhysics.OverlapCircleAllEntities(out var handle, target.position, S.cleaveRadius);
                int n = 0;
                BriarPassive.SuppressStacks = true;
                try
                {
                    foreach (Entity e in list)
                    {
                        if (e == null || e == target || e.IsNullInactiveDeadOrKnockedOut() || hero.GetRelation(e) != EntityRelation.Enemy) continue;
                        actor.PhysicalDamage(attackDmg, 0.5f).Dispatch(e); // from the memory (or R): its essences see it
                        BriarWVfx.OnCleaved(hero, e);
                        n++;
                    }
                }
                finally { BriarPassive.SuppressStacks = false; handle.Return(); }
                if (n > 0) BriarLog.Info($"W cleave: {n} enemies around {target.GetType().Name}, {attackDmg:0} dmg each");
            }

            St_Briar_W w = st.w;
            if (w != null && w.currentConfigIndex == SnackPending)
            {
                float flat = St_Briar_W.wSnackDamage.GetValue(w.level, hero);
                float missPct = S.snackMissingHpPercent / 100f + S.snackMissingHpPer100Ad / 100f * hero.Status.attackDamage / 100f;
                bool monster = !(target is Hero);
                float m = monster ? S.snackMonsterMultiplier / 100f : 1f;
                float missPart = missPct * m * Mathf.Max(0f, target.maxHealth - target.currentHealth);
                if (monster && S.snackMissingHpCap > 0f) missPart = Mathf.Min(S.snackMissingHpCap, missPart);
                float bonus = flat * m + missPart;
                if (!target.IsNullInactiveDeadOrKnockedOut()) w.PhysicalDamage(bonus, 1f).Dispatch(target);
                float heal = (attackDmg + bonus) * St_Briar_W.wSnackHeal.GetValue(w.level, hero);
                if (heal > 0f) w.Heal(heal).Dispatch(hero);
                BriarWVfx.OnSnack(hero, target);
                BriarLog.Info($"W Snack Attack on {target.GetType().Name}: attack ~{attackDmg:0} + bonus {bonus:0} (missing HP part {missPart:0}), heal {heal:0}");
                if (!S.snackEndsFrenzy) w.currentConfigIndex = Frenzy;
                else if (st.src.isW) End(hero, "snack attack");
                else { w.fillAmount = 0f; w.currentConfigIndex = Ready; StartCooldown(w); st.w = null; } // Hematomania goes on (R)
            }
        }

        public static string Describe()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            St_Briar_W w = WOf(hero);
            if (w == null) return hero == null ? "no hero" : $"no Blood Frenzy (W={hero.Skill?.W?.GetType().Name}, E={hero.Skill?.E?.GetType().Name}; briar_w_give)";
            var sb = new StringBuilder($"W lvl {w.level} state={w.currentConfigIndex} charges=[{string.Join(",", w.currentCharges)}] " +
                                       $"cd={w.currentUnscaledCooldownTimes[0]:0.0}s AS={hero.Status.attackSpeedMultiplier:0.00}x MS={hero.Status.movementSpeedMultiplier:0.00}x");
            if (Active.TryGetValue(hero, out State st))
                sb.Append($" | {st.src.name} frenzy {(float.IsInfinity(st.endTime) ? "no limit" : Mathf.Max(0f, st.endTime - Time.time).ToString("0.0") + "s left")}, target={(st.target != null ? st.target.GetType().Name : "none")}, controlTarget={(hero.Control.attackTarget != null ? hero.Control.attackTarget.GetType().Name : "none")}");
            return sb.ToString();
        }

        // ---------------------------------------------------------------- every machine: frenzied run animation

        // 0 = normal, 1 = Blood Frenzy (W), 2 = Hematomania (R): the frenzy look is the same, the sounds differ.
        private static readonly Dictionary<EntityAnimation, int> RunState = new Dictionary<EntityAnimation, int>();
        private static readonly EntityAnimation.ReplaceableAnimationType[] RunTypes =
        {
            EntityAnimation.ReplaceableAnimationType.RunForward, EntityAnimation.ReplaceableAnimationType.RunForwardRight,
            EntityAnimation.ReplaceableAnimationType.RunRight, EntityAnimation.ReplaceableAnimationType.RunBackwardRight,
            EntityAnimation.ReplaceableAnimationType.RunBackward, EntityAnimation.ReplaceableAnimationType.RunBackwardLeft,
            EntityAnimation.ReplaceableAnimationType.RunLeft, EntityAnimation.ReplaceableAnimationType.RunForwardLeft,
        };

        public static void ClientTick()
        {
            // softInstance, not instance: outside a run there is no ActorManager and instance would run
            // FindObjectOfType twice per call, every frame (cost 50 ms/frame in the lobby).
            ActorManager am = NetworkedManagerBase<ActorManager>.softInstance;
            if (am == null) return;
            foreach (Hero hero in am.allHeroes)
            {
                if (hero == null || (WOf(hero) == null && BriarR.ROf(hero) == null)) continue;
                EntityAnimation anim = hero.Animation;
                if (anim == null || !BriarAnimations.IsBriarAnimator(anim)) continue;
                int mode = BriarR.IsHematomania(hero) ? 2 : StateOf(hero) != Ready ? 1 : 0;
                bool frenzied = mode != 0;
                bool known = RunState.TryGetValue(anim, out int wasMode);
                bool was = wasMode != 0;
                if (known && wasMode == mode) continue;
                if (known && was && frenzied) { RunState[anim] = mode; continue; } // W -> R or R -> W: same look
                // chains when it starts, its end sound (every machine); R: its own buff sounds
                if (known || frenzied) BriarSfx.OnFrenzyChange(hero, frenzied, (frenzied ? mode : wasMode) == 2);
                AnimationClip clip = BriarModel.Clip(frenzied ? "Run_Frenzya" : "Run_Base");
                if (clip != null) foreach (var t in RunTypes) anim.ReplaceAnimationLocal(t, clip);
                // Frenzy head and daggers (LoL swaps these submeshes while frenzied).
                Mesh mesh = BriarModel.GetMesh(frenzied ? "Briar_Mesh_Frenzy" : "Briar_Mesh_Normal");
                SkinnedMeshRenderer smr = anim.animator.GetComponentInChildren<SkinnedMeshRenderer>(true);
                if (mesh != null && smr != null && smr.sharedMesh != mesh) smr.sharedMesh = mesh;
                RunState[anim] = mode;
                BriarWVfx.OnFrenzyLook(hero, anim, frenzied);
                if (frenzied || was) BriarLog.Info($"W look: {(frenzied ? "frenzy" : "normal")} (run {clip?.name}, mesh {mesh?.name ?? "missing"})");
            }
        }
    }

    // Every hero's basic attack hit goes through here (server). Frenzied: damage x mult, then cleave / Snack Attack.
    [HarmonyPatch(typeof(Actor), nameof(Actor.DoBasicAttackHit))]
    internal static class Patch_Actor_DoBasicAttackHit
    {
        private static void Prefix(Entity from, bool isMain, ref float damage)
        {
            try
            {
                damage *= BriarW.BeforeAttackHit(from, isMain);
                BriarW.ForwardTo = BriarW.ForwardTarget(from); // essences of the frenzy's skill (W memory or R) see this hit
            }
            catch (System.Exception e) { BriarLog.Error("W before-hit failed", e); }
        }

        private static void Finalizer() => BriarW.ForwardTo = null; // also when the hit throws (exception passes through)

        private static void Postfix(Entity from, Entity to, bool isMain)
        {
            BriarW.ForwardTo = null;
            if (from == null || to == null || from.Status.hasBlind) return; // blinded: the attack missed, no hit
            try { BriarW.AfterAttackHit(from, to, isMain); }
            catch (System.Exception e) { BriarLog.Error("W after-hit failed", e); }
        }
    }

    // While frenzied, the player's own move / attack / stop inputs are ignored (the wielder is forced to attack).
    [HarmonyPatch(typeof(ControlManager), "GetCharInputOfMove")]
    internal static class Patch_ControlManager_Move { private static bool Prefix() => !BriarW.IsFrenzied(DewPlayer.local != null ? DewPlayer.local.hero : null); }

    [HarmonyPatch(typeof(ControlManager), "GetCharInputOfAttack")]
    internal static class Patch_ControlManager_Attack { private static bool Prefix() => !BriarW.IsFrenzied(DewPlayer.local != null ? DewPlayer.local.hero : null); }

    [HarmonyPatch(typeof(ControlManager), "GetCharInputOfStop")]
    internal static class Patch_ControlManager_Stop { private static bool Prefix() => !BriarW.IsFrenzied(DewPlayer.local != null ? DewPlayer.local.hero : null); }
}
