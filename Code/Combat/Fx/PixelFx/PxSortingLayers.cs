using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    // 只在特效初始化时读取一次 Unity 的实际排序表，ID 的符号和大小都不表示层级。
    internal sealed class PxSortingLayers
    {
        private readonly Dictionary<string, int> _ids = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<int, int> _values = new Dictionary<int, int>();

        internal void Add(string name, int id, int value)
        {
            _ids.Add(name, id);
            _values.Add(id, value);
        }

        internal int ValidLayerId(string name)
        {
            if (!_ids.TryGetValue(name, out int id))
                throw new InvalidOperationException("缺少 WorldBox 排序层 " + name);
            return id;
        }

        internal int? FindLayerBelow(int units, int? world)
        {
            int limit = _values[units];
            if (world.HasValue && world.Value != 0 && _values.TryGetValue(world.Value, out int value) && value < limit)
                return world;
            if (_ids.TryGetValue("MapLayer", out int map) && _values[map] < limit)
                return map;
            return null;
        }
    }
}
