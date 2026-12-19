
using System.Reflection;
using UnityEngine;

namespace Code.Core
{
    public static class DSReflectionHelper
    {
        private static FieldInfo _eraManagerField;
        private static FieldInfo _mapStatsField;
        private static bool _resolved = false;

        private static void EnsureResolved()
        {
            if (_resolved) return;
            _resolved = true;
            try
            {
                _eraManagerField = typeof(MapBox).GetField("era_manager",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                _mapStatsField = typeof(MapBox).GetField("map_stats",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            }
            catch (System.Exception e) { Code.Core.Safe.Report("DSReflectionHelper", e); }
        }

        public static MapStats GetMapStats()
        {
            try
            {
                if (World.world == null) return null;
                EnsureResolved();
                if (_mapStatsField == null) return null;
                return _mapStatsField.GetValue(World.world) as MapStats;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DSReflectionHelper", __safeEx); return null; }
        }

        public static WorldAgeManager GetEraManager()
        {
            try
            {
                if (World.world == null) return null;
                EnsureResolved();
                if (_eraManagerField == null) return null;
                return _eraManagerField.GetValue(World.world) as WorldAgeManager;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DSReflectionHelper", __safeEx); return null; }
        }

        public static float GetWorldTime()
        {
            try
            {
                MapStats mapStats = GetMapStats();
                if (mapStats == null) return 0f;
                return (float)mapStats.world_time;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DSReflectionHelper", __safeEx); return 0f; }
        }

        public static long? GetNextId(string prefix)
        {
            try
            {
                MapStats mapStats = GetMapStats();
                if (mapStats == null) return null;
                return mapStats.getNextId(prefix);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DSReflectionHelper", __safeEx); return null; }
        }

        public static void SafeAddStatusEffect(Actor actor, string statusId, float duration, bool addToUI = true)
        {
            // 收口到 DSStatusManager 唯一入口：EnsureRegistered → addStatusEffect → hasStatus 复核 → 附着精灵接线；
            // 本方法仅保留薄包装兼容既有调用点，不再直调 addStatusEffect 旁路。
            DSStatusManager.SafeAddStatusEffect(actor, statusId, duration, addToUI);
        }
    }
}
