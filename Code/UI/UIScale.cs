
using UnityEngine;

namespace Code.UI
{
    public static class UIScale
    {
        public static float Factor
        {
            get
            {
                if (DSGUIStylePool.SuppressFontScale) return 1f;
                return Mathf.Clamp(Code.Core.GeneCultivationConfig.UiFontScale, 1f, Code.Core.GeneCultivationConfig.MaxFontScale);
            }
        }

        public static float Lh(int baseFont)
        {
            return DSGUIStylePool.LineH(baseFont);
        }

        public static float RowH(int baseFont, float pad = 8f)
        {
            return Lh(baseFont) + Px(pad);
        }

        public static float Px(float designPx)
        {
            return designPx * Factor;
        }

        public static float AtLeast(float designPx, int baseFont, float pad = 8f)
        {
            return Mathf.Max(Px(designPx), RowH(baseFont, pad));
        }

        /// <summary>
        /// 行高兜底：容器高度取「设计下限」与「该基准字号在当前倍率下的行高」的较大者。
        /// 与 <see cref="Px"/> 的区别——设计下限是屏幕像素（不随字号倍率走），只在字放大到装不下时才被顶开，
        /// 所以 1.0 档视觉不变、高倍率不会裁字。专供"设计稿给了固定行高"的按钮/标签。
        /// </summary>
        public static float FitRow(int baseFont, float designMin, float pad = 8f)
        {
            return UiFontAutoScale.FitRow(designMin, baseFont, Factor, pad);
        }

        /// <summary>
        /// 文本列宽兜底：取「设计下限」与「该样式实测文字宽 + 内边距」的较大者。
        /// 中文标签在高倍率下比英文宽得多，固定像素宽会把字横向切掉；动态文字列必须走这里。
        /// </summary>
        public static float FitTextW(GUIStyle style, string text, float designMin, float pad = 12f)
        {
            if (style == null || string.IsNullOrEmpty(text)) return designMin;
            return Mathf.Max(designMin, style.CalcSize(new GUIContent(text)).x + Px(pad));
        }
    }
}
