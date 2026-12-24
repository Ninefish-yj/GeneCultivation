using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 色相旋转 + 透明度：只动 RGB 的色相与整体 A，不碰亮度结构（保留上游调色板的明暗阶）。
    /// 离线预览与实机共用同一实现（原来散落在 PxStage.cs，预览未模拟）。
    /// </summary>
    internal static class PxTint
    {
        internal static void Apply(byte[] pRgba, float pHueDeg, float pAlpha)
        {
            if (pRgba == null) return;
            bool rotate = pHueDeg != 0f;
            float hShift = pHueDeg / 360f;
            for (int i = 0; i < pRgba.Length; i += 4)
            {
                byte a = pRgba[i + 3];
                if (a == 0 && pRgba[i] == 0 && pRgba[i + 1] == 0 && pRgba[i + 2] == 0) continue;
                if (rotate)
                {
                    float r = pRgba[i] / 255f, g = pRgba[i + 1] / 255f, b = pRgba[i + 2] / 255f;
                    float h, s, v;
                    RgbToHsv(r, g, b, out h, out s, out v);
                    h += hShift;
                    h -= (float)Math.Floor(h);
                    HsvToRgb(h, s, v, out r, out g, out b);
                    pRgba[i] = ToByte(r);
                    pRgba[i + 1] = ToByte(g);
                    pRgba[i + 2] = ToByte(b);
                }
                if (pAlpha < 1f) pRgba[i + 3] = ToByte(a * pAlpha / 255f);
            }
        }

        /// <summary>
        /// 两层管线：底色层用直通 RGBA（正常混合），加色层用 RGB + A=255（Additive 混合）。
        /// 色相同时旋转两层；整体透明度对底色乘 A、对加色乘 RGB（加色层 A 只表示有无光）。
        /// </summary>
        internal static void ApplyLayers(byte[] pBase, byte[] pLight, float pHueDeg, float pAlpha)
        {
            Apply(pBase, pHueDeg, pAlpha);
            if (pLight == null) return;
            bool rotate = pHueDeg != 0f;
            bool fade = pAlpha < 1f;
            float hShift = pHueDeg / 360f;
            for (int i = 0; i < pLight.Length; i += 4)
            {
                byte la = pLight[i + 3];
                if (la == 0 || (pLight[i] == 0 && pLight[i + 1] == 0 && pLight[i + 2] == 0))
                {
                    pLight[i + 3] = 0;
                    continue;
                }
                float r = pLight[i] / 255f, g = pLight[i + 1] / 255f, b = pLight[i + 2] / 255f;
                if (rotate)
                {
                    float h, s, v;
                    RgbToHsv(r, g, b, out h, out s, out v);
                    h += hShift;
                    h -= (float)Math.Floor(h);
                    HsvToRgb(h, s, v, out r, out g, out b);
                }
                if (fade)
                {
                    r *= pAlpha;
                    g *= pAlpha;
                    b *= pAlpha;
                }
                pLight[i] = ToByte(r);
                pLight[i + 1] = ToByte(g);
                pLight[i + 2] = ToByte(b);
                pLight[i + 3] = (pLight[i] | pLight[i + 1] | pLight[i + 2]) != 0 ? (byte)255 : (byte)0;
            }
        }

        private static byte ToByte(float p01)
        {
            float v = p01 < 0f ? 0f : (p01 > 1f ? 1f : p01);
            int n = (int)Math.Round(v * 255f);
            if (n < 0) n = 0;
            if (n > 255) n = 255;
            return (byte)n;
        }

        private static void RgbToHsv(float r, float g, float b, out float h, out float s, out float v)
        {
            float max = r > g ? (r > b ? r : b) : (g > b ? g : b);
            float min = r < g ? (r < b ? r : b) : (g < b ? g : b);
            v = max;
            float d = max - min;
            s = max <= 0f ? 0f : d / max;
            if (d <= 0f) { h = 0f; return; }
            if (max == r) h = ((g - b) / d) % 6f;
            else if (max == g) h = (b - r) / d + 2f;
            else h = (r - g) / d + 4f;
            h /= 6f;
            if (h < 0f) h += 1f;
        }

        private static void HsvToRgb(float h, float s, float v, out float r, out float g, out float b)
        {
            if (s <= 0f) { r = g = b = v; return; }
            float hh = (h - (float)Math.Floor(h)) * 6f;
            int i = (int)Math.Floor(hh);
            float f = hh - i;
            float p = v * (1f - s);
            float q = v * (1f - s * f);
            float t = v * (1f - s * (1f - f));
            switch (i % 6)
            {
                case 0: r = v; g = t; b = p; break;
                case 1: r = q; g = v; b = p; break;
                case 2: r = p; g = v; b = t; break;
                case 3: r = p; g = q; b = v; break;
                case 4: r = t; g = p; b = v; break;
                default: r = v; g = p; b = q; break;
            }
        }
    }
}