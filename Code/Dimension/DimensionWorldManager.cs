// ============================================================
// 维度空间（v0.27.0：**移除世界切换**）
// 旧实现把维度空间做成"第二张地图 + 存档热切换"，维护成本高、单位丢失问题多，
// 已整体废弃。现在维度空间回归"位面增益场"：
//   · 不再备份/切图/化身重建/模板/星空地图
//   · 单位通过 DimensionRealmManager.MarkInhabitant 登记为"空间成员"，在主世界内享受空间增益
// 本类只保留少量 API 兼容壳，全部安全返回，不再触碰存档与世界。
// ============================================================

using System;
using System.IO;
using UnityEngine;

namespace Code.Dimension
{
    public static class DimensionWorldManager
    {
        private static bool _logged;

        /// <summary>恒为 false（世界切换已移除，便于旧调用点安全短路）</summary>
        public static bool IsInDimensionWorld => false;

        /// <summary>维度元数据路径（随主存档：<save>/GeneCultivationDim/meta.json）</summary>
        public static string MetaFilePath
        {
            get
            {
                try
                {
                    string cur = "";
                    try { cur = SaveManager.currentSavePath ?? ""; } catch (Exception) { }
                    if (!string.IsNullOrEmpty(cur) && Directory.Exists(cur))
                    {
                        string dir = Path.Combine(cur, "GeneCultivationDim");
                        return Path.Combine(dir, "meta.json");
                    }
                }
                catch (Exception) { }
                return Path.Combine(Application.persistentDataPath, "GeneCultivation", "dim_meta.json");
            }
        }

        public static void Init()
        {
            if (_logged) return;
            _logged = true;
            Code.Core.DSDebug.Verbose("[维度空间] 已切换为『位面增益场』模式（世界切换功能已移除）");
        }

        public static bool RefreshSaveKey() => false;

        public static void EnsureStateMatchesWorld() { }

        public static void TickPendingSave(float pDeltaTime) { }

        /// <summary>世界切换已移除：不再切地图</summary>
        public static bool TryEnterDimensionWorld(Actor pActor)
        {
            try
            {
                Code.Core.DSNotificationManager.NotifyInfo("维度空间已改为原地增益：用「移入维度空间」把单位纳为空间成员即可");
            }
            catch (Exception) { }
            return false;
        }

        public static bool ReturnToMainWorld() => false;

        /// <summary>造陆技能用地皮：遍历 tile 库挑一块非液体陆地（沼泽优先）</summary>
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
            catch (Exception) { return null; }
        }
    }
}