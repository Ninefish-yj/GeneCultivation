
using System;
using System.Collections.Generic;

namespace Code.Core
{
    public static class ObjectPool<T> where T : class, new()
    {
        private static readonly Stack<T> _pool = new Stack<T>();
        private static int _maxSize = 128;
        private static Action<T> _onAcquire;
        private static Action<T> _onRelease;

        public static void Init(int prewarm = 16, int maxSize = 128, Action<T> onAcquire = null, Action<T> onRelease = null)
        {
            _maxSize = maxSize;
            _onAcquire = onAcquire;
            _onRelease = onRelease;

            for (int i = 0; i < prewarm; i++)
            {
                _pool.Push(new T());
            }
        }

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

        public static void Release(T obj)
        {
            if (obj == null) return;

            _onRelease?.Invoke(obj);

            if (_pool.Count < _maxSize)
            {
                _pool.Push(obj);
            }
        }

        public static void Clear()
        {
            _pool.Clear();
        }

        public static int Count => _pool.Count;
    }

    public static class ListPool<T>
    {
        private static readonly Stack<List<T>> _pool = new Stack<List<T>>();
        private static int _maxSize = 64;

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

        public static void Release(List<T> list)
        {
            if (list == null) return;
            list.Clear();
            if (_pool.Count < _maxSize)
            {
                _pool.Push(list);
            }
        }

        public static void Clear()
        {
            _pool.Clear();
        }
    }

    public static class DictionaryPool<TKey, TValue>
    {
        private static readonly Stack<Dictionary<TKey, TValue>> _pool = new Stack<Dictionary<TKey, TValue>>();
        private static int _maxSize = 32;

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

        public static void Release(Dictionary<TKey, TValue> dict)
        {
            if (dict == null) return;
            dict.Clear();
            if (_pool.Count < _maxSize)
            {
                _pool.Push(dict);
            }
        }

        public static void Clear()
        {
            _pool.Clear();
        }
    }
}
