using System;

namespace Code.Sect
{
    /// <summary>组织加成汇总（纯逻辑）：等级 + 路线基础倾向 + 已解锁研究节点，供能量/突破/战斗/研究钩子调用。</summary>
    public static class SectOrgBonusRules
    {
        public static float GetRouteBaseBonus(SectRoute pWanted, SectOrgState pState)
        {
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            return SectRouteRules.GetRouteWeight(pWanted, (SectRoute)pState.Route, (SectRoute)pState.SecondaryRoute);
        }

        public static float GetEnergyBonus(SectOrgState pState, int pOrgLevel, int pRank)
        {
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            float bonus = SectLevel.GetEnergyBonus(pOrgLevel);
            bonus += GetRouteBaseBonus(SectRoute.Analysis, pState) * 0.02f;
            bonus += SectResearchRules.AggregateForMember(pState.ResearchMask, (SectRoute)pState.Route,
                (SectRoute)pState.SecondaryRoute, pRank).EnergyBonus;
            return bonus;
        }

        public static float GetBreakthroughBonus(SectOrgState pState, int pOrgLevel, int pRank)
        {
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            float bonus = SectLevel.GetBreakthroughBonus(pOrgLevel);
            bonus += SectResearchRules.AggregateForMember(pState.ResearchMask, (SectRoute)pState.Route,
                (SectRoute)pState.SecondaryRoute, pRank).BreakthroughBonus;
            return bonus;
        }

        public static float GetMasteryBonus(SectOrgState pState, int pRank)
        {
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            return SectResearchRules.AggregateForMember(pState.ResearchMask, (SectRoute)pState.Route,
                (SectRoute)pState.SecondaryRoute, pRank).MasteryBonus;
        }

        public static float GetCombatBonus(SectOrgState pState, int pRank)
        {
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            float bonus = GetRouteBaseBonus(SectRoute.Combat, pState) * 0.03f;
            bonus += SectResearchRules.AggregateForMember(pState.ResearchMask, (SectRoute)pState.Route,
                (SectRoute)pState.SecondaryRoute, pRank).CombatBonus;
            return bonus;
        }

        public static float GetResearchActionOutput(SectOrgState pState, int pOrgLevel, float pLeaderMastery, bool pAdvisorLed)
        {
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            SectManagementPolicy mgmt = (SectManagementPolicy)pState.ManagementPolicy;
            SectDevelopmentPolicy dev = (SectDevelopmentPolicy)pState.DevelopmentPolicy;
            float output = 12f + pOrgLevel * 2f;
            output += Math.Max(0f, Math.Min(100f, pLeaderMastery)) * 0.08f;
            if (pAdvisorLed) output += 6f;
            output *= SectPolicyRules.GetResearchMultiplier(mgmt, dev);
            output += GetRouteBaseBonus(SectRoute.Analysis, pState) * 8f;
            return output;
        }

        public static float GetAnnualLoyaltyDelta(SectOrgState pState, int pRank, bool pSucceededLastAction)
        {
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            float delta = SectPolicyRules.GetAnnualLoyaltyDelta(
                (SectAllocationPolicy)pState.AllocationPolicy,
                (SectManagementPolicy)pState.ManagementPolicy,
                (SectDevelopmentPolicy)pState.DevelopmentPolicy,
                pRank, pSucceededLastAction);
            delta += GetRouteBaseBonus(SectRoute.MutualAid, pState) * 0.5f;
            delta += SectResearchRules.AggregateForMember(pState.ResearchMask, (SectRoute)pState.Route,
                (SectRoute)pState.SecondaryRoute, pRank).LoyaltyBonus * 0.25f;
            return delta;
        }
    }
}
