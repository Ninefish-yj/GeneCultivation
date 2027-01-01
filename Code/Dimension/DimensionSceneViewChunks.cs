using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>只记录已绘制分块的改动。首次进入视口直接读取实时地形，无需回放离屏修改。</summary>
    internal sealed class DimensionSceneViewChunks
    {
        private const int Side = 32;
        private readonly int _width, _height, _columns;
        private readonly bool[] _drawn;
        private readonly HashSet<int>[] _dirty;
        private readonly Action<int, int, bool> _draw;
        private int _left, _bottom, _right = -1, _top = -1;
        private bool _changed;

        internal DimensionSceneViewChunks(int width, int height, Action<int, int, bool> draw)
        {
            _width = width;
            _height = height;
            _draw = draw;
            _columns = (width - 1) / Side + 1;
            int rows = (height - 1) / Side + 1;
            _drawn = new bool[checked(_columns * rows)];
            _dirty = new HashSet<int>[_drawn.Length];
        }

        internal void Changed(int x, int y)
        {
            Mark(x, y);
            // 下方格子的边缘贴图取决于正上方地形，两者可能位于不同分块。
            if (y > 0) Mark(x, y - 1);
        }

        private void Mark(int x, int y)
        {
            int column = x / Side, row = y / Side;
            int block = column + row * _columns;
            if (!_drawn[block]) return;
            var dirty = _dirty[block] ??= new HashSet<int>();
            dirty.Add(x + y * _width);
            if (column >= _left && column <= _right && row >= _bottom && row <= _top) _changed = true;
        }

        // 两端均为包含在内的本地格坐标。视口未跨块且没有可见改动时为常数时间。
        internal void Draw(int minX, int minY, int maxX, int maxY)
        {
            int left = Math.Max(0, minX) / Side, bottom = Math.Max(0, minY) / Side;
            int right = Math.Min(_width - 1, maxX) / Side, top = Math.Min(_height - 1, maxY) / Side;
            if (!_changed && left == _left && bottom == _bottom && right == _right && top == _top) return;
            for (int cy = bottom; cy <= top; cy++)
                for (int cx = left; cx <= right; cx++)
                {
                    int block = cx + cy * _columns;
                    if (!_drawn[block])
                    {
                        int endY = Math.Min(_height, (cy + 1) * Side);
                        int endX = Math.Min(_width, (cx + 1) * Side);
                        for (int y = cy * Side; y < endY; y++)
                            for (int x = cx * Side; x < endX; x++)
                                _draw(x, y, true);
                        _drawn[block] = true;
                    }
                    else if (_dirty[block] is HashSet<int> dirty && dirty.Count > 0)
                    {
                        foreach (int cell in dirty) _draw(cell % _width, cell / _width, false);
                        dirty.Clear();
                    }
                }
            _left = left;
            _bottom = bottom;
            _right = right;
            _top = top;
            _changed = false;
        }
    }
}
