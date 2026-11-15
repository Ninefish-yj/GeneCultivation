// ============================================================
// 轻量性能探针（PerfProbe）
// 设计来源：西幻世界 PerfProbe（简化版，只保留核心功能）
//
// 核心功能：
//   · 帧耗时分布：avg/p50/p95/p99/worst + 卡顿次数统计
//   · 模块耗时统计：年度结算、特效更新、死亡清理
//   · GC 内存占用
//   · 静态字典体积快照
//
// 输出：Application.persistentDataPath 下的 perf_log.txt，每 10 秒追加一段汇总
// 默认关，调试用（GeneCultivationConfig.EnablePerfProbe 控制）
// ============================================================

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace Code.Core
{
    /// <summary>
    /// 性能探针（默认关闭，由 GeneCultivationConfig.EnablePerfProbe 控制）。
    /// 目的：把「掉帧/卡顿」和「越玩越卡」从体感变成数据。
    /// 关闭开关后本类不做任何事（所有入口第一行都是 Enabled 判断）。
    /// </summary>
    public static class PerfProbe
    {
        private const float REPORT_INTERVAL = 10f;
        private const int MAX_SAMPLES = 600;

        private const float HITCH_33 = 33.3f;
        private const float HITCH_50 = 50f;
        private const float HITCH_100 = 100f;

        // ====== 帧采样 ======
        private static readonly float[] _frameSamples = new float[MAX_SAMPLES];
        private static int _sampleCount;
        private static int _sampleCursor;

        private static float _nextReportTime;
        private static int _totalFrames;
        private static int _hitch33, _hitch50, _hitch100;
        private static float _worstFrameMs;

        // ====== 模块耗时（Stopwatch 滴答） ======
        private static long _annualTickTicksTotal;
        private static int _annualTickCalls;
        private static double _annualTickWorstMs;

        private static long _fxUpdateTicksTotal;
        private static int _fxUpdateCalls;
        private static double _fxUpdateWorstMs;

        private static long _deathCleanupTicksTotal;
        private static int _deathCleanupCalls;
        private static double _deathCleanupWorstMs;

        // ====== GC 指标 ======
        private static int _prevGc0, _prevGc1, _prevGc2;
        private static long _prevGcMem = -1L;
        private static bool _gcInitialized;

        private static string _logPath;
        private static bool _pathLogged;

        /// <summary>是否启用性能探针（默认关，调试用）</summary>
        public static bool Enabled => GeneCultivationConfig.EnablePerfProbe;

        // ============================================================
        //  对外接口
        // ============================================================

        /// <summary>记录年度结算耗时（毫秒）</summary>
        public static void RecordAnnualTick(float ms)
        {
            if (!Enabled) return;
            long ticks = MsToTicks(ms);
            _annualTickTicksTotal += ticks;
            _annualTickCalls++;
            if (ms > _annualTickWorstMs) _annualTickWorstMs = ms;
        }

        /// <summary>记录特效更新耗时（毫秒）</summary>
        public static void RecordFxUpdate(float ms)
        {
            if (!Enabled) return;
            long ticks = MsToTicks(ms);
            _fxUpdateTicksTotal += ticks;
            _fxUpdateCalls++;
            if (ms > _fxUpdateWorstMs) _fxUpdateWorstMs = ms;
        }

        /// <summary>记录死亡即时清理耗时（毫秒）</summary>
        public static void RecordDeathCleanup(float ms)
        {
            if (!Enabled) return;
            long ticks = MsToTicks(ms);
            _deathCleanupTicksTotal += ticks;
            _deathCleanupCalls++;
            if (ms > _deathCleanupWorstMs) _deathCleanupWorstMs = ms;
        }

        /// <summary>每帧调用一次（在AnnualTickDriver.Update里挂）</summary>
        public static void Tick()
        {
            if (!Enabled) return;

            float ms = Time.unscaledDeltaTime * 1000f;
            if (ms <= 0f) return;

            _totalFrames++;
            if (ms > _worstFrameMs) _worstFrameMs = ms;
            if (ms > HITCH_33) _hitch33++;
            if (ms > HITCH_50) _hitch50++;
            if (ms > HITCH_100) _hitch100++;

            _frameSamples[_sampleCursor] = ms;
            _sampleCursor++;
            if (_sampleCursor >= MAX_SAMPLES) _sampleCursor = 0;
            if (_sampleCount < MAX_SAMPLES) _sampleCount++;

            if (_nextReportTime <= 0f)
            {
                _nextReportTime = Time.unscaledTime + REPORT_INTERVAL;
                return;
            }

            if (Time.unscaledTime >= _nextReportTime)
            {
                WriteReport();
                ResetWindow();
                _nextReportTime = Time.unscaledTime + REPORT_INTERVAL;
            }
        }

        // ============================================================
        //  内部方法
        // ============================================================

        private static long MsToTicks(float ms)
        {
            return (long)(ms * Stopwatch.Frequency / 1000.0);
        }

        private static float TicksToMs(long ticks)
        {
            return (float)(ticks * 1000.0 / Stopwatch.Frequency);
        }

        private static void ResetWindow()
        {
            _totalFrames = 0;
            _hitch33 = _hitch50 = _hitch100 = 0;
            _worstFrameMs = 0f;
            _annualTickTicksTotal = 0;
            _annualTickCalls = 0;
            _annualTickWorstMs = 0;
            _fxUpdateTicksTotal = 0;
            _fxUpdateCalls = 0;
            _fxUpdateWorstMs = 0;
            _deathCleanupTicksTotal = 0;
            _deathCleanupCalls = 0;
            _deathCleanupWorstMs = 0;
        }

        private static float Percentile(float[] sorted, float q)
        {
            if (sorted.Length == 0) return 0f;
            int idx = (int)((sorted.Length - 1) * q);
            if (idx < 0) idx = 0;
            if (idx >= sorted.Length) idx = sorted.Length - 1;
            return sorted[idx];
        }

        private static string BuildGcLine()
        {
            try
            {
                int tGc0 = GC.CollectionCount(0);
                int tGc1 = GC.CollectionCount(1);
                int tGc2 = GC.CollectionCount(2);
                long tMem = GC.GetTotalMemory(false);

                if (!_gcInitialized)
                {
                    _gcInitialized = true;
                    _prevGc0 = tGc0; _prevGc1 = tGc1; _prevGc2 = tGc2; _prevGcMem = tMem;
                    return "  GC  本窗口为基线  gen0累计=" + tGc0 + "  gen1=" + tGc1 + "  gen2=" + tGc2
                        + "  托管堆=" + (tMem / 1048576.0).ToString("F1", CultureInfo.InvariantCulture) + "MB\n";
                }

                string tLine = "  GC  gen0=+" + (tGc0 - _prevGc0)
                    + "  gen1=+" + (tGc1 - _prevGc1)
                    + "  gen2=+" + (tGc2 - _prevGc2)
                    + "  托管堆=" + (tMem / 1048576.0).ToString("F1", CultureInfo.InvariantCulture) + "MB"
                    + "（Δ" + ((tMem - _prevGcMem) / 1048576.0).ToString("F2", CultureInfo.InvariantCulture) + "MB）\n";

                _prevGc0 = tGc0; _prevGc1 = tGc1; _prevGc2 = tGc2; _prevGcMem = tMem;
                return tLine;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>v0.47.0：PerfMeter 归因段——每个子系统"最糟 1 秒窗口"的累计耗时与单次最差</summary>
        private static string BuildMeterLines()
        {
            StringBuilder sb = new StringBuilder(768);
            try
            {
                for (int i = 0; i < (int)PerfMeter.Section.Count; i++)
                {
                    PerfMeter.Section s = (PerfMeter.Section)i;
                    double peak = PerfMeter.GetPeakMs(s);
                    int calls = PerfMeter.GetCalls(s);
                    if (peak <= 0.0 && calls == 0) continue;
                    sb.Append("  归因 · ").Append(PerfMeter.NameOf(s))
                      .Append("  峰值窗口=").Append(peak.ToString("F2", CultureInfo.InvariantCulture)).Append("ms")
                      .Append("  单次最差=").Append(PerfMeter.GetPeakWorstMs(s).ToString("F2", CultureInfo.InvariantCulture)).Append("ms")
                      .Append("  最近窗口calls=").Append(calls)
                      .Append('\n');
                }
                sb.Append("  状态 · 单位数=").Append(SafeUnitCount());
                sb.Append("  活跃超能者=").Append(Safe(() => Code.Core.AnnualTickManager.GetActiveCultivatorCount()));
                sb.Append("  结算队列=").Append(Safe(() => Code.Core.AnnualTickManager.PendingUnitCount));
                sb.Append("  队列丢弃累计=").Append(Safe(() => Code.Core.AnnualTickManager.DroppedUnitSettleCount));
                sb.Append("  存活粒子=").Append(Safe(() => Code.Combat.Fx.CombatFxCore.Live));
                sb.Append("  档位=").Append(PerfGovernor.Current.ToString())
                  .Append("  帧时=").Append(PerfGovernor.FrameMs.ToString("F1", CultureInfo.InvariantCulture)).Append("ms");
                sb.Append(AnnualTickManager.HasPendingAnnualSteps ? "  年度管线=进行中" : "  年度管线=空闲");
                sb.Append("  突破队列=").Append(Safe(() => AnnualTickManager.PendingBreakthroughCount));
                sb.Append('\n');

                // v0.47.15：Top3 汇总——一行直接给出本窗口最贵的三个子系统，不用再自己扫全表
                sb.Append("  最贵 · ").Append(BuildTopSections()).Append('\n');
            }
            catch { }
            return sb.ToString();
        }

        /// <summary>v0.47.15：本窗口最贵的三个子系统（一行摘要）</summary>
        private static string BuildTopSections()
        {
            try
            {
                int n = (int)PerfMeter.Section.Count;
                int best1 = -1, best2 = -1, best3 = -1;
                for (int i = 0; i < n; i++)
                {
                    double v = PerfMeter.GetPeakMs((PerfMeter.Section)i);
                    if (v <= 0.0) continue;
                    double v1 = best1 >= 0 ? PerfMeter.GetPeakMs((PerfMeter.Section)best1) : -1.0;
                    double v2 = best2 >= 0 ? PerfMeter.GetPeakMs((PerfMeter.Section)best2) : -1.0;
                    double v3 = best3 >= 0 ? PerfMeter.GetPeakMs((PerfMeter.Section)best3) : -1.0;
                    if (v > v1) { best3 = best2; best2 = best1; best1 = i; }
                    else if (v > v2) { best3 = best2; best2 = i; }
                    else if (v > v3) { best3 = i; }
                }
                if (best1 < 0) return "无";
                StringBuilder sb = new StringBuilder(96);
                AppendTop(sb, best1);
                if (best2 >= 0) { sb.Append("  |  "); AppendTop(sb, best2); }
                if (best3 >= 0) { sb.Append("  |  "); AppendTop(sb, best3); }
                return sb.ToString();
            }
            catch { return "无"; }
        }

        private static void AppendTop(StringBuilder sb, int index)
        {
            PerfMeter.Section s = (PerfMeter.Section)index;
            sb.Append(PerfMeter.NameOf(s)).Append(' ')
              .Append(PerfMeter.GetPeakMs(s).ToString("F1", CultureInfo.InvariantCulture)).Append("ms");
        }

        private static int SafeUnitCount()
        {
            try
            {
                return World.world != null && World.world.units != null && World.world.units.getSimpleList() != null
                    ? World.world.units.getSimpleList().Count : -1;
            }
            catch { return -1; }
        }

        private static string SafeWorldTime()
        {
            try
            {
                return World.world != null ? World.world.getCurWorldTime().ToString("F1", CultureInfo.InvariantCulture) : "0.0";
            }
            catch
            {
                return "0.0";
            }
        }

        private static string TableStatsSnapshot()
        {
            StringBuilder sb = new StringBuilder(512);
            try
            {
                if (World.world == null || World.world.units == null) return "  表体积  n/a\n";
                int unitCount = World.world.units.getSimpleList() != null ? World.world.units.getSimpleList().Count : -1;
                sb.Append("  表体积  单位数=").Append(unitCount);
                // v0.47.9：模组侧主要容器的条目数——用于判断 400MB 托管堆是不是本模组缓存造成的
                sb.Append("  死亡回调=").Append(Safe(() => Code.Events.EventHooks.HookedActorCount));
                sb.Append("  结算队列=").Append(Safe(() => Code.Core.AnnualTickManager.PendingUnitCount));
                sb.Append("  年龄队列=").Append(Safe(() => Code.Core.AnnualTickManager.AgeQueueCount));
                sb.Append("  粒子=").Append(Safe(() => Code.Combat.Fx.CombatFxCore.Live)).Append('+').Append(Safe(() => Code.Combat.Fx.CombatFxCore.FreeCount));
                sb.Append("  图元缓存=").Append(Safe(() => Code.Combat.Fx.CombatFxArt.PrototypeCacheCount));
                sb.Append("  光环环数=").Append(Safe(() => Code.Combat.Fx.RealmAuraFx.RingCount));
                sb.Append("  基因集缓存=").Append(Safe(() => Code.Realm.Genome.GenomeEffects.EffectiveCacheCount)).Append('+').Append(Safe(() => Code.Realm.Genome.GenomeEffects.ExpressionCacheCount));
                sb.Append('\n');
            }
            catch
            {
                sb.Append("  表体积  n/a\n");
            }
            return sb.ToString();
        }

        private static string Safe(Func<int> getter)
        {
            try
            {
                return getter().ToString(CultureInfo.InvariantCulture);
            }
            catch
            {
                return "n/a";
            }
        }

        private static void WriteReport()
        {
            try
            {
                if (_sampleCount == 0 || _totalFrames == 0) return;

                float[] copy = new float[_sampleCount];
                Array.Copy(_frameSamples, copy, _sampleCount);
                Array.Sort(copy);

                float p50 = Percentile(copy, 0.50f);
                float p95 = Percentile(copy, 0.95f);
                float p99 = Percentile(copy, 0.99f);
                float avg = 0f;
                for (int i = 0; i < copy.Length; i++) avg += copy[i];
                avg /= copy.Length;

                StringBuilder sb = new StringBuilder(1024);
                sb.Append("[PerfProbe] ").Append(DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture));
                sb.Append("  世界时间=").Append(SafeWorldTime());
                sb.Append("  样本帧=").Append(_totalFrames);
                sb.Append('\n');
                sb.Append("  帧耗时ms  avg=").Append(avg.ToString("F2", CultureInfo.InvariantCulture));
                sb.Append("  p50=").Append(p50.ToString("F2", CultureInfo.InvariantCulture));
                sb.Append("  p95=").Append(p95.ToString("F2", CultureInfo.InvariantCulture));
                sb.Append("  p99=").Append(p99.ToString("F2", CultureInfo.InvariantCulture));
                sb.Append("  worst=").Append(_worstFrameMs.ToString("F2", CultureInfo.InvariantCulture));
                sb.Append("  约FPS=").Append((1000f / Math.Max(avg, 0.01f)).ToString("F1", CultureInfo.InvariantCulture));
                sb.Append('\n');
                sb.Append("  卡顿次数 >33ms=").Append(_hitch33);
                sb.Append("  >50ms=").Append(_hitch50);
                sb.Append("  >100ms=").Append(_hitch100);
                sb.Append('\n');
                sb.Append(BuildGcLine());
                sb.Append(BuildMeterLines());

                // 模块耗时
                if (_annualTickCalls > 0)
                {
                    sb.Append("  年度结算  calls=").Append(_annualTickCalls);
                    sb.Append("  avg=").Append((TicksToMs(_annualTickTicksTotal) / _annualTickCalls).ToString("F2", CultureInfo.InvariantCulture));
                    sb.Append("ms  worst=").Append(_annualTickWorstMs.ToString("F2", CultureInfo.InvariantCulture));
                    sb.Append("ms\n");
                }

                if (_fxUpdateCalls > 0)
                {
                    sb.Append("  特效更新  calls=").Append(_fxUpdateCalls);
                    sb.Append("  avg=").Append((TicksToMs(_fxUpdateTicksTotal) / _fxUpdateCalls).ToString("F2", CultureInfo.InvariantCulture));
                    sb.Append("ms  worst=").Append(_fxUpdateWorstMs.ToString("F2", CultureInfo.InvariantCulture));
                    sb.Append("ms\n");
                }

                if (_deathCleanupCalls > 0)
                {
                    sb.Append("  死亡清理  calls=").Append(_deathCleanupCalls);
                    sb.Append("  avg=").Append((TicksToMs(_deathCleanupTicksTotal) / _deathCleanupCalls).ToString("F2", CultureInfo.InvariantCulture));
                    sb.Append("ms  worst=").Append(_deathCleanupWorstMs.ToString("F2", CultureInfo.InvariantCulture));
                    sb.Append("ms\n");
                }

                sb.Append(TableStatsSnapshot());

                AppendToFile(sb.ToString());
                // v0.47.0：读完峰值后清零，下个 10 秒窗口重新统计
                PerfMeter.ResetPeaks();
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning("[GeneCultivation] PerfProbe 写日志失败: " + e.Message);
            }
        }

        /// <summary>
        /// 给其它子系统往同一个诊断日志里追加一行。
        /// 受 EnablePerfProbe 开关约束，且整段包了 try/catch——诊断写日志永远不能影响游戏。
        /// </summary>
        public static void WriteLine(string text)
        {
            if (!Enabled) return;
            try
            {
                AppendToFile("  [" + SafeWorldTime() + "] " + text + "\n");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning("[GeneCultivation] PerfProbe.WriteLine 失败: " + e.Message);
            }
        }

        // v0.47.29：日志轮转，防止长期开启把 perf_log.txt 写爆（原来只追加、永不清理）
        private const long MAX_LOG_BYTES = 2L * 1024 * 1024;   // 单文件 2MB
        private const int ROTATE_KEEP = 2;                      // 保留 .1/.2 两个历史
        private static long _logBytes = -1;

        private static void AppendToFile(string text)
        {
            if (_logPath == null)
            {
                _logPath = Path.Combine(Application.persistentDataPath, "perf_log.txt");
            }

            try
            {
                if (_logBytes < 0)
                {
                    var fi = new FileInfo(_logPath);
                    _logBytes = fi.Exists ? fi.Length : 0;
                }
                if (_logBytes >= MAX_LOG_BYTES)
                {
                    RotateLog();
                    _logBytes = 0;
                }
            }
            catch (Exception) { }

            File.AppendAllText(_logPath, text);
            _logBytes += System.Text.Encoding.UTF8.GetByteCount(text);

            if (!_pathLogged)
            {
                _pathLogged = true;
                UnityEngine.Debug.Log("[GeneCultivation] 性能诊断已开启，日志写入: " + _logPath);
            }
        }

        /// <summary>轮转：perf_log.txt → .1 → .2，最旧的删除</summary>
        private static void RotateLog()
        {
            try
            {
                for (int i = ROTATE_KEEP - 1; i >= 1; i--)
                {
                    string from = _logPath + "." + i;
                    string to = _logPath + "." + (i + 1);
                    if (!File.Exists(from)) continue;
                    if (File.Exists(to)) File.Delete(to);
                    File.Move(from, to);
                }
                string first = _logPath + ".1";
                if (File.Exists(first)) File.Delete(first);
                if (File.Exists(_logPath)) File.Move(_logPath, first);
            }
            catch (Exception) { }
        }
    }
}
