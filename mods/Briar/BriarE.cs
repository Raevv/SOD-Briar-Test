// Briar's E, "Chilling Scream" (raw LoL mechanics, wiki 2026-12-14, patch V26.24). Global namespace (Type.Name).
//
// LoL: costs 5% current Health. Briar charges a scream in the target direction for up to 1 s: she can't move, attack or
// cast, the charge can't be interrupted by crowd control, she takes 35% less damage and heals 2.5% (+0.375%/rank) of her
// max Health every 0.25 s. Recast (or automatically after 1 s): after 0.15 s she unleashes the scream from where she
// stands, in the direction chosen at the start: magic damage (from 2.5% of the max to the max, by charge), 80% slow for
// 0.5 s, range 400 -> 600 units (by charge), width 380, speed 1900. Full charge: enemies hit are also knocked back 575
// units (speed 1800); if they hit a wall, they take bonus magic damage, are knocked up and stunned 1.5 s.
// Casting it ends Blood Frenzy (W). Damage applies Crimson Curse's bleed (passive), heals are amplified by it.
//
// Here: a common memory (like Blood Frenzy: Rare, in every Traveler's pool, W or E slot); Briar starts the run with it in
// her E slot with the Flexible star "Chilling Scream Starter" (BriarLoadout, like Blood Frenzy) or the setting alwaysStartWithE.
// St_Briar_E (trigger, clone of the memory St_E_StygianRush, a charged dash) spawns
// Ai_Briar_E (clone of Ai_E_StygianRush) which runs the charge with the game's own ChargingChannel: recast = press the
// skill key again (or left click), the aim indicator, the charge gauge and the cast animation are the game's, networked.
// Everything else is server-side here; visuals/sounds go to every client through BriarFxMessage (BriarWVfx.Broadcast).
// Units: 1 LoL unit = 0.01 m (same as the model and the W dash). Every number: BriarESettings (mod settings menu).

using System.Collections.Generic;
using BriarMod;
using Mirror;
using UnityEngine;
using UnityEngine.AI;

public class St_Briar_E : SkillTrigger
{
    // Shown by the description ("St_Briar_E::<field>", BriarTexts) and used by Ai_Briar_E. Rebuilt by BriarE.Apply.
    public static ScalingValue eMaxDamage;   // magic damage at full charge
    public static ScalingValue eMinDamage;   // magic damage at no charge
    public static ScalingValue eWallDamage;  // bonus magic damage when knocked into a wall
    public static ScalingValue eHealTick;    // fraction of max Health healed every tick while charging
    public static ScalingValue eCooldown;    // seconds

    // Charge: hold the skill key, release = scream (ChargingChannelData.castOnButtonRelease, BriarRegistry.CreateE).
    // Pressing the key again also releases (DewPlayer.TpcSetSampleContext): game option "click to cast instead of hold".
    public override bool castChannelOnSkillButtonPress => true;

    public override float GetCooldownTimeOffset(int configIndex)
    {
        return Mathf.Max(0f, eCooldown.GetValue(level, 0f, 0f, 0f, 0f, 0f)) - configs[configIndex].cooldownTime;
    }

    public override AbilityInstance OnCastComplete(int configIndex, CastInfo info)
    {
        if (isServer)
        {
            // LoL: Chilling Scream ends Blood Frenzy (before the charge channel starts).
            try { if (owner is Hero h && BriarW.IsFrenzied(h)) BriarW.End(h, "chilling scream"); }
            catch (System.Exception e) { BriarLog.Error("E: ending the frenzy failed", e); }
        }
        return base.OnCastComplete(configIndex, info);
    }
}

public class Ai_Briar_E : AbilityInstance
{
    // From Ai_E_StygianRush (copied by name at registration, then rewritten by BriarRegistry.CreateE).
    public ChargingChannelData channel;

    private ChargingChannel _channel;
    private ActorRef<StatusEffect> _unstoppable;
    private DataProcessor<DamageData, Actor, Entity> _reduction;
    private Entity _hero;
    private St_Briar_E _st;
    private float _start, _angle, _charge, _fireAt = -1f, _range, _missile;
    private int _heals, _level;
    private bool _released, _fired, _full, _flashed;
    private Vector3 _origin, _dir;
    private readonly HashSet<Entity> _hit = new HashSet<Entity>();

    public override bool reuseInRoom => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        if (!isServer) return; // gameplay is server-side; clients get the networked channel, animations and FX

        ResetState();
        _hero = info.caster;
        _st = firstTrigger as St_Briar_E;
        _level = Mathf.Max(1, skillLevel);
        BriarESettings s = BriarE.S;
        if (_hero.IsNullInactiveDeadOrKnockedOut()) { Destroy(); return; }

        if (s.healthCostPercent > 0f && _hero.currentHealth > 1f)
            _hero.Status.SetHealth(Mathf.Max(1f, _hero.currentHealth * (1f - s.healthCostPercent / 100f)));

        _angle = info.angle;
        _start = Time.time;
        _hero.Control.Rotate(_angle, immediately: true);
        if (s.unstoppableWhileCharging)
            _unstoppable = CreateBasicEffect(_hero, new UnstoppableEffect(), s.chargeTime + 0.5f, "briar_e_unstoppable");
        float dr = Mathf.Clamp01(s.damageReductionPercent / 100f);
        if (dr > 0f)
        {
            _reduction = (ref DamageData d, Actor from, Entity to) => d = d.ApplyReduction(dr);
            _hero.takenDamageProcessor.Add(_reduction, 100);
        }
        BriarEFx.OnChargeStart(_hero);

        _channel = channel.Get(this).SetInitialInfo(info)
            .OnChargeFull(_ => { _flashed = true; BriarEFx.OnChargeFull(_hero); })
            .OnCast(c => Release(c.chargeAmount))
            .OnComplete(_ => Release(1f))        // 1 s elapsed (or after a recast: ignored, already released)
            .OnCancel(_ => Cancel("channel canceled"))
            .Dispatch(_hero, firstTrigger);
        BriarLog.Info($"E Chilling Scream (lvl {_level}): charging toward {_angle:0}°, -{s.damageReductionPercent}% damage taken, " +
                      $"heal {St_Briar_E.eHealTick.GetValue(_level, _hero) * 100f:0.##}% max HP every {s.healInterval}s");
    }

    private void ResetState()
    {
        _released = _fired = _full = _flashed = false;
        _fireAt = -1f; _missile = 0f; _heals = 0; _charge = 0f;
        _hit.Clear();
    }

    protected override void ActiveLogicUpdate(float dt)
    {
        base.ActiveLogicUpdate(dt);
        if (!isServer || _hero == null) return;
        BriarESettings s = BriarE.S;
        if (!_released)
        {
            HealTicks(Time.time - _start);
            if (_channel != null && _channel.isActive)
            {
                _channel.castMethod._length = Mathf.Lerp(s.rangeMin, s.rangeMax, _channel.chargeAmount);
                _channel.UpdateCastMethod();
            }
            return;
        }
        if (!_fired)
        {
            if (Time.time >= _fireAt) Fire();
            return;
        }
        // Scream travelling: every enemy whose body the front has reached is hit once.
        _missile = Mathf.Min(_range, _missile + s.missileSpeed * dt);
        HitAlongMissile();
        if (_missile >= _range) Destroy();
    }

    // Heals every healInterval while charging, at most chargeTime / healInterval ticks (LoL: 4).
    private void HealTicks(float elapsed)
    {
        BriarESettings s = BriarE.S;
        float interval = Mathf.Max(0.05f, s.healInterval);
        int max = Mathf.FloorToInt(s.chargeTime / interval + 0.001f);
        while (_heals < max && elapsed + 0.001f >= (_heals + 1) * interval)
        {
            _heals++;
            float heal = _hero.maxHealth * St_Briar_E.eHealTick.GetValue(_level, _hero);
            if (heal > 0f && !_hero.IsNullInactiveDeadOrKnockedOut()) (_st != null ? (Actor)_st : this).Heal(heal).Dispatch(_hero);
        }
    }

    private void Release(float charge)
    {
        if (_released || _hero == null) return;
        _released = true;
        BriarESettings s = BriarE.S;
        HealTicks(Time.time - _start);
        _full = charge >= 0.999f;
        _charge = _full ? 1f : Mathf.Clamp01(charge);
        if (_full && !_flashed) { _flashed = true; BriarEFx.OnChargeFull(_hero); } // auto-release can come before the charge-full tick
        EndCharge();
        _fireAt = Time.time + Mathf.Max(0f, s.releaseCastTime);
        _hero.Control.Rotate(_angle, immediately: true);
        BriarEFx.OnRelease(_hero, _full);
        BriarLog.Info($"E release: charge {_charge * 100f:0}%{(_full ? " (FULL: knockback)" : "")}, {_heals} heal tick(s), fires in {s.releaseCastTime}s");
    }

    private void Fire()
    {
        _fired = true;
        BriarESettings s = BriarE.S;
        if (_hero.IsNullInactiveDeadOrKnockedOut()) { Destroy(); return; }
        _origin = _hero.agentPosition;
        _dir = Quaternion.Euler(0f, _angle, 0f) * Vector3.forward;
        _range = Mathf.Lerp(s.rangeMin, s.rangeMax, _charge);
        BriarEFx.OnFire(_hero, _origin, _dir, _range, _full);
        HitAlongMissile();
    }

    private void HitAlongMissile()
    {
        BriarESettings s = BriarE.S;
        float half = s.width / 2f;
        Vector3 center = _origin + _dir * (_missile / 2f);
        List<Entity> list = DewPhysics.OverlapCircleAllEntities(out var handle, center, _missile / 2f + half + 1f);
        try
        {
            foreach (Entity e in list)
            {
                if (e == null || _hit.Contains(e) || e.IsNullInactiveDeadOrKnockedOut() || _hero.GetRelation(e) != EntityRelation.Enemy) continue;
                Vector3 d = e.agentPosition - _origin; d.y = 0f;
                float along = Vector3.Dot(d, _dir);
                float side = Mathf.Abs(Vector3.Dot(d, Vector3.Cross(Vector3.up, _dir)));
                float r = BriarE.RadiusOf(e);
                if (along < -r || along > _missile + r || side > half + r) continue;
                _hit.Add(e);
                BriarE.HitEnemy(_st, this, _hero, e, _level, _charge, _full, _dir, _origin);
            }
        }
        finally { handle.Return(); }
    }

    private void EndCharge()
    {
        if (_hero != null && _reduction != null) _hero.takenDamageProcessor.Remove(_reduction);
        _reduction = null;
        if (!_unstoppable.IsNullOrInactive()) _unstoppable.Get().Destroy();
        _unstoppable = null;
        if (_hero != null) BriarEFx.OnChargeEnd(_hero);
    }

    private void Cancel(string why)
    {
        if (_released) return;
        _released = _fired = true;
        EndCharge();
        BriarLog.Info($"E canceled ({why})");
        if (isActive) Destroy();
    }

    protected override void OnDestroyActor()
    {
        base.OnDestroyActor();
        if (!isServer) return;
        if (!_released) { _released = _fired = true; EndCharge(); }
    }
}

namespace BriarMod
{
    // Mod settings, section "Chilling Scream" (Mods -> Briar -> gear). Field names are the JSON keys: keep them.
    public class BriarESettings : ModConfig
    {
        [Header("Chilling Scream (E)")]
        [LabelText("Toujours commencer la partie avec le E")]
        [Description("Sans l'étoile Flexible « Chilling Scream Starter » : le souvenir est placé au niveau 1 dans l'emplacement E de Briar au début de chaque partie (s'il est libre). Désactivé par défaut : comme Blood Frenzy, le E vient de l'étoile (ou se trouve comme souvenir commun).")]
        public bool alwaysStartWithE = false;

        [LabelText("Coût : % des PV actuels")] [Description("LoL : 5. Ne tue jamais.")]
        public float healthCostPercent = 5f;

        [LabelText("Temps de recharge au niveau 1 (s)")] [Description("Avant la hâte. LoL : 16 (tous rangs)")]
        public float cooldownLevel1 = 16f;
        [LabelText("Temps de recharge : gain par niveau (s)")] [Description("LoL : 0")]
        public float cooldownPerLevel = 0f;

        [LabelText("Durée de charge maximale (s)")] [Description("Relance automatique à la fin. LoL : 1")]
        public float chargeTime = 1f;
        [LabelText("Réduction des dégâts subis pendant la charge (%)")] [Description("LoL : 35")]
        public float damageReductionPercent = 35f;
        [LabelText("Insensible aux contrôles pendant la charge")] [Description("LoL : la charge ne peut pas être interrompue par un contrôle")]
        public bool unstoppableWhileCharging = true;
        [LabelText("Intervalle des soins pendant la charge (s)")] [Description("LoL : 0,25")]
        public float healInterval = 0.25f;
        [LabelText("Soin par tique au niveau 1 (% des PV max)")] [Description("LoL : 2,5 (rang 1)")]
        public float healTickPercentLevel1 = 2.5f;
        [LabelText("Soin par tique : gain par niveau (%)")] [Description("LoL : +0,375 par rang (2,5 -> 4)")]
        public float healTickPercentPerLevel = 0.375f;

        [LabelText("Délai du cri après la relance (s)")] [Description("LoL : 0,15")]
        public float releaseCastTime = 0.15f;
        [LabelText("Portée sans charge (m)")] [Description("LoL : 400 unités")]
        public float rangeMin = 4f;
        [LabelText("Portée à pleine charge (m)")] [Description("LoL : 600 unités")]
        public float rangeMax = 6f;
        [LabelText("Largeur du cri (m)")] [Description("LoL : 380 unités")]
        public float width = 3.8f;
        [LabelText("Vitesse du cri (m/s)")] [Description("LoL : 1900 unités/s")]
        public float missileSpeed = 19f;

        [LabelText("Dégâts magiques max au niveau 1")] [Description("Pleine charge. LoL : 80 (rang 1)")]
        public float damageLevel1 = 80f;
        [LabelText("Dégâts max : gain par niveau")] [Description("LoL : +35 par rang (80 -> 220)")]
        public float damagePerLevel = 35f;
        [LabelText("Dégâts max : % de l'attaque")] [Description("% de la Puissance d'attaque totale (LoL : 100 % de l'AD bonus)")]
        public float damageAdPercent = 100f;
        [LabelText("Dégâts max : % de la puissance")] [Description("LoL : 100 % de l'AP")]
        public float damageApPercent = 100f;
        [LabelText("Dégâts sans charge : % des dégâts max")] [Description("LoL : 2,5 (le minimum est ajouté toutes les 0,025 s)")]
        public float minDamagePercentOfMax = 2.5f;

        [LabelText("Ralentissement (%)")] [Description("LoL : 80")]
        public float slowPercent = 80f;
        [LabelText("Durée du ralentissement (s)")] [Description("LoL : 0,5")]
        public float slowDuration = 0.5f;

        [Header("Chilling Scream : pleine charge")]
        [LabelText("Distance de projection (m)")] [Description("LoL : 575 unités")]
        public float knockbackDistance = 5.75f;
        [LabelText("Vitesse de projection (m/s)")] [Description("LoL : 1800 unités/s")]
        public float knockbackSpeed = 18f;
        [LabelText("Dégâts magiques bonus contre un mur au niveau 1")] [Description("LoL : 120 (rang 1)")]
        public float wallDamageLevel1 = 120f;
        [LabelText("Dégâts contre un mur : gain par niveau")] [Description("LoL : +65 par rang (120 -> 380)")]
        public float wallDamagePerLevel = 65f;
        [LabelText("Dégâts contre un mur : % de l'attaque")] [Description("LoL : 200 % de l'AD bonus")]
        public float wallDamageAdPercent = 200f;
        [LabelText("Dégâts contre un mur : % de la puissance")] [Description("LoL : 240 % de l'AP")]
        public float wallDamageApPercent = 240f;
        [LabelText("Étourdissement contre un mur (s)")] [Description("LoL : 1,5 (avec projection en l'air de 0,5 s)")]
        public float wallStunDuration = 1.5f;
    }

    public static class BriarE
    {
        public static BriarESettings S = new BriarESettings();
        private static readonly HashSet<Hero> Given = new HashSet<Hero>();
        private static readonly Dictionary<Hero, float> Seen = new Dictionary<Hero, float>();

        public static void Apply(BriarESettings settings)
        {
            S = settings ?? new BriarESettings();
            St_Briar_E.eMaxDamage = BriarQTuning.Leveled(S.damageLevel1, S.damagePerLevel, ad: S.damageAdPercent / 100f, ap: S.damageApPercent / 100f);
            float m = S.minDamagePercentOfMax / 100f;
            St_Briar_E.eMinDamage = BriarQTuning.Leveled(S.damageLevel1 * m, S.damagePerLevel * m, ad: S.damageAdPercent / 100f * m, ap: S.damageApPercent / 100f * m);
            St_Briar_E.eWallDamage = BriarQTuning.Leveled(S.wallDamageLevel1, S.wallDamagePerLevel, ad: S.wallDamageAdPercent / 100f, ap: S.wallDamageApPercent / 100f);
            St_Briar_E.eHealTick = BriarQTuning.Leveled(S.healTickPercentLevel1 / 100f, S.healTickPercentPerLevel / 100f);
            St_Briar_E.eCooldown = BriarQTuning.Leveled(S.cooldownLevel1, S.cooldownPerLevel);
            BriarTexts.RefreshEText();
            BriarLog.Info($"E settings: dmg {S.damageLevel1}(+{S.damagePerLevel}) +{S.damageAdPercent}% AD +{S.damageApPercent}% AP (min {S.minDamagePercentOfMax}%), " +
                          $"charge {S.chargeTime}s, DR {S.damageReductionPercent}%, heal {S.healTickPercentLevel1}%(+{S.healTickPercentPerLevel}) /{S.healInterval}s, " +
                          $"range {S.rangeMin}-{S.rangeMax}m x {S.width}m at {S.missileSpeed}m/s, slow {S.slowPercent}% {S.slowDuration}s, " +
                          $"knockback {S.knockbackDistance}m, wall {S.wallDamageLevel1}(+{S.wallDamagePerLevel}) stun {S.wallStunDuration}s, cd {S.cooldownLevel1}, always start with E {S.alwaysStartWithE}");
        }

        // The memory in the W or E slot (null if the hero doesn't have it).
        public static St_Briar_E EOf(Entity e)
        {
            if (!(e is Hero h) || h.Skill == null) return null;
            return h.Skill.E as St_Briar_E ?? h.Skill.W as St_Briar_E;
        }

        internal static float RadiusOf(Entity e)
        {
            try { return e.Control != null ? Mathf.Clamp(e.Control.outerRadius, 0.3f, 3f) : 0.5f; }
            catch { return 0.5f; }
        }

        // Server: one enemy reached by the scream.
        internal static void HitEnemy(St_Briar_E st, Actor fallback, Entity hero, Entity e, int level, float charge, bool full, Vector3 dir, Vector3 origin)
        {
            Actor src = st != null ? (Actor)st : fallback; // the memory deals it: its essences see it, the passive bleeds
            float max = St_Briar_E.eMaxDamage.GetValue(level, hero);
            float min = St_Briar_E.eMinDamage.GetValue(level, hero);
            float dmg = Mathf.Lerp(min, max, charge);
            src.MagicDamage(dmg, 1f).SetOriginPosition(origin).SetDirection(dir).Dispatch(e);
            if (S.slowPercent > 0f && S.slowDuration > 0f && !e.IsNullInactiveDeadOrKnockedOut())
                src.CreateBasicEffect(e, new SlowEffect { strength = S.slowPercent }, S.slowDuration, "briar_e_slow");
            BriarEFx.OnHit(hero, e, full);
            string kb = "";
            if (full && !e.IsNullInactiveDeadOrKnockedOut()) kb = Knockback(src, hero, e, level, dir);
            BriarLog.Info($"E hit {e.GetType().Name}: {dmg:0} magic dmg (charge {charge * 100f:0}%), slow {S.slowPercent}% {S.slowDuration}s{kb}");
        }

        // Full charge: knocked back along the scream; a wall on the way (navmesh edge) = bonus damage + knock-up + stun.
        private static string Knockback(Actor src, Entity hero, Entity e, int level, Vector3 dir)
        {
            if (e.Status.hasCrowdControlImmunity || e.Status.hasUnstoppable) return ", knockback ignored (CC immune)";
            float dist = Mathf.Max(0f, S.knockbackDistance);
            if (dist <= 0.01f) return "";
            Vector3 from = e.agentPosition;
            Vector3 dest = from + dir * dist;
            float speed = Mathf.Max(0.5f, S.knockbackSpeed);
            if (NavMesh.Raycast(from, dest, out NavMeshHit hit, NavMesh.AllAreas))
            {
                float d = Vector2.Distance(new Vector2(hit.position.x, hit.position.z), new Vector2(from.x, from.z));
                e.Control.StartDisplacement(new DispByDestination
                {
                    destination = hit.position, duration = Mathf.Max(0.05f, d / speed), ease = DewEase.EaseOutQuad,
                    canGoOverTerrain = false, isCanceledByCC = false, isFriendly = false, rotateForward = false,
                    onFinish = () => WallHit(src, hero, e, level, dir), onCancel = () => WallHit(src, hero, e, level, dir)
                });
                return $", knocked {d:0.0}m into a wall";
            }
            e.Control.StartDisplacement(new DispByDestination
            {
                destination = dest, duration = dist / speed, ease = DewEase.EaseOutQuad,
                canGoOverTerrain = false, isCanceledByCC = false, isFriendly = false, rotateForward = false
            });
            return $", knocked back {dist:0.0}m";
        }

        private static void WallHit(Actor src, Entity hero, Entity e, int level, Vector3 dir)
        {
            if (src == null || e.IsNullInactiveDeadOrKnockedOut() || hero == null) return;
            float bonus = St_Briar_E.eWallDamage.GetValue(level, hero);
            src.MagicDamage(bonus, 1f).SetOriginPosition(e.agentPosition - dir).SetDirection(-dir).Dispatch(e);
            if (e.IsNullInactiveDeadOrKnockedOut()) return;
            try { e.Visual.KnockUp(KnockUpStrength.Normal, isFriendly: false); } catch (System.Exception ex) { BriarLog.Warn("E knock-up: " + ex.Message); }
            if (S.wallStunDuration > 0f) src.CreateBasicEffect(e, new StunEffect(), S.wallStunDuration, "briar_e_wallstun");
            BriarEFx.OnWall(hero, e);
            BriarLog.Info($"E wall hit {e.GetType().Name}: +{bonus:0} magic dmg, knock-up + stun {S.wallStunDuration}s");
        }

        // Server tick, only with the setting alwaysStartWithE (default: off; the Flexible star "Chilling Scream Starter" gives it,
        // BriarScreamStartLogic): Briar gets the memory in her E slot at the start of the run (once per hero object).
        public static void Tick()
        {
            if (!NetworkServer.active) { if (Given.Count > 0 || Seen.Count > 0) { Given.Clear(); Seen.Clear(); } return; }
            if (!S.alwaysStartWithE || BriarRegistry.EPrefab == null) return;
            ActorManager am = NetworkedManagerBase<ActorManager>.softInstance;
            if (am == null) return;
            foreach (Hero hero in am.allHeroes)
            {
                if (!(hero is Hero_Briar) || hero.IsNullInactiveDeadOrKnockedOut() || Given.Contains(hero) || hero.Skill == null || hero.owner == null) continue;
                if (!Seen.TryGetValue(hero, out float t)) { Seen[hero] = Time.time; continue; }
                if (Time.time - t < 1.5f) continue; // the hero's skills and stars are set up first (Blood Frenzy star waits 1 s)
                Given.Add(hero);
                if (EOf(hero) != null) { BriarLog.Info("E: Briar already has Chilling Scream"); continue; }
                if (hero.Skill.E != null) { BriarLog.Info($"E: Briar's E slot is taken ({hero.Skill.E.GetType().Name}), Chilling Scream not given"); continue; }
                St_Briar_E e = Dew.CreateSkillTrigger(BriarRegistry.EPrefab, hero.position, 1, hero.owner);
                hero.Skill.EquipSkill(HeroSkillLocation.E, e, ignoreCanReplace: true);
                BriarLog.Info($"E: Chilling Scream (level {e.level}) given to Briar in the E slot");
            }
            Given.RemoveWhere(h => h == null);
            List<Hero> gone = null;
            foreach (Hero h in Seen.Keys) if (h == null) (gone ??= new List<Hero>()).Add(h);
            if (gone != null) foreach (Hero h in gone) Seen.Remove(h);
        }

        public static void Clear() { Given.Clear(); Seen.Clear(); }

        public static void ResetCooldown(St_Briar_E e)
        {
            for (int i = 0; i < e.configs.Length; i++) { e.SetCooldownTime(i, 0f); e.SetCharge(i, Mathf.Max(1, e.configs[i].maxCharges)); }
        }

        public static string Describe()
        {
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            St_Briar_E e = EOf(hero);
            if (e == null) return hero == null ? "no hero" : $"no Chilling Scream (W={hero.Skill?.W?.GetType().Name}, E={hero.Skill?.E?.GetType().Name}; briar_e_give)";
            return $"E lvl {e.level} in {(hero.Skill.E == e ? "E" : "W")}, cd={e.currentUnscaledCooldownTimes[0]:0.0}s charges=[{string.Join(",", e.currentCharges)}], " +
                   $"max dmg {St_Briar_E.eMaxDamage.GetValue(e.level, hero):0}, wall +{St_Briar_E.eWallDamage.GetValue(e.level, hero):0}, " +
                   $"heal/tick {St_Briar_E.eHealTick.GetValue(e.level, hero) * hero.maxHealth:0} HP, HP {hero.currentHealth:0}/{hero.maxHealth:0}";
        }
    }
}
