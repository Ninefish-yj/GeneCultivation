
using System;
using System.Collections.Generic;

namespace Code.Core
{
    public static class LifecycleRegistry
    {
        private sealed class Entry<T>
        {
            public string Key;
            public T Callback;
        }

        private static readonly List<Entry<Action>> _worldLoaded = new List<Entry<Action>>();
        private static readonly List<Entry<Action<Actor>>> _actorDeath = new List<Entry<Action<Actor>>>();
        private static readonly HashSet<string> _worldLoadedKeys = new HashSet<string>();
        private static readonly HashSet<string> _actorDeathKeys = new HashSet<string>();

        public static int WorldLoadedCount => _worldLoaded.Count;

        public static int ActorDeathCount => _actorDeath.Count;

        public static void RegisterWorldLoaded(string key, Action callback)
        {
            if (string.IsNullOrEmpty(key) || callback == null) return;
            if (!_worldLoadedKeys.Add(key))
            {
                DSDebug.Warning("[Lifecycle] 重复注册世界加载回调: " + key);
                return;
            }
            _worldLoaded.Add(new Entry<Action> { Key = key, Callback = callback });
        }

        public static void RegisterActorDeath(string key, Action<Actor> callback)
        {
            if (string.IsNullOrEmpty(key) || callback == null) return;
            if (!_actorDeathKeys.Add(key))
            {
                DSDebug.Warning("[Lifecycle] 重复注册单位死亡回调: " + key);
                return;
            }
            _actorDeath.Add(new Entry<Action<Actor>> { Key = key, Callback = callback });
        }

        public static void RunWorldLoaded()
        {
            if (_worldLoaded.Count == 0) return;

            int failed = 0;
            for (int i = 0; i < _worldLoaded.Count; i++)
            {
                var entry = _worldLoaded[i];
                try
                {
                    entry.Callback();
                }
                catch (Exception ex)
                {
                    failed++;
                    DSDebug.Warning("[Lifecycle] 世界加载回调失败 " + entry.Key + ": " + ex.Message);
                }
            }

            DSDebug.Verbose("[Lifecycle] 世界加载回调 " + _worldLoaded.Count + " 个，失败 " + failed + " 个");
        }

        public static void RunActorDeath(Actor actor)
        {
            if (actor == null || _actorDeath.Count == 0) return;

            for (int i = 0; i < _actorDeath.Count; i++)
            {
                var entry = _actorDeath[i];
                try
                {
                    entry.Callback(actor);
                }
                catch (Exception ex)
                {
                    DSDebug.Verbose("[Lifecycle] 死亡清理回调失败 " + entry.Key + ": " + ex.Message);
                }
            }
        }
    }
}
