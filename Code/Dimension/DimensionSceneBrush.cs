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
        private int _x, _y;

        internal bool Capture(DimensionMapRect target, int frame, bool pressed)
        {
            if (pressed || _frame == -1)
            {
                _owner = target;
                _tool = null;
            }
            if (frame - _frame > 1 || target != _owner) _tool = null;
            _frame = frame;
            return target == _owner;
        }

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

        internal static bool Editable(string id) =>
            DrawTile(id) != null || id == "deep_ocean" || id == "close_ocean" || id == "shallow_waters" ||
            id == DimensionEcology.Grass || id == "soil_high:grass_high";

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
