
using System;
using System.IO;
using UnityEngine;

namespace Code.Dimension
{
    public static class DimensionWorldManager
    {
        private static bool _logged;

        public static string MetaFilePath
        {
            get
            {
                try
                {
                    string cur = "";
                    Code.Core.Safe.Run("DimensionWorld", () => { cur = SaveManager.currentSavePath ?? ""; });
                    if (!string.IsNullOrEmpty(cur) && Directory.Exists(cur))
                    {
                        string dir = Path.Combine(cur, "GeneCultivationDim");
                        return Path.Combine(dir, "meta.json");
                    }
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionWorld", __safeEx); }
                return Path.Combine(Application.persistentDataPath, "GeneCultivation", "dim_meta.json");
            }
        }

        public static void Init()
        {
            if (_logged) return;
            _logged = true;
            Code.Core.DSDebug.Verbose("[维度空间] 已切换为『位面增益场』模式（世界切换功能已移除）");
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