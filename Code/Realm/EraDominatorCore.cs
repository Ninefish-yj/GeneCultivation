using System.Collections.Generic;

namespace Code.Realm
{
    /// <summary>
    /// 纪元主宰决策快照：与 WorldBox Actor 解耦的纯数据，便于年度选拔、夺权裁决与单测。
    /// </summary>
    public sealed class EraDominatorSnapshot
    {
        public string ActorId;
        public string Name;
        public float Power;
    }

    /// <summary>新 13 阶与现任主宰的裁决结果。</summary>
    public enum EraDominatorAction
    {
        /// <summary>无主宰，直接就任（首任 / 混沌无主年度兜底）。</summary>
        TakeSeat,
        /// <summary>挑战者战力超过现任，夺权上位。</summary>
        Usurp,
        /// <summary>挑战者战力不及现任，挑战失败进入虚弱期。</summary>
        Repel,
        /// <summary>本年度挑战次数已用完，挑战者被挡下（不进入虚弱期）。</summary>
        BlockedQuota,
    }

    /// <summary>
    /// 纪元主宰选拔 / 裁决的纯逻辑层：只做快照间比较与年度额度判定，
    /// 不触碰 Actor、状态特质与通知。战力口径沿用 RealmJudge.CalculateCombatPower
    /// （生命 × 攻击 × 防御 × 境界 × 基因能量），由外层把 Actor 折算成快照后传入本层。
    /// </summary>
    public static class EraDominatorCore
    {
        /// <summary>主宰攻击加成（乘区系数 = 1 + 此值）。</summary>
        public const float AttackBonusPercent = 0.20f;
        /// <summary>主宰承伤减免比例（乘区系数 = 1 - 此值）。</summary>
        public const float DefenseBonusPercent = 0.20f;
        /// <summary>主宰移动速度加成（乘区系数 = 1 + 此值）。</summary>
        public const float SpeedBonusPercent = 0.10f;

        /// <summary>同一年度内允许发起的主宰挑战次数上限（独立额度：与境界名额挑战的年度次数互不共享）。</summary>
        public const int MaxChallengesPerYear = 3;

        public static float AttackDamageMultiplier => 1f + AttackBonusPercent;
        public static float DamageTakenMultiplier => 1f - DefenseBonusPercent;
        public static float SpeedMultiplier => 1f + SpeedBonusPercent;

        /// <summary>从在世 13 阶候选中选出战力最高者；无候选返回 null。</summary>
        public static EraDominatorSnapshot PickInaugural(IList<EraDominatorSnapshot> candidates)
        {
            EraDominatorSnapshot best = null;
            if (candidates == null) return null;
            for (int i = 0; i < candidates.Count; i++)
            {
                var candidate = candidates[i];
                if (candidate == null) continue;
                if (best == null || candidate.Power > best.Power) best = candidate;
            }
            return best;
        }

        /// <summary>
        /// 裁决挑战者与现任主宰：
        /// 现任为空 → <see cref="EraDominatorAction.TakeSeat"/>；
        /// 年度额度用完 → <see cref="EraDominatorAction.BlockedQuota"/>；
        /// 挑战者战力严格高于现任 → <see cref="EraDominatorAction.Usurp"/>；否则 <see cref="EraDominatorAction.Repel"/>。
        /// </summary>
        public static EraDominatorAction DecideContest(
            EraDominatorSnapshot incumbent,
            EraDominatorSnapshot challenger,
            int yearlyChallengeCount,
            int maxChallengesPerYear)
        {
            if (incumbent == null) return EraDominatorAction.TakeSeat;
            if (yearlyChallengeCount >= maxChallengesPerYear) return EraDominatorAction.BlockedQuota;
            return challenger != null && challenger.Power > incumbent.Power
                ? EraDominatorAction.Usurp
                : EraDominatorAction.Repel;
        }
    }
}
