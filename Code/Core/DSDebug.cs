// ============================================================

using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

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

            PushBread("WARN", message + suffix);
            FlushBread(false);   // v0.59.39：有警告就按 60 s 节流滚动落盘，崩溃后能看最后发生了什么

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

        /// <summary>输出错误日志（始终输出，并落盘 + 记面包屑）</summary>
        public static void Error(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            Debug.LogError(Prefix(message) + message);
            // v0.59.39：恢复落盘。原来这行被注释掉，手机上出事（闪退前最后一条错误）根本没有本地记录，
            // 这是"为什么查不出闪退原因"的直接原因。Error 本身频次极低，写入成本可忽略。
            WriteToFile("ERROR", message);
            PushBread("ERROR", message);
            FlushBread(true);
        }

        // -------------------------------------------------- 诊断埋点 --
        // 只读观测用：始终落盘到 debug_log（不受 Verbose 开关控制），带同类 2s / 每秒上限的轻量限频。
        // 仅记录攻击/受伤链路的可疑样本，不参与任何业务数值计算。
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
                // 诊断失败绝不影响战斗
            }
        }

        // -------------------------------------------------- 崩溃面包屑 --

        // v0.59.39：环形缓冲记录最近 200 条 Warning/Error，按 60 s 节流覆盖写到 breadcrumb.txt。
        // 目的：闪退是"进程被系统杀掉"，来不及写日志；但下一次启动/出事前 60 秒的轨迹能落到盘上，
        // 足够判断"最后在干什么"。写的是覆盖（不是追加），所以文件大小恒定，不会自己把存储写满。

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

        /// <summary>把环形缓冲覆盖写盘；force=true 立即写，否则 60 s 节流一次。</summary>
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
                // 面包屑失败绝不影响游戏
            }
        }

        /// <summary>强制把面包屑落盘（世界加载/退出、设置面板"导出诊断"时调用）。</summary>
        public static void FlushBreadNow() { FlushBread(true); }

        /// <summary>面包屑文件路径（不存在或未初始化时为 null），供设置面板提示用户去取。</summary>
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
