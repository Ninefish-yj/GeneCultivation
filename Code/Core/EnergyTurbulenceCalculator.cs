
using System;
using System.Collections.Generic;
using Code.Data;
using Code.Realm;
using Code.Sect;
using UnityEngine;
using Code.Traits;

namespace Code.Core
{
    public static class CultivationConfig
    {
        public static float CultivationRateMultiplier {
            get => GeneCultivationConfig.CultivationRateMultiplier;
            set => GeneCultivationConfig.CultivationRateMultiplier = value;
        }
        public static float TurbulenceDecayRate {
            get => GeneCultivationConfig.TurbulenceDecayRate;
            set => GeneCultivationConfig.TurbulenceDecayRate = value;
        }
        public static float DomainUpkeepMultiplier = 1.0f;
        public static float MortalAwakenChance {
            get => GeneCultivationConfig.MortalAwakenChance;
            set => GeneCultivationConfig.MortalAwakenChance = value;
        }
        public static float EnlightenmentGainBase = 50f;
        public static float HighTurbulenceThreshold = 80f;
        public const float BreakthroughTurbulenceLimit = 70f;
    }

    public static class EnergyTurbulenceCalculator
    {
        private static readonly float[] _baseCultivationSpeed =
        {
            0f, 3f, 17f, 83f, 400f, 2000f, 10000f, 50000f,
            230000f, 1000000f, 4000000f, 15000000f,
            50000000f, 166000000f
        };


        public static void SettleAnnualQi(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            int tier = CultivationData.GetRealmTier(actor);
            if (tier <= 0) return;

            float gain = _baseCultivationSpeed[tier] * CultivationConfig.CultivationRateMultiplier;
            {
                gain *= 1.2f;
            }
            if (Code.Core.AnnualTickManager.IsHighSpeed) gain *= 10f;

            gain *= VanillaInteractionManager.GetCultivationSpeedMultiplier(actor);

            if (CultivationData.IsEnlightenmentActive(actor))
            {
                gain *= 2.0f;
            }

            bool isIntelligent = AnnualTickManager.IsHumanoidCivilized(actor);
            if (!isIntelligent)
            {
                gain *= 0.25f;
            }

            float tileBonus = 1f + UnityEngine.Random.Range(-0.2f, 0.3f);
            gain *= tileBonus;

            int medCd = CultivationData.GetCooldown(actor, "meditation");
            if (medCd > 0)
            {
                gain *= 1.3f;
                CultivationData.DecrementCooldown(actor, "meditation");
            }

            float[] earlyTierBonus = { 1.0f, 5.0f, 4.0f, 3.0f, 2.5f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f };
            if (tier >= 1 && tier <= 13)
            {
                gain *= earlyTierBonus[tier];
            }

            if (tier >= 9) gain *= 1.2f;

            float realmCult = Realm.RealmFeatures.GetRealmCultivationEfficiency(tier);
            if (realmCult > 1f)
            {
                gain *= realmCult;
            }

            if (CultivationData.GetCooldown(actor, "ds_disciple") > 0)
            {
                gain *= 1.5f;
            }


            float sectBoost = GetSectCultivationBoost(actor);
            if (sectBoost > 0f)
            {
                gain *= (1f + sectBoost);
            }

            try
            {
                var eraEffect = Realm.RealmJudge.GetCurrentEraEffect();
                if (eraEffect != null)
                {
                    if (eraEffect.EnergyGainBonus > 0f)
                    {
                        gain *= (1f + eraEffect.EnergyGainBonus);
                    }
                    if (eraEffect.CultivationBonus > 0f)
                    {
                        gain *= (1f + eraEffect.CultivationBonus);
                    }
                }
            } catch (System.Exception dsEx) { Code.Core.Safe.Report("EnergyTurbulenceCalc", dsEx); }

            try
            {
                float geneCult = Code.Realm.GeneEffectAggregator.GetIndividualEffectSum(actor, Code.Realm.GeneEffectType.CultivationBonus, 0.5f);
                if (geneCult > 0f) gain *= (1f + geneCult);
                float geneEnRec = Code.Realm.GeneEffectAggregator.GetIndividualEffectSum(actor, Code.Realm.GeneEffectType.EnergyRegenBonus, 0.5f);
                if (geneEnRec > 0f) gain *= (1f + geneEnRec);
            } catch (System.Exception dsEx) { Code.Core.Safe.Report("EnergyTurbulenceCalc", dsEx); }

            try
            {
                var actorData = Code.Data.ActorDataAccessor.GetData(actor);
                if (actorData != null && actorData.custom_data_float != null &&
                    actorData.custom_data_float.TryGetValue("ds_link_cultivation", out float linkCult) && linkCult > 0f)
                {
                    gain *= (1f + linkCult);
                }
            } catch (System.Exception dsEx) { Code.Core.Safe.Report("EnergyTurbulenceCalc", dsEx); }

            try
            {
                int comboCount = CultivationData.GetGeneLinkageCount(actor);
                if (comboCount > 0)
                {
                    float comboBonus = Mathf.Min(0.5f, comboCount * 0.02f);
                    if (comboBonus > 0f) gain *= (1f + comboBonus);
                }
            } catch (System.Exception dsEx) { Code.Core.Safe.Report("EnergyTurbulenceCalc", dsEx); }

            // 维度空间总倍率接入年度修炼结算：按单位当前所属空间取 基础倍率 × (1 + 0.2×(等级-1))，能量不稳时腰斩。
            // 空间之主用自己开辟的空间，居民用寄居的空间；这是升级与调倍率真正兑现的数值出口。
            if (CultivationData.IsInDimensionSpace(actor))
            {
                float dimMult = Code.Dimension.DimensionRealmManager.GetEffectiveCultivationMultiplier(actor);
                if (dimMult > 0f && dimMult != 1f) gain *= dimMult;
            }

            float cost = 0f;

            if (CultivationData.IsDomainActive(actor) && tier >= 6)
            {
                cost += _baseCultivationSpeed[tier] * 0.1f * CultivationConfig.DomainUpkeepMultiplier;
            }

            if (CultivationData.IsSanctuaryActive(actor) && tier >= 11)
            {
                cost += _baseCultivationSpeed[tier] * 0.15f * CultivationConfig.DomainUpkeepMultiplier;
            }

            if (CultivationData.IsInDivineRealm(actor) && tier >= 12)
            {
                gain *= 0.5f;
                cost *= 0.3f;
            }

            float newQi = Mathf.Max(0f, CultivationData.GetEnergy(actor) + gain - cost);

            if (tier < 12)
            {
                float qiCap = RealmJudge.GetQiThreshold(tier) * 10f;
                newQi = Mathf.Min(newQi, qiCap);
            }

            CultivationData.SetEnergy(actor, newQi);

            Code.Core.Safe.Run("EnergyTurbulenceCalc", () => { CultivationData.AddTotalEnergyGained(actor, gain); });
        }

        public static float GetSectCultivationBoost(Actor actor)
        {
            float boost = 0f;
            try
            {
                if (actor.hasTrait(Code.Traits.TraitManager.SECT_LEADER)) boost += 0.10f;
                else if (actor.hasTrait(Code.Traits.TraitManager.SECT_DEPUTY)) boost += 0.08f;
                else if (actor.hasTrait(Code.Traits.TraitManager.SECT_ELDER)) boost += 0.06f;
                else if (actor.hasTrait(Code.Traits.TraitManager.SECT_CADRE)) boost += 0.05f;
                else if (actor.hasTrait(Code.Traits.TraitManager.SECT_ELITE)) boost += 0.04f;
                else if (actor.hasTrait(Code.Traits.TraitManager.SECT_MEMBER)) boost += 0.03f;
                else if (actor.hasTrait(Code.Traits.TraitManager.SECT_PROBATION)) boost += 0.02f;

                if (actor.hasTrait(Code.Traits.TraitManager.SECT_FOUNDER)) boost += 0.08f;
                if (actor.hasTrait(Code.Traits.TraitManager.SECT_HERITAGE)) boost += 0.05f;
                if (actor.hasTrait(Code.Traits.TraitManager.SECT_GUARDIAN)) boost += 0.03f;
                if (actor.hasTrait(Code.Traits.TraitManager.SECT_GUEST)) boost += 0.03f;

                // 组织等级给全员叠加的超能能量获取加成
                var sect = SectManager.GetSect(CultivationData.GetSectId(actor));
                if (sect != null)
                {
                    int orgLevel = SectManager.GetSectLevel(sect);
                    Actor orgLeader = SectManager.FindActor(sect.MasterId);
                    if (orgLeader != null)
                        boost += SectOrgBonusRules.GetEnergyBonus(SectOrgService.GetState(sect), orgLevel, CultivationData.GetSectRank(actor));
                    else
                        boost += SectLevel.GetEnergyBonus(orgLevel);
                }
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("EnergyTurbulenceCalc", ex); }
            return boost;
        }


        public static void SettleAnnualTurbulence(Actor actor, float externalTurbulenceGain)
        {
            if (actor == null || !actor.isAlive()) return;
            int tier = CultivationData.GetRealmTier(actor);
            if (tier <= 0) return;

            float gain = externalTurbulenceGain;
            {
                gain *= 1.5f;
            }


            if (tier >= 5 && tier < 11)
            {
                gain *= 0.5f;
            }

            if (tier >= 12)
            {
                gain = 0f;
            }

            try
            {
                float geneStab = Code.Realm.GeneEffectAggregator.GetIndividualEffectSum(actor, Code.Realm.GeneEffectType.CorruptionReduction, 30f);
                if (geneStab > 0f) gain = Mathf.Max(0f, gain - geneStab);
            } catch (System.Exception dsEx) { Code.Core.Safe.Report("EnergyTurbulenceCalc", dsEx); }

            float decay = CultivationConfig.TurbulenceDecayRate;

            if (tier >= 11 && tier < 12)
            {
                decay += 8f;
            }

            if (CultivationData.IsInDivineRealm(actor))
            {
                decay += 15f;
            }

            float current = CultivationData.GetTurbulence(actor);
            CultivationData.SetTurbulence(actor, current + gain - decay);
        }


        public static void ApplyTurbulencePenalties(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;

            float turb = CultivationData.GetTurbulence(actor);

            if (turb > CultivationConfig.HighTurbulenceThreshold)
            {
                if (UnityEngine.Random.value < 0.3f)
                {
                    try
                    {
                        Code.Core.DSStatusManager.SafeAddStatusEffect(actor, Code.Core.DSStatusManager.STATUS_WEAKENED, 365f, true);
                    }
                    catch (System.Exception dsEx) { Code.Core.Safe.Report("EnergyTurbulenceCalc", dsEx); }
                }
            }

            if (turb >= 100f)
            {
                if (UnityEngine.Random.value < 0.5f)
                {
                    DSStatusManager.AddOutOfControl(actor);
                }
            }
        }


        public static void SettleEnlightenment(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            int tier = CultivationData.GetRealmTier(actor);
            if (tier <= 0) return;

            float currentExp = CultivationData.GetEnlightenmentExp(actor);

            float growthChance = GetEnlightenmentGrowthChance(currentExp);
            if (UnityEngine.Random.value > growthChance) return;

            float gain = CultivationConfig.EnlightenmentGainBase * tier * tier / Mathf.Max(0.5f, Code.Core.GeneCultivationConfig.DifficultyScale);
            float newExp = currentExp + gain;
            CultivationData.SetEnlightenmentExp(actor, newExp);

            if (!CultivationData.IsEnlightenmentActive(actor))
            {
                float[] thresholds = { 1000f, 5000f, 10000f, 20000f };
                foreach (float t in thresholds)
                {
                    if (currentExp < t && newExp >= t)
                    {
                        Code.Core.DSStatusManager.AddDeepAwakening(actor);
                        break;
                    }
                }
            }
        }

        public static float GetEnlightenmentGrowthChance(float currentExp)
        {
            if (currentExp < 1000f) return 1.0f;
            if (currentExp < 5000f) return 0.8f;
            if (currentExp < 10000f) return 0.6f;
            if (currentExp < 20000f) return 0.4f;
            return 0.35f;
        }


        public static void AddExternalTurbulence(Actor actor, float amount)
        {
            if (actor == null || amount <= 0 || !actor.isAlive()) return;
            int current = CultivationData.GetCooldown(actor, "annual_turb_gain");
            CultivationData.SetCooldown(actor, "annual_turb_gain", current + (int)amount);
        }

        public static float ConsumeAnnualTurbulenceGain(Actor actor)
        {
            if (actor == null) return 0f;
            int gain = CultivationData.GetCooldown(actor, "annual_turb_gain");
            CultivationData.SetCooldown(actor, "annual_turb_gain", 0);
            return gain;
        }
    }
}







