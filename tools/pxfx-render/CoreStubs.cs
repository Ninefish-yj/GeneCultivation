using System;
using System.IO;

namespace Code.Core
{
    /// <summary>
    /// pxfx-render 离屏渲染桩：无 Unity 运行时，ModPaths 只按程序目录/当前目录逐级向上找
    /// GameResources/fx/ytbook（实机版见 Code/Core/ModPaths.cs，依赖 UnityEngine/NeoModLoader，不参与离线编译）。
    /// </summary>
    internal static class ModPaths
    {
        private static string _dir;

        public static void Reset() { _dir = null; }

        public static string ResolveDir(params string[] pRelParts)
        {
            if (_dir != null) return _dir;
            string rel = string.Join(Path.DirectorySeparatorChar.ToString(), pRelParts);
            _dir = "";
            string[] anchors = { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };
            for (int a = 0; a < anchors.Length; a++)
            {
                string d = anchors[a];
                for (int up = 0; up < 10 && !string.IsNullOrEmpty(d); up++)
                {
                    string cand = Path.Combine(d, rel);
                    if (Directory.Exists(cand)) { _dir = cand; return _dir; }
                    d = Path.GetDirectoryName(d);
                }
            }
            return _dir;
        }

        public static string Diagnose() { return "pxfx-render stub dir=" + (_dir ?? ""); }
    }

    /// <summary>pxfx-render 离屏渲染桩：详细日志空实现（缺失/解码失败警告打到 stderr，方便离线排查）。</summary>
    internal static class DSDebug
    {
        public static void Verbose(string message) { }
        public static void Warning(string message) { Console.Error.WriteLine(message); }
        public static void Error(string message) { Console.Error.WriteLine(message); }
    }
}