namespace Code.Combat
{
    /// <summary>
    /// 怒气系统纯逻辑（无 Unity / Actor 依赖，可在无头单测里直接跑）：
    /// 累积上限、闲置衰减、能否支付与扣减都收敛在这里；<see cref="RageSystem"/> 的 Actor 侧封装只负责读写存档。
    /// </summary>
    public static class RageSystemCore
    {
        public const float MaxRage = 100f;
        /// <summary>普通攻击每次累积的怒气。</summary>
        public const float GainPerAttack = 25f;
        /// <summary>闲置多久（秒）后才开始衰减。</summary>
        public const float IdleBeforeDecay = 6f;
        /// <summary>衰减期间每秒流失的怒气。</summary>
        public const float DecayPerSecond = 8f;

        /// <summary>按闲置时长推算衰减后的怒气（封顶 0~<see cref="MaxRage"/>）；与 RageSystem.Current 同一口径。</summary>
        public static float ApplyDecay(float pValue, float pIdleSeconds)
        {
            if (pValue <= 0f) return 0f;
            if (pIdleSeconds > IdleBeforeDecay)
                pValue -= (pIdleSeconds - IdleBeforeDecay) * DecayPerSecond;
            if (pValue < 0f) return 0f;
            else if (pValue > MaxRage) return MaxRage;
            return pValue;
        }

        /// <summary>当前怒气是否付得起这笔代价；代价 ≤ 0 视为不消耗，恒可支付。</summary>
        public static bool CanSpend(float pCurrentRage, float pCost)
        {
            if (pCost <= 0f) return true;
            return pCurrentRage >= pCost;
        }

        /// <summary>扣减怒气（纯函数）：返回剩余怒气；不足时扣到 0，不产生负值。代价 ≤ 0 原样返回。</summary>
        public static float Spend(float pCurrentRage, float pCost)
        {
            if (pCost <= 0f) return pCurrentRage;
            float left = pCurrentRage - pCost;
            return left < 0f ? 0f : left;
        }
    }
}
