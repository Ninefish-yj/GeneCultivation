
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
        private static int _globalSettledYear = -1;

        private static readonly List<long> _activeCultivatorIds = new List<long>();
        private static readonly Dictionary<long, int> _activeIndex = new Dictionary<long, int>();

        private static int _awakenCursor;

        public static int LastSettledCount { get; private set; }
        public static float LastSettleDurationMs { get; private set; }
        public static bool PerformanceDiagnosticsEnabled = false;


        public static void RegisterCultivator(Actor actor)
        {
            if (actor == null) return;
            long id = actor.getID();
            if (!_activeIndex.ContainsKey(id))
            {
                _activeIndex[id] = _activeCultivatorIds.Count;
                _activeCultivatorIds.Add(id);
            }
        }

        public static void UnregisterCultivator(Actor actor)
        {
            if (actor == null) return;
            long id;
            try { id = actor.getID(); } catch (System.Exception __safeEx) { Code.Core.Safe.Report("AnnualTick", __safeEx); return; }
            RemoveActiveId(id);
        }

        private static void RemoveActiveId(long id)
        {
            int idx;
            if (!_activeIndex.TryGetValue(id, out idx)) return;
            int last = _activeCultivatorIds.Count - 1;
            if (idx != last)
            {
                long moved = _activeCultivatorIds[last];
                _activeCultivatorIds[idx] = moved;
                _activeIndex[moved] = idx;
            }
            _activeCultivatorIds.RemoveAt(last);
            _activeIndex.Remove(id);
        }


        public static void RebuildActiveList()
        {
            long perfT0 = PerfMeter.Begin();
            try
            {
                RebuildActiveListCore();
            }
            finally { PerfMeter.End(PerfMeter.Section.RebuildActive, perfT0); }
        }

        private static void RebuildActiveListCore()
        {
            _activeCultivatorIds.Clear();
            _activeIndex.Clear();
            if (!WorldSafe.TryGetAliveUnits(out var units)) return;

            int syncedCount = 0;
            foreach (var actor in units)
            {
                if (actor == null) continue;
                if (CultivationData.HasAnyModTrait(actor) && CultivationData.SyncFromTraits(actor)) syncedCount++;
                if (CultivationData.IsAscended(actor) && Code.Realm.RealmJudge.CanAwaken(actor))
                {
                    RegisterCultivator(actor);
                }
            }
            if (syncedCount > 0) DSDebug.Verbose($"RebuildActiveList: 从特质同步了{syncedCount}个单位，活跃超能者={_activeCultivatorIds.Count}");
        }

        public static int GetActiveCultivatorCount()
        {
            return _activeCultivatorIds.Count;
        }

        private static float _lastRebuildTime = 0f;
        private const float REBUILD_COOLDOWN = 5f;

        public static List<long> GetActiveCultivatorIds()
        {
            if (_activeCultivatorIds.Count == 0 && World.world != null && World.world.units != null)
            {
                if (Time.time - _lastRebuildTime > REBUILD_COOLDOWN)
                {
                    DSDebug.Verbose("GetActiveCultivatorIds: 活跃列表为空，自动重建");
                    _lastRebuildTime = Time.time;
                    RebuildActiveList();
                }
            }
            return _activeCultivatorIds;
        }

        private static Actor FindActorById(long id)
        {
            return Code.Data.ActorLookup.ById(id);
        }



        public static int AgeQueueCount => AgeQueue.Count;

        public static void ResetYearTracker()
        {
            _globalSettledYear = -1;
            _annualStep = AnnualStep.None;
            _annualStepYear = -1;
            _annualRestartYears.Clear();
            _settleSnapshot.Clear();
            _lastHighSpeedSettleTime = -1f;
            _highSpeedFrame = -1;
            _capCacheAt = -999f;
            _awakenCursor = 0;
            _lastRebuildTime = Time.time;
            AgeQueue.Clear();
            UnitSettleQueue.Clear();
            _pendingBreakthrough.Clear();
            RebuildActiveList();
        }

        private static int GetWorldYear()
        {
            if (World.world == null) return -1;
            try { return Mathf.FloorToInt((float)(World.world.getCurWorldTime() / 60.0)); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AnnualTick", __safeEx); return -1; }
        }

        public static void ForceAnnualSettlement()
        {
            if (!HasPendingAnnualSteps || _globalSettledYear != GetWorldYear())
                ExecuteGlobalAnnualSettlement(true);
            while (HasPendingAnnualSteps) RunAnnualStep(_annualStep);

            // 复用全局步骤已经排入的任务及其补齐标记，高速分组之外的单位也只处理一次。
            UnitSettleQueue.EnqueueUnitSettlement(_activeCultivatorIds, false);
            UnitSettleQueue.FlushUnitSettlement(float.PositiveInfinity, int.MaxValue);
        }


        public static void TriggerGlobalAnnualSettlement()
        {
            ExecuteGlobalAnnualSettlement();
        }

        private static float _lastHighSpeedSettleTime = -1f;

        public static float CurrentSpeedMultiplier
        {
            get
            {
                try { return Config.time_scale_asset != null ? Config.time_scale_asset.multiplier : 1f; }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("AnnualTick", __safeEx); return 1f; }
            }
        }

        private static int _highSpeedFrame = -1;
        private static bool _highSpeedCached;

        public static bool IsHighSpeed
        {
            get
            {
                int frame = Time.frameCount;
                if (frame == _highSpeedFrame) return _highSpeedCached;
                _highSpeedFrame = frame;
                try { _highSpeedCached = CurrentSpeedMultiplier > 50f; }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("AnnualTick", __safeEx); _highSpeedCached = false; }
                return _highSpeedCached;
            }
        }

    }
}
