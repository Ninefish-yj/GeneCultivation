// ============================================================
// 文件: Code/Patches/TraitSyncPatches.cs
// 职责: 玩家用调试/特质编辑器改境界特质时，立刻把 custom_data 里的阶位同步过去。
// 背景: 境界存在 custom_data("ds_tier") 里，特质只是展示；不改数据就等于"给了特质没突破"。
// v0.47.33:
//   1. 补齐 ActorTrait 重载（原版特质编辑器走 addTrait(ActorTrait) → 原来只挂 string 重载，改特质不触发联动）；
//   2. 阶位解析改为"扫描数字"，兼容 ds_tier_01_xxx 与将来的其它后缀。
// ============================================================
using System;
using HarmonyLib;
using Code.Data;

namespace Code.Patches
{
    /// <summary>特质 id → 阶位 → 数据落地（供各重载共用）</summary>
    internal static class TraitTierSync
    {
        private const string PREFIX = "ds_tier_";

        /// <summary>从 ds_tier_NN_xxx 里解析阶位；不是境界特质返回 false</summary>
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

        /// <summary>把阶位写进数据（必要时强制落地），并按需播放突破演出</summary>
        public static void Apply(Actor pActor, int pWantTier, string pTraitID)
        {
            if (pActor == null) return;
            int now = CultivationData.GetRealmTier(pActor);
            if (now == pWantTier) return;

            try { CultivationData.SetRealmTier(pActor, pWantTier, allowBigJump: true); }
            catch (Exception) { }

            if (CultivationData.GetRealmTier(pActor) != pWantTier)
            {
                try { CultivationData.ForceRealmTier(pActor, pWantTier); } catch (Exception) { }
            }

            try { Code.Combat.Fx.CombatFxDirector.BreakthroughCeremony(pActor, pWantTier); } catch (Exception) { }
            Code.Core.DSDebug.Verbose("[特质同步] " + pActor.getName() + " 特质 " + pTraitID + " → 阶位 " + pWantTier);
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.addTrait), new Type[] { typeof(string), typeof(bool) })]
    internal static class TraitSyncOnAddStringPatch
    {
        private static void Postfix(Actor __instance, string pTraitID)
        {
            if (TraitTierSync.TryParseTier(pTraitID, out int tier)) TraitTierSync.Apply(__instance, tier, pTraitID);
            try { CultivationData.SyncFromTraits(__instance); } catch (Exception) { }
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.addTrait), new Type[] { typeof(ActorTrait), typeof(bool) })]
    internal static class TraitSyncOnAddAssetPatch
    {
        private static void Postfix(Actor __instance, ActorTrait pTrait)
        {
            if (pTrait == null) return;
            string id = null;
            try { id = pTrait.id; } catch (Exception) { }
            if (TraitTierSync.TryParseTier(id, out int tier)) TraitTierSync.Apply(__instance, tier, id);
            try { CultivationData.SyncFromTraits(__instance); } catch (Exception) { }
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.removeTrait), new Type[] { typeof(string) })]
    internal static class TraitSyncOnRemoveStringPatch
    {
        private static void Postfix(Actor __instance, string pTraitID)
        {
            if (__instance == null) return;
            if (!TraitTierSync.TryParseTier(pTraitID, out _)) return;
            // 移除高阶特质时不回退数据（避免降阶丢能量/记录），只做一次刷新
            try { CultivationData.SyncFromTraits(__instance); } catch (Exception) { }
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.removeTrait), new Type[] { typeof(ActorTrait) })]
    internal static class TraitSyncOnRemoveAssetPatch
    {
        private static void Postfix(Actor __instance, ActorTrait pTrait)
        {
            if (__instance == null || pTrait == null) return;
            try { CultivationData.SyncFromTraits(__instance); } catch (Exception) { }
        }
    }
}
