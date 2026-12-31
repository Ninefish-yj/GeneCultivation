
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

        public static bool CanAwaken(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return false;
            if (actor.isSapient()) return true;
            if (actor.isAnimal()) return Code.Core.GeneCultivationConfig.EnableAnimalAwakening;
            if (Code.Compat.ZergCompat.AllowAwaken(actor)) return true;
            return false;
        }

        public static bool AwakenMortal(Actor actor)
        {
            if (actor == null || !actor.isAlive())
            {
                DSDebug.Warning("[GeneCultivation] AwakenMortal: actor为null或已死亡");
                return false;
            }
            if (!CanAwaken(actor))
            {
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: {actor.getName()}不是可修炼生物（船/树/石/建筑等），拒绝觉醒");
                return false;
            }
            if (CultivationData.IsAscended(actor))
            {
                DSDebug.Warning($"[GeneCultivation] AwakenMortal: {actor.getName()}已经是超能者");
                return false;
            }

            try
            {
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 开始觉醒 {actor.getName()}");

        int startTier = 1;
        Code.Core.Safe.Run("RealmJudge", () => { startTier = Code.Compat.ZergEvolution.InitialTierFor(actor); });
        CultivationData.SetRealmTier(actor, startTier);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 设置境界=1成功");

                CultivationData.SetEnergy(actor, _qiThresholds[1]);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 设置超能能量={_qiThresholds[1]}成功");


                TraitManager.SetRealmTrait(actor, 1);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 设置境界特质成功");


                CultivationData.SetMastery(actor, 0f);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 初始化能力掌控度成功");
                CultivationData.UnlockElement(actor, "gene_cell_division");
                CultivationData.SetAwakened(actor, true);

                try
                {
                    var codexEntry = Code.Realm.AbilityCodex.AbilityCodexAffinity.RollForActor(actor);
                    if (codexEntry != null)
                        Code.Core.DSDebug.Verbose("[GeneCultivation] " + actor.getName() + " 觉醒超能=" + codexEntry.Name);
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }

                try
                {
                    CultivationData.UnlockGene(actor, ElementDef.SuperGeneId);
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }

                try
                {
                    if (!actor.hasTrait(TraitManager.TIER_AWAKENED_HEART))
                        actor.addTrait(TraitManager.TIER_AWAKENED_HEART, false);
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }

                if (UnityEngine.Random.value <= 0.05f)
                {
                    var bonusElements = ElementDef.AllElements.Where(e => e.Period <= 6 && e.Id != "gene_cell_division" && !CultivationData.IsElementUnlocked(actor, e.Id)).ToList();
                    if (bonusElements != null && bonusElements.Count > 0)
                    {
                        int bonusIndex = 0;
                        try
                        {
                            bonusIndex = UnityEngine.Random.Range(0, bonusElements.Count);
                        }
                        catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }
                        var bonusElement = bonusElements[bonusIndex];
                        CultivationData.UnlockElement(actor, bonusElement.Id);
                        DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 天赋异禀！额外获得基因={bonusElement.NameZh}({bonusElement.Id})");
                    }
                }

                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 基因觉醒，基因觉醒成功");

                GeneLinkageSystem.RefreshLinkageCaches(actor);

                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: {actor.getName()}觉醒成功！");

                try
                {
                    int awakenYear = World.world != null ? (int)(World.world.getCurWorldTime() / 365.0) : 0;
                    CultivationData.SetAwakeningYear(actor, awakenYear);
                    DSGlobalStats.IncrementAwakeningCount();
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }

                try
                {
                    bool isFirstAwakened = CheckAndRecordPioneer(actor, 1);
                    if (isFirstAwakened)
                    {
                        string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
                        string tierName = UILocalization.GetTierName(1);
                        DSNotificationManager.NotifyInfo(
                            DSEventTexts.GetPioneerFullTitle(actorName, 1), ZergColor(actor));
                        DSEventManager.RecordEvent(
                            DSEventType.Breakthrough,
                            DSEventTexts.GetPioneerHistoryTitle(actorName, 1),
                            DSEventTexts.GetPioneerHistoryDesc(actorName, 1, tierName),
                            Code.Realm.TitleSuffixManager.GetBaseName(actor),
                            ActorDataAccessor.GetData(actor).id, 1, actor);
                        DSDebug.Verbose("[GeneCultivation] " + actorName + " 成为世界首位超能者！");
                    }
                    else
                    {
                        // 普通觉醒：只入历史，不弹顶条（计数沿用 L113 的手动增量，避免重复统计）。
                        string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
                        string historyTitle = string.Format(UILocalization.Get("awakening_normal_title"), actorName);
                        string historyDesc = string.Format(UILocalization.Get("awakening_normal_desc"), actorName);
                        DSEventManager.RecordEvent(
                            DSEventType.Awakening,
                            historyTitle,
                            historyDesc,
                            Code.Realm.TitleSuffixManager.GetBaseName(actor),
                            ActorDataAccessor.GetData(actor).id, 1, actor,
                            suppressNotification: true,
                            bumpGlobalCounter: false);
                    }
                }
                catch (Exception e)
                { Code.Core.Safe.Report("RealmJudge", e); }

                return true;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("RealmJudge", e);
                return false;
            }
        }

    }
}
