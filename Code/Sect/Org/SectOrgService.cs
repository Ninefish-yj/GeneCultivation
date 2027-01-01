using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Events;
using Code.Realm;
using Code.Traits;
using Code.UI;

namespace Code.Sect
{
    /// <summary>
    /// 新组织系统核心服务：状态加载/迁移、路线与方针设置、研究节点解锁、成员特质刷新、年度节拍编排。
    /// 规则判定全部委托 Code/Sect/Org/*Rules 纯逻辑；条件不满足时显式返回校验结果或抛参数异常。
    /// </summary>
    public static class SectOrgService
    {
        public const float ReviveTreasuryGift = 25f;
        public const float ReviveReputationGift = 15f;
        public const int MaxRecentActions = 12;

        public static SectOrgState GetState(SectData pSect) => SectOrgStore.GetOrMigrate(pSect);

        public static void OnWorldRebuilt()
        {
            foreach (SectData sect in SectManager.GetAllSects())
            {
                if (sect == null || sect.MasterId <= 0) continue;
                if (SectManager.FindActor(sect.MasterId) == null) continue;
                SectOrgStore.GetOrMigrate(sect);
                RefreshAllMemberTraits(sect);
            }
        }

        public static void OnSectFounded(SectData pSect, Actor pFounder, bool pRevived, SectRoute pRoute)
        {
            if (pSect == null) throw new ArgumentNullException(nameof(pSect));
            if (pFounder == null) throw new ArgumentNullException(nameof(pFounder));
            SectRoute route = pRoute;
            if (!SectRouteRules.IsValidRoute(route))
            {
                int tier = CultivationData.GetRealmTier(pFounder);
                int elements = CultivationData.GetUnlockedElements(pFounder)?.Count ?? 0;
                route = SectRouteRules.ChooseAiRoute(tier, elements, false, false, (int)(pFounder.getID() & 0x7fffffff));
            }
            float rep = pRevived ? ReviveReputationGift : 0f;
            SectOrgState state = SectOrgMigration.CreateNew(route, rep, 0f);
            SectOrgStore.Save(pSect, state);
            CultivationData.SetSectLoyalty(pFounder, 85f);
            CultivationData.SetSectSquad(pFounder, 0);
            if (pRevived) AddTreasury(pSect, pFounder, ReviveTreasuryGift);
            RefreshMemberTraits(pFounder, pSect, state);
        }

        public static void OnMemberJoined(Actor pActor, SectData pSect, SectRank pRank)
        {
            if (pActor == null || pSect == null) return;
            SectOrgState state = SectOrgStore.GetOrMigrate(pSect);
            CultivationData.SetSectLoyalty(pActor, SectOrgMigration.DefaultLoyalty);
            CultivationData.SetSectSquad(pActor, 0);
            RefreshMemberTraits(pActor, pSect, state);
        }

        /// <summary>把成员从组织名单与个人组织字段中剥离（伤亡、分裂等场景用，不记逐出事件）。</summary>
        public static void DetachMember(SectData pSect, Actor pActor)
        {
            if (pSect == null) throw new ArgumentNullException(nameof(pSect));
            if (pActor == null) throw new ArgumentNullException(nameof(pActor));
            long id = pActor.getID();
            if (!pSect.MemberIds.Remove(id))
                throw new InvalidOperationException("成员 " + id + " 不在组织 " + pSect.Id + " 名单内");
            CultivationData.SetSectId(pActor, "");
            CultivationData.SetSectRank(pActor, 0);
            CultivationData.SetSectName(pActor, null);
            CultivationData.SetSectJoinYear(pActor, 0);
            foreach (string traitId in TraitManager.GetSectTraitIds())
            {
                if (pActor.hasTrait(traitId)) pActor.removeTrait(traitId);
            }
            OnMemberLeft(pActor);
        }

        public static void OnMemberLeft(Actor pActor)
        {
            if (pActor == null) return;
            RemoveOrgNodeTraits(pActor);
            CultivationData.SetSectLoyalty(pActor, 0f);
            CultivationData.SetSectSquad(pActor, 0);
        }

        public static void RemoveOrgNodeTraits(Actor pActor)
        {
            if (pActor == null) return;
            foreach (string tid in TraitManager.GetOrgNodeTraitIds())
            {
                if (pActor.hasTrait(tid)) pActor.removeTrait(tid);
            }
        }

        public static void RefreshMemberTraits(Actor pActor, SectData pSect, SectOrgState pState)
        {
            if (pActor == null) return;
            if (pSect == null || pState == null || !pActor.isAlive())
            {
                RemoveOrgNodeTraits(pActor);
                return;
            }
            if (CultivationData.GetSectId(pActor) != pSect.Id)
            {
                RemoveOrgNodeTraits(pActor);
                return;
            }
            int rank = CultivationData.GetSectRank(pActor);
            SectRoute primary = (SectRoute)pState.Route;
            SectRoute secondary = (SectRoute)pState.SecondaryRoute;
            var desired = new HashSet<string>();
            foreach (SectResearchNodeDef def in SectResearchRules.AllNodes)
            {
                if ((pState.ResearchMask & (1 << def.Bit)) == 0) continue;
                if (SectRouteRules.GetRouteWeight(def.Route, primary, secondary) <= 0f) continue;
                if (!SectResearchRules.QualificationMatches(def.Qualification, rank)) continue;
                desired.Add(def.TraitId);
            }
            foreach (string tid in TraitManager.GetOrgNodeTraitIds())
            {
                if (desired.Contains(tid))
                {
                    if (!pActor.hasTrait(tid)) pActor.addTrait(tid, false);
                }
                else if (pActor.hasTrait(tid))
                {
                    pActor.removeTrait(tid);
                }
            }
        }

        public static void RefreshAllMemberTraits(SectData pSect)
        {
            if (pSect == null) return;
            SectOrgState state = SectOrgStore.GetOrMigrate(pSect);
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m != null && m.isAlive()) RefreshMemberTraits(m, pSect, state);
            }
        }

        public static float GetTreasury(SectData pSect)
        {
            Actor leader = SectManager.FindActor(pSect.MasterId);
            if (leader == null) throw new InvalidOperationException("组织库藏读取失败：组织 " + pSect.Id + " 缺少在任领袖");
            pSect.Treasury = CultivationData.GetSectTreasury(leader);
            return pSect.Treasury;
        }

        public static void AddTreasury(SectData pSect, Actor pLeader, float pDelta)
        {
            if (pDelta == 0f) return;
            float next = CultivationData.GetSectTreasury(pLeader) + pDelta;
            if (next < 0f) throw new InvalidOperationException("组织库藏不足：需要 " + (-pDelta) + "，当前 " + CultivationData.GetSectTreasury(pLeader));
            CultivationData.SetSectTreasury(pLeader, next);
            pSect.Treasury = next;
        }

        public static SectUnlockValidation TryUnlockResearch(SectData pSect, SectRoute pRoute, int pLayer)
        {
            if (pSect == null) throw new ArgumentNullException(nameof(pSect));
            SectOrgState state = SectOrgStore.GetOrMigrate(pSect);
            Actor leader = SectManager.FindActor(pSect.MasterId);
            if (leader == null) throw new InvalidOperationException("研究解锁失败：组织缺少在任领袖");
            int level = SectManager.GetSectLevel(pSect);
            float treasury = CultivationData.GetSectTreasury(leader);
            SectUnlockValidation val = SectResearchRules.ValidateUnlock(state.ResearchMask, (SectRoute)state.Route,
                (SectRoute)state.SecondaryRoute, level, treasury, state.ResearchData, pRoute, pLayer);
            if (!val.Ok) return val;

            SectResearchNodeDef def = SectResearchRules.GetDef(pRoute, pLayer);
            CultivationData.SetSectTreasury(leader, treasury - def.CostTreasury);
            pSect.Treasury = treasury - def.CostTreasury;
            state.ResearchData -= def.CostResearch;
            state.ResearchMask |= (1 << val.NodeBit);
            SectOrgStore.Save(pSect, state);
            RefreshAllMemberTraits(pSect);
            DSEventManager.RecordEvent(DSEventType.Faction,
                UILocalization.Get("org_research_unlock_title"),
                string.Format(UILocalization.Get("org_research_unlock_desc"), pSect.Name, UILocalization.Get(def.NameKey)),
                TitleSuffixManager.GetBaseName(leader), leader.getID(), CultivationData.GetRealmTier(leader), leader);
            return val;
        }

        public static SectValidation TrySetSecondaryRoute(SectData pSect, SectRoute pSecondary)
        {
            if (pSect == null) throw new ArgumentNullException(nameof(pSect));
            SectOrgState state = SectOrgStore.GetOrMigrate(pSect);
            int level = SectManager.GetSectLevel(pSect);
            if (state.SecondaryRoute != 0) return SectValidation.Fail("secondary_already_selected");
            SectValidation val = SectRouteRules.ValidateSecondary((SectRoute)state.Route, pSecondary, level);
            if (!val.Ok) return val;
            state.SecondaryRoute = (int)pSecondary;
            SectOrgStore.Save(pSect, state);
            RefreshAllMemberTraits(pSect);
            return val;
        }

        public static SectValidation TrySetPolicies(SectData pSect, SectAllocationPolicy pAlloc, SectManagementPolicy pMgmt, SectDevelopmentPolicy pDev)
        {
            if (pSect == null) throw new ArgumentNullException(nameof(pSect));
            if (pAlloc != SectAllocationPolicy.Equal && pAlloc != SectAllocationPolicy.Merit && pAlloc != SectAllocationPolicy.Elite)
                return SectValidation.Fail("allocation_policy_invalid");
            if (pMgmt != SectManagementPolicy.Loose && pMgmt != SectManagementPolicy.Strict)
                return SectValidation.Fail("management_policy_invalid");
            if (pDev != SectDevelopmentPolicy.ResearchFirst && pDev != SectDevelopmentPolicy.ActionFirst && pDev != SectDevelopmentPolicy.ExpansionFirst)
                return SectValidation.Fail("development_policy_invalid");
            SectOrgState state = SectOrgStore.GetOrMigrate(pSect);
            state.AllocationPolicy = (int)pAlloc;
            state.ManagementPolicy = (int)pMgmt;
            state.DevelopmentPolicy = (int)pDev;
            SectOrgStore.Save(pSect, state);
            return SectValidation.Pass();
        }

        public static SectValidation TryQueueAction(SectData pSect, SectActionType pType, string pTargetId, SectConflictMode pMode)
        {
            if (pSect == null) throw new ArgumentNullException(nameof(pSect));
            SectOrgState state = SectOrgStore.GetOrMigrate(pSect);
            if (pType == SectActionType.None)
            {
                state.QueuedAction = 0;
                state.QueuedTargetId = "";
                state.QueuedConflictMode = (int)SectConflictMode.Confront;
                SectOrgStore.Save(pSect, state);
                return SectValidation.Pass();
            }
            if (!SectActionRules.IsValidAction(pType)) return SectValidation.Fail("action_invalid");
            if (pMode != SectConflictMode.Confront && pMode != SectConflictMode.Negotiate && pMode != SectConflictMode.Avoid)
                return SectValidation.Fail("conflict_mode_invalid");
            if (pType == SectActionType.HostileConflict)
            {
                var target = SectActionRules.ValidateConflictTarget(pSect.Id, pTargetId, SectManager.GetSect(pTargetId) != null);
                if (!target.Ok) return target;
            }
            string targetId = pType == SectActionType.HostileConflict ? pTargetId : "";
            var validation = SectOrgActionService.ValidateQueue(pSect, state, pType, targetId, pMode);
            if (!validation.Ok) return validation;
            state.QueuedAction = (int)pType;
            state.QueuedTargetId = targetId;
            state.QueuedConflictMode = (int)(pType == SectActionType.HostileConflict ? pMode : SectConflictMode.Confront);
            SectOrgStore.Save(pSect, state);
            return SectValidation.Pass();
        }

        public static void SetSquad(Actor pMember, int pSquad)
        {
            if (pMember == null) throw new ArgumentNullException(nameof(pMember));
            if (pSquad < 0) throw new ArgumentOutOfRangeException(nameof(pSquad));
            CultivationData.SetSectSquad(pMember, pSquad);
        }

        /// <summary>年度世界节拍：忠诚变化、行动结算、外交/关系、分裂与合并检查。</summary>
        public static void RunAnnualWorldTick()
        {
            int year = GetCurrentYear();
            var sects = SectManager.GetAllSects();
            sects.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
            foreach (SectData sect in sects)
            {
                if (sect == null || sect.MasterId <= 0) continue;
                if (SectManager.FindActor(sect.MasterId) == null) continue;
                SectOrgState state = SectOrgStore.GetOrMigrate(sect);
                ApplyAnnualLoyalty(sect, state, year);
                int slots = SectPolicyRules.GetActionSlots(SectManager.GetSectLevel(sect), (SectRoute)state.Route,
                    (SectRoute)state.SecondaryRoute, (SectDevelopmentPolicy)state.DevelopmentPolicy);
                var completed = new List<SectActionType>(slots);
                while (completed.Count < slots)
                {
                    SectActionRecord action = SectOrgActionService.ResolveAnnual(sect, state, year, completed);
                    if (action == null) break;
                    completed.Add((SectActionType)action.ActionType);
                }
                SectOrgRelationService.RunAnnualDiplomacy(sect, state, year);
            }
            SectOrgRelationService.RunAnnualMerges(year);
            SectOrgSuccessionService.RunAnnualSplits(year);
        }

        public static void ApplyAnnualLoyalty(SectData pSect, SectOrgState pState, int pYear)
        {
            bool lastOk = pState.LastActionYear > 0 && (SectActionOutcome)pState.LastActionOutcome == SectActionOutcome.Success;
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m == null || !m.isAlive()) continue;
                int rank = CultivationData.GetSectRank(m);
                float delta = SectOrgBonusRules.GetAnnualLoyaltyDelta(pState, rank, lastOk);
                float cur = CultivationData.GetSectLoyalty(m);
                CultivationData.SetSectLoyalty(m, cur + delta);
            }
        }

        internal static int GetCurrentYear()
        {
            if (World.world == null) return 0;
            return (int)(World.world.getCurWorldTime() / 365.0);
        }
    }
}
