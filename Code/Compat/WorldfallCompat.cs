
namespace Code.Compat
{
    public static class WorldfallCompat
    {
        private static int _present = -1;

        public static bool Present
        {
            get
            {
                if (_present >= 0) return _present == 1;
                bool ok = false;
                try
                {
                    var asms = System.AppDomain.CurrentDomain.GetAssemblies();
                    if (asms != null)
                    {
                        for (int i = 0; i < asms.Length; i++)
                        {
                            var a = asms[i];
                            if (a == null) continue;
                            string n = a.GetName().Name;
                            if (n != null && n.IndexOf("Worldfall", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                ok = true;
                                break;
                            }
                        }
                    }
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("WorldfallCompat", __safeEx); ok = false; }
                _present = ok ? 1 : 0;
                if (ok) Code.Core.DSDebug.Verbose("[兼容] 检测到 Worldfall（3D），已启用表现降级");
                return ok;
            }
        }

        public static bool SkipScreenFx
        {
            get { return Present; }
        }
    }
}