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
            if (pDamage <= 0f) return;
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
                bool critVisual = false;   // 纯表现标记：伤害数字用红色，不参与任何结算
                Actor from = pAttacker as Actor;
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
                    pDamage = 0f;
                    return;
                }

                // v0.26.116：11 阶+ 免疫"无来源环境伤害"（溺水/岩浆/燃烧）——原版这些伤害的 attacker 为 null
                if (from == null && Code.Realm.HighTierFlight.ImmuneToEnvironment(__instance))
                {
                    pDamage = 0f;
                    return;
                }

                if (from != null && CultivationData.IsAscended(from))
                    RealmAbilities.AddRage(from, 5f);
                if (__instance != null && CultivationData.IsAscended(__instance))
                    RealmAbilities.AddRage(__instance, 3f);

                // v0.25.97 眩晕抵抗：记录最近攻击者（供 StatusResistPatch 拦截 stunned 时做境界差判定）
                if (from != null) StatusResistPatch.RecordAttacker(__instance, from);

                // v0.21.11 受击反应（动画语言）：被超能/登神体系攻击命中的单位做身体演出
                //   （微颤/踉跄/击飞按伤害占比与境界差定档）。仅超能战斗触发——普通单位
                //   之间的原版伤害不做演出，防止"路人缘"问题（不干扰原版观感）。
                if (cosmetic && from != null && __instance != null &&
                    (CultivationData.IsAscended(from) || Code.Realm.Prototype.PrototypeRegistry.HasPrototype(from)) &&
                    (CultivationData.IsAscended(__instance) || Code.Realm.Prototype.PrototypeRegistry.HasPrototype(__instance)))
                {
                    try
                    {
                        CombatImpactPose.OnHit(__instance, from, damage,
                            __instance.getMaxHealth());
                    }
                    catch (System.Exception dsEx2) { Code.Core.DSDebug.Verbose("[Impact] " + dsEx2.Message); }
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
                                        __instance, false, false, false); }
                                    catch (System.Exception dsExR) { Code.Core.DSDebug.Verbose("[Reflect] " + dsExR.Message); }
                                }
                                CombatFxDirector.SpellBurst(__instance, __instance.current_position,
                                    CultivationData.GetRealmTier(__instance));
                            }
                        }
                    }
                    catch (System.Exception dsExG) { Code.Core.DSDebug.Verbose("[Guard] " + dsExG.Message); }
                }

                if (from != null && CultivationData.IsAscended(from))
                {
                    // v0.40.3：命中触发的自动施法不再在攻击者脚下放大粒子
                    Code.Combat.Fx.CombatFxDirector.BeginSuppressSpellBurst();
                    try { TryAutoCastAbilityInCombat(from); }
                    finally { Code.Combat.Fx.CombatFxDirector.EndSuppressSpellBurst(); }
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
                    // 神创基因攻击加成：独立百分比乘（不受/30稀释）
                    float divineAtk = GeneEnergyCalculator.GetDivineDamageBonus(from);
                    if (divineAtk > 0f) damage *= (1f + divineAtk);

                    // 基因个体效果·暴击（v0.16.0）：CriticalChance 基因×表达倍率聚合为暴击率，命中翻倍伤害
                    try
                    {
                        float critChance = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(from, Code.Realm.GeneEffectType.CriticalChance, 0.5f);
                        if (critChance > 0f && UnityEngine.Random.value < critChance)
                        {
                            damage *= 2f;
                            critVisual = true;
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

                    // 超能攻击标签（v0.17.0）：灼烧/减速/麻痹/毒蚀/溅射/吸血/暴击/治疗（读 ds_prototype 超能标签）
                    try { Code.Realm.Prototype.PrototypeEffectEngine.OnAttack(from, __instance, ref damage); }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 超能攻击效果失败: " + dsEx.Message); }

                    // v0.18.70 雷法电链：攻击者含 Chain（溅射连锁）标签 → 命中处放射电弧（溅射视觉）
                    try
                    {
                        var pDef = Code.Realm.Prototype.PrototypeRegistry.GetForActor(from);
                        if (cosmetic && pDef != null && (pDef.MainTag == Code.Realm.Prototype.PrototypeTag.Chain
                            || pDef.SubTag == Code.Realm.Prototype.PrototypeTag.Chain))
                        {
                            Code.Combat.Fx.CombatFxDirector.ChainArc(__instance);
                        }
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 电链演出失败: " + dsEx.Message); }
                }

                if (__instance != null && CultivationData.IsAscended(__instance))
                {
                    damage /= RealmFeatures.GetRealmDefenseMultiplier(CultivationData.GetRealmTier(__instance));
                    float geArmor = GeneEnergyCalculator.GetArmorBonus(__instance);
                    if (geArmor > 0f) damage *= Mathf.Max(0.05f, 1f - geArmor / 100f);
                    float linkageArmor = GeneLinkageSystem.GetTotalDefenseBonus(__instance);
                    if (linkageArmor > 0f) damage *= Mathf.Max(0.1f, 1f - linkageArmor);
                    // 神创基因防御加成：独立百分比减伤（不受/100稀释）
                    float divineDef = GeneEnergyCalculator.GetDivineDefBonus(__instance);
                    if (divineDef > 0f) damage *= Mathf.Max(0.05f, 1f - divineDef);
                    // 神创基因伤害减免：独立乘
                    float divineDmgRed = GeneEnergyCalculator.GetDivineDmgRedBonus(__instance);
                    if (divineDmgRed > 0f) damage *= Mathf.Max(0.05f, 1f - divineDmgRed);
                    // 基因个体效果·伤害减免（v0.16.0）：DamageReduction 基因×表达倍率聚合减伤（上限50%）
                    try
                    {
                        float geneDmgRed = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(__instance, Code.Realm.GeneEffectType.DamageReduction, 0.5f);
                        if (geneDmgRed > 0f) damage *= Mathf.Max(0.05f, 1f - geneDmgRed);
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 基因减伤应用失败: " + dsEx.Message); }

                    // 超能防守标签（v0.17.0/0.18.0）：护盾减伤 / 闪避免伤 / 祝福再生回血 / 磁力震动声波反击（读 ds_prototype 超能标签）
                    try { Code.Realm.Prototype.PrototypeEffectEngine.OnDefend(__instance, from, ref damage); }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 超能防守效果失败: " + dsEx.Message); }
                }

                // 神创基因暴击率：独立判定（默认0=不暴击）
                if (from != null && CultivationData.IsAscended(from))
                {
                    float divineCrit = GeneEnergyCalculator.GetDivineCritBonus(from);
                    if (divineCrit > 0f && UnityEngine.Random.value < divineCrit)
                    {
                        damage *= 2f;
                        critVisual = true;
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] {from.getName()} 神创暴击！伤害×2");
                    }
                }

                // 神创基因吸血：对目标造成实际伤害后，攻击者恢复生命（按最终伤害比例）
                if (from != null && CultivationData.IsAscended(from))
                {
                    float divineLifesteal = GeneEnergyCalculator.GetDivineLifestealBonus(from);
                    // 基因个体效果·吸血（v0.16.0）：Lifesteal 基因×表达倍率聚合，与神创吸血叠加
                    float geneLifesteal = 0f;
                    try { geneLifesteal = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(from, Code.Realm.GeneEffectType.Lifesteal, 0.5f); }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 基因吸血聚合失败: " + dsEx.Message); }
                    float lifesteal = divineLifesteal + geneLifesteal;
                    if (lifesteal > 0f)
                    {
                        float healAmount = damage * lifesteal;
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
                            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 神创吸血异常: " + dsEx.Message); }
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

                // v0.48.3 战斗表现：伤害数字 + 命中震屏（纯表现，不影响伤害/状态）
                try
                {
                    if (cosmetic && from != null && __instance != null && CultivationData.IsAscended(from))
                    {
                        int attackerTier = CultivationData.GetRealmTier(from);
                        Code.Combat.Fx.CombatDamageNumbers.Show(__instance, damage, critVisual, attackerTier, false);
                        Code.Combat.Fx.CombatFxDirector.HitShake(damage, attackerTier);
                    }
                }
                catch (System.Exception dsNumEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 伤害数字失败: " + dsNumEx.Message); }

                // v0.21.43 战斗叙事层：全部伤害计算完成后，按情境触发
                //   对峙/绝境爆发/斩杀终幕/援护救援（纯表现层，零每帧成本）
                if (cosmetic && from != null)
                {
                    try { Code.Combat.Fx.CombatNarrative.OnHit(from, __instance, damage); }
                    catch (System.Exception dsNEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 叙事演出失败: " + dsNEx.Message); }
                }

                pDamage = damage;
            }
            catch (Exception dsEx)
            {
                DSDebug.Warning("[GeneCultivation] GetHit_Prefix 异常: " + dsEx.Message);
            }
        }

        internal static readonly Dictionary<long, float> _combatCooldowns = new Dictionary<long, float>();

        private static void TryAutoCastAbilityInCombat(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            long actorId = ActorDataAccessor.GetData(actor).id;
            float currentTime = Time.time;
            if (_combatCooldowns.TryGetValue(actorId, out float lastCast) && currentTime - lastCast < 0.5f) return;

            int tier = CultivationData.GetRealmTier(actor);
            if (tier <= 0) return;
            var availableAbilities = RealmAbilities.GetAbilitiesForTier(tier);
            if (availableAbilities == null || availableAbilities.Count == 0) return;

            var normalAbilities = availableAbilities.FindAll(a => a.RequiredTier < 10);
            var ultimateAbilities = availableAbilities.FindAll(a => a.RequiredTier >= 10);
            RealmAbility chosen = null;

            if (ultimateAbilities.Count > 0 && RealmAbilities.GetRage(actor) >= 100f)
                chosen = ultimateAbilities[UnityEngine.Random.Range(0, ultimateAbilities.Count)];

            if (chosen == null && normalAbilities.Count > 0)
            {
                var damageAbilities = normalAbilities.FindAll(a => a.Type == Realm.AbilityType.Damage);
                var buffAbilities = normalAbilities.FindAll(a => a.Type == Realm.AbilityType.Buff);
                float roll = UnityEngine.Random.value;
                if (roll < 0.5f && damageAbilities.Count > 0)
                    chosen = damageAbilities[UnityEngine.Random.Range(0, damageAbilities.Count)];
                else if (roll < 0.8f && buffAbilities.Count > 0)
                    chosen = buffAbilities[UnityEngine.Random.Range(0, buffAbilities.Count)];
                else
                    chosen = normalAbilities[UnityEngine.Random.Range(0, normalAbilities.Count)];
            }

            if (chosen != null && RealmAbilities.UseAbility(actor, chosen.Id))
                _combatCooldowns[actorId] = currentTime;
        }
    }
}
