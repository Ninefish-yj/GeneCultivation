using System;

namespace Code.Dimension
{
    /// <summary>以世界时钟的四分之一秒为一步。只在草地边缘扩散，镜头和帧率不参与模拟。</summary>
    internal sealed class DimensionEcology
    {
        private const string Soil = "soil_low";
        internal const string Grass = "soil_low:grass_low";
        internal const string HighGrass = "soil_high:grass_high";
        internal bool HasGrass => _grassland.Count > 0;
        private readonly DimensionLiveGrid _grid;
        private readonly DimensionCellIndex _frontier;
        private readonly DimensionCellIndex _grassland;
        private readonly Action<int, int> _changed;
        private readonly int _seed;
        private readonly Predicate<int> _occupied;
        internal const int StepsPerSecond = 4;
        internal const int StepsPerMonth = 5 * StepsPerSecond;

        internal DimensionEcology(DimensionLiveGrid grid, int seed, Action<int, int> changed, Predicate<int> occupied = null)
        {
            _grid = grid;
            int cells = checked(grid.Width * grid.Height);
            _frontier = new DimensionCellIndex(cells);
            _grassland = new DimensionCellIndex(cells);
            _seed = seed;
            _changed = changed;
            _occupied = occupied;
            for (int y = 0; y < grid.Height; y++)
                for (int x = 0; x < grid.Width; x++)
                {
                    string id = grid.Get(x, y);
                    TrackGrass(x, y, id);
                    if (id == Grass || id == HighGrass) UpdateNeighbors(x, y);
                }
        }

        private void TrackGrass(int x, int y, string id)
        {
            int index = x + y * _grid.Width;
            _grassland.Set(index, (id == Grass || id == HighGrass) && _occupied?.Invoke(index) != true);
        }

        // 以本地格号排序，读档重新构建后同一时刻仍选中同一块草地。
        internal int? GrasslandAt(uint sample)
        {
            if (_grassland.Count == 0) return null;
            return _grassland.At((int)(sample % _grassland.Count));
        }

        private bool IsGrass(int x, int y) => x >= 0 && y >= 0 && x < _grid.Width && y < _grid.Height &&
            (_grid.Get(x, y) == Grass || _grid.Get(x, y) == HighGrass);

        private void UpdateCell(int x, int y)
        {
            if (x < 0 || y < 0 || x >= _grid.Width || y >= _grid.Height) return;
            int index = x + y * _grid.Width;
            string soil = _grid.Get(x, y);
            _frontier.Set(index, _occupied?.Invoke(index) != true && (soil == Soil || soil == "soil_high") &&
                (IsGrass(x - 1, y) || IsGrass(x + 1, y) || IsGrass(x, y - 1) || IsGrass(x, y + 1)));
        }

        private void UpdateNeighbors(int x, int y)
        {
            UpdateCell(x - 1, y);
            UpdateCell(x + 1, y);
            UpdateCell(x, y - 1);
            UpdateCell(x, y + 1);
        }

        internal void Occupy(int x, int y)
        {
            int index = x + y * _grid.Width;
            _grassland.Set(index, false);
            _frontier.Set(index, false);
            UpdateNeighbors(x, y);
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
                    int rank = (int)(unchecked((uint)(_seed + tick * 2654435761L)) % _frontier.Count);
                    int next = _frontier.At(rank);
                    int x = next % _grid.Width, y = next / _grid.Width;
                    Set(x, y, _grid.Get(x, y) == Soil ? Grass : HighGrass);
                }
                move(tick);
            }
        }
    }
}
