using System;
using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Sect
{
    /// <summary>
    /// 新组织状态持久化：状态 JSON 存在领袖的 ds_sect_org_state 键，成员忠诚/小队存成员 actor 键。
    /// 首次加载旧组织 v1 存档时通过 SectOrgMigration 幂等迁移，保留成员/贡献/职位/库藏。
    /// </summary>
    public static class SectOrgStore
    {
        private static readonly Dictionary<string, SectOrgState> _states = new Dictionary<string, SectOrgState>();

        public static void ClearRuntime()
        {
            _states.Clear();
        }

        public static SectOrgState GetOrMigrate(SectData pSect)
        {
            if (pSect == null) throw new ArgumentNullException(nameof(pSect));
            if (_states.TryGetValue(pSect.Id, out SectOrgState cached))
                return cached;

            Actor leader = SectManager.FindActor(pSect.MasterId);
            if (leader == null)
                throw new InvalidOperationException("组织状态加载失败：组织 " + pSect.Id + " 缺少在任领袖");

            string json = CultivationData.GetOrgStateJson(leader);
            SectOrgState state;
            if (!string.IsNullOrEmpty(json))
            {
                state = JsonUtility.FromJson<SectOrgState>(json);
                if (state == null) throw new InvalidOperationException("组织状态 JSON 解析为空: " + pSect.Id);
                if (state.SchemaVersion < SectOrgMigration.CurrentSchema)
                {
                    state = SectOrgMigration.Migrate(BuildLegacySnapshot(pSect), state, ChooseFallbackRoute(leader));
                    Save(pSect, state);
                }
                else
                {
                    NormalizeLoaded(state, pSect.Id);
                    _states[pSect.Id] = state;
                }
                return state;
            }

            state = SectOrgMigration.Migrate(BuildLegacySnapshot(pSect), null, ChooseFallbackRoute(leader));
            InitMemberOrgData(pSect, leader);
            Save(pSect, state);
            return state;
        }

        public static void Save(SectData pSect, SectOrgState pState)
        {
            if (pSect == null) throw new ArgumentNullException(nameof(pSect));
            if (pState == null) throw new ArgumentNullException(nameof(pState));
            Actor leader = SectManager.FindActor(pSect.MasterId);
            if (leader == null)
                throw new InvalidOperationException("组织状态保存失败：组织 " + pSect.Id + " 缺少在任领袖");
            pState.SchemaVersion = SectOrgMigration.CurrentSchema;
            _states[pSect.Id] = pState;
            CultivationData.SetOrgStateJson(leader, JsonUtility.ToJson(pState));
        }

        public static void Transfer(SectData pSect, Actor pOldLeader, Actor pNewLeader, SectOrgState pState)
        {
            if (pSect == null || pOldLeader == null || pNewLeader == null || pState == null)
                throw new ArgumentNullException(nameof(pState));
            pState.SchemaVersion = SectOrgMigration.CurrentSchema;
            _states[pSect.Id] = pState;
            CultivationData.SetOrgStateJson(pNewLeader, JsonUtility.ToJson(pState));
            CultivationData.SetOrgStateJson(pOldLeader, "");
        }

        /// <summary>领袖死亡场景：旧领袖已不在 World 索引时直接从其 actor 读状态 JSON 并移交新领袖。</summary>
        public static SectOrgState TransferOnSuccession(SectData pSect, Actor pOldLeader, Actor pNewLeader)
        {
            if (pSect == null || pOldLeader == null || pNewLeader == null)
                throw new ArgumentNullException(nameof(pSect));
            if (_states.TryGetValue(pSect.Id, out SectOrgState cached))
            {
                Transfer(pSect, pOldLeader, pNewLeader, cached);
                return cached;
            }
            string json = CultivationData.GetOrgStateJson(pOldLeader);
            SectOrgState state;
            if (!string.IsNullOrEmpty(json))
            {
                state = JsonUtility.FromJson<SectOrgState>(json);
                if (state == null) throw new InvalidOperationException("组织状态 JSON 解析为空: " + pSect.Id);
                if (state.SchemaVersion < SectOrgMigration.CurrentSchema)
                    state = SectOrgMigration.Migrate(BuildLegacySnapshot(pSect), state, ChooseFallbackRoute(pOldLeader));
                else
                    NormalizeLoaded(state, pSect.Id);
            }
            else
            {
                state = SectOrgMigration.Migrate(BuildLegacySnapshot(pSect), null, ChooseFallbackRoute(pOldLeader));
            }
            Transfer(pSect, pOldLeader, pNewLeader, state);
            return state;
        }

        public static void Remove(SectData pSect)
        {
            if (pSect == null) return;
            _states.Remove(pSect.Id);
        }

        private static void NormalizeLoaded(SectOrgState pState, string pSectId)
        {
            if (pState.Relations == null) throw new InvalidOperationException("组织状态缺少 relations: " + pSectId);
            if (pState.RecentActions == null) throw new InvalidOperationException("组织状态缺少 recentActions: " + pSectId);
            if (!SectRouteRules.IsValidRoute((SectRoute)pState.Route))
                throw new InvalidOperationException("组织状态路线非法: " + pSectId + " route=" + pState.Route);
            if (pState.QueuedTargetId == null) throw new InvalidOperationException("组织状态缺少 queuedTargetId: " + pSectId);
        }

        private static SectRoute ChooseFallbackRoute(Actor pLeader)
        {
            int tier = CultivationData.GetRealmTier(pLeader);
            int elements = CultivationData.GetUnlockedElements(pLeader)?.Count ?? 0;
            return SectRouteRules.ChooseAiRoute(tier, elements, false, false, (int)(pLeader.getID() & 0x7fffffff));
        }

        private static void InitMemberOrgData(SectData pSect, Actor pLeader)
        {
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m == null || !m.isAlive()) continue;
                if (CultivationData.GetSectLoyalty(m) <= 0f) CultivationData.SetSectLoyalty(m, SectOrgMigration.DefaultLoyalty);
                CultivationData.SetSectSquad(m, CultivationData.GetSectSquad(m));
            }
            int leaderRank = CultivationData.GetSectRank(pLeader);
            if (leaderRank <= 0) CultivationData.SetSectRank(pLeader, (int)SectRank.Leader);
        }

        public static SectLegacySnapshot BuildLegacySnapshot(SectData pSect)
        {
            var snap = new SectLegacySnapshot
            {
                SavedId = pSect.Id,
                Name = pSect.Name,
                LeaderId = pSect.MasterId.ToString(),
                FoundingYear = pSect.FoundingYear,
                Treasury = pSect.Treasury,
                HeritageGen = pSect.HeritageGen,
                AncestorName = pSect.AncestorName,
                AncestorTier = pSect.AncestorTier,
                Breaks = pSect.Breaks,
                BreakYear = pSect.BreakYear,
            };
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m == null || !m.isAlive()) continue;
                snap.Members.Add(new SectLegacyMember
                {
                    ActorId = mid.ToString(),
                    Rank = CultivationData.GetSectRank(m),
                    Contribution = CultivationData.GetSectContribution(m),
                    JoinYear = CultivationData.GetSectJoinYear(m),
                    Loyalty = CultivationData.GetSectLoyalty(m),
                    Squad = CultivationData.GetSectSquad(m),
                });
            }
            return snap;
        }
    }
}
