// ============================================================
// 文件: RealmFeatures.Part1.cs
// 职责: RealmFeatures 机械拆分第 1 部分（v0.48.0）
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
        /// <summary>按单个阶位执行境界机制（每年结算只调当前阶位；突破跳阶时从1补跑到目标阶位）</summary>
        public static void ApplyRealmFeaturesForTier(Actor actor, int tier)
        {
            // v0.26.116：11 阶+ 立刻起飞（不用等年度结算）
            if (tier >= 11) { try { HighTierFlight.EnsureFlying(actor); } catch (Exception) { } }
            try
            {
                switch (tier)
                {
                    case 1:
                        // F级：基础自愈 + 基因共鸣（能量上限临时+20%）
                        ApplyBasicRegeneration(actor, 0.05f);
                        ApplyGeneResonance(actor);
                        break;

                    case 2:
                        // E级：超能能量自动恢复 + 基因感知（附近超能者影响修炼）
                        ApplyQiRegeneration(actor, 50f);
                        ApplyBasicRegeneration(actor, 0.08f);
                        ApplyElementPerception(actor);
                        break;

                    case 3:
                        // D级：能力消耗降低 + 肉身强化（维持strong/fast特质）
                        ApplyQiRegeneration(actor, 80f);
                        ApplyBasicRegeneration(actor, 0.1f);
                        ApplyBodyStrengthening(actor);
                        TryCivilizeAnimal(actor);   // 动物开智：3阶获得高级脑功能区·文明化（原版civilized）
                        break;

                    case 4:
                        // C级：免疫疾病/中毒 + 基因稳定 + 黑色方碑效果
                        ApplyDiseaseImmunity(actor);
                        ApplyQiRegeneration(actor, 100f);
                        ApplyBasicRegeneration(actor, 0.15f);
                        ApplyGeneStability(actor);
                        Code.Realm.TranscendentSpeciesSystem.ApplyMonolithEvolution(actor);   // 黑色方碑效果（完整版）
                        break;

                    case 5:
                        // B级：失控增长减半 + 精细掌控（能量消耗-25%）+ 基因组合自动检测
                        ApplyQiRegeneration(actor, 150f);
                        ApplyBasicRegeneration(actor, 0.2f);
                        ApplyFineControl(actor);
                        break;

                    case 6:
                        // A级：场域雏形（释放技能时展开，战斗中体现）
                        ApplyQiRegeneration(actor, 200f);
                        ApplyBasicRegeneration(actor, 0.25f);
                        ApplyDomainPassive(actor);
                        break;

                    case 7:
                        // S级：免疫精神扰动 + 能量具象化被动（普攻概率触发能量刃）
                        ApplyMentalImmunity(actor);
                        ApplyQiRegeneration(actor, 250f);
                        ApplyBasicRegeneration(actor, 0.3f);
                        ApplyMaterializationPassive(actor);
                        break;

                    case 8:
                        // 称号级：规则压制（附近低阶敌人无法使用技能）+ 本源伤害
                        ApplyQiRegeneration(actor, 300f);
                        ApplyBasicRegeneration(actor, 0.35f);
                        ApplyRuleSuppressionPassive(actor);
                        break;

                    case 9:
                        // 天灾级：本源汲取（每年汲取周围敌人能量）+ 本源共鸣 + 能量恢复翻倍
                        ApplyQiRegeneration(actor, 1000f); // 翻倍：原500×2
                        ApplyBasicRegeneration(actor, 0.4f);
                        ApplyOriginDrainPassive(actor);
                        break;

                    case 10:
                        // 使徒级：独立种族 + 完美生命 + 基因效果翻倍 + 创教
                        ApplyQiRegeneration(actor, 800f);
                        ApplyBasicRegeneration(actor, 0.5f);
                        ApplySpatialPerception(actor);
                        ApplyGeneEffectDouble(actor);           // 所有基因效果翻倍
                        break;

                    case 11:
                        // 登神级：失控消解 + 登神被动 + 创教
                        ApplySanctuaryPurification(actor);
                        ApplyQiRegeneration(actor, 1000f);
                        ApplyBasicRegeneration(actor, 0.6f);
                        ApplySuperBodyPassive(actor);
                        VanillaIntegration.TryCreateReligion(actor);  // 登神级创教
                        break;

                    case 12:
                        // 真神级：不朽 + 奇点引力（周围敌人减速/能量伤害）+ 维度投影自动激活
                        ApplyDivineImmortality(actor);
                        ApplyQiRegeneration(actor, 2000f);
                        ApplyBasicRegeneration(actor, 0.8f);
                        ApplySingularityGravity(actor);
                        break;

                    case 13:
                        // 超神级：完整本源 + 全局影响（突破/灾变/能量恢复）
                        ApplyTrueGodPower(actor);
                        ApplyQiRegeneration(actor, 5000f);
                        ApplyBasicRegeneration(actor, 1.0f);
                        ApplyTrueGodGlobalPassive(actor);
                        break;
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"ApplyAnnualRealmFeatures异常: {actor.getName()}, {e.Message}");
            }
        }

        // ============================================================
        //  具体境界特色效果实现
        // ============================================================

        /// <summary>基础自愈：每年恢复最大血量的一定比例</summary>
private static void ApplyBasicRegeneration(Actor actor, float ratio)
        {
            try
            {
                // 0.51.x 公开 API：getHealth/getMaxHealth/setHealth
                float currentHp = actor.getHealth();
                float maxHp = GetMaxHealth(actor);
                if (maxHp > 0 && currentHp < maxHp)
                {
                    float healAmount = maxHp * ratio;
                    // 基因个体效果·治疗加成（v0.16.0）：HealBonus 基因×表达倍率聚合
                    try
                    {
                        float healBonus = Code.Realm.GeneExpressionSystem.GetIndividualEffectSum(actor, Code.Realm.GeneEffectType.HealBonus, 0.5f);
                        if (healBonus > 0f) healAmount *= (1f + healBonus);
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 基因治疗加成失败: " + dsEx.Message); }
                    float newHp = Mathf.Min(currentHp + healAmount, maxHp);
                    actor.setHealth((int)newHp);
                }
            }
            catch { /* 忽略自愈失败 */ }
        }

        /// <summary>超能能量自动恢复</summary>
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
            catch { /* 忽略能量恢复失败 */ }
        }

        /// <summary>突变者：免疫疾病和中毒</summary>
        private static void ApplyDiseaseImmunity(Actor actor)
        {
            try
            {
                // 授予免疫疾病特质（如果还没有）
                if (!actor.hasTrait("immune"))
                {
                    actor.addTrait("immune", false);
                }
                // 清除疾病状态
                if (actor.hasStatus("diseased"))
                {
                    actor.finishStatusEffect("diseased");
                }
                if (actor.hasStatus("plague"))
                {
                    actor.finishStatusEffect("plague");
                }
            }
            catch { /* 忽略免疫失败 */ }
        }

        /// <summary>具象者：免疫精神扰动</summary>
        private static void ApplyMentalImmunity(Actor actor)
        {
            try
            {
                // 清除恐惧、混乱等精神状态
                if (actor.hasStatus("fear"))
                {
                    actor.finishStatusEffect("fear");
                }
                if (actor.hasStatus("confused"))
                {
                    actor.finishStatusEffect("confused");
                }
            }
            catch { /* 忽略精神免疫失败 */ }
        }

        /// <summary>登神级：失控指数自动消解（每年-5）</summary>
        private static void ApplySanctuaryPurification(Actor actor)
        {
            try
            {
                float currentTurb = CultivationData.GetTurbulence(actor);
                if (currentTurb > 0f)
                {
                    float newTurb = Mathf.Max(0f, currentTurb - 5f);
                    CultivationData.SetTurbulence(actor, newTurb);

                    // 如果失控指数降到50以下，能力失控状态效果会自动过期
                }
            }
            catch { /* 忽略净化失败 */ }
        }

        /// <summary>真神级：不朽肉身，失控指数停止增长</summary>
        private static void ApplyDivineImmortality(Actor actor)
        {
            try
            {
                // 授予不朽特质（如果还没有）
                if (!actor.hasTrait("immortal"))
                {
                    actor.addTrait("immortal", false);
                }
                // 失控指数停止增长（保持当前值，不增加）
                // 这个在失控结算时体现，这里只确保不朽
            }
            catch { /* 忽略不朽失败 */ }
        }

        /// <summary>真神：完整本源力量</summary>
        private static void ApplyTrueGodPower(Actor actor)
        {
            try
            {
                // 真神：失控指数完全清零
                CultivationData.SetTurbulence(actor, 0f);
                // 真神：负面状态效果会自动过期，无需手动移除
            }
            catch { /* 忽略真神力量失败 */ }
        }

        // ============================================================
        //  第一段：1-3阶 独特机制
        // ============================================================

        /// <summary>
        /// 1阶 超能者：基因共鸣
        /// 觉醒时有概率触发基因共鸣能量上限临时+20%持续1年。
        /// 实现：每年10%概率触发，触发后能量恢复量额外+20%（等效上限提升）。
        /// </summary>
        private static void ApplyGeneResonance(Actor actor)
        {
            try
            {
                int resonanceCd = CultivationData.GetCooldown(actor, "gene_resonance");
                if (resonanceCd > 0)
                {
                    // 共鸣持续中：额外恢复20%能量
                    float currentQi = CultivationData.GetEnergy(actor);
                    float bonus = currentQi * 0.2f;
                    if (bonus > 1f)
                    {
                        CultivationData.SetEnergy(actor, currentQi + bonus);
                    }
                    CultivationData.DecrementCooldown(actor, "gene_resonance");
                    return;
                }
                // 10%概率触发基因共鸣，持续1年
                if (UnityEngine.Random.value <= 0.10f)
                {
                    CultivationData.SetCooldown(actor, "gene_resonance", 1);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 触发基因共鸣！能量上限临时+20%（持续1年）");
                }
            }
            catch { /* 忽略基因共鸣失败 */ }
        }

        /// <summary>
        /// 2阶 共振者：基因感知
        /// 可感知附近10格内的其他超能者和基因浓度，附近超能者越多修炼效率越高。
        /// 实现：统计附近10格内超能者数量，每个提供+5%能量恢复（上限+30%）。
        /// </summary>
    }
}
