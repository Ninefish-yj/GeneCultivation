using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 终极技独立槽位常驻宿主：把 <see cref="UltimateBar"/> 挂到跨场景不销毁的空物体上。
    /// 与技巧栏同一 HUD 总开关（<see cref="Code.Core.GeneCultivationConfig.EnableTechniqueBar"/>）；
    /// 本类只负责挂载与回收，槽位内容 / 按键 / 施放全部由 <see cref="UltimateBar"/> 自己管。
    /// </summary>
    public static class UltimateBarHost
    {
        private const string HostName = "[GeneCultivation] UltimateBar";

        private static UltimateBar _bar;
        private static bool _tried;

        /// <summary>帧驱动调用：开关打开就确保挂着，关掉就摘。</summary>
        public static void Ensure()
        {
            if (Wanted())
            {
                if (_bar != null) return;
                Mount();
                return;
            }
            if (_bar != null) Dismount();
        }

        /// <summary>开关回调直接调用：立刻生效，不等下一帧。</summary>
        internal static void Apply()
        {
            if (Wanted()) Mount();
            else Dismount();
        }

        private static bool Wanted()
        {
            return Code.Core.GeneCultivationConfig.EnableTechniqueBar;
        }

        private static void Mount()
        {
            if (_bar != null) return;
            try
            {
                var go = new GameObject(HostName);
                Object.DontDestroyOnLoad(go);
                _bar = go.AddComponent<UltimateBar>();
                _tried = true;
            }
            catch (System.Exception ex)
            {
                _tried = true;
                Code.Core.Safe.Report("UltimateBarHost", ex);
            }
        }

        private static void Dismount()
        {
            if (_bar == null) return;
            try
            {
                Object.Destroy(_bar.gameObject);
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("UltimateBarHost", ex); }
            _bar = null;
        }

        /// <summary>调试用：当前是否真的挂上了。</summary>
        public static bool IsMounted { get { return _bar != null; } }

        /// <summary>调试用：是否尝试过挂载（区分「没跑」与「跑失败」）。</summary>
        public static bool HasTried { get { return _tried; } }
    }
}
