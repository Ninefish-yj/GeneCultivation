// ============================================================
// 文件: Code/Core/UnitSettleQueue.cs
// 职责: 单位年度结算队列（去重入队 / 有界丢弃 / 按毫秒预算分批消费）。
// 说明: v0.47.24 从 AnnualTickManager 抽出；原类保留公开方法作为门面，
//       实际结算仍回调 AnnualTickManager.ExecuteUnitAnnualSettlement（单一实现）。
// ============================================================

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
        // v0.47.0：入队去重。原来同一单位可能在一个窗口里被重复入队 → 一年多结算，能量/掌控度双倍。
        private static readonly HashSet<long> _pendingUnitSet = new HashSet<long>();
        private const int MaxPendingUnits = 20000;
        private static int _pendingBackfilled;
        private static int _droppedUnitSettle;
        private static float _lastSlowUnitLog = -999f;   // v0.47.7：慢单位诊断限频

        public static bool HasPendingUnitWork => _pendingUnitSettle.Count > 0;
        public static int PendingUnitCount => _pendingUnitSettle.Count;
        /// <summary>累计因积压被丢弃的单位结算次数（可观测，便于定位"为什么某些单位不涨"）</summary>
        public static int DroppedUnitSettleCount => _droppedUnitSettle;

        /// <summary>把这一年的单位结算入队（分帧消费）</summary>
        public static void EnqueueUnitSettlement(List<long> pIds, bool pRunBackfill)
        {
            if (pIds == null || pIds.Count == 0) return;
            // v0.47.0：超容量时丢最老的一半（而不是 Clear 全部）。
            // 旧行为会把新旧批次一起清空 → 只有活跃列表头部单位被反复结算、尾部永远轮不到。
            int overflow = _pendingUnitSettle.Count + pIds.Count - MaxPendingUnits;
            if (overflow > 0) DropOldest(overflow);
            for (int i = 0; i < pIds.Count; i++)
            {
                long id = pIds[i];
                if (!_pendingUnitSet.Add(id)) continue;   // 已在队列里，去重
                _pendingUnitSettle.Enqueue(new UnitSettleJob { Id = id, Backfill = pRunBackfill });
            }
        }

        /// <summary>丢弃最老的 count 个待结算项（同步从去重集合移除）</summary>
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

        /// <summary>
        /// 每帧消费一批。v0.26.112：改为**时间预算**（默认 2ms/帧，档位越低越小）而不是固定个数——
        /// 慢机器上单位结算更贵时也不会超预算；快机器/队列积压时能一口气追平，延迟更低。
        /// v0.47.0：单单位超预算也立即收手（防单个 O(N) 单位吃光整帧）。
        /// </summary>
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
                // v0.47.4：按单位计时（calls=实际结算单位数，单次最差=最贵的那个单位，峰值窗口=每秒总耗时）
                long unitT0 = PerfMeter.Begin();
                Actor settledActor = null;
                try
                {
                    Actor actor = Code.Data.ActorLookup.ById(job.Id);
                    settledActor = actor;
                    if (actor == null || !actor.isAlive() || !CultivationData.IsAscended(actor)) continue;

                    if (job.Backfill)
                    {
                        try { Code.Sect.SectManager.EnsureSectMembership(actor); } catch (Exception) { }
                        try { Code.Core.AutoFavoriteManager.CheckAndAutoFavorite(actor); } catch (Exception) { }
                        try { CultivationData.UnlockGene(actor, ElementDef.SuperSourceGeneId); } catch (Exception) { }
                        try
                        {
                            if (!Code.Realm.Prototype.PrototypeRegistry.HasPrototype(actor))
                            {
                                Code.Realm.Prototype.GeneAffinityBridge.SyncAffinities(actor);
                                string newProto = Code.Realm.Prototype.GeneAffinityBridge.RollPrototype(actor);
                                if (!string.IsNullOrEmpty(newProto)) _pendingBackfilled++;
                            }
                        }
                        catch (Exception) { }
                    }

                    AnnualTickManager.ExecuteUnitAnnualSettlement(actor);
                }
                catch (Exception e)
                {
                    DSDebug.Verbose("[年度结算] 分帧单位结算异常: " + e.Message);
                }
                finally { PerfMeter.End(PerfMeter.Section.UnitSettle, unitT0); }

                // v0.47.7：慢单位诊断（实测出现过单单位 40ms）。30 秒最多报一条，指明是谁、几阶。
                double unitMs = PerfMeter.ElapsedMs(unitT0);
                if (unitMs > 50.0 && Time.realtimeSinceStartup - _lastSlowUnitLog > 30f)
                {
                    _lastSlowUnitLog = Time.realtimeSinceStartup;
                    int slowTier = settledActor != null ? CultivationData.GetRealmTier(settledActor) : 0;
                    DSDebug.Warning($"[年度结算] 单单位结算 {unitMs:F1}ms：阶{slowTier} id={job.Id} name={(settledActor != null ? settledActor.getName() : "?")}");
                }
                // 单单位超预算：立刻收手，下一帧继续（避免一个全图扫描的单位把整帧吃光）
                if (UnityEngine.Time.realtimeSinceStartup - start >= budgetSec) break;   // v0.47.30：超预算立刻停，不再宽限 2 倍
            }
            if (!HasPendingUnitWork && _pendingBackfilled > 0)
            {
                DSDebug.Verbose($"[GeneCultivation] 超能定相补齐: {_pendingBackfilled} 个");
                _pendingBackfilled = 0;
            }
        }

        /// <summary>单位年度结算（每个单位年龄增长时调用：超能者结算超能能量/失控指数/进阶，凡人检查觉醒）</summary>
    }
}
