
using System;
using System.Collections.Generic;

namespace Code.Core
{
    public static class Safe
    {
        private const float DEFAULT_INTERVAL = 5f;

        public static bool PanicMode { get; private set; }
        private static float _panicWindowStart;
        private static int _panicWindowCount;
        private const int PANIC_THRESHOLD = 200;
        /// <summary>熔断持续时间：到期自动解除并补一条"期间共上报 N 次异常"汇总，恢复每帧演出。</summary>
        private const float PANIC_RECOVER_SEC = 30f;
#if UNIT_TESTS
        internal static float PanicRecoverSec = PANIC_RECOVER_SEC;
#else
        private static readonly float PanicRecoverSec = PANIC_RECOVER_SEC;
#endif
        private static float _panicAt;
        private static int _panicReports;

        private static readonly Dictionary<string, float> _nextLogAt = new Dictionary<string, float>();
        private static readonly Dictionary<string, int> _counts = new Dictionary<string, int>();
        /// <summary>每个 tag 最近一次真正落日志时的累计次数（用于下次日志补"已累计 N 次"）。</summary>
        private static readonly Dictionary<string, int> _lastLogged = new Dictionary<string, int>();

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

        public static void Report(string pTag, Exception e, float pInterval = DEFAULT_INTERVAL)
        {
            if (string.IsNullOrEmpty(pTag)) pTag = "未分类";
            _counts.TryGetValue(pTag, out int n);
            _counts[pTag] = n + 1;

            float now = System.Environment.TickCount / 1000f;
            if (PanicMode)
            {
                _panicReports++;
                // 熔断到期自动解除：补一条汇总，告诉实机日志熔断期间到底压了多少条异常。
                if (now - _panicAt >= PanicRecoverSec)
                {
                    int total = _panicReports;
                    float dur = now - _panicAt;
                    PanicMode = false;
                    _panicWindowStart = 0f;
                    _panicWindowCount = 0;
                    _panicReports = 0;
                    DSDebug.Warning($"[安全边界] 异常熔断解除（持续 {dur:F0}s，期间共上报 {total} 次异常；已恢复每帧演出）");
                }
            }
            if (!PanicMode)
            {
                if (_panicWindowStart <= 0f || now - _panicWindowStart > 5f) { _panicWindowStart = now; _panicWindowCount = 0; }
                _panicWindowCount++;
                if (_panicWindowCount >= PANIC_THRESHOLD)
                {
                    PanicMode = true;
                    _panicAt = now;
                    _panicReports = 0;
                    int totalAll = 0;
                    foreach (var kv in _counts) totalAll += kv.Value;
                    Code.Core.BootTrace.Step("异常熔断：5s 内 " + _panicWindowCount + " 次异常，已停用每帧演出");
                    DSDebug.Warning("[安全边界] 异常风暴，已熔断：本轮停用所有每帧演出/战斗系统（5s 内 " + _panicWindowCount + " 次，累计 " + totalAll + " 次）");
                }
            }
            bool early = n < 3;
            if (!early && _nextLogAt.TryGetValue(pTag, out float next) && now < next) return;
            _nextLogAt[pTag] = now + 300f;

            int totalNow = n + 1;
            int lastLogged;
            _lastLogged.TryGetValue(pTag, out lastLogged);
            _lastLogged[pTag] = totalNow;
            int since = totalNow - lastLogged;
            string burst = since > 1 ? $"（距上次日志期间已抑制/累计 {since - 1} 次，共 {totalNow} 次）" : "";

            string where = "";
            try
            {
                string st = e?.StackTrace;
                if (!string.IsNullOrEmpty(st))
                {
                    int nl = st.IndexOf('\n');
                    where = " @" + (nl > 0 ? st.Substring(0, nl) : st).Trim();
                    if (where.Length > 180) where = where.Substring(0, 180);
                }
            }
            catch (Exception) { }
            DSDebug.Warning($"[安全边界] {pTag} 第{totalNow}次: {e?.GetType().Name}: {e?.Message}{where}{burst}");

            if (GeneCultivationConfig.StrictExceptionLog)
            {
                try
                {
                    DSDebug.Breadcrumb("EXC", $"{pTag} 第{totalNow}次: {e?.GetType().Name}: {e?.Message}{where}{burst}");
                }
                catch (Exception) { }
            }
        }

        public static int CountOf(string pTag)
        {
            return !string.IsNullOrEmpty(pTag) && _counts.TryGetValue(pTag, out int n) ? n : 0;
        }

#if UNIT_TESTS
        /// <summary>测试用：把各 tag 的限流窗口直接置为到期，便于验证"下次日志补累计次数"。</summary>
        internal static void ExpireThrottleForTests() { _nextLogAt.Clear(); }
#endif

        public static IReadOnlyDictionary<string, int> Counters
        {
            get { return _counts; }
        }

        public static void Reset()
        {
            _nextLogAt.Clear();
            _counts.Clear();
            _lastLogged.Clear();
            PanicMode = false;
            _panicWindowStart = 0f;
            _panicWindowCount = 0;
            _panicAt = 0f;
            _panicReports = 0;
        }
    }
}
