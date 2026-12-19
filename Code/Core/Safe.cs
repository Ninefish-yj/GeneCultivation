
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

        private static readonly Dictionary<string, float> _nextLogAt = new Dictionary<string, float>();
        private static readonly Dictionary<string, int> _counts = new Dictionary<string, int>();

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
            if (!PanicMode)
            {
                if (_panicWindowStart <= 0f || now - _panicWindowStart > 5f) { _panicWindowStart = now; _panicWindowCount = 0; }
                _panicWindowCount++;
                if (_panicWindowCount >= PANIC_THRESHOLD)
                {
                    PanicMode = true;
                    Code.Core.BootTrace.Step("异常熔断：5s 内 " + _panicWindowCount + " 次异常，已停用每帧演出");
                    DSDebug.Warning("[安全边界] 异常风暴，已熔断：本轮停用所有每帧演出/战斗系统");
                }
            }
            bool early = n < 3;
            if (!early && _nextLogAt.TryGetValue(pTag, out float next) && now < next) return;
            _nextLogAt[pTag] = now + 300f;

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
            DSDebug.Warning($"[安全边界] {pTag} 第{n + 1}次: {e?.GetType().Name}: {e?.Message}{where}");

            if (GeneCultivationConfig.StrictExceptionLog)
            {
                try
                {
                    DSDebug.Breadcrumb("EXC", $"{pTag} 第{n + 1}次: {e?.GetType().Name}: {e?.Message}{where}");
                }
                catch (Exception) { }
            }
        }

        public static int CountOf(string pTag)
        {
            return !string.IsNullOrEmpty(pTag) && _counts.TryGetValue(pTag, out int n) ? n : 0;
        }

        public static IReadOnlyDictionary<string, int> Counters
        {
            get { return _counts; }
        }

        public static void Reset()
        {
            _nextLogAt.Clear();
            _counts.Clear();
        }
    }
}
