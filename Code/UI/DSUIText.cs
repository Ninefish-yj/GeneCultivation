// ============================================================
// 文件: DSUIText.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: v0.26.37 —— 绝对坐标文字的自适应工具
//
// 背景：IMGUI 里 `GUI.Label(new Rect(x,y,w,h), text, style)` 的高度是写死的，
//       界面字体倍率调大后文字换行会被裁掉。这里统一提供"先量后画"：
//         Height(text, style, width) → 该宽度下换行后的实际高度
//         Draw(rect, text, style)    → 按实测高度绘制，返回真实占用高度
//       调用方可以用返回值把后续内容往下推（绝对坐标也能"自动空出位置"）。
// 注意：必须传 wrap=true 的样式（DSGUIStylePool.Label 默认已开启换行）。
// ============================================================

using UnityEngine;

namespace Code.UI
{
    /// <summary>绝对坐标文字的自适应绘制（先量高度再画，返回真实占用高度）</summary>
    public static class DSUIText
    {
        /// <summary>文字在指定宽度下换行后的高度（wrap 强制开启，不改调用方样式语义）</summary>
        public static float Height(string text, GUIStyle style, float width)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            if (style == null) style = GUI.skin != null ? GUI.skin.label : null;
            if (style == null) return 0f;

            bool oldWrap = style.wordWrap;
            style.wordWrap = true;
            float h = style.CalcHeight(new GUIContent(text), Mathf.Max(1f, width));
            style.wordWrap = oldWrap;
            return Mathf.Max(1f, h);
        }

        /// <summary>按实测高度绘制（不足 rect.height 时保留 rect.height），返回真实高度</summary>
        public static float Draw(Rect rect, string text, GUIStyle style)
        {
            float measured = Height(text, style, rect.width);
            float drawHeight = Mathf.Max(rect.height, measured);
            GUI.Label(new Rect(rect.x, rect.y, rect.width, drawHeight), text, style);
            return drawHeight;
        }
    }
}
