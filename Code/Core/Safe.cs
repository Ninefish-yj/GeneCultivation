// ============================================================
// 文件: Code/Core/Safe.cs
// 职责: 统一异常边界——把"静默吞掉"换成"可观测但不刷屏"。
// 用法: Safe.Run("区域", () => { ... })、Safe.Report("区域", e)
// 特性: 每个标签独立节流（默认 5 秒一条），并累计次数供调试面板读取。
// ============================================================

using System;
using System.Collections.Generic;

namespace Code.Core
{
    public static class Safe
    {
        private const float DEFAULT_INTERVAL = 5f;

        private static readonly Dictionary<string, float> _nextLogAt = new Dictionary<string, float>();
        private static readonly Dictionary<string, int> _counts = new Dictionary<string, int>();

        /// <summary>执行一段可能抛异常的代码；异常被记录而不外泄</summary>
        public static void Run(string pTag, Action pAction, float pInterval = DEFAULT_INTERVAL)
        {
            try
            {
                pAction?.Invoke();
            }
            catch (Exception e)
            {
                Report(pTag, e, pInterval);
            }
        }

        /// <summary>有返回值版本：异常时返回 default</summary>
        public static T Run<T>(string pTag, Func<T> pFunc, T pFallback = default(T), float pInterval = DEFAULT_INTERVAL)
        {
            try
            {
                if (pFunc == null) return pFallback;
                return pFunc();
            }
            catch (Exception e)
            {
                Report(pTag, e, pInterval);
                return pFallback;
            }
        }

        /// <summary>记录一次异常（按标签节流，累计计数不丢）</summary>
        public static void Report(string pTag, Exception e, float pInterval = DEFAULT_INTERVAL)
        {
            if (string.IsNullOrEmpty(pTag)) pTag = "未分类";
            _counts.TryGetValue(pTag, out int n);
            _counts[pTag] = n + 1;

            float now = System.Environment.TickCount / 1000f;   // v0.47.49：改用托管时钟（可能被非主线程调用）
            if (_nextLogAt.TryGetValue(pTag, out float next) && now < next) return;
            _nextLogAt[pTag] = now + pInterval;

            // 首次报完整消息，之后报"累计次数 + 消息"
            DSDebug.Warning($"[安全边界] {pTag} 第{n + 1}次: {e?.GetType().Name}: {e?.Message}");
        }

        /// <summary>某标签的累计异常次数</summary>
        public static int CountOf(string pTag)
        {
            return !string.IsNullOrEmpty(pTag) && _counts.TryGetValue(pTag, out int n) ? n : 0;
        }

        /// <summary>全部计数（调试面板用）</summary>
        public static IReadOnlyDictionary<string, int> Counters
        {
            get { return _counts; }
        }

        /// <summary>世界切换时清理（避免跨档残留）</summary>
        public static void Reset()
        {
            _nextLogAt.Clear();
            _counts.Clear();
        }
    }
}
