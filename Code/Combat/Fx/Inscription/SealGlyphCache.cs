using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Code.Combat.Fx.Inscription
{
    /// <summary>
    /// 铭文点阵懒加载缓存（#453，路线 A 离线位图）。
    /// 小篆外环字位图与卢恩内环位图统一从 GameResources/seal/ 读取，文件名按 Unicode 码点 ASCII 化：
    /// 小篆 <c>u{X4}.png</c>（简体码点），卢恩 <c>r{X4}.png</c>。
    /// 加载双通道：先 Resources.Load，失败回退磁盘 NCMS 贴图加载（与 GeneIconCache 同范式）。
    /// 未命中缓存记录，避免重复磁盘探测；缺字（孢/憋/辘等）返回 null，由上层兜底。
    /// </summary>
    public static class SealGlyphCache
    {
        private const string SealDir = "seal";
        private const string ModGuid = "GeneCultivation";

        private static readonly Dictionary<string, Sprite> _sealCache = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Sprite> _runeCache = new Dictionary<string, Sprite>();
        private static readonly HashSet<string> _miss = new HashSet<string>();

        private static string _modRoot;
        private static bool _rootSearched;

        /// <summary>取小篆外环字位图；无位图返回 null。</summary>
        public static Sprite Seal(char pChar)
        {
            string key = "u" + CodePoint(pChar);
            return Load(key, _sealCache);
        }

        /// <summary>取卢恩内环字位图；无位图返回 null。</summary>
        public static Sprite Rune(char pChar)
        {
            string key = "r" + CodePoint(pChar);
            return Load(key, _runeCache);
        }

        private static Sprite Load(string pKey, Dictionary<string, Sprite> pCache)
        {
            Sprite cached;
            if (pCache.TryGetValue(pKey, out cached)) return cached;
            if (_miss.Contains(pKey)) return null;

            Sprite sp = LoadResource(pKey);
            if (sp == null) sp = LoadDisk(pKey);

            if (sp != null) pCache[pKey] = sp;
            else _miss.Add(pKey);
            return sp;
        }

        private static Sprite LoadResource(string pKey)
        {
            try
            {
                return Resources.Load<Sprite>(SealDir + "/" + pKey);
            }
            catch (System.Exception) { return null; }
        }

        private static Sprite LoadDisk(string pKey)
        {
            try
            {
                string root = FindModRoot();
                if (string.IsNullOrEmpty(root)) return null;
                string file = Path.Combine(root, "GameResources", SealDir, pKey + ".png");
                if (!File.Exists(file)) return null;
                return NCMS.Utils.Sprites.LoadSprite(file);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[铭文点阵] 位图加载失败 " + pKey + ": " + e.Message);
                return null;
            }
        }

        private static string CodePoint(char pChar)
        {
            return char.ConvertToUtf32(pChar.ToString(), 0).ToString("X4");
        }

        private static string FindModRoot()
        {
            if (_rootSearched) return _modRoot;
            _rootSearched = true;
            try
            {
                foreach (string dir in CandidateModDirs())
                {
                    if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) continue;
                    foreach (string sub in Directory.GetDirectories(dir))
                    {
                        try
                        {
                            string manifest = Path.Combine(sub, "mod.json");
                            if (!File.Exists(manifest)) continue;
                            string text = File.ReadAllText(manifest);
                            if (text.IndexOf("\"" + ModGuid + "\"", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                _modRoot = sub;
                                return _modRoot;
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
            return _modRoot;
        }

        private static List<string> CandidateModDirs()
        {
            var list = new List<string>();
            try { list.Add(NeoModLoader.constants.Paths.NativeModsPath); } catch { }
            try { list.Add(NeoModLoader.constants.Paths.NMLModPath); } catch { }
            try
            {
                string data = Application.dataPath;
                if (!string.IsNullOrEmpty(data)) list.Add(Path.Combine(Path.GetDirectoryName(data), "mods"));
            }
            catch { }
            try { list.Add(Path.Combine(Application.persistentDataPath, "mods")); } catch { }
            return list;
        }
    }
}
