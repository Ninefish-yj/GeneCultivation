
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
        public static void ApplyRealmFeaturesForTier(Actor actor, int tier)
        {
            try
            {
                switch (tier)
                {
                    case 1:
                        ApplyBasicRegeneration(actor, 0.05f);
                        ApplyGeneResonance(actor);
                        break;

                    case 2:
                        ApplyQiRegeneration(actor, 50f);
                        ApplyBasicRegeneration(actor, 0.08f);
                        ApplyElementPerception(actor);
                        break;

                    case 3:
                        ApplyQiRegeneration(actor, 80f);
                        ApplyBasicRegeneration(actor, 0.1f);
                        ApplyBodyStrengthening(actor);
                        TryCivilizeAnimal(actor);
                        break;

                    case 4:
                        ApplyDiseaseImmunity(actor);
                        ApplyQiRegeneration(actor, 100f);
                        ApplyBasicRegeneration(actor, 0.15f);
                        ApplyGeneStability(actor);
                        Code.Realm.TranscendentSpeciesSystem.ApplyMonolithEvolution(actor);
                        break;

                    case 5:
                        ApplyQiRegeneration(actor, 150f);
                        ApplyBasicRegeneration(actor, 0.2f);
                        ApplyFineControl(actor);
                        break;

                    case 6:
                        ApplyQiRegeneration(actor, 200f);
                        ApplyBasicRegeneration(actor, 0.25f);
                        ApplyDomainPassive(actor);
                        break;

                    case 7:
                        ApplyMentalImmunity(actor);
                        ApplyQiRegeneration(actor, 250f);
                        ApplyBasicRegeneration(actor, 0.3f);
                        ApplyMaterializationPassive(actor);
                        break;

                    case 8:
                        ApplyQiRegeneration(actor, 300f);
                        ApplyBasicRegeneration(actor, 0.35f);
                        ApplyRuleSuppressionPassive(actor);
                        break;

                    case 9:
                        ApplyQiRegeneration(actor, 1000f);
                        ApplyBasicRegeneration(actor, 0.4f);
                        ApplyOriginDrainPassive(actor);
                        break;

                    case 10:
                        ApplyQiRegeneration(actor, 800f);
                        ApplyBasicRegeneration(actor, 0.5f);
                        ApplySpatialPerception(actor);
                        ApplyGeneEffectDouble(actor);
                        break;

                    case 11:
                        ApplySanctuaryPurification(actor);
                        ApplyQiRegeneration(actor, 1000f);
                        ApplyBasicRegeneration(actor, 0.6f);
                        ApplySuperBodyPassive(actor);
                        VanillaIntegration.TryCreateReligion(actor);
                        break;

                    case 12:
                        ApplyDivineImmortality(actor);
                        ApplyQiRegeneration(actor, 2000f);
                        ApplyBasicRegeneration(actor, 0.8f);
                        ApplySingularityGravity(actor);
                        break;

                    case 13:
                        ApplyTrueGodPower(actor);
                        ApplyQiRegeneration(actor, 5000f);
                        ApplyBasicRegeneration(actor, 1.0f);
                        ApplyTrueGodGlobalPassive(actor);
                        break;
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmFeatures", e); }
        }


private static void ApplyBasicRegeneration(Actor actor, float ratio)
        {
            try
            {
                float currentHp = actor.getHealth();
                float maxHp = GetMaxHealth(actor);
                if (maxHp > 0 && currentHp < maxHp)
                {
                    float healAmount = maxHp * ratio;
                    try
                    {
                        float healBonus = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(actor, Code.Realm.GeneEffectType.HealBonus, 0.5f);
                        if (healBonus > 0f) healAmount *= (1f + healBonus);
                    }
                    catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmFeatures", dsEx); }
                    float newHp = Mathf.Min(currentHp + healAmount, maxHp);
                    actor.setHealth((int)newHp);
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplyQiRegeneration(Actor actor, float amount)
        {
            try
            {
                float currentQi = CultivationData.GetEnergy(actor);
                float maxQi = RealmJudge.GetQiThreshold(CultivationData.GetRealmTier(actor) + 1);
                if (maxQi <= 0) maxQi = currentQi + amount;
                float newQi = Mathf.Min(currentQi + amount, maxQi);
                CultivationData.SetEnergy(actor, newQi);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplyDiseaseImmunity(Actor actor)
        {
            try
            {
                if (!actor.hasTrait("immune"))
                {
                    actor.addTrait("immune", false);
                }
                if (actor.hasStatus("diseased"))
                {
                    actor.finishStatusEffect("diseased");
                }
                if (actor.hasStatus("plague"))
                {
                    actor.finishStatusEffect("plague");
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplyMentalImmunity(Actor actor)
        {
            try
            {
                if (actor.hasStatus("fear"))
                {
                    actor.finishStatusEffect("fear");
                }
                if (actor.hasStatus("confused"))
                {
                    actor.finishStatusEffect("confused");
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplySanctuaryPurification(Actor actor)
        {
            try
            {
                float currentTurb = CultivationData.GetTurbulence(actor);
                if (currentTurb > 0f)
                {
                    float newTurb = Mathf.Max(0f, currentTurb - 5f);
                    CultivationData.SetTurbulence(actor, newTurb);

                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplyDivineImmortality(Actor actor)
        {
            try
            {
                if (!actor.hasTrait("immortal"))
                {
                    actor.addTrait("immortal", false);
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

        private static void ApplyTrueGodPower(Actor actor)
        {
            try
            {
                CultivationData.SetTurbulence(actor, 0f);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }


        private static void ApplyGeneResonance(Actor actor)
        {
            try
            {
                int resonanceCd = CultivationData.GetCooldown(actor, "gene_resonance");
                if (resonanceCd > 0)
                {
                    float currentQi = CultivationData.GetEnergy(actor);
                    float bonus = currentQi * 0.2f;
                    if (bonus > 1f)
                    {
                        CultivationData.SetEnergy(actor, currentQi + bonus);
                    }
                    CultivationData.DecrementCooldown(actor, "gene_resonance");
                    return;
                }
                if (UnityEngine.Random.value <= 0.10f)
                {
                    CultivationData.SetCooldown(actor, "gene_resonance", 1);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 触发基因共鸣！能量上限临时+20%（持续1年）");
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmFeatures", __safeEx); }
        }

    }
}
