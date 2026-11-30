
using System;
using System.Reflection;
using Code.Data;
using Code.Realm;
using HarmonyLib;
using UnityEngine;

namespace Code.Core
{
    [HarmonyPatch(typeof(Actor), "updateStats")]
    public static class GeneEnergyAttributeApplier
    {
        public const float MAX_ATTACK_SPEED = 40f;

        private static readonly string[] STAT_BOOST_KEYS = new string[]
        {
            "health", "damage", "speed", "mana", "stamina", "intelligence", "armor", "warfare"
        };

        private static FieldInfo _statsField;
        private static bool _fieldsInitialized;

        [HarmonyPrefix]
        public static void Prefix(Actor __instance, ref bool __state)
        {
            __state = __instance != null && __instance.isStatsDirty();
        }

        [HarmonyPostfix]
        public static void Postfix(Actor __instance, bool __state)
        {
            if (__instance == null) return;
            if (!__state) return;
            try { ApplyAttributes(__instance); }
            catch (System.Exception dsEx) { DSDebug.Verbose("[基因能量属性加成器] updateStats 后应用失败: " + dsEx.Message); }
        }

        private static void EnsureStatsField()
        {
            if (_fieldsInitialized) return;
            try
            {
                _statsField = typeof(BaseSimObject).GetField("stats",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                _fieldsInitialized = true;
                DSDebug.Verbose("[基因能量属性加成器] stats 字段初始化完成: " + (_statsField != null));
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[基因能量属性加成器] stats 字段初始化失败: " + e.Message);
                _fieldsInitialized = true;
            }
        }

        public static void ApplyAttributes(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            if (!CultivationData.IsAscended(actor)) return;

            try
            {
                EnsureStatsField();
                if (_statsField == null) return;
                BaseStats stats = (BaseStats)_statsField.GetValue(actor);
                if (stats == null) return;

                float attackSpeedBonus = GeneEnergyCalculator.GetAttackSpeedBonus(actor);
                if (attackSpeedBonus > 0f)
                {
                    float newAttackSpeed = stats["attack_speed"] * (1f + Mathf.Min(0.5f, attackSpeedBonus * 0.1f));
                    if (newAttackSpeed > MAX_ATTACK_SPEED) newAttackSpeed = MAX_ATTACK_SPEED;
                    stats["attack_speed"] = newAttackSpeed;
                }
                float rangeBonus = GeneEnergyCalculator.GetRangeBonus(actor);
                if (rangeBonus > 0f)
                {
                    stats["range"] = stats["range"] * (1f + Mathf.Min(0.3f, rangeBonus * 0.05f));
                }

                float speedBonus = GeneEnergyCalculator.GetSpeedBonus(actor);
                if (speedBonus > 0f)
                {
                    stats["speed"] = stats["speed"] * (1f + Mathf.Min(0.3f, speedBonus * 0.05f));
                }

                if (actor.hasTrait("ds_species_transcendent"))
                {
                    try
                    {
                        ActorData data = ActorDataAccessor.GetData(actor);
                        if (data != null && data.custom_data_float != null)
                        {
                            foreach (string bk in STAT_BOOST_KEYS)
                            {
                                if (data.custom_data_float.TryGetValue("ds_boost_" + bk, out float bv) && bv > 0f)
                                {
                                    stats[bk] += bv;
                                }
                            }
                        }
                    }
                    catch (System.Exception dsEx) { DSDebug.Verbose("[基因能量属性加成器] 协调效应应用失败: " + dsEx.Message); }
                }

                try
                {
                    ActorData data = ActorDataAccessor.GetData(actor);
                    if (data != null && data.custom_data_float != null)
                    {
                        float allBonus = 0f;
                        data.custom_data_float.TryGetValue("ds_link_all", out allBonus);

                        string[] linkKeys = { "damage", "health", "speed", "armor", "mana" };
                        foreach (string lk in linkKeys)
                        {
                            float linkBonus = 0f;
                            data.custom_data_float.TryGetValue("ds_link_" + lk, out linkBonus);
                            float total = linkBonus + allBonus;
                            if (total > 0f)
                            {
                                stats[lk] = stats[lk] * (1f + total);
                            }
                        }
                    }
                }
                catch (System.Exception dsEx) { DSDebug.Verbose("[基因能量属性加成器] 超能共鸣应用失败: " + dsEx.Message); }

                try
                {
                    float geneAtk = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.AttackBonus);
                    if (geneAtk > 0f) stats["damage"] = stats["damage"] * (1f + geneAtk);
                    float geneDef = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.DefenseBonus);
                    if (geneDef > 0f) stats["armor"] = stats["armor"] * (1f + geneDef);
                    float geneSpd = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.SpeedBonus);
                    if (geneSpd > 0f) stats["speed"] = stats["speed"] * (1f + geneSpd);
                    float geneHp = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.HealthBonus);
                    if (geneHp > 0f) stats["health"] = stats["health"] * (1f + geneHp);
                    float geneEn = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.EnergyMaxBonus);
                    if (geneEn > 0f) stats["mana"] = stats["mana"] * (1f + geneEn);
                }
                catch (System.Exception dsEx) { DSDebug.Verbose("[基因能量属性加成器] 基因个体效果应用失败: " + dsEx.Message); }

                try
                {
                    float fireRate = GetHighestGeneLevelRate(actor, "gene_ess_fire");
                    float waterRate = GetHighestGeneLevelRate(actor, "gene_ess_water");
                    float earthRate = GetHighestGeneLevelRate(actor, "gene_ess_earth");
                    float windRate = GetHighestGeneLevelRate(actor, "gene_ess_wind");

                    float baseHp = stats["health"];
                    float baseMana = stats["mana"];
                    float baseArmor = stats["armor"];
                    float baseDamage = stats["damage"];

                    if (fireRate > 0f)
                        stats["health"] += baseDamage * fireRate;

                    if (waterRate > 0f)
                        stats["mana"] += baseHp * waterRate;

                    if (earthRate > 0f)
                        stats["armor"] += baseMana * earthRate;

                    if (windRate > 0f)
                        stats["damage"] += baseArmor * windRate;
                }
                catch (System.Exception dsEx) { DSDebug.Verbose("[基因能量属性加成器] 基因联动互转失败: " + dsEx.Message); }
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[基因能量属性加成器] 应用属性加成失败: " + e.Message);
            }
        }

        private static float GetHighestGeneLevelRate(Actor actor, string baseGeneId)
        {
            if (actor.hasTrait(baseGeneId + "_4")) return 0.25f;
            if (actor.hasTrait(baseGeneId + "_3")) return 0.16f;
            if (actor.hasTrait(baseGeneId + "_2")) return 0.10f;
            if (actor.hasTrait(baseGeneId + "_1")) return 0.05f;
            return 0f;
        }
    }
}
