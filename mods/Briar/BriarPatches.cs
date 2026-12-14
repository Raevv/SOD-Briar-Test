using System.Collections.Generic;
using DewInternal;
using HarmonyLib;
using UnityEngine;

namespace BriarMod
{
    // Harmony patches applied by BriarModBehaviour (harmony.PatchAll) and removed in its OnDestroy.

    // DewResources.LoadRaw(guid) normally asks Addressables. Our GUIDs aren't Addressables keys:
    // serve the runtime objects instead. Everything else (GetByType/GetByName/GetNetworkedPrefab,
    // variants) goes through LoadRaw, so this single patch covers them.
    [HarmonyPatch(typeof(DewResources), "LoadRaw")]
    internal static class Patch_DewResources_LoadRaw
    {
        private static bool Prefix(string guid, ref Object __result)
        {
            long t = BriarPerf.Begin();
            try
            {
                if (guid != null && BriarRegistry.ObjectsByGuid.TryGetValue(guid, out Object obj))
                {
                    __result = obj;
                    return false;
                }
                return true;
            }
            finally { BriarPerf.End(BriarPerf.LoadRaw, t); }
        }
    }

    // Preload(guid) would start an Addressables load of our fake GUID (the lobby preloads every hero).
    [HarmonyPatch(typeof(DewResources), nameof(DewResources.Preload))]
    internal static class Patch_DewResources_Preload
    {
        private static bool Prefix(string guid) => guid == null || !BriarRegistry.ObjectsByGuid.ContainsKey(guid);
    }

    // The build profile whitelists heroes/skins (DewGameContentSettings.availableHeroes). Allow ours.
    [HarmonyPatch(typeof(Dew), nameof(Dew.IsHeroIncludedInGame))]
    internal static class Patch_Dew_IsHeroIncludedInGame
    {
        private static void Postfix(string type, ref bool __result)
        {
            long t = BriarPerf.Begin();
            if (type == BriarRegistry.HeroName && BriarRegistry.IsRegistered) __result = true;
            BriarPerf.End(BriarPerf.HeroIncluded, t);
        }
    }

    // HeroSkill.GetLoadoutSkills filters the loadout through this whitelist too.
    [HarmonyPatch(typeof(Dew), nameof(Dew.IsSkillIncludedInGame))]
    internal static class Patch_Dew_IsSkillIncludedInGame
    {
        private static void Postfix(string type, ref bool __result)
        {
            long t = BriarPerf.Begin();
            if (type != null && type.StartsWith("St_Briar", System.StringComparison.Ordinal) && BriarRegistry.IsRegistered) __result = true;
            BriarPerf.End(BriarPerf.SkillIncluded, t);
        }
    }

    // Briar's constellation stars (BriarLoadout): same whitelist idea as skills.
    [HarmonyPatch(typeof(Dew), nameof(Dew.IsStarIncludedInGame))]
    internal static class Patch_Dew_IsStarIncludedInGame
    {
        private static void Postfix(string type, ref bool __result)
        {
            if (type != null && type.StartsWith(BriarLoadout.StarPrefix, System.StringComparison.Ordinal) && BriarRegistry.IsRegistered) __result = true;
        }
    }

    // Briar's star icons in full colour (list, loadout slots, details), not tinted with the tab colour.
    // The game's startup "X Stardust refunded" message about our stars (LolStarSave takes that stardust back).
    [HarmonyPatch(typeof(MessageManager), nameof(MessageManager.ShowMessage))]
    internal static class Patch_MessageManager_ShowMessage
    {
        private static bool Prefix(DewMessageSettings msg)
        {
            try { return SodLol.LolStarSave.AdjustRefundMessage(msg); }
            catch { return true; }
        }
    }

    [HarmonyPatch(typeof(UI_StarIcon), nameof(UI_StarIcon.Setup))]
    internal static class Patch_UI_StarIcon_Setup
    {
        private static void Postfix(UI_StarIcon __instance, StarEffect s, bool isLocked, bool isIncompatible, bool isEquipped)
        {
            if (s == null || !s.GetType().Name.StartsWith(BriarLoadout.StarPrefix, System.StringComparison.Ordinal)) return;
            try { SodLol.LolStarSetup.ShowFullColour(__instance, s, -1f, isLocked, isIncompatible, isEquipped); }
            catch (System.Exception e) { BriarLog.Warn("star icon colour: " + e.Message); }
        }
    }

    [HarmonyPatch(typeof(Dew), nameof(Dew.IsSkinIncludedInGame))]
    internal static class Patch_Dew_IsSkinIncludedInGame
    {
        private static void Postfix(string type, ref bool __result)
        {
            long t = BriarPerf.Begin();
            if (type != null && type.StartsWith("Skin_Briar", System.StringComparison.Ordinal) && BriarRegistry.IsRegistered) __result = true;
            BriarPerf.End(BriarPerf.SkinIncluded, t);
        }
    }

    // UI texts. The game reads "<HeroType>_Name", "_Subtitle", "_Description"... from DewLocalization.data.ui.
    // Keys we define come from BriarTexts; any other Hero_Briar*/Skin_Briar* key falls back to Vesper's text.
    internal static partial class BriarTexts
    {
        public static readonly Dictionary<string, string> Ui = new Dictionary<string, string>
        {
            { "Hero_Briar_Name", "Briar" },
            { "Hero_Briar_Subtitle", "The Restrained Hunger (placeholder)" },
            { "Hero_Briar_Description", "Work in progress: Briar currently borrows Vesper's body and memories." },
            { "Skin_Briar_Default_Name", "Briar" },
        };

        // Skill texts live in DewLocalization.data.skills["<St_ name minus St_>"] (DewLocalization.GetSkillKey).
        // Our own texts (BuildQText, BuildPassiveText), values from static fields of St_Briar_Q / St_Briar_P.
        public const string QKey = "Briar_Q";
        private const string QSourceKey = "R_Chomp";
        private static readonly List<Dictionary<string, SkillData>> _injected = new List<Dictionary<string, SkillData>>();

        public static void EnsureSkillTexts(PerLanguageLocalizationData d)
        {
            if (d?.skills == null || !BriarRegistry.IsRegistered) return;
            BriarLoadout.EnsureTexts(d, _injectedLoadout); // Flash/Ghost + star texts
            if (!d.skills.ContainsKey(PKey))
            {
                RegisterPassiveFields();
                d.skills[PKey] = BuildPassiveText();
                if (!_injected.Contains(d.skills)) _injected.Add(d.skills);
            }
            if (!d.skills.ContainsKey(WKey)) { d.skills[WKey] = BuildWText(); if (!_injected.Contains(d.skills)) _injected.Add(d.skills); }
            EnsureRText(d); // R Certain Death (BriarR.cs)
            if (BriarRegistry.EPrefab != null && !d.skills.ContainsKey(EKey)) { d.skills[EKey] = BuildEText(); if (!_injected.Contains(d.skills)) _injected.Add(d.skills); }
            if (d.skills.ContainsKey(QKey)) return;
            if (!d.skills.TryGetValue(QSourceKey, out SkillData src) || src == null) return;
            _qConfigCount = Mathf.Max(1, src.configs.Count); // one text per trigger config (same count as Chomp)
            d.skills[QKey] = BuildQText();
            if (!_injected.Contains(d.skills)) _injected.Add(d.skills);
        }

        private static int _qConfigCount = 1;

        public static void RefreshQText()
        {
            foreach (Dictionary<string, SkillData> skills in _injected)
                if (skills != null && skills.ContainsKey(QKey)) skills[QKey] = BuildQText();
        }

        // Head Rush, values from St_Briar_Q's static ScalingValues (BriarQTuning.Apply) and BriarQSettings.
        private static SkillData BuildQText()
        {
            BriarQSettings s = BriarQTuning.S;
            string Y(string t) => "<color=yellow>" + t + "</color>";
            string N(float v) => v.ToString("0.##");
            var n = new List<LocaleNode>();
            void T(string t) => n.Add(new LocaleNode { type = LocaleNodeType.Text, textData = t });
            void E(string field, string format) => n.Add(Expr("St_Briar_Q::" + field, format));

            if (s.healthCostPercent > 0f) T($"Costs {N(s.healthCostPercent)}% of current {Y("Health")}. ");
            T($"{Y("Briar")} leaps to the target enemy, dealing ");
            E("qDamage", "#,##0");
            T($" {Y("physical damage")}");
            if (s.stunDuration > 0f) T($", {Y("stunning")} it for {N(s.stunDuration)} seconds");
            T($" and reducing its {Y("Armor")} by ");
            E("qArmorShred", "P0");
            T($" for {N(s.armorShredDuration)} seconds.");
            if (s.appliesOnHit) T($" Applies {Y("on-hit effects")}.");

            var data = new SkillData { memory = "Briar pounces on her prey. (Placeholder: Chomp's visuals.)", configs = new List<SkillConfigData>() };
            for (int i = 0; i < _qConfigCount; i++)
            {
                data.configs.Add(new SkillConfigData
                {
                    name = "Head Rush",
                    description = n,
                    shortDescription = "Leap to an enemy: physical damage, stun and Armor reduction."
                });
            }
            return data;
        }

        // ------------------------------------------------------------ W Blood Frenzy (common memory), 3 configs
        public const string WKey = "Briar_W";

        public static void RefreshWText()
        {
            foreach (Dictionary<string, SkillData> skills in _injected)
                if (skills != null && skills.ContainsKey(WKey)) skills[WKey] = BuildWText();
        }

        private static SkillData BuildWText()
        {
            BriarWSettings s = BriarW.S;
            string Y(string t) => "<color=yellow>" + t + "</color>";
            string N(float v) => v.ToString("0.##");
            List<LocaleNode> Frenzy()
            {
                var n = new List<LocaleNode>();
                void T(string t) => n.Add(new LocaleNode { type = LocaleNodeType.Text, textData = t });
                void E(string f, string fmt) => n.Add(Expr("St_Briar_W::" + f, fmt));
                if (s.healthCostPercent > 0f) T($"Costs {N(s.healthCostPercent)}% of current {Y("Health")}. ");
                T($"Dash forward and enter a {Y("Frenzy")} for {N(s.frenzyDuration)} seconds if an enemy is nearby. " +
                  $"While frenzied, gain ");
                E("wAttackSpeed", "P0");
                T($" {Y("Attack Speed")} and ");
                E("wMoveSpeed", "P0");
                T($" {Y("Movement Speed")}, but lose control of movement and attacks: chase and attack the nearest enemy. " +
                  $"{Y("Basic attacks")} deal ");
                E("wAttackDamage", "P0");
                T(" damage");
                if (s.cleaveRadius > 0f) T($" and hit enemies around the target (no {Y("Bleed")})");
                T($". The {Y("Frenzy")} ends early if no enemy is left nearby. Cast again: {Y("Snack Attack")}.");
                return n;
            }
            List<LocaleNode> Snack()
            {
                var n = new List<LocaleNode>();
                void T(string t) => n.Add(new LocaleNode { type = LocaleNodeType.Text, textData = t });
                void E(string f, string fmt) => n.Add(Expr("St_Briar_W::" + f, fmt));
                T($"The next {Y("basic attack")} deals ");
                E("wSnackDamage", "#,##0");
                T($" bonus {Y("physical damage")} plus {N(s.snackMissingHpPercent)}% of the target's missing {Y("Health")} " +
                  $"({N(s.snackMonsterMultiplier)}% against monsters), and {Y("restores")} Health equal to ");
                E("wSnackHeal", "P0");
                T(" of the damage dealt.");
                T(s.snackEndsFrenzy ? $" Ends the {Y("Frenzy")}." : $" Once per {Y("Blood Frenzy")} cast; the {Y("Frenzy")} goes on.");
                return n;
            }
            var data = new SkillData { memory = "Briar gives in to the hunger.", configs = new List<SkillConfigData>() };
            data.configs.Add(new SkillConfigData { name = "Blood Frenzy", description = Frenzy(), shortDescription = "Dash, then frenzy: forced attacks on the nearest enemy, bonus speed." });
            data.configs.Add(new SkillConfigData { name = "Snack Attack", description = Snack(), shortDescription = "Empowered attack: bonus damage and heal." });
            data.configs.Add(new SkillConfigData { name = "Snack Attack", description = Snack(), shortDescription = "Next frenzied attack is a Snack Attack." });
            return data;
        }

        // ------------------------------------------------------------ E Chilling Scream (common memory), 1 config
        public const string EKey = "Briar_E";

        public static void RefreshEText()
        {
            foreach (Dictionary<string, SkillData> skills in _injected)
                if (skills != null && skills.ContainsKey(EKey)) skills[EKey] = BuildEText();
        }

        private static SkillData BuildEText()
        {
            BriarESettings s = BriarE.S;
            string Y(string t) => "<color=yellow>" + t + "</color>";
            string N(float v) => v.ToString("0.##");
            var n = new List<LocaleNode>();
            void T(string t) => n.Add(new LocaleNode { type = LocaleNodeType.Text, textData = t });
            void E(string f, string fmt) => n.Add(Expr("St_Briar_E::" + f, fmt));
            if (s.healthCostPercent > 0f) T($"Costs {N(s.healthCostPercent)}% of current {Y("Health")}. ");
            T($"{Y("Briar")} charges a scream in the target direction for up to {N(s.chargeTime)} second(s), unable to move, attack or cast");
            if (s.unstoppableWhileCharging) T($" but {Y("Unstoppable")}");
            T($". While charging, she takes {N(s.damageReductionPercent)}% less damage and {Y("restores")} ");
            E("eHealTick", "P1");
            T($" of her maximum {Y("Health")} every {N(s.healInterval)} seconds. Cast again (or at full charge) to unleash the scream: " +
              $"deals up to ");
            E("eMaxDamage", "#,##0");
            T($" {Y("magic damage")} (by charge) and {Y("slows")} enemies hit by {N(s.slowPercent)}% for {N(s.slowDuration)} seconds. " +
              $"Range {N(s.rangeMin)} to {N(s.rangeMax)} m. At full charge, enemies are {Y("knocked back")}; those slammed into a wall take ");
            E("eWallDamage", "#,##0");
            T($" bonus {Y("magic damage")} and are {Y("stunned")} for {N(s.wallStunDuration)} seconds. Ends {Y("Blood Frenzy")}.");
            var data = new SkillData { memory = "Briar lets out a chilling scream.", configs = new List<SkillConfigData>() };
            for (int i = 0; i < _eConfigCount; i++)
                data.configs.Add(new SkillConfigData
                {
                    name = "Chilling Scream", description = n,
                    shortDescription = "Charge, heal and resist, then scream: magic damage and slow. Full charge: knockback, stun against walls."
                });
            return data;
        }

        private static int _eConfigCount = 1;
        public static void SetEConfigCount(int n) => _eConfigCount = Mathf.Max(1, n);

        private static LocaleNode Expr(string key, string format) => new LocaleNode
        {
            type = LocaleNodeType.Expression,
            expressionData = new ExpressionData
            {
                raw = key, format = format,
                nodes = new List<ExpressionChildNode> { new ExpressionChildNode { type = ExpressionChildNodeType.FieldName, value = key } }
            }
        };

        public static void RemoveSkillTexts()
        {
            foreach (Dictionary<string, SkillData> skills in _injected) { skills?.Remove(QKey); skills?.Remove(PKey); skills?.Remove(WKey); skills?.Remove(RKey); skills?.Remove(EKey); }
            _injected.Clear();
            BriarLoadout.RemoveTexts(_injectedLoadout);
            _injectedLoadout.Clear();
        }

        private static readonly List<object> _injectedLoadout = new List<object>();

        // ------------------------------------------------------------ passive (Identity) text
        // Same structure as the game's skill texts (e.g. Vesper's Resolve): yellow keywords, and values that are
        // expressions on fields: the game renders them with the stat icon (AD, bonus HP) and the level icon,
        // computed with the passive's level. Fields: St_Briar_P's static ScalingValues (BriarPassive.Apply).
        public const string PKey = "Briar_P";

        public static void RefreshPassiveText()
        {
            foreach (Dictionary<string, SkillData> skills in _injected)
                if (skills != null && skills.ContainsKey(PKey)) skills[PKey] = BuildPassiveText();
        }

        private static SkillData BuildPassiveText()
        {
            BriarPassiveSettings s = BriarPassive.S;
            string Y(string t) => "<color=yellow>" + t + "</color>";
            var n = new List<LocaleNode>();
            void T(string t) => n.Add(new LocaleNode { type = LocaleNodeType.Text, textData = t });
            void E(string field, string format) => n.Add(new LocaleNode
            {
                type = LocaleNodeType.Expression,
                expressionData = new ExpressionData
                {
                    raw = "St_Briar_P::" + field, format = format,
                    nodes = new List<ExpressionChildNode> { new ExpressionChildNode { type = ExpressionChildNodeType.FieldName, value = "St_Briar_P::" + field } }
                }
            });
            string N(float v) => v.ToString("0.##");

            T($"{Y("Basic attacks")} and {Y("abilities")} apply {Y("Bleed")} to enemies for {N(s.bleedDuration)} seconds, stacking up to {s.maxStacks} times. " +
              $"{Y("Bleed")} deals ");
            E("bleedTick", "#,##0.#");
            T($" {Y("physical damage")} every {N(s.tickInterval)} seconds, increased by {N(s.extraStackPercent)}% per additional stack. " +
              $"{Y("Briar")} {Y("restores")} Health equal to ");
            E("bleedHeal", "P0");
            T($" of the {Y("Bleed")} damage dealt. When a bleeding enemy dies, {Y("Briar")} {Y("restores")} {N(s.killHealPercent)}% of its remaining {Y("Bleed")} damage. " +
              $"{Y("Healing")} {Y("Briar")} gives herself is increased by up to ");
            E("healAmp", "P0");
            T($", based on her missing {Y("Health")}. {Y("Briar")} can never gain {Y("Shield")}, whatever its source.");

            var data = new SkillData { memory = "Briar's hunger feeds on blood.", configs = new List<SkillConfigData>() };
            data.configs.Add(new SkillConfigData
            {
                name = "Crimson Curse",
                description = n,
                shortDescription = "Attacks and abilities make enemies bleed and heal Briar. Stronger healing at low Health. Cannot gain Shield."
            });
            return data;
        }

        // The game resolves "Type::field" through DewLocalization.buildData.fieldInfos, built at startup from the
        // stock texts only: add ours (static fields, read live so a settings change shows at once).
        private static bool _fieldsRegistered;
        private static void RegisterPassiveFields()
        {
            if (_fieldsRegistered) return;
            try
            {
                var dict = AccessTools.Field(typeof(DewLocalizationBuildData), "_fieldInfos").GetValue(DewLocalization.buildData)
                    as Dictionary<string, DewFieldInfo>;
                if (dict == null) { BriarLog.Warn("Passive text: no fieldInfos (values will show as errors)"); return; }
                foreach ((System.Type type, string f) in new[] {
                    (typeof(St_Briar_P), "bleedTick"), (typeof(St_Briar_P), "bleedHeal"), (typeof(St_Briar_P), "healAmp"),
                    (typeof(St_Briar_Q), "qDamage"), (typeof(St_Briar_Q), "qArmorShred"), (typeof(St_Briar_Q), "qCooldown"),
                    (typeof(St_Briar_W), "wAttackSpeed"), (typeof(St_Briar_W), "wMoveSpeed"), (typeof(St_Briar_W), "wAttackDamage"),
                    (typeof(St_Briar_W), "wSnackDamage"), (typeof(St_Briar_W), "wSnackHeal"),
                    (typeof(St_Briar_E), "eMaxDamage"), (typeof(St_Briar_E), "eMinDamage"), (typeof(St_Briar_E), "eWallDamage"), (typeof(St_Briar_E), "eHealTick") })
                {
                    var fi = type.GetField(f);
                    dict[type.Name + "::" + f] = new DewFieldInfo
                    {
                        requiresTarget = false,
                        valueGetters = new System.Func<object, object>[] { _ => fi.GetValue(null) },
                        isProperty = false
                    };
                }
                _fieldsRegistered = true;
            }
            catch (System.Exception e) { BriarLog.Error("Passive text: field registration failed", e); }
        }

        public static bool TryGet(string key, out string value)
        {
            value = null;
            if (key == null || !BriarRegistry.IsRegistered) return false;
            bool ours = key.StartsWith("Hero_Briar", System.StringComparison.Ordinal) || key.StartsWith("Skin_Briar", System.StringComparison.Ordinal);
            if (!ours) return false;
            if (Ui.TryGetValue(key, out value)) return true;
            string fallback = key.Replace("Hero_Briar", "Hero_Vesper").Replace("Skin_Briar", "Skin_Vesper");
            return DewLocalization.data != null && DewLocalization.data.ui != null && DewLocalization.data.ui.TryGetValue(fallback, out value);
        }
    }

    // Every localization lookup goes through this getter: make sure our skill texts exist in the current language.
    [HarmonyPatch(typeof(DewLocalization), nameof(DewLocalization.data), MethodType.Getter)]
    internal static class Patch_DewLocalization_Data
    {
        private static void Postfix(PerLanguageLocalizationData __result)
        {
            long t = BriarPerf.Begin();
            BriarTexts.EnsureSkillTexts(__result);
            BriarPerf.End(BriarPerf.LocData, t);
        }
    }

    [HarmonyPatch(typeof(DewLocalization), nameof(DewLocalization.GetUIValue), typeof(string))]
    internal static class Patch_DewLocalization_GetUIValue
    {
        private static bool Prefix(string key, ref string __result)
        {
            long t = BriarPerf.Begin();
            try
            {
                if (BriarTexts.TryGet(key, out string v)) { __result = v; return false; }
                return true;
            }
            finally { BriarPerf.End(BriarPerf.UiValue, t); }
        }
    }

    [HarmonyPatch(typeof(DewLocalization), nameof(DewLocalization.TryGetUIValue))]
    internal static class Patch_DewLocalization_TryGetUIValue
    {
        private static bool Prefix(string key, ref string value, ref bool __result)
        {
            long t = BriarPerf.Begin();
            try
            {
                if (BriarTexts.TryGet(key, out string v)) { value = v; __result = true; return false; }
                return true;
            }
            finally { BriarPerf.End(BriarPerf.TryUiValue, t); }
        }
    }
}
