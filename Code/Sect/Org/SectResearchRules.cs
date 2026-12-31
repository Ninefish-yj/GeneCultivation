using System;
using System.Collections.Generic;

namespace Code.Sect
{
    /// <summary>单个研究节点的静态定义。</summary>
    public sealed class SectResearchNodeDef
    {
        public SectRoute Route;
        public int Layer;
        public int Bit;
        public int CostTreasury;
        public float CostResearch;
        public int RequiredOrgLevel;
        public SectTraitQualification Qualification;
        public string NameKey;
        public string DescKey;
        public string TraitId;
        public float EnergyBonus;
        public float BreakthroughBonus;
        public float MasteryBonus;
        public float CombatBonus;
        public float ActionBonus;
        public float ResearchBonus;
        public float ResourceBonus;
        public float LoyaltyBonus;
        public float CasualtyReduction;
        public float RecoveryBonus;
        public float RiftBonus;
        public float SurveyBonus;
    }

    /// <summary>成员按当前研究节点与资格档实际获得的累计加成。</summary>
    public sealed class SectNodeEffectTotals
    {
        public float EnergyBonus;
        public float BreakthroughBonus;
        public float MasteryBonus;
        public float CombatBonus;
        public float ActionBonus;
        public float ResearchBonus;
        public float ResourceBonus;
        public float LoyaltyBonus;
        public float CasualtyReduction;
        public float RecoveryBonus;
        public float RiftBonus;
        public float SurveyBonus;
    }

    /// <summary>研究树规则：4 条路线 × 4 层节点，共 16 个节点与 16 个组织特质。</summary>
    public static class SectResearchRules
    {
        public const int NodesPerRoute = 4;
        public const int TotalNodes = 16;

        private static readonly SectResearchNodeDef[] _nodes = BuildNodes();

        public static SectResearchNodeDef[] AllNodes => _nodes;

        private static SectResearchNodeDef[] BuildNodes()
        {
            var list = new List<SectResearchNodeDef>
            {
                Node(SectRoute.Analysis, 1, 30, 20f, 1, SectTraitQualification.AllMembers, 0.03f, 0f, 3f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f),
                Node(SectRoute.Analysis, 2, 50, 45f, 2, SectTraitQualification.AllMembers, 0.03f, 0f, 0f, 0f, 0f, 0.05f, 0f, 0f, 0f, 0f, 0f, 0f),
                Node(SectRoute.Analysis, 3, 80, 80f, 3, SectTraitQualification.CaptainAndAbove, 0f, 0.02f, 4f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f),
                Node(SectRoute.Analysis, 4, 120, 140f, 4, SectTraitQualification.LeaderAndHeritor, 0.04f, 0.02f, 0f, 0f, 0f, 0.08f, 0f, 0f, 0f, 0f, 0f, 0f),

                Node(SectRoute.Combat, 1, 30, 20f, 1, SectTraitQualification.AllMembers, 0f, 0f, 0f, 0.05f, 0.02f, 0f, 0f, 0f, 0f, 0f, 0f, 0f),
                Node(SectRoute.Combat, 2, 50, 45f, 2, SectTraitQualification.AllMembers, 0f, 0f, 0f, 0.05f, 0f, 0f, 0f, 0f, 0.05f, 0f, 0f, 0f),
                Node(SectRoute.Combat, 3, 80, 80f, 3, SectTraitQualification.CaptainAndAbove, 0f, 0f, 0f, 0.05f, 0.04f, 0f, 0f, 0f, 0f, 0f, 0f, 0f),
                Node(SectRoute.Combat, 4, 120, 140f, 4, SectTraitQualification.LeaderAndHeritor, 0f, 0f, 0f, 0.08f, 0.03f, 0f, 0f, 0f, 0f, 0f, 0f, 0f),

                Node(SectRoute.MutualAid, 1, 30, 20f, 1, SectTraitQualification.AllMembers, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 1.0f, 0f, 0.04f, 0f, 0f),
                Node(SectRoute.MutualAid, 2, 50, 45f, 2, SectTraitQualification.AllMembers, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 1.0f, 0f, 0.06f, 0f, 0f),
                Node(SectRoute.MutualAid, 3, 80, 80f, 3, SectTraitQualification.CaptainAndAbove, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0.5f, 0.10f, 0f, 0f, 0f),
                Node(SectRoute.MutualAid, 4, 120, 140f, 4, SectTraitQualification.LeaderAndHeritor, 0f, 0f, 0f, 0f, 0.03f, 0f, 0f, 1.5f, 0f, 0.05f, 0f, 0f),

                Node(SectRoute.Expansion, 1, 30, 20f, 1, SectTraitQualification.AllMembers, 0f, 0f, 0f, 0f, 0.02f, 0f, 0f, 0f, 0f, 0f, 0f, 0.08f),
                Node(SectRoute.Expansion, 2, 50, 45f, 2, SectTraitQualification.AllMembers, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0.03f, 0f, 0.10f, 0f),
                Node(SectRoute.Expansion, 3, 80, 80f, 3, SectTraitQualification.CaptainAndAbove, 0f, 0f, 0f, 0f, 0f, 0f, 0.15f, 0f, 0f, 0f, 0f, 0.05f),
                Node(SectRoute.Expansion, 4, 120, 140f, 4, SectTraitQualification.LeaderAndHeritor, 0f, 0f, 0f, 0f, 0.05f, 0f, 0.15f, 0f, 0f, 0f, 0.08f, 0f),
            };
            return list.ToArray();
        }

        private static SectResearchNodeDef Node(SectRoute pRoute, int pLayer, int pCostTreasury, float pCostResearch,
            int pRequiredLevel, SectTraitQualification pQualification,
            float pEnergy, float pBreakthrough, float pMastery, float pCombat, float pAction, float pResearch,
            float pResource, float pLoyalty, float pCasualtyReduction, float pRecovery, float pRift, float pSurvey)
        {
            string routeToken = RouteToken(pRoute);
            string token = routeToken + "_" + pLayer;
            return new SectResearchNodeDef
            {
                Route = pRoute,
                Layer = pLayer,
                Bit = GetBit(pRoute, pLayer),
                CostTreasury = pCostTreasury,
                CostResearch = pCostResearch,
                RequiredOrgLevel = pRequiredLevel,
                Qualification = pQualification,
                NameKey = "org_node_" + token,
                DescKey = "org_node_" + token + "_desc",
                TraitId = "ds_org_node_" + token,
                EnergyBonus = pEnergy,
                BreakthroughBonus = pBreakthrough,
                MasteryBonus = pMastery,
                CombatBonus = pCombat,
                ActionBonus = pAction,
                ResearchBonus = pResearch,
                ResourceBonus = pResource,
                LoyaltyBonus = pLoyalty,
                CasualtyReduction = pCasualtyReduction,
                RecoveryBonus = pRecovery,
                RiftBonus = pRift,
                SurveyBonus = pSurvey
            };
        }

        public static string RouteToken(SectRoute pRoute)
        {
            switch (pRoute)
            {
                case SectRoute.Analysis: return "analysis";
                case SectRoute.Combat: return "combat";
                case SectRoute.MutualAid: return "mutual_aid";
                case SectRoute.Expansion: return "expansion";
                default: throw new ArgumentOutOfRangeException(nameof(pRoute));
            }
        }

        public static int GetBit(SectRoute pRoute, int pLayer)
        {
            if (!SectRouteRules.IsValidRoute(pRoute)) throw new ArgumentOutOfRangeException(nameof(pRoute));
            if (pLayer < 1 || pLayer > NodesPerRoute) throw new ArgumentOutOfRangeException(nameof(pLayer));
            int routeIndex = (int)pRoute - 1;
            return routeIndex * NodesPerRoute + (pLayer - 1);
        }

        public static int GetNodeBit(int pNodeIndex)
        {
            if (pNodeIndex < 0 || pNodeIndex >= TotalNodes) throw new ArgumentOutOfRangeException(nameof(pNodeIndex));
            return 1 << pNodeIndex;
        }

        public static SectResearchNodeDef GetDef(SectRoute pRoute, int pLayer)
        {
            int index = (int)pRoute - 1;
            if (index < 0 || index >= 4) throw new ArgumentOutOfRangeException(nameof(pRoute));
            if (pLayer < 1 || pLayer > NodesPerRoute) throw new ArgumentOutOfRangeException(nameof(pLayer));
            return _nodes[index * NodesPerRoute + (pLayer - 1)];
        }

        public static SectResearchNodeDef GetDefByBit(int pBitIndex)
        {
            if (pBitIndex < 0 || pBitIndex >= TotalNodes) throw new ArgumentOutOfRangeException(nameof(pBitIndex));
            return _nodes[pBitIndex];
        }

        public static bool HasNode(int pMask, SectRoute pRoute, int pLayer)
        {
            return (pMask & (1 << GetBit(pRoute, pLayer))) != 0;
        }

        public static bool QualificationMatches(SectTraitQualification pQualification, int pRank)
        {
            switch (pQualification)
            {
                case SectTraitQualification.AllMembers:
                    return pRank >= (int)SectRank.Probationary && pRank <= (int)SectRank.Founder;
                case SectTraitQualification.CaptainAndAbove:
                    return pRank >= (int)SectRank.Captain && pRank <= (int)SectRank.Founder && pRank != (int)SectRank.None;
                case SectTraitQualification.LeaderAndHeritor:
                    return pRank == (int)SectRank.Leader || pRank == (int)SectRank.DeputyLeader
                        || pRank == (int)SectRank.Heritor || pRank == (int)SectRank.Founder;
                default:
                    throw new ArgumentOutOfRangeException(nameof(pQualification));
            }
        }

        public static string GetQualificationKey(SectTraitQualification pQualification)
        {
            switch (pQualification)
            {
                case SectTraitQualification.AllMembers: return "org_qual_all";
                case SectTraitQualification.CaptainAndAbove: return "org_qual_captain";
                case SectTraitQualification.LeaderAndHeritor: return "org_qual_leader";
                default: throw new ArgumentOutOfRangeException(nameof(pQualification));
            }
        }

        /// <summary>校验节点解锁条件；不满足时返回具体错误码，不静默失败。</summary>
        public static SectUnlockValidation ValidateUnlock(int pMask, SectRoute pPrimary, SectRoute pSecondary,
            int pOrgLevel, float pTreasury, float pResearchData, SectRoute pRoute, int pLayer)
        {
            if (!SectRouteRules.IsValidRoute(pPrimary)) return SectUnlockValidation.Fail("primary_route_invalid", 0);
            if (!SectRouteRules.IsValidRoute(pRoute)) return SectUnlockValidation.Fail("route_invalid", 0);
            if (pLayer < 1 || pLayer > NodesPerRoute) return SectUnlockValidation.Fail("layer_invalid", 0);
            int bit = GetBit(pRoute, pLayer);
            int maskBit = 1 << bit;
            if (pRoute != pPrimary)
            {
                if (pSecondary != pRoute) return SectUnlockValidation.Fail("route_not_selected", bit);
                if (pOrgLevel < SectRouteRules.SecondaryRouteUnlockLevel) return SectUnlockValidation.Fail("secondary_locked", bit);
            }
            if ((pMask & maskBit) != 0) return SectUnlockValidation.Fail("already_unlocked", bit);
            SectResearchNodeDef def = GetDef(pRoute, pLayer);
            if (pOrgLevel < def.RequiredOrgLevel) return SectUnlockValidation.Fail("level_too_low", bit);
            if (pLayer > 1)
            {
                int prevBit = GetBit(pRoute, pLayer - 1);
                if ((pMask & (1 << prevBit)) == 0) return SectUnlockValidation.Fail("prerequisite_missing", bit);
            }
            if (pTreasury < def.CostTreasury) return SectUnlockValidation.Fail("treasury_not_enough", bit);
            if (pResearchData < def.CostResearch) return SectUnlockValidation.Fail("research_not_enough", bit);
            return SectUnlockValidation.Pass(bit);
        }

        /// <summary>统计成员按资格可获得的节点效果；副路线效果按 0.5 折算。</summary>
        public static SectNodeEffectTotals AggregateForMember(int pMask, SectRoute pPrimary, SectRoute pSecondary, int pRank)
        {
            var totals = new SectNodeEffectTotals();
            for (int i = 0; i < _nodes.Length; i++)
            {
                SectResearchNodeDef def = _nodes[i];
                if ((pMask & (1 << def.Bit)) == 0) continue;
                float weight = SectRouteRules.GetRouteWeight(def.Route, pPrimary, pSecondary);
                if (weight <= 0f) continue;
                if (!QualificationMatches(def.Qualification, pRank)) continue;
                totals.EnergyBonus += def.EnergyBonus * weight;
                totals.BreakthroughBonus += def.BreakthroughBonus * weight;
                totals.MasteryBonus += def.MasteryBonus * weight;
                totals.CombatBonus += def.CombatBonus * weight;
                totals.ActionBonus += def.ActionBonus * weight;
                totals.ResearchBonus += def.ResearchBonus * weight;
                totals.ResourceBonus += def.ResourceBonus * weight;
                totals.LoyaltyBonus += def.LoyaltyBonus * weight;
                totals.CasualtyReduction += def.CasualtyReduction * weight;
                totals.RecoveryBonus += def.RecoveryBonus * weight;
                totals.RiftBonus += def.RiftBonus * weight;
                totals.SurveyBonus += def.SurveyBonus * weight;
            }
            return totals;
        }

        public static string[] AllTraitIds()
        {
            var ids = new string[_nodes.Length];
            for (int i = 0; i < _nodes.Length; i++) ids[i] = _nodes[i].TraitId;
            return ids;
        }
    }
}
