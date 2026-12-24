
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

        private static readonly Queue<Actor> _pendingBreakthrough = new Queue<Actor>();
        private static readonly HashSet<Actor> _pendingBreakthroughSet = new HashSet<Actor>();
        public static int PendingBreakthroughCount => _pendingBreakthrough.Count;

        private static void QueueBreakthrough(Actor actor)
        {
            if (actor == null) return;
            if (!_pendingBreakthroughSet.Add(actor)) return;
            if (_pendingBreakthrough.Count >= 4096)
            {
                _pendingBreakthrough.Clear();
                _pendingBreakthroughSet.Clear();
                return;
            }
            _pendingBreakthrough.Enqueue(actor);
        }

        public static void DrainBreakthroughQueue(float pMsBudget, int pMaxItems = 2)
        {
            if (_pendingBreakthrough.Count == 0) return;
            float start = Time.realtimeSinceStartup;
            float budgetSec = Mathf.Max(1f, pMsBudget) * 0.001f;
            int done = 0;
            while (_pendingBreakthrough.Count > 0 && done < pMaxItems)
            {
                if (done > 0 && Time.realtimeSinceStartup - start >= budgetSec) break;
                Actor actor = _pendingBreakthrough.Dequeue();
                _pendingBreakthroughSet.Remove(actor);
                done++;
                if (actor == null || !actor.isAlive()) continue;
                long t0 = PerfMeter.Begin();
                try { TryBreakthrough(actor); }
                catch (Exception e) { Code.Core.Safe.Report("AnnualTick", e); }
                finally { PerfMeter.End(PerfMeter.Section.SettleBreak, t0); }
            }
        }

        private static void TryBreakthrough(Actor actor)
        {
            int tier = CultivationData.GetRealmTier(actor);
            if (tier >= 13) return;
            if (CultivationData.GetTurbulence(actor) >= CultivationConfig.BreakthroughTurbulenceLimit) return;

            int maxLoops = IsHighSpeed ? 13 : 1;
            for (int i = 0; i < maxLoops; i++)
            {
                if (RealmJudge.CanBreakthrough(actor, out _))
                {
                    RealmJudge.DoBreakthrough(actor);
                    continue;
                }

                int nextTier = CultivationData.GetRealmTier(actor) + 1;

                // 品质×综合天赋上限：不能靠深度觉醒分支绕过
                if (nextTier > RealmJudge.GetRealmTalentCap(actor))
                {
                    RealmUnitFeedback.RecordOutcome(actor.getID(), BreakthroughResult.Fail_TalentCap);
                    break;
                }
                if (nextTier <= 13 && CultivationData.GetEnlightenmentExp(actor) >= CultivationData.EnlightenmentNeedFor(nextTier))
                {
                    RealmJudge.DoEnlightenmentBreakthrough(actor);
                    continue;
                }

                break;
            }
        }


        private static void AwakenMortals(float budgetSec)
        {
            if (!Code.Core.GeneCultivationConfig.EnableAutoAwakening)
            {
                DSDebug.Verbose("[GeneCultivation] 自动觉醒已关闭，跳过凡人觉醒抽样");
                return;
            }
            if (World.world == null || World.world.units == null)
            {
                DSDebug.Warning("[GeneCultivation] AwakenMortals: World或units为null");
                return;
            }

            int capTotal, capAwakened;
            CountCultivablePopulation(out capTotal, out capAwakened);
            CacheCapCounts(capTotal, capAwakened);
            if (!IsHighSpeed && AwakenCapReached(capTotal, capAwakened))
            {
                DSDebug.Verbose("[GeneCultivation] 觉醒人口到达上限（" + capAwakened + "/" + capTotal +                     "，上限 " + (Code.Core.GeneCultivationConfig.MaxAwakenedRatio * 100f).ToString("F0") + "%），本年度跳过凡人觉醒");
                return;
            }

            int checkedCount = 0;
            int awakenedCount = 0;
            int maxCheckPerYear = IsHighSpeed ? 999999 : 2000;
            int totalUnits = 0;
            int errorCount = 0;
            bool budgetHit = false;

            float awakenStart = Time.realtimeSinceStartup;
            float awakenBudget = budgetSec > 0f ? budgetSec : (IsHighSpeed ? 0.012f : 0.03f);
            int scanned = 0;

            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var aliveUnits))
                {
                    DSDebug.Warning("[GeneCultivation] AwakenMortals: WorldSafe.TryGetAliveUnits失败");
                    return;
                }

                int total = aliveUnits.Count;
                if (total > 0)
                {
                    int start = _awakenCursor % total;
                    for (int k = 0; k < total; k++)
                    {
                        if (checkedCount >= maxCheckPerYear) break;
                        if (Time.realtimeSinceStartup - awakenStart >= awakenBudget) { budgetHit = true; break; }
                        int idx = start + k;
                        if (idx >= total) idx -= total;
                        scanned++;
                        totalUnits++;
                        Actor actor = aliveUnits[idx];
                        if (actor == null || !actor.isAlive()) continue;

                        try
                        {
                            if (CultivationData.IsAscended(actor)) continue;
                            if (Code.Realm.TrueGodManager.IsSanctuaryBorn(actor)) continue;

                            if (actor.isAnimal() && !Code.Core.GeneCultivationConfig.EnableAnimalAwakening) continue;
                            checkedCount++;

                            if (UnityEngine.Random.value <= CultivationConfig.MortalAwakenChance)
                            {
                                float awT0 = Time.realtimeSinceStartup;
                                long awMeter = Code.Core.PerfMeter.Begin();
                                bool awakened;
                                try { awakened = RealmJudge.AwakenMortal(actor); }
                                finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.AwakenUnit, awMeter); }
                                float awMs = (Time.realtimeSinceStartup - awT0) * 1000f;
                                if (awMs > 25f) Code.Core.DSDebug.Verbose($"[年度] 觉醒单体耗时 {awMs:F1}ms（{actor.getID()}）");
                                if (awakened)
                                {
                                    RegisterCultivator(actor);
                                    awakenedCount++;
                                    capAwakened++;
                                }
                                if (AwakenCapReached(capTotal, capAwakened) && !IsHighSpeed) break;
                            }
                        }
                        catch (Exception e)
                        {
                            errorCount++;
                            if (errorCount <= 3)
                            {
                                Code.Core.Safe.Report("AnnualTick", e);
                            }
                        }
                    }
                    _awakenCursor = total > 0 ? (start + scanned) % total : 0;
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("AnnualTick", e); }

            DSDebug.Verbose($"凡人觉醒结算: 总单位={totalUnits}, 抽样检查={checkedCount}, 觉醒成功={awakenedCount}, 错误={errorCount}, 预算用尽={budgetHit}, 概率={CultivationConfig.MortalAwakenChance}");
        }


        private static void CountCultivablePopulation(out int total, out int awakened)
        {
            total = 0;
            awakened = 0;
            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var aliveUnits)) return;
                foreach (var actor in aliveUnits)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    if (!IsCultivableUnit(actor)) continue;
                    total++;
                    if (CultivationData.IsAscended(actor)) awakened++;
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("AnnualTick", e); }
        }

        private static bool IsCultivableUnit(Actor actor)
        {
            if (actor.isSapient()) return true;
            if (actor.isAnimal()) return Code.Core.GeneCultivationConfig.EnableAnimalAwakening;
            return false;
        }

        private static bool AwakenCapReached(int total, int awakened)
        {
            float cap = Code.Core.GeneCultivationConfig.MaxAwakenedRatio;
            if (cap <= 0f || total <= 0) return false;
            return (float)awakened / total >= cap;
        }
        private static int _capTotalCache;
        private static int _capAwakenedCache;
        private static float _capCacheAt = -999f;

        private static void CacheCapCounts(int total, int awakened)
        {
            _capTotalCache = total;
            _capAwakenedCache = awakened;
            _capCacheAt = Time.unscaledTime;
        }

        private static void EnsureCapCounts()
        {
            if (Time.unscaledTime - _capCacheAt < 5f) return;
            int t, a;
            CountCultivablePopulation(out t, out a);
            CacheCapCounts(t, a);
        }

        private static void TryAwakenSingleMortal(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            if (CultivationData.IsAscended(actor)) return;
            if (Code.Realm.TrueGodManager.IsSanctuaryBorn(actor)) return;

            EnsureCapCounts();
            if (AwakenCapReached(_capTotalCache, _capAwakenedCache)) return;

            bool isIntelligent = IsHumanoidCivilized(actor);

            int age = Mathf.FloorToInt((float)actor.getAge());

            int minAge = isIntelligent ? 18 : 1;
            if (age < minAge) return;

            float awakenChance = CultivationConfig.MortalAwakenChance * Mathf.Clamp(age / 30f, 0.5f, 2f);
            if (!isIntelligent) awakenChance *= 0.3f;

            if (UnityEngine.Random.value <= awakenChance)
            {
                float awT0 = Time.realtimeSinceStartup;
                long awMeter = Code.Core.PerfMeter.Begin();
                bool awakened;
                try { awakened = RealmJudge.AwakenMortal(actor); }
                finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.AwakenUnit, awMeter); }
                float awMs = (Time.realtimeSinceStartup - awT0) * 1000f;
                if (awMs > 25f) Code.Core.DSDebug.Verbose($"[年度] 觉醒单体耗时 {awMs:F1}ms（{actor.getID()}）");
                if (awakened)
                {
                    RegisterCultivator(actor);
                }
            }
        }

    }
}
