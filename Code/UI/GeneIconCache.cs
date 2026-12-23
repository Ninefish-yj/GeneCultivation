
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Code.UI
{
    public static class GeneIconCache
    {
        private const string RelDir = "ui/gene_icons";
        private const string ModGuid = "GeneCultivation";

        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();
        private static string _modRoot;
        private static bool _rootSearched;
        // 缺图只警告一次（按 rel 去重），不刷屏。
        private static readonly HashSet<string> _warnedMiss = new HashSet<string>();

        private static void WarnMissOnce(string pKey, string pMessage)
        {
            if (!_warnedMiss.Add(pKey)) return;
            Code.Core.DSDebug.Warning(pMessage);
        }

        private static string FileInfoText(string pFile)
        {
            try { return File.Exists(pFile) ? (pFile + "，" + new FileInfo(pFile).Length + " 字节") : (pFile + "（文件不存在）"); }
            catch (System.Exception) { return pFile; }
        }

        public static Sprite Get(string pGeneId)
        {
            if (string.IsNullOrEmpty(pGeneId)) return null;
            Sprite cached;
            if (_cache.TryGetValue(pGeneId, out cached)) return cached;

            Sprite sp = Load(pGeneId);
            if (sp == null) sp = FallbackWithinFamily(pGeneId);
            if (sp == null)
                WarnMissOnce("gene:" + pGeneId, "[GeneCultivation] 基因图标缺失：" + RelDir + "/" + pGeneId + ".png（" + Diagnose() + "）");
            _cache[pGeneId] = sp;
            return sp;
        }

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

        public static string Diagnose()
        {
            string root = FindModRoot();
            return string.IsNullOrEmpty(root) ? "iconRoot=NOT_FOUND" : ("iconRoot=" + root);
        }

        private static readonly Dictionary<string, Sprite> _uiIconCache = new Dictionary<string, Sprite>();
        private static readonly HashSet<string> _uiIconMiss = new HashSet<string>();

        public static Sprite GetUiIcon(string pRel)
        {
            if (string.IsNullOrEmpty(pRel)) return null;
            Sprite cached;
            if (_uiIconCache.TryGetValue(pRel, out cached)) return cached;
            if (_uiIconMiss.Contains(pRel)) return null;
            Sprite sp = LoadUiIcon(pRel);
            if (sp != null) _uiIconCache[pRel] = sp;
            else
            {
                _uiIconMiss.Add(pRel);
                WarnMissOnce("ui:" + pRel, "[GeneCultivation] 界面/超能图标缺失：" + pRel + ".png（" + Diagnose() + "）");
            }
            return sp;
        }

        private static Sprite LoadUiIcon(string pRel)
        {
            try
            {
                var sp = Resources.Load<Sprite>(pRel);
                if (sp != null) return sp;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneIconCache", __safeEx); }
            string file = null;
            try
            {
                string root = FindModRoot();
                if (string.IsNullOrEmpty(root)) return null;
                file = Path.Combine(root, "GameResources", pRel.Replace('/', Path.DirectorySeparatorChar) + ".png");
                if (!File.Exists(file)) return null;
                return NCMS.Utils.Sprites.LoadSprite(file);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 图标解码失败：" + FileInfoText(file) + "：" + e.GetType().Name + ": " + e.Message);
                Code.Core.Safe.Report("GeneIconCache", e);
                return null;
            }
        }

        private static Sprite Load(string pGeneId)
        {
            string rel = RelDir + "/" + pGeneId;

            try
            {
                var sp = Resources.Load<Sprite>(rel);
                if (sp != null) return sp;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneIconCache", __safeEx); }

            string file = null;
            try
            {
                string root = FindModRoot();
                if (string.IsNullOrEmpty(root)) return null;
                file = Path.Combine(root, "GameResources", RelDir.Replace('/', Path.DirectorySeparatorChar), pGeneId + ".png");
                if (!File.Exists(file)) return null;
                return NCMS.Utils.Sprites.LoadSprite(file);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 基因图标解码失败：" + FileInfoText(file) + "：" + e.GetType().Name + ": " + e.Message);
                Code.Core.Safe.Report("GeneIconCache", e);
                return null;
            }
        }

        public static string GetModRoot() => FindModRoot();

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
                        catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneIconCache", __safeEx); }
                    }
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneIconCache", __safeEx); }
            Code.Core.DSDebug.Verbose("[GeneCultivation] 基因图标根目录未找到（退回符号显示）");
            return _modRoot;
        }

        private static List<string> CandidateModDirs()
        {
            var list = new List<string>();
            Code.Core.Safe.Run("GeneIconCache", () => { list.Add(NeoModLoader.constants.Paths.NativeModsPath); });
            Code.Core.Safe.Run("GeneIconCache", () => { list.Add(NeoModLoader.constants.Paths.NMLModPath); });
            try
            {
                string data = Application.dataPath;
                if (!string.IsNullOrEmpty(data))
                    list.Add(Path.Combine(Path.GetDirectoryName(data), "mods"));
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneIconCache", __safeEx); }
            Code.Core.Safe.Run("GeneIconCache", () => { list.Add(Path.Combine(Application.persistentDataPath, "mods")); });
            return list;
        }
    }
}
