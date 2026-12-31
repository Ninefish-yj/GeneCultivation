using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 技能栏布局桥：纯算法在 <see cref="TechniqueUiLayout"/>（无 UnityEngine，可单测）；
    /// 本类负责取 Screen 尺寸 / <see cref="Screen.safeArea"/> / 当前原版单位面板真实矩形（原版面板未开时走底部居中 Docked，
    /// 不再用 460×430 估算常量假造面板），并把字体倍率得到的左上角按钮、状态条预留一并传给纯算法。
    /// </summary>
    internal static class TechniqueBarLayout
    {
        internal const int Slots = TechniqueUiLayout.BarSlots;
        internal const float Slot = TechniqueUiLayout.BarSlot;
        internal const float Gap = TechniqueUiLayout.BarGap;
        internal const float Pad = TechniqueUiLayout.BarPad;

        /// <summary>
        /// 槽位/栏布局缩放：只跟屏幕高度走（1080p = 1.0），上限 1.9 与纯布局 MaxScale 对齐；
        /// 1080p 以下不再硬 clamp 0.8（768p = 0.711、720p = 0.667），低于 0.6 时按 0.6 起算再由停靠算法按可用宽度收缩。
        /// DPI/字体倍率不直接乘进槽位尺寸，而是体现在字体渲染（UiFontScale）与由此推导的按钮/状态条预留高度里。
        /// </summary>
        internal static float Scale
        {
            get { return TechniqueUiLayout.PreferredScale(Screen.height); }
        }

        internal static float BaseWidth { get { return TechniqueUiLayout.BarWidth(1f); } }
        internal static float BaseHeight { get { return TechniqueUiLayout.BarHeight(1f); } }

        internal static float Width(float pScale) { return TechniqueUiLayout.BarWidth(pScale); }
        internal static float Height(float pScale) { return TechniqueUiLayout.BarHeight(pScale); }

        /// <summary>当前屏幕安全区（GUI 坐标：左上原点）。</summary>
        internal static UiBox SafeArea
        {
            get
            {
                Rect sa = Screen.safeArea;
                return TechniqueUiLayout.ScreenSafeArea(Screen.width, Screen.height, sa.x, sa.y, sa.width, sa.height);
            }
        }

        internal static float FontScale
        {
            get { return Mathf.Clamp(Code.Core.GeneCultivationConfig.UiFontScale, 1f, Code.Core.GeneCultivationConfig.MaxFontScale); }
        }

        /// <summary>左上角演武/决斗按钮组占位（仅启用演武开关时）。</summary>
        internal static UiBox CornerHud(float pPreferredScale)
        {
            if (!Code.Core.GeneCultivationConfig.EnableTechniqueDemo) return default(UiBox);
            return TechniqueUiLayout.CornerHudReserve(SafeArea, pPreferredScale, FontScale);
        }

        /// <summary>当前屏幕 + 原版面板真实矩形/未开面板 + 安全区 + 左上角按钮/状态条预留 → 停靠结果（纯算法）。</summary>
        internal static TechniqueBarPlacement Resolve(float pPreferredScale)
        {
            float sw = Screen.width;
            float sh = Screen.height;
            UiBox safe = SafeArea;
            float fs = FontScale;
            UiBox hud = CornerHud(pPreferredScale);
            UiBox panel;
            if (UnitWindowIntegration.TryGetActivePanelRect(out panel))
                return TechniqueUiLayout.PlaceBar(sw, sh, panel, pPreferredScale, safe, hud, fs);
            return TechniqueUiLayout.PlaceDocked(sw, sh, pPreferredScale, safe, hud, fs);
        }

        internal static TechniqueBarPlacement Current { get { return Resolve(Scale); } }

        // 兼容旧调用点（仅供状态条等未迁移代码；新代码应直接用 Current/Resolve）。
        internal static float X0(float pScale) { return Resolve(pScale).Bar.X; }
        internal static float Y0(float pScale) { return Resolve(pScale).Bar.Y; }
    }
}
