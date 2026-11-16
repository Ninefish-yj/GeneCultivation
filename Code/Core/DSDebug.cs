// ============================================================

using UnityEngine;
using System.IO;
using System.Linq;

namespace Code.Core
{
    /// <summary>
    /// 基因修炼调试日志控制
    /// 全局开关，控制是否输出详细调试信息
    /// </summary>
    public static class DSDebug
    {
        /// <summary>是否启用详细调试日志（默认关闭，避免刷屏）</summary>
        public static bool EnableVerboseLog = false;

        /// <summary>是否启用基本日志（模组加载/错误等，默认开启）</summary>

        /// <summary>心跳日志输出间隔（帧），默认600帧约10秒</summary>
        public const int HeartbeatLogInterval = 600;

        /// <summary>文件日志路径</summary>
        private static string _logFilePath = null;

        /// <summary>文件日志是否已初始化</summary>
        private static bool _fileLogInitialized = false;

        /// <summary>初始化文件日志</summary>
        private static void InitFileLog()
        {
            if (_fileLogInitialized) return;

            try
            {
                // 获取模组目录
                string modDir = Path.Combine(Application.persistentDataPath, "GeneCultivation");
                if (!Directory.Exists(modDir))
                {
                    Directory.CreateDirectory(modDir);
                }

                // 清理旧日志文件（只保留最近20个，删除超过7天的）
                CleanOldLogFiles(modDir);

                // 日志文件路径（按日期命名）
                string logFileName = $"debug_log_{System.DateTime.Now:yyyyMMdd_HHmmss}.txt";
                _logFilePath = Path.Combine(modDir, logFileName);

                // 写入日志头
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
                _fileLogInitialized = true; // 标记为已初始化，避免重复尝试
            }
        }

        /// <summary>清理旧日志文件（只保留最近20个，删除超过7天的）</summary>
        private static void CleanOldLogFiles(string modDir)
        {
            try
            {
                string[] logFiles = Directory.GetFiles(modDir, "debug_log_*.txt");
                if (logFiles.Length <= 20) return;

                // 按修改时间排序（最新的在前）
                var sortedFiles = logFiles
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(fi => fi.LastWriteTime)
                    .ToList();

                // 删除超过20个的旧文件
                for (int i = 20; i < sortedFiles.Count; i++)
                {
                    try
                    {
                        sortedFiles[i].Delete();
                    }
                    catch { }
                }

                // 同时删除超过7天的文件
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

        /// <summary>写入文件日志</summary>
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
                // 文件日志失败时静默处理，不影响游戏
            }
        }

        /// <summary>输出详细调试日志（仅在GeneCultivationConfig.EnableVerboseLog=true时输出）</summary>
        /// <summary>v0.26.78：消息里已经自带 [GeneCultivation] 前缀时不再重复加，避免 "[GeneCultivation] [GeneCultivation] …"</summary>
        private static string Prefix(string message)
        {
            if (string.IsNullOrEmpty(message)) return "[GeneCultivation] ";
            return message.StartsWith("[GeneCultivation]") ? "" : "[GeneCultivation] ";
        }

        public static void Verbose(string message)
        {
            if (!GeneCultivationConfig.EnableVerboseLog || string.IsNullOrEmpty(message)) return;

            float now = System.Environment.TickCount / 1000f;

            // v0.48.1：Verbose 两级节流——同一消息 2 秒内只出一条；全局每秒最多 20 条。
            // 详细日志常被每帧/每单位调用冲爆，节流后仍能看清"发生了什么"，但不会刷屏。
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

        /// <summary>累计被节流抑制的 Verbose 条数（调试面板可读）</summary>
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

        /// <summary>输出基本日志（在EnableBasicLog=true时输出）</summary>

        /// <summary>输出警告日志（始终输出）</summary>
        // v0.47.47：警告按"消息内容"节流——同一类警告 10 秒内只出一条并附累计次数。
        // 之前每次命中都 LogWarning（实测单条刷到 667 次），把 Player.log 冲爆、反而掩盖真错误。
        private const float WARN_THROTTLE_SEC = 10f;
        private const int WARN_KEY_MAX = 256;
        private static readonly System.Collections.Generic.Dictionary<string, float> _warnNextAt =
            new System.Collections.Generic.Dictionary<string, float>();
        private static readonly System.Collections.Generic.Dictionary<string, int> _warnCount =
            new System.Collections.Generic.Dictionary<string, int>();

        public static void Warning(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            float now = System.Environment.TickCount / 1000f;   // v0.47.49：托管时钟，可在任意线程安全调用
            string key = message.Length <= 96 ? message : message.Substring(0, 96);

            _warnCount.TryGetValue(key, out int n);
            n++;
            if (_warnNextAt.TryGetValue(key, out float nextAt) && now < nextAt)
            {
                _warnCount[key] = n;   // 被节流：只累计
                return;
            }

            _warnNextAt[key] = now + WARN_THROTTLE_SEC;
            _warnCount[key] = 0;
            string suffix = n > 1 ? $"（近 {WARN_THROTTLE_SEC:F0}s 共 {n} 次）" : "";
            Debug.LogWarning(Prefix(message) + message + suffix);

            if (_warnNextAt.Count > WARN_KEY_MAX) PruneWarnKeys(now);
        }

        /// <summary>清理已过期的节流键，防止字典无限增长</summary>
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

        /// <summary>输出错误日志（始终输出）</summary>
        public static void Error(string message)
        {
            Debug.LogError(Prefix(message) + message);
            // WriteToFile("ERROR", message);
        }

        /// <summary>清空当前日志文件（保留文件与日志头，供后续继续写入）</summary>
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
