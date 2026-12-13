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

    public static class BriarW
    {
        public static BriarWSettings S = new BriarWSettings();
        public const int Ready = 0, Frenzy = 1, SnackPending = 2;

        private class State { public St_Briar_W w; public float endTime; public Entity target; public StatBonus bonus; public System.Action<EventInfoDamage> onDeal; }

        // Essences socketed in the memory only see damage dealt by the memory itself (Gem: skill.ActorEvent_OnDealDamage).
        // Frenzied basic attacks belong to the attack ability, so while one hits (Patch_Actor_DoBasicAttackHit sets
        // this) its damage event is forwarded to the memory: its essences proc on frenzy attacks.
        internal static St_Briar_W ForwardTo;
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
        public static bool IsFrenzied(Entity e) => StateOf(e) != Ready;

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
            if (hero.IsNullInactiveDeadOrKnockedOut() || w == null || Active.ContainsKey(hero)) return;
            Entity target = FindTarget(hero, null);
            if (target == null) { BriarLog.Info("W: no enemy in range after the dash -> no frenzy"); StartCooldown(w); return; }
            var st = new State { w = w, endTime = Time.time + S.frenzyDuration, target = target };
            st.bonus = new StatBonus
            {
                attackSpeedPercentage = St_Briar_W.wAttackSpeed.GetValue(w.level, hero) * 100f,
                movementSpeedPercentage = St_Briar_W.wMoveSpeed.GetValue(w.level, hero) * 100f
            };
            hero.Status.AddStatBonus(st.bonus);
            St_Briar_W wRef = w;
            st.onDeal = info => { if (ForwardTo == wRef && wRef != null) wRef.ActorEvent_OnDealDamage?.Invoke(info); };
            hero.ActorEvent_OnDealDamage += st.onDeal;
            Active[hero] = st;
            w.SetCharge(Frenzy, 1);
            w.currentConfigIndex = Frenzy;
            w.fillAmount = 1f;
            hero.Control.Attack(target, true);
            BriarLog.Info($"W frenzy start on {target.GetType().Name}: AS +{st.bonus.attackSpeedPercentage:0}%, MS +{st.bonus.movementSpeedPercentage:0}%, {S.frenzyDuration}s");
        }

        public static void End(Hero hero, string why)
        {
            if (!Active.TryGetValue(hero, out State st)) return;
            Active.Remove(hero);
            if (hero != null)
            {
                if (st.bonus != null) hero.Status.RemoveStatBonus(st.bonus);
                if (st.onDeal != null) hero.ActorEvent_OnDealDamage -= st.onDeal;
                if (!hero.IsNullInactiveDeadOrKnockedOut()) hero.Control.Attack(null, false);
            }
            if (st.w != null) { st.w.fillAmount = 0f; st.w.currentConfigIndex = Ready; StartCooldown(st.w); }
            BriarLog.Info($"W frenzy end ({why})");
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

        // Nearest enemy (the attack's own target rules) within the search radius; keeps the current one while valid.
        private static Entity FindTarget(Hero hero, Entity current)
        {
            float r = S.searchRadius;
            if (current != null && !current.IsNullInactiveDeadOrKnockedOut() && hero.GetRelation(current) == EntityRelation.Enemy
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
                Hero hero = kv.Key; State st = kv.Value;
                string reason = null;
                if (hero == null || hero.IsNullInactiveDeadOrKnockedOut()) reason = "hero gone";
                else if (WOf(hero) != st.w) reason = "skill changed";
                else if (Time.time >= st.endTime) reason = "duration";
                else
                {
                    if (st.w != null) st.w.fillAmount = Mathf.Clamp01((st.endTime - Time.time) / Mathf.Max(0.01f, S.frenzyDuration)); // golden ring = time left (synced)
                    Entity t = FindTarget(hero, st.target);
                    if (t == null) reason = "no target";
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
        public static float BeforeAttackHit(Entity caster, bool isMain)
        {
            if (!(caster is Hero hero) || !Active.ContainsKey(hero)) return 1f;
            St_Briar_W w = WOf(hero);
            return w != null ? St_Briar_W.wAttackDamage.GetValue(w.level, hero) : 1f;
        }

        // After the main hit of a frenzied attack: cleave (no bleed), then Snack Attack if pending.
        public static void AfterAttackHit(Entity caster, Entity target, bool isMain)
        {
            if (!isMain || !(caster is Hero hero) || !Active.ContainsKey(hero)) return;
            St_Briar_W w = WOf(hero);
            if (w == null) return;
            float mult = St_Briar_W.wAttackDamage.GetValue(w.level, hero);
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
                        w.PhysicalDamage(attackDmg, 0.5f).Dispatch(e); // from the memory: its essences see it
                        BriarWVfx.OnCleaved(hero, e);
                        n++;
                    }
                }
                finally { BriarPassive.SuppressStacks = false; handle.Return(); }
                if (n > 0) BriarLog.Info($"W cleave: {n} enemies around {target.GetType().Name}, {attackDmg:0} dmg each");
            }

            if (w.currentConfigIndex == SnackPending)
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
                if (S.snackEndsFrenzy) End(hero, "snack attack");
                else w.currentConfigIndex = Frenzy;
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
                sb.Append($" | frenzy {Mathf.Max(0f, st.endTime - Time.time):0.0}s left, target={(st.target != null ? st.target.GetType().Name : "none")}, controlTarget={(hero.Control.attackTarget != null ? hero.Control.attackTarget.GetType().Name : "none")}");
            return sb.ToString();
        }

        // ---------------------------------------------------------------- every machine: frenzied run animation

        private static readonly Dictionary<EntityAnimation, bool> RunState = new Dictionary<EntityAnimation, bool>();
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
                if (hero == null || WOf(hero) == null) continue;
                EntityAnimation anim = hero.Animation;
                if (anim == null || !BriarAnimations.IsBriarAnimator(anim)) continue;
                bool frenzied = IsFrenzied(hero);
                bool known = RunState.TryGetValue(anim, out bool was);
                if (known && was == frenzied) continue;
                if (known || frenzied) BriarSfx.OnFrenzyChange(hero, frenzied); // chains when it starts, its end sound (every machine)
                AnimationClip clip = BriarModel.Clip(frenzied ? "Run_Frenzya" : "Run_Base");
                if (clip != null) foreach (var t in RunTypes) anim.ReplaceAnimationLocal(t, clip);
                // Frenzy head and daggers (LoL swaps these submeshes while frenzied).
                Mesh mesh = BriarModel.GetMesh(frenzied ? "Briar_Mesh_Frenzy" : "Briar_Mesh_Normal");
                SkinnedMeshRenderer smr = anim.animator.GetComponentInChildren<SkinnedMeshRenderer>(true);
                if (mesh != null && smr != null && smr.sharedMesh != mesh) smr.sharedMesh = mesh;
                RunState[anim] = frenzied;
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
                BriarW.ForwardTo = BriarW.IsFrenzied(from) ? BriarW.WOf(from) : null; // essences of the memory see this hit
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
