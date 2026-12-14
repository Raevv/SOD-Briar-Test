// Briar can never have a shield (design choice, 2026-12-14: Shape of Dreams has no passive Health regeneration, her
// sustain is her healing). Whatever the source (herself, an ally, an essence, a memory, a monster...), every shield
// the game gives goes through one of these, all patched here (server; the shown shield is the synced sum):
//   - Actor.ProcessShieldAmount(amount, target): amount of StatusEffect.DoShield / ShieldEffect.AddAmount -> 0
//     (DoShield then fires no "shield given" event);
//   - ShieldEffect.AddAmount: skipped (it would still fire its event with 0);
//   - ShieldEffect.amount setter: a few contents write it directly -> never above 0 on Briar.
// Written in the passive's description (BriarTexts.BuildPassiveText).
using HarmonyLib;

namespace BriarMod
{
    internal static class BriarNoShield
    {
        private static int _logs;
        public static bool Blocks(Entity e) => e is Hero_Briar;

        public static void Log(string how, float amount)
        {
            if (amount > 0.001f && _logs++ < 30) BriarLog.Info($"Shield blocked on Briar ({how}): {amount:0.#}");
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.ProcessShieldAmount))]
    internal static class Patch_Actor_ProcessShieldAmount
    {
        private static void Postfix(Entity target, ref float __result)
        {
            if (!BriarNoShield.Blocks(target)) return;
            BriarNoShield.Log("given", __result);
            __result = 0f;
        }
    }

    [HarmonyPatch(typeof(ShieldEffect), nameof(ShieldEffect.AddAmount))]
    internal static class Patch_ShieldEffect_AddAmount
    {
        private static bool Prefix(ShieldEffect __instance, float originalAmount)
        {
            if (!BriarNoShield.Blocks(__instance.victim)) return true;
            BriarNoShield.Log("added", originalAmount);
            return false;
        }
    }

    [HarmonyPatch(typeof(ShieldEffect), nameof(ShieldEffect.amount), MethodType.Setter)]
    internal static class Patch_ShieldEffect_Amount
    {
        private static void Prefix(ShieldEffect __instance, ref float value)
        {
            if (value <= 0f || !BriarNoShield.Blocks(__instance.victim)) return;
            BriarNoShield.Log("set", value);
            value = 0f;
        }
    }
}
