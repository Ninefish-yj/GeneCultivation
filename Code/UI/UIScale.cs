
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
    }
}
