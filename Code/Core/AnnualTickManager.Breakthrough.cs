// ============================================================
// 文件: AnnualTickManager.Breakthrough.cs
// 职责: AnnualTickManager 的 突破队列与觉醒（v0.48.0 机械拆分）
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
        //  进阶判定
        // ============================================================

        // ============================================================
        //  v0.47.13：突破判定队列
        //  实测「结算·突破判定」单次 12ms、峰值窗口 32ms——它内部是完整的突破链
        //  （名额检查/挑战、SetRealmTier 特性、通知、历史、演出）。
        //  改为单位结算只入队，由 AnnualTickDriver 每帧做 1~2 个，单个突破不再撑爆一帧。
        // ============================================================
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

        /// <summary>每帧消费突破队列（默认最多 2 个，每个单独计时）</summary>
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
                catch (Exception e) { DSDebug.Verbose("[GeneCultivation] 突破队列处理异常: " + e.Message); }
                finally { PerfMeter.End(PerfMeter.Section.SettleBreak, t0); }
            }
        }

        private static void TryBreakthrough(Actor actor)
        {
            int tier = CultivationData.GetRealmTier(actor);
            if (tier >= 13) return;
            if (CultivationData.GetTurbulence(actor) >= CultivationConfig.BreakthroughTurbulenceLimit) return;

            // v0.45.2 高倍速适配：高倍速下年龄涨了几百岁但只突破一阶，会出现"人老死了还没到使徒"。
            // 改为循环突破，直到不能突破为止，一次性补完几十年/几百年的境界进度。
            int maxLoops = IsHighSpeed ? 13 : 1; // 高倍速最多循环13次（从0到13），正常只跑1次
            for (int i = 0; i < maxLoops; i++)
            {
                // 优先正规突破
                if (RealmJudge.CanBreakthrough(actor, out _))
                {
                    RealmJudge.DoBreakthrough(actor);
                    continue;
                }

                // 深度觉醒经验足够则尝试深度觉醒突破
                int nextTier = CultivationData.GetRealmTier(actor) + 1;
                if (nextTier <= 13 && CultivationData.GetEnlightenmentExp(actor) >= CultivationData.EnlightenmentNeedFor(nextTier))
                {
                    RealmJudge.DoEnlightenmentBreakthrough(actor);
                    continue;
                }

                break; // 都不满足就退出循环
            }
        }

        // ============================================================
        //  凡人觉醒
        // ============================================================

        /// <summary>
        /// 年度凡人觉醒。每年抽样检查部分凡人，按概率觉醒。
        /// 年度级别的遍历是允许的（禁令4禁止的是逐帧遍历）。
        /// </summary>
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

            // v0.45.7 高倍速适配：高倍速下放开觉醒上限，所有智慧生物都能觉醒，不然人口多了很快到10%上限就不再觉醒
            int capTotal, capAwakened;
            CountCultivablePopulation(out capTotal, out capAwakened);
            CacheCapCounts(capTotal, capAwakened);   // v0.47.6：供补漏路径复用，避免再扫一遍全图
            if (!IsHighSpeed && AwakenCapReached(capTotal, capAwakened))
            {
                DSDebug.Verbose("[GeneCultivation] 觉醒人口到达上限（" + capAwakened + "/" + capTotal +                     "，上限 " + (Code.Core.GeneCultivationConfig.MaxAwakenedRatio * 100f).ToString("F0") + "%），本年度跳过凡人觉醒");
                return;
            }

            int checkedCount = 0;
            int awakenedCount = 0;
            // v0.45.7：高倍速下每年检查所有凡人，不限制2000个
            int maxCheckPerYear = IsHighSpeed ? 999999 : 2000;
            int totalUnits = 0;
            int errorCount = 0;
            bool budgetHit = false;

            // v0.47.7：按时间预算 + 轮转游标。
            // 实测「年度·凡人觉醒」峰值可达 358ms（觉醒链本身很重），不能再"每次结算把所有单位扫一遍"。
            // 单次最多花 8ms（正常速度 25ms），从上次停下的位置继续，几轮之内所有单位都会被检查到。
            float awakenStart = Time.realtimeSinceStartup;
            // v0.47.11：预算由调用方给（分帧管线里给 6ms，强制结算给 30ms），
            // 这样年度管线单帧不会因为一次性扫完所有单位而超时。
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
                            // v0.18.96 圣所派遣单位：即使境界意外丢失也不当凡人重新觉醒（防"放置登神被播报觉醒"）
                            if (Code.Realm.TrueGodManager.IsSanctuaryBorn(actor)) continue;

                            // 动物也可以觉醒超能（现代超能体系特色），达到3阶后自动获得高级脑功能区·文明化
                            if (actor.isAnimal() && !Code.Core.GeneCultivationConfig.EnableAnimalAwakening) continue;
                            checkedCount++;

                            // 随机觉醒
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
                                    capAwakened++;   // v0.26.31：随觉醒推进实时判断占比，避免单年冲过上限
                                    // v0.27.53 觉醒演出由 RealmJudge.AwakenMortal 内部统一播放（收敛版），不再叠加年度炸裂演出
                                }
                                if (AwakenCapReached(capTotal, capAwakened) && !IsHighSpeed) break;   // 高倍速下不限制觉醒上限
                            }
                        }
                        catch (Exception e)
                        {
                            errorCount++;
                            if (errorCount <= 3) // 只输出前3个错误，避免刷屏
                            {
                                DSDebug.Error($"[GeneCultivation] AwakenMortals处理单位异常: {e.Message}\n{e.StackTrace}");
                            }
                        }
                    }
                    _awakenCursor = total > 0 ? (start + scanned) % total : 0;
                }
            }
            catch (Exception e)
            {
                DSDebug.Error($"[GeneCultivation] AwakenMortals遍历异常: {e.Message}\n{e.StackTrace}");
            }

            // 详细调试日志（仅在调试模式下输出）
            DSDebug.Verbose($"凡人觉醒结算: 总单位={totalUnits}, 抽样检查={checkedCount}, 觉醒成功={awakenedCount}, 错误={errorCount}, 预算用尽={budgetHit}, 概率={CultivationConfig.MortalAwakenChance}");
        }

        // v0.27.53 已删除 TryPlayAwakenBurst（Px=1f 巨型金环/冲击波覆盖整屏，用户多次否决"觉醒大场面"）；
        // 觉醒演出统一走 RealmJudge.AwakenMortal 内部的 PlayBreakthroughAscension(tier=1) 收敛特效（基因双螺旋）。

        /// <summary>v0.26.31：统计"可修炼人口"与其中已超能者（觉醒占比软上限的分子/分母）</summary>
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
            {
                DSDebug.Verbose("[GeneCultivation] 觉醒人口统计失败: " + e.Message);
            }
        }

        /// <summary>与 RealmJudge.CanAwaken 同口径（不看境界）：智人；或开启动物觉醒时的动物</summary>
        private static bool IsCultivableUnit(Actor actor)
        {
            if (actor.isSapient()) return true;
            if (actor.isAnimal()) return Code.Core.GeneCultivationConfig.EnableAnimalAwakening;
            return false;
        }

        /// <summary>v0.26.31：是否已达觉醒人口占比上限（MaxAwakenedRatio ≤ 0 视为不限制）</summary>
        private static bool AwakenCapReached(int total, int awakened)
        {
            float cap = Code.Core.GeneCultivationConfig.MaxAwakenedRatio;
            if (cap <= 0f || total <= 0) return false;
            return (float)awakened / total >= cap;
        }
        /// <summary>单个凡人觉醒检查（年龄增长时调用，补漏全局抽样）</summary>
        // v0.47.6：占比门禁改用缓存计数。原来这里每次都 CountCultivablePopulation()（全图遍历），
        // 一旦补漏路径进入单位结算，就是 O(N²)。现在按 5 秒 TTL 复用觉醒结算算好的数字。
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
            // v0.18.96 圣所派遣单位：即使境界意外丢失也不当凡人重新觉醒
            if (Code.Realm.TrueGodManager.IsSanctuaryBorn(actor)) return;

            // v0.26.31：与全局抽样同一口径的占比门禁（补漏路径也不能突破上限）
            EnsureCapCounts();
            if (AwakenCapReached(_capTotalCache, _capAwakenedCache)) return;

            // 检查是否是智慧生物（有种族脑属性或高级脑功能区·文明化特质）
            bool isIntelligent = IsHumanoidCivilized(actor);

            // 年龄越大觉醒概率越高
            int age = Mathf.FloorToInt((float)actor.getAge());

            // 智慧生物：18岁以上才可能觉醒
            // 非智慧生物（动物）：1岁以上就可能觉醒（动物寿命短）
            int minAge = isIntelligent ? 18 : 1;
            if (age < minAge) return;

            // 动物觉醒概率更低（没有智慧，难以觉醒超能）
            float awakenChance = CultivationConfig.MortalAwakenChance * Mathf.Clamp(age / 30f, 0.5f, 2f);
            if (!isIntelligent) awakenChance *= 0.3f; // 动物觉醒概率为智慧生物的30%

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
                    // v0.27.53 觉醒演出由 RealmJudge.AwakenMortal 内部统一播放（收敛版），不再叠加年度炸裂演出
                }
            }
        }

    }
}
