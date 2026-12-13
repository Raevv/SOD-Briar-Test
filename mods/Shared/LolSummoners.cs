using System;
using System.Collections;
using Mirror;
using UnityEngine;

// Shared code for LoL champion mods (compiled into each mod, see mods/Shared/README.md).
// Flash / Ghost: the Movement slot ("dodge") replaced by LoL's summoner spells.
// Same behaviour as richie's Yone/Ezreal/Nasus mods (reimplemented, no dependency on them):
//  - the trigger is a clone of the hero's stock dodge, so it keeps its cooldown and charges;
//  - nothing is spawned: the effect is applied by code on the server;
//  - Flash: blink 5 m in the cast direction, invulnerable 0.35 s; Ghost: +40% move speed for 3 s.
// The choice before the run is the game's own loadout picker: HeroSkill.loadoutMovement = [Flash, Ghost].
namespace SodLol
{
    public static class LolSummoners
    {
        public const float FlashDistance = 5f;
        public const float FlashInvulnerable = 0.35f;
        public const float GhostSpeedPercent = 40f;
        public const float GhostDuration = 3f;

        public static Action<string> Log = _ => { };

        // Turns a clone of a stock dodge into Flash or Ghost: no spawned instance or status effect,
        // cast at once in the move/aim direction. Cooldown and charges stay the dodge's.
        public static void Configure(SkillTrigger st, Sprite icon, bool flash)
        {
            foreach (TriggerConfig c in st.configs)
            {
                c.spawnedInstanceRef = default;
                c.appliedStatusEffectRef = null;
                c.isActive = true;
                c.alwaysCastImmediately = true;
                c.castByMoveDirectionByDefault = true;
                c.castByMoveDirectionGamepad = true;
                c.faceForward = false;
                c.canReceiveCooldownReduction = true;
                if (c.castMethod == null) c.castMethod = new CastMethodData();
                if (flash)
                {
                    c.castMethod.type = CastMethodType.Arrow;
                    c.castMethod._length = FlashDistance;
                    c.castMethod._width = 1f;
                }
                else
                {
                    c.castMethod.type = CastMethodType.None;
                }
                c.castMethod._range = FlashDistance;
                if (icon != null) c.triggerIcon = icon;
            }
        }

        public static Vector3 Direction(Hero hero, CastInfo info)
        {
            Vector3 d = Vector3.zero;
            if (info.point != Vector3.zero) d = info.point - hero.transform.position;
            else if (Mathf.Abs(info.angle) > 0.0001f) d = info.forward;
            d.y = 0f;
            if (d.sqrMagnitude < 0.0001f) { d = hero.transform.forward; d.y = 0f; }
            if (d.sqrMagnitude < 0.0001f) d = Vector3.forward;
            return d.normalized;
        }

        // Server: blink to the farthest walkable point on the line (same as Yone: Dew.GetValidAgentDestination_*).
        public static void DoFlash(SkillTrigger trigger, Hero hero, CastInfo info)
        {
            if (hero == null || !NetworkServer.active) return;
            Vector3 dir = Direction(hero, info);
            Vector3 start = hero.transform.position;
            Vector3 wanted = start + dir * FlashDistance;
            Vector3 dest;
            try
            {
                dest = Dew.GetValidAgentDestination_LinearSweep(start, wanted);
                Vector3 moved = dest - start; moved.y = 0f;
                if (moved.sqrMagnitude < 0.09f) dest = Dew.GetValidAgentDestination_Closest(start, wanted);
            }
            catch { dest = start; }
            trigger.CreateBasicEffect(hero, new InvulnerableEffect(), FlashInvulnerable, "lol_flash_invul", DuplicateEffectBehavior.UsePrevious);
            hero.Teleport(hero, dest);
            // The move order given before the Flash (click-to-move destination, or the spot where the hero
            // stood) survives the warp: the hero would walk back to it. Clear it; held movement keys
            // give a new direction on the next frame.
            try { hero.Control.ClearMovement(); } catch (Exception e) { Log("Flash: ClearMovement failed: " + e.Message); }
            Log($"Flash {Vector3.Distance(start, dest):0.0} m");
            if (trigger is LolFlashTrigger ft)
            {
                try { ft.OnFlashed(hero, start, dest); } catch (Exception e) { Log("Flash FX failed: " + e.Message); }
            }
        }

        public static void DoGhost(Hero hero)
        {
            if (hero == null || !NetworkServer.active) return;
            LolGhostRuntime rt = hero.GetComponent<LolGhostRuntime>() ?? hero.gameObject.AddComponent<LolGhostRuntime>();
            rt.Activate(hero);
            Log($"Ghost +{GhostSpeedPercent}% for {GhostDuration} s");
        }
    }

    // Server only: a temporary move speed bonus on the hero.
    public sealed class LolGhostRuntime : MonoBehaviour
    {
        private Hero _hero;
        private StatBonus _bonus;
        private Coroutine _routine;

        public void Activate(Hero hero)
        {
            _hero = hero;
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            RemoveBonus();
            _bonus = new StatBonus { movementSpeedPercentage = LolSummoners.GhostSpeedPercent };
            _hero.Status.AddStatBonus(_bonus);
            yield return new WaitForSeconds(LolSummoners.GhostDuration);
            RemoveBonus();
            _routine = null;
        }

        private void RemoveBonus()
        {
            if (_bonus != null && _hero != null && _hero.Status != null)
            {
                try { _hero.Status.RemoveStatBonus(_bonus); } catch { }
            }
            _bonus = null;
        }

        private void OnDestroy() => RemoveBonus();
    }

    // Base classes: each mod declares its own sealed subclass (unique type name, e.g. St_Briar_Flash).
    public abstract class LolFlashTrigger : SkillTrigger
    {
        // Server, after the warp: each mod plays its own effects here (e.g. Briar: networked LoL Flash FX).
        public virtual void OnFlashed(Hero hero, Vector3 from, Vector3 to) { }

        public override AbilityInstance OnCastComplete(int configIndex, CastInfo info)
        {
            AbilityInstance ai = null;
            try { ai = base.OnCastComplete(configIndex, info); } catch (Exception e) { LolSummoners.Log("Flash base cast: " + e.Message); }
            if (isServer)
            {
                try { LolSummoners.DoFlash(this, info.caster as Hero, info); }
                catch (Exception e) { LolSummoners.Log("Flash failed: " + e); }
            }
            return ai;
        }
    }

    public abstract class LolGhostTrigger : SkillTrigger
    {
        public override AbilityInstance OnCastComplete(int configIndex, CastInfo info)
        {
            AbilityInstance ai = null;
            try { ai = base.OnCastComplete(configIndex, info); } catch (Exception e) { LolSummoners.Log("Ghost base cast: " + e.Message); }
            if (isServer)
            {
                try { LolSummoners.DoGhost(info.caster as Hero); }
                catch (Exception e) { LolSummoners.Log("Ghost failed: " + e); }
            }
            return ai;
        }
    }
}
