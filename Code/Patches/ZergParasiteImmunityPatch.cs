// ============================================================
// v0.39.5: mid/high realm units are immune to zerg parasitism.
//
// The zerg mod's Neural Parasite works by calling
//   target.SetOriginal_kingdom(target.kingdom.id);
//   target.setKingdom(caster.kingdom);
// so blocking setKingdom is enough to stop the conversion
// (the status effect alone no longer flips allegiance).
//
// Rule: realm >= 6 cannot be converted INTO a zerg kingdom by this
// path. Existing zerg units are untouched, and any other kingdom
// change (rebellion, vanilla) still passes through.
// ============================================================
using HarmonyLib;
using UnityEngine;

namespace Code.Patches
{
    [HarmonyPatch(typeof(Actor), "setKingdom", new[] { typeof(Kingdom) })]
    internal static class ZergParasiteImmunityPatch
    {
        private const int IMMUNE_TIER = 6;

        private static bool Prefix(Actor __instance, Kingdom pKingdom)
        {
            try
            {
                if (__instance == null || pKingdom == null) return true;
                int tier = Code.Data.CultivationData.GetRealmTier(__instance);
                if (tier < IMMUNE_TIER) return true;

                string from = KingdomId(__instance.kingdom);
                string to = KingdomId(pKingdom);
                if (from.Length == 0 || to.Length == 0) return true;

                bool toZerg = IsZergKingdom(to);
                bool fromZerg = IsZergKingdom(from);
                if (toZerg && !fromZerg)
                {
                    Code.Core.DSDebug.Verbose("[GeneCultivation] " + __instance.getName()
                        + "（" + tier + " 阶）免疫虫族寄生/感染转化");
                    return false;
                }
            }
            catch (System.Exception) { }
            return true;
        }

        private static string KingdomId(Kingdom k)
        {
            try
            {
                if (k == null) return "";
                if (k.asset != null && !string.IsNullOrEmpty(k.asset.id)) return k.asset.id;
                return k.name ?? "";
            }
            catch (System.Exception) { return ""; }
        }

        private static bool IsZergKingdom(string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            return id.IndexOf("zerg", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
