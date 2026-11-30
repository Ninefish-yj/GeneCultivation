
using UnityEngine;

namespace Code.Combat
{
    public static partial class CombatBalance
    {
        public struct TierDef
        {
            public float FxScale;
            public float TerrainRadius;
            public float DamageRadius;
        }

        public static readonly TierDef[] Tiers = Build();

        private static TierDef[] Build()
        {
            var list = new TierDef[13];
            for (int i = 0; i < 13; i++)
            {
                int tier = i + 1;
                float fx = VisualRadius(tier);
                list[i] = new TierDef
                {
                    FxScale = 0.85f + (tier - 1) * (0.50f / 12f),
                    DamageRadius = fx * 1.90f,
                    TerrainRadius = fx * 1.35f
                };
            }
            return list;
        }

        public static float VisualRadius(int pTier)
        {
            int t = Mathf.Clamp(pTier, 1, 13);
            float s = 0.8f + t * 0.06f;
            return s * 1.2f;
        }

        public static float VisualRadiusHeavy(int pTier)
        {
            int t = Mathf.Clamp(pTier, 1, 13);
            float s = 0.55f + t * 0.05f;
            return s * 1.9f;
        }

        public static TierDef Of(int pTier)
        {
            return Tiers[Mathf.Clamp(pTier, 1, 13) - 1];
        }
    }

    public static class GeneStats
    {
        public const float HealthPerPoint = 10f;
        public const float ArmorPerReduction = 0.5f;
        public const float LifestealPerPoint = 0.01f;
        public const float EssenceDamage = 5f;
        public const float EssenceHealth = 50f;
        public const float EssenceSpeed = 3f;
        public const float EssenceArmor = 4f;
        public const float EssenceIntelligence = 3f;
        public const float SpecialAbilityVisibleStat = 3f;
    }
}
