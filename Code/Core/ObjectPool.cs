// ============================================================
// 通用对象池（ObjectPool）
// 设计来源：外交大修 StatsPool
//
// 核心设计：
//   · 泛型对象池，支持任何类类型
//   · 自动扩容，最大容量限制
//   · 获取时自动调用工厂方法创建
//   · 回收时自动清理状态
//   · 线程安全（单线程游戏，无需锁）
// ============================================================

using System;
using System.Collections.Generic;

namespace Code.Core
{
    /// <summary>
    /// 通用对象池，减少GC分配压力
    /// </summary>
    /// <typeparam name="T">池化对象类型</typeparam>
    public static class ObjectPool<T> where T : class, new()
    {
        private static readonly Stack<T> _pool = new Stack<T>();
        private static int _maxSize = 128;
        private static Action<T> _onAcquire;
        private static Action<T> _onRelease;

        /// <summary>初始化对象池</summary>
        /// <param name="prewarm">预热数量（预创建多少个对象）</param>
        /// <param name="maxSize">最大池大小</param>
        /// <param name="onAcquire">获取时回调（可选）</param>
        /// <param name="onRelease">回收时回调（可选）</param>
        public static void Init(int prewarm = 16, int maxSize = 128, Action<T> onAcquire = null, Action<T> onRelease = null)
        {
            _maxSize = maxSize;
            _onAcquire = onAcquire;
            _onRelease = onRelease;

            // 预热
            for (int i = 0; i < prewarm; i++)
            {
                _pool.Push(new T());
            }
        }

        /// <summary>从池中获取对象</summary>
        public static T Acquire()
        {
            T obj;
            if (_pool.Count > 0)
            {
                obj = _pool.Pop();
            }
            else
            {
                obj = new T();
            }

            _onAcquire?.Invoke(obj);
            return obj;
        }

        /// <summary>回收对象到池中</summary>
        public static void Release(T obj)
        {
            if (obj == null) return;

            _onRelease?.Invoke(obj);

            if (_pool.Count < _maxSize)
            {
                _pool.Push(obj);
            }
            // 超过最大容量就丢弃，让GC回收
        }

        /// <summary>清空池</summary>
        public static void Clear()
        {
            _pool.Clear();
        }

        /// <summary>当前池大小</summary>
        public static int Count => _pool.Count;
    }

    /// <summary>
    /// 列表对象池——专门用于List<T>的复用
    /// </summary>
    public static class ListPool<T>
    {
        private static readonly Stack<List<T>> _pool = new Stack<List<T>>();
        private static int _maxSize = 64;

        /// <summary>从池中获取List</summary>
        public static List<T> Acquire()
        {
            if (_pool.Count > 0)
            {
                var list = _pool.Pop();
                list.Clear();
                return list;
            }
            return new List<T>();
        }

        /// <summary>回收List到池中</summary>
        public static void Release(List<T> list)
        {
            if (list == null) return;
            list.Clear();
            if (_pool.Count < _maxSize)
            {
                _pool.Push(list);
            }
        }

        /// <summary>清空池</summary>
        public static void Clear()
        {
            _pool.Clear();
        }
    }

    /// <summary>
    /// 字典对象池——专门用于Dictionary<TKey, TValue>的复用
    /// </summary>
    public static class DictionaryPool<TKey, TValue>
    {
        private static readonly Stack<Dictionary<TKey, TValue>> _pool = new Stack<Dictionary<TKey, TValue>>();
        private static int _maxSize = 32;

        /// <summary>从池中获取Dictionary</summary>
        public static Dictionary<TKey, TValue> Acquire()
        {
            if (_pool.Count > 0)
            {
                var dict = _pool.Pop();
                dict.Clear();
                return dict;
            }
            return new Dictionary<TKey, TValue>();
        }

        /// <summary>回收Dictionary到池中</summary>
        public static void Release(Dictionary<TKey, TValue> dict)
        {
            if (dict == null) return;
            dict.Clear();
            if (_pool.Count < _maxSize)
            {
                _pool.Push(dict);
            }
        }

        /// <summary>清空池</summary>
        public static void Clear()
        {
            _pool.Clear();
        }
    }
}
