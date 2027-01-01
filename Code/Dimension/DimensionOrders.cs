using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>移动指令只作用于当前地图。路径按玩家已修改的地形计算，执行时逐格复核。</summary>
    internal sealed class DimensionOrders
    {
        private readonly Dictionary<long, Queue<int>> _paths = new Dictionary<long, Queue<int>>();
        internal long? Selected { get; set; }

        internal int Remaining(long id) => _paths.TryGetValue(id, out var path) ? path.Count : 0;

        // 扩建只向右和向上延伸，已有指令保留本地坐标和剩余步数。
        internal void RemapWidth(int oldWidth, int width)
        {
            if (oldWidth <= 0 || width < oldWidth) throw new ArgumentOutOfRangeException(nameof(width));
            if (width == oldWidth) return;
            foreach (var path in _paths.Values)
            {
                int steps = path.Count;
                for (int i = 0; i < steps; i++)
                {
                    int old = path.Dequeue();
                    path.Enqueue(checked(old / oldWidth * width + old % oldWidth));
                }
            }
        }

        internal void Forget(long id)
        {
            _paths.Remove(id);
            if (Selected == id) Selected = null;
        }

        internal bool Route(long id, DimensionLiveGrid grid, int x, int y, int tx, int ty, Predicate<int> blocked)
        {
            if (!grid.CanStand(x, y) || !grid.CanStand(tx, ty)) return false;
            int w = grid.Width, start = y * w + x, end = ty * w + tx;
            if (blocked(end)) return false;
            if (start == end)
            {
                _paths.Remove(id);
                return true;
            }
            var previous = new int[checked(w * grid.Height)];
            previous[start] = start + 1;
            var open = new Queue<int>();
            open.Enqueue(start);
            while (open.Count > 0 && previous[end] == 0)
            {
                int cell = open.Dequeue();
                int cx = cell % w, cy = cell / w;
                Visit(cx - 1, cy, cell);
                Visit(cx + 1, cy, cell);
                Visit(cx, cy - 1, cell);
                Visit(cx, cy + 1, cell);
            }
            if (previous[end] == 0) return false;
            var path = new Stack<int>();
            for (int i = end; i != start; i = previous[i] - 1) path.Push(i);
            _paths[id] = new Queue<int>(path);
            return true;

            void Visit(int px, int py, int from)
            {
                if (!grid.CanStand(px, py)) return;
                int i = px + py * w;
                if (previous[i] != 0 || blocked(i)) return;
                previous[i] = from + 1;
                open.Enqueue(i);
            }
        }

        internal int? Step(long id, int current, DimensionLiveGrid grid, Predicate<int> blocked)
        {
            if (!_paths.TryGetValue(id, out var path)) return null;
            int next = path.Dequeue();
            int w = grid.Width;
            if (Math.Abs(next % w - current % w) + Math.Abs(next / w - current / w) != 1 ||
                !grid.CanStand(next % w, next / w) || blocked(next))
            {
                _paths.Remove(id);
                return current;
            }
            if (path.Count == 0) _paths.Remove(id);
            return next;
        }
    }
}
