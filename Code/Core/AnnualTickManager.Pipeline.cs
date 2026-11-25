// ============================================================
// 文件: AnnualTickManager.Pipeline.cs
// 职责: AnnualTickManager 的 年度全局分帧管线（v0.48.0 机械拆分）
// ============================================================

using System;
using Code;
using Code.UI;
using Code.Core;
using System.Collections.Generic;
using Code.Data;
using Code.Realm;
using Code.Traits;
using UnityEngine;
using HarmonyLib;
using Code.Dimension;
using Code.Sect;
using Code.Combat.Fx;

namespace Code.Core
{
    public static partial class AnnualTickManager
    {
        // ============================================================
        //  v0.47.11：年度全局结算「分帧管线」
        //
        //  原实现把 7 个步骤塞在同一次调用里（实测单帧 20~40ms，觉醒大时上百 ms）。
        //  现在触发时只做节流/去重并标记"这一年的活待做"，由 AnnualTickDriver 每帧
        //  按预算执行一个步骤：单帧最多几毫秒，年度工作在若干帧内平滑完成。
        // ============================================================
        private enum AnnualStep
        {
            None = 0,
            Misc,
            Awaken,
            Lava,
            ProtoEvo,
            Enqueue,
            Disaster,
            Tail,
            Done,
        }

        private static AnnualStep _annualStep = AnnualStep.None;
        private static int _annualStepYear;
        private static int _annualRestartYears;   // 管线进行中又到来的年度触发数（做完一轮后补做）

        /// <summary>是否还有年度步骤待执行</summary>
        public static bool HasPendingAnnualSteps => _annualStep != AnnualStep.None && _annualStep != AnnualStep.Done;

        /// <summary>当前年度管线步骤序号（调试用）</summary>
        public static int AnnualStepIndex => (int)_annualStep;

        internal static void ExecuteGlobalAnnualSettlement(bool force = false)
        {
            // v0.47.0：入口耗时归因（现在只包含节流/去重，真正的活由管线分摊）
            long perfT0 = PerfMeter.Begin();
            try { BeginGlobalAnnualSettlement(force); }
            finally { PerfMeter.End(PerfMeter.Section.AnnualGlobal, perfT0); }
        }

        private static void BeginGlobalAnnualSettlement(bool force)
        {
            int year = GetWorldYear();

            // v0.47.12：先过"这次触发到底该不该算一次结算"，再判断管线是否在忙。
            // 否则高倍速下 updateAge 每秒几百次触发，会在管线进行期间不断把"补做年数"顶到上限，
            // 管线一结束就连做 8 年，相当于自己给自己加活。
            if (IsHighSpeed && !force)
            {
                float now = Time.unscaledTime;
                const float settleInterval = 5f;
                if (_lastHighSpeedSettleTime > 0f && now - _lastHighSpeedSettleTime < settleInterval) return;
                _lastHighSpeedSettleTime = now;
            }
            else
            {
                if (!force && year >= 0 && _globalSettledYear == year) return;
            }

            // 上一年度的活还没做完：记下"完成后补做几年"（最多补 3 年），避免步骤交错或丢年
            if (HasPendingAnnualSteps)
            {
                if (_annualRestartYears < 3) _annualRestartYears++;
                return;
            }

            if (year >= 0) _globalSettledYear = year;

            _annualStepYear = year;
            _annualStep = AnnualStep.Misc;
            _annualRestartYears = 0;
            DSDebug.Verbose($"===== 全局年度结算开始（分帧，第{year}年） =====");
        }

        /// <summary>每帧消费年度步骤（由 AnnualTickDriver 调用）</summary>
        public static void DrainAnnualSteps(float pMsBudget)
        {
            if (!HasPendingAnnualSteps) return;
            float start = Time.realtimeSinceStartup;
            float budgetSec = Mathf.Max(0.5f, pMsBudget) * 0.001f;
            while (HasPendingAnnualSteps)
            {
                RunAnnualStep(_annualStep);
                if (Time.realtimeSinceStartup - start >= budgetSec) break;
            }
        }

        private static void RunAnnualStep(AnnualStep step)
        {
            try
            {
                switch (step)
                {
                    case AnnualStep.Misc: StepMisc(); break;
                    case AnnualStep.Awaken: StepAwaken(); break;
                    case AnnualStep.Lava: StepLava(); break;
                    case AnnualStep.ProtoEvo: StepProtoEvo(); break;
                    case AnnualStep.Enqueue: StepEnqueue(); break;
                    case AnnualStep.Disaster: StepDisaster(); break;
                    case AnnualStep.Tail: StepTail(); break;
                }
            }
            catch (Exception e)
            {
                DSDebug.Error($"全局年度结算步骤 {step} 异常: {e.Message}\n{e.StackTrace}");
            }

            _annualStep = NextStep(step);
            if (_annualStep == AnnualStep.Done)
            {
                DSDebug.Verbose($"===== 全局年度结算完成，活跃超能者={_activeCultivatorIds.Count} =====");
                if (_annualRestartYears > 0)
                {
                    // 结算期间又来过年度触发：立刻做下一年的（仍按步骤分摊）
                    _annualRestartYears--;
                    _annualStepYear = GetWorldYear();
                    _annualStep = AnnualStep.Misc;
                }
                else
                {
                    _annualStep = AnnualStep.None;
                }
            }
        }

        private static AnnualStep NextStep(AnnualStep step)
        {
            switch (step)
            {
                case AnnualStep.Misc: return AnnualStep.Awaken;
                case AnnualStep.Awaken: return AnnualStep.Lava;
                case AnnualStep.Lava: return AnnualStep.ProtoEvo;
                case AnnualStep.ProtoEvo: return AnnualStep.Enqueue;
                case AnnualStep.Enqueue: return AnnualStep.Disaster;
                case AnnualStep.Disaster: return AnnualStep.Tail;
                default: return AnnualStep.Done;
            }
        }

        // ---- 各步骤实现（从原来的整段结算拆出，顺序与语义保持不变） ----

        private static void StepMisc()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                // 清理失效ID + 补充注册新单位的死亡回调
                CleanupInactiveCultivators();
                Events.EventHooks.CheckAndHookNewActors();

                // 动态真神纪元检查当前主宰是否存活，陨落则纪元更迭
                try { CheckDominatorAlive(); } catch (Exception e) { DSDebug.Warning($"主宰存活检查异常: {e.Message}"); }

                // 战乱+地形破坏失控指数结算
                Events.EventHooks.OnAnnualTick();

                // 神名念诵——登神级单位年度仪式，召唤回归池之神降临（v0.18.86）
                try { Code.Realm.ReligionRecallRite.BackfillAll(); } catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 仪式补齐异常: " + dsEx.Message); }
                        try { Code.Realm.PantheonSummon.AnnualSummonCheck(); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 神名念诵异常: " + dsEx.Message); }
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualMisc, t0); }
        }

        private static void StepAwaken()
        {
            long t0 = PerfMeter.Begin();
            try { AwakenMortals(0.006f); }
            finally { PerfMeter.End(PerfMeter.Section.AnnualAwaken, t0); }
        }

        private static void StepLava()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                // 自家岩浆的自然冷却（否则打完架满图岩浆永远不消）
                try { Code.Combat.DSTerrainDestruction.CoolOldLava(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualLava, t0); }
        }

        private static void StepProtoEvo()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                // 超能进阶（年度自动事件，极低概率，境界+年限门槛）
                try { Code.Realm.AbilityCodex.AbilityCodexEvolution.AnnualSweep(); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 超能进阶年度扫描异常: " + dsEx.Message); }
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualProtoEvo, t0); }
        }

        private static void StepEnqueue()
        {
            int year = _annualStepYear;
            // 活跃超能者年度结算只入队，真正的单位结算由 AnnualTickDriver 每帧按预算消费
            var snapshot = new List<long>(_activeCultivatorIds);
            // 高倍速时分成两组，每年只结算一组，两年轮完一圈
            if (IsHighSpeed && snapshot.Count > 100)
            {
                int group = year % 2; // 0=第一组，1=第二组
                var filtered = new List<long>(snapshot.Count / 2 + 1);
                for (int i = 0; i < snapshot.Count; i++)
                {
                    if ((i % 2) == group) filtered.Add(snapshot[i]);
                }
                snapshot = filtered;
            }
            // 组织清理提到循环外每年一次
            try { Code.Sect.SectManager.CleanupEmptySects(); } catch (Exception) { }
            // 兜底类维护（组织归属/自动收藏/定相补齐）按人口降频——大世界每 3 年做一次
            bool runBackfill = snapshot.Count < 200 || (year % 3 == 0);
            EnqueueUnitSettlement(snapshot, runBackfill);
        }

        private static void StepDisaster()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                // 灾变系统年度结算（天地屏障、虚空裂隙）
                if (Code.Core.GeneCultivationConfig.EnableDisasterSystem) Disaster.DisasterManager.OnAnnualTick();
                // 宏观维度空间年度结算
                Dimension.DimensionRealmManager.OnAnnualTick();
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualDisaster, t0); }
        }

        private static void StepTail()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                // 境界内容系统年度结算（技能冷却、事件、建筑效果）
                // 旧境界技能冷却/怒气结算已移除
                Realm.RealmMechanics.OnAnnualTick(); // 基因化身回收 + 神眷清理
                if (Code.Core.GeneCultivationConfig.EnableRealmEvents) Realm.RealmEvents.OnAnnualTick();
                Realm.TitleSuffixManager.OnAnnualTick(); // v0.33.7：阶位之王年度结算

                // 年度信仰结算（登神级收集信徒贡献的信仰能量）
                Realm.VanillaIntegration.AnnualFaithSettlement();

                // 自动创办组织（高阶无组织超能者有概率自行组建组织）
                AutoFoundSects();

                // v0.59.41：高阶强制入伍（登神级无王国强者归属王国，仅归属不主动宣战）
                try { Realm.ConscriptionService.OnAnnualTick(new List<long>(_activeCultivatorIds)); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 强制入伍年度扫描异常: " + dsEx.Message); }

                // v0.59.44：高阶强制仇恨（半径内高阶强者互相加入原版仇恨列表，野生强者也能被选中开战）
                try { Realm.HighTierAggroService.OnAnnualTick(new List<long>(_activeCultivatorIds)); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 高阶强制仇恨年度扫描异常: " + dsEx.Message); }

                // v0.59.44：存量坏单位王国兜底（王国为空的存活单位回退野生王国，避免原版遍历 NRE）
                try { Realm.OrphanKingdomService.OnAnnualTick(); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 王国兜底年度扫描异常: " + dsEx.Message); }
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualTitle, t0); }
        }

        /// <summary>动态真神纪元：检查当前主宰是否存活，陨落则纪元更迭</summary>
        private static void CheckDominatorAlive()
        {
            var dominator = Realm.RealmJudge.GetCurrentDominator();
            if (dominator == null) return;

            // 通过ID查找主宰Actor，检查是否存活
            long actorId;
            if (!long.TryParse(dominator.ActorId, out actorId)) return;

            Actor actor = FindActorById(actorId);
            if (actor == null || !actor.isAlive())
            {
                // 主宰陨落  纪元更迭
                string deadName = dominator.Name;
                int oldEra = Realm.RealmJudge.GetCurrentEra();
                Realm.RealmJudge.OnDominatorDeath(dominator.ActorId);
                int newEra = Realm.RealmJudge.GetCurrentEra();

                DSDebug.Verbose($"[GeneCultivation] 纪元主宰 {deadName} 陨落，第{oldEra}纪元终结，第{newEra}纪元开启（混沌无主）");

                // 全局通知 + 历史记录
                try
                {
                    DSNotificationManager.NotifyMajor(UILocalization.Get("era_change_god_death_title"),
    string.Format(UILocalization.Get("era_change_god_death_desc"), deadName, oldEra, newEra));
                    DSEventManager.RecordEvent(
                        DSEventType.Divine,
                        UILocalization.Get("era_change_title"),
                        string.Format(UILocalization.Get("era_change_desc"), deadName, oldEra, newEra),
                        deadName,
                        long.TryParse(dominator.ActorId, out long aid) ? aid : 0,
                        13
                    );
                }
                catch (Exception e)
                {
                    DSDebug.Warning($"纪元更迭通知失败: {e.Message}");
                }
            }
        }

    }
}
