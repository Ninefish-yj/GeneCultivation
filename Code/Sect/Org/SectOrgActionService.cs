using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Disaster;
using Code.Events;
using Code.Realm;
using Code.UI;
using UnityEngine;

namespace Code.Sect
{
    /// <summary>组织行动年度结算服务：选领队/小队 → 纯规则结算 → 发放库藏/研究/声望/贡献/忠诚 → 伤亡离会 → 写事件历史与播报。</summary>
    public static class SectOrgActionService
    {
        internal static SectValidation ValidateQueue(SectData pSect, SectOrgState pState, SectActionType pType,
            string pTargetId, SectConflictMode pMode)
        {
            var members = CollectAliveMembers(pSect);
            Actor leader = PickActionLeader(pType, members);
            if (leader == null) return SectValidation.Fail("leader_unqualified");
            var context = BuildContext(pSect, pState, SectManager.GetSectLevel(pSect), leader, 0, members.Count,
                DisasterManager.GetActiveRifts().Count > 0, HasActiveDisaster(), pTargetId,
                string.IsNullOrEmpty(pTargetId) ? 0f : GetRelationValue(pState, pTargetId),
                string.IsNullOrEmpty(pTargetId) ? 0f : GetOrgPower(pTargetId), pMode);
            context.ActionType = pType;
            context.SquadSize = SectActionRules.ResolveSquadSize(context, pType);
            return SectActionRules.Validate(context);
        }

        public static SectActionRecord ResolveAnnual(SectData pSect, SectOrgState pState, int pYear,
            IList<SectActionType> pCompleted)
        {
            if (pSect == null) throw new ArgumentNullException(nameof(pSect));
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            Actor orgLeader = SectManager.FindActor(pSect.MasterId);
            if (orgLeader == null) throw new InvalidOperationException("行动结算失败：组织 " + pSect.Id + " 缺少在任领袖");

            var members = CollectAliveMembers(pSect);
            if (members.Count == 0) throw new InvalidOperationException("行动结算失败：组织 " + pSect.Id + " 没有存活成员");

            int level = SectManager.GetSectLevel(pSect);
            List<VoidRift> rifts = DisasterManager.GetActiveRifts();
            bool hasRift = rifts != null && rifts.Count > 0;
            bool hasDisaster = HasActiveDisaster();
            Actor top = PickTopMember(members);
            string targetForAi = PickAiConflictTarget(pSect, pState);
            float targetRelAi = string.IsNullOrEmpty(targetForAi) ? 0f : GetRelationValue(pState, targetForAi);
            float targetPowerAi = string.IsNullOrEmpty(targetForAi) ? 0f : GetOrgPower(targetForAi);
            SectActionType chosen = (SectActionType)pState.QueuedAction;
            bool manual = chosen != SectActionType.None;

            SectActionContext building = BuildContext(pSect, pState, level, top, 0, members.Count, hasRift, hasDisaster,
                targetForAi, targetRelAi, targetPowerAi, (SectConflictMode)pState.QueuedConflictMode);
            if (!manual)
            {
                chosen = SectActionRules.ChooseAiAction(building, pCompleted);
                if (chosen == SectActionType.None) return null;
            }

            SectActionDef def = SectActionRules.GetDef(chosen);
            Actor actionLeader = PickActionLeader(chosen, members);
            if (actionLeader == null)
                return RecordFailure(pSect, pState, pYear, chosen, orgLeader, "leader_unqualified",
                    string.IsNullOrEmpty(pState.QueuedTargetId) ? targetForAi : pState.QueuedTargetId);

            string targetId = manual ? (pState.QueuedTargetId ?? "") : targetForAi;
            if (chosen != SectActionType.HostileConflict) targetId = "";
            else
            {
                var target = SectActionRules.ValidateConflictTarget(pSect.Id, targetId, SectManager.GetSect(targetId) != null);
                if (!target.Ok) return RecordFailure(pSect, pState, pYear, chosen, actionLeader, target.ErrorCode, targetId);
            }
            SectConflictMode mode = (SectConflictMode)pState.QueuedConflictMode;
            float targetRel = string.IsNullOrEmpty(targetId) ? 0f : GetRelationValue(pState, targetId);
            float targetPower = string.IsNullOrEmpty(targetId) ? 0f : GetOrgPower(targetId);
            int squadSize = SectActionRules.ResolveSquadSize(building, chosen);
            List<Actor> squad = SelectSquad(actionLeader, members, squadSize);

            SectActionContext ctx = BuildContext(pSect, pState, level, actionLeader, squad.Count, members.Count,
                hasRift, hasDisaster, targetId, targetRel, targetPower, mode);
            ctx.ActionType = chosen;
            ctx.SquadSize = squad.Count;
            ctx.TargetOrgId = targetId;
            ctx.TargetRelation = targetRel;
            ctx.TargetPower = targetPower;
            ctx.OwnPower = SectManager.GetPower(pSect);
            SectValidation pre = SectActionRules.Validate(ctx);
            if (!pre.Ok)
                return RecordFailure(pSect, pState, pYear, chosen, actionLeader, pre.ErrorCode, targetId);

            ctx.Roll = UnityEngine.Random.value;
            ctx.CasualtyRoll = UnityEngine.Random.value;
            SectActionResolution res = SectActionRules.Resolve(ctx);
            if (!res.Ok)
                return RecordFailure(pSect, pState, pYear, chosen, actionLeader, res.Validation.ErrorCode, targetId);

            return ApplyResolution(pSect, pState, pYear, chosen, def, orgLeader, actionLeader, squad, ctx, res, targetId, mode);
        }

        private static SectActionRecord ApplyResolution(SectData pSect, SectOrgState pState, int pYear, SectActionType pType,
            SectActionDef pDef, Actor pOrgLeader, Actor pLeader, List<Actor> pSquad, SectActionContext pCtx, SectActionResolution pRes,
            string pTargetId, SectConflictMode pMode)
        {
            int leaderRank = CultivationData.GetSectRank(pLeader);
            SectNodeEffectTotals totals = SectResearchRules.AggregateForMember(
                pState.ResearchMask, (SectRoute)pState.Route, (SectRoute)pState.SecondaryRoute, leaderRank);
            float scale = SectActionRules.GetRewardScale(pRes.Outcome);

            float treasuryDelta = pDef.BaseTreasuryReward * scale * (1f + Math.Max(0f, totals.ResourceBonus));
            if (pType == SectActionType.ResourceSurvey) treasuryDelta += pDef.BaseTreasuryReward * scale * Math.Max(0f, totals.SurveyBonus);
            float researchDelta = 0f;
            if (pType == SectActionType.SuperpowerResearch)
            {
                bool advisorLed = leaderRank == (int)SectRank.Advisor || leaderRank == (int)SectRank.DeputyLeader;
                researchDelta = SectOrgBonusRules.GetResearchActionOutput(pState, pCtx.OrgLevel, pCtx.LeaderMastery, advisorLed) * scale;
                float cap = SectPolicyRules.GetResearchCap(pCtx.OrgLevel);
                researchDelta = Math.Min(researchDelta, Math.Max(0f, cap - pState.ResearchData));
            }
            float repDelta = pDef.BaseReputationReward * scale;
            if (pType == SectActionType.DisasterRelief) repDelta += totals.RecoveryBonus * 5f * scale;

            if (treasuryDelta != 0f) SectOrgService.AddTreasury(pSect, pOrgLeader, treasuryDelta);
            pState.ResearchData += researchDelta;
            float oldReputation = pState.Reputation;
            pState.Reputation = Math.Max(0f, Math.Min(100f, oldReputation + repDelta));
            repDelta = pState.Reputation - oldReputation;

            // 贡献分配：按方针权重摊给参与成员，人均记录为平均贡献
            float weightSum = 0f;
            var weights = new float[pSquad.Count];
            for (int i = 0; i < pSquad.Count; i++)
            {
                Actor m = pSquad[i];
                weights[i] = SectPolicyRules.GetAllocationWeight((SectAllocationPolicy)pState.AllocationPolicy,
                    CultivationData.GetSectRank(m), CultivationData.GetSectContribution(m));
                weightSum += weights[i];
            }
            float pool = pDef.BaseContributionReward * pSquad.Count * scale;
            float loyaltyDelta = pDef.BaseLoyaltyDelta * scale;
            for (int i = 0; i < pSquad.Count; i++)
            {
                Actor m = pSquad[i];
                if (weightSum > 0f)
                    CultivationData.AddSectContribution(m, pool * weights[i] / weightSum);
                CultivationData.SetSectLoyalty(m, CultivationData.GetSectLoyalty(m) + loyaltyDelta);
            }

            // 行动过程中陨落/离队的成员移出组织并按伤亡人数扣减
            int casualties = 0;
            if (pRes.CasualtyCount > 0)
            {
                int idx = 0;
                while (casualties < pRes.CasualtyCount && idx < pSquad.Count)
                {
                    Actor victim = pSquad[pSquad.Count - 1 - idx];
                    idx++;
                    if (victim == pLeader || victim == pOrgLeader || !victim.isAlive()) continue;
                    SectOrgService.DetachMember(pSect, victim);
                    casualties++;
                }
            }

            // 招募考核：成功或部分成功时从无组织超能者中吸纳一名见习成员
            Actor recruit = null;
            if (pType == SectActionType.RecruitTrial && (pRes.Outcome == SectActionOutcome.Success || pRes.Outcome == SectActionOutcome.Partial))
                recruit = TryRecruitNewcomer(pSect, pState);

            // 敌对组织冲突：把结果写入双方关系
            if (pType == SectActionType.HostileConflict && !string.IsNullOrEmpty(pTargetId))
            {
                float relationDelta = pRes.Outcome == SectActionOutcome.Success ? -12f : (pRes.Outcome == SectActionOutcome.Partial ? -5f : 2f);
                if (pMode == SectConflictMode.Avoid) relationDelta = -4f;
                if (pMode == SectConflictMode.Negotiate && pRes.Outcome == SectActionOutcome.Success) relationDelta = 12f;
                SectOrgRelationService.AdjustRelation(pState, pTargetId, relationDelta);
                SectData other = SectManager.GetSect(pTargetId);
                SectOrgState otherState = SectOrgService.GetState(other);
                SectOrgRelationService.AdjustRelation(otherState, pSect.Id, relationDelta * 0.5f);
                SectOrgStore.Save(other, otherState);
            }

            var record = new SectActionRecord
            {
                Year = pYear,
                ActionType = (int)pType,
                Outcome = (int)pRes.Outcome,
                LeaderId = pLeader.getID().ToString(),
                MemberIds = new List<string>(),
                TargetId = pTargetId ?? "",
                ConflictMode = (int)pMode,
                DurationYears = pDef.DurationYears,
                SuccessRate = pRes.SuccessRate,
                CasualtyCount = casualties,
                TreasuryDelta = treasuryDelta,
                ResearchDelta = researchDelta,
                ReputationDelta = repDelta,
                ContributionPerMember = pSquad.Count > 0 ? pool / pSquad.Count : 0f,
                LoyaltyDelta = loyaltyDelta,
                ErrorCode = ""
            };
            foreach (Actor m in pSquad) record.MemberIds.Add(m.getID().ToString());
            if (recruit != null) record.MemberIds.Add(recruit.getID().ToString());

            AppendRecord(pSect, pState, record);
            DSEventManager.RecordEvent(DSEventType.Faction,
                UILocalization.Get("org_action_event_title"),
                string.Format(UILocalization.Get("org_action_event_desc"),
                    pSect.Name, UILocalization.Get(pDef.NameKey), UILocalization.Get(SectActionRules.GetOutcomeKey(pRes.Outcome)),
                    (int)Math.Round(treasuryDelta), (int)Math.Round(researchDelta), (int)Math.Round(repDelta), casualties),
                TitleSuffixManager.GetBaseName(pLeader), pLeader.getID(), CultivationData.GetRealmTier(pLeader), pLeader);
            return record;
        }

        private static SectActionRecord RecordFailure(SectData pSect, SectOrgState pState, int pYear, SectActionType pType,
            Actor pLeader, string pErrorCode, string pTargetId)
        {
            var record = new SectActionRecord
            {
                Year = pYear,
                ActionType = (int)pType,
                Outcome = (int)SectActionOutcome.Failure,
                LeaderId = pLeader != null ? pLeader.getID().ToString() : "",
                MemberIds = new List<string>(),
                TargetId = pTargetId ?? "",
                DurationYears = SectActionRules.IsValidAction(pType) ? SectActionRules.GetDef(pType).DurationYears : 1,
                ErrorCode = pErrorCode ?? ""
            };
            AppendRecord(pSect, pState, record);
            if (pLeader != null)
            {
                DSEventManager.RecordEvent(DSEventType.Faction,
                    UILocalization.Get("org_action_event_title"),
                    string.Format(UILocalization.Get("org_action_event_failed"), pSect.Name,
                        UILocalization.Get(SectActionRules.IsValidAction(pType) ? SectActionRules.GetDef(pType).NameKey : "org_action_none"),
                        UILocalization.Get("org_error_" + pErrorCode)),
                    TitleSuffixManager.GetBaseName(pLeader), pLeader.getID(), CultivationData.GetRealmTier(pLeader), pLeader);
            }
            return record;
        }

        private static void AppendRecord(SectData pSect, SectOrgState pState, SectActionRecord pRecord)
        {
            pState.RecentActions.Add(pRecord);
            while (pState.RecentActions.Count > SectOrgService.MaxRecentActions)
                pState.RecentActions.RemoveAt(0);
            pState.LastActionYear = pRecord.Year;
            pState.LastActionType = pRecord.ActionType;
            pState.LastActionOutcome = pRecord.Outcome;
            pState.QueuedAction = 0;
            pState.QueuedTargetId = "";
            pState.QueuedConflictMode = (int)SectConflictMode.Confront;
            SectOrgStore.Save(pSect, pState);
        }

        private static SectActionContext BuildContext(SectData pSect, SectOrgState pState, int pLevel, Actor pLeader,
            int pSquadSize, int pMemberCount, bool pHasRift, bool pHasDisaster, string pTargetId, float pTargetRel,
            float pTargetPower, SectConflictMode pMode)
        {
            return new SectActionContext
            {
                ActionType = (SectActionType)pState.QueuedAction,
                OrgLevel = pLevel,
                PrimaryRoute = (SectRoute)pState.Route,
                SecondaryRoute = (SectRoute)pState.SecondaryRoute,
                LeaderRank = CultivationData.GetSectRank(pLeader),
                LeaderTier = CultivationData.GetRealmTier(pLeader),
                LeaderMastery = CultivationData.GetMastery(pLeader),
                AverageMemberTier = AverageTier(pSect),
                AverageLoyalty = AverageLoyalty(pSect),
                Reputation = pState.Reputation,
                ResearchData = pState.ResearchData,
                ResearchCap = SectPolicyRules.GetResearchCap(pLevel),
                MemberCount = pMemberCount,
                SquadSize = pSquadSize,
                AllocationPolicy = (SectAllocationPolicy)pState.AllocationPolicy,
                ManagementPolicy = (SectManagementPolicy)pState.ManagementPolicy,
                DevelopmentPolicy = (SectDevelopmentPolicy)pState.DevelopmentPolicy,
                ResearchMask = pState.ResearchMask,
                HasActiveRift = pHasRift,
                HasDisaster = pHasDisaster,
                TargetOrgId = pTargetId ?? "",
                TargetRelation = pTargetRel,
                TargetPower = pTargetPower,
                OwnPower = SectManager.GetPower(pSect),
                ConflictMode = pMode,
            };
        }

        private static List<Actor> CollectAliveMembers(SectData pSect)
        {
            var result = new List<Actor>();
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m != null && m.isAlive()) result.Add(m);
            }
            return result;
        }

        private static Actor PickTopMember(List<Actor> pMembers)
        {
            Actor best = null;
            int bestScore = int.MinValue;
            foreach (Actor m in pMembers)
            {
                int score = CultivationData.GetSectRank(m) * 1000 + CultivationData.GetRealmTier(m) * 50
                    + (int)CultivationData.GetMastery(m);
                if (score > bestScore) { bestScore = score; best = m; }
            }
            return best;
        }

        private static Actor PickActionLeader(SectActionType pType, List<Actor> pMembers)
        {
            Actor best = null;
            int bestScore = int.MinValue;
            foreach (Actor m in pMembers)
            {
                int rank = CultivationData.GetSectRank(m);
                float mastery = CultivationData.GetMastery(m);
                bool ok;
                if (pType == SectActionType.SuperpowerResearch)
                    ok = rank == (int)SectRank.Advisor || rank == (int)SectRank.Commander || rank == (int)SectRank.DeputyLeader
                        || rank == (int)SectRank.Leader || rank == (int)SectRank.Heritor || rank == (int)SectRank.Founder || mastery >= 60f;
                else if (pType == SectActionType.JointDrill || pType == SectActionType.ResourceSurvey
                    || pType == SectActionType.RiftResponse || pType == SectActionType.HostileConflict)
                    ok = rank >= (int)SectRank.Captain;
                else if (pType == SectActionType.RecruitTrial || pType == SectActionType.DisasterRelief)
                    ok = rank >= (int)SectRank.Member;
                else ok = false;
                if (!ok) continue;
                int score = rank * 1000 + CultivationData.GetRealmTier(m) * 50 + (int)mastery;
                if (score > bestScore) { bestScore = score; best = m; }
            }
            return best;
        }

        private static List<Actor> SelectSquad(Actor pLeader, List<Actor> pMembers, int pSize)
        {
            var squad = new List<Actor> { pLeader };
            var others = new List<Actor>();
            foreach (Actor m in pMembers) if (m != pLeader) others.Add(m);
            int leaderSquad = CultivationData.GetSectSquad(pLeader);
            others.Sort((a, b) =>
            {
                int squadA = CultivationData.GetSectSquad(a);
                int squadB = CultivationData.GetSectSquad(b);
                bool preferredA = leaderSquad > 0 ? squadA == leaderSquad : squadA > 0;
                bool preferredB = leaderSquad > 0 ? squadB == leaderSquad : squadB > 0;
                if (preferredA != preferredB) return preferredA ? -1 : 1;
                int sa = CultivationData.GetSectRank(a) * 1000 + (int)CultivationData.GetSectContribution(a);
                int sb = CultivationData.GetSectRank(b) * 1000 + (int)CultivationData.GetSectContribution(b);
                return sb.CompareTo(sa);
            });
            for (int i = 0; i < others.Count && squad.Count < pSize; i++) squad.Add(others[i]);
            return squad;
        }

        private static float AverageTier(SectData pSect)
        {
            int n = 0; float sum = 0f;
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m == null || !m.isAlive()) continue;
                sum += CultivationData.GetRealmTier(m); n++;
            }
            return n > 0 ? sum / n : 0f;
        }

        private static float AverageLoyalty(SectData pSect)
        {
            int n = 0; float sum = 0f;
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m == null || !m.isAlive()) continue;
                sum += CultivationData.GetSectLoyalty(m); n++;
            }
            return n > 0 ? sum / n : 0f;
        }

        private static bool HasActiveDisaster()
        {
            if (World.world == null || World.world.wars == null) return false;
            foreach (var war in World.world.wars.getActiveWars()) return true;
            return false;
        }

        private static string PickAiConflictTarget(SectData pSect, SectOrgState pState)
        {
            string best = "";
            float lowest = 0f;
            foreach (SectRelationEntry rel in pState.Relations)
            {
                if (rel == null || string.IsNullOrEmpty(rel.OtherId) || rel.OtherId == pSect.Id) continue;
                if (SectManager.GetSect(rel.OtherId) == null) continue;
                if (rel.Value <= -40f && rel.Value < lowest) { lowest = rel.Value; best = rel.OtherId; }
            }
            return best;
        }

        private static float GetRelationValue(SectOrgState pState, string pOtherId)
        {
            SectRelationEntry entry = SectOrgRelationService.FindRelation(pState, pOtherId);
            return entry != null ? entry.Value : 0f;
        }

        private static float GetOrgPower(string pSectId)
        {
            SectData other = SectManager.GetSect(pSectId);
            return other != null ? SectManager.GetPower(other) : 0f;
        }

        private static Actor TryRecruitNewcomer(SectData pSect, SectOrgState pState)
        {
            if (World.world == null || World.world.units == null) return null;
            Actor best = null;
            int bestScore = int.MinValue;
            foreach (var actor in World.world.units.units_only_alive)
            {
                if (actor == null) continue;
                if (!CultivationData.IsAscended(actor)) continue;
                if (!string.IsNullOrEmpty(CultivationData.GetSectId(actor))) continue;
                int tier = CultivationData.GetRealmTier(actor);
                int minTier = pState.Reputation >= 60f ? 3 : 1;
                if (tier < minTier) continue;
                int score = tier * 100 + (int)(actor.getID() & 0xff);
                if (score > bestScore) { bestScore = score; best = actor; }
            }
            if (best == null) return null;
            bool joined = SectManager.JoinSect(best, pSect.Id, SectRank.Probationary);
            return joined ? best : null;
        }
    }
}
