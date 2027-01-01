using System;

namespace Code.Dimension
{
    /// <summary>
    /// 维度空间 v3 晋升状态机（纯逻辑）：
    /// 11 阶开雏形；12 阶给「投影晋升」资格；13 阶给「固化晋升」资格；
    /// 主人和玩家共用准备、锁定空间能量与仪式判定。失败消耗锁定能量并进入不稳与冷却。
    /// 旧档已按旧逻辑达到的阶段由 LegacyStageGranted 保护，不降级、不补当阶仪式。
    /// </summary>
    public static class DimensionPromotionRules
    {
        public const float BaseSuccessChance = 0.75f;
        public const float BonusSuccessScale = 0.10f;
        public const float MinSuccessChance = 0.50f;
        public const float MaxSuccessChance = 0.95f;
        public const int CooldownYears = 1;

        public static DimensionSpaceStage NextStage(DimensionSpaceStage pStage)
        {
            if (pStage == DimensionSpaceStage.Embryo) return DimensionSpaceStage.Projection;
            if (pStage == DimensionSpaceStage.Projection) return DimensionSpaceStage.Solidified;
            return DimensionSpaceStage.None;
        }

        /// <summary>阶位给资格：12 阶才可升投影，13 阶才可升固化。</summary>
        public static bool IsTierQualified(int pTier, DimensionSpaceStage pTargetStage)
        {
            if (pTargetStage == DimensionSpaceStage.Projection) return pTier >= 12;
            if (pTargetStage == DimensionSpaceStage.Solidified) return pTier >= 13;
            return false;
        }

        public static int PrepareCost(DimensionSpaceStage pTargetStage, int pLevel)
        {
            int baseCost = DimensionRealmRules.UpgradeCostFor(pLevel);
            return pTargetStage >= DimensionSpaceStage.Solidified ? baseCost * 2 : baseCost;
        }

        public static float SuccessChance(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) return BaseSuccessChance;
            float bonus = DimensionRealmRules.ClampBonus(pSpace.BaseBonus);
            float chance = BaseSuccessChance + (bonus - 1f) * BonusSuccessScale;
            if (chance < MinSuccessChance) chance = MinSuccessChance;
            if (chance > MaxSuccessChance) chance = MaxSuccessChance;
            return chance;
        }

        public static DimensionPromotionPhase EvaluatePhase(UnitDimensionSpace pSpace, int pOwnerTier, int pCurrentYear)
        {
            if (pSpace == null) return DimensionPromotionPhase.None;
            DimensionSpaceStage next = NextStage(pSpace.StageEnum);
            if (next == DimensionSpaceStage.None) return DimensionPromotionPhase.None;
            if (pSpace.PromotionPhase == (int)DimensionPromotionPhase.Preparing)
            {
                if (pSpace.PromotionTargetStage == (int)next && pSpace.PromotionPreparedYear <= pCurrentYear
                    && !pSpace.IsHeirlessRuin && pSpace.Stable && IsTierQualified(pOwnerTier, next))
                    return DimensionPromotionPhase.RitualReady;
                return DimensionPromotionPhase.None;
            }
            if (pCurrentYear < pSpace.PromotionCooldownUntilYear) return DimensionPromotionPhase.None;
            if (!pSpace.Stable || pSpace.IsHeirlessRuin) return DimensionPromotionPhase.None;
            if (IsTierQualified(pOwnerTier, next)) return DimensionPromotionPhase.Eligible;
            return DimensionPromotionPhase.None;
        }

        public static bool CanPrepare(UnitDimensionSpace pSpace, int pOwnerTier, int pCurrentYear, out string pReason)
        {
            pReason = "";
            if (pSpace == null) { pReason = "space"; return false; }
            DimensionSpaceStage next = NextStage(pSpace.StageEnum);
            if (next == DimensionSpaceStage.None) { pReason = "max"; return false; }
            if (pSpace.IsHeirlessRuin) { pReason = "ruin"; return false; }
            if (pSpace.PromotionPhase == (int)DimensionPromotionPhase.Preparing) { pReason = "preparing"; return false; }
            if (pCurrentYear < pSpace.PromotionCooldownUntilYear) { pReason = "cooldown"; return false; }
            if (!pSpace.Stable) { pReason = "unstable"; return false; }
            if (!IsTierQualified(pOwnerTier, next)) { pReason = "tier"; return false; }
            int cost = PrepareCost(next, pSpace.Level);
            if (pSpace.Energy < cost) { pReason = "energy"; return false; }
            return true;
        }

        /// <summary>主动准备：从空间能量钱包预扣仪式储能并锁定。</summary>
        public static bool BeginPrepare(UnitDimensionSpace pSpace, int pOwnerTier, int pCurrentYear, out int pCost)
        {
            pCost = 0;
            if (!CanPrepare(pSpace, pOwnerTier, pCurrentYear, out _)) return false;
            DimensionSpaceStage next = NextStage(pSpace.StageEnum);
            pCost = PrepareCost(next, pSpace.Level);
            pSpace.Energy = Math.Max(0f, pSpace.Energy - pCost);
            pSpace.PromotionLockedEnergy = pCost;
            pSpace.PromotionTargetStage = (int)next;
            pSpace.PromotionPreparedYear = pCurrentYear;
            pSpace.AutoPromotionPrepared = false;
            pSpace.PromotionPhase = (int)DimensionPromotionPhase.Preparing;
            return true;
        }

        public static bool CanPerformRitual(UnitDimensionSpace pSpace, int pOwnerTier, int pCurrentYear, out string pReason)
        {
            pReason = "";
            if (pSpace == null) { pReason = "space"; return false; }
            if (pSpace.PromotionPhase != (int)DimensionPromotionPhase.Preparing) { pReason = "not_prepared"; return false; }
            DimensionSpaceStage next = NextStage(pSpace.StageEnum);
            if (next == DimensionSpaceStage.None || pSpace.PromotionTargetStage != (int)next) { pReason = "stage"; return false; }
            if (pSpace.IsHeirlessRuin) { pReason = "ruin"; return false; }
            if (!pSpace.Stable) { pReason = "unstable"; return false; }
            if (!IsTierQualified(pOwnerTier, next)) { pReason = "tier"; return false; }
            return true;
        }

        /// <summary>
        /// 举行仪式并按 roll（0~1）判定：成功升阶、Size 按 v2 口径刷新（随后由运行时扩小地图）；
        /// 失败不降级、扣掉已锁定储能、进入不稳与冷却。返回是否执行了结算。
        /// </summary>
        public static bool PerformRitual(UnitDimensionSpace pSpace, int pOwnerTier, int pCurrentYear, float pRoll, out bool pSuccess)
        {
            pSuccess = false;
            if (!CanPerformRitual(pSpace, pOwnerTier, pCurrentYear, out _)) return false;
            DimensionSpaceStage target = (DimensionSpaceStage)pSpace.PromotionTargetStage;
            int locked = pSpace.PromotionLockedEnergy;
            if (locked < 0) locked = 0;
            pSpace.PromotionLockedEnergy = 0;
            pSpace.PromotionPhase = (int)DimensionPromotionPhase.None;
            pSpace.PromotionTargetStage = 0;
            pSpace.PromotionPreparedYear = 0;
            pSpace.AutoPromotionPrepared = false;

            float chance = SuccessChance(pSpace);
            if (pRoll <= chance)
            {
                pSpace.StageEnum = target;
                pSpace.Size = Math.Max(pSpace.Size, DimensionRealmRules.SizeForLevel(target, pSpace.Level));
                pSpace.PromotionCooldownUntilYear = 0;
                pSuccess = true;
            }
            else
            {
                pSpace.Stable = false;
                if (pSpace.UnstableYears < 1) pSpace.UnstableYears = 1;
                pSpace.PromotionCooldownUntilYear = pCurrentYear + CooldownYears;
                pSuccess = false;
            }
            return true;
        }

        /// <summary>取消已准备的仪式：返还一半锁定能量。</summary>
        public static bool CancelPrepare(UnitDimensionSpace pSpace)
        {
            if (pSpace == null || pSpace.PromotionPhase != (int)DimensionPromotionPhase.Preparing) return false;
            int refund = Math.Max(0, pSpace.PromotionLockedEnergy / 2);
            pSpace.Energy += refund;
            pSpace.PromotionLockedEnergy = 0;
            pSpace.PromotionPhase = (int)DimensionPromotionPhase.None;
            pSpace.PromotionTargetStage = 0;
            pSpace.PromotionPreparedYear = 0;
            pSpace.AutoPromotionPrepared = false;
            return true;
        }
    }
}
