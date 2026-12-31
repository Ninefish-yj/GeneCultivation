using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        /// <summary>按进入空间时的布局读取地形。预览不载入单位、世界法则或附档。</summary>
        internal static DimensionRleTerrainMap OverviewTerrain(UnitDimensionSpace space)
        {
            if (space == null) throw new ArgumentNullException(nameof(space));
            if (space.Region == null) throw new InvalidOperationException("维度布局尚未初始化 " + space.OwnerId);
            if (_liveWorlds.TryGetValue(space, out var world)) return DestinationTerrain(space.Region, world.Terrain());
            if (space.WorldArchive == null) return DestinationTerrain(space.Region, null);

            using (var stream = DimensionOverviewTerrain.OpenMap(space.WorldArchive.Map))
            using (var text = new StreamReader(stream))
            using (var reader = new JsonTextReader(text))
            {
                var saved = new JsonSerializer().Deserialize<OverviewMap>(reader);
                if (saved == null) throw new InvalidDataException("缺少维度地图地形 " + space.OwnerId);
                var terrain = new DimensionRleTerrainMap
                {
                    ZonesX = saved.Width, ZonesY = saved.Height, TileIds = saved.TileMap,
                    TileArray = saved.TileArray, TileAmounts = saved.TileAmounts
                };
                DimensionRealMapRules.ValidateRows(terrain);
                return DestinationTerrain(space.Region, terrain);
            }
        }

        internal static int OverviewRevision(UnitDimensionSpace space) =>
            _liveWorlds.TryGetValue(space, out var world) ? world.Revision : -1;

        private sealed class OverviewMap
        {
            [JsonProperty("width")] public int Width { get; set; }
            [JsonProperty("height")] public int Height { get; set; }
            [JsonProperty("tileMap")] public List<string> TileMap { get; set; }
            [JsonProperty("tileArray")] public int[][] TileArray { get; set; }
            [JsonProperty("tileAmounts")] public int[][] TileAmounts { get; set; }
        }
    }
}
