
using System.Reflection;
using HarmonyLib;
using Code.Data;
using Code.Combat.Fx;
using UnityEngine;

namespace Code.Combat
{
    [HarmonyPatch]
    public static class EnergyAbsorbPatch
    {
        public const float BASE_ABSORB_RATIO = 0.10f;
        public const float ABSORB_RATIO_PER_TIER = 0.05f;
        public const float MAX_ABSORB_RATIO = 0.80f;
        public const float BASE_ENERGY_COST = 1.5f;
        public const float ENERGY_COST_STEP = 0.08f;
        public const float MIN_ENERGY_COST = 0.5f;

        private static readonly FieldInfo _instanceActorField =
            AccessTools.Field(typeof(BaseSimObject), "a");

        public static bool Prepare()
        {
            return AccessTools.Method(typeof(Actor), "changeHealth", new[] { typeof(int) }) != null
                || AccessTools.Method(typeof(BaseSimObject), "changeHealth", new[] { typeof(int) }) != null;
        }

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(Actor), "changeHealth", new[] { typeof(int) })
                ?? AccessTools.Method(typeof(BaseSimObject), "changeHealth", new[] { typeof(int) });
        }

        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static void Prefix(BaseSimObject __instance, ref int pValue)
        {
            try
            {
                if (pValue >= 0) return;
                if (__instance == null || !__instance.isActor()) return;
                Actor actor = (Actor)_instanceActorField.GetValue(__instance);
                if (actor == null || !actor.isAlive()) return;
                if (!Code.Core.DSConfigManager.EnableEnergyAbsorb) return;

                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0) return;

                float energy = CultivationData.GetEnergy(actor);
                if (energy <= 0f) return;

                float damage = -pValue;
                if (damage <= 0f) return;

                float ratio = Mathf.Min(MAX_ABSORB_RATIO, BASE_ABSORB_RATIO + tier * ABSORB_RATIO_PER_TIER);
                float energyPerPoint = Mathf.Max(MIN_ENERGY_COST, BASE_ENERGY_COST - tier * ENERGY_COST_STEP);

                float wantAbsorb = damage * ratio;
                float canAbsorb = energy / energyPerPoint;
                float absorb = Mathf.Min(wantAbsorb, canAbsorb);
                if (absorb <= 0f) return;

                float cost = absorb * energyPerPoint;
                CultivationData.SetEnergy(actor, energy - cost);
                pValue += (int)absorb;

                if (!Code.Core.AnnualTickManager.IsHighSpeed)
                {
                    float sizeA = 1f + Mathf.Min(0.8f, tier * 0.05f);
                    FxInteractionHooks.Spawn(FxInteractionKind.Absorb, actor.current_position,
                        null, actor, ElementTraceFx.ColorFor(actor, Color.white), sizeA);
                }

                Code.Core.DSDebug.Verbose(string.Format("[GeneCultivation] 能量抵伤: {0}({1}阶) 耗能量{2:F0} 抵伤{3:F0}",
                    actor.getName(), tier, cost, absorb));
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] EnergyAbsorbPatch 异常: " + dsEx.Message);
            }
        }
    }
}
