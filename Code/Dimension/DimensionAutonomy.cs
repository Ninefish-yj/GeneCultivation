using System;

namespace Code.Dimension
{
    /// <summary>按空间的现有收支规划一次年结。所有金额以空间能量计，只有付款使用主人超能。</summary>
    public static class DimensionAutonomy
    {
        private const int ReserveYears = 2;
        private const int GrowthChargesPerYear = 10;
        private const double OwnerBudgetFraction = 0.01;

        public static bool BeginYear(WorldDimensionMeta world, int year)
        {
            if (year <= world.LastSettlementYear) return false; // 同年高速重复调度或读档
            world.LastSettlementYear = year;
            return true;
        }

        private static bool Managed(UnitDimensionSpace space, int tier) =>
            !space.ManualManagement && !space.IsHeirlessRuin && DimensionRealmRules.IsOwnerTierEligible(tier);

        private static bool CanSustainUpgrade(UnitDimensionSpace space, int income, float veil) =>
            income >= DimensionRealmRules.AnnualUpkeep(space.Level + 1, space.BaseBonus, space.StageEnum, veil);

        // 晋升资格尚未满足时也可先储能，防止突破后才开始积累。已锁定的资金不重复筹集。
        private static float SavingsGoal(UnitDimensionSpace space, int tier, int income, float veil)
        {
            var next = DimensionPromotionRules.NextStage(space.StageEnum);
            bool preparing = space.PromotionPhase == (int)DimensionPromotionPhase.Preparing;
            float upkeep = DimensionRealmRules.AnnualUpkeep(space.Level, space.BaseBonus, space.StageEnum, veil);
            int cost = 0;
            if (next != DimensionSpaceStage.None)
            {
                upkeep = Math.Max(upkeep, DimensionRealmRules.AnnualUpkeep(space.Level, space.BaseBonus, next, veil));
                if (!preparing) cost = DimensionPromotionRules.PrepareCost(next, space.Level);
            }
            if (!preparing && !DimensionPromotionRules.IsTierQualified(tier, next) && CanSustainUpgrade(space, income, veil))
            {
                upkeep = Math.Max(upkeep, DimensionRealmRules.AnnualUpkeep(space.Level + 1, space.BaseBonus, space.StageEnum, veil));
                cost += DimensionRealmRules.UpgradeCostFor(space.Level);
            }
            return cost + ReserveYears * upkeep;
        }

        public static int ChargeCount(UnitDimensionSpace space, int tier, float energy, float nextThreshold,
            int income, float upkeep, float veil)
        {
            if (!Managed(space, tier) || energy <= 0f) return 0;
            double balance = (double)space.Energy + income - upkeep;
            double goal = SavingsGoal(space, tier, income, veil);
            if (balance >= goal) return 0;

            // 达到下一等级门槛后不能因自动付款跌回门槛以下。顶级没有下一等级。
            double budget = energy * OwnerBudgetFraction;
            if (tier < 13 && energy >= nextThreshold)
                budget = Math.Min(budget, (double)energy - nextThreshold);
            double affordable = Math.Floor(budget / DimensionRealmRules.ChargeCost(space.Level));
            double required = Math.Ceiling((goal - balance) / DimensionRealmRules.ChargeYield);
            double deficit = Math.Max(0, Math.Ceiling(-balance / DimensionRealmRules.ChargeYield));
            // 缺口超过常规额度时仍先救急。预算不足以保住本年则不白白扣款。
            if (affordable < deficit) return 0;
            return (int)Math.Min(affordable, Math.Min(required, Math.Max(deficit, GrowthChargesPerYear)));
        }

        /// <summary>在完成收支和年度效果后调用。每年只执行一步，手动准备始终由玩家决定。</summary>
        public static Development Develop(UnitDimensionSpace space, int tier, int year, int income, float veil)
        {
            if (!Managed(space, tier) || !space.Stable) return Development.None;
            var phase = DimensionPromotionRules.EvaluatePhase(space, tier, year);
            if (space.PromotionPhase == (int)DimensionPromotionPhase.Preparing)
                return space.AutoPromotionPrepared && space.PromotionPreparedYear < year &&
                    phase == DimensionPromotionPhase.RitualReady ? Development.Ritual : Development.None;

            if (space.Energy < SavingsGoal(space, tier, income, veil)) return Development.None;
            if (phase == DimensionPromotionPhase.Eligible)
            {
                if (!DimensionPromotionRules.BeginPrepare(space, tier, year, out _))
                    throw new InvalidOperationException("维度晋升预算与准备条件不一致");
                space.AutoPromotionPrepared = true;
                return Development.Prepared;
            }
            var next = DimensionPromotionRules.NextStage(space.StageEnum);
            return !DimensionPromotionRules.IsTierQualified(tier, next) && CanSustainUpgrade(space, income, veil)
                ? Development.Upgrade : Development.None;
        }

        public enum Development { None, Prepared, Ritual, Upgrade }

        // 高等级主人超能可超过数百亿。若直接用 float 减 1000，余额可能完全不变。
        // 向下取最近的可表示值，差额以已付款记回同一主人，手动与自动交易共用。
        public static float Pay(float energy, ref float credit, int level, int count)
        {
            double cost = (double)DimensionRealmRules.ChargeCost(level) * count;
            if (count <= 0 || cost > (double)energy + credit)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (credit >= cost)
            {
                credit -= (float)cost;
                return energy;
            }
            double due = cost - credit;
            float after = (float)(energy - due);
            if ((double)energy - after < due)
            {
                int bits = BitConverter.ToInt32(BitConverter.GetBytes(after), 0);
                after = BitConverter.ToSingle(BitConverter.GetBytes(bits - 1), 0);
            }
            credit = (float)(((double)energy - after) - due);
            return after;
        }
    }
}
