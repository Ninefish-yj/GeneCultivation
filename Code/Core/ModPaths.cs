using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Code.Core
{
    /// <summary>
    /// 模组资源根目录解析（纯 System.IO + 引擎公开路径，安卓/PC 通用）。
    /// 为什么需要它：手机版模组的程序集位置（Assembly.Location）不可靠、当前目录也不是模组目录，
    /// 早先帧书/图集只从程序目录逐级向上找 GameResources，实机上一律找不到。
    /// 这里把「模组根」集中解析并缓存：
    ///   ① 先用 NML / NCMS 公开的模组目录常量；
    ///   ② 再扫 persistentDataPath、dataPath 及其父目录下的 Mods / mods（安卓与 PC 大小写都可能出现）；
    ///   ③ 最后从程序目录、当前目录逐级向上找带 Mods / mods 的目录；
    /// 每个候选目录下逐个模组子目录确认（优先读到 mod.json 里 GUID 匹配的，其次看有没有 GameResources）。
    /// 找不到时只做有节流的重扫，不吞异常、不锁死空结果。
    /// </summary>
    public static class ModPaths
    {
        public const string ModGuid = "GeneCultivation";

        private const string ResourcesDir = "GameResources";
        private const int FailRetryMs = 2000;

        private static string _root;
        private static bool _rootSearched;
        private static int _rootFailTick;
        private static readonly Dictionary<string, string> _dirCache = new Dictionary<string, string>(StringComparer.Ordinal);
        private static string _diag = "";

        /// <summary>最近一次解析的诊断串（找不到资源时打进日志，方便实机排查）。</summary>
        public static string Diagnose()
        {
            if (!_rootSearched) Root();
            return _diag;
        }

        public static string Root()
        {
            if (_rootSearched) return _root;
            if (_rootFailTick != 0 && unchecked((uint)(Environment.TickCount - _rootFailTick)) < FailRetryMs) return _root;
            _rootSearched = true;
            _diag = "";

            foreach (string modsDir in CandidateModDirs())
            {
                if (string.IsNullOrEmpty(modsDir) || !Directory.Exists(modsDir)) continue;
                string[] subs = Directory.GetDirectories(modsDir);
                // 两遍：先认 GUID 匹配的，再认带 GameResources 的（mod.json 读不到时不至于全灭）。
                for (int pass = 0; pass < 2; pass++)
                {
                    for (int i = 0; i < subs.Length; i++)
                    {
                        string sub = subs[i];
                        if (!(pass == 0 ? GuidMatches(sub) : HasResources(sub))) continue;
                        _root = sub;
                        _diag = "modRoot=" + sub;
                        return _root;
                    }
                }
            }
            _diag = "modRoot=NOT_FOUND dirs=" + string.Join("|", CandidateModDirs().ToArray());
            // 没找到不永久锁死：节流后允许重扫。
            _rootSearched = false;
            _rootFailTick = Environment.TickCount;
            return _root;
        }

        /// <summary>
        /// 解析模组内的相对目录（如 GameResources/fx/ytbook）。先按模组根拼，再对每个候选模组目录下的
        /// 每个模组子目录探一遍，最后才在程序目录/当前目录逐级向上找。找不到返回空串（不缓存空结果）。
        /// </summary>
        public static string ResolveDir(params string[] pRelParts)
        {
            string key = string.Join("/", pRelParts);
            string cached;
            if (_dirCache.TryGetValue(key, out cached)) return cached;

            string found = "";
            string root = Root();
            if (!string.IsNullOrEmpty(root))
            {
                string cand = Combine(root, pRelParts);
                if (Directory.Exists(cand)) found = cand;
            }

            if (string.IsNullOrEmpty(found))
            {
                foreach (string modsDir in CandidateModDirs())
                {
                    if (string.IsNullOrEmpty(modsDir) || !Directory.Exists(modsDir)) continue;
                    string[] subs = Directory.GetDirectories(modsDir);
                    for (int i = 0; i < subs.Length && string.IsNullOrEmpty(found); i++)
                    {
                        string cand = Combine(subs[i], pRelParts);
                        if (Directory.Exists(cand)) found = cand;
                    }
                    if (!string.IsNullOrEmpty(found)) break;
                }
            }

            if (string.IsNullOrEmpty(found))
            {
                // 开发机/PC 上模组可能就挂在程序目录或当前目录的上层某处。
                foreach (string anchor in AnchorDirs())
                {
                    string d = anchor;
                    for (int up = 0; up < 10 && !string.IsNullOrEmpty(d); up++)
                    {
                        string cand = Combine(d, pRelParts);
                        if (Directory.Exists(cand)) { found = cand; break; }
                        DirectoryInfo par = Directory.GetParent(d);
                        if (par == null) break;
                        d = par.FullName;
                    }
                    if (!string.IsNullOrEmpty(found)) break;
                }
            }

            if (!string.IsNullOrEmpty(found)) _dirCache[key] = found;
            return found;
        }

        /// <summary>清缓存（热重载/换世界用）。</summary>
        public static void Reset()
        {
            _root = null;
            _rootSearched = false;
            _rootFailTick = 0;
            _dirCache.Clear();
            _diag = "";
        }

        private static string Combine(string pRoot, string[] pRelParts)
        {
            string path = pRoot;
            for (int i = 0; i < pRelParts.Length; i++)
                path = Path.Combine(path, pRelParts[i]);
            return path;
        }

        private static bool GuidMatches(string pDir)
        {
            string manifest = Path.Combine(pDir, "mod.json");
            if (!File.Exists(manifest)) return false;
            string text = File.ReadAllText(manifest);
            return text.IndexOf("\"" + ModGuid + "\"", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool HasResources(string pDir)
        {
            return Directory.Exists(Path.Combine(pDir, ResourcesDir));
        }

        private static List<string> CandidateModDirs()
        {
            var list = new List<string>();
            list.Add(NeoModLoader.constants.Paths.NativeModsPath);
            list.Add(NeoModLoader.constants.Paths.NMLModPath);

            AddModsVariants(list, Application.persistentDataPath);
            AddModsVariants(list, DataRoot());
            AddModsVariants(list, AppContext.BaseDirectory);
            AddModsVariants(list, Directory.GetCurrentDirectory());

            // 程序目录/当前目录逐级向上再找一层 Mods（PC 版把模组装在游戏根目录下时命中）
            foreach (string anchor in AnchorDirs())
            {
                string d = anchor;
                for (int up = 0; up < 6 && !string.IsNullOrEmpty(d); up++)
                {
                    AddModsVariants(list, d);
                    DirectoryInfo par = Directory.GetParent(d);
                    if (par == null) break;
                    d = par.FullName;
                }
            }
            return list;
        }

        private static string DataRoot()
        {
            string data = Application.dataPath;
            if (string.IsNullOrEmpty(data)) return "";
            DirectoryInfo par = Directory.GetParent(data);
            return par != null ? par.FullName : data;
        }

        private static void AddModsVariants(List<string> pList, string pBase)
        {
            if (string.IsNullOrEmpty(pBase)) return;
            pList.Add(Path.Combine(pBase, "Mods"));
            pList.Add(Path.Combine(pBase, "mods"));
            pList.Add(Path.Combine(pBase, "Mods", "mods"));
        }

        private static List<string> AnchorDirs()
        {
            var list = new List<string>(2);
            if (!string.IsNullOrEmpty(AppContext.BaseDirectory)) list.Add(AppContext.BaseDirectory);
            list.Add(Directory.GetCurrentDirectory());
            return list;
        }
    }
}