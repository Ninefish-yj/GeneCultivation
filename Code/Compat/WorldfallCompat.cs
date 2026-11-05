// ============================================================
// 兼容层 · Worldfall（s3cond2.worldfall，3D 第一人称附身模组）
// v0.29.0
// 事实：它是**闭源 DLL**（Assemblies/Worldfall.dll），没有公开的模组 API，
//       自带 3D 相机/附身/自己的法术系统（Teleport / Call Lightning / Summon Tornado…）。
// 因此无法"把我们的 2D 精灵粒子渲染进它的 3D 世界"。
// 能做的、也是本文件做的：
//   1. 自动检测它是否安装（不硬依赖）
//   2. 3D 模式下屏蔽我们的**屏幕层（Cine）**特效（白闪/全屏裂纹在 3D 里会糊住画面）
//   3. 保留"世界状态类"表现：地形改变、原版天灾（闪电）、单位数值/状态
//      —— 这些在 3D 里依然可见，因为 Worldfall 自己也在用原版特效与地形
// ============================================================

namespace Code.Compat
{
    public static class WorldfallCompat
    {
        private static int _present = -1;

        /// <summary>Worldfall 是否已加载（按程序集名判断）</summary>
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
                catch (System.Exception) { ok = false; }
                _present = ok ? 1 : 0;
                if (ok) Code.Core.DSDebug.Verbose("[兼容] 检测到 Worldfall（3D），已启用表现降级");
                return ok;
            }
        }

        /// <summary>3D 模式下是否应跳过屏幕层特效</summary>
        public static bool SkipScreenFx
        {
            get { return Present; }
        }
    }
}