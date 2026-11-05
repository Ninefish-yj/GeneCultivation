// ============================================================
// 特质 → 数据同步补丁（v0.28.8）
// 问题：玩家用调试/编辑器给单位"登神"特质，但境界存在 custom_data 里，
//       只有年度结算/读档时才 SyncFromTraits → 看起来"给了特质没突破"。
// 做法：拦截 Actor.addTrait / removeTrait，凡是 ds_tier_* 特质立刻同步数据（含突破演出）。
// ============================================================
using System;
using HarmonyLib;
using Code.Data;

namespace Code.Patches
{
    [HarmonyPatch(typeof(Actor), nameof(Actor.addTrait), new Type[] { typeof(string), typeof(bool) })]
    internal static class TraitSyncOnAddPatch
    {
        private static void Postfix(Actor __instance, string pTraitID)
        {
            try
            {
                if (__instance == null || string.IsNullOrEmpty(pTraitID)) return;
                if (!pTraitID.StartsWith("ds_tier_", StringComparison.Ordinal)) return;

                // v0.28.75：不再只依赖 SyncFromTraits 的内部判定——直接从 trait id 解析阶位并强制落地
                int wantTier = 0;
                try
                {
                    string digits = pTraitID.Substring("ds_tier_".Length, 2);   // "01".."13"
                    int.TryParse(digits, out wantTier);
                }
                catch (Exception) { }

                if (wantTier >= 1 && wantTier <= 13)
                {
                    int now = CultivationData.GetRealmTier(__instance);
                    if (now != wantTier)
                    {
                        CultivationData.SetRealmTier(__instance, wantTier, allowBigJump: true);
                        if (CultivationData.GetRealmTier(__instance) != wantTier)
                        {
                            // 仍不一致：直接写字段兜底（防止其它同步逻辑把它拉回去）
                            CultivationData.ForceRealmTier(__instance, wantTier);
                        }
                        try { Code.Combat.Fx.CombatFxDirector.BreakthroughCeremony(__instance, wantTier); } catch (Exception) { }
                        Code.Core.DSDebug.Verbose("[特质同步] " + __instance.getName() + " 特质 " + pTraitID + " → 阶位 " + wantTier);
                    }
                }

                CultivationData.SyncFromTraits(__instance);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[特质同步] addTrait 失败: " + e.Message);
            }
        }
    }

    [HarmonyPatch(typeof(Actor), "removeTrait", new Type[] { typeof(string) })]
    internal static class TraitSyncOnRemovePatch
    {
        private static void Postfix(Actor __instance, string pTraitID)
        {
            try
            {
                if (__instance == null || string.IsNullOrEmpty(pTraitID)) return;
                if (!pTraitID.StartsWith("ds_tier_", StringComparison.Ordinal)) return;
                // 移除高阶特质时不回退数据（避免降阶丢能量/记录），只做一次刷新
                CultivationData.SyncFromTraits(__instance);
            }
            catch (Exception) { }
        }
    }
}