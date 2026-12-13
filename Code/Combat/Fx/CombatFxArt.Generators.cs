using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static float[] _alphaBuf;
        private static byte[] _bandBuf;

        internal static Sprite BuildSprite(int w, int h, Func<int, int, float> alpha,
            float ppu = 100f, FilterMode filter = FilterMode.Bilinear, bool pCel = true)
        {
            EnsureInit();
            int n = w * h;
            if (w < 32 || h < 32)
            {
                Color32[] small = new Color32[n];
                for (int y = 0; y < h; y++)
                {
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                        small[row + x] = SmallShadePixel(x, y, w, h, Mathf.Clamp01(alpha(x, y)));
                }
                Sprite s0 = PackSprite(small, w, h, ppu, filter);
                if (_initState == 2) FlushAtlas();
                return s0;
            }
            if (_alphaBuf == null || _alphaBuf.Length < n) _alphaBuf = new float[n];
            float[] am = _alphaBuf;
            int solid = 0;
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    float v = Mathf.Clamp01(alpha(x, y));
                    am[row + x] = v;
                    if (v > 0.5f) solid++;
                }
            }
            bool lineArt = solid < n * 0.22f;
            bool cel = pCel && !lineArt;
            byte[] bands = null;
            if (cel)
            {
                if (_bandBuf == null || _bandBuf.Length < n) _bandBuf = new byte[n];
                bands = _bandBuf;
                for (int y = 0; y < h; y++)
                {
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                        bands[row + x] = am[row + x] <= 0.004f ? (byte)0 : CelBandOf(x, y, w, h);
                }
            }
            Color32[] px = new Color32[n];
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    int i = row + x;
                    if (cel) px[i] = CelShadePixel(x, y, w, h, am[i], am, bands);
                    else if (lineArt) px[i] = CelLinePixel(x, y, w, h, am[i]);
                    else px[i] = SmoothDetailPixel(x, y, w, h, am[i], am);
                }
            }
            Sprite sp = PackSprite(px, w, h, ppu, filter);
            if (_initState == 2) FlushAtlas();
            return sp;
        }

        internal static float DesignPpu(int designWidth, int actualWidth)
            => 100f * actualWidth / Mathf.Max(1, designWidth);

        private static Sprite Make(int w, int h, Func<int, int, float> alpha, float ppu = 100f)
            => BuildSprite(w, h, alpha, ppu);

        private static Sprite MakeDetailed(int w, int h, Func<int, int, float> alpha)
            => Make(w, h, alpha, DesignPpu(128, w));

        private static float Hash2(int xi, int yi)
        {
            float n = Mathf.Sin(xi * 127.1f + yi * 311.7f) * 43758.5453f;
            return n - Mathf.Floor(n);
        }

        private static float ValueNoise(float x, float y)
        {
            int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
            float xf = x - xi, yf = y - yi;
            float u = xf * xf * (3f - 2f * xf);
            float v = yf * yf * (3f - 2f * yf);
            float a = Hash2(xi, yi), b = Hash2(xi + 1, yi);
            float c = Hash2(xi, yi + 1), d = Hash2(xi + 1, yi + 1);
            return (a * (1f - u) + b * u) * (1f - v) + (c * (1f - u) + d * u) * v;
        }

        private static float Fbm(float x, float y, int octaves)
        {
            float value = 0f;
            float amp = 0.5f;
            float freq = 1f;
            for (int i = 0; i < octaves; i++)
            {
                value += ValueNoise(x * freq, y * freq) * amp;
                amp *= 0.5f;
                freq *= 2f;
            }
            return value;
        }
    }
}
