
namespace Code.Realm.AbilityCodex
{
    public enum CostBucket
    {
        None = 0,
        Flesh = 1,
        Mind = 2,
        Sense = 3,
    }

    public static class AbilityCostLedgerCore
    {
        public const float Tier1Debt = 0.5f;
        public const float Tier2Debt = 1.5f;
        public const float Tier3Debt = 3.0f;
        public const float DebtCap = 6f;

        public const float DecayFleshPerSec = 0.012f;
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
                default: return 0f;
            }
        }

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

        public const float LightDuration = 45f;
        public const float DeepDuration = 240f;
    }
}
