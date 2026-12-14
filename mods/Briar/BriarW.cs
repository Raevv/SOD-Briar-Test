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
//       damage, animation Spell2_Attack). ONCE per Blood Frenzy cast: after it, back to 1 with config 1 locked (no
//       charge, cooldown = frenzy time left); the frenzy goes on to its normal end (setting snackEndsFrenzy, off).
// Frenzy end -> state 0, cooldown starts (LoL starts it when the frenzy ends).
// Two INDEPENDENT server states per hero (HeroFrenzy): Blood Frenzy (W, 5 s) and Hematomania (R, until the prey
// dies). Each has its own timer, rules and end; neither one changes the other. While at least one is active: forced
// chase, Blood Frenzy's bonus and frenzied attacks, applied ONCE (level = highest of the two); Hematomania adds its
// own bonus (armor, speed) and life steal. Chilling Scream (E) ends both (BriarW.End).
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
        [LabelText("Snack Attack met fin à la frénésie")] [Description("Faux (voulu) : Snack Attack une seule fois par lancement du W, la frénésie continue jusqu'à la fin de sa durée")]
        public bool snackEndsFrenzy = false;
    }

    // Parameters of one frenzy state. Blood Frenzy (W) builds one in TryStartFrenzy; Certain Death (R, BriarR.cs)
    // builds another for Hematomania. The two states are independent: each has its own timer, rules and end.
    public sealed class FrenzySource
    {
        public string name = "Blood Frenzy";       // for the log
        public SkillTrigger skill;                 // W memory or R: gets the essences' damage events, deals the cleave
        public System.Func<int> level;             // Blood Frenzy values (attack speed, damage...) at this level
        public float duration;                     // seconds; <= 0 = no time limit
        public float searchRadius;                 // nearest enemy within this radius
        public Entity priority;                    // attacked first, at any distance, while it can be attacked (R mark)
        public bool endWithoutTarget = true;       // W: ends when no enemy is left (only while Hematomania is off)
        public bool endWhenPriorityDies;           // R: the mark goes with its target
        public float idleTimeout;                  // > 0: ends after this long without a frenzied hit (safety, R)
        public float lifeSteal;                    // fraction of basic attack damage healed (R)
        public System.Action<Hero, StatBonus> extraBonus; // the state's own bonus, refreshed every 0.5 s (R: armor, speed)
        public System.Action<Hero, string> onEnd;  // called after the state ended (R: mark, state)
        public bool isW => skill is St_Briar_W;
    }

    public static class BriarW
    {
        public static BriarWSettings S = new BriarWSettings();
        public const int Ready = 0, Frenzy = 1, SnackPending = 2;

        // One frenzy state: Blood Frenzy (W) or Hematomania (R). Own timer, own rules, own end.
        private sealed class FrenzyState
        {
            public FrenzySource src; public St_Briar_W w; // w: the memory of a Blood Frenzy state
            public float startTime, endTime, lastHit, nextRefresh;
            public StatBonus extra;                       // the state's own bonus (R)
            public bool snackUsed;                        // W: Snack Attack already used during this cast
            public float TimeLeft => float.IsPositiveInfinity(endTime) ? float.PositiveInfinity : Mathf.Max(0f, endTime - Time.time);
        }

        // Per hero: both states, and what they share while AT LEAST ONE is active (applied once, never twice):
        // Blood Frenzy's bonus (attack / move speed), frenzied attacks (damage, cleave), the forced chase.
        private sealed class HeroFrenzy
        {
            public FrenzyState w, r;
            public StatBonus bonus; public int bonusLevel;
            public Entity target;
            public System.Action<EventInfoDamage> onDeal;
            public bool Any => w != null || r != null;
            public FrenzyState Main => w ?? r; // skill credited with frenzied hits (essences, cleave)
        }

        // Essences socketed in the memory only see damage dealt by the memory itself (Gem: skill.ActorEvent_OnDealDamage).
        // Frenzied basic attacks belong to the attack ability, so while one hits (Patch_Actor_DoBasicAttackHit sets
        // this) its damage event is forwarded to the frenzy's skill: its essences proc on frenzy attacks.
        internal static SkillTrigger ForwardTo;
        private static readonly Dictionary<Hero, HeroFrenzy> Active = new Dictionary<Hero, HeroFrenzy>();
        private static readonly List<Hero> TickList = new List<Hero>();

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
                          $"cd {S.cooldownLevel1}({S.cooldownPerLevel:+0.##;-0.##}), snack {S.snackDamageLevel1}(+{S.snackDamagePerLevel}) +{S.snackMissingHpPercent}% missing HP, heal {S.snackHealLevel1}%(+{S.snackHealPerLevel}), " +
                          $"snack ends frenzy: {S.snackEndsFrenzy}");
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
        // Server: at least one state / each state.
        public static bool IsActive(Hero hero) => hero != null && Active.ContainsKey(hero);
        public static bool IsBloodFrenzyActive(Hero hero) => hero != null && Active.TryGetValue(hero, out HeroFrenzy f) && f.w != null;
        public static bool IsHematomaniaActive(Hero hero) => hero != null && Active.TryGetValue(hero, out HeroFrenzy f) && f.r != null;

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
                BriarLog.Info($"W Blood Frenzy cast (lvl {w.level}): dash {S.dashDistance}m" + (IsHematomaniaActive(hero) ? " (during Hematomania)" : ""));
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
                FrenzyState st = Active.TryGetValue(hero, out HeroFrenzy hf) ? hf.w : null;
                if (st == null || st.w != w) { BriarLog.Warn("W Snack Attack cast without a Blood Frenzy: ignored"); return; }
                if (st.snackUsed) { LockSnack(w, st); BriarLog.Info("W Snack Attack already used during this Blood Frenzy: ignored"); return; }
                w.currentConfigIndex = SnackPending;
                BriarLog.Info("W Snack Attack: next frenzied attack is empowered");
            }
        }

        private static void TryStartFrenzy(Hero hero, St_Briar_W w)
        {
            if (hero.IsNullInactiveDeadOrKnockedOut() || w == null) return;
            Active.TryGetValue(hero, out HeroFrenzy hf);
            if (hf?.w != null) return; // already in Blood Frenzy (a cast in that state is a Snack Attack)
            FrenzyState hemato = hf?.r;
            Entity target = FindTarget(hero, null, hemato?.src.priority, S.searchRadius);
            // Alone, Blood Frenzy needs an enemy nearby; during Hematomania it starts anyway (Hematomania drives the chase).
            if (target == null && hemato == null) { BriarLog.Info("W: no enemy in range after the dash -> no frenzy"); StartCooldown(w); return; }
            St_Briar_W wRef = w;
            var src = new FrenzySource { name = "Blood Frenzy", skill = w, level = () => wRef != null ? wRef.level : 1, duration = S.frenzyDuration, searchRadius = S.searchRadius };
            if (StartFrenzy(hero, src, target))
            {
                UnlockSnack(w);
                w.currentConfigIndex = Frenzy;
                w.fillAmount = 1f;
            }
        }

        // Starts a state on the server: Blood Frenzy (src.isW) or Hematomania. Each state is independent: starting one
        // never changes the other's timer. A second Hematomania replaces the first; a second Blood Frenzy is refused.
        public static bool StartFrenzy(Hero hero, FrenzySource src, Entity firstTarget)
        {
            if (hero.IsNullInactiveDeadOrKnockedOut() || src == null || src.skill == null) return false;
            if (Active.TryGetValue(hero, out HeroFrenzy hf))
            {
                if (src.isW && hf.w != null) return false;
                if (!src.isW && hf.r != null) EndState(hero, false, "replaced by a new " + src.name);
            }
            if (!Active.TryGetValue(hero, out hf)) { hf = new HeroFrenzy(); Active[hero] = hf; }
            var st = new FrenzyState
            {
                src = src, w = src.skill as St_Briar_W, startTime = Time.time, lastHit = Time.time, nextRefresh = Time.time + 0.5f,
                endTime = src.duration > 0f ? Time.time + src.duration : float.PositiveInfinity
            };
            if (src.extraBonus != null)
            {
                st.extra = new StatBonus();
                src.extraBonus(hero, st.extra);
                hero.Status.AddStatBonus(st.extra);
            }
            if (src.isW) hf.w = st; else hf.r = st;
            RefreshShared(hero, hf);
            // Hematomania: its prey at once. Blood Frenzy: its target, unless Hematomania already drives the chase.
            if (firstTarget != null && (!src.isW || hf.r == null || hf.target == null))
            {
                hf.target = firstTarget;
                hero.Control.Attack(firstTarget, true);
            }
            FrenzyState other = src.isW ? hf.r : hf.w;
            BriarLog.Info($"{src.name} start (lvl {LevelOf(st)}) on {(firstTarget != null ? firstTarget.GetType().Name : "nothing")}: " +
                          $"{(src.duration > 0f ? src.duration + "s" : "no time limit")}" +
                          (st.extra != null ? $", own bonus: armor +{st.extra.armorFlat:0}, MS +{st.extra.movementSpeedPercentage:0}%" : "") +
                          (src.lifeSteal > 0f ? $", life steal {src.lifeSteal * 100f:0}%" : "") +
                          $" | shared Blood Frenzy bonus (lvl {hf.bonusLevel}): AS +{hf.bonus.attackSpeedPercentage:0}%, MS +{hf.bonus.movementSpeedPercentage:0}%" +
                          (other != null ? $" | {other.src.name} also active ({TimeText(other)}), untouched" : ""));
            return true;
        }

        // Blood Frenzy's bonus, applied once while at least one state is active, at the highest level of the two;
        // the damage hook (essences, life steal).
        private static void RefreshShared(Hero hero, HeroFrenzy hf)
        {
            int lvl = Mathf.Max(hf.w != null ? LevelOf(hf.w) : 1, hf.r != null ? LevelOf(hf.r) : 1);
            if (hf.bonus == null || lvl != hf.bonusLevel)
            {
                if (hf.bonus != null) hero.Status.RemoveStatBonus(hf.bonus);
                hf.bonus = new StatBonus
                {
                    attackSpeedPercentage = St_Briar_W.wAttackSpeed.GetValue(lvl, hero) * 100f,
                    movementSpeedPercentage = St_Briar_W.wMoveSpeed.GetValue(lvl, hero) * 100f
                };
                hf.bonusLevel = lvl;
                hero.Status.AddStatBonus(hf.bonus);
            }
            if (hf.onDeal == null)
            {
                Hero h = hero;
                hf.onDeal = info => OnFrenzyDeal(h, info);
                hero.ActorEvent_OnDealDamage += hf.onDeal;
            }
        }

        private static void OnFrenzyDeal(Hero h, EventInfoDamage info)
        {
            if (ForwardTo == null || !Active.TryGetValue(h, out HeroFrenzy hf) || ForwardTo != hf.Main?.src.skill) return; // frenzied basic attacks only
            ForwardTo.ActorEvent_OnDealDamage?.Invoke(info);
            FrenzyState r = hf.r; // Hematomania's life steal, amplified by the passive
            if (r != null && r.src.lifeSteal > 0f && info.damage.amount > 0f && !h.IsNullInactiveDeadOrKnockedOut())
                r.src.skill.Heal(info.damage.amount * r.src.lifeSteal).Dispatch(h);
        }

        // Ends both states (Chilling Scream, death, unload).
        public static void End(Hero hero, string why)
        {
            EndState(hero, true, why);
            EndState(hero, false, why);
        }
        public static void EndBloodFrenzy(Hero hero, string why) => EndState(hero, true, why);
        public static void EndHematomania(Hero hero, string why) => EndState(hero, false, why);

        // Ends ONE state; the other one, if any, goes on unchanged (same timer, same rules).
        private static void EndState(Hero hero, bool isW, string why)
        {
            if (hero == null || !Active.TryGetValue(hero, out HeroFrenzy hf)) return;
            FrenzyState st = isW ? hf.w : hf.r;
            if (st == null) return;
            if (isW) hf.w = null; else hf.r = null;
            if (st.extra != null) hero.Status.RemoveStatBonus(st.extra);
            // Blood Frenzy: memory back to ready, cooldown starts (LoL: when the frenzy ends).
            if (isW && st.w != null) { st.w.fillAmount = 0f; st.w.currentConfigIndex = Ready; StartCooldown(st.w); }
            if (!hf.Any)
            {
                Active.Remove(hero);
                if (hf.bonus != null) hero.Status.RemoveStatBonus(hf.bonus);
                if (hf.onDeal != null) hero.ActorEvent_OnDealDamage -= hf.onDeal;
                if (!hero.IsNullInactiveDeadOrKnockedOut()) hero.Control.Attack(null, false);
            }
            else RefreshShared(hero, hf);
            BriarLog.Info($"{st.src.name} end ({why}) after {Time.time - st.startTime:0.0}s" +
                          (hf.Any ? $" | {hf.Main.src.name} goes on ({TimeText(hf.Main)})" : " | no frenzy left"));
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

        // Snack Attack = config 1 of the memory. Used once: no charge left, and a cooldown as long as the Blood Frenzy
        // so the game does not give the charge back (synced: the button shows it). Next Blood Frenzy cast: unlocked.
        private static void LockSnack(St_Briar_W w, FrenzyState st)
        {
            float left = float.IsPositiveInfinity(st.TimeLeft) ? 999f : st.TimeLeft + 0.5f;
            w.SetCooldownTime(Frenzy, Mathf.Max(0.5f, left), scaled: false);
            w.SetCharge(Frenzy, 0);
        }

        private static void UnlockSnack(St_Briar_W w)
        {
            w.SetCooldownTime(Frenzy, 0f, scaled: false);
            w.SetCharge(Frenzy, 1);
        }

        // A marked target (R) that can be attacked: any distance.
        private static bool Attackable(Hero hero, Entity e)
        {
            if (e == null || e.IsNullInactiveDeadOrKnockedOut() || hero.GetRelation(e) != EntityRelation.Enemy) return false;
            AbilityTrigger atk = hero.Ability.attackAbility;
            return atk == null || atk.currentConfig.targetValidator == null || atk.currentConfig.targetValidator.Evaluate(hero, e);
        }

        // Priority target first (R mark, any distance), then the nearest enemy (the attack's own target rules) OR Jonas within
        // the radius; keeps the current one while valid.
        private static Entity FindTarget(Hero hero, Entity current, Entity priority, float r)
        {
            if (priority != null && Attackable(hero, priority)) return priority;
            if (current != null && current != priority && !current.IsNullInactiveDeadOrKnockedOut() && (hero.GetRelation(current) == EntityRelation.Enemy || current is PropEnt_Merchant_Jonas)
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
            Entity jonas = FindJonas(hero, r); // same rank as an enemy: the nearest of all wins
            if (jonas != null && (best == null || (jonas.position - hero.position).sqrMagnitude < bestD)) best = jonas;
            return best;
        }

        // Jonas (the shop merchant, PropEnt_Merchant_Jonas) is not an enemy for the game (relation check above), but
        // players can hit him: for the frenzy he counts as an enemy (nearest target wins). Allies (co-op players, summons) never.
        private static Entity FindJonas(Hero hero, float r)
        {
            List<Entity> list = DewPhysics.OverlapCircleAllEntities(out var handle, hero.position, r);
            Entity best = null; float bestD = float.MaxValue;
            foreach (Entity e in list)
            {
                if (!(e is PropEnt_Merchant_Jonas) || e.IsNullInactiveDeadOrKnockedOut()) continue;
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
            TickList.Clear();
            TickList.AddRange(Active.Keys);
            foreach (Hero hero in TickList)
            {
                if (!Active.TryGetValue(hero, out HeroFrenzy hf)) continue;
                if (hero == null || hero.IsNullInactiveDeadOrKnockedOut()) { End(hero, "hero gone"); Active.Remove(hero); continue; }

                // Blood Frenzy (W): its own timer.
                FrenzyState st = hf.w;
                if (st != null)
                {
                    string why = WOf(hero) != st.w ? "skill changed" : Time.time >= st.endTime ? "duration" : null;
                    if (why != null) EndState(hero, true, why);
                    else
                    {
                        st.w.fillAmount = Mathf.Clamp01(st.TimeLeft / Mathf.Max(0.01f, st.src.duration)); // golden ring = time left (synced)
                        if (st.snackUsed && st.w.currentConfigIndex == Frenzy && st.w.currentCharges[Frenzy] > 0) LockSnack(st.w, st); // safety
                    }
                }

                // Hematomania (R): its own rules.
                st = hf.r;
                if (st != null)
                {
                    FrenzySource src = st.src;
                    string why = null;
                    if (!BriarR.Owns(hero, src.skill)) why = "skill changed";
                    else if (Time.time >= st.endTime) why = "duration";
                    else if (src.endWhenPriorityDies && (src.priority == null || src.priority.IsNullInactiveDeadOrKnockedOut())) why = "mark gone";
                    else if (src.idleTimeout > 0f && Time.time - st.lastHit > src.idleTimeout) why = $"no hit for {src.idleTimeout:0}s";
                    if (why != null) EndState(hero, false, why);
                    else if (st.extra != null && Time.time >= st.nextRefresh) // armor follows the attack damage
                    {
                        st.nextRefresh = Time.time + 0.5f;
                        src.extraBonus(hero, st.extra);
                    }
                }

                // Shared forced chase, while at least one state is active.
                if (!Active.TryGetValue(hero, out hf)) continue;
                Entity priority = hf.r?.src.priority;
                float radius = Mathf.Max(hf.w != null ? hf.w.src.searchRadius : 0f, hf.r != null ? hf.r.src.searchRadius : 0f);
                Entity t = FindTarget(hero, hf.target, priority, radius);
                if (t == null)
                {
                    // Blood Frenzy alone ends without an enemy nearby; with Hematomania, only its own timer ends it.
                    if (hf.r == null && hf.w != null && hf.w.src.endWithoutTarget) EndState(hero, true, "no target");
                }
                else if (t != hf.target || hero.Control.attackTarget != t)
                {
                    hf.target = t;
                    hero.Control.Attack(t, true);
                }
            }
        }

        public static void Clear()
        {
            foreach (Hero h in new List<Hero>(Active.Keys)) { try { End(h, "unload"); } catch { } }
            BriarWVfx.Clear();
            Active.Clear();
        }

        private static int LevelOf(FrenzyState st) => Mathf.Max(1, st.src.level != null ? st.src.level() : 1);

        // Called by Patch_Actor_DoBasicAttackHit on the server, before the hit is dealt. Returns the damage multiplier
        // (Blood Frenzy's, once, even when both states are active).
        public static float BeforeAttackHit(Entity caster, bool isMain)
        {
            if (!(caster is Hero hero) || !Active.TryGetValue(hero, out HeroFrenzy hf)) return 1f;
            return St_Briar_W.wAttackDamage.GetValue(hf.bonusLevel, hero);
        }

        // The skill that gets the essences' damage events of a frenzied hit (null = not frenzied on the server).
        public static SkillTrigger ForwardTarget(Entity e) => e is Hero h && Active.TryGetValue(h, out HeroFrenzy hf) ? hf.Main?.src.skill : null;

        // After the main hit of a frenzied attack: cleave (no bleed), then Snack Attack if pending.
        public static void AfterAttackHit(Entity caster, Entity target, bool isMain)
        {
            if (!isMain || !(caster is Hero hero) || !Active.TryGetValue(hero, out HeroFrenzy hf)) return;
            if (hf.w != null) hf.w.lastHit = Time.time;
            if (hf.r != null) hf.r.lastHit = Time.time;
            SkillTrigger actor = hf.Main?.src.skill;
            if (actor == null) return;
            float mult = St_Briar_W.wAttackDamage.GetValue(hf.bonusLevel, hero);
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

            FrenzyState ws = hf.w;
            St_Briar_W w = ws?.w;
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
                ws.snackUsed = true;
                BriarLog.Info($"W Snack Attack on {target.GetType().Name}: attack ~{attackDmg:0} + bonus {bonus:0} (missing HP part {missPart:0}), heal {heal:0}" +
                              (S.snackEndsFrenzy ? "" : $"; used for this cast, Blood Frenzy goes on ({TimeText(ws)})"));
                if (S.snackEndsFrenzy) EndState(hero, true, "snack attack");
                else { w.currentConfigIndex = Frenzy; LockSnack(w, ws); }
            }
        }

        private static string TimeText(FrenzyState st)
        {
            if (st == null) return "off";
            if (!float.IsPositiveInfinity(st.endTime)) return $"{st.TimeLeft:0.0}s left";
            string s = st.src.endWhenPriorityDies ? "until the prey dies" : "no time limit";
            if (st.src.idleTimeout > 0f) s += $", idle {Time.time - st.lastHit:0.0}/{st.src.idleTimeout:0}s";
            return s;
        }

        // Live state of both states (briar_frenzy). Host: exact server values; co-op client: from the synced states.
        public static string FrenzyStatus(Hero hero)
        {
            if (hero == null) return "no hero";
            St_Briar_W w = WOf(hero);
            St_Briar_R r = BriarR.ROf(hero);
            bool server = NetworkServer.active;
            HeroFrenzy hf = server && Active.TryGetValue(hero, out HeroFrenzy f) ? f : null;
            string wPart;
            if (w == null) wPart = "Blood Frenzy (W): no memory";
            else if (server ? hf?.w == null : w.currentConfigIndex == Ready) wPart = $"Blood Frenzy (W): off (cd {w.currentUnscaledCooldownTimes[Ready]:0.0}s)";
            else
            {
                string left = server ? TimeText(hf.w) : $"~{w.fillAmount * S.frenzyDuration:0.0}s left";
                string snack = w.currentConfigIndex == SnackPending ? "PENDING (next hit)"
                    : (server ? hf.w.snackUsed : w.currentCharges[Frenzy] == 0) ? "USED" : "available";
                wPart = $"Blood Frenzy (W): ON, {left}, Snack Attack {snack}";
            }
            string rPart;
            if (r == null) rPart = "Hematomania (R): no Certain Death";
            else if (!(server ? hf?.r != null : BriarR.IsHematomania(hero))) rPart = $"Hematomania (R): off (R state {r.currentConfigIndex})";
            else rPart = "Hematomania (R): ON, " + (server ? TimeText(hf.r) + $", prey {(hf.r.src.priority != null ? hf.r.src.priority.GetType().Name : "none")}" : "time known by the host");
            string shared = hf != null
                ? $"chase {(hf.target != null ? hf.target.GetType().Name : "none")}, BF bonus lvl {hf.bonusLevel}"
                : server ? "no chase" : "client view";
            return $"{wPart} | {rPart} | {shared} | AS {hero.Status.attackSpeedMultiplier:0.00}x MS {hero.Status.movementSpeedMultiplier:0.00}x armor {hero.Status.armor:0.#}";
        }

        public static string Describe()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            St_Briar_W w = WOf(hero);
            if (w == null) return hero == null ? "no hero" : $"no Blood Frenzy (W={hero.Skill?.W?.GetType().Name}, E={hero.Skill?.E?.GetType().Name}; briar_w_give)";
            return $"W lvl {w.level} state={w.currentConfigIndex} charges=[{string.Join(",", w.currentCharges)}] cd={w.currentUnscaledCooldownTimes[0]:0.0}s | " + FrenzyStatus(hero);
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
