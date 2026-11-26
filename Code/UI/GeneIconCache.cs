// ============================================================
// 文件: GeneIconCache.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: v0.26.3 —— 35 原素基因图标加载（GameResources/ui/gene_icons/<geneId>.png）
//
// 加载策略（按序尝试，结果缓存）：
//   ① NML 若把模组 GameResources 挂进 Resources：Resources.Load<Sprite>("ui/gene_icons/<id>")
//   ② 文件路径：在 mods 目录下按 mod.json 的 GUID 找到本模组目录，读 GameResources/ui/gene_icons/<id>.png
//      （用 NML 自带 NCMS.Utils.Sprites.LoadSprite，Point 过滤，最近邻缩放不糊）
//   ③ 都失败 → 返回 null（调用方退回显示基因单字符号）
// 只在首次访问时做目录扫描；之后全部命中缓存。
// ============================================================

using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Code.UI
{
    /// <summary>基因图标缓存（按 geneId）</summary>
    public static class GeneIconCache
    {
        private const string RelDir = "ui/gene_icons";
        private const string ModGuid = "GeneCultivation";

        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();
        private static string _modRoot;          // 命中的模组根目录（null=未找到；""=已尝试过但失败）
        private static bool _rootSearched;

        /// <summary>取基因图标（可能为 null）</summary>
        public static Sprite Get(string pGeneId)
        {
            if (string.IsNullOrEmpty(pGeneId)) return null;
            Sprite cached;
            if (_cache.TryGetValue(pGeneId, out cached)) return cached;

            Sprite sp = Load(pGeneId);
            if (sp == null) sp = FallbackWithinFamily(pGeneId);
            _cache[pGeneId] = sp;
            return sp;
        }

        /// <summary>
        /// 同系兜底：本阶图标缺失时，回退同系更低一阶已有的图标（gene_ess_&lt;fam&gt;_&lt;lvl&gt;）。
        /// 非 essence 格式或已是 1 级则返回 null，交调用方走单字符号兜底。
        /// </summary>
        private static Sprite FallbackWithinFamily(string pGeneId)
        {
            var parts = pGeneId.Split('_');
            if (parts.Length < 4) return null;
            if (!int.TryParse(parts[parts.Length - 1], out int lvl) || lvl <= 1) return null;
            string fam = string.Join("_", parts, 2, parts.Length - 3);
            for (int k = lvl - 1; k >= 1; k--)
            {
                string fbId = parts[0] + "_" + parts[1] + "_" + fam + "_" + k;
                Sprite sp = Load(fbId);
                if (sp != null)
                {
                    _cache[fbId] = sp;
                    return sp;
                }
            }
            return null;
        }

        /// <summary>诊断串（图鉴/日志用）：图标根目录是否找到</summary>
        public static string Diagnose()
        {
            string root = FindModRoot();
            return string.IsNullOrEmpty(root) ? "iconRoot=NOT_FOUND" : ("iconRoot=" + root);
        }

        // v0.47.0：UI 图标也要缓存。GetUiIcon 原来每次调用都 Resources.Load（命中还好），
        // 文件分支更是每次 File.Exists + NCMS.Utils.Sprites.LoadSprite（每次新建 Texture2D+Sprite）。
        // 法典"支持作者"页每事件都会取一遍，等于每帧泄漏若干纹理。
        private static readonly Dictionary<string, Sprite> _uiIconCache = new Dictionary<string, Sprite>();
        private static readonly HashSet<string> _uiIconMiss = new HashSet<string>();

        /// <summary>通用 UI 图标加载（v0.26.90：超能树入口按钮等 UI 图标的统一入口）。
        /// 传相对 GameResources 的路径，如 "ui/iconGeneGraph"；加载策略同基因图标（Resources → 文件路径），失败返回 null</summary>
        public static Sprite GetUiIcon(string pRel)
        {
            if (string.IsNullOrEmpty(pRel)) return null;
            Sprite cached;
            if (_uiIconCache.TryGetValue(pRel, out cached)) return cached;
            if (_uiIconMiss.Contains(pRel)) return null;   // 失败也缓存，避免每帧重复 File.Exists/LoadSprite
            Sprite sp = LoadUiIcon(pRel);
            if (sp != null) _uiIconCache[pRel] = sp;
            else _uiIconMiss.Add(pRel);
            return sp;
        }

        private static Sprite LoadUiIcon(string pRel)
        {
            try
            {
                var sp = Resources.Load<Sprite>(pRel);
                if (sp != null) return sp;
            }
            catch { }
            try
            {
                string root = FindModRoot();
                if (string.IsNullOrEmpty(root)) return null;
                string file = Path.Combine(root, "GameResources", pRel.Replace('/', Path.DirectorySeparatorChar) + ".png");
                if (!File.Exists(file)) return null;
                return NCMS.Utils.Sprites.LoadSprite(file);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] UI图标加载失败 " + pRel + ": " + e.Message);
                return null;
            }
        }

        private static Sprite Load(string pGeneId)
        {
            string rel = RelDir + "/" + pGeneId;

            // ① Resources（NML 资源补丁挂载的情况）
            try
            {
                var sp = Resources.Load<Sprite>(rel);
                if (sp != null) return sp;
            }
            catch { }

            // ② 文件路径
            try
            {
                string root = FindModRoot();
                if (string.IsNullOrEmpty(root)) return null;
                string file = Path.Combine(root, "GameResources", RelDir.Replace('/', Path.DirectorySeparatorChar), pGeneId + ".png");
                if (!File.Exists(file)) return null;
                return NCMS.Utils.Sprites.LoadSprite(file);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] 基因图标加载失败 " + pGeneId + ": " + e.Message);
                return null;
            }
        }

        /// <summary>v0.26.122：对外暴露模组根目录（维度空间模板目录要用）</summary>
        public static string GetModRoot() => FindModRoot();

        /// <summary>在 mods 目录里按 mod.json 的 GUID 找本模组根目录（只扫一次）</summary>
        private static string FindModRoot()
        {
            if (_rootSearched) return _modRoot;
            _rootSearched = true;
            try
            {
                foreach (var dir in CandidateModDirs())
                {
                    if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) continue;
                    foreach (var sub in Directory.GetDirectories(dir))
                    {
                        try
                        {
                            string manifest = Path.Combine(sub, "mod.json");
                            if (!File.Exists(manifest)) continue;
                            string text = File.ReadAllText(manifest);
                            if (text.IndexOf("\"" + ModGuid + "\"", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                _modRoot = sub;
                                Code.Core.DSDebug.Verbose("[GeneCultivation] 基因图标根目录: " + sub);
                                return _modRoot;
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
            Code.Core.DSDebug.Verbose("[GeneCultivation] 基因图标根目录未找到（退回符号显示）");
            return _modRoot;
        }

        private static List<string> CandidateModDirs()
        {
            var list = new List<string>();
            try { list.Add(NeoModLoader.constants.Paths.NativeModsPath); } catch { }
            try { list.Add(NeoModLoader.constants.Paths.NMLModPath); } catch { }
            try
            {
                string data = Application.dataPath;                 // .../worldbox_Data
                if (!string.IsNullOrEmpty(data))
                    list.Add(Path.Combine(Path.GetDirectoryName(data), "mods"));
            }
            catch { }
            try { list.Add(Path.Combine(Application.persistentDataPath, "mods")); } catch { }
            return list;
        }
    }
}
