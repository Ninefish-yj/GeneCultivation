
using System;
using HarmonyLib;
using UnityEngine;
using Code.Combat;
using Code.Core;

namespace Code.UI
{
    [HarmonyPatch(typeof(UnitWindow), nameof(UnitWindow.showStatsRows))]
    public static class UnitWindowOffhandRow
    {
        private const string OFFHAND_BLADE_NAME = "能量刃";

        [HarmonyPostfix]
        public static void Postfix(UnitWindow __instance)
        {
            try
            {
                Actor actor = UnitWindowIntegration.GetUnitActor(__instance);
                if (actor == null || !actor.isAlive()) return;

                string assetId = OffhandWeaponSystem.GetOffhandAssetId(actor);
                if (string.IsNullOrEmpty(assetId)) return;

                string weaponName = GetWeaponDisplayName(assetId);
                UnitOwnStatsRows.AddRow(__instance, UILocalization.Tr("副手武器", "Offhand"), weaponName);
            }
            catch (Exception ex)
            { Code.Core.Safe.Report("UnitWindowOffhandRow", ex); }
        }

        private static string GetWeaponDisplayName(string assetId)
        {
            if (assetId == OffhandWeaponSystem.OFFHAND_ENERGY_BLADE_ID) return UILocalization.Tr(OFFHAND_BLADE_NAME, "Energy Blade");
            try
            {
                var asset = AssetManager.items.get(assetId);
                if (asset != null && !string.IsNullOrEmpty(asset.id)) return asset.id;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowOffhandRow", __safeEx); }
            return assetId;
        }
    }
}
