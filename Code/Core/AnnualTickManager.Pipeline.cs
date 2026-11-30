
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
        private static int _annualRestartYears;

        public static bool HasPendingAnnualSteps => _annualStep != AnnualStep.None && _annualStep != AnnualStep.Done;

        public static int AnnualStepIndex => (int)_annualStep;

        internal static void ExecuteGlobalAnnualSettlement(bool force = false)
        {
            long perfT0 = PerfMeter.Begin();
            try { BeginGlobalAnnualSettlement(force); }
            finally { PerfMeter.End(PerfMeter.Section.AnnualGlobal, perfT0); }
        }

        private static void BeginGlobalAnnualSettlement(bool force)
        {
            int year = GetWorldYear();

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


        private static void StepMisc()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                CleanupInactiveCultivators();
                Events.EventHooks.CheckAndHookNewActors();

                try { CheckDominatorAlive(); } catch (Exception e) { DSDebug.Warning($"主宰存活检查异常: {e.Message}"); }

                Events.EventHooks.OnAnnualTick();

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
                try { Code.Combat.DSTerrainDestruction.CoolOldLava(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualLava, t0); }
        }

        private static void StepProtoEvo()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                try { Code.Realm.AbilityCodex.AbilityCodexEvolution.AnnualSweep(); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 超能进阶年度扫描异常: " + dsEx.Message); }
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualProtoEvo, t0); }
        }

        private static void StepEnqueue()
        {
            int year = _annualStepYear;
            var snapshot = new List<long>(_activeCultivatorIds);
            if (IsHighSpeed && snapshot.Count > 100)
            {
                int group = year % 2;
                var filtered = new List<long>(snapshot.Count / 2 + 1);
                for (int i = 0; i < snapshot.Count; i++)
                {
                    if ((i % 2) == group) filtered.Add(snapshot[i]);
                }
                snapshot = filtered;
            }
            try { Code.Sect.SectManager.CleanupEmptySects(); } catch (Exception) { }
            bool runBackfill = snapshot.Count < 200 || (year % 3 == 0);
            EnqueueUnitSettlement(snapshot, runBackfill);
        }

        private static void StepDisaster()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                if (Code.Core.GeneCultivationConfig.EnableDisasterSystem) Disaster.DisasterManager.OnAnnualTick();
                Dimension.DimensionRealmManager.OnAnnualTick();
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualDisaster, t0); }
        }

        private static void StepTail()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                Realm.RealmMechanics.OnAnnualTick();
                if (Code.Core.GeneCultivationConfig.EnableRealmEvents) Realm.RealmEvents.OnAnnualTick();
                Realm.TitleSuffixManager.OnAnnualTick();

                Realm.VanillaIntegration.AnnualFaithSettlement();

                AutoFoundSects();

                try { Realm.ConscriptionService.OnAnnualTick(new List<long>(_activeCultivatorIds)); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 强制入伍年度扫描异常: " + dsEx.Message); }

                try { Realm.HighTierAggroService.OnAnnualTick(new List<long>(_activeCultivatorIds)); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 高阶强制仇恨年度扫描异常: " + dsEx.Message); }

                try { Realm.OrphanKingdomService.OnAnnualTick(); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 王国兜底年度扫描异常: " + dsEx.Message); }
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualTitle, t0); }
        }

        private static void CheckDominatorAlive()
        {
            var dominator = Realm.RealmJudge.GetCurrentDominator();
            if (dominator == null) return;

            long actorId;
            if (!long.TryParse(dominator.ActorId, out actorId)) return;

            Actor actor = FindActorById(actorId);
            if (actor == null || !actor.isAlive())
            {
                string deadName = dominator.Name;
                int oldEra = Realm.RealmJudge.GetCurrentEra();
                Realm.RealmJudge.OnDominatorDeath(dominator.ActorId);
                int newEra = Realm.RealmJudge.GetCurrentEra();

                DSDebug.Verbose($"[GeneCultivation] 纪元主宰 {deadName} 陨落，第{oldEra}纪元终结，第{newEra}纪元开启（混沌无主）");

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
