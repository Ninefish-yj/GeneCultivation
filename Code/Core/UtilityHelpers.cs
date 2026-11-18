
using System;
using UnityEngine;

namespace Code.Core
{
    /// <summary>
    /// 状态检查辅助
    /// </summary>
    public static class StatusHelper
    {
        /// <summary>直接调用hasStatus方法</summary>
        public static bool HasStatus(BaseSimObject obj, string statusId)
        {
            try
            {
                if (obj == null || string.IsNullOrEmpty(statusId)) return false;
                return obj.hasStatus(statusId);
            }
            catch
            {
                return false;
            }
        }
    }
}

namespace Code.Data
{
    /// <summary>
    /// Actor数据访问器（v0.21.47 反射版）
    /// 运行时 Actor.data / Actor.stats 为 internal，直接访问抛 FieldAccessException。
    /// 改用反射 + FieldInfo 缓存，兼容 publicized / 非 publicized 环境。
    /// </summary>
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
            catch (System.Exception e) { Code.Core.DSDebug.Warning("[ActorDataAccessor] 字段解析失败: " + e.Message); }
        }

        /// <summary>初始化（反射模式，保留空方法兼容）</summary>
        public static void Init()
        {
            EnsureResolved();
            Code.Core.DSDebug.Verbose("[GeneCultivation] ActorDataAccessor 反射模式 data=" + (_dataField != null) + " stats=" + (_statsField != null));
        }

        // ---- v0.39.37：ActorData 引用缓存 ----
        // 反射 getter 每次 ~100ns 级，全模组 thousands/s；而 actor.data 这个**引用**几乎不变
        // （只在召唤初始化时被 SetData 换掉），所以缓存引用本身是安全的：
        // 缓存的是对象引用，里面的 custom_data_* 内容仍是实时的。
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

        // v0.47.31：Dictionary 非线程安全。0.51 的 AI/成长事件可能在批处理线程里回调 getName → GetData，
        // 与主线程写入同一缓存会撞出 Dictionary.TryInsert 的 IndexOutOfRange（实测已发生 9+ 次）。
        private static readonly object _dataCacheLock = new object();

        /// <summary>获取 Actor 的 data 字段（反射 + 按单位缓存 1 秒，线程安全）</summary>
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
                catch (System.Exception)
                {
                    try { _dataCache.Clear(); } catch { }
                }

                ActorData data = null;
                try { data = _dataField.GetValue(actor) as ActorData; }
                catch { }

                try
                {
                    _dataCache[actor] = new DataCacheEntry { Data = data, Expire = now + DATA_CACHE_TTL };
                    if (_dataCache.Count > DATA_CACHE_PRUNE_AT) PruneDataCacheLocked(now);
                }
                catch (System.Exception)
                {
                    try { _dataCache.Clear(); } catch { }
                }
                return data;
            }
        }

        /// <summary>清理已销毁单位/过期条目；异常膨胀时整体丢弃</summary>
        private static void PruneDataCacheLocked(float now)
        {
            _dataPruneBuf.Clear();
            foreach (var kv in _dataCache)
            {
                // v0.45.4：key为null时不加入清理列表，否则Remove(null)会抛ArgumentNullException
                if (kv.Key == null) continue;
                if (now >= kv.Value.Expire) _dataPruneBuf.Add(kv.Key);
            }
            for (int i = 0; i < _dataPruneBuf.Count; i++) _dataCache.Remove(_dataPruneBuf[i]);
            _dataPruneBuf.Clear();

            if (_dataCache.Count > DATA_CACHE_PRUNE_AT * 2) _dataCache.Clear();
        }

        /// <summary>获取 Actor 的 stats 字段（反射）</summary>
        public static BaseStats GetStats(Actor actor)
        {
            if (actor == null) return null;
            EnsureResolved();
            if (_statsField == null) return null;
            try { return _statsField.GetValue(actor) as BaseStats; }
            catch { return null; }
        }

        /// <summary>设置 Actor 的 data 字段（反射，用于召唤单位初始化）；写后失效缓存</summary>
        public static void SetData(Actor actor, ActorData data)
        {
            if (actor == null) return;
            EnsureResolved();
            if (_dataField == null) return;
            try
            {
                _dataField.SetValue(actor, data);
                lock (_dataCacheLock) { _dataCache.Remove(actor); }   // v0.47.31：缓存失效也要加锁
            }
            catch { }
        }
    }
}
