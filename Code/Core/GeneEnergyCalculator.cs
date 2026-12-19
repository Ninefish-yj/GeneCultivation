
using System;
using Code.Data;
using UnityEngine;

namespace Code.Core
{
    public static class GeneEnergyCalculator
    {
        private static readonly float[] _tierMultipliers =
        {
            0f,
            1f,
            1.5f,
            2f,
            3f,
            4f,
            6f,
            8f,
            12f,
            16f,
            25f,
            35f,
            50f,
            100f
        };

        private const float DAMAGE_COEFF = 0.2f;
        private const float HEALTH_COEFF = 10.0f;
        private const float ARMOR_COEFF = 0.1f;
        private const float ATTACK_SPEED_COEFF = 0.002f;
        private const float RANGE_COEFF = 0.0001f;
        private const float SPEED_COEFF = 0.0001f;
        private const float BREAKTHROUGH_COEFF = 0.02f;
        private const float GENE_COLLAPSE_COEFF = 0.01f;
        private const float LIFE_REGEN_COEFF = 0.005f;
        private const float ELEMENT_UNLOCK_COEFF = 0.001f;

        public static float GetGeneEnergy(Actor actor)
        {
            if (actor == null || !CultivationData.IsAscended(actor)) return 0f;

            try
            {
                float cached = CultivationData.GetGeneEnergyCache(actor);
                if (cached > 0f) return cached;

                return CalculateAndCacheGeneEnergy(actor);
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("GeneEnergyCalculator", e);
                return 0f;
            }
        }

        public static float CalculateAndCacheGeneEnergy(Actor actor)
        {
            if (actor == null || !CultivationData.IsAscended(actor)) return 0f;

            try
            {
                float energy = CultivationData.GetEnergy(actor);
                int tier = CultivationData.GetRealmTier(actor);

                if (energy <= 0 || tier <= 0)
                {
                    CultivationData.SetGeneEnergyCache(actor, 0f);
                    return 0f;
                }

                float sqrtEnergy = Mathf.Sqrt(energy);
                float tierMult = GetTierMultiplier(tier);
                float elementBonus = GetElementBonus(actor);
                float eraMultiplier = GetEraMultiplier();

                float geneEnergy = sqrtEnergy * tierMult * (1f + elementBonus) * eraMultiplier;
                geneEnergy = Mathf.Max(0f, geneEnergy);

                CultivationData.SetGeneEnergyCache(actor, geneEnergy);

                return geneEnergy;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("GeneEnergyCalculator", e);
                return 0f;
            }
        }

        public static float GetTierMultiplier(int tier)
        {
            if (tier < 0 || tier >= _tierMultipliers.Length) return 0f;
            return _tierMultipliers[tier];
        }

        private static float GetElementBonus(Actor actor)
        {
            try
            {
                var elements = CultivationData.GetUnlockedElements(actor);
                if (elements == null || elements.Count == 0) return 0f;

                float totalBonus = 0f;
                foreach (var geneId in elements)
                {
                    int exprLevel = CultivationData.GetGeneExpressionLevel(actor, geneId);
                    float[] levelBonus = { 0f, 0.01f, 0.02f, 0.04f, 0.06f, 0.10f };
                    if (exprLevel >= 0 && exprLevel < levelBonus.Length)
                    {
                        totalBonus += levelBonus[exprLevel];
                    }
                }

                return Mathf.Min(1.5f, totalBonus);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEnergyCalculator", __safeEx); return 0f; }
        }

        private static float GetEraMultiplier()
        {
            try
            {
                var eraEffect = Realm.RealmJudge.GetCurrentEraEffect();
                if (eraEffect == null) return 1f;

                float avgBonus = (eraEffect.CultivationBonus + eraEffect.CombatBonus + eraEffect.LifeRegenBonus) / 3f;
                return 1f + avgBonus;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEnergyCalculator", __safeEx); return 1f; }
        }

        public static float GetDamageBonus(Actor actor)
        {
            float gene = GetGeneEnergy(actor);
            return gene * DAMAGE_COEFF;
        }

        public static float GetHealthBonus(Actor actor)
        {
            float gene = GetGeneEnergy(actor);
            return gene * HEALTH_COEFF;
        }

        public static float GetArmorBonus(Actor actor)
        {
            float gene = GetGeneEnergy(actor);
            return gene * ARMOR_COEFF;
        }

        public static float GetAttackSpeedBonus(Actor actor)
        {
            float gene = GetGeneEnergy(actor);
            return gene * ATTACK_SPEED_COEFF;
        }

        public static float GetRangeBonus(Actor actor)
        {
            float gene = GetGeneEnergy(actor);
            return gene * RANGE_COEFF;
        }

        public static float GetSpeedBonus(Actor actor)
        {
            float gene = GetGeneEnergy(actor);
            return gene * SPEED_COEFF;
        }

        public static float GetBreakthroughBonus(Actor actor)
        {
            float gene = GetGeneEnergy(actor);
            return Mathf.Min(0.20f, gene * BREAKTHROUGH_COEFF);
        }

        public static float GetGeneCollapseRate(Actor actor)
        {
            float gene = GetGeneEnergy(actor);
            return Mathf.Min(0.30f, gene * GENE_COLLAPSE_COEFF);
        }

        public static float GetLifeRegenBonus(Actor actor)
        {
            float gene = GetGeneEnergy(actor);
            return Mathf.Min(0.50f, gene * LIFE_REGEN_COEFF);
        }

        public static float GetElementUnlockBonus(Actor actor)
        {
            float gene = GetGeneEnergy(actor);
            return Mathf.Min(0.20f, gene * ELEMENT_UNLOCK_COEFF);
        }

        public static float GetEraCultivationBonus()
        {
            try
            {
                var eraEffect = Realm.RealmJudge.GetCurrentEraEffect();
                return eraEffect != null ? eraEffect.CultivationBonus : 0f;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEnergyCalculator", __safeEx); return 0f; }
        }

        public static float GetEraBreakthroughBonus()
        {
            try
            {
                var eraEffect = Realm.RealmJudge.GetCurrentEraEffect();
                return eraEffect != null ? eraEffect.BreakthroughBonus : 0f;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEnergyCalculator", __safeEx); return 0f; }
        }

        public static float GetEraCombatBonus()
        {
            try
            {
                var eraEffect = Realm.RealmJudge.GetCurrentEraEffect();
                return eraEffect != null ? eraEffect.CombatBonus : 0f;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEnergyCalculator", __safeEx); return 0f; }
        }

        public static float GetEraLifeRegenBonus()
        {
            try
            {
                var eraEffect = Realm.RealmJudge.GetCurrentEraEffect();
                return eraEffect != null ? eraEffect.LifeRegenBonus : 0f;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEnergyCalculator", __safeEx); return 0f; }
        }

        public static float GetEraElementUnlockBonus()
        {
            try
            {
                var eraEffect = Realm.RealmJudge.GetCurrentEraEffect();
                return eraEffect != null ? eraEffect.ElementUnlockBonus : 0f;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEnergyCalculator", __safeEx); return 0f; }
        }

    }

    public struct GeneEnergyInfo
    {
        public float geneEnergy;
        public float Energy;
        public float SqrtEnergy;
        public int Tier;
        public float TierMultiplier;
        public float ElementBonus;
        public float DamageBonus;
        public float HealthBonus;
        public float ArmorBonus;
        public float AttackSpeedBonus;
    }
}
