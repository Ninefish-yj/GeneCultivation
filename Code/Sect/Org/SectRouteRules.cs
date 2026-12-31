using System;

namespace Code.Sect
{
    /// <summary>组织路线规则：4 条路线、主/副路线权重（副路线 0.5 倍）、AI 选路线口径。</summary>
    public static class SectRouteRules
    {
        public const int SecondaryRouteUnlockLevel = 3;

        private static readonly SectRoute[] _routes =
        {
            SectRoute.Analysis, SectRoute.Combat, SectRoute.MutualAid, SectRoute.Expansion
        };

        public static SectRoute[] AllRoutes => _routes;

        public static bool IsValidRoute(SectRoute pRoute)
        {
            return pRoute == SectRoute.Analysis || pRoute == SectRoute.Combat
                || pRoute == SectRoute.MutualAid || pRoute == SectRoute.Expansion;
        }

        public static string GetNameKey(SectRoute pRoute)
        {
            switch (pRoute)
            {
                case SectRoute.Analysis: return "org_route_analysis";
                case SectRoute.Combat: return "org_route_combat";
                case SectRoute.MutualAid: return "org_route_mutual_aid";
                case SectRoute.Expansion: return "org_route_expansion";
                default: return "org_route_none";
            }
        }

        public static string GetDescKey(SectRoute pRoute)
        {
            switch (pRoute)
            {
                case SectRoute.Analysis: return "org_route_analysis_desc";
                case SectRoute.Combat: return "org_route_combat_desc";
                case SectRoute.MutualAid: return "org_route_mutual_aid_desc";
                case SectRoute.Expansion: return "org_route_expansion_desc";
                default: return "org_route_none_desc";
            }
        }

        /// <summary>主路线 1.0，副路线 0.5，其余 0；未选副路线时恒为 0。</summary>
        public static float GetRouteWeight(SectRoute pRoute, SectRoute pPrimary, SectRoute pSecondary)
        {
            if (!IsValidRoute(pRoute)) return 0f;
            if (pRoute == pPrimary) return 1f;
            if (pRoute == pSecondary && IsValidRoute(pPrimary)) return 0.5f;
            return 0f;
        }

        /// <summary>副路线资格校验：组织达到 3 级且主路线有效；副路线不得与主路线相同。</summary>
        public static SectValidation ValidateSecondary(SectRoute pPrimary, SectRoute pSecondary, int pOrgLevel)
        {
            if (!IsValidRoute(pPrimary)) return SectValidation.Fail("primary_route_invalid");
            if (pOrgLevel < SecondaryRouteUnlockLevel) return SectValidation.Fail("level_too_low");
            if (!IsValidRoute(pSecondary)) return SectValidation.Fail("secondary_route_invalid");
            if (pSecondary == pPrimary) return SectValidation.Fail("secondary_same_as_primary");
            return SectValidation.Pass();
        }

        /// <summary>AI 创会路线：按创始者的超能广度、战斗倾向、守护倾向、阶位综合选择，纯确定性。</summary>
        public static SectRoute ChooseAiRoute(int pFounderTier, int pUnlockedElements, bool pHighDamage, bool pHighGuardian, int pSeed)
        {
            if (pHighDamage && pFounderTier >= 4) return SectRoute.Combat;
            if (pHighGuardian) return SectRoute.MutualAid;
            if (pUnlockedElements >= 6) return SectRoute.Analysis;
            if (pFounderTier >= 6) return SectRoute.Expansion;
            int index = ((pSeed % 4) + 4) % 4;
            return _routes[index];
        }

        /// <summary>路线与行动匹配度：匹配主路线 +0.10，匹配副路线 +0.05。</summary>
        public static float GetActionMatchBonus(SectActionType pAction, SectRoute pPrimary, SectRoute pSecondary)
        {
            SectRoute wanted = GetPreferredRoute(pAction);
            return GetRouteWeight(wanted, pPrimary, pSecondary) * 0.10f;
        }

        public static SectRoute GetPreferredRoute(SectActionType pAction)
        {
            switch (pAction)
            {
                case SectActionType.SuperpowerResearch:
                    return SectRoute.Analysis;
                case SectActionType.RiftResponse:
                case SectActionType.DisasterRelief:
                case SectActionType.RecruitTrial:
                    return SectRoute.MutualAid;
                case SectActionType.ResourceSurvey:
                    return SectRoute.Expansion;
                default:
                    return SectRoute.Combat;
            }
        }
    }
}
