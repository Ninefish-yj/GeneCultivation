using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>以当前地图的敌军为起点反向寻路。同一王国的守军共享一次搜索，只保留本拍要走的一格。</summary>
    internal sealed class DimensionGuardPursuit
    {
        private readonly DimensionLiveGrid _grid;
        private readonly Predicate<int> _blocked;
        private readonly Queue<int> _front = new Queue<int>();
        private readonly HashSet<long> _kingdoms = new HashSet<long>();
        private readonly HashSet<int> _pending = new HashSet<int>();
        private readonly HashSet<int> _reserved = new HashSet<int>();
        private readonly Dictionary<long, int> _next = new Dictionary<long, int>();
        private int[] _visited;
        private int _stamp;

        internal DimensionGuardPursuit(DimensionLiveGrid grid, Predicate<int> blocked)
        {
            _grid = grid;
            _blocked = blocked;
        }

        internal void Plan(Dictionary<int, ActorData> guards, HashSet<(long, long)> enemies)
        {
            _next.Clear();
            _reserved.Clear();
            _kingdoms.Clear();
            foreach (var pair in enemies) _kingdoms.Add(pair.Item1);
            foreach (long kingdom in _kingdoms)
            {
                _pending.Clear();
                _front.Clear();
                foreach (var pair in guards)
                {
                    long owner = pair.Value.civ_kingdom_id;
                    if (owner == kingdom) _pending.Add(pair.Key);
                    else if (enemies.Contains((kingdom, owner))) _front.Enqueue(pair.Key);
                }
                if (_pending.Count == 0 || _front.Count == 0) continue;
                Search(guards);
                // 隔海、围墙等造成无路可走时就地待命，不交给随机游走。
                foreach (int cell in _pending) _next[guards[cell].id] = cell;
            }
        }

        private void Search(Dictionary<int, ActorData> guards)
        {
            int width = _grid.Width;
            if (_visited == null) _visited = new int[checked(width * _grid.Height)];
            if (_stamp == int.MaxValue)
            {
                Array.Clear(_visited, 0, _visited.Length);
                _stamp = 0;
            }
            _stamp++;
            foreach (int cell in _front) _visited[cell] = _stamp;
            while (_front.Count > 0 && _pending.Count > 0)
            {
                int cell = _front.Dequeue();
                int x = cell % width, y = cell / width;
                Visit(x - 1, y, cell);
                Visit(x + 1, y, cell);
                Visit(x, y - 1, cell);
                Visit(x, y + 1, cell);
            }

            void Visit(int x, int y, int toward)
            {
                if (!_grid.CanStand(x, y)) return;
                int cell = x + y * width;
                if (_visited[cell] == _stamp) return;
                _visited[cell] = _stamp;
                if (_pending.Remove(cell)) _next[guards[cell].id] = toward;
                if (!_blocked(cell)) _front.Enqueue(cell);
            }
        }

        internal int? Step(ActorData actor, int cell, Dictionary<int, ActorData> guards)
        {
            if (!_next.TryGetValue(actor.id, out int next)) return null;
            // 两军同时争夺同一个空格时只让一方进入，下一拍按现有相邻交手规则结算。
            if (next == cell || guards.ContainsKey(next) || _blocked(next) ||
                !_grid.CanStand(next % _grid.Width, next / _grid.Width) || !_reserved.Add(next)) return cell;
            return next;
        }
    }
}
