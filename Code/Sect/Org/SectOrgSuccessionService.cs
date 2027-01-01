using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Events;
using Code.Realm;
using Code.Traits;
using Code.UI;
using UnityEngine;

namespace Code.Sect
{
    /// <summary>继承、竞争、分裂服务：状态随领袖移交、低忠诚成员另立新组织。</summary>
    public static class SectOrgSuccessionService
    {
        /// <summary>领袖死亡/禅让时移交组织状态 JSON，并刷新继承者的职位与研究节点特质。</summary>
        public static void TransferOnSuccession(SectData pSect, Actor pOldLeader, Actor pNewLeader)
        {
            SectOrgState state = SectOrgStore.TransferOnSuccession(pSect, pOldLeader, pNewLeader);
            pSect.Treasury = CultivationData.GetSectTreasury(pOldLeader);
            pSect.HeritageGen = Math.Max(1, CultivationData.GetHeritageGen(pOldLeader) + 1);
            SectManager.PersistLeader(pSect, pNewLeader, false);
            CultivationData.SetSectTreasury(pOldLeader, 0f);
            if (pSect.MemberIds.Contains(pOldLeader.getID()))
            {
                CultivationData.SetSectRank(pOldLeader, (int)SectRank.Founder);
                TraitManager.ApplySectTrait(pOldLeader, (int)SectRank.Founder, true);
            }
            RefreshAll(pSect, state);
        }

        public static void RefreshAll(SectData pSect, SectOrgState pState)
        {
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m != null && m.isAlive()) SectOrgService.RefreshMemberTraits(m, pSect, pState);
            }
        }

        /// <summary>年度检查低忠诚成员：达到最少人数时另立新组织，带走部分库藏并写入事件历史。</summary>
        public static List<SectData> RunAnnualSplits(int pYear)
        {
            var created = new List<SectData>();
            var sects = SectManager.GetAllSects();
            sects.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
            foreach (SectData sect in sects)
            {
                if (sect == null || sect.MasterId <= 0) continue;
                Actor leader = SectManager.FindActor(sect.MasterId);
                if (leader == null || !leader.isAlive()) continue;
                var candidates = BuildCandidates(sect);
                List<string> splitIds = SectSuccessionRules.FindSplitMembers(candidates, leader.getID().ToString());
                if (splitIds.Count == 0) continue;

                var members = new List<Actor>();
                foreach (string idStr in splitIds)
                {
                    if (!long.TryParse(idStr, out long id)) continue;
                    Actor m = SectManager.FindActor(id);
                    if (m != null && m.isAlive()) members.Add(m);
                }
                if (members.Count < SectSuccessionRules.SplitMinMembers) continue;

                SectOrgState parentState = SectOrgService.GetState(sect);
                float parentTreasury = CultivationData.GetSectTreasury(leader);
                float taken = parentTreasury * 0.20f;
                CultivationData.SetSectTreasury(leader, parentTreasury - taken);
                sect.Treasury = parentTreasury - taken;

                Actor founder = members[0];
                SectData child = SectManager.CreateSplitSect(sect, founder, members, taken);
                created.Add(child);
                DSEventManager.RecordEvent(DSEventType.Faction,
                    string.Format(UILocalization.Get("org_split_title"), child.Name),
                    string.Format(UILocalization.Get("org_split_desc"), sect.Name, child.Name, members.Count, pYear),
                    TitleSuffixManager.GetBaseName(founder), founder.getID(), CultivationData.GetRealmTier(founder), founder);
                parentState.Reputation = Math.Max(0f, parentState.Reputation - 3f);
                SectOrgStore.Save(sect, parentState);
            }
            return created;
        }

        private static List<SectSuccessionCandidate> BuildCandidates(SectData pSect)
        {
            var list = new List<SectSuccessionCandidate>();
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m == null || !m.isAlive()) continue;
                list.Add(new SectSuccessionCandidate
                {
                    ActorId = mid.ToString(),
                    Rank = CultivationData.GetSectRank(m),
                    Contribution = CultivationData.GetSectContribution(m),
                    Tier = CultivationData.GetRealmTier(m),
                    Loyalty = CultivationData.GetSectLoyalty(m),
                });
            }
            return list;
        }
    }
}
