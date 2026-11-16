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
        //  晋升条件判定（三大硬性条件，文档9.4节）
        // ============================================================

        /// <summary>
        /// 检查是否满足晋升到下一阶的六大条件（现代超能体系）：
        /// 1. 超能能量达到该阶门槛（指数增长）
        /// 2. 能力掌控度达到100%（通过使用境界技能和年度修炼提升）
        /// 3. 基因图谱当前境界核心节点全部解锁（分支节点为可选强化）
        /// 4. 失控指数 < 70（失控过高无法稳定突破）
        /// 5. 8阶以上需要深度觉醒经验 >= 100
        /// 额外限制：13阶超神级基于基因系统判定
        /// </summary>
        public static bool CanBreakthrough(Actor actor, out BreakthroughResult failReason)
        {
            failReason = BreakthroughResult.Invalid;
            if (actor == null || !actor.isAlive()) return false;

            // 终身禁赛：同阶挑战逃跑过的单位不能再突破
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

            // 条件：突破到12阶（真神级）必须有足够信仰（至少200个信徒）
            if (nextTier == 12 && !VanillaIntegration.HasEnoughFaithForGodhood(actor))
            {
                failReason = BreakthroughResult.Fail_AscensionLocked;
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 信仰不足（需至少200个信徒），无法突破真神级");
                return false;
            }

            //  成神可能性判定：突破到13阶（超神级）需要满足基因成神条件
            // 每个基因同级，不需要真理基因
            if (nextTier == 13 && !TraitManager.CanAscendToGod(actor))
            {
                failReason = BreakthroughResult.Fail_AscensionLocked;
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成神条件未满足（需≥12个基因、失控<50、深度觉醒经验≥500000），无法成神");
                return false;
            }

            // 高位阶名额限制：使徒级(10阶)最多64人，登神级(11阶)最多16人，真神级(12阶)最多7人，超神级(13阶)最多3人
            // 弱肉强食：名额已满时，后来者挑战上位，随机击杀一个同阶单位腾出位置
            if (nextTier >= 10 && !EnsureTierSlot(nextTier, actor))
            {
                failReason = BreakthroughResult.Fail_AscensionLocked;
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.GetTierName(nextTier)}名额已满且无法腾出位置，{actor.getName()} 无法突破");
                return false;
            }

            // 条件1：超能能量达标
            if (CultivationData.GetEnergy(actor) < _qiThresholds[nextTier])
            {
                failReason = BreakthroughResult.Fail_Qi;
                return false;
            }

            // 条件2：能力掌控度达到100（现代超能体系，替代印记）
            //  通过使用境界技能和年度修炼提升掌控度
            if (!CultivationData.HasCompleteMastery(actor))
            {
                failReason = BreakthroughResult.Fail_Mastery;
                return false;
            }

            // 条件2.5：基因图谱核心节点解锁——v0.41.1 已移除该条件（方案B：不再限制基因数量）

            // 条件3：失控指数 < 70（失控过高无法稳定突破）
            if (CultivationData.GetTurbulence(actor) >= 70f)
            {
                failReason = BreakthroughResult.Fail_Turbulence;
                return false;
            }

            // 条件4：高阶突破需要深度觉醒经验（8阶以上）
            // v0.19.16 高难度：8阶5万、10阶20万、12阶100万（原5千/3万/20万）
            if (nextTier >= 8 && CultivationData.GetEnlightenmentExp(actor) < 20000f)   // v0.32.2：5万→2万
            {
                failReason = BreakthroughResult.Fail_Enlightenment;
                return false;
            }

            //  条件5：高境界突破门槛增加（10阶以上）
            // 10阶以上：深度觉醒>=200000
            if (nextTier >= 10 && CultivationData.GetEnlightenmentExp(actor) < 80000f)   // v0.32.2：20万→8万
            {
                failReason = BreakthroughResult.Fail_Enlightenment;
                return false;
            }
            // 12阶以上：深度觉醒>=1000000
            if (nextTier >= 12 && CultivationData.GetEnlightenmentExp(actor) < 300000f)   // v0.32.2：100万→30万
            {
                failReason = BreakthroughResult.Fail_Enlightenment;
                return false;
            }

            //  条件6：本质+机制基因分布要求（新基因组系统核心）
            // 基因是随机挂载的，正规突破要求本质和机制都要有足够数量（不能偏科）
            int essenceCount = Code.Realm.Genome.GenomeEffects.GetGroupGeneCount(actor, 0, 0);   // 本质基因数量
            int mechanismCount = Code.Realm.Genome.GenomeEffects.GetGroupGeneCount(actor, 1, 0); // 机制基因数量

            int requiredEssence = 0;
            int requiredMechanism = 0;
            if (nextTier >= 7) { requiredEssence = 2; requiredMechanism = 1; }
            if (nextTier >= 8) { requiredEssence = 3; requiredMechanism = 2; }
            if (nextTier >= 9) { requiredEssence = 4; requiredMechanism = 3; }
            if (nextTier >= 10) { requiredEssence = 5; requiredMechanism = 4; }
            if (nextTier >= 11) { requiredEssence = 7; requiredMechanism = 5; }
            if (nextTier >= 12) { requiredEssence = 10; requiredMechanism = 7; }
            if (nextTier >= 13) { requiredEssence = 15; requiredMechanism = 10; }

            if (essenceCount < requiredEssence || mechanismCount < requiredMechanism)
            {
                failReason = BreakthroughResult.Fail_GeneGraph;
                return false;
            }

            failReason = BreakthroughResult.Success;
            return true;
        }

        // ============================================================
        //  突破执行
        // ============================================================

        /// <summary>执行正规突破（满足三大硬性条件后调用）</summary>
        public static BreakthroughResult DoBreakthrough(Actor actor)
        {
            if (!CanBreakthrough(actor, out var reason))
                return reason;

            int nextTier = CultivationData.GetRealmTier(actor) + 1;
            int currentTier = nextTier - 1;

            //  突破风险判定（现代超能体系特色）
            // 境界越高，突破风险越大；失控指数越高，失败概率越大
            float riskChance = GetBreakthroughRiskChance(nextTier, CultivationData.GetTurbulence(actor));

            //  纪元突破加成：真神/超神纪元的主宰染色体降低全球突破失败率（幅度3%~10%）
            float eraBreakBonus = Code.Core.GeneEnergyCalculator.GetEraBreakthroughBonus();
            if (eraBreakBonus > 0f) riskChance = Mathf.Max(0f, riskChance - eraBreakBonus);

            //  13阶超神级全局影响：全球超能者突破成功率+5%（风险-5%），仅对9阶以下生效（高阶突破不应被真神光环大幅稀释难度）
            if (RealmFeatures.HasTrueGodInWorld() && currentTier <= 9)
            {
                riskChance -= 0.05f;
            }

            riskChance = Mathf.Clamp(riskChance, 0.03f, 0.95f); // v0.19.16 最低3%失败率，最高95%

            if (UnityEngine.Random.value < riskChance)
            {
                //  突破失败惩罚（v0.19.16 阶梯式加重：高阶失败九死一生）
                float currentTurb = CultivationData.GetTurbulence(actor);
                float currentEnergy = CultivationData.GetEnergy(actor);
                float currentMastery = CultivationData.GetMastery(actor);

                if (nextTier <= 5)
                {
                    // 低阶（1-5）：失控+15，能量-30%
                    CultivationData.SetTurbulence(actor, currentTurb + 15f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.7f);
                }
                else if (nextTier <= 9)
                {
                    // 中阶（6-9）：失控+30，能量-50%，掌控度-15
                    CultivationData.SetTurbulence(actor, currentTurb + 30f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.5f);
                    CultivationData.SetMastery(actor, Mathf.Max(0f, currentMastery - 15f));
                }
                else if (nextTier <= 12)
                {
                    // 高阶（10-12）：失控+50，能量-70%，掌控度-30，30%概率境界跌落
                    CultivationData.SetTurbulence(actor, currentTurb + 50f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.3f);
                    CultivationData.SetMastery(actor, Mathf.Max(0f, currentMastery - 30f));
                    if (UnityEngine.Random.value <= 0.30f && nextTier > 1)
                    {
                        // 30%概率境界跌落（原10%）
                        int fallenTier = nextTier - 2;
                        CultivationData.SetRealmTier(actor, fallenTier);
                        TraitManager.SetRealmTrait(actor, fallenTier);
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破失败导致境界跌落至{fallenTier}阶！");
                    }
                }
                else
                {
                    // 13阶（超神级）：失控+80，能量-90%，深度觉醒-70%，50%概率掉阶，20%概率死亡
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
                        // 20%概率突破失败死亡（逆天而行遭天谴）
                        try { actor.dieSimpleNone(); } catch { }
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 超神突破失败·天谴死亡！");
                        return BreakthroughResult.Fail_Risk;
                    }
                }

                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破到{nextTier}阶失败！惩罚按境界阶梯式加重");
                return BreakthroughResult.Fail_Risk;
            }

            // 突破成功
            CultivationData.SetRealmTier(actor, nextTier);
                // v0.28.34：突破成功 → 四档晋升演出（纯视觉，不改数据）
                try { Code.Combat.Fx.CombatFxDirector.BreakthroughCeremony(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.45：虫族突破 → 原地换种族（保留名字与修炼数据）
                try { Code.Compat.ZergEvolution.TryEvolve(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            TraitManager.SetRealmTrait(actor, nextTier);
            // 立即应用境界特性：补全从1阶到新阶位的所有机制（跳阶突破不遗漏中间阶位）
            RealmFeatures.ApplyAllRealmFeaturesUpTo(actor, nextTier);

            //  组织贡献：突破境界额外+100
            try { if (CultivationData.GetSectRank(actor) > 0) CultivationData.AddSectContribution(actor, 100f); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoBreakthrough 组织贡献异常: " + dsEx.Message); }

            //  触发境界突破事件（天劫、异象、全局效果等）
            RealmEvents.OnBreakthrough(actor, nextTier);

            //  基因突变：突破境界时大概率发生基因突变（消耗能量）
            try { Code.Core.GeneMutationSystem.MutateOnBreakthrough(actor, nextTier); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoBreakthrough 异常: " + dsEx.Message); }

            //  原版深度交互：突破成功后授予对应境界的原版特质（strong/fast/smart/blessed等）
            VanillaInteractionManager.GrantVanillaTraitsForRealm(actor, nextTier);

            //  寿命加成：高境界超能者寿命更长（基因优化带来的寿命延长）
            VanillaInteractionManager.ApplyLifespanBonus(actor, nextTier);

            //  现代超能体系：突破后重置能力掌控度为0（开始掌握新境界的能力）
            //  替代原来的"自动掌握印记"逻辑
            CultivationData.ResetMasteryOnBreakthrough(actor);

            //  境界挂钩状态特质自动授予（关键修复：之前缺少这个互动）
            GrantTierLinkedStatusTraits(actor, nextTier);

            //  境界技能授予：每阶突破掌握对应超能状态（之前技能注册了但无人授予，形同虚设）
            DSStatusManager.AddTierAbility(actor, nextTier);

            //  动物开启智慧：非智慧生物达到3阶（强化者）后自动获得高级脑功能区·文明化特质
            // 现代超能体系特色：超能可以让动物开启高级脑功能区，变成智慧生物
            GrantAnimalIntelligence(actor, nextTier);

            //  真神诞生：统一处理（跨存档+立教+纪元+通知）
            if (nextTier >= 12) HandleTrueGodCoronation(actor);   // 12阶真神加冕
            if (nextTier >= 13) HandleOvergodBirth(actor);       // 13阶超神诞生（纪元/通知）

            //  先驱记录 + 突破通知（13阶超神级已单独处理，此处跳过13阶避免双重记录；重大境界分支已删除，10/11阶走普通突破格式）
            if (nextTier < 13)
            {
                try
                {
                bool isFirst = CheckAndRecordPioneer(actor, nextTier);
                string tierName = UILocalization.GetTierName(nextTier);

                if (isFirst)
                {
                    // 先驱（任意阶首个突破者，使用DSEventTexts文案管理器）
                    string pioneerFullTitle = DSEventTexts.GetPioneerFullTitle(TitleSuffixManager.ExtractBaseName(actor.getName()), nextTier);
                    string pioneerHistoryTitle = DSEventTexts.GetPioneerHistoryTitle(TitleSuffixManager.ExtractBaseName(actor.getName()), nextTier);
                    string pioneerHistoryDesc = DSEventTexts.GetPioneerHistoryDesc(TitleSuffixManager.ExtractBaseName(actor.getName()), nextTier, tierName);

                    // v0.40.6：虫族 → 紫色（走 WorldTip 颜色参数，文本标签不生效）
                    DSNotificationManager.NotifyInfo(pioneerFullTitle, ZergColor(actor));
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        pioneerHistoryTitle,
                        pioneerHistoryDesc,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, nextTier, actor, true); // suppressNotification：已手动弹过短通知，避免RecordEvent用历史标题补发长中央大字
                    // 播放突破音乐（如果安装了God's Gramophone模组）
                }
                else if (nextTier >= 8)
                {
                    // 普通突破（非先驱）：只有8阶及以上才有全局通知和历史记录
                    // 历史记录格式：标题=单位名+突破境界，描述=突破功能描述+收束语（合并显示）
                    string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
                    string breakthroughDesc = DSEventTexts.GetBreakthroughDesc(nextTier);
                    string epilogue = UILocalization.Get("Divine_" + nextTier + "_epilogue");
                    if (string.IsNullOrEmpty(epilogue) || epilogue == "Divine_" + nextTier + "_epilogue") epilogue = null;
                    // 历史记录标题：单位名 突破到X阶 境界名
                    string historyTitle = string.Format(UILocalization.Get("notify_breakthrough"), actorName, nextTier, tierName);
                    string historyDesc = breakthroughDesc;
                    if (!string.IsNullOrEmpty(epilogue))
                    {
                        string formattedEpilogue = string.Format(epilogue, actorName);
                        historyDesc += "\n" + formattedEpilogue;
                    }
                    // 全局通知：称号-名字 突破到X阶 境界名（不含功能描述）
                    DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("notify_breakthrough"), actorName, nextTier, tierName), ZergColor(actor));
                    // 历史记录
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        historyTitle,
                        historyDesc,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, nextTier, actor, true); // suppressNotification：已手动弹过短通知，避免RecordEvent用合并长标题补发中央大字
                }
                // 8阶以下的普通突破不做全局通知和历史记录
                }
                catch (Exception e)
                {
                    DSDebug.Warning($"先驱/突破通知失败: {e.Message}");
                }
            }

            //  种族升华（4阶方碑进化/11阶登神升华）统一在 CultivationData.SetTier 中处理，
            //   覆盖正常突破、调试设阶等所有境界变化路径，避免重复调用

            DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成功突破到{nextTier}阶 {UILocalization.GetTierName(nextTier)}！");
            // v0.27.36 大境界突破升级动画（按境界名五级演出）
            PlayBreakthroughAscension(actor, nextTier);
            return BreakthroughResult.Success;
        }

        /// <summary>
        /// 阶位回退（席位争夺机制）：只有登神级（11阶）及以上才允许回退，
        /// 回退一阶释放席位。挑战失败逃跑等场景由战斗协程调用。
        /// </summary>
        public static void DemoteActor(Actor actor, int targetTier)
        {
            if (actor == null) return;
            try
            {
                int currentTier = CultivationData.GetRealmTier(actor);
                // 只有登神级及以上才能回退，且回退目标不能低于10阶（使徒级）
                if (currentTier < 11) return;
                if (targetTier < 10) targetTier = 10;

                Code.Core.DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 阶位回退：{currentTier}阶 -> {targetTier}阶");

                // 设置境界 + 更新特质
                CultivationData.SetRealmTier(actor, targetTier, allowBigJump: true);
                TraitManager.SetRealmTrait(actor, targetTier);

                // 移除高阶技能状态
                try { DSStatusManager.RemoveTierAbilities(actor, currentTier); } catch (Exception e) { DSDebug.Warning($"[GeneCultivation] DemoteActor 移除技能异常: {e.Message}"); }

                // 更新称号
                try { TitleSuffixManager.UpdateTitleSuffix(actor); } catch { }

                // 记录事件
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


        /// <summary>动物开启智慧：非智慧生物达到3阶后通过超能获得高级脑功能区（civilized文明化特质）</summary>
        /// <remarks>
        /// 现代超能体系特色：超能可以让动物开启高级脑功能区，变成智慧生物。
        /// 注意：intelligent/smart/genius 是智力程度特质，不是脑功能区特质；
        /// 真正的高级脑功能区是 civilized（文明化）特质，让非智慧种族能使用工具、建立文明。
        /// </remarks>
        private static void GrantAnimalIntelligence(Actor actor, int tier)
        {
            if (actor == null) return;

            try
            {
                // 已经是智慧生物（种族有脑属性或已有civilized特质）
                if (AnnualTickManager.IsHumanoidCivilized(actor)) return;

                // 3阶（强化者）：超能开启高级脑功能区，获得civilized（文明化）特质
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

        /// <summary>高境界（8阶+）突破后追加史诗收束记录（已改为合并进主记录描述，本方法已删除）</summary>

        /// <summary>计算突破失败概率（现代超能体系特色）</summary>
        public static float GetBreakthroughRiskChance(int targetTier, float turbulence)
        {
            // v0.19.16 突破风险：高阶突破九死一生
            // 1-3阶8%，4-6阶18%，7-9阶35%，10-11阶55%，12阶70%，13阶85%（原最高仅20%）
            float baseRisk = 0.08f;
            if (targetTier >= 4) baseRisk = 0.18f;
            if (targetTier >= 7) baseRisk = 0.35f;
            if (targetTier >= 10) baseRisk = 0.55f;
            if (targetTier >= 12) baseRisk = 0.70f;
            if (targetTier >= 13) baseRisk = 0.85f;

            // 失控指数加成：每10点失控增加3%失败概率（原2%）
            float turbulenceBonus = (turbulence / 10f) * 0.03f;

            // 后期制约：同境界存活者越多，突破到该境界的失败概率越大（8阶+生效）
            // 突破到X阶时看当前存活X阶单位数，每多一个失败概率+4%（原2%）
            int crowdingBonus = 0;
            if (targetTier >= 8)
            {
                int sameTierCount = RealmTierCounter.AliveCount(targetTier);
                crowdingBonus = sameTierCount * 4;
            }

            return Mathf.Clamp(baseRisk + turbulenceBonus + crowdingBonus / 100f, 0f, 0.95f);
        }

        /// <summary>统计世界上存活且境界恰好为指定境界的超能者数量</summary>
        private static void GrantTierLinkedStatusTraits(Actor actor, int tier)
        {
            if (actor == null) return;

            try
            {
                // === Buff技能改为被动特质（达到对应境界自动获得，永久生效）===
                // 2阶共振者：能量护盾（防御大增）
                if (tier >= 2 && !actor.hasTrait(TraitManager.STATUS_ENERGY_SHIELD))
                {
                    actor.addTrait(TraitManager.STATUS_ENERGY_SHIELD, false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到2阶，获得永久特质：能量护盾");
                }

                // 3阶强化者：身体强化（攻击速度大增）
                if (tier >= 3 && !actor.hasTrait(TraitManager.STATUS_BODY_BOOST))
                {
                    actor.addTrait(TraitManager.STATUS_BODY_BOOST, false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到3阶，获得永久特质：身体强化");
                }

                // 7阶具象者：能量武器（攻击射程大增）
                if (tier >= 7 && !actor.hasTrait(TraitManager.STATUS_ENERGY_WEAPON))
                {
                    actor.addTrait(TraitManager.STATUS_ENERGY_WEAPON, false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到7阶，获得永久特质：能量武器");
                }

                // 11阶登神级：登神化身标记存储在元数据中（境界特质已有属性加成）
                if (tier >= 11)
                {
            Code.Data.CultivationData.EnsureCustomDataInitialized(actor);
                    ActorDataAccessor.GetData(actor).custom_data_string["ds_sanctuary_avatar"] = "true";
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到{tier}阶，登神化身标记");
                }

                // 12阶真神级：维度投影标记存储在元数据中（境界特质已有属性加成）
                if (tier >= 12)
                {
            Code.Data.CultivationData.EnsureCustomDataInitialized(actor);
                    ActorDataAccessor.GetData(actor).custom_data_string["ds_divine_projection"] = "true";
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到{tier}阶，维度投影标记");
                }

                // 13阶超神级：神眷状态特质（特殊，真神可以孕育神眷，这里只标记能力）
                if (tier >= 13 && !actor.hasTrait(TraitManager.STATUS_DIVINE_BLESSING))
                {
                    // 注意：神眷是真神孕育的从属者，不是真神自己的状态
                    // 这里不授予真神神眷特质，只记录日志
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到真神，可孕育神眷从属者");
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 授予境界挂钩状态特质失败: {e.Message}");
            }
        }

        // ============================================================
        //  深度觉醒突破（无完整能力掌控度时的低成功率突破）
        // ============================================================

        /// <summary>
        /// 深度觉醒突破：无完整能力掌控度时可尝试，阶位越高成功率越低。
        /// 前置：超能能量达标 + 失控指数<70（能力掌控度条件豁免）。
        /// 成功：境界+1，自动提升能力掌控度。失败：失控指数大幅上涨，随机能力掌控度下降。
        /// </summary>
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

        public static BreakthroughResult DoEnlightenmentBreakthrough(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return BreakthroughResult.Invalid;

            // 终身禁赛：同阶挑战逃跑过的单位不能再突破
            if (CultivationData.IsLifetimeBanned(actor)) return BreakthroughResult.Fail_LifetimeBanned;

            int currentTier = CultivationData.GetRealmTier(actor);
            if (currentTier <= 0) return BreakthroughResult.Invalid;

            int nextTier = currentTier + 1;
            if (nextTier > 13) return BreakthroughResult.AlreadyMax;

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
