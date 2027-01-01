using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>独立维度的可变地形。坐标和行优先索引均为本地值，地形写回沿用原版逐行压缩格式。</summary>
    internal sealed class DimensionLiveGrid
    {
        private readonly string[][] _rows;
        private readonly Func<string, bool> _canLand;
        private readonly Dictionary<string, bool> _passable = new Dictionary<string, bool>(StringComparer.Ordinal);
        private readonly ulong[] _passableCells;

        internal int Width { get; }
        internal int Height { get; }

        internal DimensionLiveGrid(DimensionRleTerrainMap map, Func<string, bool> canLand)
        {
            _canLand = canLand ?? throw new ArgumentNullException(nameof(canLand));
            DimensionRealMapRules.ValidateRows(map);
            Width = map.WidthTiles;
            Height = map.HeightTiles;
            if (Width > int.MaxValue / Height)
                throw new InvalidOperationException("维度地图格数超出本地索引范围");
            int cells = Width * Height;
            _passableCells = new ulong[(int)(((long)cells + 63) / 64)];

            _rows = new string[Height][];
            for (int y = 0; y < Height; y++)
            {
                _rows[y] = new string[Width];
                DimensionRealMapRules.CopyRow(map, y, 0, Width, _rows[y]);
                int x = 0;
                int[] ids = map.TileArray[y], amounts = map.TileAmounts[y];
                for (int run = 0; run < ids.Length; run++)
                {
                    string id = map.TileIds[ids[run]];
                    if (Register(id)) SetPassableRange(y * Width + x, amounts[run]);
                    x += amounts[run];
                }
            }
        }

        // 地图重载时尚未使用过工具，不能依赖首次点击才创建的工具表判定墙体。
        internal static bool IsWall(string top)
        {
            switch (top)
            {
                case "wall_order": case "wall_evil": case "wall_ancient": case "wall_wild":
                case "wall_green": case "wall_iron": case "wall_light": return true;
                default: return false;
            }
        }

        // 通行要求底层可落脚，且上层没有阻断移动的墙。
        private bool Register(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || id[0] == ':')
                throw new ArgumentException("维度地表 id 不能为空", nameof(id));
            if (_passable.TryGetValue(id, out bool existing)) return existing;
            int colon = id.IndexOf(':');
            bool ground = _canLand(colon < 0 ? id : id.Substring(0, colon));
            bool passable = ground && (colon < 0 || !IsWall(id.Substring(colon + 1)));
            _passable.Add(id, passable);
            return passable;
        }

        private void SetPassableRange(int start, int count)
        {
            if (count <= 0) return;
            int end = start + count;
            int firstWord = start >> 6, lastWord = (end - 1) >> 6;
            for (int word = firstWord; word <= lastWord; word++)
            {
                int low = word == firstWord ? start & 63 : 0;
                int high = word == lastWord ? ((end - 1) & 63) + 1 : 64;
                ulong mask = high - low == 64 ? ulong.MaxValue : ((1UL << (high - low)) - 1UL) << low;
                _passableCells[word] |= mask;
            }
        }

        private void CheckPosition(int x, int y)
        {
            if (x < 0 || x >= Width) throw new ArgumentOutOfRangeException(nameof(x));
            if (y < 0 || y >= Height) throw new ArgumentOutOfRangeException(nameof(y));
        }

        internal string Get(int x, int y)
        {
            CheckPosition(x, y);
            return _rows[y][x];
        }

        internal void Set(int x, int y, string id)
        {
            CheckPosition(x, y);
            bool passable = Register(id);
            _rows[y][x] = id;
            int cell = x + y * Width;
            ulong mask = 1UL << (cell & 63);
            int word = cell >> 6;
            if (passable) _passableCells[word] |= mask;
            else _passableCells[word] &= ~mask;
        }

        internal bool CanStand(int x, int y) =>
            x >= 0 && x < Width && y >= 0 && y < Height &&
            (_passableCells[(x + y * Width) >> 6] & (1UL << ((x + y * Width) & 63))) != 0;

        // 运行中的地图始终持有同一组 RLE 行。草地扩散或笔刷只重编码改动过的行。
        internal void WriteChangedRows(DimensionRleTerrainMap map, HashSet<int> rows)
        {
            if (map.WidthTiles != Width || map.HeightTiles != Height)
                throw new InvalidOperationException("维度实时地形与存档尺寸不一致");
            var index = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < map.TileIds.Count; i++) index.Add(map.TileIds[i], i);
            for (int y = 0; y < Height; y++)
                if (rows == null || rows.Contains(y))
                    DimensionRealMapRules.EncodeRow(_rows[y], index, map.TileIds,
                        out map.TileArray[y], out map.TileAmounts[y]);
        }

        internal void WriteTo(DimensionRleTerrainMap map)
        {
            DimensionRealMapRules.ValidateRows(map);
            WriteChangedRows(map, null);
        }

        /// <summary>只从四个正交相邻的可站立格中选取一步。与其他单位的更新顺序及全局随机数无关。</summary>
        internal int NextCell(int cell, long entityId, long tick, int seed)
        {
            if (cell < 0 || cell >= Width * Height) throw new ArgumentOutOfRangeException(nameof(cell));
            int x = cell % Width, y = cell / Width;
            bool left = CanStand(x - 1, y), right = CanStand(x + 1, y);
            bool down = CanStand(x, y - 1), up = CanStand(x, y + 1);
            int count = (left ? 1 : 0) + (right ? 1 : 0) + (down ? 1 : 0) + (up ? 1 : 0);
            if (count == 0) return cell;

            int choice = (int)(StepRandom(entityId, tick, seed) % (uint)count);
            if (left && choice-- == 0) return cell - 1;
            if (right && choice-- == 0) return cell + 1;
            if (down && choice-- == 0) return cell - Width;
            return cell + Width;
        }

        private static ulong StepRandom(long entityId, long tick, int seed)
        {
            unchecked
            {
                ulong n = (ulong)entityId + (ulong)tick * 0x9E3779B97F4A7C15UL + ((ulong)(uint)seed << 32);
                n = (n ^ (n >> 30)) * 0xBF58476D1CE4E5B9UL;
                n = (n ^ (n >> 27)) * 0x94D049BB133111EBUL;
                return n ^ (n >> 31);
            }
        }
    }
}
