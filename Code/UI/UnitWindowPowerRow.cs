
using System;
using HarmonyLib;
using Code.Combat;
using Code.Core;

namespace Code.UI
{
    [HarmonyPatch(typeof(UnitWindow), "showStatsRows")]
    public static class UnitWindowPowerRow
    {
        [HarmonyPostfix]
        public static void Postfix(UnitWindow __instance)
        {
            try
            {
                Actor actor = UnitWindowIntegration.GetUnitActor(__instance);
                if (actor == null || !actor.isAlive()) return;

                float power = CombatPowerCalculator.Calculate(actor);
                if (power <= 0f) return;

                string value = power >= 10000f
                    ? (power / 10000f).ToString("0.0") + "万"
                    : power.ToString("0");
                UnitOwnStatsRows.AddRow(__instance, "战力", value);
            }
            catch (Exception ex)
            {
                DSDebug.Verbose("[GeneCultivation] 战力行异常: " + ex.Message);
            }
        }
    }
}
