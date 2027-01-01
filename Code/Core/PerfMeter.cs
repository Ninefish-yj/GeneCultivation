
using System.Diagnostics;

namespace Code.Core
{
    public static class PerfMeter
    {
        public enum Section
        {
            AnnualGlobal = 0,
            UnitSettle,
            Regen,
            FxCore,
            FxDirector,
            FxAura,
            BrainAI,
            Balance,
            SettleQi,
            SettleGenes,
            SettleGraph,
            SettleFeatures,
            SettleBreak,
            DeathHook,
            Maintenance,
            RebuildActive,
            TierCache,
            UiGui,
            AgeHook,
            AgeDrain,
            AnnualMisc,
            AnnualAwaken,
            AnnualLava,
            AnnualProtoEvo,
            AnnualDisaster,
            AnnualTitle,
            AwakenUnit,
            FxScheduled,
            FxSpotlight,
            FxDomainPulse,
            FxCombatRead,
            FxDomainAura,
            FxDash,
            FxWarmUp,
            DimensionAnnual,
            DimensionFrame,
            Count
        }

        private const int N = (int)Section.Count;
        private static readonly double[] _writeMs = new double[N];
        private static readonly int[] _writeCalls = new int[N];
        private static readonly double[] _writeWorst = new double[N];

        private static readonly double[] _lastMs = new double[N];
        private static readonly int[] _lastCalls = new int[N];
        private static readonly double[] _lastWorst = new double[N];

        private static readonly double[] _peakMs = new double[N];
        private static readonly double[] _peakWorst = new double[N];

        private static double _windowStart;
        private static double _lastWindowSeconds;
        private static int _windowFrames;

        public static bool Enabled = true;

        private static readonly double MsPerTick = 1000.0 / Stopwatch.Frequency;

        public static long Begin()
        {
            if (!Enabled) return 0L;
            return Stopwatch.GetTimestamp();
        }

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

        public static void Count(Section section)
        {
            if (!Enabled) return;
            _writeCalls[(int)section]++;
            RollWindow(Stopwatch.GetTimestamp());
        }

        public static double ElapsedMs(long startTicks)
        {
            if (startTicks == 0L) return 0.0;
            return (Stopwatch.GetTimestamp() - startTicks) * MsPerTick;
        }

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


        public static double GetMs(Section section) => _lastMs[(int)section];

        public static int GetCalls(Section section) => _lastCalls[(int)section];

        public static double GetWorstMs(Section section) => _lastWorst[(int)section];

        public static double GetPeakMs(Section section) => _peakMs[(int)section];

        public static double GetPeakWorstMs(Section section) => _peakWorst[(int)section];

        public static void ResetPeaks()
        {
            for (int i = 0; i < N; i++)
            {
                _peakMs[i] = 0.0;
                _peakWorst[i] = 0.0;
            }
        }

        public static double WindowSeconds => _lastWindowSeconds > 0.0 ? _lastWindowSeconds : 1.0;

        public static double GetSharePercent(Section section) => GetMs(section) / (WindowSeconds * 10.0);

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
                case Section.AnnualDisaster: return "年度·灾变";
                case Section.DimensionAnnual: return "年度·维度";
                case Section.DimensionFrame: return "维度·模拟与绘制";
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
