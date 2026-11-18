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
        // ============================================================
        //  凡人觉醒
        // ============================================================

        /// <summary>
        /// 觉醒资格判定：仅智慧生物（isSapient）或（开启动物觉醒时）动物可修炼。
        /// 船、树、石、建筑等非生物单位（unit_other / 非动物非智慧）一律排除，
        /// 防止出现"船也能修炼突破获得境界称号"的异常。
        /// </summary>
        public static bool CanAwaken(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return false;
            if (actor.isSapient()) return true; // 智慧生物（人类/精灵/矮人等文明种族）
            if (actor.isAnimal()) return Code.Core.GeneCultivationConfig.EnableAnimalAwakening; // 动物受配置控制
            // v0.28.44：虫族（Zerg 模组）单位视为可修炼生物，受独立开关控制
            if (Code.Compat.ZergCompat.AllowAwaken(actor)) return true;
            return false; // 船/树/石/建筑等非生物单位
        }

        /// <summary>
        /// 凡人觉醒为觉醒超能者。由年度Tick按概率触发。
        /// 觉醒时随机锁定超能体系（终身不可更换），初始化1阶能力掌控度。
        /// </summary>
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

        // v0.28.45：虫族按当前种族推断初始阶位（幼虫 1 阶、雷兽 12 阶……）
        int startTier = 1;
        try { startTier = Code.Compat.ZergEvolution.InitialTierFor(actor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        CultivationData.SetRealmTier(actor, startTier);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 设置境界=1成功");

                CultivationData.SetEnergy(actor, _qiThresholds[1]);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 设置超能能量={_qiThresholds[1]}成功");

                // 天赋异禀：极低概率（5%）额外随机获得一个基因（觉醒第二基因）
                // 该基因所属染色体决定超神纪元效果（若此人日后成神）

                // 同步Trait（境界特质，体系只存在元数据中，不授予特质）
                TraitManager.SetRealmTrait(actor, 1);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 设置境界特质成功");

                // 超能体系已由基因系统取代（无独立体系概念与特质）

                //  现代超能体系：觉醒时初始化能力掌控度为0
                //  替代原来的"掌握1阶全套印记"逻辑
                //  掌控度通过使用境界技能和年度修炼提升，达到100才能突破
                CultivationData.SetMastery(actor, 0f);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 初始化能力掌控度成功");
                //  设定：基因觉醒必须是修炼的起点，100%获得基因基因（elem_gene，生命染色体第1表达层级，一切超能的根源）
                // 基因系统：觉醒时获得主控基因，后续通过修炼获得更多基因
                CultivationData.UnlockElement(actor, "gene_cell_division");
                CultivationData.SetAwakened(actor, true);

                // 三系统联动·觉醒定相（v0.17.0 新增，不影响现有觉醒流程）：
                // 桥A：读原版基因（亚种 nucleus 染色体，只读）同步染色体亲和/标签亲和 → custom_data
                // 桥C：按亲和加权分配元素系超能（ds_prototype，终身锁定）；觉醒即通知玩家
                try
                {
                    Code.Realm.Prototype.GeneAffinityBridge.SyncAffinities(actor);
                    string newProto = Code.Realm.Prototype.GeneAffinityBridge.RollPrototype(actor);
                    if (!string.IsNullOrEmpty(newProto))
                    {
                        var protoDef = Code.Realm.Prototype.PrototypeRegistry.Get(newProto);
                        if (protoDef != null)
                        {
                            // v0.18.96 觉醒不再全局播报（凡人觉醒不构成世界事件，避免刷屏）
                            Code.Core.DSDebug.Verbose("[GeneCultivation] " + actor.getName() + " 觉醒超能=" + protoDef.NameZh);
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 觉醒定相异常: " + dsEx.Message); }

                // v0.26.17 超能基因（SRC-α 超能基因）：觉醒定相 = 本源条件显现，1 阶觉醒即自动解锁
                try
                {
                    CultivationData.UnlockGene(actor, ElementDef.SuperSourceGeneId);
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 超能基因觉醒解锁异常: " + dsEx.Message); }

                // 觉醒之心：基因觉醒的标志特质（v0.15.0 起由觉醒流程授予，不再随 9 阶境界自动发放）
                try
                {
                    if (!actor.hasTrait(TraitManager.TIER_AWAKENED_HEART))
                        actor.addTrait(TraitManager.TIER_AWAKENED_HEART, false);
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] AwakenMortal 觉醒之心授予异常: " + dsEx.Message); }

                // 极低概率额外获得随机基因（天赋异禀，5%）
                // v0.17.0 起按桥A染色体亲和加权：原版基因亲和高的染色体优先获得基因（遗传底材→觉醒倾向）
                if (UnityEngine.Random.value <= 0.05f)
                {
                    var bonusElements = ElementDef.AllElements.Where(e => e.Period <= 6 && e.Id != "gene_cell_division" && !CultivationData.IsElementUnlocked(actor, e.Id)).ToList();
                    if (bonusElements != null && bonusElements.Count > 0)
                    {
                        int bonusIndex = 0;
                        try
                        {
                            // 均匀随机（染色体亲和已废弃）
                            bonusIndex = UnityEngine.Random.Range(0, bonusElements.Count);
                        }
                        catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 天赋异禀随机异常: " + dsEx.Message); bonusIndex = UnityEngine.Random.Range(0, bonusElements.Count); }
                        var bonusElement = bonusElements[bonusIndex];
                        CultivationData.UnlockElement(actor, bonusElement.Id);
                        DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 天赋异禀！额外获得基因={bonusElement.NameZh}({bonusElement.Id})");
                    }
                }

                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 基因觉醒，基因觉醒成功");

                // 检查基因连锁效果（v0.47.9：用缓存版单趟计算，避免这里再分配一份连锁列表）
                GeneLinkageSystem.RefreshLinkageCaches(actor);

                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: {actor.getName()}觉醒成功！");

                //  统计钩子：记录觉醒年份 + 全局觉醒计数
                try
                {
                    int awakenYear = World.world != null ? (int)(World.world.getCurWorldTime() / 365.0) : 0;
                    CultivationData.SetAwakeningYear(actor, awakenYear);
                    DSGlobalStats.IncrementAwakeningCount();
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] AwakenMortal 异常: " + dsEx.Message); }

                //  先驱者记录：第一个超能者（1阶）也要记录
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
                }
                catch (Exception e)
                {
                    DSDebug.Warning("首位超能者记录失败: " + e.Message);
                }

                // v0.27.36 觉醒升级动画：基因觉醒（1阶初醒金柱）
                PlayBreakthroughAscension(actor, 1);

                return true;
            }
            catch (Exception e)
            {
                DSDebug.Error($"[GeneCultivation] AwakenMortal异常: {actor.getName()}, {e.Message}\n{e.StackTrace}");
                return false;
            }
        }

    }
}
