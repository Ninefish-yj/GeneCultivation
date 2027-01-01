using System;

namespace Code.Dimension
{
    // 普通帧最多消化一游戏秒，尚未完成的模拟时间留给后续帧。存档和重建前推进到精确时刻。
    internal sealed class DimensionStepClock
    {
        private double _target;
        internal double Current { get; private set; }

        internal DimensionStepClock(double now)
        {
            if (now < 0 || double.IsNaN(now) || double.IsInfinity(now))
                throw new ArgumentOutOfRangeException(nameof(now));
            Current = _target = now;
        }

        internal void Advance(double elapsed, bool flush, DimensionEcology ecology, Action<long> step)
        {
            if (elapsed < 0 || double.IsNaN(elapsed) || double.IsInfinity(_target + elapsed))
                throw new ArgumentOutOfRangeException(nameof(elapsed));
            if (!flush && elapsed == 0) return;
            _target += elapsed;
            double end = flush ? _target : Math.Min(_target, Current + 1d);
            if (end == Current) return;
            ecology.Advance(Current, end, step);
            Current = end;
        }
    }
}
