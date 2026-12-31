
using System;
using HarmonyLib;
using Code.Combat;
using Code.Core;

namespace Code.UI
{
    [HarmonyPatch(typeof(UnitWindow), nameof(UnitWindow.showStatsRows))]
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

                string value = UILocalization.IsEnglishUI
                    ? (power >= 1000f ? (power / 1000f).ToString("0.0") + "K" : power.ToString("0"))
                    : (power >= 10000f ? (power / 10000f).ToString("0.0") + "万" : power.ToString("0"));
                UnitOwnStatsRows.AddRow(__instance, UILocalization.Tr("战力", "Power"), value);
            }
            catch (Exception ex)
            { Code.Core.Safe.Report("UnitWindowPowerRow", ex); }
        }
    }
}
