
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Combat.Moves;
using Code.Combat.Fx;

namespace Code.Combat
{
    [HarmonyPatch(typeof(Actor), "getHit")]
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
            bool pMetallicWeapon)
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

                CombatHitFeedback.Reaction(from, __instance, damage, cosmetic);

                if (cosmetic && from != null && __instance != null &&
                    (CultivationData.IsAscended(from) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(from)) &&
                    (CultivationData.IsAscended(__instance) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(__instance)))
                {
                    try { Code.Realm.AbilityCodex.AbilitySystemManager.NotifyHit(from, __instance); }
                    catch (System.Exception dsNx) { Code.Core.DSDebug.Verbose("[AbilitySystem] " + dsNx.Message); }
                }

                if (from != null && damage > 0f && pDamage > 0f)
                {
                    try
                    {
                        CombatMove lastMove = CombatMoveDirector.LastMoveOf(from);
                        if (lastMove != null && lastMove.LinkIn != LinkState.None
                            && CombatLink.Is(__instance, lastMove.LinkIn))
                        {
                            pDamage *= 1.5f;
                        }
                    }
                    catch (System.Exception dsExL) { Code.Core.DSDebug.Verbose("[LinkBonus] " + dsExL.Message); }
                }

                if (from != null && damage > 0f)
                {
                    try
                    {
                        float mul = Code.Combat.AI.CombatRead.TryBlock(__instance, from, damage,
                            __instance.getMaxHealth());
                        if (mul < 1f) pDamage = damage * mul;
                    }
                    catch (System.Exception dsExR) { Code.Core.DSDebug.Verbose("[ReadBlock] " + dsExR.Message); }
                }

                if (from != null && from.isAlive())
                {
                    try
                    {
                        CombatMove guardMove = CombatMoveDirector.LastMoveOf(__instance);
                        if (guardMove != null && guardMove.IsCounter)
                        {
                            float reflectChance = CultivationData.IsAscended(__instance) ? 0.4f : 0.25f;
                            if (UnityEngine.Random.value < reflectChance)
                            {
                                Code.Combat.Moves.CombatMovePose.Recoil(from,
                                    from.current_position - __instance.current_position, 0.5f, 0.2f);
                                float reflectDmg = damage * 0.25f;
                                if (reflectDmg > 1f)
                                {
                                    try { from.getHit(reflectDmg, false, AttackType.Other,
                                        __instance, false, false, true); }
                                    catch (System.Exception dsExR) { Code.Core.DSDebug.Verbose("[Reflect] " + dsExR.Message); }
                                }
                                CombatFxDirector.SpellBurst(__instance, __instance.current_position,
                                    CultivationData.GetRealmTier(__instance));
                                if (cosmetic)
                                {
                                    int tierR = CultivationData.GetRealmTier(__instance);
                                    float sizeR = 1f + Mathf.Min(0.8f, tierR * 0.05f);
                                    FxInteractionHooks.Spawn(FxInteractionKind.Reflect,
                                        __instance.current_position, from, __instance,
                                        ElementTraceFx.ColorFor(__instance, Color.white), sizeR);
                                }
                            }
                        }
                    }
                    catch (System.Exception dsExG) { Code.Core.DSDebug.Verbose("[Guard] " + dsExG.Message); }
                }

                if (__instance != null && CultivationData.IsAscended(__instance))
                {
                    try { GeneMutationSystem.CombatMutationCheck(__instance); } catch { }
                }

                if (from != null && __instance != null && CultivationData.IsAscended(from) && CultivationData.IsAscended(__instance))
                {
                    int attackerTier = CultivationData.GetRealmTier(from);
                    int defenderTier = CultivationData.GetRealmTier(__instance);
                    int tierDiff = attackerTier - defenderTier;
                    if (tierDiff > 0)
                    {
                        damage *= Mathf.Pow(2f, tierDiff / 2f);
                        if (attackerTier >= 13 && defenderTier <= 12) damage *= 5f;
                    }
                    else if (tierDiff < 0)
                    {
                        damage *= Mathf.Max(0.01f, 1f - 0.2f * (-tierDiff));
                        if (defenderTier >= 13 && attackerTier <= 12) damage *= 0.05f;
                        try
                        {
                            float maxHp = __instance.getMaxHealth();
                            if (maxHp > 0f && damage > maxHp * 0.005f) damage = maxHp * 0.005f;
                        } catch { }
                    }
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
                        float critChance = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(from, Code.Realm.GeneEffectType.CriticalChance, 0.5f);
                        if (critChance > 0f && UnityEngine.Random.value < critChance)
                        {
                            damage *= 2f;
                        }
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 暴击应用失败: " + dsEx.Message); }

                    try
                    {
                        int specialGenes = Code.Realm.GeneExpressionSystem.CountGenesOfType(from, Code.Realm.GeneEffectType.SpecialAbility);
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
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 潜能暴走应用失败: " + dsEx.Message); }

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
                        float geneDmgRed = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(__instance, Code.Realm.GeneEffectType.DamageReduction, 0.5f);
                        if (geneDmgRed > 0f) damage *= Mathf.Max(0.05f, 1f - geneDmgRed);
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 基因减伤应用失败: " + dsEx.Message); }

                }

                if (from != null && CultivationData.IsAscended(from))
                {
                    float geneLifesteal = 0f;
                    try { geneLifesteal = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(from, Code.Realm.GeneEffectType.Lifesteal, 0.5f); }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 基因吸血聚合失败: " + dsEx.Message); }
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
                            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 基因吸血异常: " + dsEx.Message); }
                        }
                    }
                }

                if (from != null && VirtualWeaponSystem.HasVirtualEnergyWeapon(from))
                {
                    float virtualDamage = VirtualWeaponSystem.GetVirtualWeaponDamage(from);
                    if (virtualDamage > 0f)
                    {
                        virtualDamage *= (1f + GeneExpressionSystem.GetSkillDamageBonus(from));
                        if (CultivationData.IsAscended(from))
                        {
                            float geDamage = GeneEnergyCalculator.GetDamageBonus(from);
                            if (geDamage > 0f) virtualDamage *= (1f + geDamage / 30f);
                        }
                        damage *= (1f + VirtualWeaponSystem.GetVirtualWeaponArmorPenetration(from) * 0.5f);
                        damage += virtualDamage;
                        if (cosmetic) VirtualWeaponSystem.PlayWeaponAttackEffect(from, __instance);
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
                        try { Code.Core.DSStatusManager.SafeAddStatusEffect(__instance, "stunned", 0.3f, false); } catch (System.Exception dsLockEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 抗击退锁定异常: " + dsLockEx.Message); }
                    }
                }

                CombatHitFeedback.Impact(from, __instance, damage, cosmetic);

                // 受击方超能反应（格挡/护盾/反弹/免死）：始终生效（含高速模拟），返回伤害倍率 0~1。
                // 与 NotifyHit 正交：OnHit 是“我打中了谁”，OnStruck 是“谁打中了我”。
                // 反弹会再次触发 getHit，由 AbilitySystemManager._struckDepth 防止乒乓死循环。
                float strkMul = 1f;
                if (from != null && __instance != null && damage > 0f)
                {
                    try { strkMul = Code.Realm.AbilityCodex.AbilitySystemManager.NotifyStruck(__instance, from, damage); }
                    catch (System.Exception dsExS) { Code.Core.DSDebug.Verbose("[AbilitySystem] struck " + dsExS.Message); strkMul = 1f; }
                    if (!float.IsNaN(strkMul) && !float.IsInfinity(strkMul))
                    {
                        strkMul = Mathf.Clamp(strkMul, 0f, 1f);
                        damage *= strkMul;
                    }
                }

                if (damage <= 0f) DiagGetHit(__instance, pAttacker, damage, "内部乘算后伤害<=0");
                pDamage = damage;
            }
            catch (Exception dsEx)
            {
                DSDebug.Warning("[GeneCultivation] GetHit_Prefix 异常: " + dsEx.Message);
            }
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
            {
                Code.Core.DSDebug.Verbose("[受伤诊断] 采集失败: " + diagEx.Message);
            }
        }
    }
}
