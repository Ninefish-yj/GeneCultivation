
using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Code.Core
{
    public static class DSDebug
    {
        public static bool EnableVerboseLog = false;


        public const int HeartbeatLogInterval = 600;

        private static string _logFilePath = null;

        private static bool _fileLogInitialized = false;

        private static void InitFileLog()
        {
            if (_fileLogInitialized) return;

            try
            {
                string modDir = Path.Combine(Application.persistentDataPath, "GeneCultivation");
                if (!Directory.Exists(modDir))
                {
                    Directory.CreateDirectory(modDir);
                }

                CleanOldLogFiles(modDir);

                string logFileName = $"debug_log_{System.DateTime.Now:yyyyMMdd_HHmmss}.txt";
                _logFilePath = Path.Combine(modDir, logFileName);

                File.WriteAllText(_logFilePath,
                    $"=== GeneCultivation Debug Log ===\n" +
                    $"时间: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                    $"游戏版本: {Application.version}\n" +
                    $"==================================\n\n");

                _fileLogInitialized = true;
                Debug.Log($"[GeneCultivation] 文件日志已初始化: {_logFilePath}");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[GeneCultivation] 文件日志初始化失败: {e.Message}");
                _fileLogInitialized = true;
            }
        }

        private static void CleanOldLogFiles(string modDir)
        {
            try
            {
                string[] logFiles = Directory.GetFiles(modDir, "debug_log_*.txt");
                if (logFiles.Length <= 20) return;

                var sortedFiles = logFiles
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(fi => fi.LastWriteTime)
                    .ToList();

                for (int i = 20; i < sortedFiles.Count; i++)
                {
                    try
                    {
                        sortedFiles[i].Delete();
                    }
                    catch { }
                }

                System.DateTime sevenDaysAgo = System.DateTime.Now.AddDays(-7);
                foreach (var fi in sortedFiles)
                {
                    if (fi.LastWriteTime < sevenDaysAgo)
                    {
                        try { fi.Delete(); } catch { }
                    }
                }
            }
            catch { }
        }

        private static void WriteToFile(string level, string message)
        {
            try
            {
                InitFileLog();

                if (string.IsNullOrEmpty(_logFilePath)) return;

                string timestamp = System.DateTime.Now.ToString("HH:mm:ss.fff");
                string logLine = $"[{timestamp}] [{level}] {message}\n";

                File.AppendAllText(_logFilePath, logLine);
            }
            catch (System.Exception)
            {
            }
        }

        private static string Prefix(string message)
        {
            if (string.IsNullOrEmpty(message)) return "[GeneCultivation] ";
            return message.StartsWith("[GeneCultivation]") ? "" : "[GeneCultivation] ";
        }

        public static void Verbose(string message)
        {
            if (!GeneCultivationConfig.EnableVerboseLog || string.IsNullOrEmpty(message)) return;

            float now = System.Environment.TickCount / 1000f;

            if (now - _verboseWindowAt >= 1f)
            {
                if (_verboseSuppressed > 0)
                    Debug.Log($"[GeneCultivation] [Verbose 节流] 最近 {now - _verboseWindowAt:F0}s 抑制 {_verboseSuppressed} 条重复/超额日志");
                _verboseWindowAt = now;
                _verboseWindowCount = 0;
                _verboseSuppressed = 0;
            }
            if (_verboseWindowCount >= VERBOSE_MAX_PER_SEC)
            {
                _verboseSuppressed++;
                VerboseSuppressedTotal++;
                return;
            }

            string key = message.Length <= 96 ? message : message.Substring(0, 96);
            _verboseCount.TryGetValue(key, out int n);
            n++;
            if (_verboseNextAt.TryGetValue(key, out float nextAt) && now < nextAt)
            {
                _verboseCount[key] = n;
                _verboseSuppressed++;
                VerboseSuppressedTotal++;
                return;
            }

            _verboseNextAt[key] = now + VERBOSE_THROTTLE_SEC;
            _verboseCount[key] = 0;
            _verboseWindowCount++;
            string suffix = n > 1 ? $"（近 {VERBOSE_THROTTLE_SEC:F0}s 共 {n} 次）" : "";
            Debug.Log(Prefix(message) + message + suffix);

            if (_verboseNextAt.Count > VERBOSE_KEY_MAX) PruneVerboseKeys(now);
        }

        private const float VERBOSE_THROTTLE_SEC = 2f;
        private const int VERBOSE_MAX_PER_SEC = 20;
        private const int VERBOSE_KEY_MAX = 512;
        private static readonly System.Collections.Generic.Dictionary<string, float> _verboseNextAt =
            new System.Collections.Generic.Dictionary<string, float>();
        private static readonly System.Collections.Generic.Dictionary<string, int> _verboseCount =
            new System.Collections.Generic.Dictionary<string, int>();
        private static float _verboseWindowAt;
        private static int _verboseWindowCount;
        private static int _verboseSuppressed;

        public static int VerboseSuppressedTotal { get; private set; }

        private static void PruneVerboseKeys(float now)
        {
            var dead = new System.Collections.Generic.List<string>();
            foreach (var kv in _verboseNextAt) if (now >= kv.Value) dead.Add(kv.Key);
            for (int i = 0; i < dead.Count; i++)
            {
                _verboseNextAt.Remove(dead[i]);
                _verboseCount.Remove(dead[i]);
            }
        }


        private const float WARN_THROTTLE_SEC = 10f;
        private const int WARN_KEY_MAX = 256;
        private static readonly System.Collections.Generic.Dictionary<string, float> _warnNextAt =
            new System.Collections.Generic.Dictionary<string, float>();
        private static readonly System.Collections.Generic.Dictionary<string, int> _warnCount =
            new System.Collections.Generic.Dictionary<string, int>();

        public static void Warning(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            float now = System.Environment.TickCount / 1000f;
            string key = message.Length <= 96 ? message : message.Substring(0, 96);

            _warnCount.TryGetValue(key, out int n);
            n++;
            if (_warnNextAt.TryGetValue(key, out float nextAt) && now < nextAt)
            {
                _warnCount[key] = n;
                return;
            }

            _warnNextAt[key] = now + WARN_THROTTLE_SEC;
            _warnCount[key] = 0;
            string suffix = n > 1 ? $"（近 {WARN_THROTTLE_SEC:F0}s 共 {n} 次）" : "";
            Debug.LogWarning(Prefix(message) + message + suffix);

            PushBread("WARN", message + suffix);
            FlushBread(false);

            if (_warnNextAt.Count > WARN_KEY_MAX) PruneWarnKeys(now);
        }

        private static void PruneWarnKeys(float now)
        {
            var dead = new System.Collections.Generic.List<string>();
            foreach (var kv in _warnNextAt) if (now >= kv.Value) dead.Add(kv.Key);
            for (int i = 0; i < dead.Count; i++)
            {
                _warnNextAt.Remove(dead[i]);
                _warnCount.Remove(dead[i]);
            }
        }

        public static void Error(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            Debug.LogError(Prefix(message) + message);
            WriteToFile("ERROR", message);
            PushBread("ERROR", message);
            FlushBread(true);
        }

        private const float DIAG_THROTTLE_SEC = 2f;
        private const int DIAG_MAX_PER_SEC = 12;
        private static readonly Dictionary<string, float> _diagNextAt = new Dictionary<string, float>();
        private static float _diagWindowAt;
        private static int _diagWindowCount;

        public static void Diagnostic(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            try
            {
                float now = System.Environment.TickCount / 1000f;
                if (now - _diagWindowAt >= 1f) { _diagWindowAt = now; _diagWindowCount = 0; }
                if (_diagWindowCount >= DIAG_MAX_PER_SEC) return;

                string key = message.Length <= 96 ? message : message.Substring(0, 96);
                if (_diagNextAt.TryGetValue(key, out float nextAt) && now < nextAt) return;
                _diagNextAt[key] = now + DIAG_THROTTLE_SEC;
                _diagWindowCount++;

                WriteToFile("DIAG", message);
                Debug.Log("[GeneCultivation] " + message);
            }
            catch (System.Exception)
            {
            }
        }



        private const int BreadCap = 200;
        private const float BreadFlushSec = 60f;
        private static readonly string[] _breadRing = new string[BreadCap];
        private static int _breadHead;
        private static int _breadCount;
        private static float _breadLastFlush = -999f;
        private static string _breadPath;

        private static void PushBread(string level, string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            _breadRing[_breadHead] = "[" + System.DateTime.Now.ToString("HH:mm:ss.fff")
                + "] [" + level + "] " + message;
            _breadHead = (_breadHead + 1) % BreadCap;
            if (_breadCount < BreadCap) _breadCount++;
        }

        private static void FlushBread(bool force)
        {
            float now = System.Environment.TickCount / 1000f;
            if (!force && now - _breadLastFlush < BreadFlushSec) return;
            _breadLastFlush = now;
            try
            {
                if (_breadCount == 0) return;
                if (string.IsNullOrEmpty(_breadPath))
                {
                    InitFileLog();
                    if (string.IsNullOrEmpty(_logFilePath)) return;
                    _breadPath = Path.Combine(Path.GetDirectoryName(_logFilePath), "breadcrumb.txt");
                }

                var sb = new System.Text.StringBuilder(_breadCount * 64 + 128);
                sb.Append("=== GeneCultivation 崩溃面包屑（最近 ").Append(_breadCount).Append(" 条，")
                  .Append(System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append("）===\n");
                sb.Append("提示：闪退后重启游戏，本文件保留崩溃前最后一段轨迹。\n\n");
                int start = _breadCount < BreadCap ? 0 : _breadHead;
                for (int i = 0; i < _breadCount; i++)
                {
                    string line = _breadRing[(start + i) % BreadCap];
                    if (!string.IsNullOrEmpty(line)) sb.Append(line).Append('\n');
                }
                File.WriteAllText(_breadPath, sb.ToString());
            }
            catch (System.Exception)
            {
            }
        }

        public static void FlushBreadNow() { FlushBread(true); }

        /// <summary>外部（Safe.Report 等）写一条面包屑并立即落盘，复用现有 ring + FlushBread 封装。</summary>
        public static void Breadcrumb(string level, string message)
        {
            try
            {
                PushBread(level, message);
                FlushBread(true);
            }
            catch (System.Exception)
            {
            }
        }

        public static string BreadcrumbPath
        {
            get
            {
                try
                {
                    FlushBread(true);
                    return System.IO.File.Exists(_breadPath) ? _breadPath : null;
                }
                catch { return null; }
            }
        }

        public static void ClearLogFile()
        {
            try
            {
                if (!_fileLogInitialized) InitFileLog();
                if (string.IsNullOrEmpty(_logFilePath) || !File.Exists(_logFilePath)) return;

                File.WriteAllText(_logFilePath,
                    $"=== GeneCultivation Debug Log (已清空) ===\n" +
                    $"时间: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                    $"==================================\n\n");
                Debug.Log("[GeneCultivation] 调试日志已清空: " + _logFilePath);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[GeneCultivation] 清空日志失败: " + e.Message);
            }
        }
    }
}
