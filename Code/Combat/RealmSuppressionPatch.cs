
using System.Reflection;
using HarmonyLib;
using Code.Data;
using UnityEngine;

namespace Code.Combat
{
    [HarmonyPatch]
    public static class RealmSuppressionPatch
    {
        public const float REDUCTION_PER_TIER = 0.30f;
        public const float MAX_SUPPRESSION = 1.50f;

        public static bool Prepare()
        {
            return ResolveGetHit7() != null || ResolveGetHit5() != null;
        }

        public static MethodBase TargetMethod()
        {
            return ResolveGetHit7() ?? ResolveGetHit5();
        }

        private static MethodBase ResolveGetHit7()
        {
            return AccessTools.Method(typeof(Actor), "getHit", new[]
            {
                typeof(float), typeof(bool), typeof(AttackType), typeof(BaseSimObject),
                typeof(bool), typeof(bool), typeof(bool)
            });
        }

        private static MethodBase ResolveGetHit5()
        {
            return AccessTools.Method(typeof(Actor), "getHit", new[]
            {
                typeof(float), typeof(bool), typeof(AttackType), typeof(BaseSimObject), typeof(bool)
            });
        }

        [HarmonyPrefix]
        [HarmonyPriority(Priority.Normal)]
        public static bool Prefix(Actor __instance, ref float pDamage, BaseSimObject pAttacker, ref bool pCheckDamageReduction)
        {
            try
            {
                if (__instance == null || pDamage <= 0f) return true;
                if (float.IsNaN(pDamage) || float.IsInfinity(pDamage)) return true;
                if (!Code.Core.DSConfigManager.EnableRealmSuppression) return true;

                Actor defender = __instance;
                Actor attacker = Code.Data.SimObjectAccess.GetActor(pAttacker);
                if (attacker == null) return true;

                int defTier = CultivationData.GetRealmTier(defender);
                int atkTier = CultivationData.GetRealmTier(attacker);
                if (defTier <= 0 || atkTier <= 0) return true;

                int diff = atkTier - defTier;
                if (diff > 0)
                {
                    float boost = Mathf.Min(MAX_SUPPRESSION, diff * REDUCTION_PER_TIER);
                    pDamage *= (1f + boost);
                    pCheckDamageReduction = false;
                    Code.Core.DSDebug.Verbose(string.Format("[GeneCultivation] 境界压制: {0}({1}阶) → {2}({3}阶)，高境真伤 +{4:F0}%",
                        attacker.getName(), atkTier, defender.getName(), defTier, boost * 100f));
                }
                else if (diff < 0)
                {
                    float reduction = Mathf.Min(MAX_SUPPRESSION, -diff * REDUCTION_PER_TIER);
                    pDamage = Mathf.Max(1f, pDamage * (1f - reduction));
                    Code.Core.DSDebug.Verbose(string.Format("[GeneCultivation] 境界压制: {0}({1}阶) → {2}({3}阶)，低境衰减 -{4:F0}%",
                        attacker.getName(), atkTier, defender.getName(), defTier, reduction * 100f));
                }
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] RealmSuppressionPatch 异常: " + dsEx.Message);
            }
            return true;
        }
    }
}
