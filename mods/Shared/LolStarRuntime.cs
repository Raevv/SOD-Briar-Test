using System;
using System.Collections.Generic;
using System.Text;
using Mirror;
using UnityEngine;

// Shared code for LoL champion mods. Star effects at run time (server only).
// The game creates one StarEffect (a status effect) on the hero per equipped star, with skillLevel = star level
// (HeroSkill: hero.CreateStatusEffect). Our LolStarEffect subclasses then attach a LolStarLogic to the hero's
// LolStarRuntime, which listens to the hero's events and dispatches them.
namespace SodLol
{
    public abstract class LolStarEffect : StarEffect
    {
        // Catalogue key (LolStarCatalog), e.g. "Conqueror". Null for a star whose logic is done elsewhere.
        public abstract string StarKey { get; }

        // Hook for stars that are not in the catalogue (e.g. a hero-specific Flexible star).
        protected virtual LolStarLogic CreateLogic() => LolStarCatalog.Get(StarKey)?.create?.Invoke();

        private LolStarLogic _logic;

        protected override void OnCreate()
        {
            base.OnCreate();
            if (!isServer || hero == null) return;
            try
            {
                _logic = CreateLogic();
                if (_logic == null) return;
                _logic.effect = this;
                _logic.key = StarKey ?? GetType().Name;
                _logic.level = Mathf.Max(1, skillLevel);
                LolStarRuntime.For(hero).Add(_logic);
            }
            catch (Exception e) { LolStarRuntime.Log($"{GetType().Name} attach failed: {e}"); }
        }

        protected override void OnDestroyActor()
        {
            if (_logic != null && _logic.runtime != null)
            {
                try { _logic.runtime.Remove(_logic); } catch { }
            }
            _logic = null;
            base.OnDestroyActor();
        }
    }

    public abstract class LolStarLogic
    {
        public LolStarRuntime runtime;
        public StarEffect effect;
        public string key;
        public int level;
        internal bool bonusDirty = true;
        private StatBonus _bonus;

        protected Hero hero => runtime != null ? runtime.hero : null;
        protected static float Now => Time.time;
        protected float AD => hero != null ? hero.Status.finalStats.attackDamage : 0f;
        protected float AP => hero != null ? hero.Status.finalStats.abilityPower : 0f;
        protected float Strength => effect != null && effect.strength > 0f ? effect.strength : 1f;

        // Value for the star's level (tables are per level, 1-based), times the game's star strength
        // (0.5 when a star sits in another tab's slot).
        protected float L(float[] t) => t == null || t.Length == 0 ? 0f : t[Mathf.Clamp(level, 1, t.Length) - 1] * Strength;

        public virtual bool WantsTakenDamage => false;
        public virtual bool IsSpellblade => false;
        public virtual void OnAttach() { }
        public virtual void OnDetach() { }
        public virtual void OnAttackHit(Entity target, bool crit) { }
        public virtual void OnAnyHit(Entity target, bool fromSkill) { }
        public virtual void OnSkillHit(Entity target) { }
        public virtual void OnSkillCast(SkillTrigger skill) { }
        public virtual void OnMovementCast() { }
        public virtual void OnKill(Entity victim) { }
        public virtual void OnDealDamage(EventInfoDamage info) { }
        public virtual void OnTakeDamage(EventInfoDamage info) { }
        public virtual void ProcessTakenDamage(ref DamageData data) { }
        public virtual void Tick(float now) { }
        public virtual void AddBonus(StatBonus bonus) { }
        public virtual float SpellbladeDamage(Entity target) => 0f;
        public virtual void OnSpellbladeProc(Entity target) { }
        public virtual string Describe() => "";

        protected void MarkBonusDirty() => bonusDirty = true;

        internal void FlushBonus()
        {
            bonusDirty = false;
            DropBonus();
            StatBonus b = new StatBonus();
            AddBonus(b);
            if (hero != null && hero.Status != null) { hero.Status.AddStatBonus(b); _bonus = b; }
        }

        internal void DropBonus()
        {
            if (_bonus != null && hero != null && hero.Status != null)
            {
                try { hero.Status.RemoveStatBonus(_bonus); } catch { }
            }
            _bonus = null;
        }

        // Number shown on the star's status icon (0 = hidden).
        protected void ShowStacks(int stacks)
        {
            if (effect == null || !NetworkServer.active) return;
            try
            {
                bool on = stacks > 0;
                if (effect.showIcon != on) effect.showIcon = on;
                int? n = on ? stacks : (int?)null;
                if (effect.numberDisplay != n) effect.numberDisplay = n;
            }
            catch { }
        }

        protected void Physical(float amount, Entity target)
        {
            if (hero == null || target == null || amount <= 0f || Gone(target)) return;
            hero.PhysicalDamage(amount, 0.25f).SetActor(hero).Dispatch(target);
        }

        protected void Magic(float amount, Entity target)
        {
            if (hero == null || target == null || amount <= 0f || Gone(target)) return;
            hero.MagicDamage(amount, 0.25f).SetActor(hero).Dispatch(target);
        }

        protected void Heal(float amount)
        {
            if (hero == null || amount <= 0.01f || hero.IsNullInactiveDeadOrKnockedOut()) return;
            new HealData(amount).SetCanMerge().SetActor(hero).Dispatch(hero);
        }

        protected void Effect(Entity target, BasicEffect basic, float duration, string id)
        {
            if (hero == null || target == null) return;
            hero.CreateBasicEffect(target, basic, duration, id, DuplicateEffectBehavior.ReplacePrevious);
        }

        protected List<Entity> EnemiesNear(Vector3 centre, float radius) => LolStarRuntime.EnemiesNear(hero, centre, radius);
        protected static bool Gone(Entity e) => e == null || e.IsNullInactiveDeadOrKnockedOut();

        // 0 = common, 1 = elite (mini boss), 2 = boss.
        protected static int Rank(Entity e)
        {
            if (e is Monster m)
            {
                if (m is BossMonster || m.type == Monster.MonsterType.Boss) return 2;
                if (m.type == Monster.MonsterType.MiniBoss) return 1;
            }
            return 0;
        }
    }

    // One per hero, on the server. Dispatches the hero's events to its star logics.
    public sealed class LolStarRuntime : MonoBehaviour
    {
        public static Action<string> Log = _ => { };

        public Hero hero { get; private set; }
        private readonly List<LolStarLogic> _list = new List<LolStarLogic>();
        private bool _hooked;
        private float _sbArmedUntil = -1f, _sbCooldownUntil = -1f;

        public IReadOnlyList<LolStarLogic> Logics => _list;

        public static LolStarRuntime For(Hero hero)
        {
            LolStarRuntime rt = hero.GetComponent<LolStarRuntime>();
            if (rt == null) { rt = hero.gameObject.AddComponent<LolStarRuntime>(); rt.hero = hero; }
            return rt;
        }

        public static LolStarRuntime Find(Hero hero) => hero != null ? hero.GetComponent<LolStarRuntime>() : null;

        public void Add(LolStarLogic logic)
        {
            _list.RemoveAll(l => l.key == logic.key);
            logic.runtime = this;
            _list.Add(logic);
            Hook();
            try { logic.OnAttach(); } catch (Exception e) { Log($"{logic.key} attach: {e.Message}"); }
            logic.bonusDirty = true;
            Log($"star {logic.key} level {logic.level} active on {hero.GetType().Name}");
        }

        public void Remove(LolStarLogic logic)
        {
            if (!_list.Remove(logic)) return;
            try { logic.OnDetach(); } catch { }
            logic.DropBonus();
            Log($"star {logic.key} removed");
            if (_list.Count == 0) Unhook();
        }

        private void Hook()
        {
            if (_hooked || hero == null) return;
            hero.ActorEvent_OnAttackHit += OnAttackHit;
            hero.ActorEvent_OnKill += OnKill;
            hero.ActorEvent_OnDealDamage += OnDealDamage;
            hero.EntityEvent_OnTakeDamage += OnTakeDamage;
            hero.EntityEvent_OnCastComplete += OnCastComplete;
            hero.takenDamageProcessor.Add(ProcessTaken, 100);
            _hooked = true;
        }

        private void Unhook()
        {
            if (!_hooked || hero == null) return;
            hero.ActorEvent_OnAttackHit -= OnAttackHit;
            hero.ActorEvent_OnKill -= OnKill;
            hero.ActorEvent_OnDealDamage -= OnDealDamage;
            hero.EntityEvent_OnTakeDamage -= OnTakeDamage;
            hero.EntityEvent_OnCastComplete -= OnCastComplete;
            try { hero.takenDamageProcessor.Remove(ProcessTaken); } catch { }
            _hooked = false;
        }

        private void OnDestroy()
        {
            foreach (LolStarLogic l in _list.ToArray()) { try { l.OnDetach(); } catch { } l.DropBonus(); }
            _list.Clear();
            Unhook();
        }

        private void Each(string what, Action<LolStarLogic> a)
        {
            for (int i = 0; i < _list.Count; i++)
            {
                try { a(_list[i]); }
                catch (Exception e) { Log($"{_list[i].key} {what}: {e.Message}"); }
            }
        }

        private bool IsEnemy(Entity e) => e != null && e != hero && !e.IsNullInactiveDeadOrKnockedOut() && hero.GetRelation(e).HasFlag(EntityRelation.Enemy);

        // ------------------------------------------------------------ events

        private void OnAttackHit(EventInfoAttackHit info)
        {
            if (!NetworkServer.active || !IsEnemy(info.victim)) return;
            Entity target = info.victim;
            Each("attack-hit", s => s.OnAttackHit(target, info.isCrit));
            Each("any-hit", s => s.OnAnyHit(target, false));
            Spellblade(target);
        }

        // Skill damage: the damage's actor belongs to one of the hero's skills (not the attack, not the Identity:
        // Briar's bleed ticks would count as hits otherwise). Our own star damage has the hero as actor: ignored.
        private void OnDealDamage(EventInfoDamage info)
        {
            if (!NetworkServer.active || info.damage.amount <= 0f) return;
            Each("deal-damage", s => s.OnDealDamage(info));
            if (info.actor == null || info.actor == hero || !IsEnemy(info.victim)) return;
            AbilityTrigger trigger = info.actor.firstTrigger;
            if (!(trigger is SkillTrigger st) || IsIdentity(st)) return;
            Entity target = info.victim;
            Each("skill-hit", s => s.OnSkillHit(target));
            Each("any-hit", s => s.OnAnyHit(target, true));
        }

        private void OnCastComplete(EventInfoCast info)
        {
            if (!NetworkServer.active || !(info.trigger is SkillTrigger st) || IsIdentity(st)) return;
            if (hero.Skill != null && st == hero.Skill.Movement) Each("movement-cast", s => s.OnMovementCast());
            Each("skill-cast", s => s.OnSkillCast(st));
            if (Time.time >= _sbCooldownUntil && HasSpellblade()) _sbArmedUntil = Time.time + 10f;
        }

        private bool IsIdentity(SkillTrigger st)
        {
            try { return hero.Skill != null && hero.Skill.GetSkill(HeroSkillLocation.Identity) == st; }
            catch { return false; }
        }

        private void OnKill(EventInfoKill info)
        {
            if (!NetworkServer.active || info.victim == null) return;
            Each("kill", s => s.OnKill(info.victim));
        }

        private void OnTakeDamage(EventInfoDamage info)
        {
            if (!NetworkServer.active || info.damage.amount <= 0f) return;
            Each("take-damage", s => s.OnTakeDamage(info));
        }

        private void ProcessTaken(ref DamageData data, Actor actor, Entity target)
        {
            if (!NetworkServer.active || data.isBlockedByImmunity || data.IsAmountModifiedBy(typeof(LolStarRuntime))) return;
            bool any = false;
            for (int i = 0; i < _list.Count; i++)
            {
                if (!_list[i].WantsTakenDamage) continue;
                try { _list[i].ProcessTakenDamage(ref data); any = true; }
                catch (Exception e) { Log($"{_list[i].key} taken-damage: {e.Message}"); }
            }
            if (any) data.SetAmountModifiedBy(typeof(LolStarRuntime));
        }

        // Spellblade (Trinity Force, Essence Reaver): one shared proc, the strongest damage counts,
        // every spellblade star's side effect (Essence Reaver's cooldown cut) applies.
        private bool HasSpellblade()
        {
            for (int i = 0; i < _list.Count; i++) if (_list[i].IsSpellblade) return true;
            return false;
        }

        private void Spellblade(Entity target)
        {
            float now = Time.time;
            if (now > _sbArmedUntil || now < _sbCooldownUntil || !HasSpellblade()) return;
            _sbArmedUntil = -1f;
            _sbCooldownUntil = now + 1.5f;
            float best = 0f;
            LolStarLogic bestLogic = null;
            foreach (LolStarLogic l in _list)
            {
                if (!l.IsSpellblade) continue;
                float d = l.SpellbladeDamage(target);
                if (d > best) { best = d; bestLogic = l; }
                try { l.OnSpellbladeProc(target); } catch { }
            }
            if (bestLogic != null && best > 0f && !target.IsNullInactiveDeadOrKnockedOut())
                hero.PhysicalDamage(best, 0.25f).SetActor(hero).Dispatch(target);
        }

        private void Update()
        {
            if (!NetworkServer.active || hero == null) return;
            float now = Time.time;
            for (int i = 0; i < _list.Count; i++)
            {
                LolStarLogic l = _list[i];
                try
                {
                    l.Tick(now);
                    if (l.bonusDirty) l.FlushBonus();
                }
                catch (Exception e) { Log($"{l.key} tick: {e.Message}"); l.bonusDirty = false; }
            }
        }

        public string Describe()
        {
            var sb = new StringBuilder();
            foreach (LolStarLogic l in _list)
            {
                if (sb.Length > 0) sb.Append(" | ");
                sb.Append($"{l.key} L{l.level} x{l.effect?.strength ?? 1f:0.#} {l.Describe()}");
            }
            if (Time.time <= _sbArmedUntil) sb.Append(" | Spellblade armed");
            return sb.Length == 0 ? "no star logic" : sb.ToString();
        }

        // ------------------------------------------------------------ helpers

        public static List<Entity> EnemiesNear(Hero hero, Vector3 centre, float radius)
        {
            var result = new List<Entity>();
            ActorManager am = NetworkedManagerBase<ActorManager>.softInstance;
            if (am == null || hero == null) return result;
            foreach (Entity e in am.allEntities)
            {
                if (e == null || e == hero || e.IsNullInactiveDeadOrKnockedOut()) continue;
                if (!hero.GetRelation(e).HasFlag(EntityRelation.Enemy)) continue;
                Vector3 d = e.agentPosition - centre; d.y = 0f;
                if (d.sqrMagnitude <= radius * radius) result.Add(e);
            }
            return result;
        }

        // Cooldown cut on the hero's Q, W, E and Movement skills.
        public static void ReduceCooldowns(Hero hero, float seconds)
        {
            if (hero == null || hero.Skill == null || seconds <= 0f) return;
            foreach (SkillTrigger s in new[] { hero.Skill.Q, hero.Skill.W, hero.Skill.E, hero.Skill.Movement })
            {
                if (s == null) continue;
                try { hero.ApplyCooldownReduction(s, seconds, scaled: false); } catch { }
            }
        }
    }
}
