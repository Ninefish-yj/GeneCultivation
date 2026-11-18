// ============================================================
// 文件: LifecycleRegistry.cs
// 职责: 世界加载 / 单位死亡 两类生命周期清理回调的注册与统一执行
// 设计:
//   · 注册表只保存委托，不反向依赖任何业务模块；
//   · 每个回调独立 try/catch，单个失败不影响其余回调；
//   · 按注册顺序执行，key 幂等（重复注册直接忽略）；
//   · 不持有 Actor 引用，避免长期泄漏。
// 背景: 原 EventHooks 里世界加载/死亡清理是一长串重复的 try/catch，
//       新增系统必须改 EventHooks，容易漏清理且日志难定位。
// ============================================================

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

        /// <summary>已注册的世界加载回调数（诊断用）</summary>
        public static int WorldLoadedCount => _worldLoaded.Count;

        /// <summary>已注册的单位死亡回调数（诊断用）</summary>
        public static int ActorDeathCount => _actorDeath.Count;

        /// <summary>注册世界加载（读档/新世界）后的清理回调。key 相同只保留第一次。</summary>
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

        /// <summary>注册单位死亡时的清理回调。key 相同只保留第一次。</summary>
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

        /// <summary>执行全部世界加载回调（不抛异常）。</summary>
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

        /// <summary>执行全部单位死亡回调（不抛异常，不缓存 Actor）。</summary>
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
                    // 死亡回调处于原版死亡流程内，失败只能降级为 Verbose，避免刷屏
                    DSDebug.Verbose("[Lifecycle] 死亡清理回调失败 " + entry.Key + ": " + ex.Message);
                }
            }
        }
    }
}
