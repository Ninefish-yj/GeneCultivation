using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 技巧栏的常驻宿主：把 <see cref="TechniqueBar"/> 挂到一个跨场景不销毁的空物体上。
    /// 之前技能栏是「有代码没接线」——类写好了但没人 AddComponent，实机永远看不到。
    /// 这里只负责挂载与开关回收，栏位内容与按键全由 TechniqueBar 自己管。
    /// </summary>
    public static class TechniqueBarHost
    {
        private const string HostName = "[GeneCultivation] TechniqueBar";

        private static TechniqueBar _bar;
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

        /// <summary>要不要挂这个宿主：技巧栏或演武按钮任一开着都得挂着（两个开关互相独立）。</summary>
        private static bool Wanted()
        {
            return Code.Core.GeneCultivationConfig.EnableTechniqueBar
                || Code.Core.GeneCultivationConfig.EnableTechniqueDemo;
        }

        private static void Mount()
        {
            if (_bar != null) return;
            try
            {
                var go = new GameObject(HostName);
                Object.DontDestroyOnLoad(go);
                _bar = go.AddComponent<TechniqueBar>();
                _tried = true;
            }
            catch (System.Exception ex)
            {
                _tried = true;
                Code.Core.DSDebug.Verbose("[TechBar] 挂载失败: " + ex.Message);
            }
        }

        private static void Dismount()
        {
            if (_bar == null) return;
            try
            {
                Object.Destroy(_bar.gameObject);
            }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[TechBar] 卸载失败: " + ex.Message); }
            _bar = null;
        }

        /// <summary>调试用：当前是否真的挂上了。</summary>
        public static bool IsMounted { get { return _bar != null; } }

        /// <summary>调试用：是否尝试过挂载（区分「没跑」与「跑失败」）。</summary>
        public static bool HasTried { get { return _tried; } }
    }
}