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
    /// <summary>组织间关系服务：关系值维护、年度外交/竞争、合作、长期合作后的合并。</summary>
    public static class SectOrgRelationService
    {
        public static SectRelationEntry FindRelation(SectOrgState pState, string pOtherId)
        {
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            if (string.IsNullOrEmpty(pOtherId)) return null;
            foreach (SectRelationEntry e in pState.Relations)
                if (e != null && e.OtherId == pOtherId) return e;
            return null;
        }

        public static float GetRelationValue(SectOrgState pState, string pOtherId)
        {
            SectRelationEntry e = FindRelation(pState, pOtherId);
            return e != null ? e.Value : 0f;
        }

        public static void AdjustRelation(SectOrgState pState, string pOtherId, float pDelta)
        {
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            if (string.IsNullOrEmpty(pOtherId)) throw new ArgumentException("关系目标组织 id 不能为空", nameof(pOtherId));
            SectRelationEntry e = FindRelation(pState, pOtherId);
            if (e == null)
            {
                e = new SectRelationEntry { OtherId = pOtherId, Value = 0f, CooperationYears = 0 };
                pState.Relations.Add(e);
            }
            e.Value = SectRelationRules.Adjust(e.Value, pDelta);
        }

        /// <summary>AI 每年按路线/关系发起 1 次外交、合作或竞争，并在事件历史播报。</summary>
        public static void RunAnnualDiplomacy(SectData pSect, SectOrgState pState, int pYear)
        {
            if (pSect == null || pState == null) throw new ArgumentNullException(nameof(pSect));
            Actor leader = SectManager.FindActor(pSect.MasterId);
            if (leader == null) throw new InvalidOperationException("外交结算失败：组织 " + pSect.Id + " 缺少在任领袖");
            var others = new List<SectData>();
            foreach (SectData s in SectManager.GetAllSects())
            {
                if (s == null || s.Id == pSect.Id || s.MasterId <= 0) continue;
                if (SectManager.FindActor(s.MasterId) == null) continue;
                others.Add(s);
            }
            if (others.Count == 0) return;
            others.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));

            SectData target = null;
            float bestAbs = -1f;
            foreach (SectData o in others)
            {
                float v = GetRelationValue(pState, o.Id);
                float abs = Math.Abs(v) + (v >= 40f ? 20f : 0f);
                if (abs > bestAbs) { bestAbs = abs; target = o; }
            }
            SectOrgState targetState = SectOrgService.GetState(target);
            float relation = GetRelationValue(pState, target.Id);
            SectRoute route = (SectRoute)pState.Route;
            int seed = (pYear * 31 + (int)(pSect.MasterId & 0xffff) + pSect.Id.Length) & 0x7fffffff;

            if (relation >= 40f)
            {
                float gain = SectRelationRules.CooperationGain(relation);
                AdjustRelation(pState, target.Id, gain);
                AdjustRelation(targetState, pSect.Id, gain);
                SectAnnualRules.RecordCooperation(FindRelation(pState, target.Id), pYear);
                SectAnnualRules.RecordCooperation(FindRelation(targetState, pSect.Id), pYear);
                SectOrgStore.Save(pSect, pState);
                SectOrgStore.Save(target, targetState);
                LogEvent(leader, "org_cooperate_event_title", "org_cooperate_event_desc", pSect.Name, target.Name);
                return;
            }

            if (relation <= -50f)
            {
                SectConflictMode mode = route == SectRoute.Combat ? SectConflictMode.Confront
                    : (route == SectRoute.Expansion ? SectConflictMode.Avoid : SectConflictMode.Negotiate);
                float own = SectManager.GetPower(pSect);
                float theirs = SectManager.GetPower(target);
                float roll = UnityEngine.Random.value;
                SectConflictResolution res = SectRelationRules.ResolveConflict(mode, own, theirs, relation, roll);
                AdjustRelation(pState, target.Id, res.RelationDelta);
                AdjustRelation(targetState, pSect.Id, res.RelationDelta * 0.5f);
                pState.Reputation = Math.Max(0f, Math.Min(100f, pState.Reputation + res.ReputationDelta));
                if (res.TreasuryDelta > 0f) SectOrgService.AddTreasury(pSect, leader, res.TreasuryDelta);
                else if (res.TreasuryDelta < 0f)
                {
                    float cur = CultivationData.GetSectTreasury(leader);
                    float next = Math.Max(0f, cur + res.TreasuryDelta);
                    CultivationData.SetSectTreasury(leader, next);
                    pSect.Treasury = next;
                }
                SectOrgStore.Save(pSect, pState);
                SectOrgStore.Save(target, targetState);
                LogEvent(leader, "org_conflict_event_title", "org_conflict_event_desc", pSect.Name, target.Name,
                    UILocalization.Get(SectActionRules.GetConflictModeKey(mode)), res.CasualtyCount);
                return;
            }

            float delta = SectRelationRules.GetDiplomacyDelta(route, relation, seed);
            AdjustRelation(pState, target.Id, delta);
            AdjustRelation(targetState, pSect.Id, delta * 0.5f);
            SectOrgStore.Save(pSect, pState);
            SectOrgStore.Save(target, targetState);
            LogEvent(leader, "org_diplomacy_event_title", "org_diplomacy_event_desc", pSect.Name, target.Name,
                (int)Math.Round(delta), (int)Math.Round(GetRelationValue(pState, target.Id)));
        }

        /// <summary>年度合并检查：满足规则的合作组织合并，保留主名与主路线；被合并方成员转入并保留贡献/职位。</summary>
        public static void RunAnnualMerges(int pYear)
        {
            var sects = SectManager.GetAllSects();
            sects.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
            var removed = new HashSet<string>();
            for (int i = 0; i < sects.Count; i++)
            {
                SectData a = sects[i];
                if (a == null || removed.Contains(a.Id) || a.MasterId <= 0) continue;
                if (SectManager.FindActor(a.MasterId) == null) continue;
                for (int j = i + 1; j < sects.Count; j++)
                {
                    SectData b = sects[j];
                    if (b == null || removed.Contains(b.Id) || b.MasterId <= 0) continue;
                    if (SectManager.FindActor(b.MasterId) == null) continue;
                    SectOrgState sa = SectOrgService.GetState(a);
                    SectOrgState sb = SectOrgService.GetState(b);
                    SectRelationEntry rel = FindRelation(sa, b.Id);
                    if (rel == null) continue;
                    bool crisis = DisasterManager.GetActiveRifts().Count > 0 || HasActiveWar();
                    SectMergeDecision eval = SectRelationRules.EvaluateMerge(
                        SectManager.GetPower(a), a.MemberIds.Count, SectManager.GetSectLevel(a),
                        SectManager.GetPower(b), b.MemberIds.Count, SectManager.GetSectLevel(b),
                        rel.Value, rel.CooperationYears, crisis);
                    if (!eval.CanMerge) continue;
                    SectData keeper = eval.KeeperIsA ? a : b;
                    SectData loser = eval.KeeperIsA ? b : a;
                    MergeInto(keeper, loser, pYear);
                    removed.Add(loser.Id);
                    if (loser == a) break;
                }
            }
        }

        public static void MergeInto(SectData pKeeper, SectData pLoser, int pYear)
        {
            if (pKeeper == null || pLoser == null) throw new ArgumentNullException(nameof(pKeeper));
            if (pKeeper.Id == pLoser.Id) throw new InvalidOperationException("不能把组织合并到自身");
            Actor keeperLeader = SectManager.FindActor(pKeeper.MasterId);
            Actor loserLeader = SectManager.FindActor(pLoser.MasterId);
            if (keeperLeader == null || loserLeader == null)
                throw new InvalidOperationException("合并失败：主组织或被合并组织缺少在任领袖");
            SectOrgState keeperState = SectOrgService.GetState(pKeeper);
            SectOrgState loserState = SectOrgService.GetState(pLoser);

            float loserTreasury = CultivationData.GetSectTreasury(loserLeader);
            float transferred = loserTreasury * 0.5f;
            CultivationData.SetSectTreasury(loserLeader, 0f);
            SectOrgService.AddTreasury(pKeeper, keeperLeader, transferred);
            keeperState.Reputation = Math.Max(0f, Math.Min(100f, keeperState.Reputation + loserState.Reputation * 0.5f));
            float cap = SectPolicyRules.GetResearchCap(SectManager.GetSectLevel(pKeeper));
            keeperState.ResearchData = Math.Min(cap, keeperState.ResearchData + loserState.ResearchData * 0.5f);

            foreach (long mid in new List<long>(pLoser.MemberIds))
            {
                Actor m = SectManager.FindActor(mid);
                if (m == null || !m.isAlive()) continue;
                bool isLoserLeader = m == loserLeader;
                CultivationData.SetSectId(m, pKeeper.Id);
                CultivationData.SetSectName(m, pKeeper.Name);
                CultivationData.SetMembershipYears(m, pKeeper, pYear);
                CultivationData.SetSectBreaks(m, pKeeper.Breaks);
                CultivationData.SetSectAncestorName(m, pKeeper.AncestorName);
                CultivationData.SetHeritageGen(m, pKeeper.HeritageGen);
                CultivationData.SetMasterId(m, pKeeper.MasterId.ToString());
                if (isLoserLeader) CultivationData.SetSectRank(m, (int)SectRank.Commander);
                Code.Traits.TraitManager.ApplySectTrait(m, CultivationData.GetSectRank(m), false);
                if (!pKeeper.MemberIds.Contains(mid)) pKeeper.MemberIds.Add(mid);
                SectOrgService.RefreshMemberTraits(m, pKeeper, keeperState);
            }
            pLoser.MemberIds.Clear();
            SectOrgStore.Save(pKeeper, keeperState);
            CultivationData.SetOrgStateJson(loserLeader, "");
            SectOrgStore.Remove(pLoser);
            SectManager.RemoveSectRuntime(pLoser.Id);
            SectManager.RecordSectArchive(pLoser);
            LogEvent(keeperLeader, "org_merge_event_title", "org_merge_event_desc", pKeeper.Name, pLoser.Name, pYear);
        }

        private static bool HasActiveWar()
        {
            if (World.world == null || World.world.wars == null) return false;
            foreach (var war in World.world.wars.getActiveWars()) return true;
            return false;
        }

        private static void LogEvent(Actor pLeader, string pTitleKey, string pDescKey, params object[] pArgs)
        {
            DSEventManager.RecordEvent(DSEventType.Faction, UILocalization.Get(pTitleKey),
                string.Format(UILocalization.Get(pDescKey), pArgs),
                TitleSuffixManager.GetBaseName(pLeader), pLeader.getID(), CultivationData.GetRealmTier(pLeader), pLeader);
        }
    }
}
