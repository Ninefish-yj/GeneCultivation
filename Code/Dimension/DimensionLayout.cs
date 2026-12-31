using System;
using System.Collections.Generic;
using System.Linq;

namespace Code.Dimension
{
    /// <summary>各维度分别拥有一张原版地图。布局只依赖该空间的数据，与主世界尺寸无关。</summary>
    public static class DimensionLayout
    {
        public const int LegacyLayoutVersion = 1;
        public const int LocalLayoutVersion = 2;

        /// <summary>布局以 tile 计，独立地图按原版 zone 对齐。旧区域引用保留绝对坐标，供提取地形。</summary>
        public static DimensionSpaceRegion Ensure(UnitDimensionSpace space)
        {
            if (space == null) throw new ArgumentNullException(nameof(space));
            int side = DimensionRealMapRules.SnapTilesUp(DimensionRealMapRules.RegionSideForSize(space.Size));
            DimensionSpaceRegion old = space.Region;
            DimensionSpaceRegion local;
            if (old == null)
            {
                local = new DimensionSpaceRegion
                {
                    Width = side, Height = side,
                    TerrainSeed = DimensionRealMapRules.StableSeed(space.OwnerId),
                    TerrainVersion = DimensionRealMapRules.TerrainVersion
                };
                DimensionRealMapRules.RefreshLandmarks(local);
            }
            else
            {
                if (old.LayoutVersion == LegacyLayoutVersion) ValidateLegacy(old);
                else ValidateLocal(old);
                if (!old.Contains(old.GateX, old.GateY) || !old.Contains(old.AnchorX, old.AnchorY))
                    throw new InvalidOperationException("维度地标或区域无效 " + space.OwnerId);
                local = old.Clone();
                local.X = local.Y = 0;
                local.GateX -= old.X;
                local.GateY -= old.Y;
                local.AnchorX -= old.X;
                local.AnchorY -= old.Y;
                local.Width = DimensionRealMapRules.SnapTilesUp(Math.Max(old.Width, side));
                local.Height = DimensionRealMapRules.SnapTilesUp(Math.Max(old.Height, side));
            }
            local.LayoutVersion = LocalLayoutVersion;
            local.TerrainVersion = DimensionRealMapRules.TerrainVersion;
            local.Carved = true;
            ValidateLocal(local);
            if (space.PendingEventType != 0)
            {
                // 早期虚拟地图没有可复用的真实坐标。v4 的预告坐标随旧区域平移，重载后偏移为零。
                float x = old == null ? local.AnchorX : space.PendingEventX - old.X;
                float y = old == null ? local.AnchorY : space.PendingEventY - old.Y;
                DimensionSpaceRegion bounds = old ?? local;
                if (!(x >= 0 && x < bounds.Width && y >= 0 && y < bounds.Height))
                    throw new InvalidOperationException("待处理事件位于维度之外 " + space.OwnerId);
                space.PendingEventX = x;
                space.PendingEventY = y;
            }
            space.Region = local;
            return local;
        }

        public static DimensionRleTerrainMap BuildTerrain(DimensionSpaceRegion region,
            DimensionTerrainPalette palette, DimensionRleTerrainMap previous = null)
        {
            DimensionMapRect copy = null;
            if (previous != null)
                copy = new DimensionMapRect(0, 0, previous.WidthTiles, previous.HeightTiles);
            return Generate(region, palette, previous, copy);
        }

        public static DimensionRleTerrainMap ExtractLegacy(DimensionRleTerrainMap source, DimensionSpaceRegion oldRegion,
            DimensionSpaceRegion local, DimensionTerrainPalette palette)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            ValidateLegacy(oldRegion);
            return Generate(local, palette, source, oldRegion.ToRect());
        }

        // v4 区域与主世界在两轴上均有正偏移。缺失偏移时绝不能从主世界原点复制地形。
        private static void ValidateLegacy(DimensionSpaceRegion region)
        {
            if (region == null || region.LayoutVersion != LegacyLayoutVersion || !region.IsValid ||
                region.X == 0 || region.Y == 0 || region.X > int.MaxValue - region.Width ||
                region.Y > int.MaxValue - region.Height)
                throw new InvalidOperationException("旧版维度坐标偏移缺失或区域越界");
        }

        private static void ValidateLocal(DimensionSpaceRegion region)
        {
            if (region == null || region.LayoutVersion != LocalLayoutVersion ||
                !region.IsValid || region.X != 0 || region.Y != 0 ||
                region.Width % DimensionRealMapRules.ZoneTileSize != 0 ||
                region.Height % DimensionRealMapRules.ZoneTileSize != 0 ||
                region.Width > int.MaxValue / region.Height)
                throw new InvalidOperationException("独立维度地图必须从本地原点开始并按 zone 对齐");
        }

        private static DimensionRleTerrainMap Generate(DimensionSpaceRegion region, DimensionTerrainPalette palette,
            DimensionRleTerrainMap source, DimensionMapRect copy)
        {
            ValidateLocal(region);
            if (palette == null) throw new ArgumentNullException(nameof(palette));
            if (source != null)
            {
                DimensionRealMapRules.ValidateRows(source);
                if (!copy.IsValid || copy.X > source.WidthTiles - copy.Width || copy.Y > source.HeightTiles - copy.Height ||
                    copy.Width > region.Width || copy.Height > region.Height)
                    throw new InvalidOperationException("维度地形源区域越界或目标地图过小");
            }

            var result = new DimensionRleTerrainMap
            {
                ZonesX = region.Width / DimensionRealMapRules.ZoneTileSize,
                ZonesY = region.Height / DimensionRealMapRules.ZoneTileSize,
                TileArray = new int[region.Height][],
                TileAmounts = new int[region.Height][]
            };
            var index = new Dictionary<string, int>();
            var row = new string[region.Width];
            for (int y = 0; y < region.Height; y++)
            {
                int kept = 0;
                if (copy != null && y < copy.Height)
                {
                    kept = copy.Width;
                    DimensionRealMapRules.CopyRow(source, copy.Y + y, copy.X, kept, row);
                }
                for (int x = kept; x < region.Width; x++)
                    row[x] = palette.TileIdFor(DimensionRealMapRules.TerrainAt(region, x, y));
                DimensionRealMapRules.EncodeRow(row, index, result.TileIds, out result.TileArray[y], out result.TileAmounts[y]);
            }
            return result;
        }

        /// <summary>只重编码仍有临时效果的行。多次改写同一格时保留最初的地形。</summary>
        internal static bool RestoreTemporaryTerrain(DimensionRleTerrainMap map, IEnumerable<(int X, int Y, string Id)> origins)
        {
            var cells = new Dictionary<(int X, int Y), string>();
            foreach (var cell in origins)
            {
                if (cell.X < 0 || cell.X >= map.WidthTiles || cell.Y < 0 || cell.Y >= map.HeightTiles || string.IsNullOrEmpty(cell.Id))
                    throw new InvalidOperationException("临时地形与当前世界不匹配");
                var key = (cell.X, cell.Y);
                if (!cells.ContainsKey(key)) cells.Add(key, cell.Id);
            }
            if (cells.Count == 0) return false;
            DimensionRealMapRules.ValidateRows(map);
            var index = new Dictionary<string, int>();
            for (int i = 0; i < map.TileIds.Count; i++) index[map.TileIds[i]] = i;
            var row = new string[map.WidthTiles];
            foreach (var group in cells.GroupBy(pair => pair.Key.Y))
            {
                int y = group.Key;
                DimensionRealMapRules.CopyRow(map, y, 0, row.Length, row);
                foreach (var pair in group) row[pair.Key.X] = pair.Value;
                DimensionRealMapRules.EncodeRow(row, index, map.TileIds, out map.TileArray[y], out map.TileAmounts[y]);
            }
            return true;
        }

        /// <summary>独立地图扩建后，火焰、冰冻和细胞自动机沿用原坐标。索引从零开始。</summary>
        public static List<int> RemapIndices(List<int> indices, int oldWidth, int oldHeight, int newWidth)
        {
            if (oldWidth <= 0 || oldHeight <= 0 || newWidth < oldWidth)
                throw new InvalidOperationException("维度地图尺寸无效或扩建后行宽减小");
            var result = new List<int>(indices?.Count ?? 0);
            if (indices == null) return result;
            foreach (int id in indices)
            {
                if (id < 0 || id / oldWidth >= oldHeight)
                    throw new InvalidOperationException("旧平铺索引越界: " + id);
                result.Add(checked(id / oldWidth * newWidth + id % oldWidth));
            }
            return result;
        }
    }
}
