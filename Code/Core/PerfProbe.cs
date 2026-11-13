// ============================================================
// 轻量性能探针（PerfProbe）
// 设计来源：西幻世界 PerfProbe（简化版）
//
// 核心指标：
//   1. 帧率分布（p50/p95/p99）
//   2. 卡顿次数（>33ms/50ms/100ms）
//   3. 年度结算耗时
//   4. 特效更新耗时
//   5. 静态字典条目数
//   6. 内存占用
//
// 输出：每10秒追加一段汇总到 perf_log.txt
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Code.Core
{
    public static class PerfProbe
    {
        // ====== 配置 ======
        private const float SampleInterval = 10f;  // 每10秒输出一次
        private const string LogFileName = "perf_log.txt";

        // ====== 帧时采样 ======
        private static readonly List<float> _frameSamples = new List<float>(600);
        private static float _sampleTimer = 0f;

        // ====== 模块耗时统计 ======
        private static float _annualTickTotalMs = 0f;
        private static int _annualTickCount = 0;
        private static float _fxUpdateTotalMs = 0f;
        private static int _fxUpdateCount = 0;

        // ====== 卡顿统计 ======
        private static int _stutter33 = 0;   // >33ms（30fps以下）
        private static int _stutter50 = 0;   // >50ms（20fps以下）
        private static int _stutter100 = 0;  // >100ms（10fps以下）

        // ====== 字典统计 ======
        private static int _dictEntryCount = 0;

        // ====== 状态 ======
        private static bool _enabled = false;
        private static string _logPath;

        // ====== 对外接口 ======

        /// <summary>是否启用性能探针（默认关，调试用）</summary>
        public static bool Enabled
        {
            get => _enabled;
            set
            {
                _enabled = value;
                if (_enabled)
                {
                    _logPath = Path.Combine(Application.persistentDataPath, LogFileName);
                    _frameSamples.Clear();
                    _sampleTimer = 0f;
                    LogLine("===== PerfProbe 启动 =====");
                }
            }
        }

        /// <summary>记录年度结算耗时（毫秒）</summary>
        public static void RecordAnnualTick(float ms)
        {
            if (!_enabled) return;
            _annualTickTotalMs += ms;
            _annualTickCount++;
        }

        /// <summary>记录特效更新耗时（毫秒）</summary>
        public static void RecordFxUpdate(float ms)
        {
            if (!_enabled) return;
            _fxUpdateTotalMs += ms;
            _fxUpdateCount++;
        }

        /// <summary>每帧调用一次（在AnnualTickDriver里挂）</summary>
        public static void Tick()
        {
            if (!_enabled) return;

            try
            {
                float frameMs = Time.unscaledDeltaTime * 1000f;

                // 采样帧时
                _frameSamples.Add(frameMs);
                if (_frameSamples.Count > 600) _frameSamples.RemoveAt(0);

                // 统计卡顿
                if (frameMs > 100f) _stutter100++;
                else if (frameMs > 50f) _stutter50++;
                else if (frameMs > 33f) _stutter33++;

                // 定期输出
                _sampleTimer += Time.unscaledDeltaTime;
                if (_sampleTimer >= SampleInterval)
                {
                    Flush();
                    _sampleTimer = 0f;
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[异常] PerfProbe.Tick: " + e.Message);
            }
        }

        // ====== 内部方法 ======

        private static void Flush()
        {
            try
            {
                if (_frameSamples.Count == 0) return;

                // 计算帧率分布
                float[] sorted = _frameSamples.ToArray();
                Array.Sort(sorted);
                float p50 = sorted[sorted.Length / 2];
                float p95 = sorted[(int)(sorted.Length * 0.95)];
                float p99 = sorted[(int)(sorted.Length * 0.99)];

                // 计算模块平均耗时
                float annualAvg = _annualTickCount > 0 ? _annualTickTotalMs / _annualTickCount : 0f;
                float fxAvg = _fxUpdateCount > 0 ? _fxUpdateTotalMs / _fxUpdateCount : 0f;

                // 内存占用
                float memoryMb = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1024f / 1024f;

                // 输出日志
                string line = $"[{DateTime.Now:HH:mm:ss}] " +
                    $"帧时 p50={p50:F1}ms p95={p95:F1}ms p99={p99:F1}ms | " +
                    $"卡顿 >33ms={_stutter33} >50ms={_stutter50} >100ms={_stutter100} | " +
                    $"年度结算均={annualAvg:F1}ms({_annualTickCount}次) | " +
                    $"特效更新均={fxAvg:F1}ms({_fxUpdateCount}次) | " +
                    $"内存={memoryMb:F0}MB | " +
                    $"档位={PerfGovernor.Current}";

                LogLine(line);

                // 重置统计
                _stutter33 = 0;
                _stutter50 = 0;
                _stutter100 = 0;
                _annualTickTotalMs = 0f;
                _annualTickCount = 0;
                _fxUpdateTotalMs = 0f;
                _fxUpdateCount = 0;
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[异常] PerfProbe.Flush: " + e.Message);
            }
        }

        private static void LogLine(string line)
        {
            try
            {
                File.AppendAllText(_logPath, line + "\n");
            }
            catch { }
        }
    }
}
