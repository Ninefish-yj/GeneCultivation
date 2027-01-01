using System;
using System.Collections.Generic;

namespace Code.Sect
{
    /// <summary>组织路线：主路线全效，副路线（3 级解锁）半效，不可重置。</summary>
    public enum SectRoute
    {
        None = 0,
        Analysis = 1,
        Combat = 2,
        MutualAid = 3,
        Expansion = 4
    }

    /// <summary>研究节点组织特质的资格档：普通成员 / 队长及以上 / 领袖与继承者。</summary>
    public enum SectTraitQualification
    {
        AllMembers = 0,
        CaptainAndAbove = 1,
        LeaderAndHeritor = 2
    }

    public enum SectAllocationPolicy
    {
        Equal = 0,
        Merit = 1,
        Elite = 2
    }

    public enum SectManagementPolicy
    {
        Loose = 0,
        Strict = 1
    }

    public enum SectDevelopmentPolicy
    {
        ResearchFirst = 0,
        ActionFirst = 1,
        ExpansionFirst = 2
    }

    public enum SectActionType
    {
        None = 0,
        JointDrill = 1,
        SuperpowerResearch = 2,
        RecruitTrial = 3,
        ResourceSurvey = 4,
        RiftResponse = 5,
        DisasterRelief = 6,
        HostileConflict = 7
    }

    public enum SectActionOutcome
    {
        Pending = 0,
        Success = 1,
        Partial = 2,
        Failure = 3,
        Casualty = 4
    }

    public enum SectConflictMode
    {
        Confront = 0,
        Negotiate = 1,
        Avoid = 2
    }

    public enum SectRelationState
    {
        Hostile = 0,
        Competitive = 1,
        Neutral = 2,
        Cooperative = 3
    }

    public enum SectSuccessionKind
    {
        None = 0,
        AppointedHeritor = 1,
        DeputyLeader = 2,
        CommanderByContribution = 3,
        Competition = 4
    }

    /// <summary>组织持久化状态（JSON 写于领袖 actor 的 custom_data_string；小队/忠诚写于成员 actor）。</summary>
    [Serializable]
    public class SectOrgState
    {
        public int SchemaVersion = SectOrgMigration.CurrentSchema;
        public int Route;
        public int SecondaryRoute;
        public float ResearchData;
        public float Reputation;
        public int ResearchMask;
        public int AllocationPolicy;
        public int ManagementPolicy;
        public int DevelopmentPolicy;
        public int QueuedAction;
        public string QueuedTargetId = "";
        public int QueuedConflictMode;
        public List<SectRelationEntry> Relations = new List<SectRelationEntry>();
        public List<SectActionRecord> RecentActions = new List<SectActionRecord>();
        public int LastActionYear;
        public int LastActionType;
        public int LastActionOutcome;
    }

    [Serializable]
    public class SectRelationEntry
    {
        public string OtherId = "";
        public float Value;
        public int CooperationYears;
        public int LastCooperationYear;
    }

    [Serializable]
    public class SectActionRecord
    {
        public int Year;
        public int ActionType;
        public int Outcome;
        public string LeaderId = "";
        public List<string> MemberIds = new List<string>();
        public string TargetId = "";
        public int ConflictMode;
        public int DurationYears = 1;
        public float SuccessRate;
        public int CasualtyCount;
        public float TreasuryDelta;
        public float ResearchDelta;
        public float ReputationDelta;
        public float ContributionPerMember;
        public float LoyaltyDelta;
        public string ErrorCode = "";
    }

    /// <summary>纯规则的行动输入（不引用 Unity / Actor）。</summary>
    public sealed class SectActionContext
    {
        public SectActionType ActionType;
        public int OrgLevel = 1;
        public SectRoute PrimaryRoute;
        public SectRoute SecondaryRoute;
        public int LeaderRank;
        public int LeaderTier;
        public float LeaderMastery;
        public float AverageMemberTier;
        public float AverageLoyalty = 60f;
        public float Reputation;
        public float ResearchData;
        public float ResearchCap;
        public int MemberCount;
        public int SquadSize;
        public SectAllocationPolicy AllocationPolicy;
        public SectManagementPolicy ManagementPolicy;
        public SectDevelopmentPolicy DevelopmentPolicy;
        public int ResearchMask;
        public bool HasActiveRift;
        public bool HasDisaster;
        public string TargetOrgId = "";
        public float TargetRelation;
        public float TargetPower;
        public float OwnPower;
        public SectConflictMode ConflictMode;
        public float Roll;
        public float CasualtyRoll;
    }

    /// <summary>校验结果：不满足时给出明确原因码，不静默返回。</summary>
    public sealed class SectValidation
    {
        public bool Ok;
        public string ErrorCode;

        public static SectValidation Pass() => new SectValidation { Ok = true, ErrorCode = "" };
        public static SectValidation Fail(string pCode) => new SectValidation { Ok = false, ErrorCode = pCode };
    }

    /// <summary>研究节点解锁校验结果。</summary>
    public sealed class SectUnlockValidation
    {
        public bool Ok;
        public string ErrorCode;
        public int NodeBit;

        public static SectUnlockValidation Fail(string pCode, int pBit) => new SectUnlockValidation { Ok = false, ErrorCode = pCode, NodeBit = pBit };
        public static SectUnlockValidation Pass(int pBit) => new SectUnlockValidation { Ok = true, ErrorCode = "", NodeBit = pBit };
    }

    public static class SectOrgSchemaIds
    {
        public const string RouteNone = "org_route_none";
        public const string RouteAnalysis = "org_route_analysis";
        public const string RouteCombat = "org_route_combat";
        public const string RouteMutualAid = "org_route_mutual_aid";
        public const string RouteExpansion = "org_route_expansion";
    }
}
