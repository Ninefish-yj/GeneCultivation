// ============================================================
// 性能计量层（PerfMeter）v0.47.0
//
// 目的：把"卡"从体感变成**可归因的数据**。高倍速下的成本主要来自
//   「每单位每 tick 的 Harmony patch」×「倍速放大的 tick 数」，
// 只看总帧率看不出是谁。这里给每个可疑子系统记：
//   · 最近 1 秒累计耗时（ms）与调用次数
//   · 本窗口单次最差耗时（ms）
//   · 计数型事件（死亡、结算、UI 事件）只记次数
//
// 设计约束：
//   · 每次 Begin/End 只有 Stopwatch.GetTimestamp + 两次数组读改写，不做任何分配/装箱/字符串
//   · 1 秒滚动窗口，双缓冲（写入窗口 / 上一窗口），UI 读上一窗口，避免读数被干扰
//   · 关闭时（Enabled=false）Begin 返回 0，End 立即返回，开销≈一次分支
// ============================================================

using System.Diagnostics;

namespace Code.Core
{
    /// <summary>可归因的性能计量器（零分配滚动窗口）</summary>
    public static class PerfMeter
    {
        public enum Section
        {
            AnnualGlobal = 0,   // 全局年度结算（整段）
            UnitSettle,         // 分帧单位结算消费
            Regen,              // 持续生命恢复
            FxCore,             // 粒子更新（CombatFxCore.Update）
            FxDirector,         // 战斗演出导演（3 帧组）
            FxAura,             // 常驻光环/境界描边（导演子项）
            BrainAI,            // 战斗 AI 决策（导演子项）
            Balance,            // 交手节奏/碰撞分离（导演子项）
            SettleQi,           // 单位结算·超能能量
            SettleGenes,        // 单位结算·基因能量 + 连锁缓存
            SettleGraph,        // 单位结算·基因图谱解锁
            SettleFeatures,     // 单位结算·境界被动
            SettleBreak,        // 单位结算·突破判定
            DeathHook,          // 单位死亡回调链
            Maintenance,        // 静态字典清理 / 战斗状态清理
            RebuildActive,      // 活跃超能者列表重建（全图）
            TierCache,          // 境界计数缓存重建（全图）
            UiGui,              // 全部 IMGUI 绘制（多窗口累加）
            AgeHook,            // Actor.updateAge Postfix（每单位每年，只计次数）
            AgeDrain,           // 年龄事件队列消费
            AnnualMisc,         // 年度结算·杂项（挂钩新单位 + 战乱/地形失控）
            AnnualAwaken,       // 年度结算·凡人觉醒（实测最大头）
            AnnualLava,         // 年度结算·岩浆冷却
            AnnualProtoEvo,     // 年度结算·超能进阶扫描
            AnnualDisaster,     // 年度结算·灾变 + 维度
            AnnualTitle,        // 年度结算·称号/组织/信仰等收尾
            AwakenUnit,         // 年度·觉醒单体（定位 100ms 级尖峰）
            FxScheduled,       // 导演子项·延迟调度
            FxSpotlight,       // 导演子项·决斗聚焦
            FxDomainPulse,     // 导演子项·领域脉冲（每秒）
            FxCombatRead,      // 导演子项·读招反击
            FxDomainAura,      // 导演子项·脚下场域（DomainAuraFx.Tick）
            FxDash,            // 导演子项·突进滑回（TickDashes）
            FxWarmUp,          // 导演子项·帧书预载（每帧最多 1 套）
            Count
        }

        private const int N = (int)Section.Count;
        private static readonly double[] _writeMs = new double[N];
        private static readonly int[] _writeCalls = new int[N];
        private static readonly double[] _writeWorst = new double[N];

        private static readonly double[] _lastMs = new double[N];
        private static readonly int[] _lastCalls = new int[N];
        private static readonly double[] _lastWorst = new double[N];

        // 峰值跟踪：记录"自上次 ResetPeaks 以来最糟的 1 秒窗口"，供 10 秒一次的日志汇总使用
        private static readonly double[] _peakMs = new double[N];
        private static readonly double[] _peakWorst = new double[N];

        private static double _windowStart;
        private static double _lastWindowSeconds;
        private static int _windowFrames;

        /// <summary>总开关（默认开；关闭后 Begin 返回 0，End 直接返回）</summary>
        public static bool Enabled = true;

        private static readonly double MsPerTick = 1000.0 / Stopwatch.Frequency;

        /// <summary>开始计时。返回 0 表示未启用（End 会忽略）。</summary>
        public static long Begin()
        {
            if (!Enabled) return 0L;
            return Stopwatch.GetTimestamp();
        }

        /// <summary>结束计时并累加</summary>
        public static void End(Section section, long startTicks)
        {
            if (!Enabled || startTicks == 0L) return;
            long now = Stopwatch.GetTimestamp();
            double ms = (now - startTicks) * MsPerTick;
            int i = (int)section;
            _writeMs[i] += ms;
            _writeCalls[i]++;
            if (ms > _writeWorst[i]) _writeWorst[i] = ms;
            RollWindow(now);
        }

        /// <summary>只记次数（无持续时间的事件）</summary>
        public static void Count(Section section)
        {
            if (!Enabled) return;
            _writeCalls[(int)section]++;
            RollWindow(Stopwatch.GetTimestamp());
        }

        /// <summary>从 Begin() 返回的起点算到现在的毫秒数（用于"慢调用"诊断）</summary>
        public static double ElapsedMs(long startTicks)
        {
            if (startTicks == 0L) return 0.0;
            return (Stopwatch.GetTimestamp() - startTicks) * MsPerTick;
        }

        /// <summary>每帧调用一次（用于 FPS 与窗口滚动）</summary>
        public static void Tick()
        {
            if (!Enabled) return;
            _windowFrames++;
            RollWindow(Stopwatch.GetTimestamp());
        }

        private static void RollWindow(long nowTicks)
        {
            double seconds = nowTicks / (double)Stopwatch.Frequency;
            if (_windowStart <= 0.0)
            {
                _windowStart = seconds;
                return;
            }
            if (seconds - _windowStart < 1.0) return;

            _lastWindowSeconds = seconds - _windowStart;
            for (int i = 0; i < N; i++)
            {
                _lastMs[i] = _writeMs[i];
                _lastCalls[i] = _writeCalls[i];
                _lastWorst[i] = _writeWorst[i];
                if (_lastMs[i] > _peakMs[i]) _peakMs[i] = _lastMs[i];
                if (_lastWorst[i] > _peakWorst[i]) _peakWorst[i] = _lastWorst[i];
                _writeMs[i] = 0.0;
                _writeCalls[i] = 0;
                _writeWorst[i] = 0.0;
            }
            _windowStart = seconds;
            _windowFrames = 0;
        }

        // ====== 读接口（UI / 日志） ======

        /// <summary>上一窗口内该子系统的累计耗时（ms）</summary>
        public static double GetMs(Section section) => _lastMs[(int)section];

        /// <summary>上一窗口内该子系统的调用次数</summary>
        public static int GetCalls(Section section) => _lastCalls[(int)section];

        /// <summary>上一窗口内单次最差耗时（ms）</summary>
        public static double GetWorstMs(Section section) => _lastWorst[(int)section];

        /// <summary>自上次 ResetPeaks 以来最糟的 1 秒窗口累计耗时（ms）</summary>
        public static double GetPeakMs(Section section) => _peakMs[(int)section];

        /// <summary>自上次 ResetPeaks 以来单次最差耗时（ms）</summary>
        public static double GetPeakWorstMs(Section section) => _peakWorst[(int)section];

        /// <summary>清空峰值（日志汇总读完一次后调用）</summary>
        public static void ResetPeaks()
        {
            for (int i = 0; i < N; i++)
            {
                _peakMs[i] = 0.0;
                _peakWorst[i] = 0.0;
            }
        }

        /// <summary>上一统计窗口的实际长度（秒）</summary>
        public static double WindowSeconds => _lastWindowSeconds > 0.0 ? _lastWindowSeconds : 1.0;

        /// <summary>每帧开销占比估计（该子系统耗时 / 窗口时长）</summary>
        public static double GetSharePercent(Section section) => GetMs(section) / (WindowSeconds * 10.0);

        /// <summary>中文/英文短名（日志与调试面板用）</summary>
        public static string NameOf(Section section)
        {
            switch (section)
            {
                case Section.AnnualGlobal: return "年度全局结算";
                case Section.UnitSettle: return "单位结算消费";
                case Section.Regen: return "持续回血";
                case Section.FxCore: return "粒子更新";
                case Section.FxDirector: return "战斗演出导演";
                case Section.FxAura: return "导演·常驻光环";
                case Section.BrainAI: return "导演·战斗AI";
                case Section.Balance: return "导演·交手/分离";
                case Section.SettleQi: return "结算·超能能量";
                case Section.SettleGenes: return "结算·基因能量/连锁";
                case Section.SettleGraph: return "结算·基因图谱";
                case Section.SettleFeatures: return "结算·境界被动";
                case Section.SettleBreak: return "结算·突破判定";
                case Section.DeathHook: return "死亡回调链";
                case Section.Maintenance: return "定期维护清理";
                case Section.RebuildActive: return "活跃列表重建";
                case Section.TierCache: return "境界缓存重建";
                case Section.UiGui: return "IMGUI 绘制";
                case Section.AgeHook: return "年龄钩子(次数)";
                case Section.AgeDrain: return "年龄事件消费";
                case Section.AnnualMisc: return "年度·挂钩/失控";
                case Section.AnnualAwaken: return "年度·凡人觉醒";
                case Section.AnnualLava: return "年度·岩浆冷却";
                case Section.AnnualProtoEvo: return "年度·超能进阶";
                case Section.AnnualDisaster: return "年度·灾变+维度";
                case Section.AnnualTitle: return "年度·称号/组织/信仰";
                case Section.AwakenUnit: return "年度·觉醒单体";
                case Section.FxScheduled: return "导演·延迟调度";
                case Section.FxSpotlight: return "导演·决斗聚焦";
                case Section.FxDomainPulse: return "导演·领域脉冲";
                case Section.FxCombatRead: return "导演·读招反击";
                case Section.FxDomainAura: return "导演·脚下场域";
                case Section.FxDash: return "导演·突进滑回";
                case Section.FxWarmUp: return "导演·帧书预载";
                default: return section.ToString();
            }
        }
    }
}
