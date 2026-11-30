using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static Sprite MakeShaded(int w, int h, System.Func<int, int, float> pAlpha, System.Func<int, int, float> pShade)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float a = Mathf.Clamp01(pAlpha(x, y));
                    if (a <= 0f) { px[y * w + x] = new Color32(255, 255, 255, 0); continue; }
                    float s = Mathf.Clamp01(pShade(x, y));
                    int noise = ((x * 73856093) ^ (y * 19349663)) & 15;
                    float grain = 1f - noise / 15f * 0.08f;
                    byte v = (byte)Mathf.RoundToInt(Mathf.Clamp01(s * grain) * 255f);
                    px[y * w + x] = new Color32(v, v, v, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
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

        private static void Warp(ref float x, ref float y, float strength)
        {
            float dx = Fbm(x + 5.2f, y + 1.3f, 4) - 0.5f;
            float dy = Fbm(x + 8.3f, y + 2.8f, 4) - 0.5f;
            x += dx * strength;
            y += dy * strength;
        }

        private static Sprite MakeAdvancedFlame(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float u = (y + 0.5f) / h;
                float nx = (x + 0.5f) / w;

                float cx = 0.5f + 0.035f * Mathf.Sin(u * 5.5f);
                float hw = 0.33f * Mathf.Pow(Mathf.Max(Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.72f)), 0f), 0.65f);
                if (hw <= 1e-4f) return 0f;

                float shape = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / hw);

                float n = Fbm(nx * 7f, u * 7f, 4);
                shape = Mathf.Clamp01(shape - (1f - n) * 0.35f);

                float core = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / (hw * 0.45f)) *
                             Mathf.Clamp01(1f - u / 0.6f);

                float a = Mathf.Max(shape, core * 0.9f) * (1.25f - 0.55f * u);
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeAdvancedIceShard(int w, int h)
        {
            float[] crackAng = { 0.6f, 2.2f, 4.0f };

            return Make(w, h, (x, y) =>
            {
                float dx = ((x + 0.5f) - w * 0.5f) / (w * 0.5f);
                float dy = ((y + 0.5f) - h * 0.5f) / (h * 0.5f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);

                float edge = 0.26f + 0.62f * Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 3f)), 4f);
                float body = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((edge - r) / 0.05f));

                body *= 0.72f + 0.28f * Mathf.Cos(ang * 6f);

                float n = Fbm(dx * 9f, dy * 9f, 3);
                body = Mathf.Clamp01(body - (1f - n) * 0.18f);

                float crack = 0f;
                for (int i = 0; i < 3; i++)
                {
                    float d = Mathf.Abs(Mathf.Sin(ang - crackAng[i])) * r;
                    crack = Mathf.Max(crack, Mathf.Clamp01(1f - d / 0.025f) *
                                              Mathf.Clamp01(1f - Mathf.Abs(r - 0.38f) / 0.40f));
                }

                float a = body * (1.05f - 0.35f * Mathf.Clamp01(r)) + crack * 0.35f;
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeAdvancedLightning(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float nx = (x + 0.5f) / w;
                float ny = (y + 0.5f) / h;

                float main = 0.5f + (Fbm(nx * 6.5f, 0.37f, 4) - 0.5f) * 0.95f;
                float a = Mathf.Clamp01(1f - Mathf.Abs(ny - main) / 0.050f)
                        + Mathf.Clamp01(1f - Mathf.Abs(ny - main) / 0.15f) * 0.35f;

                if (nx > 0.28f)
                {
                    float t = (nx - 0.28f) / 0.72f;
                    float b1 = main * (1f - t) + 0.16f * t + (Fbm(nx * 10f, 1.7f, 3) - 0.5f) * 0.12f;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(ny - b1) / 0.028f));
                }
                if (nx > 0.55f)
                {
                    float t = (nx - 0.55f) / 0.45f;
                    float b2 = main * (1f - t) + 0.84f * t + (Fbm(nx * 12f, 3.1f, 3) - 0.5f) * 0.12f;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(ny - b2) / 0.024f));
                }
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeAdvancedBloodSplash(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float dx = ((x + 0.5f) - w * 0.5f) / (w * 0.5f);
                float dy = ((y + 0.5f) - h * 0.5f) / (h * 0.5f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);
                if (ang < 0f) ang += Mathf.PI * 2f;

                float n = Fbm(dx * 5f, dy * 5f, 4);

                float core = Mathf.Clamp01(1f - r / 0.26f);

                float slot = ang / (Mathf.PI * 2f) * 8f;
                float frac = Mathf.Abs(slot - Mathf.Floor(slot) - 0.5f) * 2f;
                float arm = 0.55f + 0.35f * n;
                float spoke = Mathf.Clamp01(1f - frac * frac * 7f) *
                              Mathf.Clamp01(1f - Mathf.Abs(r - arm * 0.55f) / (arm * 0.55f));

                float drops = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((n - 0.60f) * 5f)) *
                              Mathf.Clamp01((r - 0.35f) * 3f) *
                              Mathf.Clamp01(1.10f - r);

                float a = Mathf.Max(core, Mathf.Max(spoke * 0.85f, drops));
                a *= 1.10f - 0.42f * Mathf.Clamp01(r);
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeAdvancedDarkMist(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float dx = ((x + 0.5f) - w * 0.5f) / (w * 0.5f);
                float dy = ((y + 0.5f) - h * 0.5f) / (h * 0.5f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);

                float wx = dx * 2.4f, wy = dy * 2.4f;
                Warp(ref wx, ref wy, 0.9f);
                float n = Fbm(wx * 4f, wy * 4f, 5);

                float mask = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((0.95f - r) / 0.35f));
                float density = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((n - 0.22f) * 2.6f));

                return Mathf.Clamp01(mask * density * 1.1f);
            });
        }


        private static float HitFlameAt(int x, int y, int w, int h)
        {
            float u = (y + 0.5f) / h;
            float nx = (x + 0.5f) / w;
            float px = x + 0.5f, py = y + 0.5f;

            float cx = 0.5f + 0.035f * Mathf.Sin(u * 5.5f);
            float hw = 0.33f * Mathf.Pow(Mathf.Max(Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.72f)), 0f), 0.65f);
            if (hw <= 1e-4f) return 0f;

            float shape = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / hw);
            float n = Fbm(nx * 7f, u * 7f, 4);
            shape = Mathf.Clamp01(shape - (1f - n) * 0.35f);

            float core = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / (hw * 0.45f)) *
                         Mathf.Clamp01(1f - u / 0.6f);

            float line = SegGlow(px, py, cx * w, 0.08f * h, cx * w, 0.90f * h, 1.8f);

            float a = Mathf.Max(shape, core * 0.9f) * (1.25f - 0.55f * u);
            return Mathf.Clamp01(Mathf.Max(a, line));
        }

        private static float HitIceCrystalAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float cx = w * 0.5f, cy = h * 0.5f;
            float R = w * 0.42f;
            float a = 0f;

            for (int i = 0; i < 6; i++)
            {
                float ang = i * Mathf.PI / 3f + (seed % 2) * 0.05f;
                float ex = cx + Mathf.Cos(ang) * R;
                float ey = cy + Mathf.Sin(ang) * R;
                a = Mathf.Max(a, SegGlow(px, py, cx, cy, ex, ey, 2.8f));

                float sideAng = ang + Mathf.PI / 3f;

                float t1 = 0.5f;
                float qx = cx + Mathf.Cos(ang) * R * t1;
                float qy = cy + Mathf.Sin(ang) * R * t1;
                float s1 = R * 0.28f;
                a = Mathf.Max(a, SegGlow(px, py, qx, qy, qx + Mathf.Cos(sideAng) * s1, qy + Mathf.Sin(sideAng) * s1, 1.8f));
                a = Mathf.Max(a, SegGlow(px, py, qx, qy, qx - Mathf.Cos(sideAng) * s1, qy - Mathf.Sin(sideAng) * s1, 1.8f));

                float t2 = 0.75f;
                float rx = cx + Mathf.Cos(ang) * R * t2;
                float ry = cy + Mathf.Sin(ang) * R * t2;
                float s2 = R * 0.16f;
                a = Mathf.Max(a, SegGlow(px, py, rx, ry, rx + Mathf.Cos(sideAng) * s2, ry + Mathf.Sin(sideAng) * s2, 1.2f));
                a = Mathf.Max(a, SegGlow(px, py, rx, ry, rx - Mathf.Cos(sideAng) * s2, ry - Mathf.Sin(sideAng) * s2, 1.2f));
            }
            return Mathf.Clamp01(a);
        }

        private static float HitBoltAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float cy = h * 0.5f;
            float a = 0f;

            float startX = w * 0.1f, endX = w * 0.9f;
            int segs = 6;
            float prevX = startX, prevY = cy;
            for (int i = 1; i <= segs; i++)
            {
                float t = i / (float)segs;
                float curX = Mathf.Lerp(startX, endX, t);
                float curY = cy + Mathf.Sin(i * 2.5f + seed) * h * 0.15f;
                a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 3.2f));
                prevX = curX; prevY = curY;
            }

            float b1x = w * 0.35f;
            float b1y = cy + Mathf.Sin(3 * 2.5f + seed) * h * 0.15f;
            a = Mathf.Max(a, SegGlow(px, py, b1x, b1y, w * 0.20f, h * 0.20f, 2.0f));

            float b2x = w * 0.55f;
            float b2y = cy + Mathf.Sin(4 * 2.5f + seed) * h * 0.15f;
            a = Mathf.Max(a, SegGlow(px, py, b2x, b2y, w * 0.75f, h * 0.80f, 1.8f));

            return Mathf.Clamp01(a);
        }

        private static float HitBloodSplashAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float cx = w * 0.5f, cy = h * 0.5f;
            float R = w * 0.40f;

            float a = SegGlow(px, py, cx - 3f, cy, cx + 3f, cy, 4.0f);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI * 2f / 8f
                          + ((seed % 3) - 1) * 0.06f
                          + 0.15f * Mathf.Sin(i * 2.1f);
                float len = R * (0.62f + 0.16f * ((seed + i * 3) % 4) / 3f);

                float mx = cx + Mathf.Cos(ang) * len * 0.55f;
                float my = cy + Mathf.Sin(ang) * len * 0.55f;
                float ex = cx + Mathf.Cos(ang + 0.12f) * len;
                float ey = cy + Mathf.Sin(ang + 0.12f) * len;

                a = Mathf.Max(a, SegGlow(px, py, cx, cy, mx, my, 2.6f));
                a = Mathf.Max(a, SegGlow(px, py, mx, my, ex, ey, 1.8f));
                a = Mathf.Max(a, SegGlow(px, py, ex, ey, ex + 0.5f, ey, 1.9f));
            }
            return Mathf.Clamp01(a);
        }

        private static float HitMistAt(int x, int y, int w, int h, int seed)
        {
            float nx = (x + 0.5f - w * 0.5f) / (w * 0.5f);
            float ny = (y + 0.5f - h * 0.5f) / (h * 0.5f);
            float r = Mathf.Sqrt(nx * nx + ny * ny);

            float circle = Mathf.Clamp01(1f - r);
            float noise = Fbm(x * 0.12f + seed, y * 0.12f, 4);
            return Mathf.Clamp01(circle * (0.35f + 1.4f * noise) * 0.85f);
        }


        private static float HitWaveAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            for (int ring = 0; ring < 3; ring++)
            {
                float r = w * (0.15f + ring * 0.12f);
                int segs = 16;
                for (int i = 0; i < segs; i++)
                {
                    float a1 = i * Mathf.PI * 2f / segs;
                    float a2 = (i + 1) * Mathf.PI * 2f / segs;
                    a = Mathf.Max(a, SegGlow(px, py,
                        cx + Mathf.Cos(a1) * r, cy + Mathf.Sin(a1) * r,
                        cx + Mathf.Cos(a2) * r, cy + Mathf.Sin(a2) * r, 1.8f));
                }
            }

            a = Mathf.Max(a, SegGlow(px, py, cx, cy - w * 0.08f, cx - w * 0.06f, cy + w * 0.04f, 1.5f));
            a = Mathf.Max(a, SegGlow(px, py, cx, cy - w * 0.08f, cx + w * 0.06f, cy + w * 0.04f, 1.5f));
            return Mathf.Clamp01(a);
        }

        private static float HitWindEdgeAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;
            a = Mathf.Max(a, SegGlow(px, py, w * 0.15f, h * 0.70f, w * 0.85f, h * 0.30f, 2.5f));
            a = Mathf.Max(a, SegGlow(px, py, w * 0.20f, h * 0.55f, w * 0.75f, h * 0.25f, 2.0f));
            a = Mathf.Max(a, SegGlow(px, py, w * 0.25f, h * 0.40f, w * 0.65f, h * 0.20f, 1.5f));
            return Mathf.Clamp01(a);
        }

        private static float HitRockAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float R = w * 0.3f;
            float a = 0f;

            a = Mathf.Max(a, SegGlow(px, py, cx, cy - R, cx + R, cy, 2.8f));
            a = Mathf.Max(a, SegGlow(px, py, cx + R, cy, cx, cy + R, 2.8f));
            a = Mathf.Max(a, SegGlow(px, py, cx, cy + R, cx - R, cy, 2.8f));
            a = Mathf.Max(a, SegGlow(px, py, cx - R, cy, cx, cy - R, 2.8f));

            float sx1 = cx + w * 0.35f, sy1 = cy - h * 0.30f;
            a = Mathf.Max(a, SegGlow(px, py, sx1 - 4f, sy1, sx1 + 4f, sy1, 1.5f));
            a = Mathf.Max(a, SegGlow(px, py, sx1, sy1 - 4f, sx1, sy1 + 4f, 1.5f));

            float sx2 = cx - w * 0.30f, sy2 = cy + h * 0.35f;
            a = Mathf.Max(a, SegGlow(px, py, sx2 - 3f, sy2, sx2 + 3f, sy2, 1.2f));
            a = Mathf.Max(a, SegGlow(px, py, sx2, sy2 - 3f, sx2, sy2 + 3f, 1.2f));

            return Mathf.Clamp01(a);
        }

        private static float HitMetalEdgeAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;
            a = Mathf.Max(a, SegGlow(px, py, w * 0.15f, h * 0.80f, w * 0.85f, h * 0.20f, 3.0f));
            a = Mathf.Max(a, SegGlow(px, py, w * 0.70f, h * 0.70f, w * 0.90f, h * 0.40f, 2.0f));
            return Mathf.Clamp01(a);
        }

        private static float HitVineAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            float prevX = cx, prevY = cy;
            for (int i = 1; i <= 5; i++)
            {
                float t = i / 5f;
                float curX = cx + Mathf.Cos(i * 1.2f + seed) * w * t * 0.4f;
                float curY = cy + Mathf.Sin(i * 1.2f + seed) * h * t * 0.4f;
                a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 2.0f));
                prevX = curX; prevY = curY;
            }

            prevX = cx; prevY = cy;
            for (int i = 1; i <= 4; i++)
            {
                float t = i / 4f;
                float curX = cx - Mathf.Cos(i * 1.5f + seed) * w * t * 0.3f;
                float curY = cy - Mathf.Sin(i * 1.5f + seed) * h * t * 0.3f;
                a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 1.5f));
                prevX = curX; prevY = curY;
            }
            return Mathf.Clamp01(a);
        }

        private static float HitHolyRayAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float R = w * 0.4f;
            float a = 0f;
            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI / 4f;
                a = Mathf.Max(a, SegGlow(px, py, cx, cy,
                    cx + Mathf.Cos(ang) * R, cy + Mathf.Sin(ang) * R, 2.2f));
            }
            return Mathf.Clamp01(a);
        }

        private static float HitVoidAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            for (int turn = 0; turn < 2; turn++)
            {
                int segs = 20;
                float prevX = cx, prevY = cy;
                for (int i = 1; i <= segs; i++)
                {
                    float t = i / (float)segs;
                    float ang = t * Mathf.PI * 2.5f + turn * Mathf.PI;
                    float r = w * 0.4f * t;
                    float curX = cx + Mathf.Cos(ang) * r;
                    float curY = cy + Mathf.Sin(ang) * r;
                    a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 1.8f));
                    prevX = curX; prevY = curY;
                }
            }
            return Mathf.Clamp01(a);
        }

        private static float HitSoulAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f;
            float by = h * 0.18f;
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            float[] bx = { cx, cx - w * 0.10f, cx + w * 0.09f, cx - w * 0.02f };
            float[] byy = { by, by + h * 0.26f, by + h * 0.50f, by + h * 0.76f };
            for (int i = 0; i < 3; i++)
            {
                a = Mathf.Max(a, SegGlow(px, py, bx[i], byy[i], bx[i + 1], byy[i + 1], 2.6f - i * 0.4f));
            }

            float[] lx = { cx - w * 0.13f, cx - w * 0.20f, cx - w * 0.12f };
            float[] ly = { by + h * 0.10f, by + h * 0.30f, by + h * 0.46f };
            for (int i = 0; i < 2; i++) a = Mathf.Max(a, SegGlow(px, py, lx[i], ly[i], lx[i + 1], ly[i + 1], 1.6f));

            float[] rx = { cx + w * 0.14f, cx + w * 0.21f, cx + w * 0.13f };
            float[] ry = { by + h * 0.14f, by + h * 0.34f, by + h * 0.50f };
            for (int i = 0; i < 2; i++) a = Mathf.Max(a, SegGlow(px, py, rx[i], ry[i], rx[i + 1], ry[i + 1], 1.6f));

            float tx = bx[3], ty = byy[3];
            a = Mathf.Max(a, SegGlow(px, py, tx - 2f, ty, tx + 2f, ty, 2.2f));

            return Mathf.Clamp01(a);
        }

        private static float HitGearAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float rOuter = w * 0.35f, rInner = w * 0.25f;
            float a = 0f;

            int segs = 24;
            for (int i = 0; i < segs; i++)
            {
                float a1 = i * Mathf.PI * 2f / segs;
                float a2 = (i + 1) * Mathf.PI * 2f / segs;
                a = Mathf.Max(a, SegGlow(px, py,
                    cx + Mathf.Cos(a1) * rInner, cy + Mathf.Sin(a1) * rInner,
                    cx + Mathf.Cos(a2) * rInner, cy + Mathf.Sin(a2) * rInner, 2.0f));
            }

            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI / 4f;
                a = Mathf.Max(a, SegGlow(px, py,
                    cx + Mathf.Cos(ang) * rInner, cy + Mathf.Sin(ang) * rInner,
                    cx + Mathf.Cos(ang) * rOuter, cy + Mathf.Sin(ang) * rOuter, 1.8f));
            }

            float rCore = w * 0.08f;
            for (int i = 0; i < 12; i++)
            {
                float a1 = i * Mathf.PI * 2f / 12f;
                float a2 = (i + 1) * Mathf.PI * 2f / 12f;
                a = Mathf.Max(a, SegGlow(px, py,
                    cx + Mathf.Cos(a1) * rCore, cy + Mathf.Sin(a1) * rCore,
                    cx + Mathf.Cos(a2) * rCore, cy + Mathf.Sin(a2) * rCore, 1.5f));
            }
            return Mathf.Clamp01(a);
        }

    }
}
