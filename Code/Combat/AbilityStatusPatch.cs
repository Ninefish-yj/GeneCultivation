// ============================================================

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
                
                // 用ActorDataAccessor访问data字段（避免直接访问private字段导致FieldAccessException）
                var actorData = ActorDataAccessor.GetData(__instance);
                // v0.47.0 性能：原来是 AccessTools.Field(...).GetValue() 反射读 stats，但 stats 全程只做判空、
                // 没有任何后续读取。每次 getHit 都做一次反射查找+取值（每人每次命中的固定开销，高倍速下按命中数放大），
                // 这里直接去掉；data 为空就足够早退。
                if (actorData == null)
                    return;

                float damage = pDamage;
                // v0.58.4：远程/武器攻击的 pAttacker 往往是武器或投射物（BaseSimObject，持有者在其 a 字段），
                // 直接 as Actor 会得到 null → 远程普攻拿不到任何加成，还会被下面的"无来源环境伤害"判成 0 伤害。
                // 与原版 attackRangeAction 的 initiator 解析保持一致，统一走 SimObjectAccess.GetActor。
                Actor from = Code.Data.SimObjectAccess.GetActor(pAttacker);
                // v0.47.0：高倍速（>50x）下跳过纯表现层调用。
                // 命中次数 = 倍速 ticks × 参战单位数，演出链（命中火花/漫画冲击帧/叙事/电链/武器光效）
                // 在高倍速下没人看，却按命中数线性放大；这里统一闸掉，伤害计算与状态效果不受影响。
                bool cosmetic = !Code.Core.AnnualTickManager.IsHighSpeed;

                // v0.41.0：自伤拦截——释放者不该被自己的技能命中（击晕/击飞/掉血）。
                // 正常伤害链里 attacker 与 victim 不会相同；出现相同只可能是 AOE/状态/反射把施法者自己算进去了，
                // 这里统一掐掉并留一条日志便于定位具体技能。
                if (from != null && from == __instance)
                {
                    Code.Core.DSDebug.Verbose($"[自伤拦截] {__instance.getName()} 被自己的效果命中，已置零");
                    DiagGetHit(__instance, pAttacker, damage, "自伤拦截置零");
                    pDamage = 0f;
                    return;
                }

                // v0.26.116：11 阶+ 免疫"无来源环境伤害"（溺水/岩浆/燃烧）——原版这些伤害的 attacker 为 null
                // v0.58.4：改判 pAttacker 是否为 null（而不是解析后的 from）。武器/投射物攻击的 pAttacker
                // 不为 null 但可能解析不出 Actor，旧写法会把这类普通攻击一并当成环境伤害置零。
                if (pAttacker == null && Code.Realm.HighTierFlight.ImmuneToEnvironment(__instance))
                {
                    DiagGetHit(__instance, pAttacker, damage, "高阶环境伤害免疫置零");
                    pDamage = 0f;
                    return;
                }

                // v0.25.97 眩晕抵抗：记录最近攻击者（供 StatusResistPatch 拦截 stunned 时做境界差判定）
                if (from != null) StatusResistPatch.RecordAttacker(__instance, from);

                // v0.21.11 受击反应（动画语言）：被超能/登神体系攻击命中的单位做身体演出
                //   （微颤/踉跄/击飞按伤害占比与境界差定档）。仅超能战斗触发——普通单位
                //   之间的原版伤害不做演出，防止"路人缘"问题（不干扰原版观感）。
                if (cosmetic && from != null && __instance != null &&
                    (CultivationData.IsAscended(from) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(from)) &&
                    (CultivationData.IsAscended(__instance) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(__instance)))
                {
                    try
                    {
                        CombatImpactPose.OnHit(__instance, from, damage,
                            __instance.getMaxHealth());
                    }
                    catch (System.Exception dsEx2) { Code.Core.DSDebug.Verbose("[Impact] " + dsEx2.Message); }

                    // v0.59.0 手感层：白闪 + 受击形变 + 重击短顿帧，与位移层共用同一触发门槛
                    try
                    {
                        Code.Combat.Fx.CombatFxFeel.OnHit(__instance, from, damage,
                            __instance.getMaxHealth());
                    }
                    catch (System.Exception dsExF) { Code.Core.DSDebug.Verbose("[Feel] " + dsExF.Message); }

                    // 阶段 1 承接层：通知攻击者当前超能子系统命中目标（基类空实现，专属表现由覆写条目提供）
                    try { Code.Realm.AbilityCodex.AbilitySystemManager.NotifyHit(from, __instance); }
                    catch (System.Exception dsNx) { Code.Core.DSDebug.Verbose("[AbilitySystem] " + dsNx.Message); }
                }

                // ================= v0.21.28 觉醒衔击 =================
                // 1) 衔击伤害放大：攻击者最近招式是追击招（LinkIn）且目标正处失衡 → ×1.5
                //    （世界观：趁失衡之势补刀，战斗本能抓住破绽）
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

                // v0.21.40 读招反击·反震格挡：受击方境界≥攻击者 → 概率格挡卸力（伤害×0.6）
                //   并开后撤格挡姿态+反击窗口（世界观：高境界"接下"来势，拆完反打）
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

                // 2) 反震：受击方最近用过反震技（圣光反震/引力扭曲）→ 概率弹开攻击者并反伤
                //    （世界观：护体超能受击时反震——金刚护体弹开刀兵、引力扭曲弹回来袭之势）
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
                                // 弹开攻击者（表现位移）+ 反伤（伤害回弹）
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
                                // 反震专项表现：受击方身前向外两段反射弧光（纯表现，不参与反伤结算）。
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

                // 纪元战斗加成：真神/超神纪元的主宰染色体赋予全世界战斗增幅（对所有攻击者生效，无纪元时为0）
                float eraCombat = GeneEnergyCalculator.GetEraCombatBonus();
                if (eraCombat > 0f) damage *= (1f + eraCombat);

                if (from != null && CultivationData.IsAscended(from))
                {
                    damage *= RealmFeatures.GetRealmCombatMultiplier(CultivationData.GetRealmTier(from));
                    float geDamage = GeneEnergyCalculator.GetDamageBonus(from);
                    if (geDamage > 0f) damage *= (1f + geDamage / 30f);
                    float linkageDamage = GeneLinkageSystem.GetTotalDamageBonus(from);
                    if (linkageDamage > 0f) damage *= (1f + linkageDamage);
                    // v0.43.0: 元素基因联动——主元素系的基因等级越高，伤害越高
                    float elemSynergy = Code.Realm.Genome.GeneElementSynergy.GetDamageBonus(from);
                    if (elemSynergy > 0f) damage *= (1f + elemSynergy);
//                     float buildingDamage = CultivationData.GetBuildingDamageBoost(from);
//                     if (buildingDamage > 0f) damage *= (1f + buildingDamage);

                    // 基因个体效果·暴击（v0.16.0）：CriticalChance 基因×表达倍率聚合为暴击率，命中翻倍伤害
                    try
                    {
                        float critChance = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(from, Code.Realm.GeneEffectType.CriticalChance, 0.5f);
                        if (critChance > 0f && UnityEngine.Random.value < critChance)
                        {
                            damage *= 2f;
                        }
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 暴击应用失败: " + dsEx.Message); }

                    // 基因个体效果·潜能暴走（SpecialAbility 基因，v0.16.0）：
                    // 每激活1个潜能基因，濒死（生命<30%）暴走伤害+10%（上限+50%）——特殊能力的真实落点
                    try
                    {
                        int specialGenes = Code.Realm.GeneExpressionSystem.CountGenesOfType(from, Code.Realm.GeneEffectType.SpecialAbility);
                        // 连锁·特殊能力（v0.16.0）：激活任意特殊能力连锁视为额外1个潜能基因（ds_link_special 此前无消费方）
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
                    // 基因个体效果·伤害减免（v0.16.0）：DamageReduction 基因×表达倍率聚合减伤（上限50%）
                    try
                    {
                        float geneDmgRed = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(__instance, Code.Realm.GeneEffectType.DamageReduction, 0.5f);
                        if (geneDmgRed > 0f) damage *= Mathf.Max(0.05f, 1f - geneDmgRed);
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 基因减伤应用失败: " + dsEx.Message); }

                }

                // 基因个体效果·吸血（v0.16.0）：Lifesteal 基因×表达倍率聚合，对目标造成实际伤害后恢复生命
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

                // 副手武器槽（v0.18.78）：副手能量刃每击追加固定能量伤害（不随特质翻倍）
                if (from != null)
                {
                    float offhandBonus = Code.Combat.OffhandWeaponSystem.GetOffhandBonusDamage(from);
                    if (offhandBonus > 0f)
                    {
                        damage += offhandBonus;
                    }
                }

                // 抗击退锁定（v0.18.80）：能量/登神单位攻击命中 → 目标短定身 0.3s。
                // 原版含 knockback 字段与击飞行为（v0.25.97 已更正此前的错误注释）；此处轻定身让目标站桩挨打不远离，仇恨稳定
                // 轻定身让目标站桩挨打不远离，仇恨稳定（已有 stunned 状态时不覆盖，避免顶掉击退超能标签 2.5s）
                if (from != null && __instance != null && __instance.isAlive())
                {
                    bool isLockAttacker = Code.Combat.VirtualWeaponSystem.HasVirtualEnergyWeapon(from)
                        || CultivationData.IsAscended(from);
                    if (isLockAttacker && !__instance.hasStatus("stunned"))
                    {
                        try { Code.Core.DSStatusManager.SafeAddStatusEffect(__instance, "stunned", 0.3f, false); } catch (System.Exception dsLockEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 抗击退锁定异常: " + dsLockEx.Message); }
                    }
                }

                // 战斗表现层（v0.18.47）：伤害命中演出——登神单位出手时触发星形/火花/碎片/音效，大伤害追加击停
                // （仅登神攻击者触发，避免原版生物互殴被演出刷屏）
                try
                {
                    if (cosmetic && from != null && CultivationData.IsAscended(from))
                    {
                        Code.Combat.Fx.CombatFxDirector.HitImpact(__instance, damage);
                    }
                }
                catch (System.Exception dsFxEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 命中演出失败: " + dsFxEx.Message); }

                // 战斗表现：命中震屏（纯表现，不影响伤害/状态）；伤害数字飘字已按需求移除
                try
                {
                    if (cosmetic && from != null && __instance != null && CultivationData.IsAscended(from))
                    {
                        int attackerTier = CultivationData.GetRealmTier(from);
                        Code.Combat.Fx.CombatFxDirector.HitShake(damage, attackerTier);
                    }
                }
                catch (System.Exception dsNumEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 命中震屏失败: " + dsNumEx.Message); }

                // v0.21.43 战斗叙事层：全部伤害计算完成后，按情境触发
                //   对峙/绝境爆发/斩杀终幕/援护救援（纯表现层，零每帧成本）
                if (cosmetic && from != null)
                {
                    try { Code.Combat.Fx.CombatNarrative.OnHit(from, __instance, damage); }
                    catch (System.Exception dsNEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 叙事演出失败: " + dsNEx.Message); }
                }

                if (damage <= 0f) DiagGetHit(__instance, pAttacker, damage, "内部乘算后伤害<=0");
                pDamage = damage;
            }
            catch (Exception dsEx)
            {
                DSDebug.Warning("[GeneCultivation] GetHit_Prefix 异常: " + dsEx.Message);
            }
        }

        /// <summary>诊断埋点：记录一次可疑受伤样本（只读采集，不参与任何业务数值计算）。</summary>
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
