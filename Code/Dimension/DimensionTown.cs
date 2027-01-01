using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    // 城市分区与存档地图的尺寸单位不同。所有位置均为本图行优先格号。
    internal sealed class DimensionTown
    {
        private readonly DimensionLiveGrid _grid;
        private readonly int _size;
        private readonly Dictionary<(int x, int y), long> _claims = new Dictionary<(int, int), long>();
        private readonly Queue<int> _open = new Queue<int>();
        private readonly HashSet<int> _seen = new HashSet<int>();

        internal DimensionTown(DimensionLiveGrid grid, int zoneSize)
        {
            _grid = grid;
            _size = zoneSize;
        }

        internal static int AdultAge(int lifespan) => lifespan > 30 ? 16 : Math.Min(16, DimensionAnimalRules.Maturity(lifespan));

        internal void Register(int zx, int zy, long city)
        {
            if (city <= 0 || zx < 0 || zy < 0 || zx >= _grid.Width / _size || zy >= _grid.Height / _size)
                throw new ArgumentOutOfRangeException(nameof(city), "城市分区数据无效");
            _claims.Add((zx, zy), city);
        }

        internal long Owner(int x, int y) =>
            _claims.TryGetValue((x / _size, y / _size), out var id) ? id : -1;

        internal IEnumerable<(int x, int y)> District(int x, int y)
        {
            int zx = x / _size, zy = y / _size;
            yield return (zx, zy);
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    if ((dx != 0 || dy != 0) && zx + dx >= 0 && zy + dy >= 0 &&
                        zx + dx < _grid.Width / _size && zy + dy < _grid.Height / _size)
                        yield return (zx + dx, zy + dy);
        }

        internal bool CanFound(int x, int y)
        {
            foreach (var zone in District(x, y))
                if (_claims.ContainsKey(zone)) return false;
            return true;
        }

        // 从施工者出发，仅从能走到的街面向北寻找正门。建筑的完整地基都要在本城。
        internal int? Site(int x, int y, long city, int left, int right, int bottom, int top,
            Predicate<int> blocked, Predicate<int> occupied)
        {
            if (!_grid.CanStand(x, y) || Owner(x, y) != city) return null;
            _open.Clear();
            _seen.Clear();
            Visit(x, y);
            while (_open.Count > 0)
            {
                int cell = _open.Dequeue();
                int px = cell % _grid.Width, py = cell / _grid.Width;
                int cy = py + 1 + bottom;
                if (Fits(px, cy)) return px + cy * _grid.Width;
                Visit(px - 1, py);
                Visit(px + 1, py);
                Visit(px, py - 1);
                Visit(px, py + 1);
            }
            return null;

            void Visit(int tx, int ty)
            {
                if (!_grid.CanStand(tx, ty) || Owner(tx, ty) != city) return;
                int index = tx + ty * _grid.Width;
                if (_seen.Add(index) && !blocked(index)) _open.Enqueue(index);
            }

            bool Fits(int cx, int cy)
            {
                for (int by = cy - bottom; by <= cy + top; by++)
                    for (int bx = cx - left; bx <= cx + right; bx++)
                    {
                        if (!_grid.CanStand(bx, by) || Owner(bx, by) != city) return false;
                        int index = bx + by * _grid.Width;
                        if (blocked(index) || occupied(index)) return false;
                    }
                return true;
            }
        }
    }
}
