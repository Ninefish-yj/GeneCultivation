
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Sect;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 组织面板玩家操作：授职 / 逐出 / 禅让 / 争锋。
    /// 规则校验全部委托 SectManager / SectPromotion / SectEvents，本类只做 UI 触发与状态反馈。
    /// </summary>
    public partial class AbilityCodexPanel
    {
        /// <summary>为成员挑选第一个满足条件的任命制职位并授职；无可授职位返回 false。</summary>
        private bool TryAppointMember(Actor member)
        {
            if (member == null) return false;
            foreach (SectRank target in SectRankDefinitions.AppointedTargets)
            {
                if (SectPromotion.TryAppoint(member, target, out _))
                {
                    SetStatus(string.Format(UILocalization.Get("sect_appoint_ok"),
                        TitleSuffixManager.GetBaseName(member), SectManager.GetRankName((int)target)));
                    return true;
                }
            }
            SetStatus(UILocalization.Get("sect_appoint_none"));
            return false;
        }

        private void ExpelMember(Actor member)
        {
            if (member == null) return;
            if (SectManager.RemoveMember(member))
                SetStatus(string.Format(UILocalization.Get("sect_expel_ok"), TitleSuffixManager.GetBaseName(member)));
            else
                SetStatus(UILocalization.Get("sect_expel_fail"));
        }

        private void AbdicateSectLeader(SectData sect)
        {
            if (sect == null) return;
            Actor leader = SectManager.FindActor(sect.MasterId);
            if (SectPromotion.AbdicateLeader(leader))
                SetStatus(string.Format(UILocalization.Get("sect_abdicate_ok"), sect.Name));
            else
                SetStatus(UILocalization.Get("sect_abdicate_fail"));
        }

        /// <summary>手动争锋：为本组织挑选另一个成规模组织发起挑战。</summary>
        private void ChallengeRival(SectData self)
        {
            if (self == null) return;
            var others = new List<SectData>();
            foreach (var s in SectManager.GetAllSects())
            {
                if (s.Id == self.Id) continue;
                if (s.MemberIds.Count >= 2 && SectManager.GetSectLevel(s) >= SectEventsRivalryMinLevel) others.Add(s);
            }
            if (others.Count == 0)
            {
                SetStatus(UILocalization.Get("sect_challenge_none"));
                return;
            }
            SectData b = others[UnityEngine.Random.Range(0, others.Count)];
            if (SectEvents.RunRivalry(self, b))
                SetStatus(string.Format(UILocalization.Get("sect_challenge_ok"), self.Name, b.Name));
            else
                SetStatus(UILocalization.Get("sect_challenge_fail"));
        }

        // 与 SectEvents 争锋最低等级口径保持一致（避免 UI 层反向依赖事件内部常量）
        private const int SectEventsRivalryMinLevel = 2;
    }
}
