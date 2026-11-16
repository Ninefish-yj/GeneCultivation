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
                // 全局年度结算标记（每年只执行一次全局结算：战乱失控指数、灾变、维度投影、持久化）
        private static int _globalSettledYear = -1;

        // 活跃超能者ID列表（运行时缓存，读档时重建）
        private static readonly List<long> _activeCultivatorIds = new List<long>();
        // v0.47.0：id → 在列表中的下标。原来 UnregisterCultivator 直接 List.Remove(id) 是 O(A)，
        // 死亡风暴（一次几百上千）会变成 O(死亡数 × A) 的纯搬移；加上下标表后删一个只要 O(1)。
        private static readonly Dictionary<long, int> _activeIndex = new Dictionary<long, int>();
        // v0.47.0：技能维持结算的复用缓冲（避免每单位每年 new List）
        private static readonly List<Realm.RealmAbility> _statusUpkeepBuffer = new List<Realm.RealmAbility>(16);
        // v0.47.7：凡人觉醒轮转游标（按时间预算分片扫描，保证所有单位几轮内都被检查）
        private static int _awakenCursor;

        // 性能统计
        public static int LastSettledCount { get; private set; }
        public static float LastSettleDurationMs { get; private set; }
        public static bool PerformanceDiagnosticsEnabled = false;

        // ============================================================
        //  活跃超能者列表维护
        // ============================================================

        /// <summary>注册超能者到活跃列表（凡人觉醒、玩家手动授予时调用）</summary>
        public static void RegisterCultivator(Actor actor)
        {
            if (actor == null) return;
            long id = actor.getID();
            if (!_activeCultivatorSet.Contains(id))
            {
                _activeCultivatorSet.Add(id);
                _activeIndex[id] = _activeCultivatorIds.Count;
                _activeCultivatorIds.Add(id);
            }
        }

        /// <summary>从活跃列表移除超能者（单位死亡时调用）</summary>
        public static void UnregisterCultivator(Actor actor)
        {
            if (actor == null) return;
            long id;
            try { id = actor.getID(); } catch { return; }
            RemoveActiveId(id);
        }

        /// <summary>v0.47.0：O(1) 摘除——与表尾交换后 RemoveAt(last)，同步维护下标表</summary>
        private static void RemoveActiveId(long id)
        {
            _activeCultivatorSet.Remove(id);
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

        /// <summary>
        /// 重建活跃超能者列表（读档、新世界加载后调用）。
        /// 遍历全部存活单位一次（加载时级别，非逐帧），找出超能者。
        /// 同时从特质同步数据，解决玩家手动赐予特质后统计不到的问题。
        /// </summary>
        private static readonly HashSet<long> _activeCultivatorSet = new HashSet<long>();
        // v0.46.12：增量轮转刷新已废弃，改为事件驱动（Register/Unregister）
        private const int ONE_SLICE = 128;
        private static int _rebuildCursor;
        private static readonly HashSet<long> _rebuildSeen = new HashSet<long>();

        /// <summary>全量重建（对外接口保留：切世界/读档时用）</summary>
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
            _activeCultivatorSet.Clear();
            _activeCultivatorIds.Clear();
            _activeIndex.Clear();
            _rebuildSeen.Clear();
            _rebuildCursor = 0;
            if (!WorldSafe.TryGetAliveUnits(out var units)) return;

            int syncedCount = 0;
            foreach (var actor in units)
            {
                if (actor == null) continue;
                if (CultivationData.HasAnyModTrait(actor) && CultivationData.SyncFromTraits(actor)) syncedCount++;
                if (CultivationData.IsAscended(actor) && Code.Realm.RealmJudge.CanAwaken(actor))
                {
                    long id = actor.getID();
                    if (_rebuildSeen.Add(id) && _activeCultivatorSet.Add(id))
                    {
                        _activeIndex[id] = _activeCultivatorIds.Count;
                        _activeCultivatorIds.Add(id);
                    }
                }
            }
            if (syncedCount > 0) DSDebug.Verbose($"RebuildActiveList: 从特质同步了{syncedCount}个单位，活跃超能者={_activeCultivatorIds.Count}");
        }

        /// <summary>v0.46.12：已废弃，改为事件驱动。保留空实现避免编译错误。</summary>
        public static void TickActiveListSlice()
        {
            // 已改为事件驱动：RegisterCultivator/UnregisterCultivator
            // 不再每帧遍历全图
        }

        private static readonly List<long> _rebuildNext = new List<long>();

        /// <summary>获取活跃超能者数量</summary>
        public static int GetActiveCultivatorCount()
        {
            return _activeCultivatorIds.Count;
        }

        private static float _lastRebuildTime = 0f;
        private const float REBUILD_COOLDOWN = 5f; // 5秒冷却，避免频繁重建

        /// <summary>获取活跃超能者ID列表（如果列表为空，自动重建）</summary>
        public static List<long> GetActiveCultivatorIds()
        {
            // 保护机制：如果列表为空，可能是世界加载时RebuildActiveList失败了
            // 加冷却时间，避免频繁重建卡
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

        /// <summary>通过ID查找Actor（v0.47.3：改走原版 SystemManager.get(long)，等价于一次字典查；
        /// 原来用反射 FieldInfo.GetValue 取 dict 再查，单次多出数百纳秒，年度结算/回血里被调用上万次）</summary>
        private static Actor FindActorById(long id)
        {
            return Code.Data.ActorLookup.ById(id);   // v0.47.18：统一实现
        }

        // ============================================================
        //  年度检测与触发
        // ============================================================

        // ============================================================
        //  v0.47.6：updateAge 事件队列
        //
        //  问题：Actor.updateAge 是"每单位每年"的钩子，10000x 下每秒可能几十万次；
        //        它在 Postfix 里直接做 getAge/GetLastSettledYear/全局结算节流判断，
        //        单次几百纳秒 × 巨大调用数 = 主线程可见开销。
        //  做法：Postfix 只做「去重入队」O(1)，真正的判定由 AnnualTickDriver 每帧按时间预算消费。
        //        顺带把同一单位同年的重复事件合并掉。
        // ============================================================

        public static int AgeQueueCount => AgeQueue.Count;

        /// <summary>年龄事件入队（O(1)，热路径只调这个）</summary>
        public static void ResetYearTracker()
        {
            _globalSettledYear = -1;
            // v0.47.12：换世界/读档时丢弃上一份世界的年度管线（否则会在新世界继续做旧世界的步骤）
            _annualStep = AnnualStep.None;
            _annualStepYear = -1;
            _annualRestartYears = 0;
            _pendingBreakthrough.Clear();
            _pendingBreakthroughSet.Clear();
            RebuildActiveList();
        }

        /// <summary>当前世界时间年（1年=60秒游戏时间），用于全局结算防重标记（与AnnualTickDriver的SECONDS_PER_YEAR一致）</summary>
        private static int GetWorldYear()
        {
            if (World.world == null) return -1;
            try { return Mathf.FloorToInt((float)(World.world.getCurWorldTime() / 60.0)); }
            catch { return -1; }
        }

        /// <summary>强制触发一次全局年度结算（v0.47.11：立即把分帧管线跑完，保持"点了就生效"）</summary>
        public static void ForceAnnualSettlement()
        {
            ExecuteGlobalAnnualSettlement(true);
            int guard = 0;
            while (HasPendingAnnualSteps && guard++ < 24) RunAnnualStep(_annualStep);

            // 对所有活跃超能者强制结算一次
            var snapshot = new List<long>(_activeCultivatorIds);
            foreach (long id in snapshot)
            {
                Actor actor = FindActorById(id);
                if (actor != null && actor.isAlive() && CultivationData.IsAscended(actor))
                {
                    ExecuteUnitAnnualSettlement(actor);
                }
            }
        }

        // ============================================================
        //  年度结算主流程（拆分为全局结算 + 单位结算）
        // ============================================================

        /// <summary>
        /// 公共入口：触发一次全局年度结算（由AnnualTickDriver全局时间驱动调用）。
        /// 不遍历单位，仅执行全局结算（凡人觉醒抽样、灾变、维度投影、持久化）。
        /// 单位级结算在AwakenMortals和活跃超能者列表中处理。
        /// </summary>
        public static void TriggerGlobalAnnualSettlement()
        {
            ExecuteGlobalAnnualSettlement();
        }

        /// <summary>全局年度结算（每年只执行一次：战乱失控指数、凡人觉醒、灾变、维度投影、持久化）</summary>
        private static float _lastHighSpeedSettleTime = -1f;

        /// <summary>当前倍速倍率（1=正常，10000=极速）。v0.45.2 高倍速适配。</summary>
        public static float CurrentSpeedMultiplier
        {
            get
            {
                try { return Config.time_scale_asset != null ? Config.time_scale_asset.multiplier : 1f; }
                catch { return 1f; }
            }
        }

        /// <summary>是否高倍速（>50倍）。高倍速下年度结算改为真实时间节流。</summary>
        /// <remarks>v0.47.15：按帧缓存。IsHighSpeed 被命中链（每次 getHit、每次粒子生成）、
        /// 每个单位每年的结算、演出闸门调用，每秒可达数千次；而 CurrentSpeedMultiplier 里带
        /// try/catch + 静态属性链。缓存到帧级后，热路径只剩一次 int 比较。</remarks>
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
                catch { _highSpeedCached = false; }
                return _highSpeedCached;
            }
        }

    }
}
