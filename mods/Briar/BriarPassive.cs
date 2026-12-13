// Briar's passive, Crimson Curse (raw LoL mechanics, no balancing yet). Server-side only, no new network type.
//
// - Every damage Briar's hero deals to an enemy (basic attacks, Q... anything whose actor chain leads to her hero,
//   seen through hero.ActorEvent_OnDealDamage) adds 1 bleed stack on the victim (max 5) and refreshes the 5 s duration.
// - Every 0.5 s: physical damage = perTick * (1 + 25% per extra stack); Briar heals 25% of it (pre-mitigation).
// - Bleeding target dies: Briar heals 125% of the bleed damage it had left.
// - Briar's own heals (actor chain = her hero) are amplified by 0..40% (+2.5% per 100 bonus HP) with missing health.
// - LoL's "no natural health regen" part is skipped (Shape of Dreams has none).
// All numbers: BriarPassiveConfig. Ticked from BriarModBehaviour.Update.

using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Mirror;

namespace BriarMod
{
    // Every value of the passive, LoL's original numbers. Change here, then deploy -Build.
    public static class BriarPassiveConfig
    {
        public static float BleedDuration = 5f;          // s, refreshed on each new stack
        public static float TickInterval = 0.5f;         // s (10 ticks over 5 s)
        public static int MaxStacks = 5;
        public static float ExtraStackDamage = 0.25f;    // each stack beyond the first adds 25% of the 1-stack damage

        // 1-stack damage per tick: lerp(level 1 -> MaxLevel) + ratio * bonus AD (LoL: 1 -> 5, +5% bonus AD)
        public static float TickDamageAtLevel1 = 1f;
        public static float TickDamageAtMaxLevel = 5f;
        public static float TickDamageBonusAdRatio = 0.05f;
        public static int MaxLevel = 18;                 // LoL's max level; SoD levels above are clamped
        public static float BleedProcCoefficient = 0f;   // 0 = bleed ticks do not proc on-hit effects

        public static float HealFromBleed = 0.25f;       // heal = 25% of each tick (pre-mitigation)
        public static float KillHealOfRemaining = 1.25f; // heal = 125% of the remaining bleed damage on kill

        // Heal amplification: missingHealth% * (MaxBonus + PerBonusHealth * bonusHP / 100)
        public static float MissingHealthHealMaxBonus = 0.40f;
        public static float MissingHealthHealPer100BonusHp = 0.025f;
    }

    public static class BriarPassive
    {
        private class Bleed
        {
            public Hero source;
            public int stacks;
            public float expires;   // Time.time
            public float nextTick;
        }

        private static readonly Dictionary<Entity, Bleed> Bleeds = new Dictionary<Entity, Bleed>();
        private static readonly Dictionary<Hero, System.Action<EventInfoDamage>> Hooked = new Dictionary<Hero, System.Action<EventInfoDamage>>();
        private static readonly DataProcessor<HealData, Actor, Entity> HealAmp = AmplifyHeal;
        private static bool _inTick; // our own bleed damage must not add stacks
        private static int _logged;

        public static void Tick()
        {
            if (!NetworkServer.active) { if (Hooked.Count > 0 || Bleeds.Count > 0) Clear(); return; }
            HookHeroes();

            if (Bleeds.Count == 0) return;
            float now = Time.time;
            List<Entity> done = null;
            foreach (KeyValuePair<Entity, Bleed> kv in Bleeds)
            {
                Entity victim = kv.Key; Bleed b = kv.Value;
                if (b.source == null || b.source.IsNullOrInactive()) { (done ??= new List<Entity>()).Add(victim); continue; }
                if (victim == null || victim.isDead)
                {
                    int ticksLeft = b.nextTick > b.expires ? 0 : Mathf.FloorToInt((b.expires - b.nextTick) / BriarPassiveConfig.TickInterval) + 1;
                    float remaining = TickDamage(b.source, b.stacks) * ticksLeft;
                    float heal = remaining * BriarPassiveConfig.KillHealOfRemaining;
                    if (heal > 0f && !b.source.isDead) b.source.Heal(heal).Dispatch(b.source);
                    Log($"kill: {Name(victim)} died bleeding ({b.stacks} stacks, {ticksLeft} ticks left) -> heal {heal:0.0}");
                    (done ??= new List<Entity>()).Add(victim);
                    continue;
                }
                if (now >= b.nextTick)
                {
                    b.nextTick += BriarPassiveConfig.TickInterval;
                    float dmg = TickDamage(b.source, b.stacks);
                    _inTick = true;
                    try { b.source.PhysicalDamage(dmg, BriarPassiveConfig.BleedProcCoefficient).Dispatch(victim); }
                    finally { _inTick = false; }
                    float heal = dmg * BriarPassiveConfig.HealFromBleed;
                    if (heal > 0f && !b.source.isDead) b.source.Heal(heal).Dispatch(b.source);
                }
                if (now >= b.expires) (done ??= new List<Entity>()).Add(victim);
            }
            if (done != null) foreach (Entity e in done) Bleeds.Remove(e);
        }

        // 1-stack damage at the hero's level, times the stack multiplier.
        public static float TickDamage(Hero hero, int stacks)
        {
            float t = Mathf.Clamp01((hero.level - 1f) / Mathf.Max(1, BriarPassiveConfig.MaxLevel - 1));
            float one = Mathf.Lerp(BriarPassiveConfig.TickDamageAtLevel1, BriarPassiveConfig.TickDamageAtMaxLevel, t)
                        + BriarPassiveConfig.TickDamageBonusAdRatio * hero.Status.GetBonusAttackDamage();
            return one * (1f + BriarPassiveConfig.ExtraStackDamage * (Mathf.Max(1, stacks) - 1));
        }

        public static float HealAmpFor(Entity hero)
        {
            float missing = hero.maxHealth > 0f ? Mathf.Clamp01(hero.Status.missingHealth / hero.maxHealth) : 0f;
            return missing * (BriarPassiveConfig.MissingHealthHealMaxBonus
                              + BriarPassiveConfig.MissingHealthHealPer100BonusHp * hero.Status.GetBonusHealth() / 100f);
        }

        private static void HookHeroes()
        {
            ActorManager am = NetworkedManagerBase<ActorManager>.instance;
            if (am == null) return;
            // forget destroyed heroes
            List<Hero> gone = null;
            foreach (Hero h in Hooked.Keys) if (h == null) (gone ??= new List<Hero>()).Add(h);
            if (gone != null) foreach (Hero h in gone) Hooked.Remove(h);

            foreach (Hero hero in am.allHeroes)
            {
                if (!(hero is Hero_Briar) || hero == null || Hooked.ContainsKey(hero)) continue;
                Hero captured = hero;
                System.Action<EventInfoDamage> onDeal = info => OnDealDamage(captured, info);
                hero.ActorEvent_OnDealDamage += onDeal;
                hero.takenHealProcessor.Add(HealAmp);
                Hooked[hero] = onDeal;
                BriarLog.Info($"Passive Crimson Curse active on {hero.name} (level {hero.level})");
            }
        }

        private static void OnDealDamage(Hero hero, EventInfoDamage info)
        {
            if (_inTick || info.victim == null || info.victim.isDead) return;
            if (hero.GetRelation(info.victim) != EntityRelation.Enemy) return;
            if (info.damage.HasAttr(DamageAttribute.DamageShieldOnly)) return;
            if (!Bleeds.TryGetValue(info.victim, out Bleed b))
            {
                b = new Bleed { source = hero, nextTick = Time.time + BriarPassiveConfig.TickInterval };
                Bleeds[info.victim] = b;
            }
            b.source = hero;
            b.stacks = Mathf.Min(BriarPassiveConfig.MaxStacks, b.stacks + 1);
            b.expires = Time.time + BriarPassiveConfig.BleedDuration;
            Log($"stack: {Name(info.victim)} -> {b.stacks} stacks (from {info.actor?.GetType().Name}, {info.damage.amount:0.0} dmg)");
        }

        // Heals done by Briar herself (her hero or one of its abilities) on her: + missing-health bonus.
        private static void AmplifyHeal(ref HealData data, Actor from, Entity to)
        {
            if (from == null || to == null) return;
            if (from != to && from.firstEntity != to) return;
            float amp = HealAmpFor(to);
            if (amp > 0f) data = data.ApplyRawMultiplier(1f + amp);
        }

        public static void Clear()
        {
            foreach (KeyValuePair<Hero, System.Action<EventInfoDamage>> kv in Hooked)
            {
                if (kv.Key == null) continue;
                kv.Key.ActorEvent_OnDealDamage -= kv.Value;
                kv.Key.takenHealProcessor.Remove(HealAmp);
            }
            Hooked.Clear();
            Bleeds.Clear();
        }

        public static string Describe()
        {
            var sb = new StringBuilder();
            Hero hero = DewPlayer.local != null ? DewPlayer.local.hero : null;
            if (hero != null)
            {
                sb.Append($"hero={hero.GetType().Name} lvl={hero.level} HP={hero.currentHealth:0}/{hero.maxHealth:0} " +
                          $"bonusAD={hero.Status.GetBonusAttackDamage():0.0} bonusHP={hero.Status.GetBonusHealth():0} " +
                          $"tick(1 stack)={TickDamage(hero, 1):0.00} tick(5)={TickDamage(hero, BriarPassiveConfig.MaxStacks):0.00} " +
                          $"healAmp=+{HealAmpFor(hero) * 100f:0.0}% hooked={Hooked.ContainsKey(hero)}");
            }
            else sb.Append("no hero");
            sb.Append($" | bleeding targets: {Bleeds.Count}");
            foreach (KeyValuePair<Entity, Bleed> kv in Bleeds)
                sb.Append($" ; {Name(kv.Key)}: {kv.Value.stacks} stacks, {Mathf.Max(0f, kv.Value.expires - Time.time):0.0}s, " +
                          $"HP {(kv.Key != null ? kv.Key.currentHealth : 0):0}");
            return sb.ToString();
        }

        private static string Name(Entity e) => e != null ? e.GetType().Name : "null";

        // Logs the first events, then 1 in 20, to keep Player.log readable.
        private static void Log(string msg)
        {
            _logged++;
            if (_logged <= 30 || _logged % 20 == 0) BriarLog.Info("Passive " + msg);
        }
    }
}
