using System.Collections.Generic;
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
            if (guid != null && BriarRegistry.ObjectsByGuid.TryGetValue(guid, out Object obj))
            {
                __result = obj;
                return false;
            }
            return true;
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
            if (type == BriarRegistry.HeroName && BriarRegistry.IsRegistered) __result = true;
        }
    }

    [HarmonyPatch(typeof(Dew), nameof(Dew.IsSkinIncludedInGame))]
    internal static class Patch_Dew_IsSkinIncludedInGame
    {
        private static void Postfix(string type, ref bool __result)
        {
            if (type != null && type.StartsWith("Skin_Briar") && BriarRegistry.IsRegistered) __result = true;
        }
    }

    // UI texts. The game reads "<HeroType>_Name", "_Subtitle", "_Description"... from DewLocalization.data.ui.
    // Keys we define come from BriarTexts; any other Hero_Briar*/Skin_Briar* key falls back to Vesper's text.
    internal static class BriarTexts
    {
        public static readonly Dictionary<string, string> Ui = new Dictionary<string, string>
        {
            { "Hero_Briar_Name", "Briar" },
            { "Hero_Briar_Subtitle", "The Restrained Hunger (placeholder)" },
            { "Hero_Briar_Description", "Work in progress: Briar currently borrows Vesper's body and memories." },
            { "Skin_Briar_Default_Name", "Briar" },
        };

        public static bool TryGet(string key, out string value)
        {
            value = null;
            if (key == null || !BriarRegistry.IsRegistered) return false;
            bool ours = key.StartsWith("Hero_Briar") || key.StartsWith("Skin_Briar");
            if (!ours) return false;
            if (Ui.TryGetValue(key, out value)) return true;
            string fallback = key.Replace("Hero_Briar", "Hero_Vesper").Replace("Skin_Briar", "Skin_Vesper");
            return DewLocalization.data != null && DewLocalization.data.ui != null && DewLocalization.data.ui.TryGetValue(fallback, out value);
        }
    }

    [HarmonyPatch(typeof(DewLocalization), nameof(DewLocalization.GetUIValue), typeof(string))]
    internal static class Patch_DewLocalization_GetUIValue
    {
        private static bool Prefix(string key, ref string __result)
        {
            if (BriarTexts.TryGet(key, out string v)) { __result = v; return false; }
            return true;
        }
    }

    [HarmonyPatch(typeof(DewLocalization), nameof(DewLocalization.TryGetUIValue))]
    internal static class Patch_DewLocalization_TryGetUIValue
    {
        private static bool Prefix(string key, ref string value, ref bool __result)
        {
            if (BriarTexts.TryGet(key, out string v)) { value = v; __result = true; return false; }
            return true;
        }
    }
}
