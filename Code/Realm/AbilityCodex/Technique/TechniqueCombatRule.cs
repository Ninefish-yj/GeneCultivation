using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 战斗 AI 选招（450 条名册技巧的非领域部分）· 纯逻辑：不碰 Unity / Actor，供 TechniqueCombatCast 与无头单测共用。
    /// 领域技（17 条名册真领域 + 119 条合成领域）由 <see cref="TechniqueDomainCast"/> 独立额度释放，这里只选其余 433 条；
    /// 两边合起来覆盖全部 450 条名册技巧。
    /// </summary>
    public static class TechniqueCombatRule
    {
        /// <summary>AI 扫描最近敌人的最大距离（格）。</summary>
        public const float MaxEnemyTiles = 9f;

        /// <summary>该技巧是否以施法者自身为中心（无需敌方目标）。</summary>
        public static bool IsSelfCentered(TechniqueRow pRow)
        {
            return pRow.EffectKind == AbilityEffectKind.Heal
                || pRow.EffectKind == AbilityEffectKind.Shield
                || pRow.EffectKind == AbilityEffectKind.Buff
                || (pRow.EffectKind == AbilityEffectKind.Utility
                    && (pRow.Pattern == AbilityFxPattern.Buff || pRow.Pattern == AbilityFxPattern.Field));
        }

        /// <summary>该技巧的有效射程（格）：非自身向技巧至少 6 格，大半径技巧按 3×半径放大（与 TechniqueAim 同口径）。</summary>
        public static float RangeTiles(TechniqueRow pRow)
        {
            if (IsSelfCentered(pRow)) return 0f;
            float r = pRow.Radius * 3f;
            return r > 6f ? r : 6f;
        }

        /// <summary>是否为一般 AI 战斗选招候选：名册行且不是领域技（领域走独立额度）。</summary>
        public static bool IsCombatCandidate(TechniqueRow pRow)
        {
            return !string.IsNullOrEmpty(pRow.Id) && !pRow.IsDomain;
        }

        /// <summary>技巧自付气血代价比例（与 AbilityKit.HealthCostRatio 同口径，纯行表版）。</summary>
        public static float HealthCostRatio(TechniqueRow pRow)
        {
            switch (pRow.CostKind)
            {
                case AbilityCostKind.Health:
                case AbilityCostKind.Blood:
                case AbilityCostKind.Soul:
                    return pRow.CostValue;
                case AbilityCostKind.Lifespan:
                case AbilityCostKind.Time:
                    return pRow.CostValue * 0.35f;
                default:
                    return 0f;
            }
        }

        /// <summary>
        /// 单条技巧当前能否被 AI 释放：存活 + 境界达标 + 冷却已好 + 气血付得起代价；
        /// 非自身向技巧还要求存在敌人且距离不超过其射程。
        /// </summary>
        public static bool CanCast(TechniqueRow pRow, bool pAlive, int pRealmTier, bool pCooldownReady,
            bool pCostOk, bool pHasEnemy, float pEnemyDistance)
        {
            if (!pAlive || string.IsNullOrEmpty(pRow.Id)) return false;
            if (!pCooldownReady || !pCostOk) return false;
            if (pRealmTier < pRow.RequireRealmTier) return false;
            if (!IsSelfCentered(pRow))
            {
                if (!pHasEnemy || pEnemyDistance > RangeTiles(pRow)) return false;
            }
            return true;
        }

        /// <summary>
        /// 从候选行里选一条可放技巧；按 <paramref name="pRotation"/> 轮转，冷却/资格变化时仍能覆盖到其余候选。
        /// 返回索引；无可用返回 -1。
        /// </summary>
        public static int SelectIndex(IReadOnlyList<TechniqueRow> pRows, int pRealmTier,
            Func<TechniqueRow, bool> pCooldownReady, Func<TechniqueRow, bool> pCostOk,
            bool pHasEnemy, float pEnemyDistance, int pRotation)
        {
            if (pRows == null || pRows.Count == 0) return -1;
            var eligible = new List<int>(pRows.Count);
            for (int i = 0; i < pRows.Count; i++)
            {
                TechniqueRow row = pRows[i];
                if (!IsCombatCandidate(row)) continue;
                bool ready = pCooldownReady == null || pCooldownReady(row);
                bool cost = pCostOk == null || pCostOk(row);
                if (!CanCast(row, true, pRealmTier, ready, cost, pHasEnemy, pEnemyDistance)) continue;
                eligible.Add(i);
            }
            if (eligible.Count == 0) return -1;
            int k = pRotation % eligible.Count;
            if (k < 0) k += eligible.Count;
            return eligible[k];
        }
    }
}
