using System;

namespace Code.Sect
{
    /// <summary>
    /// 组织方针规则：分配（平均/按贡献/精英倾斜）、管理（宽松/严格）、发展（研究/行动/扩张优先）。
    /// 所有效果集中于此，服务层只调用结果。
    /// </summary>
    public static class SectPolicyRules
    {
        public static string GetAllocationKey(SectAllocationPolicy p) => "org_policy_alloc_" + p;
        public static string GetAllocationDescKey(SectAllocationPolicy p) => "org_policy_alloc_" + p + "_desc";
        public static string GetManagementKey(SectManagementPolicy p) => "org_policy_mgmt_" + p;
        public static string GetManagementDescKey(SectManagementPolicy p) => "org_policy_mgmt_" + p + "_desc";
        public static string GetDevelopmentKey(SectDevelopmentPolicy p) => "org_policy_dev_" + p;
        public static string GetDevelopmentDescKey(SectDevelopmentPolicy p) => "org_policy_dev_" + p + "_desc";

        public static bool IsValid(SectAllocationPolicy p) => p == SectAllocationPolicy.Equal || p == SectAllocationPolicy.Merit || p == SectAllocationPolicy.Elite;
        public static bool IsValid(SectManagementPolicy p) => p == SectManagementPolicy.Loose || p == SectManagementPolicy.Strict;
        public static bool IsValid(SectDevelopmentPolicy p) => p == SectDevelopmentPolicy.ResearchFirst || p == SectDevelopmentPolicy.ActionFirst || p == SectDevelopmentPolicy.ExpansionFirst;

        /// <summary>行动奖励的个人分配权重：平均 1；按贡献随贡献增加；精英倾斜给队长及以上 1.5、普通 0.6。</summary>
        public static float GetAllocationWeight(SectAllocationPolicy pPolicy, int pRank, float pContribution)
        {
            switch (pPolicy)
            {
                case SectAllocationPolicy.Equal:
                    return 1f;
                case SectAllocationPolicy.Merit:
                    return Math.Min(2.0f, 0.5f + Math.Max(0f, pContribution) / 100f);
                case SectAllocationPolicy.Elite:
                    return pRank >= (int)SectRank.Captain ? 1.5f : 0.6f;
                default:
                    throw new ArgumentOutOfRangeException(nameof(pPolicy));
            }
        }

        /// <summary>年度忠诚变化：分配 + 管理 + 发展共同作用，返回值按年累加。</summary>
        public static float GetAnnualLoyaltyDelta(SectAllocationPolicy pAlloc, SectManagementPolicy pMgmt,
            SectDevelopmentPolicy pDev, int pRank, bool pSucceededLastAction)
        {
            float delta = 0f;
            switch (pAlloc)
            {
                case SectAllocationPolicy.Equal: delta += 1.0f; break;
                case SectAllocationPolicy.Merit: delta += 0.2f; break;
                case SectAllocationPolicy.Elite: delta += pRank >= (int)SectRank.Captain ? 0.6f : -0.8f; break;
            }
            delta += pMgmt == SectManagementPolicy.Loose ? 1.0f : -0.5f;
            delta += pDev == SectDevelopmentPolicy.ActionFirst ? 0.5f : 0.2f;
            if (pSucceededLastAction) delta += 1.0f;
            return delta;
        }

        /// <summary>研究产出倍率：研究优先 +20%，严格管理 +5%，行动优先 -5%，扩张优先 -5%。</summary>
        public static float GetResearchMultiplier(SectManagementPolicy pMgmt, SectDevelopmentPolicy pDev)
        {
            float mult = 1f;
            if (pDev == SectDevelopmentPolicy.ResearchFirst) mult += 0.20f;
            else if (pDev == SectDevelopmentPolicy.ActionFirst) mult -= 0.05f;
            else if (pDev == SectDevelopmentPolicy.ExpansionFirst) mult -= 0.05f;
            if (pMgmt == SectManagementPolicy.Strict) mult += 0.05f;
            return mult;
        }

        /// <summary>行动成功率修正：行动优先 +0.10，严格 +0.05，研究优先 -0.05，扩张优先 -0.05，宽松 -0.03。</summary>
        public static float GetActionSuccessModifier(SectManagementPolicy pMgmt, SectDevelopmentPolicy pDev)
        {
            float mod = 0f;
            if (pDev == SectDevelopmentPolicy.ActionFirst) mod += 0.10f;
            else if (pDev == SectDevelopmentPolicy.ResearchFirst) mod -= 0.05f;
            else if (pDev == SectDevelopmentPolicy.ExpansionFirst) mod -= 0.05f;
            mod += pMgmt == SectManagementPolicy.Strict ? 0.05f : -0.03f;
            return mod;
        }

        /// <summary>扩张动作（招募/资源/关系）成功率修正：扩张优先 +0.15，研究优先 -0.05。</summary>
        public static float GetExpansionActionModifier(SectDevelopmentPolicy pDev)
        {
            if (pDev == SectDevelopmentPolicy.ExpansionFirst) return 0.15f;
            if (pDev == SectDevelopmentPolicy.ResearchFirst) return -0.05f;
            return 0f;
        }

        /// <summary>年度行动次数：1 基础；2 级 +1；4 级 +1；主/副路线开拓 +1；行动优先 +1；上限 3。</summary>
        public static int GetActionSlots(int pLevel, SectRoute pPrimary, SectRoute pSecondary, SectDevelopmentPolicy pDev)
        {
            if (pLevel < 1) throw new ArgumentOutOfRangeException(nameof(pLevel));
            int slots = 1;
            if (pLevel >= 2) slots++;
            if (pLevel >= 4) slots++;
            if (pPrimary == SectRoute.Expansion || pSecondary == SectRoute.Expansion) slots++;
            if (pDev == SectDevelopmentPolicy.ActionFirst) slots++;
            return Math.Min(3, slots);
        }

        /// <summary>研究数据上限：每级 +120，基础 120。</summary>
        public static float GetResearchCap(int pLevel)
        {
            if (pLevel < 1) throw new ArgumentOutOfRangeException(nameof(pLevel));
            return 120f * pLevel;
        }

        /// <summary>研究数据年度自然余量：无行动时的少量积累（受路线/研究优先影响）。</summary>
        public static float GetPassiveResearchGain(int pLevel, SectRoute pPrimary, SectRoute pSecondary, SectDevelopmentPolicy pDev)
        {
            float gain = 4f + pLevel * 2f;
            gain += SectRouteRules.GetRouteWeight(SectRoute.Analysis, pPrimary, pSecondary) * 6f;
            gain *= GetResearchMultiplier(SectManagementPolicy.Loose, pDev);
            return gain;
        }

        /// <summary>管理严格时每年低忠诚成员的流失风险阈值更低；返回是否达到流失线。</summary>
        public static bool IsLoyaltyAtRisk(float pLoyalty, SectManagementPolicy pMgmt)
        {
            float threshold = pMgmt == SectManagementPolicy.Strict ? 38f : 28f;
            return pLoyalty < threshold;
        }
    }
}
