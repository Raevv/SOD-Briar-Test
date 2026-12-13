using System.Collections.Generic;
using Mirror;
using UnityEngine;

// Shared code for LoL champion mods. The 15 item/rune star effects (server), values from LolStarCatalog's texts.
namespace SodLol
{
    // ---------------------------------------------------------------- Destruction

    public sealed class StarLethalTempo : LolStarLogic
    {
        private static readonly float[] AsPerStack = { 2.5f, 3f, 3.5f, 4f };
        private int _stacks; private float _expires;
        public override void OnAttackHit(Entity target, bool crit)
        {
            _expires = Now + 6f;
            if (_stacks < 6) { _stacks++; MarkBonusDirty(); ShowStacks(_stacks); }
        }
        public override void Tick(float now)
        {
            if (_stacks > 0 && now >= _expires) { _stacks = 0; MarkBonusDirty(); ShowStacks(0); }
        }
        public override void AddBonus(StatBonus b) => b.attackSpeedPercentage += L(AsPerStack) * _stacks;
        public override void OnDetach() { _stacks = 0; ShowStacks(0); }
        public override string Describe() => $"stacks={_stacks}";
    }

    public sealed class StarConqueror : LolStarLogic
    {
        private static readonly float[] PerStack = { 1.5f, 2f, 2.5f, 3f };
        private static readonly float[] HealPct = { 6f, 8f, 10f, 12f };
        private int _stacks; private float _expires;
        public override void OnAnyHit(Entity target, bool fromSkill)
        {
            _expires = Now + 5f;
            if (_stacks < 6) { _stacks++; MarkBonusDirty(); ShowStacks(_stacks); }
        }
        public override void OnAttackHit(Entity target, bool crit)
        {
            if (_stacks >= 6) Heal(Mathf.Max(AD, AP) * L(HealPct) / 100f);
        }
        public override void Tick(float now)
        {
            if (_stacks > 0 && now >= _expires) { _stacks = 0; MarkBonusDirty(); ShowStacks(0); }
        }
        public override void AddBonus(StatBonus b)
        {
            float v = L(PerStack) * _stacks;
            b.attackDamagePercentage += v;
            b.abilityPowerPercentage += v;
        }
        public override void OnDetach() { _stacks = 0; ShowStacks(0); }
        public override string Describe() => $"stacks={_stacks}";
    }

    public sealed class StarInfinityEdge : LolStarLogic
    {
        private static readonly float[] Chance = { 8f, 11f, 14f, 18f };
        private static readonly float[] Amp = { 15f, 20f, 25f, 30f };
        public override void AddBonus(StatBonus b)
        {
            b.critChanceFlat += L(Chance) / 100f;
            b.critAmpFlat += L(Amp) / 100f;
        }
    }

    public sealed class StarRuinedKing : LolStarLogic
    {
        private static readonly float[] CurrentHp = { 4f, 5f, 6f, 7f };
        private static readonly float[] Cap = { 60f, 70f, 80f, 100f };
        public override void OnAttackHit(Entity target, bool crit)
        {
            if (Gone(target)) return;
            float dmg = target.currentHealth * L(CurrentHp) / 100f;
            if (Rank(target) > 0) dmg = Mathf.Min(dmg, AD * L(Cap) / 100f);
            Physical(dmg, target);
        }
    }

    public sealed class StarStatikk : LolStarLogic
    {
        private static readonly float[] Ratio = { 60f, 80f, 100f, 120f };
        private int _counter;
        public override void OnAttackHit(Entity target, bool crit)
        {
            if (++_counter < 3) return;
            _counter = 0;
            float dmg = AD * L(Ratio) / 100f;
            Magic(dmg, target);
            int n = 0;
            foreach (Entity e in EnemiesNear(target.agentPosition, 4f))
            {
                if (e == target) continue;
                if (n++ >= 4) break;
                Magic(dmg, e);
            }
        }
        public override string Describe() => $"counter={_counter}/3";
    }

    public sealed class StarSeryldasGrudge : LolStarLogic
    {
        private static readonly float[] Armor = { 8f, 12f, 16f, 20f };
        public override void OnSkillHit(Entity target)
        {
            if (!Gone(target)) Effect(target, new ArmorReductionEffect { strength = L(Armor) }, 4f, "lol_star_serylda");
        }
    }

    public sealed class StarTrinityForce : LolStarLogic
    {
        private static readonly float[] Ratio = { 100f, 120f, 140f, 160f };
        public override bool IsSpellblade => true;
        public override float SpellbladeDamage(Entity target) => AD * L(Ratio) / 100f;
        public override void AddBonus(StatBonus b) => b.attackSpeedPercentage += 10f;
    }

    // ---------------------------------------------------------------- Life

    public sealed class StarBloodthirster : LolStarLogic
    {
        private static readonly float[] Steal = { 2f, 3f, 4f, 5f };
        private ShieldEffect _shield;
        public override void OnDealDamage(EventInfoDamage info)
        {
            if (Gone(hero)) return;
            float amount = info.damage.amount * L(Steal) / 100f;
            float max = hero.maxHealth;
            float missing = Mathf.Max(0f, max - hero.currentHealth);
            if (missing > 0.01f) Heal(Mathf.Min(amount, missing));
            float extra = amount - missing;
            if (extra <= 0.01f) return;
            float cap = max * 0.1f;
            if (_shield != null && _shield.isAlive) { _shield.amount = Mathf.Min(cap, _shield.amount + extra); return; }
            _shield = new ShieldEffect { amount = Mathf.Min(cap, extra) };
            Effect(hero, _shield, 6f, "lol_star_bloodthirster");
        }
        public override void OnDetach() => _shield = null;
    }

    public sealed class StarSteraksGage : LolStarLogic
    {
        private static readonly float[] Shield = { 20f, 25f, 30f, 35f };
        private float _readyAt;
        public override void OnTakeDamage(EventInfoDamage info)
        {
            if (Now < _readyAt || Gone(hero)) return;
            float max = hero.maxHealth;
            if (max <= 0f || hero.currentHealth / max >= 0.3f) return;
            _readyAt = Now + 60f;
            Effect(hero, new ShieldEffect { amount = max * L(Shield) / 100f }, 4f, "lol_star_sterak");
            LolStarRuntime.Log("Sterak's Gage shield");
        }
        public override string Describe() => Now < _readyAt ? $"cooldown {_readyAt - Now:0}s" : "ready";
    }

    public sealed class StarDeathsDance : LolStarLogic
    {
        private static readonly float[] Share = { 20f, 25f, 30f, 35f };
        private float _pool, _rate, _nextTick;
        public override bool WantsTakenDamage => true;
        public override void ProcessTakenDamage(ref DamageData data)
        {
            if (hero == null || hero.Status == null) return;
            float share = Mathf.Clamp01(L(Share) / 100f);
            float armorMult = 1f;
            if (!data.HasAttr(DamageAttribute.IgnoreArmor) && data.source != DamageData.SourceType.Pure)
                armorMult = Mathf.Max(0f, 100f / (100f + Mathf.Max(-99f, hero.Status.finalStats.armor)));
            float delayed = data.currentAmount * share * armorMult;
            if (delayed <= 0f) return;
            _pool += delayed;
            _rate += delayed / 3f;
            data.ApplyReduction(share);
        }
        public override void OnKill(Entity victim) { _pool = 0f; _rate = 0f; }
        public override void Tick(float now)
        {
            if (_pool <= 0f || now < _nextTick || hero == null) return;
            if (Gone(hero)) { _pool = _rate = 0f; return; }
            _nextTick = now + 0.5f;
            float step = Mathf.Min(_pool, Mathf.Max(_rate * 0.5f, 1f));
            _pool -= step;
            if (_pool <= 0.01f) _pool = _rate = 0f;
            float hp = hero.currentHealth;
            float loss = Mathf.Min(step, Mathf.Max(0f, hp - 1f)); // never kills
            if (loss > 0f) hero.Status.SetHealth(hp - loss);
        }
        public override void OnDetach() { _pool = _rate = 0f; }
        public override string Describe() => $"pending={_pool:0}";
    }

    public sealed class StarForceOfNature : LolStarLogic
    {
        private static readonly float[] Reduction = { 2f, 2.5f, 3f, 3.5f };
        private int _stacks; private float _lastHit = -999f;
        public override bool WantsTakenDamage => true;
        public override void ProcessTakenDamage(ref DamageData data)
        {
            if (_stacks > 0) data.ApplyReduction(Mathf.Clamp01(_stacks * L(Reduction) / 100f));
        }
        public override void OnTakeDamage(EventInfoDamage info)
        {
            _lastHit = Now;
            if (_stacks < 5) { _stacks++; MarkBonusDirty(); ShowStacks(_stacks); }
        }
        public override void Tick(float now)
        {
            if (_stacks > 0 && now - _lastHit > 4f) { _stacks = 0; MarkBonusDirty(); ShowStacks(0); }
        }
        public override void AddBonus(StatBonus b) => b.movementSpeedPercentage += _stacks * 1f;
        public override void OnDetach() { _stacks = 0; ShowStacks(0); }
        public override string Describe() => $"stacks={_stacks}";
    }

    // ---------------------------------------------------------------- Imagination

    public sealed class StarEssenceReaver : LolStarLogic
    {
        private static readonly float[] Ratio = { 80f, 100f, 120f, 140f };
        public override bool IsSpellblade => true;
        public override float SpellbladeDamage(Entity target) => AD * L(Ratio) / 100f;
        public override void OnSpellbladeProc(Entity target) => LolStarRuntime.ReduceCooldowns(hero, 0.5f);
    }

    public sealed class StarPhaseRush : LolStarLogic
    {
        private static readonly float[] Speed = { 20f, 25f, 30f, 35f };
        private Entity _target; private int _hits; private float _windowEnds, _cooldownUntil, _speedUntil; private bool _on;
        public override void OnAnyHit(Entity target, bool fromSkill)
        {
            float now = Now;
            if (now < _cooldownUntil || target == null) return;
            if (target != _target || now > _windowEnds) { _target = target; _hits = 0; _windowEnds = now + 4f; }
            if (++_hits >= 3) Trigger();
        }
        public override void OnMovementCast() { if (Now >= _cooldownUntil) Trigger(); }
        private void Trigger()
        {
            _hits = 0; _target = null;
            _cooldownUntil = Now + 10f;
            _speedUntil = Now + 3f;
            _on = true;
            MarkBonusDirty();
        }
        public override void Tick(float now) { if (_on && now >= _speedUntil) { _on = false; MarkBonusDirty(); } }
        public override void AddBonus(StatBonus b) { if (_on) b.movementSpeedPercentage += L(Speed); }
        public override string Describe() => _on ? "haste ON" : (Now < _cooldownUntil ? $"cooldown {_cooldownUntil - Now:0}s" : $"hits={_hits}");
    }

    public sealed class StarGatheringStorm : LolStarLogic
    {
        private static readonly float[] PerMinute = { 0.75f, 1f, 1.25f };
        private int _minutes = -1; private float _nextCheck;
        public override void Tick(float now)
        {
            if (now < _nextCheck) return;
            _nextCheck = now + 1f;
            GameManager gm = NetworkedManagerBase<GameManager>.softInstance;
            int m = Mathf.Max(0, Mathf.FloorToInt((gm != null ? gm.elapsedGameTime : 0f) / 60f));
            if (m != _minutes) { _minutes = m; MarkBonusDirty(); ShowStacks(m); }
        }
        public override void AddBonus(StatBonus b)
        {
            if (_minutes <= 0) return;
            float v = L(PerMinute) * _minutes;
            b.attackDamagePercentage += v;
            b.abilityPowerPercentage += v;
        }
        public override string Describe() => $"minutes={_minutes}";
    }

    public sealed class StarCollector : LolStarLogic
    {
        private static readonly float[] Crit = { 5f, 6f, 7f, 8f };
        private static readonly float[] Loot = { 7.5f, 10f, 12.5f, 15f };
        private readonly HashSet<Entity> _pending = new HashSet<Entity>();
        private float _dropped; private bool _executing;

        public override void OnDealDamage(EventInfoDamage info)
        {
            if (_executing || hero == null) return;
            Entity t = info.victim;
            if (!BelowLine(t) || _pending.Contains(t)) return;
            if (!hero.GetRelation(t).HasFlag(EntityRelation.Enemy)) return;
            _pending.Add(t);
            runtime.StartCoroutine(ExecuteNextFrame(t));
        }

        private System.Collections.IEnumerator ExecuteNextFrame(Entity t)
        {
            yield return null;
            _pending.Remove(t);
            if (hero == null || Gone(hero) || !BelowLine(t)) yield break;
            _executing = true;
            try { hero.PureDamage(t.currentHealth + 1f, 0f).SetActor(hero).Dispatch(t); }
            finally { _executing = false; }
        }

        private static bool BelowLine(Entity t)
        {
            if (Gone(t)) return false;
            int rank = Rank(t);
            if (rank >= 2 || t.maxHealth <= 0f) return false;
            float line = rank == 1 ? 5f : 10f;
            return t.currentHealth > 0f && t.currentHealth <= t.maxHealth * line / 100f;
        }

        public override void OnKill(Entity victim)
        {
            if (hero == null || victim == null || Rank(victim) >= 2 || Random.value * 100f >= L(Loot)) return;
            PickupManager pm = NetworkedManagerBase<PickupManager>.softInstance;
            if (pm == null) return;
            float mult = Rank(victim) == 1 ? 3f : 1f;
            Vector3 at = victim.transform.position;
            GameManager gm = NetworkedManagerBase<GameManager>.softInstance;
            int gold = DewMath.RandomRoundToInt(gm != null ? gm.GetAdjustedGoldAmount_Income(2f * mult) : 2f * mult);
            int dust = DewMath.RandomRoundToInt(3f * mult);
            if (gold > 0) pm.DropGold(isKillGold: false, isGivenByOtherPlayer: false, gold, at, hero);
            if (dust > 0) pm.DropDreamDust(isGivenByOtherPlayer: false, dust, at, hero);
            bool wasActive = _dropped >= 250f;
            _dropped = Mathf.Min(250f, _dropped + gold + dust);
            ShowStacks(Mathf.FloorToInt(_dropped));
            if (!wasActive && _dropped >= 250f) MarkBonusDirty();
        }

        public override void AddBonus(StatBonus b) { if (_dropped >= 250f) b.critChanceFlat += L(Crit) / 100f; }
        public override void OnDetach() => _pending.Clear();
        public override string Describe() => $"dropped={_dropped:0}/250";
    }
}
