#if UNIT_TESTS
using System.Collections.Generic;
using Code.Sect;
using Xunit;

namespace GeneCultivation.Tests.Sect
{
    public class OrgRulesTests
    {
        [Theory]
        [InlineData("", false, false)]
        [InlineData("b", false, false)]
        [InlineData("a", true, false)]
        [InlineData("b", true, true)]
        public void ConflictTarget_MustExistAndBeAnotherOrganization(string target, bool exists, bool allowed)
        {
            var validation = SectActionRules.ValidateConflictTarget("a", target, exists);
            Assert.Equal(allowed, validation.Ok);
            if (!allowed) Assert.Equal("target_missing", validation.ErrorCode);
        }

        [Fact]
        public void Routes_FourRoutes_SecondaryWeightHalf_AndLevelGate()
        {
            Assert.Equal(4, SectRouteRules.AllRoutes.Length);
            Assert.Equal(1f, SectRouteRules.GetRouteWeight(SectRoute.Analysis, SectRoute.Analysis, SectRoute.Combat));
            Assert.Equal(0.5f, SectRouteRules.GetRouteWeight(SectRoute.Combat, SectRoute.Analysis, SectRoute.Combat));
            Assert.Equal(0f, SectRouteRules.GetRouteWeight(SectRoute.Expansion, SectRoute.Analysis, SectRoute.Combat));
            Assert.False(SectRouteRules.ValidateSecondary(SectRoute.Analysis, SectRoute.Combat, 2).Ok);
            Assert.Equal("secondary_same_as_primary", SectRouteRules.ValidateSecondary(SectRoute.Analysis, SectRoute.Analysis, 3).ErrorCode);
            Assert.True(SectRouteRules.ValidateSecondary(SectRoute.Analysis, SectRoute.Combat, 3).Ok);
        }

        [Fact]
        public void Routes_AiChoice_UsesFounderProfileAndSeed()
        {
            Assert.Equal(SectRoute.Combat, SectRouteRules.ChooseAiRoute(5, 2, true, false, 0));
            Assert.Equal(SectRoute.MutualAid, SectRouteRules.ChooseAiRoute(3, 2, false, true, 0));
            Assert.Equal(SectRoute.Analysis, SectRouteRules.ChooseAiRoute(3, 7, false, false, 1));
            Assert.Equal(SectRoute.Expansion, SectRouteRules.ChooseAiRoute(7, 2, false, false, 2));
            Assert.Equal(SectRouteRules.AllRoutes[3], SectRouteRules.ChooseAiRoute(2, 1, false, false, 3));
        }

        [Fact]
        public void Research_SixteenNodes_CoverFourRoutesAndQualifications()
        {
            Assert.Equal(16, SectResearchRules.AllNodes.Length);
            Assert.Equal(16, SectResearchRules.AllTraitIds().Length);
            foreach (var route in SectRouteRules.AllRoutes)
            {
                for (int layer = 1; layer <= 4; layer++)
                {
                    var def = SectResearchRules.GetDef(route, layer);
                    Assert.Equal(route, def.Route);
                    Assert.Equal(layer, def.Layer);
                    Assert.StartsWith("ds_org_node_", def.TraitId);
                    Assert.DoesNotContain("功法", def.NameKey);
                    Assert.Equal(layer, def.RequiredOrgLevel);
                }
            }
            Assert.True(SectResearchRules.HasNode(1, SectRoute.Analysis, 1));
            Assert.False(SectResearchRules.HasNode(1, SectRoute.Analysis, 2));
        }

        [Fact]
        public void Research_ValidateUnlock_ExplicitReasons()
        {
            var def = SectResearchRules.GetDef(SectRoute.Analysis, 2);
            Assert.Equal("route_not_selected", SectResearchRules.ValidateUnlock(0, SectRoute.Analysis, SectRoute.None, 2, 999, 999, SectRoute.Combat, 2).ErrorCode);
            Assert.Equal("prerequisite_missing", SectResearchRules.ValidateUnlock(0, SectRoute.Analysis, SectRoute.None, 2, 999, 999, SectRoute.Analysis, 2).ErrorCode);
            int prev = 1 << SectResearchRules.GetBit(SectRoute.Analysis, 1);
            Assert.Equal("level_too_low", SectResearchRules.ValidateUnlock(prev, SectRoute.Analysis, SectRoute.None, 1, 999, 999, SectRoute.Analysis, 2).ErrorCode);
            Assert.Equal("treasury_not_enough", SectResearchRules.ValidateUnlock(prev, SectRoute.Analysis, SectRoute.None, 2, def.CostTreasury - 1, 999, SectRoute.Analysis, 2).ErrorCode);
            Assert.Equal("research_not_enough", SectResearchRules.ValidateUnlock(prev, SectRoute.Analysis, SectRoute.None, 2, 999, def.CostResearch - 1, SectRoute.Analysis, 2).ErrorCode);
            Assert.True(SectResearchRules.ValidateUnlock(prev, SectRoute.Analysis, SectRoute.None, 2, def.CostTreasury, def.CostResearch, SectRoute.Analysis, 2).Ok);
        }

        [Fact]
        public void Research_QualificationAndAggregate_WeightSecondaryHalf()
        {
            int mask = (1 << SectResearchRules.GetBit(SectRoute.Analysis, 1))
                | (1 << SectResearchRules.GetBit(SectRoute.Analysis, 3))
                | (1 << SectResearchRules.GetBit(SectRoute.Combat, 1));
            var member = SectResearchRules.AggregateForMember(mask, SectRoute.Analysis, SectRoute.Combat, (int)SectRank.Member);
            Assert.Equal(0.03f, member.EnergyBonus, 3);
            Assert.Equal(0f, member.BreakthroughBonus, 3);
            Assert.Equal(0.025f, member.CombatBonus, 3);
            var captain = SectResearchRules.AggregateForMember(mask, SectRoute.Analysis, SectRoute.Combat, (int)SectRank.Captain);
            Assert.Equal(0.02f, captain.BreakthroughBonus, 3);
            Assert.True(SectResearchRules.QualificationMatches(SectTraitQualification.LeaderAndHeritor, (int)SectRank.Heritor));
            Assert.False(SectResearchRules.QualificationMatches(SectTraitQualification.LeaderAndHeritor, (int)SectRank.Captain));
        }

        [Fact]
        public void Policies_AllocationSlotsResearch()
        {
            Assert.Equal(1f, SectPolicyRules.GetAllocationWeight(SectAllocationPolicy.Equal, (int)SectRank.Member, 0f));
            Assert.True(SectPolicyRules.GetAllocationWeight(SectAllocationPolicy.Merit, (int)SectRank.Member, 150f) > 1.9f);
            Assert.True(SectPolicyRules.GetAllocationWeight(SectAllocationPolicy.Elite, (int)SectRank.Captain, 0f)
                > SectPolicyRules.GetAllocationWeight(SectAllocationPolicy.Elite, (int)SectRank.Member, 0f));
            Assert.Equal(1, SectPolicyRules.GetActionSlots(1, SectRoute.Analysis, SectRoute.None, SectDevelopmentPolicy.ResearchFirst));
            Assert.Equal(2, SectPolicyRules.GetActionSlots(1, SectRoute.Analysis, SectRoute.None, SectDevelopmentPolicy.ActionFirst));
            Assert.Equal(3, SectPolicyRules.GetActionSlots(5, SectRoute.Expansion, SectRoute.Analysis, SectDevelopmentPolicy.ActionFirst));
            Assert.True(SectPolicyRules.GetResearchMultiplier(SectManagementPolicy.Strict, SectDevelopmentPolicy.ResearchFirst)
                > SectPolicyRules.GetResearchMultiplier(SectManagementPolicy.Loose, SectDevelopmentPolicy.ActionFirst));
        }

        [Fact]
        public void Actions_ValidationAndResolution_OutcomeTiersAndCasualty()
        {
            var ctx = DrillContext();
            Assert.Equal("squad_too_small", SectActionRules.Validate(Clone(ctx, x => x.SquadSize = 2)).ErrorCode);
            Assert.Equal("leader_rank_too_low", SectActionRules.Validate(Clone(ctx, x => x.LeaderRank = (int)SectRank.Member)).ErrorCode);
            Assert.Equal("no_active_rift", SectActionRules.Validate(Clone(ctx, x => x.ActionType = SectActionType.RiftResponse)).ErrorCode);
            Assert.Equal("no_disaster", SectActionRules.Validate(Clone(ctx, x => x.ActionType = SectActionType.DisasterRelief)).ErrorCode);
            Assert.Equal("target_missing", SectActionRules.Validate(Clone(ctx, x => x.ActionType = SectActionType.HostileConflict)).ErrorCode);
            Assert.Equal("research_full", SectActionRules.Validate(Clone(ctx, x =>
            {
                x.ActionType = SectActionType.SuperpowerResearch; x.LeaderRank = (int)SectRank.Advisor;
                x.SquadSize = 1; x.ResearchData = x.ResearchCap;
            })).ErrorCode);

            var success = SectActionRules.Resolve(Clone(ctx, x => { x.Roll = 0.01f; x.CasualtyRoll = 0.99f; }));
            Assert.Equal(SectActionOutcome.Success, success.Outcome);
            Assert.Equal(0, success.CasualtyCount);
            var partial = SectActionRules.Resolve(Clone(ctx, x => { x.Roll = 0.80f; x.CasualtyRoll = 0.99f; x.ActionType = SectActionType.ResourceSurvey; }));
            Assert.Equal(SectActionOutcome.Partial, partial.Outcome);
            var failure = SectActionRules.Resolve(Clone(ctx, x => { x.Roll = 0.99f; x.CasualtyRoll = 0.99f; x.ActionType = SectActionType.ResourceSurvey; }));
            Assert.Equal(SectActionOutcome.Failure, failure.Outcome);
            var casualty = SectActionRules.Resolve(Clone(ctx, x => { x.Roll = 0.99f; x.CasualtyRoll = 0.001f; x.ActionType = SectActionType.ResourceSurvey; }));
            Assert.Equal(SectActionOutcome.Casualty, casualty.Outcome);
            Assert.True(casualty.CasualtyCount >= 1);
            Assert.Equal(1f, SectActionRules.GetRewardScale(SectActionOutcome.Success));
            Assert.Equal(0f, SectActionRules.GetRewardScale(SectActionOutcome.Casualty));
        }

        [Fact]
        public void Actions_AnnualSlots_PrioritizeRemainingEmergenciesAfterManualAction()
        {
            var ctx = DrillContext();
            ctx.HasActiveRift = true;
            ctx.HasDisaster = true;
            var completed = new List<SectActionType> { SectActionType.JointDrill };
            Assert.Equal(SectActionType.RiftResponse, SectActionRules.ChooseAiAction(ctx, completed));
            completed.Add(SectActionType.RiftResponse);
            Assert.Equal(SectActionType.DisasterRelief, SectActionRules.ChooseAiAction(ctx, completed));
        }

        [Fact]
        public void Actions_SmallTeam_CannotInventMembersOrRepeatTheOnlyAvailableAction()
        {
            var ctx = DrillContext();
            ctx.MemberCount = 1;
            ctx.HasActiveRift = true;
            ctx.HasDisaster = true;
            ctx.ResearchData = ctx.ResearchCap;
            Assert.Equal(1, SectActionRules.ResolveSquadSize(ctx, SectActionType.RiftResponse));
            Assert.Equal(SectActionType.RecruitTrial, SectActionRules.ChooseAiAction(ctx, null));
            var completed = new List<SectActionType> { SectActionType.RecruitTrial };
            Assert.Equal(SectActionType.None, SectActionRules.ChooseAiAction(ctx, completed));
        }

        [Fact]
        public void Actions_Survey_RewardsTreasury()
        {
            var def = SectActionRules.GetDef(SectActionType.ResourceSurvey);
            Assert.Equal(14f, def.BaseTreasuryReward);
            Assert.Equal(0f, def.BaseResearchReward);
        }

        [Fact]
        public void Actions_AiChoice_PrefersEmergencyThenPolicy()
        {
            var ctx = DrillContext();
            ctx.ActionType = SectActionType.None;
            ctx.HasActiveRift = true;
            ctx.SquadSize = 3;
            Assert.Equal(SectActionType.RiftResponse, SectActionRules.ChooseAiAction(ctx, null));

            ctx.HasActiveRift = false;
            ctx.HasDisaster = true;
            Assert.Equal(SectActionType.DisasterRelief, SectActionRules.ChooseAiAction(ctx, null));

            ctx.HasDisaster = false;
            ctx.TargetOrgId = "sect_b";
            ctx.TargetRelation = -70f;
            Assert.Equal(SectActionType.HostileConflict, SectActionRules.ChooseAiAction(ctx, null));

            ctx.TargetOrgId = "";
            ctx.DevelopmentPolicy = SectDevelopmentPolicy.ResearchFirst;
            Assert.Equal(SectActionType.SuperpowerResearch, SectActionRules.ChooseAiAction(ctx, null));
        }

        [Fact]
        public void Relations_StatesConflictAndMerge()
        {
            Assert.Equal(SectRelationState.Hostile, SectRelationRules.GetState(-80f));
            Assert.Equal(SectRelationState.Competitive, SectRelationRules.GetState(-10f));
            Assert.Equal(SectRelationState.Neutral, SectRelationRules.GetState(20f));
            Assert.Equal(SectRelationState.Cooperative, SectRelationRules.GetState(60f));
            Assert.Equal(100f, SectRelationRules.Adjust(95f, 20f));
            Assert.Equal(-100f, SectRelationRules.Adjust(-95f, -20f));

            var conflict = SectRelationRules.ResolveConflict(SectConflictMode.Confront, 100f, 80f, -20f, 0.99f);
            Assert.True(conflict.Ok);
            Assert.True(conflict.ReputationDelta > 0f);
            Assert.True(conflict.RelationDelta < 0f);
            var avoid = SectRelationRules.ResolveConflict(SectConflictMode.Avoid, 10f, 1000f, -50f, 0.99f);
            Assert.Equal(0, avoid.CasualtyCount);
            var negotiate = SectRelationRules.ResolveConflict(SectConflictMode.Negotiate, 10f, 1000f, -10f, 0.01f);
            Assert.Equal(15f, negotiate.RelationDelta);

            Assert.False(SectRelationRules.EvaluateMerge(100f, 5, 3, 500f, 10, 3, 70f, 2, false).CanMerge);
            Assert.True(SectRelationRules.EvaluateMerge(900f, 10, 3, 120f, 3, 1, 70f, 2, false).CanMerge);
            Assert.False(SectRelationRules.EvaluateMerge(900f, 10, 3, 120f, 3, 1, 70f, 0, false).CanMerge);
            Assert.True(SectRelationRules.EvaluateMerge(900f, 10, 3, 120f, 3, 1, 70f, 0, true).CanMerge);
        }

        [Fact]
        public void Succession_PriorityCompetitionSplit()
        {
            var candidates = new List<SectSuccessionCandidate>
            {
                new SectSuccessionCandidate { ActorId = "cmd", Rank = (int)SectRank.Commander, Contribution = 900f, Tier = 7, Loyalty = 70f },
                new SectSuccessionCandidate { ActorId = "her", Rank = (int)SectRank.Heritor, Contribution = 10f, Tier = 4, Loyalty = 50f },
                new SectSuccessionCandidate { ActorId = "dep", Rank = (int)SectRank.DeputyLeader, Contribution = 800f, Tier = 8, Loyalty = 80f },
            };
            var d1 = SectSuccessionRules.PickSuccession(candidates, "leader");
            Assert.Equal("her", d1.HeirActorId);
            Assert.Equal(SectSuccessionKind.AppointedHeritor, d1.Kind);
            candidates.RemoveAt(1);
            var d2 = SectSuccessionRules.PickSuccession(candidates, "leader");
            Assert.Equal("dep", d2.HeirActorId);
            Assert.Equal(SectSuccessionKind.DeputyLeader, d2.Kind);
            candidates.RemoveAt(1);
            var d3 = SectSuccessionRules.PickSuccession(candidates, "leader");
            Assert.Equal("cmd", d3.HeirActorId);
            Assert.Equal(SectSuccessionKind.CommanderByContribution, d3.Kind);

            var members = new List<SectSuccessionCandidate>
            {
                new SectSuccessionCandidate { ActorId = "leader", Rank = (int)SectRank.Leader, Loyalty = 10f },
                new SectSuccessionCandidate { ActorId = "m1", Rank = (int)SectRank.Member, Loyalty = 20f },
                new SectSuccessionCandidate { ActorId = "m2", Rank = (int)SectRank.Member, Loyalty = 25f },
                new SectSuccessionCandidate { ActorId = "m3", Rank = (int)SectRank.Member, Loyalty = 30f },
            };
            var split = SectSuccessionRules.FindSplitMembers(members, "leader");
            Assert.Equal(3, split.Count);
            Assert.DoesNotContain("leader", split);
        }

        [Fact]
        public void Migration_Idempotent_PreservesLegacyMembersAndState()
        {
            var snapshot = new SectLegacySnapshot
            {
                SavedId = "sect_legacy",
                Name = "Legacy",
                LeaderId = "l1",
                Treasury = 321f,
                RouteHint = SectRoute.Combat,
                Members = new List<SectLegacyMember>
                {
                    new SectLegacyMember { ActorId = "l1", Rank = (int)SectRank.Leader, Contribution = 500f, JoinYear = 3 },
                    new SectLegacyMember { ActorId = "m1", Rank = (int)SectRank.Captain, Contribution = 120f, JoinYear = 5 },
                }
            };
            var first = SectOrgMigration.Migrate(snapshot, null, SectRoute.Analysis);
            Assert.Equal(SectOrgMigration.CurrentSchema, first.SchemaVersion);
            Assert.Equal((int)SectRoute.Combat, first.Route);
            Assert.Equal((int)SectAllocationPolicy.Equal, first.AllocationPolicy);
            var members = SectOrgMigration.MigrateMembers(snapshot.Members);
            Assert.Equal(2, members.Count);
            Assert.Equal(120f, members[1].Contribution);
            Assert.Equal((int)SectRank.Captain, members[1].Rank);
            Assert.Equal(SectOrgMigration.DefaultLoyalty, members[1].Loyalty);

            first.Reputation = 77f;
            first.ResearchMask = 3;
            var second = SectOrgMigration.Migrate(snapshot, first, SectRoute.Analysis);
            Assert.Same(first, second);
            Assert.Equal(77f, second.Reputation);
            Assert.Equal(3, second.ResearchMask);
            Assert.Equal(SectOrgMigration.CurrentSchema, second.SchemaVersion);
        }

        private static SectActionContext DrillContext()
        {
            return new SectActionContext
            {
                ActionType = SectActionType.JointDrill,
                OrgLevel = 3,
                PrimaryRoute = SectRoute.Combat,
                SecondaryRoute = SectRoute.Analysis,
                LeaderRank = (int)SectRank.Captain,
                LeaderTier = 5,
                LeaderMastery = 60f,
                AverageMemberTier = 4f,
                AverageLoyalty = 70f,
                Reputation = 50f,
                ResearchData = 0f,
                ResearchCap = 360f,
                MemberCount = 8,
                SquadSize = 3,
                AllocationPolicy = SectAllocationPolicy.Equal,
                ManagementPolicy = SectManagementPolicy.Loose,
                DevelopmentPolicy = SectDevelopmentPolicy.ResearchFirst,
                ResearchMask = 0,
                ConflictMode = SectConflictMode.Confront,
                Roll = 0.5f,
                CasualtyRoll = 0.5f
            };
        }

        private static SectActionContext Clone(SectActionContext pSource, System.Action<SectActionContext> pEdit)
        {
            var clone = SectActionRules.CloneWithType(pSource, pSource.ActionType);
            pEdit(clone);
            return clone;
        }
    }
}
#endif
