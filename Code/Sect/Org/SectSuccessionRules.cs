using System;
using System.Collections.Generic;

namespace Code.Sect
{
    public sealed class SectSuccessionCandidate
    {
        public string ActorId = "";
        public int Rank;
        public float Contribution;
        public int Tier;
        public float Loyalty;
    }

    public sealed class SectSuccessionDecision
    {
        public bool HasHeir;
        public string HeirActorId = "";
        public SectSuccessionKind Kind;
    }

    /// <summary>继承、竞争、低忠诚分裂规则（纯逻辑）。</summary>
    public static class SectSuccessionRules
    {
        public const float SplitLoyaltyThreshold = 35f;
        public const int SplitMinMembers = 3;

        /// <summary>继承顺序：指定继承者 → 副领袖 → 高贡献指挥官；都没有时由高贡献/高境界成员竞争接任。</summary>
        public static SectSuccessionDecision PickSuccession(IList<SectSuccessionCandidate> pCandidates, string pDeadLeaderId)
        {
            if (pCandidates == null) throw new ArgumentNullException(nameof(pCandidates));
            var alive = new List<SectSuccessionCandidate>();
            foreach (var c in pCandidates)
            {
                if (c == null || c.ActorId == pDeadLeaderId) continue;
                if (c.Rank <= (int)SectRank.None) continue;
                alive.Add(c);
            }
            if (alive.Count == 0) return new SectSuccessionDecision { HasHeir = false, Kind = SectSuccessionKind.None };

            var heritors = alive.FindAll(c => c.Rank == (int)SectRank.Heritor);
            if (heritors.Count > 0)
                return new SectSuccessionDecision { HasHeir = true, HeirActorId = Best(heritors, true).ActorId, Kind = SectSuccessionKind.AppointedHeritor };

            var deputies = alive.FindAll(c => c.Rank == (int)SectRank.DeputyLeader);
            if (deputies.Count > 0)
                return new SectSuccessionDecision { HasHeir = true, HeirActorId = Best(deputies, true).ActorId, Kind = SectSuccessionKind.DeputyLeader };

            var commanders = alive.FindAll(c => c.Rank == (int)SectRank.Commander);
            if (commanders.Count > 0)
                return new SectSuccessionDecision { HasHeir = true, HeirActorId = Best(commanders, false).ActorId, Kind = SectSuccessionKind.CommanderByContribution };

            if (alive.Count == 1)
                return new SectSuccessionDecision { HasHeir = true, HeirActorId = alive[0].ActorId, Kind = SectSuccessionKind.Competition };

            SectSuccessionCandidate winner = Best(alive, false);
            return new SectSuccessionDecision { HasHeir = true, HeirActorId = winner.ActorId, Kind = SectSuccessionKind.Competition };
        }

        private static SectSuccessionCandidate Best(List<SectSuccessionCandidate> pList, bool pPreferTier)
        {
            SectSuccessionCandidate best = null;
            float bestScore = float.NegativeInfinity;
            foreach (var c in pList)
            {
                float score = pPreferTier ? c.Tier * 1000f + c.Contribution : c.Contribution * 2f + c.Tier * 120f + c.Loyalty;
                if (score > bestScore) { bestScore = score; best = c; }
            }
            return best;
        }

        /// <summary>低忠诚成员（非领袖）达到最低人数时可另立新组织，返回成员 id 列表；否则返回空列表。</summary>
        public static List<string> FindSplitMembers(IList<SectSuccessionCandidate> pMembers, string pLeaderId)
        {
            var result = new List<string>();
            if (pMembers == null) return result;
            foreach (var c in pMembers)
            {
                if (c == null || c.ActorId == pLeaderId) continue;
                if (c.Loyalty < SplitLoyaltyThreshold) result.Add(c.ActorId);
            }
            return result.Count >= SplitMinMembers ? result : new List<string>();
        }

        /// <summary>指定继承者的接任优先级得分，用于 UI 排序与 AI 推荐。</summary>
        public static float GetHeirScore(SectSuccessionCandidate pCandidate, bool pIsAppointedHeritor, bool pIsDeputy)
        {
            if (pCandidate == null) throw new ArgumentNullException(nameof(pCandidate));
            float score = pCandidate.Contribution + pCandidate.Tier * 100f + pCandidate.Loyalty;
            if (pIsAppointedHeritor) score += 100000f;
            if (pIsDeputy) score += 50000f;
            if (pCandidate.Rank == (int)SectRank.Commander) score += 20000f;
            return score;
        }
    }
}
