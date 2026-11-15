// ============================================================
// 文件: Code/Realm/RealmTierCounter.cs
// 职责: 每阶存活数量缓存（含 0.5s 重建节流 + 每阶单位列表缓存）。
// 说明: v0.47.22 从 RealmJudge 抽出；RealmJudge 保留 GetTierCount/RebuildTierCountCache/
//       MarkTierCacheDirty 三个公开门面。
// ============================================================

using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Realm
{
    public static class RealmTierCounter
    {
        /// <summary>每阶存活单位列表（供"名额已满"时挑挑战者，避免扫全图）</summary>
        internal static readonly Dictionary<int, List<Actor>> ActorsCache = new Dictionary<int, List<Actor>>();

        private const float TIER_CACHE_REBUILD_INTERVAL = 0.5f;

        private static readonly Dictionary<int, int> _tierCountCache = new Dictionary<int, int>();
        private static readonly Dictionary<int, List<Actor>> _tierActorsCache = new Dictionary<int, List<Actor>>();   // v0.39.47
        private static bool _tierCacheDirty = true; // 标记缓存是否需要重建
        private static float _lastTierCacheRebuild;                        // v0.39.47 上次重建时间

        public static int GetCount(int tier)
        {
            // v0.39.47：重建节流。SetRealmTier 每次突破都会 MarkDirty，
            // 而突破校验会频繁查计数；若每次都重建 = 每突破一次扫全图 → O(n²) 卡死。
            // 改为最多每 0.5 秒重建一次，期间返回旧值（计数短暂滞后可接受）。
            if (_tierCacheDirty && Time.unscaledTime >= _lastTierCacheRebuild + TIER_CACHE_REBUILD_INTERVAL)
            {
                _lastTierCacheRebuild = Time.unscaledTime;
                // v0.47.0：全图重建耗时归因（死亡风暴期间会 0.5 秒一次）
                long perfT0 = Code.Core.PerfMeter.Begin();
                try { Rebuild(); }
                finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.TierCache, perfT0); }
            }
            
            int count;
            if (_tierCountCache.TryGetValue(tier, out count))
            {
                return count;
            }
            return 0;
        }

        /// <summary>重建境界计数缓存（游戏加载时调用一次）</summary>

        public static void Rebuild()
        {
            try
            {
                _tierCountCache.Clear();
                // v0.39.47：同时缓存每阶的存活单位列表，避免"名额已满"时每次突破都扫全图找挑战者
                _tierActorsCache.Clear();
                
                foreach (var actor in World.world.units)
                {
                    if (actor != null && actor.isAlive())
                    {
                        int tier = CultivationData.GetRealmTier(actor);
                        if (tier > 0)
                        {
                            if (_tierCountCache.ContainsKey(tier))
                                _tierCountCache[tier]++;
                            else
                                _tierCountCache[tier] = 1;

                            List<Actor> list;
                            if (!_tierActorsCache.TryGetValue(tier, out list) || list == null)
                            {
                                list = new List<Actor>();
                                _tierActorsCache[tier] = list;
                            }
                            list.Add(actor);
                        }
                    }
                }
                
                _tierCacheDirty = false;
                DSDebug.Verbose($"[GeneCultivation] 境界计数缓存已重建：11阶={GetCount(11)}, 12阶={GetCount(12)}, 13阶={GetCount(13)}");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 重建境界计数缓存失败: " + e.Message);
            }
        }

        /// <summary>标记缓存需要更新（突破/跌落/死亡时调用）</summary>

        public static void MarkDirty()
        {
            _tierCacheDirty = true;
        }

        /// <summary>v0.27.36 大境界突破升级动画：按境界名/定义分五级演出（光柱升腾+星屑+场域环/冲击波+震屏+慢动作）。
        /// v0.27.52 觉醒（1阶）收敛：基因双螺旋光带从脚下升起+3星点（非圆贴身，无环无法阵无光晕）；2-3阶小光柱+基因双螺旋——4阶以下不过度。</summary>
        // ============================================================
        // 突破/觉醒演出（v0.47.21：实现迁到 RealmBreakthroughFx，此处保留公开签名）
        // ============================================================

        public static int AliveCount(int tier)
        {
            // v0.39.47：走境界计数缓存（原来每次突破都扫全图，10 阶大量突破时 N×K 次全表遍历）
            return GetCount(tier);
        }

        /// <summary>根据境界授予挂钩的状态特质（登神化身、维度投影等）</summary>
    }
}
