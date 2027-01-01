
using System;
using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Core
{
    public static class UnitSettleQueue
    {
        private static readonly AnnualWorkQueue _pendingUnitSettle = new AnnualWorkQueue();
        private static int _pendingBackfilled;
        private static float _lastSlowUnitLog = -999f;

        public static bool HasPendingUnitWork => _pendingUnitSettle.Count > 0;
        public static int PendingUnitCount => _pendingUnitSettle.Count;
        public static int MergedUnitSettleCount => _pendingUnitSettle.MergedCount;

        internal static void Clear()
        {
            _pendingUnitSettle.Clear();
            _pendingBackfilled = 0;
        }

        public static void EnqueueUnitSettlement(List<long> pIds, bool pRunBackfill)
        {
            if (pIds == null || pIds.Count == 0) return;
            for (int i = 0; i < pIds.Count; i++)
                _pendingUnitSettle.Enqueue(pIds[i], pRunBackfill);
        }

        public static void FlushUnitSettlement(float pMsBudget, int pHardCap = 400)
        {
            if (_pendingUnitSettle.Count == 0) return;
            var timer = WorkTimer.Start();
            int done = 0;
            while (done < pHardCap && _pendingUnitSettle.Count > 0)
            {
                if (done > 0 && timer.ElapsedMs >= pMsBudget) break;
                long id = _pendingUnitSettle.Dequeue(out bool backfill);
                done++;
                long unitT0 = PerfMeter.Begin();
                Actor settledActor = null;
                try
                {
                    Actor actor = Code.Data.ActorLookup.ById(id);
                    settledActor = actor;
                    if (actor == null || !actor.isAlive() || !CultivationData.IsAscended(actor)) continue;

                    if (backfill)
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
                    DSDebug.Warning($"[年度结算] 单单位结算 {unitMs:F1}ms：阶{slowTier} id={id} name={(settledActor != null ? settledActor.getName() : "?")}");
                }
            }
            if (!HasPendingUnitWork && _pendingBackfilled > 0)
            {
                DSDebug.Verbose($"[GeneCultivation] 超能定相补齐: {_pendingBackfilled} 个");
                _pendingBackfilled = 0;
            }
        }

    }
}
