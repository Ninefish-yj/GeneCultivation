
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Data;
using Code.Sect;
using Code.Traits;
using Code.UI;
using UnityEngine;

namespace Code.Realm
{
    public static partial class RealmJudge
    {

        public static bool CanBreakthrough(Actor actor, out BreakthroughResult failReason)
        {
            failReason = EvaluateBreakthrough(actor);
            RecordBreakthroughOutcome(actor, failReason);
            return failReason == BreakthroughResult.Success;
        }

        /// <summary>
        /// 突破条件纯判定（无副作用登记）：按固定顺序返回首个未满足的个人门槛原因。
        /// 境界上限：nextTier &gt; 品质×综合天赋上限（RealmTalentLimit）→ Fail_TalentCap。
        /// </summary>
        private static BreakthroughResult EvaluateBreakthrough(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return BreakthroughResult.Invalid;

            if (CultivationData.IsLifetimeBanned(actor)) return BreakthroughResult.Fail_LifetimeBanned;

            int currentTier = CultivationData.GetRealmTier(actor);
            if (currentTier <= 0) return BreakthroughResult.Invalid;

            int nextTier = currentTier + 1;
            if (nextTier > 13) return BreakthroughResult.AlreadyMax;

            if (GeneCultivationConfig.MaxBreakthroughTier > 0 && nextTier > GeneCultivationConfig.MaxBreakthroughTier)
            {
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 受配置阶位上限（{GeneCultivationConfig.MaxBreakthroughTier}阶）限制，无法突破到 {nextTier} 阶");
                return BreakthroughResult.Fail_TierCap;
            }

            TalentCapBreakdown talent = EvaluateTalentCap(actor);
            if (nextTier > talent.Cap)
            {
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 天赋上限已至（品质 {talent.QualityGrade} +{talent.QualityTier} / 悟性 +{talent.IntelligenceBonus} / 基因 +{talent.GeneHeritageBonus} / 感悟 +{talent.EnlightenmentBonus} / 特质 +{talent.TraitBonus} → 上限 {talent.Cap} 阶），无法突破到 {nextTier} 阶");
                return BreakthroughResult.Fail_TalentCap;
            }

            if (nextTier == 12 && !VanillaIntegration.HasEnoughFaithForGodhood(actor))
            {
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 信仰不足（{CultivationData.GetFaith(actor):F0}/{GeneCultivationConfig.GodhoodFaithThreshold:F0}），无法突破真神级");
                return BreakthroughResult.Fail_Faith;
            }

            if (nextTier == 13 && !TraitManager.CanAscendToGod(actor))
            {
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成神条件未满足（需≥12个基因、失控<50、深度觉醒经验≥500000），无法成神");
                return BreakthroughResult.Fail_Godhood;
            }

            if (nextTier >= 10 && !EnsureTierSlot(nextTier, actor))
            {
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.GetTierName(nextTier)}名额已满且无法腾出位置，{actor.getName()} 无法突破");
                return BreakthroughResult.Fail_TierSlot;
            }

            if (CultivationData.GetEnergy(actor) < _qiThresholds[nextTier]) return BreakthroughResult.Fail_Qi;

            if (!CultivationData.HasCompleteMastery(actor)) return BreakthroughResult.Fail_Mastery;

            if (CultivationData.GetTurbulence(actor) >= 70f) return BreakthroughResult.Fail_Turbulence;

            if (nextTier >= 8 && CultivationData.GetEnlightenmentExp(actor) < 20000f) return BreakthroughResult.Fail_Enlightenment;

            if (nextTier >= 10 && CultivationData.GetEnlightenmentExp(actor) < 80000f) return BreakthroughResult.Fail_Enlightenment;

            if (nextTier >= 12 && CultivationData.GetEnlightenmentExp(actor) < 300000f) return BreakthroughResult.Fail_Enlightenment;

            int geneCount = Code.Realm.Genome.GenomeEffects.GetGeneCount(actor);

            int requiredGenes = 0;
            if (nextTier >= 7) { requiredGenes = 2; }
            if (nextTier >= 8) { requiredGenes = 3; }
            if (nextTier >= 9) { requiredGenes = 4; }
            if (nextTier >= 10) { requiredGenes = 5; }
            if (nextTier >= 11) { requiredGenes = 7; }
            if (nextTier >= 12) { requiredGenes = 10; }
            if (nextTier >= 13) { requiredGenes = 15; }

            if (geneCount < requiredGenes) return BreakthroughResult.Fail_GeneGraph;

            return BreakthroughResult.Success;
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

            // 组织等级全员风险减免；贡献兑换护道（不兑换则不影响原有概率数值）
            riskChance -= SectPromotion.GetLevelBreakthroughReduction(actor);
            float riskSpent;
            riskChance = SectPromotion.ApplyRiskSupport(actor, riskChance, out riskSpent);
            riskChance = Mathf.Clamp(riskChance, 0.03f, 0.95f);

            if (UnityEngine.Random.value < riskChance)
            {
                float currentTurb = CultivationData.GetTurbulence(actor);
                float currentEnergy = CultivationData.GetEnergy(actor);
                float currentMastery = CultivationData.GetMastery(actor);
                bool dropped = false;
                bool died = false;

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
                        dropped = true;
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破失败，降至{UILocalization.GetTierName(fallenTier)}！");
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
                        dropped = true;
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 超神突破失败，降至{UILocalization.GetTierName(fallenTier)}！");
                    }
                    if (UnityEngine.Random.value <= 0.20f)
                    {
                        died = true;
                        Code.Core.Safe.Run("RealmJudge", () => { actor.dieSimpleNone(); });
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破{UILocalization.GetTierName(nextTier)}时身亡！");
                    }
                }

                RecordRiskFailure(actor, nextTier, dropped, died);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破至{UILocalization.GetTierName(nextTier)}失败！");
                return BreakthroughResult.Fail_Risk;
            }

            CultivationData.SetRealmTier(actor, nextTier);
                Code.Core.Safe.Run("RealmJudge", () => { Code.Compat.ZergEvolution.TryEvolve(actor, nextTier); });
            TraitManager.SetRealmTrait(actor, nextTier);
            RealmFeatures.ApplyAllRealmFeaturesUpTo(actor, nextTier);

            Code.Core.Safe.Run("RealmJudge", () => { if (CultivationData.GetSectRank(actor) > 0) CultivationData.AddSectContribution(actor, 100f); });
            Code.Core.Safe.Run("RealmJudge", () => { SectPromotion.OnBreakthroughSuccess(actor); });

            RealmEvents.OnBreakthrough(actor, nextTier);

            Code.Core.Safe.Run("RealmJudge", () => { Code.Core.GeneMutationSystem.MutateOnBreakthrough(actor, nextTier); });
            Code.Core.Safe.Run("RealmJudge", () => { Code.Realm.Genome.GeneRegulationSystem.OnBreakthrough(actor, nextTier); });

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
                    string historyTitle = string.Format(UILocalization.Get("notify_breakthrough"), actorName, tierName);
                    string historyDesc = breakthroughDesc;
                    if (!string.IsNullOrEmpty(epilogue))
                    {
                        string formattedEpilogue = string.Format(epilogue, actorName);
                        historyDesc += "\n" + formattedEpilogue;
                    }
                    DSNotificationManager.NotifyInfo(historyTitle, ZergColor(actor));
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        historyTitle,
                        historyDesc,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, nextTier, actor, true);
                }
                else
                {
                    // 普通 2~7 阶突破：只入历史，不弹顶条（计数沿用境界落档时的增量，避免重复统计）。
                    string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
                    string historyTitle = string.Format(UILocalization.Get("notify_breakthrough"), actorName, tierName);
                    string historyDesc = DSEventTexts.GetBreakthroughDesc(nextTier);
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        historyTitle,
                        historyDesc,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, nextTier, actor,
                        suppressNotification: true,
                        bumpGlobalCounter: false);
                }
                }
                catch (Exception e)
                { Code.Core.Safe.Report("RealmJudge", e); }
            }


            DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成功突破至{UILocalization.GetTierName(nextTier)}！");
            return BreakthroughResult.Success;
        }

        /// <summary>
        /// 风险失败一次性事件：按实际后果（能量损失 / 降级 / 死亡）记录历史 + 轻量顶条；
        /// 不常驻 RealmUnitFeedback 受限位。仅在风险分支实际触发时调用，同年同单位同后果去重，不随 tick 重复登记。
        /// </summary>
        private static void RecordRiskFailure(Actor actor, int targetTier, bool dropped, bool died)
        {
            try
            {
                if (actor == null) return;
                var actorData = ActorDataAccessor.GetData(actor);
                long actorId = actorData != null ? actorData.id : 0L;
                int year = World.world != null ? (int)(World.world.getCurWorldTime() / 365.0) : 0;

                RiskFailKind kind = RiskFailureClassifier.Classify(dropped, died);
                if (!_riskFailureDedupe.TryRecord(actorId, year, kind)) return;

                string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
                string tierName = UILocalization.GetTierName(targetTier);
                // 降级时以实际写入的等级为准。死亡优先时无需再读取单位数据。
                string finalName = kind == RiskFailKind.Demotion
                    ? UILocalization.GetTierName(CultivationData.GetRealmTier(actor))
                    : null;
                string title = string.Format(UILocalization.Get(RiskFailureClassifier.TitleKey(kind)), actorName, tierName, finalName);
                string desc = string.Format(UILocalization.Get(RiskFailureClassifier.DescKey(kind)), actorName, tierName, finalName);

                // 轻量顶条（NotifyInfo 级，与既有突破顶条同习惯）；历史归入「基因突破」分组，不走全局 Major 播报。
                DSNotificationManager.NotifyInfo(title, ZergColor(actor));
                DSEventManager.RecordEvent(
                    DSEventType.Warning,
                    title,
                    desc,
                    Code.Realm.TitleSuffixManager.GetBaseName(actor),
                    actorId, targetTier, actor,
                    suppressNotification: true,
                    historyCategory: "Breakthrough",
                    bumpGlobalCounter: false);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        /// <summary>
        /// 调试用：绕过突破条件与失败概率，直接升一阶。
        /// 供调试面板“强制突破”按钮使用，便于快速把单位推到高阶观察机制表现。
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
                Code.Core.Safe.Run("RealmJudge", () => { Code.Compat.ZergEvolution.TryEvolve(actor, nextTier); });
                TraitManager.SetRealmTrait(actor, nextTier);
                RealmFeatures.ApplyAllRealmFeaturesUpTo(actor, nextTier);
                Code.Core.Safe.Run("RealmJudge", () => { if (CultivationData.GetSectRank(actor) > 0) CultivationData.AddSectContribution(actor, 100f); });
                Code.Core.Safe.Run("RealmJudge", () => { SectPromotion.OnBreakthroughSuccess(actor); });
                RealmEvents.OnBreakthrough(actor, nextTier);
                Code.Core.Safe.Run("RealmJudge", () => { Code.Core.GeneMutationSystem.MutateOnBreakthrough(actor, nextTier); });
                Code.Core.Safe.Run("RealmJudge", () => { Code.Realm.Genome.GeneRegulationSystem.OnBreakthrough(actor, nextTier); });
                VanillaInteractionManager.GrantVanillaTraitsForRealm(actor, nextTier);
                VanillaInteractionManager.ApplyLifespanBonus(actor, nextTier);
                CultivationData.ResetMasteryOnBreakthrough(actor);
                GrantTierLinkedStatusTraits(actor, nextTier);
                GrantAnimalIntelligence(actor, nextTier);
                if (nextTier >= 12) HandleTrueGodCoronation(actor);
                if (nextTier >= 13) HandleOvergodBirth(actor);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 强制突破至{UILocalization.GetTierName(nextTier)}！");
                return BreakthroughResult.Success;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("RealmJudge", e);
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

                Code.Core.Safe.Run("RealmJudge", () => { TitleSuffixManager.UpdateTitleSuffix(actor); });

                try
                {
                    string tierName = UILocalization.GetTierName(targetTier);
                    string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
                    // 个人级状态提示：不走全局 NotifyInfo，记录日志并由单位面板展示当前境界。
                    DSDebug.Verbose(string.Format(UILocalization.Get("judge_demote_notify"), actorName, tierName));
                    DSEventManager.RecordEvent(
                        DSEventType.Warning,
                        string.Format(UILocalization.Get("judge_demote_title"), actorName, tierName),
                        string.Format(UILocalization.Get("judge_demote_desc"), actorName, tierName),
                        actorName, ActorDataAccessor.GetData(actor).id, targetTier, actor, true);
                }
                catch (Exception e) { Code.Core.Safe.Report("RealmJudge", e); }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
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
            { Code.Core.Safe.Report("RealmJudge", e); }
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
            { Code.Core.Safe.Report("RealmJudge", e); }
        }


    }
}
