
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

        public static bool CanBreakthrough(Actor actor, out BreakthroughResult failReason)
        {
            failReason = BreakthroughResult.Invalid;
            if (actor == null || !actor.isAlive()) return false;

            if (CultivationData.IsLifetimeBanned(actor))
            {
                failReason = BreakthroughResult.Fail_LifetimeBanned;
                return false;
            }

            int currentTier = CultivationData.GetRealmTier(actor);
            if (currentTier <= 0)
            {
                failReason = BreakthroughResult.Invalid;
                return false;
            }

            int nextTier = currentTier + 1;
            if (nextTier > 13)
            {
                failReason = BreakthroughResult.AlreadyMax;
                return false;
            }

            if (GeneCultivationConfig.MaxBreakthroughTier > 0 && nextTier > GeneCultivationConfig.MaxBreakthroughTier)
            {
                failReason = BreakthroughResult.Fail_TierCap;
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 受配置阶位上限（{GeneCultivationConfig.MaxBreakthroughTier}阶）限制，无法突破到 {nextTier} 阶");
                return false;
            }

            if (nextTier == 12 && !VanillaIntegration.HasEnoughFaithForGodhood(actor))
            {
                failReason = BreakthroughResult.Fail_AscensionLocked;
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 信仰不足（{CultivationData.GetFaith(actor):F0}/{GeneCultivationConfig.GodhoodFaithThreshold:F0}），无法突破真神级");
                return false;
            }

            if (nextTier == 13 && !TraitManager.CanAscendToGod(actor))
            {
                failReason = BreakthroughResult.Fail_AscensionLocked;
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成神条件未满足（需≥12个基因、失控<50、深度觉醒经验≥500000），无法成神");
                return false;
            }

            if (nextTier >= 10 && !EnsureTierSlot(nextTier, actor))
            {
                failReason = BreakthroughResult.Fail_AscensionLocked;
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.GetTierName(nextTier)}名额已满且无法腾出位置，{actor.getName()} 无法突破");
                return false;
            }

            if (CultivationData.GetEnergy(actor) < _qiThresholds[nextTier])
            {
                failReason = BreakthroughResult.Fail_Qi;
                return false;
            }

            if (!CultivationData.HasCompleteMastery(actor))
            {
                failReason = BreakthroughResult.Fail_Mastery;
                return false;
            }


            if (CultivationData.GetTurbulence(actor) >= 70f)
            {
                failReason = BreakthroughResult.Fail_Turbulence;
                return false;
            }

            if (nextTier >= 8 && CultivationData.GetEnlightenmentExp(actor) < 20000f)
            {
                failReason = BreakthroughResult.Fail_Enlightenment;
                return false;
            }

            if (nextTier >= 10 && CultivationData.GetEnlightenmentExp(actor) < 80000f)
            {
                failReason = BreakthroughResult.Fail_Enlightenment;
                return false;
            }
            if (nextTier >= 12 && CultivationData.GetEnlightenmentExp(actor) < 300000f)
            {
                failReason = BreakthroughResult.Fail_Enlightenment;
                return false;
            }

            int essenceCount = Code.Realm.Genome.GenomeEffects.GetGroupGeneCount(actor, 0, 0);

            int requiredEssence = 0;
            if (nextTier >= 7) { requiredEssence = 2; }
            if (nextTier >= 8) { requiredEssence = 3; }
            if (nextTier >= 9) { requiredEssence = 4; }
            if (nextTier >= 10) { requiredEssence = 5; }
            if (nextTier >= 11) { requiredEssence = 7; }
            if (nextTier >= 12) { requiredEssence = 10; }
            if (nextTier >= 13) { requiredEssence = 15; }

            if (essenceCount < requiredEssence)
            {
                failReason = BreakthroughResult.Fail_GeneGraph;
                return false;
            }

            failReason = BreakthroughResult.Success;
            return true;
        }


        public static BreakthroughResult DoBreakthrough(Actor actor)
        {
            if (!CanBreakthrough(actor, out var reason))
                return reason;

            int nextTier = CultivationData.GetRealmTier(actor) + 1;
            int currentTier = nextTier - 1;

            float riskChance = GetBreakthroughRiskChance(nextTier, CultivationData.GetTurbulence(actor));

            float eraBreakBonus = Code.Core.GeneEnergyCalculator.GetEraBreakthroughBonus();
            if (eraBreakBonus > 0f) riskChance = Mathf.Max(0f, riskChance - eraBreakBonus);

            if (RealmFeatures.HasTrueGodInWorld() && currentTier <= 9)
            {
                riskChance -= 0.05f;
            }

            riskChance = Mathf.Clamp(riskChance, 0.03f, 0.95f);

            if (UnityEngine.Random.value < riskChance)
            {
                float currentTurb = CultivationData.GetTurbulence(actor);
                float currentEnergy = CultivationData.GetEnergy(actor);
                float currentMastery = CultivationData.GetMastery(actor);

                if (nextTier <= 5)
                {
                    CultivationData.SetTurbulence(actor, currentTurb + 15f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.7f);
                }
                else if (nextTier <= 9)
                {
                    CultivationData.SetTurbulence(actor, currentTurb + 30f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.5f);
                    CultivationData.SetMastery(actor, Mathf.Max(0f, currentMastery - 15f));
                }
                else if (nextTier <= 12)
                {
                    CultivationData.SetTurbulence(actor, currentTurb + 50f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.3f);
                    CultivationData.SetMastery(actor, Mathf.Max(0f, currentMastery - 30f));
                    if (UnityEngine.Random.value <= 0.30f && nextTier > 1)
                    {
                        int fallenTier = nextTier - 2;
                        CultivationData.SetRealmTier(actor, fallenTier);
                        TraitManager.SetRealmTrait(actor, fallenTier);
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破失败导致境界跌落至{fallenTier}阶！");
                    }
                }
                else
                {
                    CultivationData.SetTurbulence(actor, currentTurb + 80f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.1f);
                    float enlightExp = CultivationData.GetEnlightenmentExp(actor);
                    CultivationData.SetEnlightenmentExp(actor, enlightExp * 0.3f);
                    if (UnityEngine.Random.value <= 0.50f && nextTier > 1)
                    {
                        int fallenTier = nextTier - 2;
                        CultivationData.SetRealmTier(actor, fallenTier);
                        TraitManager.SetRealmTrait(actor, fallenTier);
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 超神突破失败导致境界跌落至{fallenTier}阶！");
                    }
                    if (UnityEngine.Random.value <= 0.20f)
                    {
                        try { actor.dieSimpleNone(); } catch { }
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 超神突破失败·天谴死亡！");
                        return BreakthroughResult.Fail_Risk;
                    }
                }

                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破到{nextTier}阶失败！惩罚按境界阶梯式加重");
                return BreakthroughResult.Fail_Risk;
            }

            CultivationData.SetRealmTier(actor, nextTier);
                try { Code.Combat.Fx.CombatFxDirector.BreakthroughCeremony(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { Code.Compat.ZergEvolution.TryEvolve(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            TraitManager.SetRealmTrait(actor, nextTier);
            RealmFeatures.ApplyAllRealmFeaturesUpTo(actor, nextTier);

            try { if (CultivationData.GetSectRank(actor) > 0) CultivationData.AddSectContribution(actor, 100f); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoBreakthrough 组织贡献异常: " + dsEx.Message); }

            RealmEvents.OnBreakthrough(actor, nextTier);

            try { Code.Core.GeneMutationSystem.MutateOnBreakthrough(actor, nextTier); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoBreakthrough 异常: " + dsEx.Message); }

            VanillaInteractionManager.GrantVanillaTraitsForRealm(actor, nextTier);

            VanillaInteractionManager.ApplyLifespanBonus(actor, nextTier);

            CultivationData.ResetMasteryOnBreakthrough(actor);

            GrantTierLinkedStatusTraits(actor, nextTier);

            GrantAnimalIntelligence(actor, nextTier);

            if (nextTier >= 12) HandleTrueGodCoronation(actor);
            if (nextTier >= 13) HandleOvergodBirth(actor);

            if (nextTier < 13)
            {
                try
                {
                bool isFirst = CheckAndRecordPioneer(actor, nextTier);
                string tierName = UILocalization.GetTierName(nextTier);

                if (isFirst)
                {
                    string pioneerFullTitle = DSEventTexts.GetPioneerFullTitle(TitleSuffixManager.ExtractBaseName(actor.getName()), nextTier);
                    string pioneerHistoryTitle = DSEventTexts.GetPioneerHistoryTitle(TitleSuffixManager.ExtractBaseName(actor.getName()), nextTier);
                    string pioneerHistoryDesc = DSEventTexts.GetPioneerHistoryDesc(TitleSuffixManager.ExtractBaseName(actor.getName()), nextTier, tierName);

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
                    string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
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
                    DSDebug.Warning($"先驱/突破通知失败: {e.Message}");
                }
            }


            DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成功突破到{nextTier}阶 {UILocalization.GetTierName(nextTier)}！");
            PlayBreakthroughAscension(actor, nextTier);
            return BreakthroughResult.Success;
        }

        /// <summary>
        /// 调试/演出用：绕过突破条件与失败概率，直接升一阶并强制播放完整突破演出。
        /// 供调试面板“强制突破”按钮使用，保证随时能触发演出观察效果。
        /// </summary>
        public static BreakthroughResult ForceBreakthrough(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return BreakthroughResult.Invalid;
            int currentTier = CultivationData.GetRealmTier(actor);
            if (currentTier <= 0) return BreakthroughResult.Invalid;
            int nextTier = currentTier + 1;
            if (nextTier > 13) return BreakthroughResult.AlreadyMax;

            try
            {
                CultivationData.SetRealmTier(actor, nextTier);
                try { Code.Combat.Fx.CombatFxDirector.BreakthroughCeremony(actor, nextTier, true); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { Code.Compat.ZergEvolution.TryEvolve(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                TraitManager.SetRealmTrait(actor, nextTier);
                RealmFeatures.ApplyAllRealmFeaturesUpTo(actor, nextTier);
                try { if (CultivationData.GetSectRank(actor) > 0) CultivationData.AddSectContribution(actor, 100f); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ForceBreakthrough 组织贡献异常: " + dsEx.Message); }
                RealmEvents.OnBreakthrough(actor, nextTier);
                try { Code.Core.GeneMutationSystem.MutateOnBreakthrough(actor, nextTier); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ForceBreakthrough 异常: " + dsEx.Message); }
                VanillaInteractionManager.GrantVanillaTraitsForRealm(actor, nextTier);
                VanillaInteractionManager.ApplyLifespanBonus(actor, nextTier);
                CultivationData.ResetMasteryOnBreakthrough(actor);
                GrantTierLinkedStatusTraits(actor, nextTier);
                GrantAnimalIntelligence(actor, nextTier);
                if (nextTier >= 12) HandleTrueGodCoronation(actor);
                if (nextTier >= 13) HandleOvergodBirth(actor);
                PlayBreakthroughAscension(actor, nextTier, true);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 强制突破到{nextTier}阶 {UILocalization.GetTierName(nextTier)}！");
                return BreakthroughResult.Success;
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] ForceBreakthrough 失败: {e.Message}");
                return BreakthroughResult.Invalid;
            }
        }

        public static void DemoteActor(Actor actor, int targetTier)
        {
            if (actor == null) return;
            try
            {
                int currentTier = CultivationData.GetRealmTier(actor);
                if (currentTier < 11) return;
                if (targetTier < 10) targetTier = 10;

                Code.Core.DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 阶位回退：{currentTier}阶 -> {targetTier}阶");

                CultivationData.SetRealmTier(actor, targetTier, allowBigJump: true);
                TraitManager.SetRealmTrait(actor, targetTier);

                try { TitleSuffixManager.UpdateTitleSuffix(actor); } catch { }

                try
                {
                    string tierName = UILocalization.GetTierName(targetTier);
                    string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
                    DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("judge_demote_notify"), actorName, targetTier, tierName));
                    DSEventManager.RecordEvent(
                        DSEventType.Warning,
                        string.Format(UILocalization.Get("judge_demote_title"), actorName, targetTier, tierName),
                        string.Format(UILocalization.Get("judge_demote_desc"), actorName, targetTier, tierName),
                        actorName, ActorDataAccessor.GetData(actor).id, targetTier, actor, true);
                }
                catch (Exception e) { DSDebug.Warning($"[GeneCultivation] DemoteActor 事件记录异常: {e.Message}"); }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] DemoteActor 异常: {e.Message}");
            }
        }


        private static void GrantAnimalIntelligence(Actor actor, int tier)
        {
            if (actor == null) return;

            try
            {
                if (AnnualTickManager.IsHumanoidCivilized(actor)) return;

                if (tier >= 3 && !actor.hasTrait("civilized"))
                {
                    actor.addTrait("civilized", false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到{tier}阶，超能开启高级脑功能区，获得文明化特质！");
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 动物开启智慧失败: {e.Message}");
            }
        }


        public static float GetBreakthroughRiskChance(int targetTier, float turbulence)
        {
            float baseRisk = 0.08f;
            if (targetTier >= 4) baseRisk = 0.18f;
            if (targetTier >= 7) baseRisk = 0.35f;
            if (targetTier >= 10) baseRisk = 0.55f;
            if (targetTier >= 12) baseRisk = 0.70f;
            if (targetTier >= 13) baseRisk = 0.85f;

            float turbulenceBonus = (turbulence / 10f) * 0.03f;

            int crowdingBonus = 0;
            if (targetTier >= 8)
            {
                int sameTierCount = RealmTierCounter.AliveCount(targetTier);
                crowdingBonus = sameTierCount * 4;
            }

            return Mathf.Clamp(baseRisk + turbulenceBonus + crowdingBonus / 100f, 0f, 0.95f);
        }

        private static void GrantTierLinkedStatusTraits(Actor actor, int tier)
        {
            if (actor == null) return;

            try
            {
                if (tier >= 2 && !actor.hasTrait(TraitManager.STATUS_ENERGY_SHIELD))
                {
                    actor.addTrait(TraitManager.STATUS_ENERGY_SHIELD, false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到2阶，获得永久特质：能量护盾");
                }

                if (tier >= 3 && !actor.hasTrait(TraitManager.STATUS_BODY_BOOST))
                {
                    actor.addTrait(TraitManager.STATUS_BODY_BOOST, false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到3阶，获得永久特质：身体强化");
                }

                if (tier >= 7 && !actor.hasTrait(TraitManager.STATUS_ENERGY_WEAPON))
                {
                    actor.addTrait(TraitManager.STATUS_ENERGY_WEAPON, false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到7阶，获得永久特质：能量武器");
                }

                if (tier >= 11)
                {
            Code.Data.CultivationData.EnsureCustomDataInitialized(actor);
                    ActorDataAccessor.GetData(actor).custom_data_string["ds_sanctuary_avatar"] = "true";
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到{tier}阶，登神化身标记");
                }

                if (tier >= 13 && !actor.hasTrait(TraitManager.STATUS_DIVINE_BLESSING))
                {
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到真神，可孕育神眷从属者");
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 授予境界挂钩状态特质失败: {e.Message}");
            }
        }


    }
}
