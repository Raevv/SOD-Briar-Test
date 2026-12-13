using System;
using System.Collections.Generic;

// Shared code for LoL champion mods. Catalogue of the constellation stars based on LoL items and runes.
// Values, max levels, required mastery levels and prices: the same as richie's Yone mod (inventory 2026-12-13).
// A mod picks the keys it wants and gives each one a StarEffect subclass named Se_Star_<Hero>_<D|L|I|F>_<Key>.
namespace SodLol
{
    public sealed class LolStarDef
    {
        public string key;          // e.g. "LethalTempo"
        public StarType type;       // tab: Destruction, Life, Imagination, Flexible
        public int maxLevel;
        public int requiredLevel;   // hero mastery level needed to buy it
        public int[] price;         // stardust per level (length = maxLevel)
        public string icon;         // PNG file name in the mod's icon folder
        public string name, desc, lore;
        public Func<LolStarLogic> create;
    }

    public static class LolStarCatalog
    {
        private static string V(string t) => "<color=yellow>" + t + "</color>";
        private static string H(string t) => "<color=#6fdc8c>" + t + "</color>";
        private static string K(string t) => "<color=#e38b7b>" + t + "</color>";

        public static readonly LolStarDef[] All =
        {
            // ---------------------------------------------------------------- Destruction
            new LolStarDef { key = "LethalTempo", type = StarType.Destruction, maxLevel = 4, requiredLevel = 0, price = new[] { 30, 30, 30, 40 },
                icon = "Rune_LethalTempo.png", name = "Lethal Tempo", create = () => new StarLethalTempo(),
                desc = $"Basic attacks grant a stack for {V("6")}s (max {V("6")}), each giving {V("2.5/3/3.5/4")}% attack speed.",
                lore = "The blade has found the beat. All that's left is to keep up." },
            new LolStarDef { key = "Conqueror", type = StarType.Destruction, maxLevel = 4, requiredLevel = 0, price = new[] { 30, 30, 30, 40 },
                icon = "Rune_Conqueror.png", name = "Conqueror", create = () => new StarConqueror(),
                desc = $"Basic attacks and skill hits grant a stack for {V("5")}s (max {V("6")}), each giving {V("1.5/2/2.5/3")}% attack damage and ability power. " +
                       $"At full stacks, basic attacks heal for {H("6/8/10/12%")} of the higher of your attack damage and ability power.",
                lore = "Noxus asks only what you can take." },
            new LolStarDef { key = "InfinityEdge", type = StarType.Destruction, maxLevel = 4, requiredLevel = 15, price = new[] { 40, 40, 40, 50 },
                icon = "Item_InfinityEdge.png", name = "Infinity Edge", create = () => new StarInfinityEdge(),
                desc = $"+{V("8/11/14/18")}% critical strike chance and +{V("15/20/25/30")}% critical strike damage.",
                lore = "Nothing is uncuttable, only swung too slowly." },
            new LolStarDef { key = "RuinedKing", type = StarType.Destruction, maxLevel = 4, requiredLevel = 10, price = new[] { 30, 30, 40, 40 },
                icon = "Item_Botrk.png", name = "Blade of the Ruined King", create = () => new StarRuinedKing(),
                desc = $"Basic attacks deal an extra {V("4/5/6/7")}% of the target's current health as physical damage (at most {V("60/70/80/100")}% AD per hit against elites and bosses).",
                lore = "The Ruined King's blade drinks deep." },
            new LolStarDef { key = "Statikk", type = StarType.Destruction, maxLevel = 4, requiredLevel = 10, price = new[] { 30, 30, 40, 40 },
                icon = "Item_Statikk.png", name = "Statikk Shiv", create = () => new StarStatikk(),
                desc = $"Every {V("3")}rd basic attack releases lightning that deals {V("60/80/100/120")}% AD magic damage to the target and up to {V("4")} enemies within {V("4")} m.",
                lore = "A thunderstorm sealed in a sheath." },
            new LolStarDef { key = "SeryldasGrudge", type = StarType.Destruction, maxLevel = 4, requiredLevel = 15, price = new[] { 40, 40, 40, 50 },
                icon = "Item_Serylda.png", name = "Serylda's Grudge", create = () => new StarSeryldasGrudge(),
                desc = $"Skill hits lower the enemy's armor by {V("8/12/16/20")} for {V("4")}s.",
                lore = "Her grudge runs cold enough to pierce any plate." },
            new LolStarDef { key = "TrinityForce", type = StarType.Destruction, maxLevel = 4, requiredLevel = 5, price = new[] { 30, 30, 40, 40 },
                icon = "Item_Trinity.png", name = "Trinity Force", create = () => new StarTrinityForce(),
                desc = $"+{V("10")}% attack speed. {K("Spellblade")}: after casting a skill, your next basic attack within {V("10")}s deals an extra {V("100/120/140/160")}% AD physical damage ({V("1.5")}s cooldown). " +
                       "Shares one Spellblade with Essence Reaver: the stronger one counts.",
                lore = "Three weapons' souls forged into one metal." },

            // ---------------------------------------------------------------- Life
            new LolStarDef { key = "Bloodthirster", type = StarType.Life, maxLevel = 4, requiredLevel = 0, price = new[] { 30, 30, 30, 40 },
                icon = "Item_Bloodthirster.png", name = "Bloodthirster", create = () => new StarBloodthirster(),
                desc = $"Heal for {H("2/3/4/5%")} of the damage you deal; at full health the extra healing becomes a shield of up to {V("10")}% max health ({V("6")}s).",
                lore = "This blade is never sated." },
            new LolStarDef { key = "SteraksGage", type = StarType.Life, maxLevel = 4, requiredLevel = 5, price = new[] { 30, 30, 40, 40 },
                icon = "Item_Sterak.png", name = "Sterak's Gage", create = () => new StarSteraksGage(),
                desc = $"Taking damage below {V("30")}% health grants a shield of {H("20/25/30/35%")} max health for {V("4")}s ({V("60")}s cooldown).",
                lore = "Strength when it is needed most." },
            new LolStarDef { key = "DeathsDance", type = StarType.Life, maxLevel = 4, requiredLevel = 20, price = new[] { 50, 40, 50, 50 },
                icon = "Item_DeathsDance.png", name = "Death's Dance", create = () => new StarDeathsDance(),
                desc = $"{V("20/25/30/35")}% of the damage you take is lost over {V("3")}s instead (it can't kill you). Kills clear what is still pending.",
                lore = "The dancer puts off the pain until the music ends." },
            new LolStarDef { key = "ForceOfNature", type = StarType.Life, maxLevel = 4, requiredLevel = 25, price = new[] { 60, 40, 50, 50 },
                icon = "Item_ForceOfNature.png", name = "Force of Nature", create = () => new StarForceOfNature(),
                desc = $"Taking damage grants a stack (max {V("5")}), each reducing damage taken by {V("2/2.5/3/3.5")}% and giving {V("1")}% move speed. Stacks clear after {V("4")}s without damage.",
                lore = "Weather the storm." },

            // ---------------------------------------------------------------- Imagination
            new LolStarDef { key = "EssenceReaver", type = StarType.Imagination, maxLevel = 4, requiredLevel = 10, price = new[] { 30, 30, 40, 40 },
                icon = "Item_EssenceReaver.png", name = "Essence Reaver", create = () => new StarEssenceReaver(),
                desc = $"{K("Spellblade")}: after casting a skill, your next basic attack within {V("10")}s deals an extra {V("80/100/120/140")}% AD physical damage " +
                       $"and reduces the cooldowns of your Q, W, E and Movement skills by {V("0.5")}s ({V("1.5")}s cooldown). Shares one Spellblade with Trinity Force.",
                lore = "Power drawn from every strike." },
            new LolStarDef { key = "PhaseRush", type = StarType.Imagination, maxLevel = 4, requiredLevel = 0, price = new[] { 30, 30, 30, 40 },
                icon = "Rune_PhaseRush.png", name = "Phase Rush", create = () => new StarPhaseRush(),
                desc = $"Hitting the same enemy {V("3")} times within {V("4")}s (attacks or skills), or using your Movement skill (Flash, Ghost...), grants {V("20/25/30/35")}% move speed for {V("3")}s ({V("10")}s cooldown).",
                lore = "Strike, then vanish." },
            new LolStarDef { key = "GatheringStorm", type = StarType.Imagination, maxLevel = 3, requiredLevel = 10, price = new[] { 30, 30, 40 },
                icon = "Rune_GatheringStorm.png", name = "Gathering Storm", create = () => new StarGatheringStorm(),
                desc = $"Every {V("minute")} of the run, gain {V("0.75/1/1.25")}% attack damage and ability power, uncapped.",
                lore = "The longer the fight, the stronger the storm." },
            new LolStarDef { key = "Collector", type = StarType.Imagination, maxLevel = 4, requiredLevel = 5, price = new[] { 30, 30, 40, 40 },
                icon = "Item_Collector.png", name = "The Collector", create = () => new StarCollector(),
                desc = $"Your damage executes enemies below {V("10")}% health (elites {V("5")}%, bosses never); enemies you kill have a {V("7.5/10/12.5/15")}% chance to drop " +
                       $"{V("2")} gold and {V("3")} dream dust (elites x{V("3")}). After dropping {V("250")} gold and dream dust in total, gain +{V("5/6/7/8")}% critical strike chance.",
                lore = "Death and taxes." },
        };

        private static Dictionary<string, LolStarDef> _byKey;
        public static LolStarDef Get(string key)
        {
            if (_byKey == null)
            {
                _byKey = new Dictionary<string, LolStarDef>(StringComparer.Ordinal);
                foreach (LolStarDef d in All) _byKey[d.key] = d;
            }
            return key != null && _byKey.TryGetValue(key, out LolStarDef def) ? def : null;
        }

        public static string TabLetter(StarType t) => t == StarType.Destruction ? "D" : t == StarType.Life ? "L" : t == StarType.Imagination ? "I" : "F";
    }
}
