using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    // 每个世界复用一套小范围寻路队列。只保存下一步，地形改动和其他动物先吃掉草时重新择路。
    internal sealed class DimensionForage
    {
        private readonly DimensionLiveGrid _grid;
        private readonly DimensionEcology _ecology;
        private readonly Func<int, int, bool> _blocked;
        private readonly Queue<(int cell, int first, int distance)> _open = new Queue<(int, int, int)>();
        private readonly HashSet<int> _seen = new HashSet<int>();

        internal DimensionForage(DimensionLiveGrid grid, DimensionEcology ecology, Func<int, int, bool> blocked)
        {
            _grid = grid;
            _ecology = ecology;
            _blocked = blocked;
        }

        internal static int Decay(int nutrition, int rate, int max) => Math.Min(max, Math.Max(0, nutrition - rate));

        internal static int StarvationLoss(int nutrition, bool hunger, int maxHealth, float percent) =>
            hunger && nutrition == 0 ? Math.Max(1, (int)(maxHealth * percent)) : 0;

        internal int? Find(int x, int y, int range)
        {
            if (!_ecology.HasGrass || !_grid.CanStand(x, y)) return null;
            _open.Clear();
            _seen.Clear();
            int start = x + y * _grid.Width;
            _open.Enqueue((start, start, 0));
            _seen.Add(start);
            while (_open.Count > 0)
            {
                var node = _open.Dequeue();
                int cx = node.cell % _grid.Width, cy = node.cell / _grid.Width;
                string tile = _grid.Get(cx, cy);
                if ((tile == DimensionEcology.Grass || tile == DimensionEcology.HighGrass) && !_blocked(cx, cy))
                    return node.first;
                if (node.distance >= range) continue;
                Visit(cx - 1, cy);
                Visit(cx + 1, cy);
                Visit(cx, cy - 1);
                Visit(cx, cy + 1);

                void Visit(int px, int py)
                {
                    if (!_grid.CanStand(px, py) || _blocked(px, py)) return;
                    int cell = px + py * _grid.Width;
                    if (_seen.Add(cell)) _open.Enqueue((cell, node.distance == 0 ? cell : node.first, node.distance + 1));
                }
            }
            return null;
        }

        internal int Eat(int x, int y, int nutrition, int max, int low, int high)
        {
            string tile = _grid.Get(x, y);
            if (_blocked(x, y) || (tile != DimensionEcology.Grass && tile != DimensionEcology.HighGrass))
                throw new InvalidOperationException("当前地块没有可食用的草");
            bool tall = tile != DimensionEcology.Grass;
            _ecology.Set(x, y, tall ? "soil_high" : "soil_low");
            return Math.Min(max, nutrition + (tall ? high : low));
        }
    }
}
