// ============================================================
// 文件: UIScale.cs
// 职责: UI 度量层——把「设计像素」按模组字体倍率换算成实际像素
//
// 背景（v0.59.17）：
//   模组设置里的「界面字体倍率」只放大 GUIStyle.fontSize，但各窗口的行高、列宽、
//   间距仍是按 1.0× 写死的设计像素，于是倍率一调大，文字就顶出 rect 被上下左右截断。
//   本类提供两类换算，供窗口布局使用：
//     Lh(baseFont)        单行文字实际占高（含行距）
//     RowH(baseFont, pad) 一行内容的安全高度 = 文字高 + 上下内边距
//     Px(designPx)        设计像素 → 实际像素（宽度/间距/图标尺寸用）
//   约定：新增/修改布局时，凡写死的高度与宽度都过一遍这里，不要再直接用魔法数字。
// ============================================================

using UnityEngine;

namespace Code.UI
{
    public static class UIScale
    {
        /// <summary>当前字体倍率（1~5，与 GeneCultivationConfig.UiFontScale 同源）。</summary>
        public static float Factor
        {
            get
            {
                if (DSGUIStylePool.SuppressFontScale) return 1f;   // 整窗用 GUI.matrix 缩放时不二次放大
                return Mathf.Clamp(Code.Core.GeneCultivationConfig.UiFontScale, 1f, Code.Core.GeneCultivationConfig.MaxFontScale);
            }
        }

        /// <summary>单行文字占高（已含字体倍率）。</summary>
        public static float Lh(int baseFont)
        {
            return DSGUIStylePool.LineH(baseFont);
        }

        /// <summary>一行内容的安全高度：文字实测高 + 上下内边距（内边距同样按倍率放大）。</summary>
        public static float RowH(int baseFont, float pad = 8f)
        {
            return Lh(baseFont) + Px(pad);
        }

        /// <summary>设计像素 → 实际像素。宽度、间距、图标、圆角等非文字尺寸用。</summary>
        public static float Px(float designPx)
        {
            return designPx * Factor;
        }

        /// <summary>取较大者：保证不小于设计高度，也不小于文字所需高度。</summary>
        public static float AtLeast(float designPx, int baseFont, float pad = 8f)
        {
            return Mathf.Max(Px(designPx), RowH(baseFont, pad));
        }
    }
}
