
using HarmonyLib;
using Code.Core;
using Code.Data;

namespace Code.Combat
{
    [HarmonyPatch(typeof(Actor), nameof(Actor.restoreHealth))]
    public static class HealthSuppressionIntPatch
    {
        static bool Prefix(Actor __instance, int pVal)
        {
            if (!DSConfigManager.EnableGlobalHealthSuppression) return true;
            if (pVal <= 0) return true;
            if (__instance == null || !__instance.isAlive()) return true;

            long id = __instance.id;
            if (AnnualTickDriver.IsInCombatSuppression(id))
            {
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.restoreHealthPercent))]
    public static class HealthSuppressionPercentPatch
    {
        static bool Prefix(Actor __instance, float pVal)
        {
            if (!DSConfigManager.EnableGlobalHealthSuppression) return true;
            if (pVal <= 0f) return true;
            if (__instance == null || !__instance.isAlive()) return true;

            long id = __instance.id;
            if (AnnualTickDriver.IsInCombatSuppression(id))
            {
                return false;
            }
            return true;
        }
    }
}
