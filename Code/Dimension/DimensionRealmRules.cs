using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    public enum DimensionInvasionOutcome
    {
        Repelled = 0,
        Breached = 1
    }

    public enum DimensionPendingEvent
    {
        None = 0,
        SpaceRift = 1,
        VoidInvasion = 2
    }

    /// <summary>
    /// 维度空间纯数值规则（无 UnityEngine / WorldBox 依赖，可单测）。
    /// 口径：超能能量 = CultivationData.GetEnergy；空间能量 = 全局 _realmEnergy（唯一钱包）。
    /// 收益换风险：总倍率 = 主宰基础倍率 × (1 + 0.2×(等级-1)) × 稳定系数（不稳腰斩）。
    /// 维持费 = 等级 × 100 × 主宰基础倍率；付不起即能量不稳并触发惩罚。
    /// </summary>
    public static class DimensionRealmRules
    {
        public const int BaseSize = 100;
        public const int SizePerLevel = 20;
        public const float LevelMultiplierStep = 0.2f;
        public const float UnstableMultiplierFactor = 0.5f;

        public const int UpgradeCost = 10000;
        public const int LifeformCost = 50000;
        /// <summary>能量生命形态持续 180 游戏日 = 3 年（本模组 60 = 1 年）。</summary>
        public const float LifeformDuration = 180f;

        public const int ChargeCostBase = 1000;
        public const int ChargeYield = 100;

        public const int BaseEnergyRegen = 10;
        public const int InhabitantEnergyBase = 50;
        public const int OwnerEnergyBonus = 500;
        public const int MaintenancePerLevel = 100;

        public const float MinBonus = 0.5f;
        public const float MaxBonus = 3.0f;

        // 能量不稳惩罚（第一年：份额损失 + 失控增长；连续第二年：驱逐/伤亡）
        public const float UnstableEnergyLossRate = 0.10f;
        public const float UnstableTurbulenceGain = 10f;
        public const float StableTurbulenceDecay = 5f;
        public const float UnstableExpelChance = 0.30f;
        public const float UnstableExpelHpLossRate = 0.15f;
        public const float UnstableOwnerHpLossRate = 0.15f;

        // 能量潮汐
        public const int TideEnergyPerLevel = 500;
        public const float TideTurbulenceRelief = 15f;

        // 事件节奏（低频 + 前兆）
        public const int SpectacleMinGapYears = 4;
        public const float SpectacleChancePerYear = 0.15f;
        public const float TideChancePerYear = 0.06f;
        public const int TideMinGapYears = 3;

        // 虚空入侵
        public const float InvasionPlunderRate = 0.30f;
        public const float InvasionBreachEnergyLossRate = 0.15f;
        public const float InvasionBreachHpLossRate = 0.20f;
        public const float InvasionBreachOwnerHpLossRate = 0.20f;
        public const float RepelledEnergyGainRate = 0.08f;
        public const float RepelledTurbulenceRelief = 10f;
        public const int InvasionSpoilsPerLevel = 250;

        // 主宰更迭（天象影响范围）
        public const int SovereignAuraRadius = 12;

        public static float ClampBonus(float pBonus)
        {
            if (float.IsNaN(pBonus)) return 1f;
            if (pBonus < MinBonus) return MinBonus;
            if (pBonus > MaxBonus) return MaxBonus;
            return pBonus;
        }

        public static int SizeForLevel(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return BaseSize + (lv - 1) * SizePerLevel;
        }

        public static float LevelMultiplier(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return 1f + (lv - 1) * LevelMultiplierStep;
        }

        /// <summary>总修炼倍率（面板展示口径，不含稳定系数）。</summary>
        public static float TotalMultiplier(float pBaseBonus, int pLevel)
        {
            return ClampBonus(pBaseBonus) * LevelMultiplier(pLevel);
        }

        /// <summary>实际生效倍率：能量不稳时腰斩。</summary>
        public static float EffectiveMultiplier(float pBaseBonus, int pLevel, bool pStable)
        {
            float total = TotalMultiplier(pBaseBonus, pLevel);
            return pStable ? total : total * UnstableMultiplierFactor;
        }

        /// <summary>每年空间能量维持费：等级越高、主宰倍率开得越高，费用越贵。</summary>
        public static float AnnualUpkeep(int pLevel, float pBaseBonus)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return lv * MaintenancePerLevel * ClampBonus(pBaseBonus);
        }

        /// <summary>居民每年贡献：11 阶 50、12 阶 100、13 阶 150。</summary>
        public static int InhabitantIncome(int pTier)
        {
            if (pTier < 11) return 0;
            return InhabitantEnergyBase * (pTier - 10);
        }

        public static int AnnualIncome(IReadOnlyList<int> pInhabitantTiers, bool pHasOwner)
        {
            int income = BaseEnergyRegen;
            if (pInhabitantTiers != null)
            {
                for (int i = 0; i < pInhabitantTiers.Count; i++) income += InhabitantIncome(pInhabitantTiers[i]);
            }
            if (pHasOwner) income += OwnerEnergyBonus;
            return income;
        }

        public static int ChargeCost(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return ChargeCostBase * lv;
        }

        public static float SettleEnergy(float pCurrent, float pIncome, float pUpkeep)
        {
            float v = pCurrent + pIncome - pUpkeep;
            return v < 0f ? 0f : v;
        }

        /// <summary>结算后是否稳定：有居民时，本年总收入必须够付维持费（付不起即不稳）。</summary>
        public static bool IsStableAfterSettle(float pBefore, float pIncome, float pUpkeep, int pInhabitantCount)
        {
            if (pInhabitantCount <= 0) return true;
            return pBefore + pIncome >= pUpkeep;
        }

        public static int InhabitantUnstableEnergyLoss(float pEnergy)
        {
            if (pEnergy <= 0f) return 0;
            return (int)Math.Floor(pEnergy * UnstableEnergyLossRate);
        }

        public static int UpgradeCostFor(int pLevel)
        {
            return UpgradeCost;
        }

        public static int LifeformCostFor(int pLevel)
        {
            return LifeformCost;
        }

        // ---------- 虚空入侵 ----------

        /// <summary>单名居民防守战力：11 阶 35、12 阶 60、13 阶 85。</summary>
        public static int UnitDefensePower(int pTier)
        {
            if (pTier < 11) return 0;
            return 35 + (pTier - 11) * 25;
        }

        public static int DefensePower(IReadOnlyList<int> pInhabitantTiers)
        {
            int sum = 0;
            if (pInhabitantTiers != null)
            {
                for (int i = 0; i < pInhabitantTiers.Count; i++) sum += UnitDefensePower(pInhabitantTiers[i]);
            }
            return sum;
        }

        /// <summary>入侵强度随空间等级水涨船高：1 级 62，5 级 150，10 级 260。</summary>
        public static int InvasionStrength(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return 40 + lv * 22;
        }

        public static int InvaderCountForLevel(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            int n = 1 + (lv - 1) / 2;
            return n > 4 ? 4 : n;
        }

        public static DimensionInvasionOutcome ResolveInvasion(int pDefense, int pAttack)
        {
            return pDefense >= pAttack ? DimensionInvasionOutcome.Repelled : DimensionInvasionOutcome.Breached;
        }

        public static int InvasionPlunder(float pRealmEnergy)
        {
            if (pRealmEnergy <= 0f) return 0;
            return (int)Math.Floor(pRealmEnergy * InvasionPlunderRate);
        }

        public static int InvasionSpoils(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return InvasionSpoilsPerLevel * lv;
        }

        /// <summary>失守时被拖入虚空的非主宰居民数：只要营地里还有非主宰居民，至少折损 1 人（改人口）。</summary>
        public static int BreachCasualtyCount(int pNonOwnerInhabitants)
        {
            return pNonOwnerInhabitants > 0 ? 1 : 0;
        }

        // ---------- 能量生命 ----------

        public static bool CanCreateLifeform(int pTier)
        {
            return pTier >= 13;
        }

        public static int TideEnergyGain(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return TideEnergyPerLevel * lv;
        }
    }
}