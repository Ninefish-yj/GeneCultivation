
using System;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;

namespace Code.Realm
{
    public static partial class RealmFeatures
    {
        private static void ApplyElementPerception(Actor actor)
        {
            try
            {
                if (!TryEnterNearbyScan(ref _lastPerceptionScan, 2f)) return;
                int nearbyCount = CountNearbyCultivators(actor, 10f);
                if (nearbyCount > 0)
                {
                    float bonus = Mathf.Min(0.30f, nearbyCount * 0.05f);
                    float currentQi = CultivationData.GetEnergy(actor);
                    float extra = currentQi * bonus;
                    if (extra > 1f)
                    {
                        CultivationData.SetEnergy(actor, currentQi + extra);
                    }
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 基因感知：附近{nearbyCount}个超能者，能量恢复+{bonus * 100:F0}%");
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplyBodyStrengthening(Actor actor)
        {
            try
            {
                if (!actor.hasTrait("strong"))
                {
                    actor.addTrait("strong", false);
                }
                if (!actor.hasTrait("fast"))
                {
                    actor.addTrait("fast", false);
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }


        private static void ApplyGeneStability(Actor actor)
        {
            try
            {
                float turb = CultivationData.GetTurbulence(actor);
                if (turb > 80f)
                {
                    CultivationData.SetTurbulence(actor, 80f);
                }
                if (!actor.hasTrait("long_living"))
                {
                    Code.Core.Safe.Run("RealmFeatures", () => { actor.addTrait("long_living", false); });
                }
                CultivationData.SetCooldown(actor, "gene_stable", 1);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplyFineControl(Actor actor)
        {
            try
            {
                CultivationData.SetCooldown(actor, "fine_control", 1);
                GeneLinkageSystem.CheckAllLinkages(actor);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplyDomainPassive(Actor actor)
        {
            try
            {
                CultivationData.SetCooldown(actor, "domain_ready", 1);
                if (!actor.hasTrait("strong"))
                {
                    actor.addTrait("strong", false);
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }


        private static void ApplyMaterializationPassive(Actor actor)
        {
            try
            {
                CultivationData.SetCooldown(actor, "energy_blade_ready", 1);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplyRuleSuppressionPassive(Actor actor)
        {
            try
            {
                CultivationData.SetCooldown(actor, "rule_suppression", 1);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplyOriginDrainPassive(Actor actor)
        {
            try
            {
                if (!TryEnterNearbyScan(ref _lastOriginDrainScan, 2f)) return;
                if (!WorldSafe.TryGetAliveUnits(out var units)) return;

                float totalDrained = 0f;
                int sameTierCount = 0;
                int actorTier = CultivationData.GetRealmTier(actor);

                foreach (var unit in units)
                {
                    if (unit == null || !unit.isAlive() || unit == actor) continue;
                    float dist = Vector2.Distance(actor.current_position, unit.current_position);
                    if (dist > 10f) continue;

                    int unitTier = CultivationData.GetRealmTier(unit);

                    if (unitTier > 0 && unitTier < actorTier)
                    {
                        float enemyEnergy = CultivationData.GetEnergy(unit);
                        float drain = enemyEnergy * 0.05f;
                        if (drain > 1f)
                        {
                            CultivationData.SetEnergy(unit, enemyEnergy - drain);
                            totalDrained += drain;
                        }
                    }

                    if (unitTier >= actorTier)
                    {
                        sameTierCount++;
                    }
                }

                if (totalDrained > 0f)
                {
                    float currentQi = CultivationData.GetEnergy(actor);
                    CultivationData.SetEnergy(actor, currentQi + totalDrained);
                }

                if (sameTierCount > 0)
                {
                    float resonanceBonus = Mathf.Min(1.0f, sameTierCount * 0.5f);
                    float currentQi2 = CultivationData.GetEnergy(actor);
                    float bonus = currentQi2 * resonanceBonus * 0.1f;
                    if (bonus > 1f)
                    {
                        CultivationData.SetEnergy(actor, currentQi2 + bonus);
                    }
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }


        private static void ApplySpatialPerception(Actor actor)
        {
            try
            {
                if (!actor.hasTrait("evasive"))
                {
                    Code.Core.Safe.Run("RealmFeatures", () => { actor.addTrait("evasive", false); });
                }
                CultivationData.SetCooldown(actor, "spatial_awareness", 1);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplySuperBodyPassive(Actor actor)
        {
            try
            {
                string[] negativeStatuses = { "weak", "slow", "fear", "confused", "diseased", "plague", "weakened", "poisoned" };
                foreach (string status in negativeStatuses)
                {
                    try
                    {
                        if (Code.Core.StatusHelper.HasStatus(actor, status))
                        {
                            actor.finishStatusEffect(status);
                        }
                    }
                    catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmFeatures", dsEx); }
                }
                string[] negativeTraits = { "weak", "slow", "coward", "stupid", "dumb", "ugly", "sickly", "lazy", "clumsy" };
                foreach (string trait in negativeTraits)
                {
                    try
                    {
                        if (actor.hasTrait(trait))
                        {
                            actor.removeTrait(trait);
                        }
                    }
                    catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmFeatures", dsEx); }
                }
                if (!actor.hasTrait("strong")) actor.addTrait("strong", false);
                if (!actor.hasTrait("fast")) actor.addTrait("fast", false);
                if (!actor.hasTrait("genius")) Code.Core.Safe.Run("RealmFeatures", () => { actor.addTrait("genius", false); });
                if (!actor.hasTrait("blessed")) actor.addTrait("blessed", false);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplySingularityGravity(Actor actor)
        {
            try
            {
                if (!TryEnterNearbyScan(ref _lastSingularityScan, 3f)) return;

                if (WorldSafe.TryGetAliveUnits(out var units))
                {
                    foreach (var unit in units)
                    {
                        if (unit == null || !unit.isAlive() || unit == actor) continue;
                        if (!Code.Combat.AI.CombatBrain.IsEnemy(actor, unit)) continue;
                        float dist = Vector2.Distance(actor.current_position, unit.current_position);
                        if (dist > 15f) continue;

                        int unitTier = CultivationData.GetRealmTier(unit);
                        if (unitTier < 12)
                        {
                            if (!unit.hasTrait("slow"))
                            {
                                Code.Core.Safe.Run("RealmFeatures", () => { unit.addTrait("slow", false); });
                            }
                            float gravityDamage = 50f * (1f - dist / 15f);
                            if (gravityDamage > 5f)
                            {
                                unit.getHit(gravityDamage, false, AttackType.Other, actor, false, false, true);
                            }
                        }
                    }
                }

                CultivationData.SetCooldown(actor, "personal_dimension", 1);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }


        private static void ApplyTrueGodGlobalPassive(Actor actor)
        {
            try
            {
                CultivationData.SetCooldown(actor, "true_god_present", 1);
                if (!actor.hasTrait("immortal")) actor.addTrait("immortal", false);
                if (!actor.hasTrait("strong")) actor.addTrait("strong", false);
                if (!actor.hasTrait("blessed")) actor.addTrait("blessed", false);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }


    }
}
