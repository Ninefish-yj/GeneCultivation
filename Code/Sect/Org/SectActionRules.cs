using System;
using System.Collections.Generic;

namespace Code.Sect
{
    public sealed class SectActionDef
    {
        public SectActionType Type;
        public bool Emergency;
        public int MinOrgLevel;
        public int MinSquadSize;
        public int MaxSquadSize;
        public int DurationYears;
        public float BaseSuccess;
        public float BaseCasualtyRisk;
        public float CostTreasury;
        public float BaseTreasuryReward;
        public float BaseResearchReward;
        public float BaseReputationReward;
        public float BaseContributionReward;
        public float BaseLoyaltyDelta;
        public string NameKey;
        public string DescKey;
    }

    public sealed class SectActionResolution
    {
        public SectValidation Validation;
        public float SuccessRate;
        public SectActionOutcome Outcome;
        public int CasualtyCount;
        public bool Ok => Validation != null && Validation.Ok;
    }

    /// <summary>
    /// 组织行动规则：常驻 4 项 + 应急 3 项。每条行动都有领队/成员/耗时/成功率/结果档，
    /// 结算完全由纯输入决定，供服务层落地与事件历史记录。
    /// </summary>
    public static class SectActionRules
    {
        public static SectValidation ValidateConflictTarget(string selfId, string targetId, bool targetExists)
        {
            if (!targetExists || string.IsNullOrEmpty(targetId) || selfId == targetId)
                return SectValidation.Fail("target_missing");
            return SectValidation.Pass();
        }

        private static readonly SectActionDef[] _defs =
        {
            Def(SectActionType.JointDrill, false, 1, 3, 5, 1, 0.70f, 0.01f, 0f, 0f, 4f, 6f, 10f, 2f,
                "org_action_joint_drill", "org_action_joint_drill_desc"),
            Def(SectActionType.SuperpowerResearch, false, 1, 1, 2, 1, 0.74f, 0f, 0f, 0f, 10f, 3f, 0f, 0f,
                "org_action_superpower_research", "org_action_superpower_research_desc"),
            Def(SectActionType.RecruitTrial, false, 1, 1, 2, 1, 0.62f, 0f, 0f, 0f, 2f, 5f, 1f, 0f,
                "org_action_recruit_trial", "org_action_recruit_trial_desc"),
            Def(SectActionType.ResourceSurvey, false, 1, 3, 5, 1, 0.66f, 0.06f, 0f, 0f, 14f, 4f, 2f, 0f,
                "org_action_resource_survey", "org_action_resource_survey_desc"),
            Def(SectActionType.RiftResponse, true, 1, 3, 5, 1, 0.62f, 0.08f, 0f, 0f, 2f, 12f, 8f, 0.5f,
                "org_action_rift_response", "org_action_rift_response_desc"),
            Def(SectActionType.DisasterRelief, true, 1, 2, 5, 1, 0.66f, 0.04f, 0f, 0f, 3f, 8f, 10f, 1f,
                "org_action_disaster_relief", "org_action_disaster_relief_desc"),
            Def(SectActionType.HostileConflict, true, 2, 3, 5, 1, 0.58f, 0.07f, 0f, 0f, 2f, 4f, 5f, 0f,
                "org_action_hostile_conflict", "org_action_hostile_conflict_desc"),
        };

        public static SectActionDef[] AllDefs => _defs;

        private static SectActionDef Def(SectActionType pType, bool pEmergency, int pMinLevel, int pMinSquad, int pMaxSquad,
            int pDuration, float pBaseSuccess, float pCasualty, float pCostTreasury, float pBaseTreasury,
            float pBaseResearch, float pBaseReputation, float pBaseContribution, float pBaseLoyalty,
            string pNameKey, string pDescKey)
        {
            return new SectActionDef
            {
                Type = pType, Emergency = pEmergency, MinOrgLevel = pMinLevel, MinSquadSize = pMinSquad,
                MaxSquadSize = pMaxSquad, DurationYears = pDuration, BaseSuccess = pBaseSuccess,
                BaseCasualtyRisk = pCasualty, CostTreasury = pCostTreasury, BaseTreasuryReward = pBaseTreasury,
                BaseResearchReward = pBaseResearch, BaseReputationReward = pBaseReputation,
                BaseContributionReward = pBaseContribution, BaseLoyaltyDelta = pBaseLoyalty,
                NameKey = pNameKey, DescKey = pDescKey
            };
        }

        public static bool IsValidAction(SectActionType pType)
        {
            return pType >= SectActionType.JointDrill && pType <= SectActionType.HostileConflict;
        }

        public static bool IsEmergency(SectActionType pType)
        {
            return pType == SectActionType.RiftResponse || pType == SectActionType.DisasterRelief || pType == SectActionType.HostileConflict;
        }

        public static SectActionDef GetDef(SectActionType pType)
        {
            for (int i = 0; i < _defs.Length; i++)
                if (_defs[i].Type == pType) return _defs[i];
            throw new ArgumentOutOfRangeException(nameof(pType), "未知组织行动类型: " + pType);
        }

        public static string GetOutcomeKey(SectActionOutcome pOutcome)
        {
            switch (pOutcome)
            {
                case SectActionOutcome.Success: return "org_outcome_success";
                case SectActionOutcome.Partial: return "org_outcome_partial";
                case SectActionOutcome.Failure: return "org_outcome_failure";
                case SectActionOutcome.Casualty: return "org_outcome_casualty";
                default: return "org_outcome_pending";
            }
        }

        public static string GetConflictModeKey(SectConflictMode pMode)
        {
            switch (pMode)
            {
                case SectConflictMode.Confront: return "org_conflict_confront";
                case SectConflictMode.Negotiate: return "org_conflict_negotiate";
                case SectConflictMode.Avoid: return "org_conflict_avoid";
                default: throw new ArgumentOutOfRangeException(nameof(pMode));
            }
        }

        /// <summary>行动前置校验：条件不满足时返回明确错误码。</summary>
        public static SectValidation Validate(SectActionContext pContext)
        {
            if (pContext == null) return SectValidation.Fail("context_null");
            if (!IsValidAction(pContext.ActionType)) return SectValidation.Fail("action_invalid");
            SectActionDef def = GetDef(pContext.ActionType);
            if (pContext.OrgLevel < def.MinOrgLevel) return SectValidation.Fail("level_too_low");
            if (pContext.SquadSize < def.MinSquadSize) return SectValidation.Fail("squad_too_small");
            if (pContext.SquadSize > def.MaxSquadSize) return SectValidation.Fail("squad_too_large");

            if (pContext.ActionType == SectActionType.JointDrill && pContext.LeaderRank < (int)SectRank.Captain)
                return SectValidation.Fail("leader_rank_too_low");
            if (pContext.ActionType == SectActionType.SuperpowerResearch)
            {
                bool qualifiedLeader = pContext.LeaderRank == (int)SectRank.Advisor
                    || pContext.LeaderRank == (int)SectRank.Commander
                    || pContext.LeaderRank == (int)SectRank.DeputyLeader
                    || pContext.LeaderRank == (int)SectRank.Leader
                    || pContext.LeaderRank == (int)SectRank.Heritor
                    || pContext.LeaderRank == (int)SectRank.Founder
                    || pContext.LeaderMastery >= 60f;
                if (!qualifiedLeader) return SectValidation.Fail("research_leader_unqualified");
                if (pContext.ResearchData >= pContext.ResearchCap) return SectValidation.Fail("research_full");
            }
            if (pContext.ActionType == SectActionType.RecruitTrial && pContext.LeaderRank < (int)SectRank.Member)
                return SectValidation.Fail("leader_rank_too_low");
            if (pContext.ActionType == SectActionType.ResourceSurvey && pContext.LeaderRank < (int)SectRank.Captain)
                return SectValidation.Fail("leader_rank_too_low");
            if (pContext.ActionType == SectActionType.RiftResponse && !pContext.HasActiveRift)
                return SectValidation.Fail("no_active_rift");
            if (pContext.ActionType == SectActionType.DisasterRelief && !pContext.HasDisaster)
                return SectValidation.Fail("no_disaster");
            if (pContext.ActionType == SectActionType.HostileConflict)
            {
                if (string.IsNullOrEmpty(pContext.TargetOrgId)) return SectValidation.Fail("target_missing");
                if (pContext.TargetRelation >= 40f) return SectValidation.Fail("relation_too_high");
                if (pContext.ConflictMode != SectConflictMode.Confront && pContext.ConflictMode != SectConflictMode.Negotiate
                    && pContext.ConflictMode != SectConflictMode.Avoid) return SectValidation.Fail("conflict_mode_invalid");
            }
            return SectValidation.Pass();
        }

        /// <summary>成功率（0.05~0.95）：基础值 + 领队 + 平均阶位 + 等级 + 路线 + 方针 + 研究节点 + 声望/忠诚/目标关系。</summary>
        public static float ComputeSuccessRate(SectActionContext pContext)
        {
            SectValidation validation = Validate(pContext);
            if (!validation.Ok) throw new InvalidOperationException("行动条件不满足: " + validation.ErrorCode);
            SectActionDef def = GetDef(pContext.ActionType);
            float rate = def.BaseSuccess;
            rate += (pContext.LeaderTier - 3) * 0.012f;
            rate += Math.Max(0f, Math.Min(100f, pContext.LeaderMastery)) * 0.001f;
            rate += (pContext.AverageMemberTier - 3) * 0.008f;
            rate += (pContext.OrgLevel - 1) * 0.015f;
            rate += SectRouteRules.GetActionMatchBonus(pContext.ActionType, pContext.PrimaryRoute, pContext.SecondaryRoute);
            rate += SectPolicyRules.GetActionSuccessModifier(pContext.ManagementPolicy, pContext.DevelopmentPolicy);
            if (pContext.ActionType == SectActionType.RecruitTrial || pContext.ActionType == SectActionType.ResourceSurvey)
                rate += SectPolicyRules.GetExpansionActionModifier(pContext.DevelopmentPolicy);

            SectNodeEffectTotals totals = SectResearchRules.AggregateForMember(
                pContext.ResearchMask, pContext.PrimaryRoute, pContext.SecondaryRoute, pContext.LeaderRank);
            rate += totals.ActionBonus;
            if (pContext.ActionType == SectActionType.RiftResponse) rate += totals.RiftBonus;
            if (pContext.ActionType == SectActionType.ResourceSurvey) rate += totals.SurveyBonus;
            if (pContext.ActionType == SectActionType.DisasterRelief) rate += totals.RecoveryBonus * 0.5f;

            if (pContext.ActionType == SectActionType.RecruitTrial)
                rate += (Math.Max(0f, Math.Min(100f, pContext.Reputation)) - 50f) / 500f;

            rate += (Math.Max(0f, Math.Min(100f, pContext.AverageLoyalty)) - 50f) / 500f;

            if (pContext.ActionType == SectActionType.HostileConflict)
            {
                float totalPower = Math.Max(1f, pContext.OwnPower + pContext.TargetPower);
                float powerEdge = (pContext.OwnPower - pContext.TargetPower) / totalPower;
                rate += Math.Max(-0.15f, Math.Min(0.15f, powerEdge * 0.15f));
                rate += (Math.Max(-100f, Math.Min(100f, pContext.TargetRelation)) / -100f) * 0.05f;
                if (pContext.ConflictMode == SectConflictMode.Negotiate) rate += 0.10f;
                else if (pContext.ConflictMode == SectConflictMode.Avoid) rate += 0.12f;
            }
            return Math.Max(0.05f, Math.Min(0.95f, rate));
        }

        /// <summary>结算：roll 决定成功/部分成功/失败，casualtyRoll 决定失败时是否转为伤亡档。</summary>
        public static SectActionResolution Resolve(SectActionContext pContext)
        {
            SectValidation validation = Validate(pContext);
            if (!validation.Ok)
                return new SectActionResolution { Validation = validation, SuccessRate = 0f, Outcome = SectActionOutcome.Pending, CasualtyCount = 0 };
            float rate = ComputeSuccessRate(pContext);
            SectActionDef def = GetDef(pContext.ActionType);
            SectActionOutcome outcome;
            if (pContext.Roll < rate) outcome = SectActionOutcome.Success;
            else if (pContext.Roll < rate + (1f - rate) * 0.5f) outcome = SectActionOutcome.Partial;
            else outcome = SectActionOutcome.Failure;

            SectNodeEffectTotals totals = SectResearchRules.AggregateForMember(
                pContext.ResearchMask, pContext.PrimaryRoute, pContext.SecondaryRoute, pContext.LeaderRank);
            float casualtyRisk = def.BaseCasualtyRisk * (1f - Math.Max(0f, Math.Min(0.75f, totals.CasualtyReduction)));
            int casualties = 0;
            if (outcome != SectActionOutcome.Success && casualtyRisk > 0f && pContext.CasualtyRoll < casualtyRisk)
            {
                outcome = SectActionOutcome.Casualty;
                casualties = 1 + (pContext.CasualtyRoll < casualtyRisk * 0.3f ? 1 : 0);
                int maxCasualties = Math.Max(0, pContext.SquadSize - 1);
                if (casualties > maxCasualties) casualties = maxCasualties;
            }
            return new SectActionResolution
            {
                Validation = validation,
                SuccessRate = rate,
                Outcome = outcome,
                CasualtyCount = casualties
            };
        }

        public static float GetRewardScale(SectActionOutcome pOutcome)
        {
            switch (pOutcome)
            {
                case SectActionOutcome.Success: return 1.0f;
                case SectActionOutcome.Partial: return 0.55f;
                case SectActionOutcome.Failure: return 0.15f;
                case SectActionOutcome.Casualty: return 0f;
                default: return 0f;
            }
        }

        /// <summary>AI 自动选行动：应急优先（裂隙 → 灾变 → 敌对冲突），否则按路线/发展方针/组织缺口选常驻行动。</summary>
        public static SectActionType ChooseAiAction(SectActionContext pContext, IList<SectActionType> pSlots)
        {
            if (pContext == null) throw new ArgumentNullException(nameof(pContext));
            var candidates = new List<SectActionType>();
            if (pContext.HasActiveRift && CanRun(pContext, SectActionType.RiftResponse)) candidates.Add(SectActionType.RiftResponse);
            if (pContext.HasDisaster && CanRun(pContext, SectActionType.DisasterRelief)) candidates.Add(SectActionType.DisasterRelief);
            if (!string.IsNullOrEmpty(pContext.TargetOrgId) && pContext.TargetRelation <= -40f && CanRun(pContext, SectActionType.HostileConflict))
                candidates.Add(SectActionType.HostileConflict);

            SectRoute route = pContext.PrimaryRoute;
            if (pContext.DevelopmentPolicy == SectDevelopmentPolicy.ResearchFirst)
            {
                AddIfCan(pContext, candidates, SectActionType.SuperpowerResearch);
                AddIfCan(pContext, candidates, SectActionType.JointDrill);
                AddIfCan(pContext, candidates, SectActionType.ResourceSurvey);
            }
            else if (pContext.DevelopmentPolicy == SectDevelopmentPolicy.ActionFirst)
            {
                if (pContext.MemberCount < 6) AddIfCan(pContext, candidates, SectActionType.RecruitTrial);
                AddIfCan(pContext, candidates, SectActionType.JointDrill);
                AddIfCan(pContext, candidates, SectActionType.SuperpowerResearch);
            }
            else
            {
                AddIfCan(pContext, candidates, SectActionType.ResourceSurvey);
                AddIfCan(pContext, candidates, SectActionType.RecruitTrial);
                AddIfCan(pContext, candidates, SectActionType.JointDrill);
            }

            if (route == SectRoute.Analysis) AddIfCan(pContext, candidates, SectActionType.SuperpowerResearch);
            else if (route == SectRoute.Combat) AddIfCan(pContext, candidates, SectActionType.JointDrill);
            else if (route == SectRoute.MutualAid) AddIfCan(pContext, candidates, SectActionType.RecruitTrial);
            else if (route == SectRoute.Expansion) AddIfCan(pContext, candidates, SectActionType.ResourceSurvey);

            if (candidates.Count == 0)
            {
                AddIfCan(pContext, candidates, SectActionType.JointDrill);
                AddIfCan(pContext, candidates, SectActionType.SuperpowerResearch);
                AddIfCan(pContext, candidates, SectActionType.RecruitTrial);
                AddIfCan(pContext, candidates, SectActionType.ResourceSurvey);
            }
            if (candidates.Count == 0) return SectActionType.None;
            if (pSlots != null && pSlots.Count > 0)
            {
                int index = pSlots.Count % candidates.Count;
                for (int i = 0; i < candidates.Count; i++)
                {
                    SectActionType candidate = candidates[(index + i) % candidates.Count];
                    if (!pSlots.Contains(candidate)) return candidate;
                }
            }
            return candidates[0];
        }

        private static bool CanRun(SectActionContext pContext, SectActionType pType)
        {
            SectActionContext probe = CloneWithType(pContext, pType);
            probe.SquadSize = ResolveSquadSize(pContext, pType);
            return Validate(probe).Ok;
        }

        private static void AddIfCan(SectActionContext pContext, List<SectActionType> pList, SectActionType pType)
        {
            if (pList.Contains(pType)) return;
            if (CanRun(pContext, pType)) pList.Add(pType);
        }

        public static int ResolveSquadSize(SectActionContext pContext, SectActionType pType)
        {
            SectActionDef def = GetDef(pType);
            int size = Math.Max(def.MinSquadSize, Math.Min(def.MaxSquadSize, pContext.MemberCount));
            if (pType == SectActionType.JointDrill || pType == SectActionType.ResourceSurvey
                || pType == SectActionType.RiftResponse || pType == SectActionType.HostileConflict)
                size = Math.Max(def.MinSquadSize, Math.Min(def.MaxSquadSize, pContext.MemberCount));
            return size;
        }

        public static SectActionContext CloneWithType(SectActionContext pSource, SectActionType pType)
        {
            return new SectActionContext
            {
                ActionType = pType,
                OrgLevel = pSource.OrgLevel,
                PrimaryRoute = pSource.PrimaryRoute,
                SecondaryRoute = pSource.SecondaryRoute,
                LeaderRank = pSource.LeaderRank,
                LeaderTier = pSource.LeaderTier,
                LeaderMastery = pSource.LeaderMastery,
                AverageMemberTier = pSource.AverageMemberTier,
                AverageLoyalty = pSource.AverageLoyalty,
                Reputation = pSource.Reputation,
                ResearchData = pSource.ResearchData,
                ResearchCap = pSource.ResearchCap,
                MemberCount = pSource.MemberCount,
                SquadSize = pSource.SquadSize,
                AllocationPolicy = pSource.AllocationPolicy,
                ManagementPolicy = pSource.ManagementPolicy,
                DevelopmentPolicy = pSource.DevelopmentPolicy,
                ResearchMask = pSource.ResearchMask,
                HasActiveRift = pSource.HasActiveRift,
                HasDisaster = pSource.HasDisaster,
                TargetOrgId = pSource.TargetOrgId,
                TargetRelation = pSource.TargetRelation,
                TargetPower = pSource.TargetPower,
                OwnPower = pSource.OwnPower,
                ConflictMode = pSource.ConflictMode,
                Roll = pSource.Roll,
                CasualtyRoll = pSource.CasualtyRoll
            };
        }
    }
}
