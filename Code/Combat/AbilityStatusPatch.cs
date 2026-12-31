
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm;

namespace Code.Combat
{
    [HarmonyPatch(typeof(Actor), nameof(Actor.getHit))]
    public static class AbilityStatusPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static void GetHit_Prefix(
            Actor __instance,
            ref float pDamage,
            bool pFlash,
            AttackType pAttackType,
            BaseSimObject pAttacker,
            bool pSkipIfShake,
            bool pMetallicWeapon,
            ref bool pCheckDamageReduction)
        {
            if (pDamage <= 0f)
            {
                DiagGetHit(__instance, pAttacker, pDamage, "入口伤害<=0");
                return;
            }
            if (float.IsNaN(pDamage) || float.IsInfinity(pDamage))
            {
                DiagGetHit(__instance, pAttacker, pDamage, "NaN/Inf 已置零");
                pDamage = 0f; return;
            }
            try
            {
                if (__instance == null)
                    return;

                var actorData = ActorDataAccessor.GetData(__instance);
                if (actorData == null)
                    return;

                float damage = pDamage;
                Actor from = Code.Data.SimObjectAccess.GetActor(pAttacker);
                bool cosmetic = !Code.Core.AnnualTickManager.IsHighSpeed;

                if (from != null && from == __instance)
                {
                    Code.Core.DSDebug.Verbose($"[自伤拦截] {__instance.getName()} 被自己的效果命中，已置零");
                    DiagGetHit(__instance, pAttacker, damage, "自伤拦截置零");
                    pDamage = 0f;
                    return;
                }

                if (pAttacker == null && Code.Realm.HighTierFlight.ImmuneToEnvironment(__instance))
                {
                    DiagGetHit(__instance, pAttacker, damage, "高阶环境伤害免疫置零");
                    pDamage = 0f;
                    return;
                }

                if (from != null) StatusResistPatch.RecordAttacker(__instance, from);

                if (cosmetic && from != null && __instance != null &&
                    (CultivationData.IsAscended(from) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(from)) &&
                    (CultivationData.IsAscended(__instance) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(__instance)))
                {
                    try { Code.Realm.AbilityCodex.AbilitySystemManager.NotifyHit(from, __instance); }
                    catch (System.Exception dsNx) { Code.Core.Safe.Report("AbilityStatusPatch", dsNx); }
                }

                if (from != null && damage > 0f)
                {
                    try
                    {
                        float mul = Code.Combat.AI.CombatRead.TryBlock(__instance, from, damage,
                            __instance.getMaxHealth());
                        damage = DamageChain.ApplyBlockMul(damage, mul);
                    }
                    catch (System.Exception dsExR) { Code.Core.Safe.Report("AbilityStatusPatch", dsExR); }
                }

                if (__instance != null && CultivationData.IsAscended(__instance))
                {
                    Code.Core.Safe.Run("AbilityStatusPatch", () => { GeneMutationSystem.CombatMutationCheck(__instance); });
                }

                if (from != null && __instance != null && CultivationData.IsAscended(from) && CultivationData.IsAscended(__instance))
                {
                    int attackerTier = CultivationData.GetRealmTier(from);
                    int defenderTier = CultivationData.GetRealmTier(__instance);
                    var realmScale = DamageChain.ApplyRealmSuppression(
                        damage, attackerTier, defenderTier, true, __instance.getMaxHealth(),
                        Code.Core.DSConfigManager.EnableRealmSuppression);
                    damage = realmScale.Damage;
                    if (realmScale.PiercingDamageReduction) pCheckDamageReduction = false;
                }

                float eraCombat = GeneEnergyCalculator.GetEraCombatBonus();
                if (eraCombat > 0f) damage *= (1f + eraCombat);

                if (from != null && CultivationData.IsAscended(from))
                {
                    damage *= RealmFeatures.GetRealmCombatMultiplier(CultivationData.GetRealmTier(from));
                    float geDamage = GeneEnergyCalculator.GetDamageBonus(from);
                    if (geDamage > 0f) damage *= (1f + geDamage / 30f);
                    float linkageDamage = GeneLinkageSystem.GetTotalDamageBonus(from);
                    if (linkageDamage > 0f) damage *= (1f + linkageDamage);
                    float elemSynergy = Code.Realm.Genome.GeneElementSynergy.GetDamageBonus(from);
                    if (elemSynergy > 0f) damage *= (1f + elemSynergy);

                    try
                    {
                        float critChance = Code.Realm.GeneEffectAggregator.GetIndividualEffectSum(from, Code.Realm.GeneEffectType.CriticalChance, 0.5f);
                        if (critChance > 0f && UnityEngine.Random.value < critChance)
                        {
                            damage *= 2f;
                        }
                    }
                    catch (System.Exception dsEx) { Code.Core.Safe.Report("AbilityStatusPatch", dsEx); }

                    try
                    {
                        int specialGenes = Code.Realm.GeneEffectAggregator.CountGenesOfType(from, Code.Realm.GeneEffectType.SpecialAbility);
                        var fromData2 = ActorDataAccessor.GetData(from);
                        if (fromData2 != null && fromData2.custom_data_float != null &&
                            fromData2.custom_data_float.TryGetValue("ds_link_special", out float linkSpecial) && linkSpecial > 0f)
                        {
                            specialGenes += 1;
                        }
                        var fromHpData = ActorDataAccessor.GetData(from);
                        {
                            float berserk = Mathf.Min(0.5f, specialGenes * 0.10f);
                            damage *= (1f + berserk);
                        }
                    }
                    catch (System.Exception dsEx) { Code.Core.Safe.Report("AbilityStatusPatch", dsEx); }

                }

                if (__instance != null && CultivationData.IsAscended(__instance))
                {
                    damage /= RealmFeatures.GetRealmDefenseMultiplier(CultivationData.GetRealmTier(__instance));
                    float geArmor = GeneEnergyCalculator.GetArmorBonus(__instance);
                    if (geArmor > 0f) damage *= Mathf.Max(0.05f, 1f - geArmor / 100f);
                    float linkageArmor = GeneLinkageSystem.GetTotalDefenseBonus(__instance);
                    if (linkageArmor > 0f) damage *= Mathf.Max(0.1f, 1f - linkageArmor);
                    try
                    {
                        float geneDmgRed = Code.Realm.GeneEffectAggregator.GetIndividualEffectSum(__instance, Code.Realm.GeneEffectType.DamageReduction, 0.5f);
                        if (geneDmgRed > 0f) damage *= Mathf.Max(0.05f, 1f - geneDmgRed);
                    }
                    catch (System.Exception dsEx) { Code.Core.Safe.Report("AbilityStatusPatch", dsEx); }

                }

                if (from != null && CultivationData.IsAscended(from))
                {
                    float geneLifesteal = 0f;
                    try { geneLifesteal = Code.Realm.GeneEffectAggregator.GetIndividualEffectSum(from, Code.Realm.GeneEffectType.Lifesteal, 0.5f); }
                    catch (System.Exception dsEx) { Code.Core.Safe.Report("AbilityStatusPatch", dsEx); }
                    if (geneLifesteal > 0f)
                    {
                        float healAmount = damage * geneLifesteal;
                        if (healAmount > 1f)
                        {
                            try
                            {
                                var fromData = ActorDataAccessor.GetData(from);
                                if (fromData != null)
                                {
                                    float curHp = from.getHealth();
                                    float maxHp = from.getMaxHealth();
                                    float newHp = Mathf.Min(maxHp, curHp + healAmount);
                                    fromData.health = (int)newHp;
                                }
                            }
                            catch (System.Exception dsEx) { Code.Core.Safe.Report("AbilityStatusPatch", dsEx); }
                        }
                    }
                }

                if (from != null && VirtualWeaponSystem.HasVirtualEnergyWeapon(from))
                {
                    float virtualDamage = VirtualWeaponSystem.GetVirtualWeaponDamage(from);
                    if (virtualDamage > 0f)
                    {
                        virtualDamage *= (1f + GeneEffectAggregator.GetSkillDamageBonus(from));
                        if (CultivationData.IsAscended(from))
                        {
                            float geDamage = GeneEnergyCalculator.GetDamageBonus(from);
                            if (geDamage > 0f) virtualDamage *= (1f + geDamage / 30f);
                        }
                        damage *= (1f + VirtualWeaponSystem.GetVirtualWeaponArmorPenetration(from) * 0.5f);
                        damage += virtualDamage;
                    }
                }

                if (from != null)
                {
                    float offhandBonus = Code.Combat.OffhandWeaponSystem.GetOffhandBonusDamage(from);
                    if (offhandBonus > 0f)
                    {
                        damage += offhandBonus;
                    }
                }

                if (from != null && __instance != null && __instance.isAlive())
                {
                    bool isLockAttacker = Code.Combat.VirtualWeaponSystem.HasVirtualEnergyWeapon(from)
                        || CultivationData.IsAscended(from);
                    if (isLockAttacker && !__instance.hasStatus("stunned"))
                    {
                        Code.Core.Safe.Run("AbilityStatusPatch", () => { Code.Core.DSStatusManager.SafeAddStatusEffect(__instance, "stunned", 0.3f, false); });
                    }
                }

                // 受击方超能反应（格挡/护盾/反弹/免死）：始终生效（含高速模拟），返回伤害倍率 0~1。
                // 与 NotifyHit 正交：OnHit 是“我打中了谁”，OnStruck 是“谁打中了我”。
                // 反弹会再次触发 getHit，由 AbilitySystemManager._struckDepth 防止乒乓死循环。
                float strkMul = 1f;
                if (from != null && __instance != null && damage > 0f)
                {
                    try { strkMul = Code.Realm.AbilityCodex.AbilitySystemManager.NotifyStruck(__instance, from, damage); }
                    catch (System.Exception dsExS) { Code.Core.Safe.Report("AbilityStatusPatch", dsExS); strkMul = 1f; }
                    damage = DamageChain.ApplyStruckMul(damage, strkMul);
                }

                // 决斗台「点到为止」：决斗者的血量不破地板（12%），先钳伤害再交反馈，保证台上只分胜负不送命。
                if (damage > 0f && __instance != null && Code.Combat.Duel.DuelArenaService.IsDuelist(__instance))
                {
                    try
                    {
                        float allowed = Code.Combat.Duel.DuelArenaRules.DamageAllowedToFloor(
                            __instance.getHealth(), damage, __instance.getMaxHealth(),
                            Code.Combat.Duel.DuelArenaRules.HpFloorRatio);
                        if (float.IsNaN(allowed) || float.IsInfinity(allowed) || allowed < 0f) allowed = 0f;
                        if (allowed < damage) damage = allowed;
                    }
                    catch (System.Exception dsDuelEx) { Code.Core.Safe.Report("AbilityStatusPatch", dsDuelEx); }
                }

                if (damage <= 0f) DiagGetHit(__instance, pAttacker, damage, "内部乘算后伤害<=0");
                pDamage = damage;

                // 命中反馈统一入口（战斗手感升级 · 样板 C）：所有 getHit 路径（普攻/技巧/领域/反击）都在此接上
                // 受击姿态 → 顿帧/震屏；受击闪光走双图层：身体层原版 startColorEffect(Red)，特效层 PxHitFlash（D 版口径，无频闪/连续白闪），
                // 分级与门槛见 CombatHitFeedback / CombatHitStop。
                if (damage > 0f && from != null && __instance != null && !ReferenceEquals(from, __instance))
                {
                    try
                    {
                        Code.Combat.Moves.CombatHitFeedback.OnLanded(__instance, from, damage, __instance.getMaxHealth());
                    }
                    catch (System.Exception dsFbEx) { Code.Core.Safe.Report("AbilityStatusPatch", dsFbEx); }
                }
            }
            catch (Exception dsEx)
            { Code.Core.Safe.Report("AbilityStatusPatch", dsEx); }
        }

        private static void DiagGetHit(Actor victim, BaseSimObject pAttacker, float damage, string reason)
        {
            try
            {
                Actor from = Code.Data.SimObjectAccess.GetActor(pAttacker);
                string victimName = victim != null ? victim.getName() : "<null>";
                string fromName = from != null ? from.getName() : "<null>";
                float atkDmg = 0f, atkMaxHp = 0f, defMaxHp = 0f;
                if (from != null)
                {
                    Code.Data.SimObjectAccess.TryGetStat(from, "damage", out atkDmg);
                    atkMaxHp = from.getMaxHealth();
                }
                if (victim != null) defMaxHp = victim.getMaxHealth();
                string attackerType = pAttacker != null ? pAttacker.GetType().Name : "<null>";
                Code.Core.DSDebug.Diagnostic(
                    $"[受伤诊断] {reason} | 目标={victimName}(maxHp={defMaxHp:0}) 攻击者={fromName}({attackerType},dmg={atkDmg:0},maxHp={atkMaxHp:0}) 原始伤害={damage:0.##}");
            }
            catch (System.Exception diagEx)
            { Code.Core.Safe.Report("AbilityStatusPatch", diagEx); }
        }
    }
}
