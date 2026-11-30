
using System;
using HarmonyLib;
using UnityEngine;
using Code.Combat;
using Code.Core;

namespace Code.UI
{
    [HarmonyPatch(typeof(UnitWindow), "showStatsRows")]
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
                UnitOwnStatsRows.AddRow(__instance, "副手武器", weaponName);
            }
            catch (Exception ex)
            {
                DSDebug.Verbose("[GeneCultivation] 副手武器行异常: " + ex.Message);
            }
        }

        private static string GetWeaponDisplayName(string assetId)
        {
            if (assetId == OffhandWeaponSystem.OFFHAND_ENERGY_BLADE_ID) return OFFHAND_BLADE_NAME;
            try
            {
                var asset = AssetManager.items.get(assetId);
                if (asset != null && !string.IsNullOrEmpty(asset.id)) return asset.id;
            }
            catch { }
            return assetId;
        }
    }
}
