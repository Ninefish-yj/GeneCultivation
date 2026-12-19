using System;
using HarmonyLib;
using Code.Data;

namespace Code.Patches
{
    internal static class TraitTierSync
    {
        private const string PREFIX = "ds_tier_";

        public static bool TryParseTier(string pTraitID, out int pTier)
        {
            pTier = 0;
            if (string.IsNullOrEmpty(pTraitID)) return false;
            if (!pTraitID.StartsWith(PREFIX, StringComparison.Ordinal)) return false;

            int i = PREFIX.Length;
            int value = 0;
            bool any = false;
            while (i < pTraitID.Length && pTraitID[i] >= '0' && pTraitID[i] <= '9')
            {
                value = value * 10 + (pTraitID[i] - '0');
                any = true;
                i++;
                if (value > 99) return false;
            }
            if (!any || value < 1 || value > 13) return false;
            pTier = value;
            return true;
        }

        public static void Apply(Actor pActor, int pWantTier, string pTraitID)
        {
            if (pActor == null) return;
            int now = CultivationData.GetRealmTier(pActor);
            if (now == pWantTier) return;

            try { CultivationData.SetRealmTier(pActor, pWantTier, allowBigJump: true); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TraitSyncPatches", __safeEx); }

            if (CultivationData.GetRealmTier(pActor) != pWantTier)
            {
                Code.Core.Safe.Run("TraitSyncPatches", () => { CultivationData.ForceRealmTier(pActor, pWantTier); });
            }

            Code.Core.DSDebug.Verbose("[特质同步] " + pActor.getName() + " 特质 " + pTraitID + " → 阶位 " + pWantTier);
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.addTrait), new Type[] { typeof(string), typeof(bool) })]
    internal static class TraitSyncOnAddStringPatch
    {
        private static void Postfix(Actor __instance, string pTraitID)
        {
            if (TraitTierSync.TryParseTier(pTraitID, out int tier)) TraitTierSync.Apply(__instance, tier, pTraitID);
            Code.Core.Safe.Run("TraitSyncPatches", () => { CultivationData.SyncFromTraits(__instance); });
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.addTrait), new Type[] { typeof(ActorTrait), typeof(bool) })]
    internal static class TraitSyncOnAddAssetPatch
    {
        private static void Postfix(Actor __instance, ActorTrait pTrait)
        {
            if (pTrait == null) return;
            string id = null;
            Code.Core.Safe.Run("TraitSyncPatches", () => { id = pTrait.id; });
            if (TraitTierSync.TryParseTier(id, out int tier)) TraitTierSync.Apply(__instance, tier, id);
            Code.Core.Safe.Run("TraitSyncPatches", () => { CultivationData.SyncFromTraits(__instance); });
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.removeTrait), new Type[] { typeof(string) })]
    internal static class TraitSyncOnRemoveStringPatch
    {
        private static void Postfix(Actor __instance, string pTraitID)
        {
            if (__instance == null) return;
            if (!TraitTierSync.TryParseTier(pTraitID, out _)) return;
            Code.Core.Safe.Run("TraitSyncPatches", () => { CultivationData.SyncFromTraits(__instance); });
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.removeTrait), new Type[] { typeof(ActorTrait) })]
    internal static class TraitSyncOnRemoveAssetPatch
    {
        private static void Postfix(Actor __instance, ActorTrait pTrait)
        {
            if (__instance == null || pTrait == null) return;
            Code.Core.Safe.Run("TraitSyncPatches", () => { CultivationData.SyncFromTraits(__instance); });
        }
    }
}
