using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 技能栏布局桥：纯算法在 <see cref="TechniqueUiLayout"/>（无 UnityEngine，可单测）；
    /// 本类负责取 Screen 尺寸与当前原版单位面板矩形（真实 UnitWindow 矩形优先，拿不到用 460×430@1080p 贴底估算），
    /// 再把停靠结果换算成 UnityEngine.Rect 给 TechniqueBar / CultivationStatusBar / InputBlocker 用。
    /// </summary>
    internal static class TechniqueBarLayout
    {
        internal const int Slots = TechniqueUiLayout.BarSlots;
        internal const float Slot = TechniqueUiLayout.BarSlot;
        internal const float Gap = TechniqueUiLayout.BarGap;
        internal const float Pad = TechniqueUiLayout.BarPad;
        internal const float Bottom = TechniqueUiLayout.FallbackPanelBottom;

        internal static float Scale
        {
            get { return Mathf.Clamp(Screen.height / 1080f, 0.8f, 1.9f); }
        }

        internal static float BaseWidth { get { return TechniqueUiLayout.BarWidth(1f); } }
        internal static float BaseHeight { get { return TechniqueUiLayout.BarHeight(1f); } }

        internal static float Width(float pScale) { return TechniqueUiLayout.BarWidth(pScale); }
        internal static float Height(float pScale) { return TechniqueUiLayout.BarHeight(pScale); }

        /// <summary>当前屏幕 + 当前原版单位面板矩形 → 技能栏/库按钮停靠结果（纯算法）。</summary>
        internal static TechniqueBarPlacement Resolve(float pPreferredScale)
        {
            float sw = Screen.width;
            float sh = Screen.height;
            UiBox panel;
            if (!UnitWindowIntegration.TryGetActivePanelRect(out panel))
                panel = TechniqueUiLayout.FallbackPanel(sw, sh, pPreferredScale);
            return TechniqueUiLayout.PlaceBar(sw, sh, panel, pPreferredScale);
        }

        internal static TechniqueBarPlacement Current { get { return Resolve(Scale); } }

        // 兼容旧调用点（仅供状态条等未迁移代码；新代码应直接用 Current/Resolve）。
        internal static float X0(float pScale) { return Resolve(pScale).Bar.X; }
        internal static float Y0(float pScale) { return Resolve(pScale).Bar.Y; }
    }
}
