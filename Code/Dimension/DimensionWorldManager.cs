// ============================================================
// 维度空间多世界切换管理器（v0.13.0）
// 维度空间 = 真·独立地图（参考机械师模组 SuperMechMultiWorld 模式）
// 进入：备份主世界 → 加载/生成维度空间地图 → 随行单位以化身重建（同 id + custom_data 全量复制）
// 退出：保存空间地图 → 数据快照 → 加载主世界备份 → 修炼成果写回 → 恢复存档路径
// 种族保持：化身按原 assetId 生成，退出时主世界单位从备份恢复，杜绝"换存档变种族"
// ============================================================

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.UI;
using UnityEngine;

namespace Code.Dimension
{
    /// <summary>
    /// 维度空间多世界切换核心：存档隔离 + 单位随行 + 返回主世界
    /// </summary>
    public static class DimensionWorldManager
    {
        // ========== 存档布局（全部隔离在模组目录，不动玩家原存档） ==========
        // v0.18.84 统一目录：并入主模组 GeneCultivation/Dim（旧 GenCultivationDim 自动迁移）
        private static string SaveRoot => Path.Combine(Application.persistentDataPath, "GeneCultivation", "Dim");
        private static string OldSaveRoot => Path.Combine(Application.persistentDataPath, "GenCultivationDim");

        // v0.26.108：维度空间**随主存档隔离**——原来 dim_space / main_backup / state 是全局共享，
        // 换主存档仍会读到同一份维度空间（等于"跨存档"），与世界切换语义冲突。
        // 现在按主存档路径派生一个 key，各自一套目录：
        //   GeneCultivation/Dim/dim_<saveKey>/space      维度空间地图
        //   GeneCultivation/Dim/dim_<saveKey>/main_backup 主世界备份
        //   GeneCultivation/Dim/dim_<saveKey>/state.txt  是否处于空间
        private static string _saveKey = "default";
        private static string SaveKey => string.IsNullOrEmpty(_saveKey) ? "default" : _saveKey;
        private static string SaveDir => Path.Combine(SaveRoot, "dim_" + SaveKey);
        private static string MainBackupDir => Path.Combine(SaveDir, "main_backup");

        // v0.26.118：维度空间地图**放进主存档目录**，真正"跟随游戏存档"——
        //   <主存档目录>/GeneCultivationDim/space/     维度空间地图（复制/移动/云同步存档时会一起走）
        //   <主存档目录>/GeneCultivationDim/meta.json  维度元数据
        // 主世界备份仍留在模组目录（它是进空间期间的临时交换文件，不该跟着存档走），
        // 未存盘的世界（路径为空）退回旧方案 dim_<key>/space。
        private static string SaveDirOnDisk
        {
            get
            {
                try
                {
                    if (!string.IsNullOrEmpty(_originalSavePath) && Directory.Exists(_originalSavePath))
                    {
                        return Path.Combine(_originalSavePath, "GeneCultivationDim");
                    }
                }
                catch (Exception) { }
                return SaveDir;
            }
        }

        /// <summary>
        /// v0.26.122：**预制维度地图模板**（照《凡人修仙传》仙界做法：随包带一张固定地图）。
        /// 模板就是一个存档目录（map.meta + map.wbox + preview），放在 模组目录/WorldTemplates/dim/。
        /// 第一次进空间时把模板拷成该存档的 space/，之后所有存档看到的都是同一张设计好的地图。
        /// </summary>
        private const string TEMPLATE_VERSION = "4";   // v0.26.127：模板格式/地形版本，变了就重生成

        private static string TemplateDir
        {
            get
            {
                try
                {
                    string root = Code.UI.GeneIconCache.GetModRoot();
                    if (string.IsNullOrEmpty(root)) return "";
                    return Path.Combine(root, "WorldTemplates", "dim");
                }
                catch (Exception) { return ""; }
            }
        }

        /// <summary>
        /// v0.26.123：模板比当前 space 新（玩家刚画好/替换了模板）→ 自动重装。
        /// 旧 space 会改名为 space.bak-<时间戳>，不直接删（防误覆盖玩家正在用的维度地图）。
        /// </summary>
        private static bool TemplateIsNewerThanSpace()
        {
            try
            {
                string tpl = TemplateDir;
                if (string.IsNullOrEmpty(tpl)) return false;
                string tplMap = Path.Combine(tpl, "map.wbox");
                string spaceMap = Path.Combine(SpaceDir, "map.wbox");
                if (!File.Exists(tplMap) || !File.Exists(spaceMap)) return false;
                return File.GetLastWriteTimeUtc(tplMap) > File.GetLastWriteTimeUtc(spaceMap).AddSeconds(2);
            }
            catch (Exception) { return false; }
        }

        /// <summary>把旧 space 改名备份，然后重装模板</summary>
        private static bool ReinstallTemplateOverSpace()
        {
            try
            {
                if (Directory.Exists(SpaceDir))
                {
                    string bak = SpaceDir + ".bak-" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    Directory.Move(SpaceDir, bak);
                    DSDebug.Warning("[维度空间] 旧空间地图已备份: " + bak);
                }
                return TryInstallTemplateToSpace();
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 模板重装失败: " + e.Message);
                return false;
            }
        }
        /// <summary>把模板目录拷成 space（不存在则 false）</summary>
        private static bool TryInstallTemplateToSpace()
        {
            try
            {
                string tpl = TemplateDir;
                if (string.IsNullOrEmpty(tpl) || !HasSave(tpl)) return false;
                try { string vp = Path.Combine(tpl, "template.version"); if (!File.Exists(vp) || File.ReadAllText(vp).Trim() != TEMPLATE_VERSION) { DSDebug.Warning("[维度空间] 模板版本过旧，忽略并重新生成"); return false; } } catch (Exception) { return false; }
                if (HasSave(SpaceDir)) return false;
                if (!Directory.Exists(SpaceDir)) Directory.CreateDirectory(SpaceDir);
                foreach (string f in Directory.GetFiles(tpl))
                {
                    File.Copy(f, Path.Combine(SpaceDir, Path.GetFileName(f)), true);
                }
                DSDebug.Warning("[维度空间] 已从预制模板装载维度地图: " + tpl);
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[维度空间] 模板装载跳过: " + e.Message);
                return false;
            }
        }

        /// <summary>
        /// v0.26.124：维度空间固定为**单一群系：奇点沼泽**。
        /// 新生成的空间地图会把整张图地形统一成 swamp_low / swamp_high（原版 swamp 群系地形），
        /// 清掉原生单位与植被，保留中央一块落脚地 → 一眼就能认出"这是维度空间，不是主世界"。
        /// </summary>
        /// <summary>v0.26.127：给"造陆"技能用——返回一块陆地地皮</summary>
        public static TileType ResolveLandTileForAbility() => ResolveByProperties(new[] { "swamp" }, new[] { "soil_low", "soil_high", "sand" });

        /// <summary>v0.26.126: 按优先级取第一个存在的 tile（虚空观感，优先非液体）</summary>
        private static TileType ResolveFirstTile(string[] pIds) => ResolveByIds(pIds);

        /// <summary>按 id 顺序取第一个存在的 tile（找不到返回 null）</summary>
        private static TileType ResolveByIds(string[] pIds)
        {
            try
            {
                foreach (string id in pIds)
                {
                    var tt = AssetManager.tiles.get(id);
                    if (tt != null) return tt;
                }
            }
            catch (Exception) { }
            return null;
        }

        /// <summary>
        /// v0.26.127：不靠猜 id——遍历 tile 库按属性挑：
        /// 陆地 = 非液体且 id 含 swamp/soil；虚空 = 非液体且 id 含 void/space/cosmos/goo，退回 mountains
        /// </summary>
        /// <summary>v0.26.128：椭圆星云区域判定</summary>
        private static bool InBlob(float x, float y, float bx, float by, float rx, float ry)
        {
            float nx = (x - bx) / Mathf.Max(1f, rx);
            float ny = (y - by) / Mathf.Max(1f, ry);
            return nx * nx + ny * ny <= 1f;
        }

        private static TileType ResolveByProperties(string[] pPreferKeys, string[] pFallbackIds, bool pAvoidLiquid = true)
        {
            try
            {
                foreach (TileType tt in AssetManager.tiles.list)
                {
                    if (tt == null) continue;
                    string id = tt.id ?? "";
                    if (pAvoidLiquid && tt.liquid) continue;
                    foreach (string k in pPreferKeys)
                    {
                        if (id.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0) return tt;
                    }
                }
            }
            catch (Exception) { }
            return ResolveByIds(pFallbackIds);
        }

        private static void ApplySingularitySwamp()
        {
            try
            {
                if (World.world == null) return;
                var swampLow = ResolveByProperties(new[] { "swamp" }, new[] { "swamp_low", "soil_low" });
                var swampHigh = ResolveByProperties(new[] { "swamp_high", "swamp" }, new[] { "swamp_high", "soil_high" });
                if (swampLow == null) { DSDebug.Warning("[维度空间] 找不到沼泽地皮，退回普通陆地"); swampLow = ResolveByProperties(new[] { "soil" }, new[] { "soil_low", "sand" }); }
                if (swampLow == null) return;

                // 清掉原生单位（生成的新世界会带动物/文明）
                try
                {
                    var alive = new List<Actor>(World.world.units.units_only_alive);
                    foreach (Actor u in alive)
                    {
                        try { if (u != null) World.world.units.removeObject(u); } catch (Exception) { }
                    }
                }
                catch (Exception) { }

                int w = MapBox.width;
                int h = MapBox.height;
                float cx = w * 0.5f, cy = h * 0.5f;
                float islandR = Mathf.Min(w, h) * 0.30f;
                float centerR = Mathf.Min(w, h) * 0.18f;

                // v0.26.126: 边界外不是水，而是虚空地形（非液体）
                var voidLow = ResolveByProperties(new[] { "void", "space", "cosmos", "goo" }, new[] { "mountains", "soil_high" });
                var voidHigh = ResolveByProperties(new[] { "void_high", "void", "hills" }, new[] { "mountains", "soil_high" });
                var starTile = ResolveByProperties(new[] { "summit", "sand", "snow" }, new[] { "sand", "soil_high" });
                var nebulaTile = ResolveByProperties(new[] { "swamp" }, new[] { "grey_goo", "mountains" });
                if (voidHigh == null) voidHigh = voidLow;

                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        WorldTile tile = World.world.GetTileSimple(x, y);
                        if (tile == null) continue;
                        try
                        {
                            if (tile.top_type != null) MapAction.removeGreens(tile);
                            float d2 = (x - cx) * (x - cx) + (y - cy) * (y - cy);
                            // v0.26.128：把原来 UI 的星空背景搬进地图——虚空底 + 星点 + 星云
                            if (d2 > islandR * islandR)
                            {
                                var pick = voidLow;
                                // 星点：极稀疏的亮点（用雪顶/沙这类亮色地皮）
                                int hsh = (x * 73856093) ^ (y * 19349663);
                                if ((hsh & 0x3FF) == 0 && starTile != null) pick = starTile;
                                else
                                {
                                    // 星云：三团椭圆区域，内部随机点缀
                                    if (InBlob(x, y, cx * 0.55f, cy * 0.7f, w * 0.10f, h * 0.09f)
                                        || InBlob(x, y, cx * 1.45f, cy * 0.6f, w * 0.09f, h * 0.08f)
                                        || InBlob(x, y, cx * 1.1f, cy * 1.5f, w * 0.12f, h * 0.10f))
                                    {
                                        if (((hsh >> 3) & 0x3) == 0 && nebulaTile != null) pick = nebulaTile;
                                    }
                                }
                                MapAction.terraformMain(tile, pick, true);
                                continue;
                            }
                            if (d2 > islandR * islandR)
                            {
                                bool vHigh = ((x * 7 + y * 13) % 9 == 0);
                                MapAction.terraformMain(tile, vHigh && voidHigh != null ? voidHigh : voidLow, true);
                            }
                            else
                            {
                                bool isCenter = d2 <= centerR * centerR;
                                bool useHigh = isCenter || ((x * 7 + y * 13) % 11 == 0);
                                var target = useHigh && swampHigh != null ? swampHigh : swampLow;
                                MapAction.terraformMain(tile, target, true);
                            }
                        }
                        catch (Exception) { }
                    }
                }

                // 中央再叠一层"祭坛"色块（高地沼泽 + 少量深水点缀），强化"浮空平台"观感
                try
                {
                    for (int i = 0; i < 24; i++)
                    {
                        float ang = i * Mathf.PI * 2f / 24f;
                        int px = Mathf.RoundToInt(cx + Mathf.Cos(ang) * centerR * 1.35f);
                        int py = Mathf.RoundToInt(cy + Mathf.Sin(ang) * centerR * 1.35f);
                        WorldTile ring = World.world.GetTileSimple(px, py);
                        if (ring == null) continue;
                        var deep = AssetManager.tiles.get("deep_ocean");
                        if (deep != null) MapAction.terraformMain(ring, deep, true);
                    }
                }
                catch (Exception) { }

                DSDebug.Warning("[维度空间] 已把维度地图统一为「奇点沼泽」单群系");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 奇点沼泽处理失败: " + e.Message);
            }
        }
        /// <summary>首次生成后把这张地图存成模板，之后所有存档共用同一张（不再随机）</summary>
        private static void TryExportSpaceAsTemplate()
        {
            try
            {
                string tpl = TemplateDir;
                if (string.IsNullOrEmpty(tpl)) return;
                if (HasSave(tpl)) return;
                if (!HasSave(SpaceDir)) return;
                if (!Directory.Exists(tpl)) Directory.CreateDirectory(tpl);
                foreach (string f in Directory.GetFiles(SpaceDir))
                {
                    string name = Path.GetFileName(f);
                    if (name.StartsWith("map", StringComparison.OrdinalIgnoreCase) || name.StartsWith("preview", StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(f, Path.Combine(tpl, name), true);
                    }
                }
                try { File.WriteAllText(Path.Combine(tpl, "template.version"), TEMPLATE_VERSION); } catch (Exception) { }
                DSDebug.Warning("[维度空间] 已把当前维度地图导出为模板（后续存档复用同一张）: " + tpl);
            }
            catch (Exception e) { DSDebug.Verbose("[维度空间] 模板导出跳过: " + e.Message); }
        }
        private static string SpaceDir => Path.Combine(SaveDirOnDisk, "space");
        private static string StateFile => Path.Combine(SaveDir, "state.txt");
        /// <summary>维度元数据文件（等级/能量/主人/封禁/倍率），随主存档（v0.26.108）</summary>
        public static string MetaFilePath => Path.Combine(SaveDir, "meta.json");

        /// <summary>主存档路径 → 目录 key（只保留安全字符，稳定可复现）</summary>
        private static string ComputeSaveKey(string pSavePath)
        {
            try
            {
                if (string.IsNullOrEmpty(pSavePath)) return "default";
                string name = Path.GetFileName(pSavePath.TrimEnd('\\', '/'));
                if (string.IsNullOrEmpty(name)) name = pSavePath;
                var sb = new System.Text.StringBuilder();
                foreach (char c in name)
                {
                    if (char.IsLetterOrDigit(c) || c == '_' || c == '-') sb.Append(c);
                    else sb.Append('_');
                }
                string key = sb.ToString().Trim('_');
                if (string.IsNullOrEmpty(key)) key = "default";
                if (key.Length > 40) key = key.Substring(0, 40);
                return key;
            }
            catch (Exception) { return "default"; }
        }

        /// <summary>按当前主存档刷新目录 key（世界加载/切换主存档时调用），返回是否发生变更</summary>
        public static bool RefreshSaveKey()
        {
            string path = "";
            try { path = SaveManager.currentSavePath ?? ""; } catch (Exception) { }

            // v0.26.120：**绝不能用模组内部目录推主存档标识**——
            // 进空间时 SaveWorldTo(MainBackupDir) 会把 currentSavePath 改成备份目录，
            // 加载备份时再改一次；若此时按 currentSavePath 算 key，_originalSavePath 会被改成备份目录，
            // 退出后"主存档"指向备份 → 之后的存档写进备份目录、真正的存档不再更新 → 单位像是被吞了。
            if (IsInternalPath(path)) return false;

            if (IsInDimensionWorld)
            {
                // 空间地图的 currentSavePath 是 SpaceDir，不能用它推 key
                path = _originalSavePath;
            }
            // v0.26.117：新世界还没存过盘时 currentSavePath 为空 → 原来一律落到 dim_default，
            // 多个未存盘世界会共用同一份维度空间。这里用「世界种子 + 世界名」兜底，保证一世界一目录。
            string key = string.IsNullOrEmpty(path)
                ? ComputeSaveKey(BuildWorldFallbackKey())
                : ComputeSaveKey(path);
            bool changed = key != _saveKey;
            _saveKey = key;
            if (!string.IsNullOrEmpty(path) && !IsInDimensionWorld) _originalSavePath = path;
            // v0.26.118：主存档路径变化后，把模组目录里的旧空间地图并入主存档目录
            MigrateSpaceIntoMainSave();
            return changed;
        }

        /// <summary>v0.26.120：是否是模组内部目录（备份/空间/模组数据根）——这类路径不能当主存档</summary>
        private static bool IsInternalPath(string pPath)
        {
            try
            {
                if (string.IsNullOrEmpty(pPath)) return false;
                string full = Path.GetFullPath(pPath);
                if (full.StartsWith(Path.GetFullPath(SaveRoot), StringComparison.OrdinalIgnoreCase)) return true;
                if (full.IndexOf("GeneCultivationDim", StringComparison.OrdinalIgnoreCase) >= 0) return true;
                if (!string.IsNullOrEmpty(MainBackupDir)
                    && full.StartsWith(Path.GetFullPath(MainBackupDir), StringComparison.OrdinalIgnoreCase)) return true;
            }
            catch (Exception) { }
            return false;
        }

        /// <summary>
        /// v0.26.118：把旧的「模组目录里的空间地图」搬进主存档目录（一次性），
        /// 让维度空间真正跟随游戏存档（复制/移动/云同步存档时一起走）。
        /// </summary>
        private static void MigrateSpaceIntoMainSave()
        {
            try
            {
                string legacySpace = Path.Combine(SaveDir, "space");
                string targetSpace = SpaceDir;
                if (string.Equals(legacySpace, targetSpace, StringComparison.OrdinalIgnoreCase)) return;
                if (!Directory.Exists(legacySpace) || Directory.Exists(targetSpace)) return;

                string parent = Path.GetDirectoryName(targetSpace);
                if (!string.IsNullOrEmpty(parent) && !Directory.Exists(parent)) Directory.CreateDirectory(parent);
                Directory.Move(legacySpace, targetSpace);

                string legacyMeta = Path.Combine(SaveDir, "meta.json");
                string targetMeta = Path.Combine(SaveDirOnDisk, "meta.json");
                if (File.Exists(legacyMeta) && !File.Exists(targetMeta)) File.Move(legacyMeta, targetMeta);

                DSDebug.Verbose("[维度空间] 空间地图已并入主存档目录: " + targetSpace);
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[维度空间] 空间地图并入主存档跳过: " + e.Message);
            }
        }

        /// <summary>未存盘世界的稳定标识（种子 + 世界名）</summary>
        private static string BuildWorldFallbackKey()
        {
            try
            {
                int seed = MapBox.current_world_seed_id;
                string worldName = "";
                try { worldName = World.world != null ? World.world.name : ""; } catch (Exception) { }
                return "world_" + seed + "_" + (worldName ?? "");
            }
            catch (Exception) { return "default"; }
        }

        /// <summary>v0.26.117：在 Dim 目录写一份人类可读说明（各子目录干什么、能不能删）</summary>
        private static void WriteFolderReadme()
        {
            try
            {
                string path = Path.Combine(SaveRoot, "README.txt");
                if (File.Exists(path)) return;
                string text =
                    "本目录是《基因修炼》模组「维度空间」的存档数据（全部与主存档隔离，不动玩家原存档）。\r\n" +
                    "\r\n" +
                    "<主存档目录>/GeneCultivationDim/   维度空间数据（**跟着游戏存档走**：复制/移动/云同步存档时会一起走）\r\n" +
                    "  space/                  维度空间地图（一份独立小存档）\r\n" +
                    "  meta.json               维度等级/能量/大小/主人/封禁名单/修炼倍率\r\n" +
                    "（未存盘的世界暂存到模组目录 Dim/dim_<世界标识>/）\r\n" +
                    "dim_<世界标识>/           仅用于未存盘世界 + 主世界临时备份\r\n" +
                    "  space/                  维度空间地图（进空间时切换到这张图，等于一份独立小存档）\r\n" +
                    "  main_backup/            进入空间前对主世界做的备份（返回主世界时从这里恢复）\r\n" +
                    "  state.txt               是否处于空间视角（1/0）\r\n" +
                    "  meta.json               维度等级/能量/大小/主人/封禁名单/修炼倍率\r\n" +
                    "\r\n" +
                    "删除规则：\r\n" +
                    "  · 想重置某个存档的维度空间 → 删掉对应的 dim_<存档标识> 整个目录（主世界不受影响）\r\n" +
                    "  · 正在维度空间里时不要在游戏运行中删（会丢空间里的单位状态）\r\n" +
                    "  · 其余文件请勿手改，格式损坏会被模组自动备份为 .corrupt-<时间戳>\r\n";
                File.WriteAllText(path, text, new System.Text.UTF8Encoding(false));
            }
            catch (Exception) { }
        }
        /// <summary>把历史共享目录（dim_space / main_backup / dim_state.txt）迁移到当前主存档的子目录</summary>
        private static void MigrateLegacySharedDir()
        {
            try
            {
                string legacySpace = Path.Combine(SaveRoot, "dim_space");
                string legacyBackup = Path.Combine(SaveRoot, "main_backup");
                string legacyState = Path.Combine(SaveRoot, "dim_state.txt");
                if (!Directory.Exists(SaveDir)) Directory.CreateDirectory(SaveDir);

                if (Directory.Exists(legacySpace) && !Directory.Exists(SpaceDir))
                {
                    Directory.Move(legacySpace, SpaceDir);
                    DSDebug.Verbose("[维度空间] 旧共享空间存档已并入当前主存档: " + SpaceDir);
                }
                if (Directory.Exists(legacyBackup) && !Directory.Exists(MainBackupDir))
                {
                    Directory.Move(legacyBackup, MainBackupDir);
                }
                if (File.Exists(legacyState) && !File.Exists(StateFile))
                {
                    File.Copy(legacyState, StateFile, true);
                    File.Delete(legacyState);
                }
            }
            catch (Exception e) { DSDebug.Verbose("[维度空间] 旧目录迁移跳过: " + e.Message); }
        }

        private static bool _initialized = false;

        /// <summary>玩家原始存档路径（进入空间前记录，退出时恢复）</summary>
        private static string _originalSavePath = "";

        /// <summary>当前是否处于维度空间地图</summary>
        public static bool IsInDimensionWorld { get; private set; } = false;

        // ========== 单位 custom_data 数据快照 ==========
        /// <summary>单单位 custom_data 全量快照（float/int/bool/string/long 五容器）</summary>
        public class CustomDataSnapshot
        {
            public Dictionary<string, float> Floats = new Dictionary<string, float>();
            public Dictionary<string, int> Ints = new Dictionary<string, int>();
            public Dictionary<string, bool> Bools = new Dictionary<string, bool>();
            public Dictionary<string, string> Strings = new Dictionary<string, string>();
            public Dictionary<string, long> Longs = new Dictionary<string, long>();
        }

        // ========== 初始化 ==========
        public static void Init()
        {
            if (_initialized) return;
            try
            {
                // v0.18.84 旧目录迁移：GenCultivationDim → GeneCultivation/Dim（一次搬移，保留玩家维度存档）
                try
                {
                    if (Directory.Exists(OldSaveRoot) && !Directory.Exists(SaveRoot))
                    {
                        Directory.CreateDirectory(Path.Combine(Application.persistentDataPath, "GeneCultivation"));
                        Directory.Move(OldSaveRoot, SaveRoot);
                        DSDebug.Verbose("[维度空间] 数据目录已迁移: GenCultivationDim → GeneCultivation/Dim");
                    }
                }
                catch (Exception moveEx)
                {
                    DSDebug.Warning("[维度空间] 数据目录迁移失败: " + moveEx.Message);
                }

                if (!Directory.Exists(SaveRoot)) Directory.CreateDirectory(SaveRoot);
                try
                {
                    _originalSavePath = SaveManager.currentSavePath ?? "";
                }
                catch (Exception) { _originalSavePath = ""; }
                // v0.26.108：按主存档派生目录 key，并把旧的共享目录并入当前主存档
                RefreshSaveKey();
                MigrateLegacySharedDir();
                WriteFolderReadme();   // v0.26.117：给玩家看的目录说明
                try { if (!Directory.Exists(SaveDir)) Directory.CreateDirectory(SaveDir); } catch (Exception) { }
                _initialized = true;
                DSDebug.Verbose("[维度空间] 多世界切换系统初始化完成: " + SaveRoot);
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 多世界初始化失败: " + e.Message);
            }
        }

        // ========== 进入维度空间（世界切换） ==========
        /// <summary>单位进入维度空间（主地图 → 维度空间地图，所有已登记的空间居民随行）</summary>
        public static bool TryEnterDimensionWorld(Actor actor)
        {
            // v0.26.127：允许无单位进入（维度空间本身就是一张可参观的地图）
            if (actor != null && !actor.isAlive()) return false;
            Init();

            if (IsInDimensionWorld)
            {
                DSNotificationManager.NotifyInfo("维度空间已开启，无需重复进入。");
                return false;
            }

            try
            {
                // v0.26.131：没选单位（actor==null）时跳过境界/封禁校验——维度空间是一张可参观的地图
                if (actor != null)
                {
                    try { CultivationData.SyncFromTraits(actor); } catch (Exception) { }
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier < 11)
                    {
                        DSNotificationManager.NotifyInfo(UILocalization.Get("dim_cannot_enter"));
                        return false;
                    }
                    if (DimensionRealmManager.IsBanned(actor.getID()))
                    {
                        DSNotificationManager.NotifyInfo("维度空间拒绝进入：该单位已被空间主宰封禁");
                        return false;
                    }
                }

                // v0.26.92：立即登记进入者为空间居民（写存档标记 + 进居民列表，
                // 星图/空间内列表即刻可见，不再等年度结算/地图重建）
                DimensionRealmManager.MarkInhabitant(actor);   // MarkInhabitant 自带 null 判空（v0.26.131）

                // 收集随行单位 = 主地图上所有已登记的空间居民（11阶+存活）
                var travelers = CollectTravelers();
                if (travelers.Count == 0)
                {
                    // v0.26.92：同步清理居民列表（MarkInhabitant 已登记，失败需回滚）
                    DimensionRealmManager.UnregisterInhabitant(actor);
                    DSNotificationManager.NotifyInfo("维度空间进入失败：没有可随行的空间居民。");
                    return false;
                }

                // 记录原始存档路径（若尚未记录）
                if (string.IsNullOrEmpty(_originalSavePath))
                {
                    try { _originalSavePath = SaveManager.currentSavePath ?? ""; } catch (Exception) { }
                }

                // ① 备份主世界（压缩、免目录校验——目录可能不存在需自建）
                bool backed = SaveWorldTo(MainBackupDir);
                if (!backed)
                {
                    // v0.26.92：同步清理居民列表（MarkInhabitant 已登记，失败需回滚）
                    DimensionRealmManager.UnregisterInhabitant(actor);
                    DSNotificationManager.NotifyInfo("维度空间进入失败：主世界备份失败，已取消切换。");
                    return false;
                }

                // ② 切换地图：有空间存档则加载，否则生成新空间地图
                bool spaceExists = HasSave(SpaceDir);
                // v0.26.122：没有空间存档时先尝试装载"预制维度地图模板"（固定设计地图，不随机生成）
                if (!spaceExists) spaceExists = TryInstallTemplateToSpace();
                // v0.26.123：玩家替换了模板（模板 map.wbox 更新）→ 自动重装，旧 space 备份
                else if (TemplateIsNewerThanSpace())
                {
                    if (ReinstallTemplateOverSpace())
                    {
                        spaceExists = HasSave(SpaceDir);
                    }
                }
                if (spaceExists)
                {
                    LoadWorldFrom(SpaceDir);
                }
                else
                {
                    if (!GenerateSpaceWorld()) return false;
                }

                // ③ 化身重建：确保每个随行单位在空间地图都有同 id 化身
                // v0.21.16 生成新空间地图时（异步生成中）不立即放单位——缓存 travelers，
                // 等地图生成完成（TickPendingSave 存档成功后）再重建，避免撞未就绪地图。
                int spawned = 0;
                if (_pendingSpaceSave)
                {
                    _pendingTravelers = travelers;
                    DSDebug.Verbose($"[维度空间] 空间地图生成中，{travelers.Count} 名随行居民延迟重建");
                }
                else
                {
                    foreach (Actor t in travelers)
                    {
                        if (t == null || !t.isAlive()) continue;
                        if (FindActorById(t.getID()) == null)
                        {
                            bool ok = SpawnTraveler(t);
                            if (!ok) { try { ok = SpawnTravelerAtRandom(t); } catch (Exception) { } }   // v0.26.130：失败重试一次随机落点
                            if (ok) spawned++;
                        }
                    }
                    DSDebug.Verbose($"[维度空间] 空间化身重建完成，新建 {spawned} 个");
                    if (spawned < travelers.Count)
                    {
                        DSDebug.Warning($"[维度空间] 有 {travelers.Count - spawned} 名随行单位化身重建失败（空间地图里看不到，退出后会随主世界备份回来）");
                    }
                }

                // ④ 状态切换
                try { DimensionRealmManager.SaveMetaToDisk(); } catch (Exception) { }   // v0.26.108：进空间前落盘
                IsInDimensionWorld = true;
                try { SaveManager.currentSavePath = SpaceDir; } catch (Exception) { }
                WriteState(true);

                // ⑤ 重建空间居民列表（空间地图化身）
                try { DimensionRealmManager.RebuildInhabitants(); } catch (Exception) { }

                DSNotificationManager.NotifyMajor(UILocalization.Get("dim_enter"),
                    string.Format(UILocalization.Get("dim_enter_macro"), Code.Realm.TitleSuffixManager.GetBaseName(actor)));
                DSDebug.Warning($"[GeneCultivation] 维度空间已开启（世界切换）：{travelers.Count} 名空间居民随行");
                return true;
            }
            catch (Exception e)
            {
                try { CultivationData.SetInDimensionSpace(actor, false); } catch (Exception) { }
                DSDebug.Warning("[GeneCultivation] 进入维度空间（世界切换）失败: " + e.Message);
                return false;
            }
        }

        // ========== 返回主世界（世界切换） ==========
        /// <summary>返回主世界（维度空间地图 → 主地图；修炼成果写回，空间居民标记清除）</summary>
        public static bool ReturnToMainWorld()
        {
            if (!IsInDimensionWorld) return false;
            Init();

            try
            {
                try { DimensionRealmManager.SaveMetaToDisk(); } catch (Exception) { }   // v0.26.108：离开前落盘元数据
                // ① 保存空间地图（化身与空间数据持久化，供下次进入）
                bool saved = SaveWorldTo(SpaceDir);
                if (!saved)
                {
                    DSNotificationManager.NotifyInfo("返回主世界失败：维度空间存档失败。");
                    return false;
                }

                // ② 采集空间居民数据快照（先取纯数据，切图后对象失效也不影响）
                var snapshots = new Dictionary<long, CustomDataSnapshot>();
                foreach (Actor a in EnumerateAliveActors())
                {
                    if (a == null || !a.isAlive()) continue;
                    try
                    {
                        if (!CultivationData.IsInDimensionSpace(a)) continue;
                        snapshots[a.getID()] = ReadCustomData(a);
                    }
                    catch { /* 跳过半销毁单位，不中断整个返回主世界流程 */ }
                }

                // ③ 加载主世界备份
                bool loaded = LoadWorldFrom(MainBackupDir);
                if (!loaded)
                {
                    DSNotificationManager.NotifyInfo("返回主世界失败：主世界备份加载失败。");
                    return false;
                }

                // ④ 修炼成果写回 + 清除空间标记（主世界单位 = 备份中的原单位）
                int written = 0;
                foreach (var kv in snapshots)
                {
                    Actor mainUnit = FindActorById(kv.Key);
                    if (mainUnit == null || !mainUnit.isAlive()) continue;
                    WriteCustomData(mainUnit, kv.Value);
                    try { CultivationData.SetInDimensionSpace(mainUnit, false); } catch (Exception) { }
                    written++;
                }
                int missing = 0;
                foreach (var kv in snapshots)
                {
                    Actor mainUnit2 = FindActorById(kv.Key);
                    if (mainUnit2 == null || !mainUnit2.isAlive()) missing++;
                }
                if (missing > 0)
                {
                    // v0.26.119：空间里有、主世界备份里没有 → 这些单位回来了也找不到本体（"被吞"）
                    DSDebug.Warning($"[维度空间] 有 {missing} 名空间居民在主世界备份里找不到本体，已跳过回写（可在日志里查 id）");
                }
                DSDebug.Verbose($"[维度空间] 主世界单位回写完成：{written} 名");

                // ⑤ 状态恢复
                IsInDimensionWorld = false;
                try { SaveManager.currentSavePath = _originalSavePath; } catch (Exception) { }
                WriteState(false);

                // ⑥ 重建居民列表（主地图无空间居民）
                try { DimensionRealmManager.RebuildInhabitants(); } catch (Exception) { }

                DSNotificationManager.NotifyMajor(UILocalization.Get("dim_exit"),
                    string.Format(UILocalization.Get("dim_exit"), "空间主宰"));
                DSDebug.Warning("[GeneCultivation] 已返回主世界（世界切换），修炼成果已写回");
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 返回主世界（世界切换）失败: " + e.Message);
                return false;
            }
        }

        // ========== 世界存档/加载/生成 ==========
        private static bool SaveWorldTo(string dir)
        {
            try
            {
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                try { SaveManager.currentSavePath = dir; } catch (Exception) { }
                SaveManager.saveWorldToDirectory(dir, true, false);
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 世界存档失败: " + e.Message);
                return false;
            }
        }

        private static bool LoadWorldFrom(string path)
        {
            try
            {
                try { SaveManager.currentSavePath = path; } catch (Exception) { }

                // MapBox.instance.save_manager 是 internal SaveManager
                // loadWorld(string, bool) 是 internal 方法，反射调用（照机械师模组 SuperMechMultiWorld 模式）
                FieldInfo saveMgrField = typeof(MapBox).GetField("save_manager",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                if (saveMgrField == null || MapBox.instance == null)
                {
                    DSDebug.Warning("[维度空间] 无法获取 save_manager 字段");
                    return false;
                }
                object saveMgr = saveMgrField.GetValue(MapBox.instance);
                if (saveMgr == null)
                {
                    DSDebug.Warning("[维度空间] save_manager 为空");
                    return false;
                }
                MethodInfo loadMethod = saveMgr.GetType().GetMethod("loadWorld",
                    BindingFlags.Instance | BindingFlags.NonPublic,
                    null,
                    new Type[] { typeof(string), typeof(bool) },
                    null);
                if (loadMethod == null)
                {
                    DSDebug.Warning("[维度空间] 无法获取 loadWorld 方法");
                    return false;
                }
                loadMethod.Invoke(saveMgr, new object[] { path, false });
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 世界加载失败: " + e.Message);
                return false;
            }
        }

        /// <summary>生成全新维度空间地图（v0.21.16：不再立即存档——
        /// generateNewMap 是异步的（SmoothLoader 队列驱动，红绘在队列动作里），
        /// 生成未完成就存档/放单位会在 0.51.4 下撞"红绘未就绪 tile"NRE（TilemapExtended.redraw→RefreshTile）。
        /// 改为标记延迟存档：地图生成完成后（SmoothLoader 空闲）由 TickPendingSave 存一次。）</summary>
        private static bool GenerateSpaceWorld()
        {
            try
            {
                if (!Directory.Exists(SpaceDir)) Directory.CreateDirectory(SpaceDir);
                try { SaveManager.currentSavePath = SpaceDir; } catch (Exception) { }

                if (MapBox.instance != null)
                {
                    MapBox.instance.generateNewMap();
                }

                // 标记延迟存档（等 SmoothLoader 空闲/超时后执行一次）
                _pendingSpaceSave = true;
                _pendingSince = Time.unscaledTime;
                _spaceSaved = false;
                DSDebug.Verbose("[维度空间] 新维度空间地图生成已投递，等待生成完成后再存档");
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 生成维度空间地图失败: " + e.Message);
                return false;
            }
        }

        // ============================================================
        // v0.21.16 延迟存档：generateNewMap 异步生成，等 SmoothLoader 空闲再存档
        // ============================================================
        private static bool _pendingSpaceSave = false;
        private static float _pendingSince = 0f;
        private static bool _spaceSaved = false;
        private static List<Actor> _pendingTravelers = null;

        /// <summary>每帧驱动（由 CombatFxFramePatch 挂接）：地图生成完成后存档一次。</summary>
        public static void TickPendingSave(float deltaTime)
        {
            if (!_pendingSpaceSave || _spaceSaved) return;
            try
            {
                // 生成未完成（SmoothLoader 动作队列非空）→ 等待；超时 6s 兜底强制存档
                if (SmoothLoaderBusy() && Time.unscaledTime - _pendingSince < 6f) return;

            // v0.26.124：单一群系「奇点沼泽」——生成完成后先改造地形再存档
            ApplySingularitySwamp();
                SaveManager.saveWorldToDirectory(SpaceDir, true, false);
                _spaceSaved = true;
                _pendingSpaceSave = false;
                DSDebug.Verbose("[维度空间] 维度空间地图生成完成，延迟存档成功");
            // v0.26.122：首次生成的空间地图导出为模板，之后所有存档复用同一张（固定设计地图）
            TryExportSpaceAsTemplate();

                // 地图就绪后重建随行化身（延迟缓存）
                if (_pendingTravelers != null && _pendingTravelers.Count > 0)
                {
                    int rebuilt = 0;
                    foreach (Actor t in _pendingTravelers)
                    {
                        if (t == null || !t.isAlive()) continue;
                        if (FindActorById(t.getID()) == null)
                        {
                            if (SpawnTraveler(t)) rebuilt++;
                        }
                    }
                    DSDebug.Verbose($"[维度空间] 延迟化身重建完成，新建 {rebuilt} 个");
                    _pendingTravelers = null;
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 延迟存档失败: " + e.Message);
                // 存档失败不阻塞流程；下次进入时 HasSave=false 会重新生成
                _pendingSpaceSave = false;
            }
        }

        /// <summary>SmoothLoader 是否仍在处理动作队列（地图生成中）。字段名反射探测，找不到则保守返回 true。</summary>
        private static bool SmoothLoaderBusy()
        {
            try
            {
                var slType = Type.GetType("SmoothLoader, Assembly-CSharp");
                if (slType == null) return true;
                object inst = null;
                foreach (var fieldName in new[] { "instance", "_instance", "self" })
                {
                    var f = slType.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (f != null) { inst = f.GetValue(null); break; }
                }
                if (inst == null && slType.IsAbstract == false)
                {
                    var any = slType.GetField("actions", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    // 静态类则无实例
                    inst = any != null ? null : null;
                }
                foreach (var fieldName in new[] { "actions", "_actions", "actionList", "ActionQueue", "queue" })
                {
                    var f = slType.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                    if (f == null) continue;
                    var v = f.GetValue(inst);
                    if (v is System.Collections.ICollection c) return c.Count > 0;
                    if (v is System.Collections.IEnumerable e) { var en = e.GetEnumerator(); bool any2 = en.MoveNext(); (en as IDisposable)?.Dispose(); return any2; }
                }
                return true; // 找不到队列字段：保守等待
            }
            catch (Exception)
            {
                return true;
            }
        }

        private static bool HasSave(string dir)
        {
            try
            {
                return Directory.Exists(dir) && File.Exists(Path.Combine(dir, "map.meta"));
            }
            catch (Exception) { return false; }
        }

        // ========== 单位随行：化身重建 + custom_data 全量复制 ==========
        /// <summary>重建化身：按原种族(assetId)生成，反射还原原 id，复制全部 custom_data</summary>
        /// <summary>v0.26.130：随机落点重试（原 SPAWN 位置可能被虚空/液体占住）</summary>
        private static bool SpawnTravelerAtRandom(Actor source)
        {
            try
            {
                if (source == null || World.world == null) return false;
                string assetId = GetAssetId(source);
                if (string.IsNullOrEmpty(assetId)) return false;
                for (int i = 0; i < 8; i++)
                {
                    int x = UnityEngine.Random.Range(2, MapBox.width - 2);
                    int y = UnityEngine.Random.Range(2, MapBox.height - 2);
                    var tile = World.world.GetTileSimple(x, y);
                    if (tile == null || (tile.Type != null && tile.Type.liquid)) continue;
                    Actor avatar = World.world.units.spawnNewUnit(assetId, tile, false, true, 6f, null, false, true);
                    if (avatar == null || !avatar.isAlive()) continue;
                    TrySetActorId(avatar, source.getID());
                    CopyCustomData(source, avatar);
                    return true;
                }
            }
            catch (Exception) { }
            return false;
        }

        private static bool SpawnTraveler(Actor source)
        {
            try
            {
                string assetId = GetAssetId(source);
                if (string.IsNullOrEmpty(assetId)) return false;

                WorldTile tile = GetSpawnTile();
                if (tile == null) return false;

                // 按原种族生成（种族保持）
                Actor avatar = World.world.units.spawnNewUnit(assetId, tile, false, true, 6f, null, false, true);
                if (avatar == null || !avatar.isAlive()) return false;

                // 还原原 id（反射：id 在 actorData 上，spawn 后为新建 id）
                TrySetActorId(avatar, source.getID());

                // 全量复制 custom_data（境界/能量/失控/空间等级/维度标记等）
                CopyCustomData(source, avatar);

                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 化身重建失败: " + e.Message);
                return false;
            }
        }

        private static string GetAssetId(Actor actor)
        {
            try
            {
                object data = actor.getData();
                if (data == null) return null;
                var prop = data.GetType().GetProperty("asset_id",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (prop != null) return prop.GetValue(data) as string;
                var field = data.GetType().GetField("asset_id",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null) return field.GetValue(data) as string;
                return null;
            }
            catch (Exception) { return null; }
        }

        private static void TrySetActorId(Actor actor, long originalId)
        {
            try
            {
                object data = actor.getData();
                if (data == null) return;
                var field = data.GetType().GetField("id",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null) field.SetValue(data, originalId);
            }
            catch (Exception) { }
        }

        /// <summary>复制源单位 custom_data 五容器到目标单位</summary>
        private static void CopyCustomData(Actor source, Actor target)
        {
            try
            {
                object srcData = source.getData();
                object dstData = target.getData();
                if (srcData == null || dstData == null) return;
                CopyContainer<float>(srcData, dstData, "custom_data_float");
                CopyContainer<int>(srcData, dstData, "custom_data_int");
                CopyContainer<bool>(srcData, dstData, "custom_data_bool");
                CopyContainer<string>(srcData, dstData, "custom_data_string");
                CopyContainer<long>(srcData, dstData, "custom_data_long");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] custom_data 复制失败: " + e.Message);
            }
        }

        private static void CopyContainer<T>(object srcData, object dstData, string fieldName)
        {
            try
            {
                FieldInfo field = typeof(BaseSystemData).GetField(fieldName,
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field == null) return;
                var srcContainer = field.GetValue(srcData);
                if (srcContainer == null) return;

                var dstContainer = field.GetValue(dstData);
                if (dstContainer == null)
                {
                    // 目标容器为空：实例化同类型容器（与 CultivationData.EnsureCustomDataInitialized 一致）
                    dstContainer = Activator.CreateInstance(typeof(CustomDataContainer<T>));
                    field.SetValue(dstData, dstContainer);
                }

                // 读源 dict
                var dictField = srcContainer.GetType().GetField("dict",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (dictField == null) return;
                var srcDict = dictField.GetValue(srcContainer) as Dictionary<string, T>;
                if (srcDict == null) return;
                var dstDict = dictField.GetValue(dstContainer) as Dictionary<string, T>;
                if (dstDict == null) return;

                dstDict.Clear();
                foreach (var kv in srcDict)
                {
                    dstDict[kv.Key] = kv.Value;
                }
            }
            catch (Exception) { }
        }

        /// <summary>读取单位 custom_data 为纯数据快照</summary>
        public static CustomDataSnapshot ReadCustomData(Actor actor)
        {
            var snap = new CustomDataSnapshot();
            try
            {
                object data = actor.getData();
                if (data == null) return snap;
                ReadContainer(data, "custom_data_float", snap.Floats);
                ReadContainer(data, "custom_data_int", snap.Ints);
                ReadContainer(data, "custom_data_bool", snap.Bools);
                ReadContainer(data, "custom_data_string", snap.Strings);
                ReadContainer(data, "custom_data_long", snap.Longs);
            }
            catch (Exception) { }
            return snap;
        }

        private static void ReadContainer<T>(object data, string fieldName, Dictionary<string, T> target)
        {
            try
            {
                FieldInfo field = typeof(BaseSystemData).GetField(fieldName,
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field == null) return;
                var container = field.GetValue(data);
                if (container == null) return;
                var dictField = container.GetType().GetField("dict",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (dictField == null) return;
                var dict = dictField.GetValue(container) as Dictionary<string, T>;
                if (dict == null) return;
                foreach (var kv in dict) target[kv.Key] = kv.Value;
            }
            catch (Exception) { }
        }

        /// <summary>把数据快照写回单位 custom_data</summary>
        public static void WriteCustomData(Actor actor, CustomDataSnapshot snap)
        {
            if (snap == null) return;
            try
            {
                object data = actor.getData();
                if (data == null) return;
                WriteContainer(data, "custom_data_float", snap.Floats);
                WriteContainer(data, "custom_data_int", snap.Ints);
                WriteContainer(data, "custom_data_bool", snap.Bools);
                WriteContainer(data, "custom_data_string", snap.Strings);
                WriteContainer(data, "custom_data_long", snap.Longs);
            }
            catch (Exception) { }
        }

        private static void WriteContainer<T>(object data, string fieldName, Dictionary<string, T> values)
        {
            try
            {
                FieldInfo field = typeof(BaseSystemData).GetField(fieldName,
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field == null) return;
                var container = field.GetValue(data);
                if (container == null)
                {
                    // 目标容器为空：实例化同类型容器（与 CultivationData.EnsureCustomDataInitialized 一致）
                    container = Activator.CreateInstance(typeof(CustomDataContainer<T>));
                    field.SetValue(data, container);
                }
                var dictField = container.GetType().GetField("dict",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (dictField == null) return;
                var dict = dictField.GetValue(container) as Dictionary<string, T>;
                if (dict == null) return;
                dict.Clear();
                foreach (var kv in values) dict[kv.Key] = kv.Value;
            }
            catch (Exception) { }
        }

        // ========== 辅助 ==========
        /// <summary>收集主地图上所有已登记的空间居民（11阶+存活，且 IsInDimensionSpace=true）</summary>
        private static List<Actor> CollectTravelers()
        {
            var result = new List<Actor>();
            try
            {
                if (World.world == null || World.world.units == null) return result;
                foreach (Actor a in World.world.units.units_only_alive)
                {
                    if (a == null || !a.isAlive()) continue;
                    try
                    {
                        // v0.26.120：成员身份也算随行（退出主世界时只清"当前在空间"标记，成员保留）
                        if (CultivationData.IsInDimensionSpace(a) || DimensionRealmManager.IsMember(a.getID())) result.Add(a);
                    }
                    catch (Exception) { }
                }
            }
            catch (Exception) { }
            return result;
        }

        private static IEnumerable<Actor> EnumerateAliveActors()
        {
            try
            {
                if (World.world == null || World.world.units == null) return new List<Actor>();
                return World.world.units.units_only_alive;
            }
            catch (Exception) { return new List<Actor>(); }
        }

        private static Actor FindActorById(long id)
        {
            try { return SystemManagerExtensions.FindActorById(id); } catch (Exception) { return null; }
        }

        /// <summary>取空间地图一个非液体 tile（反射 tiles_list）</summary>
        private static WorldTile GetSpawnTile()
        {
            try
            {
                if (MapBox.instance == null) return null;
                FieldInfo field = typeof(MapBox).GetField("tiles_list",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                var list = field != null ? field.GetValue(MapBox.instance) as WorldTile[] : null;
                if (list == null || list.Length == 0) return null;

                // 随机采样若干次，取第一个非液体 tile
                for (int i = 0; i < 50; i++)
                {
                    WorldTile t = list[UnityEngine.Random.Range(0, list.Length)];
                    if (t != null && !t.is_liquid) return t;
                }
                // 全失败：取地图中心附近
                for (int i = 0; i < list.Length; i++)
                {
                    if (list[i] != null && !list[i].is_liquid) return list[i];
                }
                return null;
            }
            catch (Exception) { return null; }
        }

        /// <summary>写空间状态标记（持久化；供游戏重启后恢复空间）</summary>
        private static void WriteState(bool inSpace)
        {
            try
            {
                File.WriteAllText(StateFile, inSpace ? "1" : "0");
            }
            catch (Exception) { }
        }

        /// <summary>读取空间状态标记</summary>
        /// <summary>
        /// v0.26.130：世界加载后校准状态——以 currentSavePath 是否等于 SpaceDir 为准，
        /// 避免上次崩溃/异常退出留下 IsInDimensionWorld=true，导致按钮永远显示「退出维度空间」而进不去。
        /// </summary>
        public static void EnsureStateMatchesWorld()
        {
            try
            {
                string cur = "";
                try { cur = SaveManager.currentSavePath ?? ""; } catch (Exception) { }
                bool inSpace = !string.IsNullOrEmpty(cur)
                    && string.Equals(Path.GetFullPath(cur), Path.GetFullPath(SpaceDir), StringComparison.OrdinalIgnoreCase);
                if (IsInDimensionWorld != inSpace)
                {
                    DSDebug.Warning($"[维度空间] 状态校准：IsInDimensionWorld {IsInDimensionWorld} → {inSpace}");
                    IsInDimensionWorld = inSpace;
                }
                WriteState(inSpace);
                if (!inSpace && string.IsNullOrEmpty(_originalSavePath) && !string.IsNullOrEmpty(cur)) _originalSavePath = cur;
            }
            catch (Exception e) { DSDebug.Verbose("[维度空间] 状态校准跳过: " + e.Message); }
        }
        public static bool ReadState()
        {
            try
            {
                if (!File.Exists(StateFile)) return false;
                return File.ReadAllText(StateFile).Trim() == "1";
            }
            catch (Exception) { return false; }
        }

        /// <summary>清空多世界运行时状态（主世界单位标记也一并清除，防卡死）</summary>
        public static void Clear()
        {
            try
            {
                IsInDimensionWorld = false;
                WriteState(false);
                _originalSavePath = "";
                try
                {
                    if (World.world != null && World.world.units != null)
                    {
                        foreach (Actor a in World.world.units.units_only_alive)
                        {
                            if (a != null && a.isAlive() && CultivationData.IsInDimensionSpace(a))
                            {
                                try { CultivationData.SetInDimensionSpace(a, false); } catch (Exception) { }
                            }
                        }
                    }
                }
                catch (Exception) { }
                try { DimensionRealmManager.RebuildInhabitants(); } catch (Exception) { }
                DSDebug.Verbose("[维度空间] 多世界状态已清理");
            }
            catch (Exception) { }
        }
    }
}
