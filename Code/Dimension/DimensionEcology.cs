using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>以世界时钟的四分之一秒为一步。只在草地边缘扩散，镜头和帧率不参与模拟。</summary>
    internal sealed class DimensionEcology
    {
        private const string Soil = "soil_low";
        internal const string Grass = "soil_low:grass_low";
        private readonly DimensionLiveGrid _grid;
        private readonly SortedSet<int> _frontier = new SortedSet<int>();
        private readonly SortedSet<int> _grassland = new SortedSet<int>();
        private readonly Action<int, int> _changed;
        private readonly int _seed;
        private readonly Predicate<int> _occupied;
        internal const int StepsPerSecond = 4;
        internal const int StepsPerMonth = 5 * StepsPerSecond;

        internal DimensionEcology(DimensionLiveGrid grid, int seed, Action<int, int> changed, Predicate<int> occupied = null)
        {
            _grid = grid;
            _seed = seed;
            _changed = changed;
            _occupied = occupied;
            for (int y = 0; y < grid.Height; y++)
                for (int x = 0; x < grid.Width; x++)
                {
                    string id = grid.Get(x, y);
                    TrackGrass(x, y, id);
                    if (id == Grass) UpdateNeighbors(x, y);
                }
        }

        private void TrackGrass(int x, int y, string id)
        {
            int index = x + y * _grid.Width;
            if ((id == Grass || id == "soil_high:grass_high") && _occupied?.Invoke(index) != true)
                _grassland.Add(index);
            else _grassland.Remove(index);
        }

        // 以本地格号排序，读档重新构建后同一时刻仍选中同一块草地。
        internal int? GrasslandAt(uint sample)
        {
            if (_grassland.Count == 0) return null;
            int skip = (int)(sample % _grassland.Count);
            foreach (int cell in _grassland) if (skip-- == 0) return cell;
            throw new InvalidOperationException("维度草地索引与地形不一致");
        }

        private bool IsGrass(int x, int y) => x >= 0 && y >= 0 && x < _grid.Width && y < _grid.Height &&
            _grid.Get(x, y) == Grass;

        private void UpdateCell(int x, int y)
        {
            if (x < 0 || y < 0 || x >= _grid.Width || y >= _grid.Height) return;
            int index = x + y * _grid.Width;
            if (_occupied?.Invoke(index) != true && _grid.Get(x, y) == Soil && (IsGrass(x - 1, y) || IsGrass(x + 1, y) ||
                IsGrass(x, y - 1) || IsGrass(x, y + 1))) _frontier.Add(index);
            else _frontier.Remove(index);
        }

        private void UpdateNeighbors(int x, int y)
        {
            UpdateCell(x - 1, y);
            UpdateCell(x + 1, y);
            UpdateCell(x, y - 1);
            UpdateCell(x, y + 1);
        }

        internal void Set(int x, int y, string tile)
        {
            if (_grid.Get(x, y) == tile) return;
            _grid.Set(x, y, tile);
            TrackGrass(x, y, tile);
            UpdateCell(x, y);
            UpdateNeighbors(x, y);
            _changed(x, y);
        }

        internal static double Elapsed(double last, double now)
        {
            double elapsed = now - last;
            if (elapsed < 0 || double.IsInfinity(elapsed) || double.IsNaN(elapsed))
                throw new InvalidOperationException("访问期间活动世界时间无效");
            return elapsed;
        }

        internal void Advance(double from, double until, Action<long> move)
        {
            if (from < 0 || until < from || double.IsNaN(from) || double.IsNaN(until))
                throw new ArgumentOutOfRangeException(nameof(until));
            long end = checked((long)(until * StepsPerSecond));
            for (long tick = checked((long)(from * StepsPerSecond)) + 1; tick <= end; tick++)
            {
                if (_frontier.Count > 0)
                {
                    int skip = (int)(unchecked((uint)(_seed + tick * 2654435761L)) % _frontier.Count);
                    int next = -1;
                    foreach (int cell in _frontier)
                        if (skip-- == 0) { next = cell; break; }
                    Set(next % _grid.Width, next / _grid.Width, Grass);
                }
                move(tick);
            }
        }
    }
}
