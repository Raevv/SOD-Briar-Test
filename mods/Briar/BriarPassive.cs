// Briar's passive, Crimson Curse = her Identity (St_Briar_P, replaces Vesper's Resolve). Server-side only.
//
// - Every damage dealt by a hero whose Identity is St_Briar_P to an enemy (basic attacks, Q...: anything whose
//   actor chain leads to the hero, seen through hero.ActorEvent_OnDealDamage) adds 1 bleed stack on the victim
//   (max MaxStacks) and refreshes the duration.
// - Every TickInterval: physical damage = bleedTick (1 stack) * (1 + ExtraStack% per extra stack);
//   the hero heals bleedHeal % of it (pre-mitigation).
// - Bleeding target dies: the hero heals KillHeal % of the bleed damage it had left.
// - The hero's own heals (actor chain = the hero) are amplified by healAmp * missing health %.
// - LoL's "no natural health regen" part is skipped (Shape of Dreams has none).
// LoL scales with champion level; here everything scales with the PASSIVE's level (St_Briar_P.level).
// Every number: BriarPassiveSettings (mod settings menu in game, saved in QuickSave/Mods/<id>/).
// Ticked from BriarModBehaviour.Update.

using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Mirror;
using BriarMod;

// The Identity skill. Global namespace like the game's skills (identified by Type.Name).
// Its static ScalingValues are what the description shows (DewLocalization reads "St_Briar_P::<field>"),
// rebuilt from the settings by BriarPassive.Apply. The game computes them with the passive's level and stats.
public class St_Briar_P : SkillTrigger
{
    public static ScalingValue bleedTick;   // damage per tick, 1 stack (AD)
    public static ScalingValue bleedHeal;   // fraction of each tick healed
    public static ScalingValue healAmp;     // max heal amplification at 0 HP (bonus HP)
}

namespace BriarMod
{
    // Shown in the game's mod settings (Mods -> Briar -> gear). Field names are the JSON keys: keep them.
    public class BriarPassiveSettings : ModConfig
    {
        [Header("Crimson Curse : saignement")]
        [LabelText("Durée du saignement (s)")]
        [Description("Rafraîchie à chaque nouveau cumul. LoL : 5")]
        public float bleedDuration = 5f;

        [LabelText("Intervalle entre les tiques (s)")]
        [Description("LoL : 0,5 (10 tiques sur 5 s)")]
        public float tickInterval = 0.5f;

        [LabelText("Cumuls maximum")]
        [Description("LoL : 5")]
        public int maxStacks = 5;

        [LabelText("Bonus par cumul supplémentaire (%)")]
        [Description("Chaque cumul après le premier ajoute ce % des dégâts d'un cumul. LoL : 25")]
        public float extraStackPercent = 25f;

        [LabelText("Dégâts par tique au niveau 1")]
        [Description("Pour 1 cumul. LoL : 1 (au niveau 1 du champion)")]
        public float tickDamageLevel1 = 1f;

        [LabelText("Dégâts par tique : gain par niveau du passif")]
        [Description("LoL : +0,235 par niveau du champion (1 -> 5 du niveau 1 au 18)")]
        public float tickDamagePerLevel = 0.235f;

        [LabelText("Dégâts par tique : % de l'attaque")]
        [Description("% de la Puissance d'attaque totale (LoL : 5 % de l'AD bonus)")]
        public float tickDamageAdPercent = 5f;

        [LabelText("Coefficient de proc des tiques")]
        [Description("0 = les tiques ne déclenchent pas les effets à l'impact")]
        public float tickProcCoefficient = 0f;

        [Header("Crimson Curse : soins")]
        [LabelText("Soin : % des dégâts du saignement (niveau 1)")]
        [Description("LoL : 25")]
        public float bleedHealPercent = 25f;

        [LabelText("Soin : gain par niveau du passif (%)")]
        [Description("LoL : 0")]
        public float bleedHealPercentPerLevel = 0f;

        [LabelText("Soin à la mort : % du saignement restant")]
        [Description("Si la cible meurt en saignant. LoL : 125")]
        public float killHealPercent = 125f;

        [LabelText("Bonus de soins max selon les PV manquants (%)")]
        [Description("Atteint à 0 PV, proportionnel aux PV manquants. LoL : 40")]
        public float missingHpHealBonusPercent = 40f;

        [LabelText("Bonus de soins : gain par niveau du passif (%)")]
        [Description("LoL : 0")]
        public float missingHpHealBonusPerLevel = 0f;

        [LabelText("Bonus de soins : % par 100 PV bonus")]
        [Description("LoL : 2,5")]
        public float missingHpHealBonusPer100BonusHp = 2.5f;

        [Header("Debug")]
        [LabelText("Logs détaillés du passif")]
        public bool verboseLogs = true;
    }

    public static class BriarPassive
    {
        public static BriarPassiveSettings S = new BriarPassiveSettings();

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
        public static bool SuppressStacks; // set by damage that must not add stacks (W frenzy cleave)
        private static int _logged;

        // Settings -> description values (and live gameplay, which reads S and the ScalingValues directly).
        public static void Apply(BriarPassiveSettings settings)
        {
            S = settings ?? new BriarPassiveSettings();
            St_Briar_P.bleedTick = Leveled(S.tickDamageLevel1, S.tickDamagePerLevel, ad: S.tickDamageAdPercent / 100f);
            St_Briar_P.bleedHeal = Leveled(S.bleedHealPercent / 100f, S.bleedHealPercentPerLevel / 100f);
            St_Briar_P.healAmp = Leveled(S.missingHpHealBonusPercent / 100f, S.missingHpHealBonusPerLevel / 100f,
                                         ahp: S.missingHpHealBonusPer100BonusHp / 100f / 100f);
            BriarTexts.RefreshPassiveText();
            BriarLog.Info($"Passive settings: bleed {S.bleedDuration}s every {S.tickInterval}s, {S.maxStacks} stacks (+{S.extraStackPercent}%), " +
                          $"tick {S.tickDamageLevel1} +{S.tickDamagePerLevel}/lvl +{S.tickDamageAdPercent}% AD, heal {S.bleedHealPercent}% " +
                          $"(+{S.bleedHealPercentPerLevel}/lvl), kill {S.killHealPercent}%, amp {S.missingHpHealBonusPercent}% " +
                          $"(+{S.missingHpHealBonusPerLevel}/lvl, +{S.missingHpHealBonusPer100BonusHp}%/100 bonus HP)");
        }

        // value at level 1 = atLevel1, + perLevel for each level above.
        private static ScalingValue Leveled(float atLevel1, float perLevel, float ad = 0f, float ahp = 0f)
        {
            return new ScalingValue(atLevel1 - perLevel, ad, 0f, perLevel, 0f, ahp, 0f, LevelScaling.NoScaling);
        }

        public static St_Briar_P PassiveOf(Entity e) => e is Hero h && h.Skill != null ? h.Skill.Identity as St_Briar_P : null;

        public static void Tick()
        {
            if (!NetworkServer.active) { if (Hooked.Count > 0 || Bleeds.Count > 0) Clear(); return; }
            HookHeroes();

            if (Bleeds.Count == 0) return;
            float now = Time.time;
            float interval = Mathf.Max(0.05f, S.tickInterval);
            List<Entity> done = null;
            foreach (KeyValuePair<Entity, Bleed> kv in Bleeds)
            {
                Entity victim = kv.Key; Bleed b = kv.Value;
                St_Briar_P p = PassiveOf(b.source);
                if (b.source == null || b.source.IsNullOrInactive() || p == null) { (done ??= new List<Entity>()).Add(victim); continue; }
                if (victim == null || victim.isDead)
                {
                    int ticksLeft = b.nextTick > b.expires ? 0 : Mathf.FloorToInt((b.expires - b.nextTick) / interval) + 1;
                    float remaining = TickDamage(b.source, p, b.stacks) * ticksLeft;
                    float heal = remaining * S.killHealPercent / 100f;
                    if (heal > 0f && !b.source.isDead) b.source.Heal(heal).Dispatch(b.source);
                    Log($"kill: {Name(victim)} died bleeding ({b.stacks} stacks, {ticksLeft} ticks left) -> heal {heal:0.0}");
                    (done ??= new List<Entity>()).Add(victim);
                    continue;
                }
                if (now >= b.nextTick)
                {
                    b.nextTick += interval;
                    float dmg = TickDamage(b.source, p, b.stacks);
                    _inTick = true;
                    // Dealt and healed by the passive skill (actor chain still leads to the hero), so the clients can
                    // tell a bleed tick apart and skip the game's per-tick feedback sounds (BriarSfx, FeedbackManager patch).
                    try { p.PhysicalDamage(dmg, S.tickProcCoefficient).Dispatch(victim); }
                    finally { _inTick = false; }
                    float heal = dmg * St_Briar_P.bleedHeal.GetValue(p.level, b.source);
                    if (heal > 0f && !b.source.isDead) p.Heal(heal).Dispatch(b.source);
                }
                if (now >= b.expires) (done ??= new List<Entity>()).Add(victim);
            }
            if (done != null) foreach (Entity e in done) Bleeds.Remove(e);
        }

        // 1-stack damage at the passive's level (with the hero's AD), times the stack multiplier.
        public static float TickDamage(Hero hero, St_Briar_P p, int stacks)
        {
            float one = St_Briar_P.bleedTick.GetValue(p.level, hero);
            return one * (1f + S.extraStackPercent / 100f * (Mathf.Max(1, stacks) - 1));
        }

        public static float HealAmpFor(Entity hero, St_Briar_P p)
        {
            if (p == null) return 0f;
            float missing = hero.maxHealth > 0f ? Mathf.Clamp01(hero.Status.missingHealth / hero.maxHealth) : 0f;
            return missing * St_Briar_P.healAmp.GetValue(p.level, hero);
        }

        private static void HookHeroes()
        {
            // softInstance, not instance: outside a run there is no ActorManager and instance would run
            // FindObjectOfType twice per call, every frame (cost 50 ms/frame in the lobby).
            ActorManager am = NetworkedManagerBase<ActorManager>.softInstance;
            if (am == null) return;
            List<Hero> gone = null;
            foreach (Hero h in Hooked.Keys) if (h == null) (gone ??= new List<Hero>()).Add(h);
            if (gone != null) foreach (Hero h in gone) Hooked.Remove(h);

            foreach (Hero hero in am.allHeroes)
            {
                if (hero == null || Hooked.ContainsKey(hero) || PassiveOf(hero) == null) continue;
                Hero captured = hero;
                System.Action<EventInfoDamage> onDeal = info => OnDealDamage(captured, info);
                hero.ActorEvent_OnDealDamage += onDeal;
                hero.takenHealProcessor.Add(HealAmp);
                Hooked[hero] = onDeal;
                BriarLog.Info($"Passive Crimson Curse active on {hero.name} (passive level {PassiveOf(hero).level})");
            }
        }

        private static void OnDealDamage(Hero hero, EventInfoDamage info)
        {
            if (_inTick || SuppressStacks || info.victim == null || info.victim.isDead || PassiveOf(hero) == null) return;
            if (hero.GetRelation(info.victim) != EntityRelation.Enemy) return;
            if (info.damage.HasAttr(DamageAttribute.DamageShieldOnly)) return;
            if (!Bleeds.TryGetValue(info.victim, out Bleed b))
            {
                b = new Bleed { source = hero, nextTick = Time.time + Mathf.Max(0.05f, S.tickInterval) };
                Bleeds[info.victim] = b;
            }
            b.source = hero;
            b.stacks = Mathf.Min(Mathf.Max(1, S.maxStacks), b.stacks + 1);
            b.expires = Time.time + S.bleedDuration;
            Log($"stack: {Name(info.victim)} -> {b.stacks} stacks (from {info.actor?.GetType().Name}, {info.damage.amount:0.0} dmg)");
        }

        // Heals done by the hero herself (hero or one of its abilities) on her: + missing-health bonus.
        private static void AmplifyHeal(ref HealData data, Actor from, Entity to)
        {
            if (from == null || to == null) return;
            if (from != to && from.firstEntity != to) return;
            float amp = HealAmpFor(to, PassiveOf(to));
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
            St_Briar_P p = PassiveOf(hero);
            if (hero != null && p != null)
            {
                sb.Append($"hero={hero.GetType().Name} passiveLvl={p.level} HP={hero.currentHealth:0}/{hero.maxHealth:0} " +
                          $"AD={hero.Status.attackDamage:0.0} bonusHP={hero.Status.GetBonusHealth():0} " +
                          $"tick(1 stack)={TickDamage(hero, p, 1):0.00} tick({S.maxStacks})={TickDamage(hero, p, S.maxStacks):0.00} " +
                          $"bleedHeal={St_Briar_P.bleedHeal.GetValue(p.level, hero) * 100f:0.#}% " +
                          $"healAmp=+{HealAmpFor(hero, p) * 100f:0.0}% (max +{St_Briar_P.healAmp.GetValue(p.level, hero) * 100f:0.0}%) hooked={Hooked.ContainsKey(hero)}");
            }
            else sb.Append(hero == null ? "no hero" : $"hero {hero.GetType().Name} has no Crimson Curse (Identity={hero.Skill?.Identity?.GetType().Name})");
            sb.Append($" | bleeding targets: {Bleeds.Count}");
            foreach (KeyValuePair<Entity, Bleed> kv in Bleeds)
                sb.Append($" ; {Name(kv.Key)}: {kv.Value.stacks} stacks, {Mathf.Max(0f, kv.Value.expires - Time.time):0.0}s, " +
                          $"HP {(kv.Key != null ? kv.Key.currentHealth : 0):0}");
            return sb.ToString();
        }

        private static string Name(Entity e) => e != null ? e.GetType().Name : "null";

        // First events, then 1 in 20, to keep Player.log readable.
        private static void Log(string msg)
        {
            if (!S.verboseLogs) return;
            _logged++;
            if (_logged <= 30 || _logged % 20 == 0) BriarLog.Info("Passive " + msg);
        }
    }
}
