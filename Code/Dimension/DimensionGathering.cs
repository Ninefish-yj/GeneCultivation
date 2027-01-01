using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    // 本地采集消耗一格植被，恢复量取原版浆果。只能在本城步行可达的范围内采集。
    internal sealed class DimensionGathering
    {
        private readonly DimensionLiveGrid _grid;
        private readonly DimensionTown _town;
        private readonly DimensionEcology _ecology;
        private readonly Predicate<int> _blocked;
        private readonly Queue<(int cell, int distance)> _open = new Queue<(int, int)>();
        private readonly HashSet<int> _seen = new HashSet<int>();

        internal DimensionGathering(DimensionLiveGrid grid, DimensionTown town, DimensionEcology ecology, Predicate<int> blocked)
        {
            _grid = grid;
            _town = town;
            _ecology = ecology;
            _blocked = blocked;
        }

        internal bool Gather(ActorData a, int range, int nutrition, int capacity, HashSet<int> occupied)
        {
            if (!_ecology.HasGrass || a.nutrition >= capacity || !_grid.CanStand(a.x, a.y) ||
                _town.Owner(a.x, a.y) != a.cityID) return false;
            _open.Clear();
            _seen.Clear();
            Visit(a.x, a.y, 0);
            while (_open.Count > 0)
            {
                var (cell, distance) = _open.Dequeue();
                int x = cell % _grid.Width, y = cell / _grid.Width;
                string tile = _grid.Get(x, y);
                if (!occupied.Contains(cell) &&
                    (tile == DimensionEcology.Grass || tile == DimensionEcology.HighGrass))
                {
                    _ecology.Set(x, y, tile == DimensionEcology.Grass ? "soil_low" : "soil_high");
                    a.nutrition = Math.Min(capacity, a.nutrition + nutrition);
                    a.food_consumed++;
                    return true;
                }
                if (distance >= range) continue;
                Visit(x - 1, y, distance + 1);
                Visit(x + 1, y, distance + 1);
                Visit(x, y - 1, distance + 1);
                Visit(x, y + 1, distance + 1);
            }
            return false;

            void Visit(int x, int y, int distance)
            {
                if (!_grid.CanStand(x, y) || _town.Owner(x, y) != a.cityID) return;
                int cell = x + y * _grid.Width;
                if (_seen.Add(cell) && !_blocked(cell)) _open.Enqueue((cell, distance));
            }
        }
    }
}
