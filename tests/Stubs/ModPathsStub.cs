#if UNIT_TESTS
using System;
using System.IO;

namespace Code.Core
{
    /// <summary>测试专用 ModPaths 桩：从测试程序目录逐级向上定位仓库根（含 GameResources 与 Code），供帧书测试读真实 .pxb。</summary>
    public static class ModPaths
    {
        public static string Root()
        {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 10 && !string.IsNullOrEmpty(dir); i++)
            {
                if (Directory.Exists(Path.Combine(dir, "GameResources")) && Directory.Exists(Path.Combine(dir, "Code")))
                    return dir;
                dir = Path.GetDirectoryName(dir);
            }
            return "";
        }

        public static void Reset() { }

        public static string ResolveDir(params string[] pRelParts)
        {
            string root = Root();
            if (string.IsNullOrEmpty(root)) return "";
            string path = root;
            for (int i = 0; i < pRelParts.Length; i++) path = Path.Combine(path, pRelParts[i]);
            return Directory.Exists(path) ? path : "";
        }

        public static string Diagnose() { return "test-stub modRoot=" + Root(); }
    }
}
#endif