using System;

namespace Code.Sect
{
    public sealed class SectConflictResolution
    {
        public bool Ok;
        public string ErrorCode = "";
        public float RelationDelta;
        public float ReputationDelta;
        public float TreasuryDelta;
        public int CasualtyCount;
    }

    public sealed class SectMergeDecision
    {
        public bool CanMerge;
        public bool KeeperIsA;
        public string Reason = "";
    }

    /// <summary>组织间关系规则：关系值 -100（敌对）~ +100（合作），支持合作、竞争、冲突与合并判定。</summary>
    public static class SectRelationRules
    {
        public const float MinValue = -100f;
        public const float MaxValue = 100f;
        public const float CooperativeThreshold = 40f;
        public const float HostileThreshold = -50f;
        public const float MergeRelationThreshold = 60f;

        public static float Clamp(float pValue)
        {
            return Math.Max(MinValue, Math.Min(MaxValue, pValue));
        }

        public static SectRelationState GetState(float pValue)
        {
            if (pValue <= HostileThreshold) return SectRelationState.Hostile;
            if (pValue < 0f) return SectRelationState.Competitive;
            if (pValue >= CooperativeThreshold) return SectRelationState.Cooperative;
            return SectRelationState.Neutral;
        }

        public static string GetStateKey(SectRelationState pState)
        {
            switch (pState)
            {
                case SectRelationState.Hostile: return "org_relation_hostile";
                case SectRelationState.Competitive: return "org_relation_competitive";
                case SectRelationState.Neutral: return "org_relation_neutral";
                case SectRelationState.Cooperative: return "org_relation_cooperative";
                default: throw new ArgumentOutOfRangeException(nameof(pState));
            }
        }

        public static float Adjust(float pCurrent, float pDelta)
        {
            return Clamp(pCurrent + pDelta);
        }

        public static bool CanCooperate(float pValue) => pValue >= CooperativeThreshold;

        /// <summary>联合行动成功后的关系增进：基础 +5，合作状态额外 +2。</summary>
        public static float CooperationGain(float pCurrent)
        {
            return CanCooperate(pCurrent) ? 7f : 5f;
        }

        /// <summary>AI 年度外交/竞争的关系变化，按发起方路线确定倾向。</summary>
        public static float GetDiplomacyDelta(SectRoute pInitiatorRoute, float pCurrentRelation, int pSeed)
        {
            float bias;
            switch (pInitiatorRoute)
            {
                case SectRoute.Analysis: bias = 6f; break;
                case SectRoute.MutualAid: bias = 8f; break;
                case SectRoute.Expansion: bias = 3f; break;
                case SectRoute.Combat: bias = -4f; break;
                default: bias = 1f; break;
            }
            if (pCurrentRelation <= HostileThreshold) bias -= 2f;
            int jitter = (pSeed % 3) - 1;
            return Clamp(Adjust(pCurrentRelation, bias + jitter)) - pCurrentRelation;
        }

        public static bool ShouldCooperate(float pRelation, SectActionType pAction)
        {
            return CanCooperate(pRelation) && (pAction == SectActionType.SuperpowerResearch || pAction == SectActionType.RiftResponse
                || pAction == SectActionType.DisasterRelief || pAction == SectActionType.JointDrill);
        }

        /// <summary>敌对冲突（小队级）：对抗/谈判/回避三选一，不会一键吞并或解散组织。</summary>
        public static SectConflictResolution ResolveConflict(SectConflictMode pMode, float pOwnScore, float pTargetScore,
            float pRelation, float pRoll)
        {
            if (pOwnScore < 0f || pTargetScore < 0f) throw new ArgumentOutOfRangeException(nameof(pOwnScore));
            if (pRoll < 0f || pRoll > 1f) throw new ArgumentOutOfRangeException(nameof(pRoll));
            var result = new SectConflictResolution { Ok = true };
            if (pMode == SectConflictMode.Avoid)
            {
                result.RelationDelta = -4f;
                result.ReputationDelta = -2f;
                result.CasualtyCount = 0;
                return result;
            }
            if (pMode == SectConflictMode.Negotiate)
            {
                float chance = Math.Max(0.15f, Math.Min(0.90f, 0.45f + (pRelation + 50f) / 250f));
                if (pRoll < chance)
                {
                    result.RelationDelta = 15f;
                    result.ReputationDelta = 3f;
                }
                else
                {
                    result.RelationDelta = -3f;
                    result.ReputationDelta = -1f;
                }
                return result;
            }
            bool won = pOwnScore >= pTargetScore;
            if (won)
            {
                result.RelationDelta = -18f;
                result.ReputationDelta = 5f;
                result.TreasuryDelta = 6f;
                result.CasualtyCount = pRoll < 0.12f ? 1 : 0;
            }
            else
            {
                result.RelationDelta = -22f;
                result.ReputationDelta = -3f;
                result.TreasuryDelta = -4f;
                result.CasualtyCount = pRoll < 0.20f ? 1 : 0;
            }
            return result;
        }

        /// <summary>弱小组织长期合作或危机后可合并；保留主名与主路线，由强者作为保留方。</summary>
        public static SectMergeDecision EvaluateMerge(float pPowerA, int pMembersA, int pLevelA,
            float pPowerB, int pMembersB, int pLevelB, float pRelation, int pCooperationYears, bool pCrisis)
        {
            var decision = new SectMergeDecision { CanMerge = false, Reason = "" };
            if (pRelation < MergeRelationThreshold) { decision.Reason = "relation_too_low"; return decision; }
            if (pCooperationYears < 2 && !pCrisis) { decision.Reason = "cooperation_not_long_enough"; return decision; }
            bool weakA = pLevelA <= 2 && pMembersA <= 4;
            bool weakB = pLevelB <= 2 && pMembersB <= 4;
            if (!weakA && !weakB) { decision.Reason = "no_weak_org"; return decision; }
            bool aStronger = pPowerA >= pPowerB;
            decision.KeeperIsA = aStronger;
            int keeperMembers = aStronger ? pMembersA : pMembersB;
            if (keeperMembers >= 45) { decision.Reason = "keeper_capacity_full"; return decision; }
            decision.CanMerge = true;
            decision.Reason = "ok";
            return decision;
        }
    }
}
