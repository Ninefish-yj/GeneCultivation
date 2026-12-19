
using System;
using UnityEngine;

namespace Code.Core
{
    public static class StatusHelper
    {
        public static bool HasStatus(BaseSimObject obj, string statusId)
        {
            try
            {
                if (obj == null || string.IsNullOrEmpty(statusId)) return false;
                return obj.hasStatus(statusId);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UtilityHelpers", __safeEx); return false; }
        }
    }
}

namespace Code.Data
{
    public static class ActorDataAccessor
    {
        private static System.Reflection.FieldInfo _dataField;
        private static System.Reflection.FieldInfo _statsField;
        private static bool _resolved = false;

        private static void EnsureResolved()
        {
            if (_resolved) return;
            _resolved = true;
            try
            {
                _dataField = typeof(Actor).GetField("data",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                _statsField = typeof(Actor).GetField("stats",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            }
            catch (System.Exception e) { Code.Core.Safe.Report("UtilityHelpers", e); }
        }

        public static void Init()
        {
            EnsureResolved();
            Code.Core.DSDebug.Verbose("[GeneCultivation] ActorDataAccessor 反射模式 data=" + (_dataField != null) + " stats=" + (_statsField != null));
        }

        private struct DataCacheEntry
        {
            public ActorData Data;
            public float Expire;
        }

        private const float DATA_CACHE_TTL = 1f;
        private const int DATA_CACHE_PRUNE_AT = 512;

        private static readonly System.Collections.Generic.Dictionary<Actor, DataCacheEntry> _dataCache =
            new System.Collections.Generic.Dictionary<Actor, DataCacheEntry>();
        private static readonly System.Collections.Generic.List<Actor> _dataPruneBuf =
            new System.Collections.Generic.List<Actor>();

        private static readonly object _dataCacheLock = new object();

        public static ActorData GetData(Actor actor)
        {
            if (actor == null) return null;
            EnsureResolved();
            if (_dataField == null) return null;

            float now = Time.unscaledTime;
            lock (_dataCacheLock)
            {
                try
                {
                    if (_dataCache.TryGetValue(actor, out DataCacheEntry e) && now < e.Expire) return e.Data;
                }
                catch (System.Exception __safeEx)
                { Code.Core.Safe.Report("UtilityHelpers", __safeEx); Code.Core.Safe.Run("UtilityHelpers", () => { _dataCache.Clear(); }); }

                ActorData data = null;
                try { data = _dataField.GetValue(actor) as ActorData; }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("UtilityHelpers", __safeEx); }

                try
                {
                    _dataCache[actor] = new DataCacheEntry { Data = data, Expire = now + DATA_CACHE_TTL };
                    if (_dataCache.Count > DATA_CACHE_PRUNE_AT) PruneDataCacheLocked(now);
                }
                catch (System.Exception __safeEx)
                { Code.Core.Safe.Report("UtilityHelpers", __safeEx); Code.Core.Safe.Run("UtilityHelpers", () => { _dataCache.Clear(); }); }
                return data;
            }
        }

        private static void PruneDataCacheLocked(float now)
        {
            _dataPruneBuf.Clear();
            foreach (var kv in _dataCache)
            {
                if (kv.Key == null) continue;
                if (now >= kv.Value.Expire) _dataPruneBuf.Add(kv.Key);
            }
            for (int i = 0; i < _dataPruneBuf.Count; i++) _dataCache.Remove(_dataPruneBuf[i]);
            _dataPruneBuf.Clear();

            if (_dataCache.Count > DATA_CACHE_PRUNE_AT * 2) _dataCache.Clear();
        }

        public static BaseStats GetStats(Actor actor)
        {
            if (actor == null) return null;
            EnsureResolved();
            if (_statsField == null) return null;
            try { return _statsField.GetValue(actor) as BaseStats; }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UtilityHelpers", __safeEx); return null; }
        }

        public static void SetData(Actor actor, ActorData data)
        {
            if (actor == null) return;
            EnsureResolved();
            if (_dataField == null) return;
            try
            {
                _dataField.SetValue(actor, data);
                lock (_dataCacheLock) { _dataCache.Remove(actor); }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UtilityHelpers", __safeEx); }
        }
    }
}
