using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>外交决策期间按需标记陆地连通区域，候选王国共用搜索结果。</summary>
    internal sealed class DimensionDiplomacyRoutes
    {
        private readonly DimensionLiveGrid _grid;
        private readonly Predicate<int> _blocked;
        private readonly Queue<int> _front = new Queue<int>();
        private int[] _regions;
        private bool _dirty;

        internal DimensionDiplomacyRoutes(DimensionLiveGrid grid, Predicate<int> blocked)
        {
            _grid = grid;
            _blocked = blocked;
        }

        // 没有候选对的决策期不分配、清空地图数组。
        internal void Reset() => _dirty = true;

        internal bool Connected(ActorData a, ActorData b)
        {
            if (!_grid.CanStand(a.x, a.y) || !_grid.CanStand(b.x, b.y)) return false;
            int width = _grid.Width;
            if (_regions == null) _regions = new int[checked(width * _grid.Height)];
            else if (_dirty) Array.Clear(_regions, 0, _regions.Length);
            _dirty = false;

            int start = a.x + a.y * width, end = b.x + b.y * width;
            // 0 未访问，-1 不通行，正值为连通区域首格的索引加一。
            if (_regions[start] == 0 && _regions[end] == 0)
                Explore(a.x, a.y, start + 1);
            return _regions[start] > 0 && _regions[start] == _regions[end];
        }

        private void Explore(int x, int y, int region)
        {
            int width = _grid.Width;
            Visit(x, y);
            while (_front.Count > 0)
            {
                int cell = _front.Dequeue();
                x = cell % width;
                y = cell / width;
                Visit(x - 1, y);
                Visit(x + 1, y);
                Visit(x, y - 1);
                Visit(x, y + 1);
            }

            void Visit(int nx, int ny)
            {
                if (!_grid.CanStand(nx, ny)) return;
                int cell = nx + ny * width;
                if (_regions[cell] != 0) return;
                _regions[cell] = _blocked(cell) ? -1 : region;
                if (_regions[cell] == region) _front.Enqueue(cell);
            }
        }
    }
}
