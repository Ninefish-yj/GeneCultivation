using System;
using System.Collections.Generic;

namespace Code.Sect
{
    public sealed class SectLegacyMember
    {
        public string ActorId = "";
        public int Rank;
        public float Contribution;
        public int JoinYear;
        public float Loyalty;
        public int Squad;
    }

    public sealed class SectLegacySnapshot
    {
        public string SavedId = "";
        public string Name = "";
        public string LeaderId = "";
        public int FoundingYear;
        public float Treasury;
        public int HeritageGen = 1;
        public string AncestorName = "";
        public int AncestorTier;
        public int Breaks;
        public int BreakYear;
        public SectRoute RouteHint = SectRoute.None;
        public List<SectLegacyMember> Members = new List<SectLegacyMember>();
    }

    public sealed class SectMemberOrgState
    {
        public string ActorId = "";
        public int Rank;
        public float Contribution;
        public float Loyalty;
        public int Squad;
    }

    /// <summary>
    /// 旧组织 v1 存档向新组织结构的幂等迁移规则：
    /// 保留成员关系、职位、个人贡献与组织库藏（库藏仍存于领袖的 v1 键，不改写）；
    /// 新字段按默认值初始化为路线/研究/声望/方针/关系；重复迁移不重置已有新状态。
    /// </summary>
    public static class SectOrgMigration
    {
        public const int CurrentSchema = 2;
        public const float DefaultLoyalty = 60f;
        public const int DefaultSquad = 0;

        public static SectOrgState Migrate(SectLegacySnapshot pSnapshot, SectOrgState pExisting, SectRoute pRouteHint)
        {
            if (pSnapshot == null) throw new ArgumentNullException(nameof(pSnapshot));
            if (pExisting != null && pExisting.SchemaVersion >= CurrentSchema)
                return pExisting;

            var state = pExisting ?? new SectOrgState();
            if (!SectRouteRules.IsValidRoute((SectRoute)state.Route))
            {
                SectRoute route = SectRouteRules.IsValidRoute(pRouteHint) ? pRouteHint : SectRoute.Analysis;
                if (SectRouteRules.IsValidRoute(pSnapshot.RouteHint)) route = pSnapshot.RouteHint;
                state.Route = (int)route;
            }
            if (state.SecondaryRoute < 0 || state.SecondaryRoute > (int)SectRoute.Expansion) state.SecondaryRoute = 0;
            if (state.ResearchMask < 0) state.ResearchMask = 0;
            if (state.ResearchData < 0f) state.ResearchData = 0f;
            if (state.Reputation < 0f) state.Reputation = 0f;
            if (state.AllocationPolicy < 0 || state.AllocationPolicy > (int)SectAllocationPolicy.Elite) state.AllocationPolicy = (int)SectAllocationPolicy.Equal;
            if (state.ManagementPolicy < 0 || state.ManagementPolicy > (int)SectManagementPolicy.Strict) state.ManagementPolicy = (int)SectManagementPolicy.Loose;
            if (state.DevelopmentPolicy < 0 || state.DevelopmentPolicy > (int)SectDevelopmentPolicy.ExpansionFirst) state.DevelopmentPolicy = (int)SectDevelopmentPolicy.ResearchFirst;
            if (state.Relations == null) state.Relations = new List<SectRelationEntry>();
            if (state.RecentActions == null) state.RecentActions = new List<SectActionRecord>();
            if (pExisting != null)
            {
                foreach (var record in state.RecentActions)
                    record.Year = SectAnnualRules.LegacyYear(record.Year);
                if (state.LastActionYear > 0 || state.RecentActions.Count > 0)
                    state.LastActionYear = SectAnnualRules.LegacyYear(state.LastActionYear);
            }
            if (!SectActionRules.IsValidAction((SectActionType)state.QueuedAction) && state.QueuedAction != (int)SectActionType.None) state.QueuedAction = 0;
            if (state.QueuedConflictMode < 0 || state.QueuedConflictMode > (int)SectConflictMode.Avoid) state.QueuedConflictMode = 0;
            if (state.QueuedTargetId == null) state.QueuedTargetId = "";
            state.SchemaVersion = CurrentSchema;
            return state;
        }

        public static List<SectMemberOrgState> MigrateMembers(IList<SectLegacyMember> pLegacyMembers)
        {
            if (pLegacyMembers == null) throw new ArgumentNullException(nameof(pLegacyMembers));
            var result = new List<SectMemberOrgState>();
            foreach (var m in pLegacyMembers)
            {
                if (m == null) continue;
                float loyalty = m.Loyalty > 0f ? m.Loyalty : DefaultLoyalty;
                int squad = m.Squad >= 0 ? m.Squad : DefaultSquad;
                result.Add(new SectMemberOrgState
                {
                    ActorId = m.ActorId,
                    Rank = m.Rank,
                    Contribution = m.Contribution,
                    Loyalty = loyalty,
                    Squad = squad
                });
            }
            return result;
        }

        /// <summary>新档或档案重建时的初始状态：继承名/路线的部分库藏声望由调用方传入。</summary>
        public static SectOrgState CreateNew(SectRoute pRoute, float pInitialReputation, float pInitialResearchData)
        {
            if (!SectRouteRules.IsValidRoute(pRoute)) throw new ArgumentOutOfRangeException(nameof(pRoute));
            if (pInitialReputation < 0f) throw new ArgumentOutOfRangeException(nameof(pInitialReputation));
            if (pInitialResearchData < 0f) throw new ArgumentOutOfRangeException(nameof(pInitialResearchData));
            return new SectOrgState
            {
                SchemaVersion = CurrentSchema,
                Route = (int)pRoute,
                SecondaryRoute = (int)SectRoute.None,
                ResearchData = pInitialResearchData,
                Reputation = pInitialReputation,
                AllocationPolicy = (int)SectAllocationPolicy.Equal,
                ManagementPolicy = (int)SectManagementPolicy.Loose,
                DevelopmentPolicy = (int)SectDevelopmentPolicy.ResearchFirst,
                ResearchMask = 0,
                Relations = new List<SectRelationEntry>(),
                RecentActions = new List<SectActionRecord>()
            };
        }
    }
}
