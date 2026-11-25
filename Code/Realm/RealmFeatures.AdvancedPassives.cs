// ============================================================
// 文件: RealmFeatures.AdvancedPassives.cs
// 职责: 高阶被动——元素感知、肉身强化、基因稳定、领域与规则压制
// ============================================================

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
                // v0.47.0：全图扫描限流（最多每 2 秒一次，避免每单位每年各扫一遍全图）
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
            catch { /* 忽略基因感知失败 */ }
        }

        /// <summary>
        /// 3阶 强化者：肉身强化
        /// 物理攻击附带超能能量伤害（+15%伤害），移动速度+10%。
        /// 实现：每年检查并维持strong/fast特质，战斗伤害加成在AbilityStatusPatch中体现。
        /// </summary>
        private static void ApplyBodyStrengthening(Actor actor)
        {
            try
            {
                // 维持strong特质（攻击加成）
                if (!actor.hasTrait("strong"))
                {
                    actor.addTrait("strong", false);
                }
                // 维持fast特质（速度加成）
                if (!actor.hasTrait("fast"))
                {
                    actor.addTrait("fast", false);
                }
            }
            catch { /* 忽略肉身强化失败 */ }
        }

        // ============================================================
        //  第二段：4-6阶 独特机制
        // ============================================================

        /// <summary>
        /// 4阶 突变者：基因稳定
        /// 失控指数上限降低20%（从100降到80），突破成功率+15%，寿命延长。
        /// 实现：失控指数超过80时强制压回80；授予long_living特质延长寿命。
        /// 突破成功率加成在RealmJudge中读取。
        /// </summary>
        private static void ApplyGeneStability(Actor actor)
        {
            try
            {
                // 失控上限降低到80
                float turb = CultivationData.GetTurbulence(actor);
                if (turb > 80f)
                {
                    CultivationData.SetTurbulence(actor, 80f);
                }
                // 寿命延长：授予long_living特质（如果存在）
                if (!actor.hasTrait("long_living"))
                {
                    try { actor.addTrait("long_living", false); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ApplyGeneStability 异常: " + dsEx.Message); }
                }
                // 标记基因稳定状态（供突破判定读取）
                CultivationData.SetCooldown(actor, "gene_stable", 1);
            }
            catch { /* 忽略基因稳定失败 */ }
        }

        /// <summary>
        /// 5阶 调控者：精细掌控
        /// 技能能量消耗-25%，同时自动激活基因组合检测。
        /// 实现：标记精细掌控状态（供技能消耗计算读取）；每年触发基因组合检测。
        /// </summary>
        private static void ApplyFineControl(Actor actor)
        {
            try
            {
                // 标记精细掌控（技能消耗时读取此标记减免25%）
                CultivationData.SetCooldown(actor, "fine_control", 1);
                // 自动激活基因组合检测（确保5阶时组合效果生效）
                GeneLinkageSystem.CheckAllLinkages(actor);
            }
            catch { /* 忽略精细掌控失败 */ }
        }

        /// <summary>
        /// 6阶 场域者：场域雏形
        /// 释放技能时自动展开半径8格个人场域，场内自身全属性+20%，敌人全属性-10%。
        /// 实现：年度维持场域标记；场域加成按图鉴超能施放与常驻状态结算。
        /// </summary>
        private static void ApplyDomainPassive(Actor actor)
        {
            try
            {
                // 标记场域就绪（技能释放时检测此标记触发展开场域）
                CultivationData.SetCooldown(actor, "domain_ready", 1);
                // 场域者自身持续获得strong特质（场域常驻增幅）
                if (!actor.hasTrait("strong"))
                {
                    actor.addTrait("strong", false);
                }
            }
            catch { /* 忽略场域被动失败 */ }
        }

        // ============================================================
        //  第三段：7-9阶 独特机制
        // ============================================================

        /// <summary>
        /// 7阶 具象者：构形被动
        /// 普通攻击有30%概率触发能量刃，造成额外50%伤害。
        /// 实现：标记构形状态（战斗Patch中读取，随机判定触发额外伤害）。
        /// </summary>
        private static void ApplyMaterializationPassive(Actor actor)
        {
            try
            {
                CultivationData.SetCooldown(actor, "energy_blade_ready", 1);
            }
            catch { /* 忽略构形被动失败 */ }
        }

        /// <summary>
        /// 8阶 干涉者：规则压制被动
        /// 周围12格内低于自身境界的敌人无法使用技能（沉默效果）。
        /// 攻击附带本源伤害（+30%）。
        /// 实现：标记规则压制状态；实际压制检测在战斗与图鉴超能施放时进行。
        /// </summary>
        private static void ApplyRuleSuppressionPassive(Actor actor)
        {
            try
            {
                CultivationData.SetCooldown(actor, "rule_suppression", 1);
            }
            catch { /* 忽略规则压制失败 */ }
        }

        /// <summary>
        /// 9阶 解析者：本源汲取被动 + 本源共鸣
        /// 每年自动汲取周围10格内敌人5%能量恢复自身。
        /// 与同境界以上单位接近时，双方能量恢复+50%。
        /// </summary>
        private static void ApplyOriginDrainPassive(Actor actor)
        {
            try
            {
                // v0.47.0：全图扫描限流（最多每 2 秒一次）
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

                    // 本源汲取：汲取敌人5%能量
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

                    // 本源共鸣：同境界以上单位接近时计数
                    if (unitTier >= actorTier)
                    {
                        sameTierCount++;
                    }
                }

                // 应用汲取的能量
                if (totalDrained > 0f)
                {
                    float currentQi = CultivationData.GetEnergy(actor);
                    CultivationData.SetEnergy(actor, currentQi + totalDrained);
                }

                // 本源共鸣：每个同阶以上单位提供+50%能量恢复（上限+100%）
                if (sameTierCount > 0)
                {
                    float resonanceBonus = Mathf.Min(1.0f, sameTierCount * 0.5f);
                    float currentQi2 = CultivationData.GetEnergy(actor);
                    float bonus = currentQi2 * resonanceBonus * 0.1f; // 共鸣加成按当前能量10%×倍率
                    if (bonus > 1f)
                    {
                        CultivationData.SetEnergy(actor, currentQi2 + bonus);
                    }
                }
            }
            catch { /* 忽略本源汲取失败 */ }
        }

        // ============================================================
        //  第四段：10-12阶 独特机制
        // ============================================================

        /// <summary>
        /// 10阶 使徒级：空间感知 + 维度跳跃
        /// 可感知全图超能者位置（标记状态，UI可查询）。
        /// 15%概率闪避攻击（通过evasive特质体现）。
        /// </summary>
        private static void ApplySpatialPerception(Actor actor)
        {
            try
            {
                // 维度跳跃：维持evasive特质（闪避）
                if (!actor.hasTrait("evasive"))
                {
                    try { actor.addTrait("evasive", false); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ApplySpatialPerception 异常: " + dsEx.Message); }
                }
                // 标记空间感知（供UI/调试面板显示全图超能者位置）
                CultivationData.SetCooldown(actor, "spatial_awareness", 1);
            }
            catch { /* 忽略空间感知失败 */ }
        }

        /// <summary>
        /// 11阶 登神级：登神被动
        /// 全属性+50%（通过strong/fast/smart/genius等特质叠加体现）。
        /// 免疫所有负面状态（每年检查并清除weak/slow/fear/confused等）。
        /// </summary>
        private static void ApplySuperBodyPassive(Actor actor)
        {
            try
            {
                // 清除负面状态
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
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ApplySuperBodyPassive 异常: " + dsEx.Message); }
                }
                // 清除负面特质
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
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ApplySuperBodyPassive 异常: " + dsEx.Message); }
                }
                // 维持强力特质（全属性+50%的近似体现）
                if (!actor.hasTrait("strong")) actor.addTrait("strong", false);
                if (!actor.hasTrait("fast")) actor.addTrait("fast", false);
                if (!actor.hasTrait("genius")) try { actor.addTrait("genius", false); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ApplySuperBodyPassive 异常: " + dsEx.Message); }
                if (!actor.hasTrait("blessed")) actor.addTrait("blessed", false);
            }
            catch { /* 忽略登神被动失败 */ }
        }

        /// <summary>
        /// 12阶 真神级：奇点引力 + 维度投影自动激活
        /// 周围15格内敌人被缓慢吸引（移动速度-30%），每秒受到少量能量伤害。
        /// 维度投影自动激活（如果尚未激活）。
        /// 个人维度空间激活（标记状态）。
        /// </summary>
        private static void ApplySingularityGravity(Actor actor)
        {
            try
            {
                // v0.47.0：全图扫描限流（最多每 3 秒一次；且这里会对范围内单位 getHit，
                // 不加限流时 12 阶人数 × 全图单位 = 免疫性 O(N²)，还会连锁触发死亡回调）
                if (!TryEnterNearbyScan(ref _lastSingularityScan, 3f)) return;
                // 维度投影自动激活
                // 维度空间改为玩家手动进入，不再自动激活
                // if (!CultivationData.IsDimensionProjectionActive(actor))
                // {
                //     Code.Dimension.DimensionProjectionManager.ActivateProjection(actor);
                // }

                // 奇点引力：对周围15格内敌人施加减速和能量伤害
                if (WorldSafe.TryGetAliveUnits(out var units))
                {
                    foreach (var unit in units)
                    {
                        if (unit == null || !unit.isAlive() || unit == actor) continue;
                        // 仅敌对单位：注释既定为"对周围敌人施加引力"，同王国友军/召唤物不应被卷入
                        if (!Code.Combat.AI.CombatBrain.IsEnemy(actor, unit)) continue;
                        float dist = Vector2.Distance(actor.current_position, unit.current_position);
                        if (dist > 15f) continue;

                        int unitTier = CultivationData.GetRealmTier(unit);
                        // 只对低于12阶的单位产生引力效果
                        if (unitTier < 12)
                        {
                            // 减速：添加slow特质（如果没有）
                            if (!unit.hasTrait("slow"))
                            {
                                try { unit.addTrait("slow", false); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ApplySingularityGravity 异常: " + dsEx.Message); }
                            }
                            // 少量能量伤害（年度结算时一次性扣除，等效每秒微量伤害的年度累积）
                            float gravityDamage = 50f * (1f - dist / 15f);
                            if (gravityDamage > 5f)
                            {
                                unit.getHit(gravityDamage, false, AttackType.Other, actor, false, false, true);
                            }
                        }
                    }
                }

                // 标记个人维度空间已激活
                CultivationData.SetCooldown(actor, "personal_dimension", 1);
            }
            catch { /* 忽略奇点引力失败 */ }
        }

        // ============================================================
        //  第五段：13阶 独特机制
        // ============================================================

        /// <summary>
        /// 13阶 超神级：全局影响被动
        /// 标记真神存在状态，供全局系统读取：
        /// - 全球超能者突破成功率+10%（RealmJudge读取）
        /// - 全球灾变发生概率-20%（DisasterManager读取）
        /// - 全球超能者能量恢复+20%（AnnualTickManager读取）
        /// </summary>
        private static void ApplyTrueGodGlobalPassive(Actor actor)
        {
            try
            {
                // 真神存在标记（全局系统通过HasTrueGodInWorld()检测）
                CultivationData.SetCooldown(actor, "true_god_present", 1);
                // 真神自身维持不朽和强力
                if (!actor.hasTrait("immortal")) actor.addTrait("immortal", false);
                if (!actor.hasTrait("strong")) actor.addTrait("strong", false);
                if (!actor.hasTrait("blessed")) actor.addTrait("blessed", false);
            }
            catch { /* 忽略真神全局被动失败 */ }
        }

        // ============================================================
        //  全局查询工具方法
        // ============================================================

        /// <summary>
        /// 检查当前世界是否存在12阶真神级级（供全局系统读取）。
        /// 遍历活跃超能者列表，不逐帧全图遍历。
        /// </summary>
        // v0.26.110：真神存在检测加 1 秒缓存——原来每次调用都遍历全部活跃超能者，
        // 年度结算里每单位调一次 → O(N²)（千人规模直接卡顿）
    }
}
