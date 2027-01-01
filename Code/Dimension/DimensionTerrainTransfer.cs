using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    /// <summary>拼接后的地形行跨度可能改变。按每张原图自己的宽度解码索引，再加上本次拼入的坐标偏移。</summary>
    internal static class DimensionTerrainTransfer
    {
        internal static void Apply(SavedMap home, IList<SavedMap> fragments,
            IList<DimensionMapRect> placements, DimensionRleTerrainMap terrain)
        {
            if (home == null) throw new ArgumentNullException(nameof(home));
            if (fragments == null) throw new ArgumentNullException(nameof(fragments));
            if (placements == null) throw new ArgumentNullException(nameof(placements));
            if (terrain == null) throw new ArgumentNullException(nameof(terrain));
            if (placements.Count != fragments.Count)
                throw new InvalidDataException("维度碎片数量和地形位置数量不一致");

            int width = terrain.WidthTiles, height = terrain.HeightTiles;
            if (width <= 0 || height <= 0 || width > int.MaxValue / height)
                throw new InvalidDataException("合并后的地图尺寸超出地块索引范围");

            var fire = new List<int>();
            var frozen = new List<int>();
            var eaters = new List<int>();
            var creators = new List<int>();
            var tiles = new List<WorldTileData>();
            const int zone = DimensionRealMapRules.ZoneTileSize;
            Append(home, new DimensionMapRect(0, 0, checked(home.width * zone), checked(home.height * zone)));
            for (int i = 0; i < fragments.Count; i++) Append(fragments[i], placements[i]);

            // 全部来源都验证通过后再替换主图列表，碎片原数据保持独立。
            home.fire = fire;
            home.frozen_tiles = frozen;
            home.conwayEater = eaters;
            home.conwayCreator = creators;
            home.tiles = tiles;

            void Append(SavedMap source, DimensionMapRect rect)
            {
                if (source == null || rect == null || !rect.IsValid ||
                    rect.Width != checked(source.width * zone) || rect.Height != checked(source.height * zone) ||
                    rect.X > width - rect.Width || rect.Y > height - rect.Height)
                    throw new InvalidDataException("原地图尺寸与合并位置不符");

                foreach (int id in source.fire) fire.Add(Remap(id, rect, width));
                foreach (int id in source.frozen_tiles) frozen.Add(Remap(id, rect, width));
                foreach (int id in source.conwayEater) eaters.Add(Remap(id, rect, width));
                foreach (int id in source.conwayCreator) creators.Add(Remap(id, rect, width));
                foreach (var tile in source.tiles)
                {
                    if (tile == null) throw new InvalidDataException("原地图存在空地块记录");
                    // tile_id 只读，原版构造函数会清空其他状态，因此在构造后逐项写回。
                    tiles.Add(new WorldTileData(Remap(tile.tile_id, rect, width))
                    {
                        type = tile.type,
                        height = tile.height,
                        conwayType = tile.conwayType,
                        fire_timestamp = tile.fire_timestamp,
                        frozen = tile.frozen
                    });
                }
            }
        }

        private static int Remap(int id, DimensionMapRect rect, int width)
        {
            if (id < 0 || id / rect.Width >= rect.Height)
                throw new InvalidDataException("原地图的特殊地块索引越界 " + id);
            return checked((rect.Y + id / rect.Width) * width + rect.X + id % rect.Width);
        }
    }
}
