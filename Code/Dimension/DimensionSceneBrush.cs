using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>一次按下只属于一个世界。越界、经过窗口或更换工具后不得连接中间的格子。</summary>
    internal sealed class DimensionSceneBrush
    {
        private DimensionMapRect _owner;
        private int _frame = -1;
        private string _tool;
        private string _gesture, _sample;
        private readonly HashSet<int> _stepped = new HashSet<int>();
        private int _x, _y;

        internal bool Capture(DimensionMapRect target, int frame, bool pressed)
        {
            if (pressed || _frame == -1)
            {
                _owner = target;
                _tool = null;
                _gesture = _sample = null;
                _stepped.Clear();
            }
            if (frame - _frame > 1 || target != _owner) _tool = null;
            _frame = frame;
            return target == _owner;
        }

        // 手指只取同一次按下的首格。跨图或经过 UI 会截断连线，不能从另一张图取样。
        internal string BeginTool(string tool, string source)
        {
            if (_gesture != tool)
            {
                _gesture = tool;
                _sample = tool == "finger" ? source : null;
                _stepped.Clear();
            }
            return _sample;
        }

        // 维度没有原版地块耐久计时器，每次按下每格只升降一次，避免重叠笔刷反复挖穿地表。
        internal bool FirstStep(int cell) =>
            (_gesture != "shovel_plus" && _gesture != "shovel_minus") || _stepped.Add(cell);

        internal IEnumerable<(int x, int y)> Stroke(string tool, int x, int y, int size, bool continuous)
        {
            int dx = _x - x, dy = _y - y;
            bool connect = continuous && _tool == tool;
            _x = x;
            _y = y;
            _tool = tool;
            // 沿用 PlayerControl.clickedStart 的间隔，当前落点仅绘制一次。
            int steps = connect ? (int)(Math.Sqrt((double)dx * dx + (double)dy * dy) / (size + 1)) + 1 : 1;
            for (int i = 0; i < steps; i++)
                yield return ((int)(x + dx * ((double)i / steps)), (int)(y + dy * ((double)i / steps)));
        }

        // 原版海洋工具先挖坑再注水。独立地图没有主图的注水队列，直接写入对应的水体。
        internal static string DrawTile(string tile)
        {
            switch (tile)
            {
                case "pit_deep_ocean": return "deep_ocean";
                case "pit_close_ocean": return "close_ocean";
                case "pit_shallow_waters": return "shallow_waters";
                case "sand": case "soil_low": case "soil_high":
                case "hills": case "mountains": case "summit": return tile;
                default: return null;
            }
        }

        internal static bool EditableGround(string id) =>
            DrawTile(id) != null || id == "deep_ocean" || id == "close_ocean" || id == "shallow_waters";

        internal static string SeedGrass(string current)
        {
            switch (current)
            {
                case "soil_low": return DimensionEcology.Grass;
                case "soil_high": return "soil_high:grass_high";
                default: return current;
            }
        }
    }
}
