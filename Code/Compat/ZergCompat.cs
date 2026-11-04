// ============================================================
// 兼容层 · 虫族[重构]（Zerg，作者 456Kingo8）
// v0.28.44：让虫族单位能参与修炼体系（不硬依赖、不修改对方资源）
// ============================================================

namespace Code.Compat
{
    public static class ZergCompat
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
                    ok = AssetManager.actor_library.get("zerg_armored_unit") != null
                      || AssetManager.actor_library.get("zerg_ultar_unit") != null;
                }
                catch (System.Exception) { ok = false; }
                _present = ok ? 1 : 0;
                return ok;
            }
        }

        public static bool IsZerg(Actor pActor)
        {
            try
            {
                if (pActor == null || pActor.asset == null || pActor.asset.id == null) return false;
                return pActor.asset.id.StartsWith("zerg_", System.StringComparison.Ordinal);
            }
            catch (System.Exception) { return false; }
        }

        public static bool AllowAwaken(Actor pActor)
        {
            if (!Present) return false;
            if (!IsZerg(pActor)) return false;
            return Code.Core.GeneCultivationConfig.EnableZergAwakening;
        }

        public static string DefaultElement(Actor pActor)
        {
            return IsZerg(pActor) ? "blood" : null;
        }
    }
}