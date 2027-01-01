using System;
using System.Collections.Generic;

namespace Code.Core
{
    /// <summary>同一单位至多保留一份待处理工作。保留先后顺序，并合并后续补齐请求。</summary>
    internal sealed class AnnualWorkQueue
    {
        private readonly Queue<long> _order = new Queue<long>(256);
        private readonly Dictionary<long, bool> _jobs = new Dictionary<long, bool>(256);

        internal int Count => _order.Count;
        internal int MergedCount { get; private set; }

        internal void Enqueue(long id, bool backfill = false)
        {
            if (_jobs.TryGetValue(id, out bool current))
            {
                MergedCount++;
                if (backfill && !current) _jobs[id] = true;
                return;
            }
            _jobs.Add(id, backfill);
            _order.Enqueue(id);
        }

        internal long Dequeue(out bool backfill)
        {
            long id = _order.Dequeue();
            backfill = _jobs[id];
            _jobs.Remove(id);
            return id;
        }

        internal void Clear()
        {
            _jobs.Clear();
            _order.Clear();
            MergedCount = 0;
        }
    }

    // 独立于性能面板的开关。使用单调高精度时钟，避免长时间游戏后 float 毫秒精度不足。
    internal readonly struct WorkTimer
    {
        private readonly long _start;
        private static readonly double MillisecondsPerTick = 1000d / System.Diagnostics.Stopwatch.Frequency;
        private WorkTimer(long start) => _start = start;
        internal static WorkTimer Start() => new WorkTimer(System.Diagnostics.Stopwatch.GetTimestamp());
        internal double ElapsedMs => (System.Diagnostics.Stopwatch.GetTimestamp() - _start) * MillisecondsPerTick;
    }

    /// <summary>同一帧共用耗时上限。超时后下帧先处理还没轮到的队列，避免积压时固定饿死某一类工作。</summary>
    internal struct AnnualFrameBudget
    {
        internal const int QueueCount = 5;
        private int _next;
        private int _left;
        private double _budget;

        internal void Begin(double milliseconds)
        {
            _budget = milliseconds;
            _left = QueueCount;
        }

        internal bool Next(double elapsedMs, out int queue, out float remainingMs)
        {
            queue = _next;
            remainingMs = (float)Math.Max(0, _budget - elapsedMs);
            if (_left == 0 || remainingMs <= 0) return false;
            _next = (_next + 1) % QueueCount;
            _left--;
            return true;
        }
    }
}
