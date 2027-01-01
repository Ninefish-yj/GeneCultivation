using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>主图固定在原点，按输入顺序拼入完整的维度地形。返回的矩形可直接平移本地实体坐标。</summary>
    internal static class DimensionAccretion
    {
        private const int Zone = DimensionRealMapRules.ZoneTileSize;

        internal static DimensionRleTerrainMap Merge(DimensionRleTerrainMap home,
            IList<DimensionRleTerrainMap> fragments, out List<DimensionMapRect> placements)
        {
            if (fragments == null) throw new ArgumentNullException(nameof(fragments));
            DimensionRealMapRules.ValidateRows(home);
            int width = home.ZonesX;
            foreach (var part in fragments)
            {
                DimensionRealMapRules.ValidateRows(part);
                width = Math.Max(width, part.ZonesX);
            }

            // 只有单块碎片超宽时才改变主图行跨度。每列记录首个未占用区的高度，
            // 对每块碎片选择支撑高度最低、同高最靠左的连续列，避免高低混合时整行留空。
            int height = home.ZonesY;
            CheckArea(width, height);
            var tops = new int[width];
            for (int x = 0; x < home.ZonesX; x++) tops[x] = height;
            placements = new List<DimensionMapRect>(fragments.Count);
            foreach (var part in fragments)
            {
                int left = 0, bottom = int.MaxValue;
                for (int x = 0; x <= width - part.ZonesX; x++)
                {
                    int y = 0;
                    for (int col = x; col < x + part.ZonesX; col++)
                        y = Math.Max(y, tops[col]);
                    if (y >= bottom) continue;
                    left = x;
                    bottom = y;
                    if (y == 0) break;
                }
                int top = checked(bottom + part.ZonesY);
                height = Math.Max(height, top);
                CheckArea(width, height);
                for (int col = left; col < left + part.ZonesX; col++) tops[col] = top;
                placements.Add(new DimensionMapRect(left * Zone, bottom * Zone, part.WidthTiles, part.HeightTiles));
            }

            var result = new DimensionRleTerrainMap
            {
                ZonesX = width, ZonesY = height,
                TileArray = new int[height * Zone][], TileAmounts = new int[height * Zone][]
            };
            var index = new Dictionary<string, int>(StringComparer.Ordinal);
            var row = new string[result.WidthTiles];
            var scratch = new string[result.WidthTiles];
            // 每次只展开一行。按完整地形 id 统一编号，跨接缝相同的上下层组合也合并为一段。
            for (int y = 0; y < result.HeightTiles; y++)
            {
                int filled = y < home.HeightTiles ? home.WidthTiles : 0;
                if (filled != 0) DimensionRealMapRules.CopyRow(home, y, 0, filled, row);
                for (int x = filled; x < row.Length; x++) row[x] = DimensionTerrainPalette.DefaultDeepWaterTileId;
                for (int i = 0; i < placements.Count; i++)
                {
                    var rect = placements[i];
                    if (y < rect.Y || y >= rect.Bottom) continue;
                    DimensionRealMapRules.CopyRow(fragments[i], y - rect.Y, 0, rect.Width, scratch);
                    Array.Copy(scratch, 0, row, rect.X, rect.Width);
                }
                DimensionRealMapRules.EncodeRow(row, index, result.TileIds, out result.TileArray[y], out result.TileAmounts[y]);
            }
            return result;
        }

        // 原版 MapBox.setMapSize 和 SaveManager.loadTileArray 都按 int 计算总格数。
        private static void CheckArea(int width, int height)
        {
            if ((long)width * height > int.MaxValue / (Zone * Zone))
                throw new InvalidOperationException($"合并后的地图 {width}×{height} 区超出原版地块索引范围");
        }
    }
}
