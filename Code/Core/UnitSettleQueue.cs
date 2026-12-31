
using System;
using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Core
{
    public static class UnitSettleQueue
    {
        private struct UnitSettleJob
        {
            public long Id;
            public bool Backfill;
        }

        private static readonly Queue<UnitSettleJob> _pendingUnitSettle = new Queue<UnitSettleJob>(256);
        private static readonly HashSet<long> _pendingUnitSet = new HashSet<long>();
        private const int MaxPendingUnits = 20000;
        private static int _pendingBackfilled;
        private static int _droppedUnitSettle;
        private static float _lastSlowUnitLog = -999f;

        public static bool HasPendingUnitWork => _pendingUnitSettle.Count > 0;
        public static int PendingUnitCount => _pendingUnitSettle.Count;
        public static int DroppedUnitSettleCount => _droppedUnitSettle;

        internal static void Clear()
        {
            _pendingUnitSettle.Clear();
            _pendingUnitSet.Clear();
            _pendingBackfilled = 0;
        }

        public static void EnqueueUnitSettlement(List<long> pIds, bool pRunBackfill)
        {
            if (pIds == null || pIds.Count == 0) return;
            int overflow = _pendingUnitSettle.Count + pIds.Count - MaxPendingUnits;
            if (overflow > 0) DropOldest(overflow);
            for (int i = 0; i < pIds.Count; i++)
            {
                long id = pIds[i];
                if (!_pendingUnitSet.Add(id)) continue;
                _pendingUnitSettle.Enqueue(new UnitSettleJob { Id = id, Backfill = pRunBackfill });
            }
        }

        private static void DropOldest(int count)
        {
            int dropped = 0;
            for (int i = 0; i < count && _pendingUnitSettle.Count > 0; i++)
            {
                UnitSettleJob old = _pendingUnitSettle.Dequeue();
                _pendingUnitSet.Remove(old.Id);
                dropped++;
            }
            _droppedUnitSettle += dropped;
            if (dropped > 0)
            {
                DSDebug.Warning($"[GeneCultivation] 年度结算队列积压，丢弃最老 {dropped} 项（累计 {_droppedUnitSettle}），剩余 {_pendingUnitSettle.Count}");
            }
        }

        public static void FlushUnitSettlement(float pMsBudget, int pHardCap = 400)
        {
            if (_pendingUnitSettle.Count == 0) return;
            float start = UnityEngine.Time.realtimeSinceStartup;
            float budgetSec = Mathf.Max(0.2f, pMsBudget) * 0.001f;
            float deadline = start + budgetSec;
            int done = 0;
            while (done < pHardCap && _pendingUnitSettle.Count > 0)
            {
                if (done > 0 && UnityEngine.Time.realtimeSinceStartup >= deadline) break;
                UnitSettleJob job = _pendingUnitSettle.Dequeue();
                _pendingUnitSet.Remove(job.Id);
                done++;
                long unitT0 = PerfMeter.Begin();
                Actor settledActor = null;
                try
                {
                    Actor actor = Code.Data.ActorLookup.ById(job.Id);
                    settledActor = actor;
                    if (actor == null || !actor.isAlive() || !CultivationData.IsAscended(actor)) continue;

                    if (job.Backfill)
                    {
                        Code.Core.Safe.Run("UnitSettleQueue", () => { Code.Sect.SectManager.EnsureSectMembership(actor); });
                        Code.Core.Safe.Run("UnitSettleQueue", () => { Code.Core.AutoFavoriteManager.CheckAndAutoFavorite(actor); });
                        Code.Core.Safe.Run("UnitSettleQueue", () => { CultivationData.UnlockGene(actor, ElementDef.SuperGeneId); });
                        try
                        {
                            if (!Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(actor))
                            {
                                var rolled = Code.Realm.AbilityCodex.AbilityCodexAffinity.RollForActor(actor);
                                if (rolled != null) _pendingBackfilled++;
                            }
                        }
                        catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitSettleQueue", __safeEx); }
                    }

                    AnnualTickManager.ExecuteUnitAnnualSettlement(actor);
                }
                catch (Exception e)
                { Code.Core.Safe.Report("UnitSettleQueue", e); }
                finally { PerfMeter.End(PerfMeter.Section.UnitSettle, unitT0); }

                double unitMs = PerfMeter.ElapsedMs(unitT0);
                if (unitMs > 50.0 && Time.realtimeSinceStartup - _lastSlowUnitLog > 30f)
                {
                    _lastSlowUnitLog = Time.realtimeSinceStartup;
                    int slowTier = settledActor != null ? CultivationData.GetRealmTier(settledActor) : 0;
                    DSDebug.Warning($"[年度结算] 单单位结算 {unitMs:F1}ms：阶{slowTier} id={job.Id} name={(settledActor != null ? settledActor.getName() : "?")}");
                }
                if (UnityEngine.Time.realtimeSinceStartup - start >= budgetSec) break;
            }
            if (!HasPendingUnitWork && _pendingBackfilled > 0)
            {
                DSDebug.Verbose($"[GeneCultivation] 超能定相补齐: {_pendingBackfilled} 个");
                _pendingBackfilled = 0;
            }
        }

    }
}
