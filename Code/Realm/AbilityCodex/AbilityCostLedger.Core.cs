// ============================================================
// 文件: AbilityCostLedger.Core.cs
// 归属: 超能图鉴 · 代价账本
// 职责: 纯逻辑核——代价账户划分、欠账衰减、反噬档位与状态 id 推导。
//       不引用 Actor/UnityEngine，可被测试工程链接（tests/Realm）。
// 设定: 《万物有价》代价守恒——三类账户：
//       血肉（命/血/魂/寿/时）可缓慢偿还；
//       感官（感官/体温/环境/命运）偿还更快；
//       心灵（记忆/情感/理智/自由/身份）永不消退——反噬律：不可逆。
// 档位: 欠账 ≥0.5 → 轻度反噬；≥1.5 → 深度反噬；≥3.0 → 深度反噬+致命回索；
//       封顶 6.0（防极端连发把账本打穿）。
// ============================================================

namespace Code.Realm.AbilityCodex
{
    /// <summary>代价账户：按《万物有价》把 14 种代价折进三个"看不见的账户"。</summary>
    public enum CostBucket
    {
        None = 0,
        Flesh = 1,   // 血肉账户：Health / Blood / Soul / Lifespan / Time
        Mind = 2,    // 心灵账户：Memory / Emotion / Sanity / Freedom / Identity（不可逆）
        Sense = 3,   // 感官账户：Sense / BodyHeat / Environment / Fate
    }

    public static class AbilityCostLedgerCore
    {
        public const float Tier1Debt = 0.5f;
        public const float Tier2Debt = 1.5f;
        public const float Tier3Debt = 3.0f;
        public const float DebtCap = 6f;

        /// <summary>血肉账户每秒偿还速率（约 40 秒还清一次轻度欠账）。</summary>
        public const float DecayFleshPerSec = 0.012f;
        /// <summary>感官账户每秒偿还速率（比血肉快：身体会适应，心不会）。</summary>
        public const float DecaySensePerSec = 0.016f;

        public static CostBucket BucketOf(AbilityCostKind kind)
        {
            switch (kind)
            {
                case AbilityCostKind.Health:
                case AbilityCostKind.Blood:
                case AbilityCostKind.Soul:
                case AbilityCostKind.Lifespan:
                case AbilityCostKind.Time:
                    return CostBucket.Flesh;
                case AbilityCostKind.Memory:
                case AbilityCostKind.Emotion:
                case AbilityCostKind.Sanity:
                case AbilityCostKind.Freedom:
                case AbilityCostKind.Identity:
                    return CostBucket.Mind;
                case AbilityCostKind.Sense:
                case AbilityCostKind.BodyHeat:
                case AbilityCostKind.Environment:
                case AbilityCostKind.Fate:
                    return CostBucket.Sense;
                default:
                    return CostBucket.None;
            }
        }

        public static float DecayPerSec(CostBucket bucket)
        {
            switch (bucket)
            {
                case CostBucket.Flesh: return DecayFleshPerSec;
                case CostBucket.Sense: return DecaySensePerSec;
                default: return 0f;   // 心灵账户永不衰减
            }
        }

        /// <summary>惰性衰减：按距上次记账的时间差折算，不到 0。</summary>
        public static float ApplyDecay(float debt, CostBucket bucket, float elapsedSec)
        {
            if (debt <= 0f || elapsedSec <= 0f) return debt;
            float decayed = debt - DecayPerSec(bucket) * elapsedSec;
            return decayed < 0f ? 0f : decayed;
        }

        public static int TierOf(float debt)
        {
            if (debt >= Tier3Debt) return 3;
            if (debt >= Tier2Debt) return 2;
            if (debt >= Tier1Debt) return 1;
            return 0;
        }

        public static float Cap(float debt)
        {
            return debt > DebtCap ? DebtCap : (debt < 0f ? 0f : debt);
        }

        /// <summary>反噬状态 id：档1 用浅层（ds_cost_*），档2/3 用深层（ds_cost_*_deep）。</summary>
        public static string StatusIdOf(CostBucket bucket, int tier)
        {
            switch (bucket)
            {
                case CostBucket.Flesh: return tier <= 1 ? "ds_cost_flesh" : "ds_cost_flesh_deep";
                case CostBucket.Mind: return tier <= 1 ? "ds_cost_mind" : "ds_cost_mind_deep";
                case CostBucket.Sense: return tier <= 1 ? "ds_cost_sense" : "ds_cost_sense_deep";
                default: return null;
            }
        }

        /// <summary>浅层反噬时长（秒）。</summary>
        public const float LightDuration = 45f;
        /// <summary>深层反噬时长（秒）——心灵账户因不衰减会不断刷新，近似永久。</summary>
        public const float DeepDuration = 240f;
    }
}
