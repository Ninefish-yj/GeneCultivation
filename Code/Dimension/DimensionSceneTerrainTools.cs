using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>只解析当前维度的地形编号。原版工具会查主图 WorldTile，这里只读其注册表中的地形关系。</summary>
    internal sealed class DimensionSceneTerrainTools
    {
        private readonly Dictionary<string, (string higher, string lower, bool water)> _ground =
            new Dictionary<string, (string, string, bool)>(StringComparer.Ordinal);
        private readonly Dictionary<string, (string low, string high)> _seeds =
            new Dictionary<string, (string, string)>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _soil = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly HashSet<string> _walls = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<string, (string ground, HashSet<string> removers)> _barriers =
            new Dictionary<string, (string, HashSet<string>)>(StringComparer.Ordinal);

        internal void RegisterGround(string id, string higher, string lower, bool water)
        {
            if (!DimensionSceneBrush.EditableGround(id)) throw new ArgumentException(nameof(id));
            _ground.Add(id, (higher, lower, water));
        }

        internal void RegisterSeed(string drop, string lowTop, string highTop)
        {
            if (string.IsNullOrEmpty(lowTop) || string.IsNullOrEmpty(highTop) ||
                lowTop.Contains(":") || highTop.Contains(":"))
                throw new ArgumentException("维度种子缺少有效的高低地表 " + drop);
            string low = "soil_low:" + lowTop, high = "soil_high:" + highTop;
            _seeds.Add(drop, (low, high));
            _soil[low] = "soil_low";
            _soil[high] = "soil_high";
        }

        internal void RegisterWall(string top, bool demolish, bool pickaxe, bool axe, bool sickle)
        {
            if (!DimensionLiveGrid.IsWall(top) || _ground.Count == 0 || !_walls.Add(top))
                throw new ArgumentException("维度墙体登记无效 " + top);
            var removers = new HashSet<string>(StringComparer.Ordinal);
            if (demolish) removers.Add("demolish");
            if (pickaxe) removers.Add("pickaxe");
            if (axe) removers.Add("axe");
            if (sickle) removers.Add("sickle");
            foreach (string ground in _ground.Keys)
                _barriers.Add(ground + ":" + top, (ground, removers));
        }

        internal bool HasWall(string top) => _walls.Contains(top);

        internal static bool RemovesWall(string tool) =>
            tool == "demolish" || tool == "pickaxe" || tool == "axe" || tool == "sickle";

        internal bool Editable(string current, string tool = null) => RemovesWall(tool)
            ? _barriers.TryGetValue(current, out var wall) && wall.removers.Contains(tool)
            : _ground.ContainsKey(current) || _soil.ContainsKey(current);

        internal bool HasSeed(string drop) => drop != null && _seeds.ContainsKey(drop);

        internal static bool Special(string tool) => tool == "finger" || tool == "spade" ||
            tool == "shovel_plus" || tool == "shovel_minus" || tool == "bucket";

        internal string Apply(string tool, string current, string paint)
        {
            // 只移除工具允许拆除的墙体，保留原本的底层地形。
            if (RemovesWall(tool))
                return _barriers.TryGetValue(current, out var wall) && wall.removers.Contains(tool)
                    ? wall.ground : current;
            // 只认经过登记的地表组合。墙、机关、熔岩等不能因底层也是土壤就被铲掉。
            bool overlay = _soil.TryGetValue(current, out string ground);
            if (!overlay && !_ground.ContainsKey(current)) return current;
            if (HasWall(tool)) return (ground ?? current) + ":" + tool;
            if (paint != null)
            {
                if (!Editable(paint)) throw new ArgumentException("维度画笔地形未注册 " + paint);
                return paint;
            }
            if (_seeds.TryGetValue(tool, out var seed))
            {
                switch (ground ?? current)
                {
                    case "soil_low": return seed.low;
                    case "soil_high": return seed.high;
                    default: return current;
                }
            }
            // MapAction.increaseTile / decreaseTile 优先移除上层，再沿原版地形关系升降。
            switch (tool)
            {
                case "spade": return ground ?? current;
                case "bucket":
                    if (overlay || !_ground[current].water) return current;
                    return Step(current, _ground[current].lower);
                case "shovel_plus": return overlay ? ground : Step(current, _ground[current].higher);
                case "shovel_minus": return overlay ? ground : Step(current, _ground[current].lower);
                default: throw new ArgumentException("未识别的维度画笔 " + tool);
            }
        }

        private string Step(string current, string next)
        {
            if (string.IsNullOrEmpty(next)) return current; // 已经到达地形高度边界。
            if (!_ground.ContainsKey(next)) throw new InvalidOperationException("维度地形升降目标未注册 " + next);
            return next;
        }
    }
}
