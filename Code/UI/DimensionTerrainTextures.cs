using System;
using System.Collections.Generic;
using Code.Dimension;
using UnityEngine;

namespace Code.UI
{
    /// <summary>星盘按地形修订号缓存缩略图。正在访问的地图直接使用原版小地图纹理。</summary>
    internal static class DimensionTerrainTextures
    {
        private sealed class Entry
        {
            internal UnitDimensionSpace Space;
            internal DimensionWorldArchive Archive;
            internal int Width, Height, Seed, Revision;
            internal Texture2D Texture;
        }

        private static readonly Dictionary<long, Entry> Cache = new Dictionary<long, Entry>();
        private static readonly List<long> Expired = new List<long>();

        internal static void Prune()
        {
            Expired.Clear();
            foreach (var pair in Cache)
                if (DimensionRealmManager.GetSpace(pair.Key) != pair.Value.Space) Expired.Add(pair.Key);
            foreach (long key in Expired)
            {
                UnityEngine.Object.Destroy(Cache[key].Texture);
                Cache.Remove(key);
            }
        }

        internal static void Clear()
        {
            foreach (var entry in Cache.Values) UnityEngine.Object.Destroy(entry.Texture);
            Cache.Clear();
        }

        internal static Texture2D Cached(UnitDimensionSpace space)
        {
            if (space == DimensionRealmManager.VisitingSpace) return World.world.world_layer.texture;
            var region = space.Region;
            if (Cache.TryGetValue(space.OwnerId, out var entry) &&
                entry.Space == space && entry.Archive == space.WorldArchive &&
                entry.Revision == DimensionRealmManager.OverviewRevision(space) &&
                entry.Width == region.Width && entry.Height == region.Height && entry.Seed == region.TerrainSeed)
                return entry.Texture;
            return null;
        }

        internal static Texture2D Get(UnitDimensionSpace space)
        {
            Texture2D cached = Cached(space);
            if (cached != null) return cached;
            var region = space.Region;
            var texture = Build(DimensionRealmManager.OverviewTerrain(space));
            if (Cache.TryGetValue(space.OwnerId, out var entry)) UnityEngine.Object.Destroy(entry.Texture);
            Cache[space.OwnerId] = new Entry
            {
                Space = space, Archive = space.WorldArchive, Seed = region.TerrainSeed,
                Revision = DimensionRealmManager.OverviewRevision(space),
                Width = region.Width, Height = region.Height, Texture = texture
            };
            return texture;
        }

        private static Color32 TileColor(string id)
        {
            int split = id.IndexOf(':');
            string key = split < 0 ? id : id.Substring(split + 1);
            TileTypeBase tile = split < 0 ? (TileTypeBase)AssetManager.tiles.get(key) : AssetManager.top_tiles.get(key);
            if (tile == null || tile.id != key) throw new InvalidOperationException("维度地图地形未注册 " + id);
            return tile.color;
        }

        private static Texture2D Build(DimensionRleTerrainMap map)
        {
            DimensionRealMapRules.ValidateRows(map);
            int w = Math.Min(map.WidthTiles, 512), h = Math.Min(map.HeightTiles, 512);
            var colors = new Dictionary<string, Color32>();
            var row = new string[map.WidthTiles];
            var pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                int sourceY = (int)((y + 0.5) * map.HeightTiles / h);
                DimensionRealMapRules.CopyRow(map, sourceY, 0, row.Length, row);
                for (int x = 0; x < w; x++)
                {
                    string id = row[(int)((x + 0.5) * row.Length / w)];
                    if (!colors.TryGetValue(id, out var color)) colors.Add(id, color = TileColor(id));
                    pixels[y * w + x] = color;
                }
            }
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }
    }
}
