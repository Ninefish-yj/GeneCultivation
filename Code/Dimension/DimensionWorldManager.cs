
using System;
using System.IO;
using UnityEngine;

namespace Code.Dimension
{
    public static class DimensionWorldManager
    {
        internal static string MetaFilePath(string folder)
        {
            return Path.Combine(folder, "GeneCultivationDim", "meta.json");
        }

        public static TileType ResolveLandTileForAbility()
        {
            try
            {
                TileType fallback = null;
                foreach (TileType tt in AssetManager.tiles.list)
                {
                    if (tt == null || tt.liquid) continue;
                    string id = tt.id ?? "";
                    if (id.IndexOf("swamp", StringComparison.OrdinalIgnoreCase) >= 0) return tt;
                    if (fallback == null && id.IndexOf("soil", StringComparison.OrdinalIgnoreCase) >= 0) fallback = tt;
                }
                if (fallback != null) return fallback;
                return AssetManager.tiles.get("soil_low");
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionWorld", __safeEx); return null; }
        }
    }
}