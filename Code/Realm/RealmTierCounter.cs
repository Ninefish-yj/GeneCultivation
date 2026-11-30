
using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Realm
{
    public static class RealmTierCounter
    {
        internal static readonly Dictionary<int, List<Actor>> ActorsCache = new Dictionary<int, List<Actor>>();

        private const float TIER_CACHE_REBUILD_INTERVAL = 0.5f;

        private static readonly Dictionary<int, int> _tierCountCache = new Dictionary<int, int>();
        private static bool _tierCacheDirty = true;
        private static float _lastTierCacheRebuild;

        public static int GetCount(int tier)
        {
            if (_tierCacheDirty && Time.unscaledTime >= _lastTierCacheRebuild + TIER_CACHE_REBUILD_INTERVAL)
            {
                _lastTierCacheRebuild = Time.unscaledTime;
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


        public static void Rebuild()
        {
            try
            {
                _tierCountCache.Clear();
                foreach (var kv0 in ActorsCache) kv0.Value.Clear();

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
                            if (!ActorsCache.TryGetValue(tier, out list) || list == null)
                            {
                                list = new List<Actor>();
                                ActorsCache[tier] = list;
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


        public static void MarkDirty()
        {
            _tierCacheDirty = true;
        }


        public static int AliveCount(int tier)
        {
            return GetCount(tier);
        }

    }
}
