using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    // 施工按城市共享所有工地的反向搜索，回家按住宅共享。只缓存本秒的一步，
    // 地形变化、新地基、完工等在下一次行动前重新参与寻路。
    internal sealed class DimensionWorkerRoutes
    {
        private sealed class VisitedCells
        {
            private readonly ulong[] _words;
            private readonly List<int> _touchedWords = new List<int>();

            internal VisitedCells(int capacity) => _words = new ulong[(int)(((long)capacity + 63) / 64)];

            internal bool Add(int cell)
            {
                int word = cell >> 6;
                ulong mask = 1UL << (cell & 63);
                ulong before = _words[word];
                if ((before & mask) != 0) return false;
                if (before == 0) _touchedWords.Add(word);
                _words[word] = before | mask;
                return true;
            }

            internal void Clear()
            {
                for (int i = 0; i < _touchedWords.Count; i++) _words[_touchedWords[i]] = 0;
                _touchedWords.Clear();
            }
        }

        private sealed class Group
        {
            internal readonly List<BuildingData> Targets = new List<BuildingData>();
            internal readonly HashSet<int> Pending = new HashSet<int>();
            internal readonly Dictionary<int, (int next, BuildingData building)> Found =
                new Dictionary<int, (int, BuildingData)>();

            internal void Clear()
            {
                Targets.Clear();
                Pending.Clear();
                Found.Clear();
            }
        }

        private readonly DimensionLiveGrid _grid;
        private readonly Predicate<int> _blocked;
        private readonly Queue<(int cell, BuildingData building)> _front = new Queue<(int, BuildingData)>();
        private readonly VisitedCells _seen;
        private readonly Dictionary<(long city, long home), Group> _groups =
            new Dictionary<(long, long), Group>();
        private readonly List<Group> _pool = new List<Group>();
        private readonly Group _probe = new Group();

        internal DimensionWorkerRoutes(DimensionLiveGrid grid, Predicate<int> blocked)
        {
            _grid = grid;
            _blocked = blocked;
            _seen = new VisitedCells(checked(grid.Width * grid.Height));
        }

        private Group Get(long city, long home)
        {
            if (_groups.TryGetValue((city, home), out var group)) return group;
            if (_pool.Count == _groups.Count) _pool.Add(new Group());
            group = _pool[_groups.Count];
            group.Clear();
            _groups.Add((city, home), group);
            return group;
        }

        private bool Resident(ActorData a) => a.cityID > 0 &&
            a.health > 0 && a.transportID <= 0 && _grid.CanStand(a.x, a.y);

        private bool Worker(ActorData a) => a.profession == UnitProfession.Unit && Resident(a);

        private static bool Site(BuildingData b) => b.state == BuildingState.Normal &&
            b.hasFlag("under_construction") && AssetManager.buildings.get(b.asset_id).has_sprite_construction;

        internal bool HasReachableSite(IEnumerable<BuildingData> sites, List<ActorData> residents, long cityId)
        {
            _probe.Clear();
            foreach (var b in sites)
                if (b.cityID == cityId && Site(b)) _probe.Targets.Add(b);
            if (_probe.Targets.Count == 0) return false;
            foreach (var a in residents)
                if (a.cityID == cityId && Worker(a)) _probe.Pending.Add(a.x + a.y * _grid.Width);
            Search(_probe, true);
            return _probe.Found.Count > 0;
        }

        internal void Plan(Dictionary<long, BuildingData> homes, List<ActorData> actors, bool returning,
            HashSet<long> fighting = null)
        {
            _groups.Clear();
            foreach (var b in homes.Values)
                if (Site(b)) Get(b.cityID, 0).Targets.Add(b);
            if (_groups.Count > 0)
            {
                foreach (var a in actors)
                    if (_groups.TryGetValue((a.cityID, 0), out var work) && Worker(a))
                        work.Pending.Add(a.x + a.y * _grid.Width);
                foreach (var group in _groups.Values) Search(group, false);
            }
            if (!returning) return;
            int firstHome = _groups.Count;
            foreach (var a in actors)
            {
                if (a.homeBuildingID <= 0 || !Resident(a) ||
                    (a.profession == UnitProfession.Warrior && fighting?.Contains(a.civ_kingdom_id) == true) ||
                    !homes.TryGetValue(a.homeBuildingID, out var b) || b.cityID != a.cityID ||
                    b.state != BuildingState.Normal || b.hasFlag("under_construction")) continue;
                int cell = a.x + a.y * _grid.Width;
                if (a.profession == UnitProfession.Unit && _groups.TryGetValue((a.cityID, 0), out var work) &&
                    work.Found.ContainsKey(cell)) continue;
                var group = Get(a.cityID, b.id);
                if (group.Targets.Count == 0) group.Targets.Add(b);
                group.Pending.Add(cell);
            }
            for (int i = firstHome; i < _groups.Count; i++) Search(_pool[i], false);
        }

        internal bool TryStep(ActorData a, out int next, out BuildingData site)
        {
            int cell = a.x + a.y * _grid.Width;
            next = cell;
            site = null;
            if (!Resident(a)) return false;
            if (a.profession == UnitProfession.Unit && _groups.TryGetValue((a.cityID, 0), out var work) &&
                work.Found.TryGetValue(cell, out var step))
            {
                next = step.next;
                site = step.building;
                return true;
            }
            if (a.homeBuildingID <= 0 || !_groups.TryGetValue((a.cityID, a.homeBuildingID), out var home) ||
                !home.Found.TryGetValue(cell, out step)) return false;
            next = step.next;
            return true;
        }

        private void Search(Group group, bool firstOnly)
        {
            if (group.Pending.Count == 0) return;
            _front.Clear();
            _seen.Clear();
            int width = _grid.Width;
            foreach (var b in group.Targets)
            {
                var area = AssetManager.buildings.get(b.asset_id).fundament;
                int left = b.mainX - area.left, right = b.mainX + area.right;
                int bottom = b.mainY - area.bottom, top = b.mainY + area.top;
                for (int x = left; x <= right; x++)
                {
                    Visit(x, bottom - 1, -1, b);
                    Visit(x, top + 1, -1, b);
                }
                for (int y = bottom; y <= top; y++)
                {
                    Visit(left - 1, y, -1, b);
                    Visit(right + 1, y, -1, b);
                }
            }
            while (_front.Count > 0 && group.Pending.Count > 0 && (!firstOnly || group.Found.Count == 0))
            {
                var (cell, target) = _front.Dequeue();
                int x = cell % width, y = cell / width;
                Visit(x - 1, y, cell, target);
                Visit(x + 1, y, cell, target);
                Visit(x, y - 1, cell, target);
                Visit(x, y + 1, cell, target);
            }

            void Visit(int x, int y, int toward, BuildingData target)
            {
                if (!_grid.CanStand(x, y)) return;
                int cell = x + y * width;
                if (!_seen.Add(cell) || _blocked(cell)) return;
                if (group.Pending.Remove(cell))
                    group.Found.Add(cell, (toward < 0 ? cell : toward, target));
                _front.Enqueue((cell, target));
            }
        }
    }
}
