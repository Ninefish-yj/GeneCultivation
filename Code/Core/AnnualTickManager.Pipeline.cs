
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

namespace Code.Core
{
    public static partial class AnnualTickManager
    {
        private enum AnnualStep
        {
            None = 0,
            Misc,
            Hooks,
            Dominator,
            Events,
            Religion,
            Summon,
            Awaken,
            Lava,
            ProtoEvo,
            Enqueue,
            Disaster,
            Dimensions,
            Mechanics,
            RealmEvents,
            Titles,
            Faith,
            Found,
            Conscription,
            Aggro,
            OrphanKingdoms,
            Done,
        }

        private static AnnualStep _annualStep = AnnualStep.None;
        private static int _annualStepYear;
        private static readonly Queue<int> _annualRestartYears = new Queue<int>(3);
        private static readonly List<long> _settleSnapshot = new List<long>();

        public static bool HasPendingAnnualSteps => _annualStep != AnnualStep.None && _annualStep != AnnualStep.Done;

        public static int AnnualStepCount => (int)AnnualStep.Done - 1;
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

            if (!force && year >= 0 && _globalSettledYear == year) return;
            if (IsHighSpeed && !force)
            {
                float now = Time.unscaledTime;
                const float settleInterval = 5f;
                if (_lastHighSpeedSettleTime > 0f && now - _lastHighSpeedSettleTime < settleInterval) return;
                _lastHighSpeedSettleTime = now;
            }
            if (year >= 0) _globalSettledYear = year;
            if (HasPendingAnnualSteps)
            {
                if (_annualRestartYears.Count < 3) _annualRestartYears.Enqueue(year);
                return;
            }

            _annualStepYear = year;
            _annualStep = AnnualStep.Misc;
            DSDebug.Verbose($"===== 全局年度结算开始（分帧，第{year}年） =====");
        }

        public static void DrainAnnualSteps(float pMsBudget)
        {
            if (!HasPendingAnnualSteps) return;
            var timer = WorkTimer.Start();
            while (HasPendingAnnualSteps)
            {
                RunAnnualStep(_annualStep);
                if (timer.ElapsedMs >= pMsBudget) break;
            }
        }

        private static void RunAnnualStep(AnnualStep step)
        {
            long start = PerfMeter.Begin();
            try
            {
                switch (step)
                {
                    case AnnualStep.Misc: CleanupInactiveCultivators(); break;
                    case AnnualStep.Hooks: Events.EventHooks.CheckAndHookNewActors(); break;
                    case AnnualStep.Dominator: CheckDominatorAlive(); Realm.RealmJudge.EnsureInauguralDominator(); break;
                    case AnnualStep.Events: Events.EventHooks.OnAnnualTick(); break;
                    case AnnualStep.Religion: Code.Realm.ReligionRecallRite.BackfillAll(); break;
                    case AnnualStep.Summon: Code.Realm.PantheonSummon.AnnualSummonCheck(); break;
                    case AnnualStep.Awaken: AwakenMortals(0.006f); break;
                    case AnnualStep.Lava: Code.Combat.DSTerrainDestruction.CoolOldLava(); break;
                    case AnnualStep.ProtoEvo: Code.Realm.AbilityCodex.AbilityCodexEvolution.AnnualSweep(); break;
                    case AnnualStep.Enqueue: StepEnqueue(); break;
                    case AnnualStep.Disaster: if (GeneCultivationConfig.EnableDisasterSystem) Disaster.DisasterManager.OnAnnualTick(); break;
                    case AnnualStep.Dimensions: Dimension.DimensionRealmManager.OnAnnualTick(); break;
                    case AnnualStep.Mechanics: Realm.RealmMechanics.OnAnnualTick(); break;
                    case AnnualStep.RealmEvents: if (GeneCultivationConfig.EnableRealmEvents) Realm.RealmEvents.OnAnnualTick(); break;
                    case AnnualStep.Titles: Realm.TitleSuffixManager.OnAnnualTick(); break;
                    case AnnualStep.Faith: Realm.VanillaIntegration.AnnualFaithSettlement(); break;
                    case AnnualStep.Found: AutoFoundSects(); break;
                    case AnnualStep.Conscription: Realm.ConscriptionService.OnAnnualTick(new List<long>(_activeCultivatorIds)); break;
                    case AnnualStep.Aggro: Realm.HighTierAggroService.OnAnnualTick(new List<long>(_activeCultivatorIds)); break;
                    case AnnualStep.OrphanKingdoms: Realm.OrphanKingdomService.OnAnnualTick(); break;
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("AnnualTick", e); }
            finally { PerfMeter.End(SectionFor(step), start); }

            _annualStep = step + 1;
            if (_annualStep == AnnualStep.Done)
            {
                DSDebug.Verbose($"===== 全局年度结算完成，活跃超能者={_activeCultivatorIds.Count} =====");
                if (_annualRestartYears.Count > 0)
                {
                    _annualStepYear = _annualRestartYears.Dequeue();
                    _annualStep = AnnualStep.Misc;
                }
                else
                {
                    _annualStep = AnnualStep.None;
                }
            }
        }

        private static PerfMeter.Section SectionFor(AnnualStep step)
        {
            switch (step)
            {
                case AnnualStep.Awaken: return PerfMeter.Section.AnnualAwaken;
                case AnnualStep.Lava: return PerfMeter.Section.AnnualLava;
                case AnnualStep.ProtoEvo: return PerfMeter.Section.AnnualProtoEvo;
                case AnnualStep.Disaster: return PerfMeter.Section.AnnualDisaster;
                case AnnualStep.Dimensions: return PerfMeter.Section.DimensionAnnual;
                default: return step >= AnnualStep.Mechanics ? PerfMeter.Section.AnnualTitle : PerfMeter.Section.AnnualMisc;
            }
        }

        private static void StepEnqueue()
        {
            int year = _annualStepYear;
            var snapshot = _settleSnapshot;
            snapshot.Clear();
            if (IsHighSpeed && _activeCultivatorIds.Count > 100)
            {
                for (int i = year & 1; i < _activeCultivatorIds.Count; i += 2)
                    snapshot.Add(_activeCultivatorIds[i]);
            }
            else snapshot.AddRange(_activeCultivatorIds);
            Code.Core.Safe.Run("AnnualTick", () => { Code.Sect.SectManager.CleanupEmptySects(); });
            bool runBackfill = snapshot.Count < 200 || (year % 3 == 0);
            EnqueueUnitSettlement(snapshot, runBackfill);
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
                { Code.Core.Safe.Report("AnnualTick", e); }
            }
        }

    }
}
