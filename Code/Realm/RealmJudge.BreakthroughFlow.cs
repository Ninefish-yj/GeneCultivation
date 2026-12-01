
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
        public static BreakthroughResult TryBreakthrough(Actor actor, bool enlightenment = false)
        {
            if (enlightenment)
                return DoEnlightenmentBreakthrough(actor);
            else
                return DoBreakthrough(actor);
        }

        public static BreakthroughResult DoEnlightenmentBreakthrough(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return BreakthroughResult.Invalid;

            if (CultivationData.IsLifetimeBanned(actor)) return BreakthroughResult.Fail_LifetimeBanned;

            int currentTier = CultivationData.GetRealmTier(actor);
            if (currentTier <= 0) return BreakthroughResult.Invalid;

            int nextTier = currentTier + 1;
            if (nextTier > 13) return BreakthroughResult.AlreadyMax;

            if (GeneCultivationConfig.MaxBreakthroughTier > 0 && nextTier > GeneCultivationConfig.MaxBreakthroughTier)
                return BreakthroughResult.Fail_TierCap;

            if (nextTier >= 11) return BreakthroughResult.Fail_Enlightenment;

            if (nextTier == 13 && !TraitManager.CanAscendToGod(actor))
            {
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成神条件未满足（需≥12个基因、失控<50、深度觉醒经验≥500000），无法成神");
                return BreakthroughResult.Fail_AscensionLocked;
            }

            if (CultivationData.GetEnergy(actor) < _qiThresholds[nextTier]) return BreakthroughResult.Fail_Qi;
            if (CultivationData.GetTurbulence(actor) >= 70f) return BreakthroughResult.Fail_Turbulence;

            if (nextTier >= 10 && !EnsureTierSlot(nextTier, actor))
            {
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.GetTierName(nextTier)}名额已满且无法腾出位置，{actor.getName()} 无法通过深度觉醒突破");
                return BreakthroughResult.Fail_AscensionLocked;
            }

float[] successRates = { 0f, 0.70f, 0.60f, 0.50f, 0.40f, 0.32f, 0.25f, 0.20f, 0.15f, 0.10f, 0.07f, 0.05f, 0.03f, 0.02f };
float successRate = (nextTier >= 0 && nextTier < successRates.Length) ? successRates[nextTier] : 0.02f;
            successRate += Mathf.Min(0.15f, CultivationData.GetEnlightenmentExp(actor) / 10000f);

            try
            {
                float geBreakthroughBonus = Code.Core.GeneEnergyCalculator.GetBreakthroughBonus(actor);
                successRate += geBreakthroughBonus;
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }

            try
            {
                int elemCount = CultivationData.GetUnlockedElements(actor)?.Count ?? 0;
                if (elemCount <= 2) successRate += 0.05f;
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }

            try
            {
                float turbulence = CultivationData.GetTurbulence(actor);
                if (turbulence < 30f) successRate += 0.05f;
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }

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

            successRate = Mathf.Clamp(successRate, 0.01f, 0.90f);

            if (UnityEngine.Random.value <= successRate)
            {
                CultivationData.SetRealmTier(actor, nextTier);
                try { Code.Combat.Fx.CombatFxDirector.BreakthroughCeremony(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { Code.Compat.ZergEvolution.TryEvolve(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                TraitManager.SetRealmTrait(actor, nextTier);
                RealmFeatures.ApplyAllRealmFeaturesUpTo(actor, nextTier);
                CultivationData.SetEnlightenmentExp(actor, 0f);
                CultivationData.SetEnlightenmentDuration(actor, 10f);
                try { if (CultivationData.GetSectRank(actor) > 0) CultivationData.AddSectContribution(actor, 100f); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 组织贡献异常: " + dsEx.Message); }

                try
                {
                    string tierName = UILocalization.GetTierName(nextTier);
                    string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());

                    bool isFirst = CheckAndRecordPioneer(actor, nextTier);

                    if (nextTier >= 12) HandleTrueGodCoronation(actor);
            if (nextTier >= 13) HandleOvergodBirth(actor);
                    else if (isFirst)
                    {
                        string pioneerFullTitle = DSEventTexts.GetPioneerFullTitle(actorName, nextTier);
                        string pioneerHistoryTitle = DSEventTexts.GetPioneerHistoryTitle(actorName, nextTier);
                        string pioneerHistoryDesc = DSEventTexts.GetPioneerHistoryDesc(actorName, nextTier, tierName);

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

                CultivationData.SetTurbulence(actor,
                    CultivationData.GetTurbulence(actor) + 15f + nextTier * 2f);

                DSStatusManager.AddOutOfControl(actor);

                CultivationData.SetEnlightenmentExp(actor, 0f);

                try
                {
                    float lifespanLoss = nextTier * 2f;
                    var dataField = actor.GetType().GetField("data",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (dataField != null)
                    {
                        object actorData = dataField.GetValue(actor);
                        if (actorData != null)
                        {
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

                if (nextTier >= 5)
                {
                    DSStatusManager.AddFoundationDamaged(actor);
                }

                try
                {
                    float currentEnergy = CultivationData.GetEnergy(actor);
                    float energyLossRate = Mathf.Min(0.5f, 0.1f + nextTier * 0.03f);
                    CultivationData.SetEnergy(actor, currentEnergy * (1f - energyLossRate));
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }

                try
                {
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }

                try
                {
                    float geneCollapseRate = Code.Core.GeneEnergyCalculator.GetGeneCollapseRate(actor);
                    if (UnityEngine.Random.value <= geneCollapseRate)
                    {
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破失败时发生基因崩溃，死亡！境界：{nextTier}，崩溃率：{geneCollapseRate:P1}");

                        if (nextTier >= 11)
                        {
                            try
                            {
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

                        try
                        {
                            var dataField = actor.GetType().GetField("data",
                                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                            if (dataField != null)
                            {
                                object actorData = dataField.GetValue(actor);
                                if (actorData != null)
                                {
                                    try
                                    {
                                        actor.setHealth(0);
                                    }
                                    catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                                }
                            }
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

                        return BreakthroughResult.Fail_GeneCollapse;
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }

                return BreakthroughResult.Fail_Enlightenment;
            }
        }

        public static void PlayBreakthroughAscension(Actor actor, int tier, bool force = false) { RealmBreakthroughFx.PlayBreakthroughAscension(actor, tier, force); }
    }
}
