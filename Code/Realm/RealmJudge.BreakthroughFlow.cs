// ============================================================
// 文件: RealmJudge.BreakthroughFlow.cs
// 职责: 突破判定、顿悟突破与突破登神演出
// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using UnityEngine;

namespace Code.Realm
{
    public static partial class RealmJudge
    {
        /// <summary>
        /// 统一突破入口
        /// </summary>
        /// <param name="actor">突破单位</param>
        /// <param name="enlightenment">是否顿悟突破（false=正规突破）</param>
        public static BreakthroughResult TryBreakthrough(Actor actor, bool enlightenment = false)
        {
            if (enlightenment)
                return DoEnlightenmentBreakthrough(actor);
            else
                return DoBreakthrough(actor);
        }

        /// <summary>
        /// 深度觉醒突破：无完整能力掌控度时可尝试，阶位越高成功率越低。
        /// 前置：超能能量达标 + 失控指数<70（能力掌控度条件豁免）。
        /// 成功：境界+1，自动提升能力掌控度。失败：失控指数大幅上涨，随机能力掌控度下降。
        /// </summary>
        public static BreakthroughResult DoEnlightenmentBreakthrough(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return BreakthroughResult.Invalid;

            // 终身禁赛：同阶挑战逃跑过的单位不能再突破
            if (CultivationData.IsLifetimeBanned(actor)) return BreakthroughResult.Fail_LifetimeBanned;

            int currentTier = CultivationData.GetRealmTier(actor);
            if (currentTier <= 0) return BreakthroughResult.Invalid;

            int nextTier = currentTier + 1;
            if (nextTier > 13) return BreakthroughResult.AlreadyMax;

            // 配置阶位上限：0 = 不限制；nextTier 超过设置上限则拦截
            if (GeneCultivationConfig.MaxBreakthroughTier > 0 && nextTier > GeneCultivationConfig.MaxBreakthroughTier)
                return BreakthroughResult.Fail_TierCap;

            // 11阶以上不支持顿悟突破（必须正规突破）
            if (nextTier >= 11) return BreakthroughResult.Fail_Enlightenment;

            //  成神可能性判定：深度觉醒突破到13阶也需要满足基因成神条件
            if (nextTier == 13 && !TraitManager.CanAscendToGod(actor))
            {
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成神条件未满足（需≥12个基因、失控<50、深度觉醒经验≥500000），无法成神");
                return BreakthroughResult.Fail_AscensionLocked;
            }

            // 仍需超能能量达标和失控指数<70
            if (CultivationData.GetEnergy(actor) < _qiThresholds[nextTier]) return BreakthroughResult.Fail_Qi;
            if (CultivationData.GetTurbulence(actor) >= 70f) return BreakthroughResult.Fail_Turbulence;

            // 高位阶名额限制（与正常突破一致）：登神级16人、真神级7人、超神级3人
            // 深度觉醒突破也必须遵守名额限制，否则会导致高阶单位泛滥
            if (nextTier >= 10 && !EnsureTierSlot(nextTier, actor))
            {
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.GetTierName(nextTier)}名额已满且无法腾出位置，{actor.getName()} 无法通过深度觉醒突破");
                return BreakthroughResult.Fail_AscensionLocked;
            }

            // 成功率：阶位越高越低（文档9.4节）
            // 突破成功率：阶梯式设计，高境界有难度但不是不可能
            // 低境界有一定失败率，高境界难度大但不是不可能
            // 加上深度觉醒+20%、专精+10%、幸运+10%、祝福+15%、天才+20%等加成
            // 接入基因能量统一公式（GE公式）：基因能量越高，突破成功率越高
float[] successRates = { 0f, 0.70f, 0.60f, 0.50f, 0.40f, 0.32f, 0.25f, 0.20f, 0.15f, 0.10f, 0.07f, 0.05f, 0.03f, 0.02f };
float successRate = (nextTier >= 0 && nextTier < successRates.Length) ? successRates[nextTier] : 0.02f;
            successRate += Mathf.Min(0.15f, CultivationData.GetEnlightenmentExp(actor) / 10000f);
            
            // 基因能量统一公式（GE公式）加成：基因能量越高，突破成功率越高（最多+30%）
            try
            {
                float geBreakthroughBonus = Code.Core.GeneEnergyCalculator.GetBreakthroughBonus(actor);
                successRate += geBreakthroughBonus;
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
            
            // 专精加成：只掌握2个基因（初始基因+觉醒第二基因）时，突破成功率+5%
            try
            {
                int elemCount = CultivationData.GetUnlockedElements(actor)?.Count ?? 0;
                if (elemCount <= 2) successRate += 0.05f;
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
            
            // 失控指数越低，突破成功率越高（失控指数<30时+5%）
            try
            {
                float turbulence = CultivationData.GetTurbulence(actor);
                if (turbulence < 30f) successRate += 0.05f;
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
            
            // 拥挤惩罚：同境界存活者越多，突破成功率越低（8阶+生效，与正规突破机制一致）
            // 突破到X阶时看当前存活X阶单位数，每多一个成功率-2%（抑制高阶泛滥）
            if (nextTier >= 8)
            {
                try
                {
                    int sameTierCount = RealmTierCounter.AliveCount(nextTier);
                    float crowdingPenalty = sameTierCount * 0.02f;
                    successRate -= crowdingPenalty;
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 拥挤惩罚异常: " + dsEx.Message); }
            }
            
            // 限制成功率范围（最低1%，最高90%）
            successRate = Mathf.Clamp(successRate, 0.01f, 0.90f);

            if (UnityEngine.Random.value <= successRate)
            {
                // 成功
                CultivationData.SetRealmTier(actor, nextTier);
                // v0.28.34：突破成功 → 四档晋升演出（纯视觉，不改数据）
                try { Code.Combat.Fx.CombatFxDirector.BreakthroughCeremony(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.45：虫族突破 → 原地换种族（保留名字与修炼数据）
                try { Code.Compat.ZergEvolution.TryEvolve(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                TraitManager.SetRealmTrait(actor, nextTier);
                // 立即应用境界特性：补全从1阶到新阶位的所有机制
                RealmFeatures.ApplyAllRealmFeaturesUpTo(actor, nextTier);
                CultivationData.SetEnlightenmentExp(actor, 0f);
                // 深度觉醒状态：修炼速度+100%，持续3年
                CultivationData.SetEnlightenmentDuration(actor, 10f);
                // 组织贡献：突破境界额外+100
                try { if (CultivationData.GetSectRank(actor) > 0) CultivationData.AddSectContribution(actor, 100f); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 组织贡献异常: " + dsEx.Message); }

                //  修复：深度觉醒突破成功后触发历史记录和全局通知（之前遗漏了）
                try
                {
                    string tierName = UILocalization.GetTierName(nextTier);
                    string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());

                    // 先驱记录检查
                    bool isFirst = CheckAndRecordPioneer(actor, nextTier);

                    if (nextTier >= 12) HandleTrueGodCoronation(actor);   // 12阶真神加冕
            if (nextTier >= 13) HandleOvergodBirth(actor);       // 13阶超神诞生（纪元/通知）
                    else if (isFirst)
                    {
                        // 先驱突破
                        string pioneerFullTitle = DSEventTexts.GetPioneerFullTitle(actorName, nextTier);
                        string pioneerHistoryTitle = DSEventTexts.GetPioneerHistoryTitle(actorName, nextTier);
                        string pioneerHistoryDesc = DSEventTexts.GetPioneerHistoryDesc(actorName, nextTier, tierName);

                        // v0.40.6：虫族 → 紫色（走 WorldTip 颜色参数，文本标签不生效）
                        DSNotificationManager.NotifyInfo(pioneerFullTitle, ZergColor(actor));
                        DSEventManager.RecordEvent(
                            DSEventType.Breakthrough,
                            pioneerHistoryTitle,
                            pioneerHistoryDesc,
                            Code.Realm.TitleSuffixManager.GetBaseName(actor),
                            ActorDataAccessor.GetData(actor).id, nextTier, actor, true);
                    }
                    else if (nextTier >= 8)
                    {
                        // 普通突破（8阶及以上）
                        string breakthroughDesc = DSEventTexts.GetBreakthroughDesc(nextTier);
                        string epilogue = UILocalization.Get("Divine_" + nextTier + "_epilogue");
                        if (string.IsNullOrEmpty(epilogue) || epilogue == "Divine_" + nextTier + "_epilogue") epilogue = null;

                        string historyTitle = string.Format(UILocalization.Get("notify_breakthrough"), actorName, nextTier, tierName);
                        string historyDesc = breakthroughDesc;
                        if (!string.IsNullOrEmpty(epilogue))
                        {
                            string formattedEpilogue = string.Format(epilogue, actorName);
                            historyDesc += "\n" + formattedEpilogue;
                        }

                        DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("notify_breakthrough"), actorName, nextTier, tierName), ZergColor(actor));
                        DSEventManager.RecordEvent(
                            DSEventType.Breakthrough,
                            historyTitle,
                            historyDesc,
                            Code.Realm.TitleSuffixManager.GetBaseName(actor),
                            ActorDataAccessor.GetData(actor).id, nextTier, actor, true);
                    }
                }
                catch (Exception e)
                {
                    DSDebug.Warning($"深度觉醒突破通知失败: {e.Message}");
                }

                return BreakthroughResult.Success;
            }
            else
            {
                // ============================================================
                //  突破失败惩罚（高境界惩罚更重）
                // ============================================================
                
                // 1. 失控指数大幅上涨
                CultivationData.SetTurbulence(actor,
                    CultivationData.GetTurbulence(actor) + 15f + nextTier * 2f);
                
                // 2. 触发能力失控（攻击+50%，防御-50%，持续3年）
                DSStatusManager.AddOutOfControl(actor);
                
                // 3. 深度觉醒经验清零
                CultivationData.SetEnlightenmentExp(actor, 0f);
                
                // 4. 寿命减少（高境界减少更多）
                try
                {
                    float lifespanLoss = nextTier * 2f; // 每阶减少2年寿命
                    // 使用反射访问actor.data字段（因为data字段是private/protected）
                    var dataField = actor.GetType().GetField("data",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (dataField != null)
                    {
                        object actorData = dataField.GetValue(actor);
                        if (actorData != null)
                        {
                            // 尝试通过反射减少寿命
                            try
                            {
                                var lifespanField = actorData.GetType().GetField("lifespan",
                                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                                if (lifespanField != null)
                                {
                                    float currentLifespan = (float)lifespanField.GetValue(actorData);
                                    lifespanField.SetValue(actorData, Mathf.Max(1f, currentLifespan - lifespanLoss));
                                }
                            }
                            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                
                // 5. 基因损伤状态（修炼速度-50%，进阶成功率-50%，持续10年）
                // 高境界突破失败时添加基因损伤状态
                if (nextTier >= 5)
                {
                    DSStatusManager.AddFoundationDamaged(actor);
                }
                
                // 6. 能量损失（损失一定比例的超能能量）
                try
                {
                    float currentEnergy = CultivationData.GetEnergy(actor);
                    float energyLossRate = Mathf.Min(0.5f, 0.1f + nextTier * 0.03f); // 1阶损失13%，12阶损失46%
                    CultivationData.SetEnergy(actor, currentEnergy * (1f - energyLossRate));
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                
                // 7. 基因亲和降低（临时降低基因亲和，影响修炼速度）
                try
                {
                    // 基因亲和降低通过基因损伤状态间接实现
                    // 这里可以添加额外的基因亲和降低逻辑
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                
                // 8. 基因崩溃率（接入GE公式，基因能量越高，崩溃率越高，崩溃即死亡）
                try
                {
                    float geneCollapseRate = Code.Core.GeneEnergyCalculator.GetGeneCollapseRate(actor);
                    if (UnityEngine.Random.value <= geneCollapseRate)
                    {
                        // 基因崩溃：基因序列彻底崩溃，单位无法存活，直接死亡
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破失败时发生基因崩溃，死亡！境界：{nextTier}，崩溃率：{geneCollapseRate:P1}");

                        //  11阶及以上突破失败陨落是重大事件：全局通知 + 历史记录（灾变分类，写历史+中央通知）
                        if (nextTier >= 11)
                        {
                            try
                            {
                                // 基因崩溃记录：标题=崩溃描述（含单位名），描述=收束语（合并，不再独立青色记录）
                                Code.Core.DSEventManager.RecordEvent(
                                    Code.Core.DSEventType.Disaster,
                                    string.Format(UILocalization.Get("judge_gene_collapse_desc"), Code.Realm.TitleSuffixManager.GetBaseName(actor), nextTier),
                                    UILocalization.Get("gene_collapse_epilogue"),
                                    Code.Realm.TitleSuffixManager.GetBaseName(actor),
                                    Code.Data.ActorDataAccessor.GetData(actor) != null ? Code.Data.ActorDataAccessor.GetData(actor).id : 0L,
                                    nextTier, actor);
                            }
                            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 基因崩溃记录异常: " + dsEx.Message); }
                        }
                        
                        // 直接导致单位死亡
                        try
                        {
                            // WorldBox中单位死亡的方式：设置健康值为0或调用die方法
                            // 使用反射访问actor.data字段（因为data字段是private/protected）
                            var dataField = actor.GetType().GetField("data",
                                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                            if (dataField != null)
                            {
                                object actorData = dataField.GetValue(actor);
                                if (actorData != null)
                                {
                                    // 设置健康值为0（0.51.x 公开 API）
                                    try
                                    {
                                        actor.setHealth(0);
                                    }
                                    catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                                }
                            }
                            // 调用死亡方法（如果存在）
                            try
                            {
                                var dieMethod = actor.GetType().GetMethod("die", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                                if (dieMethod != null)
                                {
                                    dieMethod.Invoke(actor, null);
                                }
                            }
                            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                        }
                        catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                        
                        // 基因崩溃后直接返回，不再执行其他惩罚
                        return BreakthroughResult.Fail_GeneCollapse;
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                
                return BreakthroughResult.Fail_Enlightenment;
            }
        }

        /// <summary>获取指定境界的存活数量（用缓存）</summary>
        public static void PlayBreakthroughAscension(Actor actor, int tier) { RealmBreakthroughFx.PlayBreakthroughAscension(actor, tier); }
    }
}
