using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 极光（上游 src/fx/weather/aurora.js 的移植）：三道绿到紫的光幕在星野上起伏褶皱，沿列累积强度与
    /// 高度，半径 5 盒模糊后按高度与亮度海报化分层，最亮射流收成细光丝。320×180、原点 (160,180)、时长 12s 循环。
    /// 光带分层配方改编自 Sprite Fusion 开源圣光（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxAurora : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 180;
        public const float Duration = 12f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("aurora", "极光",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private const int W = FrameW, H = FrameH;
        private const float Tau = PxWeatherLib.Tau;

        private sealed class CurtainCfg
        {
            public float Y, Slope, Amp, Lam, Fold, Flam, Height, K, S0, S1, Rip, Hue;
            public int[] C;
        }

        private static readonly CurtainCfg[] Curtains =
        {
            new CurtainCfg { Y = -132, Slope = -0.08f, Amp = 8,  Lam = 210, Fold = 14, Flam = 150, Height = 40, K = 0.6f,  S0 = -210, S1 = 210, Rip = 1.6f, C = new[] { 1, 1, 2 }, Hue = 0.35f },
            new CurtainCfg { Y = -88,  Slope = 0.22f, Amp = 13, Lam = 250, Fold = 19, Flam = 165, Height = 82, K = 1.5f,  S0 = -195, S1 = 180, Rip = 2.4f, C = new[] { 1, 2, 3 }, Hue = 0f },
            new CurtainCfg { Y = -38,  Slope = -0.05f, Amp = 5, Lam = 150, Fold = 10, Flam = 110, Height = 20, K = 0.45f, S0 = -210, S1 = 210, Rip = 1.4f, C = new[] { 2, 1, 3 }, Hue = 0f },
        };

        private sealed class Ray
        {
            public float X, Hem, H, K;
        }

        private readonly uint[] _G, _U;
        private readonly int _s;
        private readonly float[] _I = new float[W * H];
        private readonly float[] _HV = new float[W * H];
        private readonly float[] _BL = new float[W * H];
        private readonly float[] _tmp = new float[W * H];
        private readonly float[] _prof = new float[201];
        private float _t;

        public PxAurora() : this(null, null, 3) { }
        public PxAurora(uint[] palette = null, uint[] upper = null, int seed = 3)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#081a1e"), PxColor.Hex("#0d3a36"), PxColor.Hex("#13664e"),
                PxColor.Hex("#1fa06a"), PxColor.Hex("#3fd88e"), PxColor.Hex("#9af7bf"), PxColor.Hex("#e6fff0")
            };
            var up = upper ?? new[]
            {
                PxColor.Hex("#120b2a"), PxColor.Hex("#26164f"), PxColor.Hex("#41208a"),
                PxColor.Hex("#6a34c0"), PxColor.Hex("#9c62e8"), PxColor.Hex("#d2b4ff"), PxColor.Hex("#f6eeff")
            };
            _G = PxColor.Fit(pal, 7);
            _U = PxColor.Fit(up, 7);
            _s = seed;
            for (int i = 0; i <= 200; i++)
            {
                float v = i / 200f;
                _prof[i] = v < 0.035f ? 2.6f : v < 0.22f ? 1.15f - v : (float)Math.Pow(1f - v, 1.5) * 0.9f;
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private float Cyc(int c, float ph) => Tau * c * _t / D + ph;

        private void Blur(float[] src, float[] dst, int r)
        {
            int n = 2 * r + 1;
            for (int y = 0; y < H; y++)
            {
                float acc = 0f;
                int o = y * W;
                for (int x = -r; x < W + r; x++)
                {
                    if (x + r < W) acc += src[o + Math.Min(W - 1, x + r)];
                    if (x - r - 1 >= 0) acc -= src[o + x - r - 1];
                    if (x >= 0 && x < W) _tmp[o + x] = acc / n;
                }
            }
            for (int x = 0; x < W; x++)
            {
                float acc = 0f;
                for (int y = -r; y < H + r; y++)
                {
                    if (y + r < H) acc += _tmp[Math.Min(H - 1, y + r) * W + x];
                    if (y - r - 1 >= 0) acc -= _tmp[(y - r - 1) * W + x];
                    if (y >= 0 && y < H) dst[y * W + x] = acc / n;
                }
            }
        }

        private void Curtain(CurtainCfg c, int n, PxWeatherLib.Field F, float breath, List<Ray> rays)
        {
            const float X0 = -160f, Y0 = -180f;
            float fast = 256f * 2f * _t / D, slow = 256f * _t / D;
            float p1 = 0f, p2 = 0f, lastX = -999f;
            for (float s = c.S0; s < c.S1; s += 0.5f)
            {
                float x = s + c.Fold * (float)Math.Sin(Tau * s / c.Flam + Cyc(c.C[0], n * 2))
                          + 5f * (float)Math.Sin(Tau * s / 64f + Cyc(c.C[2], n));
                if (x < X0 - 2f || x >= X0 + W + 1f) continue;
                float hem = c.Y + c.Slope * s + c.Amp * (float)Math.Sin(Tau * s / c.Lam + Cyc(c.C[1], n * 1.7f))
                            + c.Rip * (float)Math.Sin(Tau * s / 23f - Cyc(7, n));
                float env = PxMath.Smooth(c.S0, c.S0 + 60f, s) * (1f - PxMath.Smooth(c.S1 - 70f, c.S1, s));
                float r1 = PxMath.Clamp((F.Sample(s * 5f - fast + n * 40f, 10f + n * 30f) - 0.38f) * 3.2f);
                float r2 = PxMath.Clamp((F.Sample(s * 4.3f + fast * 0.7f + n * 90f, 50f + n * 13f) - 0.35f) * 3f);
                float patch = F.Sample(s * 0.7f + slow + n * 17f, 80f + n * 9f);
                float k = c.K * env * breath * (0.2f + 0.8f * r1) * (0.3f + 1.4f * Math.Max(0f, patch - 0.3f));
                if (k < 0.01f) continue;
                float h = c.Height * (0.45f + 0.75f * r2) * (0.75f + 0.5f * patch);
                int xi = (int)Math.Floor(x - X0);
                float fr = x - X0 - xi;
                if (p1 > 0.75f && p1 >= p2 && p1 >= r1 && Math.Abs(x - lastX) > 2f && k > 0.25f)
                {
                    rays.Add(new Ray { X = x, Hem = hem - 1f, H = h * 0.9f, K = Math.Min(0.85f, k * 0.9f) });
                    lastX = x;
                }
                p2 = p1;
                p1 = r1;
                if (xi < -1 || xi >= W) continue;
                int top = Math.Max(0, (int)Math.Floor(hem - h - Y0));
                int bot = Math.Min(H - 1, (int)Math.Floor(hem - Y0) + 3);
                float inv = 1f / h;
                float k0 = k * 0.5f * (1f - fr), k1 = k * 0.5f * fr;
                float v = (hem - Y0 - 0.5f - top) * inv;
                for (int yi = top; yi <= bot; yi++, v -= inv)
                {
                    float pr = v >= 0f ? _prof[Math.Min(200, (int)(v * 200))] : Math.Max(0f, 0.45f + v * h * 0.16f);
                    float hv = v + c.Hue < 0f ? 0f : v + c.Hue > 1f ? 1f : v + c.Hue;
                    if (pr <= 0f) continue;
                    int o = yi * W + xi;
                    if (xi >= 0) { _I[o] += k0 * pr; _HV[o] += k0 * pr * hv; }
                    if (xi + 1 < W) { _I[o + 1] += k1 * pr; _HV[o + 1] += k1 * pr * hv; }
                }
            }
        }

        private void Stars(PxPainter p)
        {
            for (int i = 0; i < 150; i++)
            {
                float x = -160f + PxMath.Rand(_s, i, 1) * 320f;
                float y = -180f + PxMath.Rand(_s, i, 2) * 175f;
                float r = PxMath.Rand(_s, i, 3);
                int c = 1 + (int)Math.Floor(PxMath.Rand(_s, i, 4) * 4f);
                float tw = 0.5f + 0.5f * (float)Math.Sin(Cyc(c, PxMath.Rand(_s, i, 5) * Tau));
                uint col = r < 0.6f ? PxColor.Mix(_U[3], PxColor.White, 0.2f)
                    : r < 0.9f ? PxColor.Mix(_U[5], PxColor.White, 0.5f) : PxColor.White;
                if (r < 0.6f) p.Dot(x, y, col, 0.35f + 0.5f * tw);
                else if (r < 0.95f)
                {
                    p.Px(x, y, col);
                    p.Glow(x + 0.5f, y + 0.5f, 3f, _U[5], 0.25f * tw);
                }
                else PxWeatherLib.Sparkle(p, x, y, 1 + (int)Math.Round(tw * 2f),
                    PxColor.Mix(_U[5], PxColor.White, 0.6f), _U[4], 0.35f * tw);
            }
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            Stars(p);
            Array.Clear(_I, 0, _I.Length);
            Array.Clear(_HV, 0, _HV.Length);
            var F = new PxWeatherLib.Field(_s * 5 + 1, 256, 128, new[] { 8, 16, 32 });
            float breath = 0.75f + 0.25f * (float)Math.Sin(Cyc(1, -1.2f));
            var rays = new List<Ray>();
            for (int n = 0; n < Curtains.Length; n++) Curtain(Curtains[n], n, F, breath, rays);
            Blur(_I, _BL, 5);

            var GM = new uint[7];
            for (int i = 0; i < 7; i++) GM[i] = PxColor.Mix(_G[i], _U[i], 0.5f);

            var B = PxWeatherLib.MakeBox(W, FrameOx, FrameOy, H);
            PxWeatherLib.Rows(p, B, B.Y0, -12f, (y, R) =>
            {
                int yi = (int)Math.Floor(y);
                int baseIdx = (yi - (int)B.Y0) * W;
                int by = (yi & 3) << 2;
                for (int xi = 0; xi < W; xi++)
                {
                    int i = baseIdx + xi;
                    float raw = _I[i], bl = _BL[i];
                    float k = bl > 0.015f ? Math.Min(0.4f, bl * 0.6f) : 0f;
                    if (raw >= 0.03f)
                    {
                        float e = (raw * 1.5f) / (1f + raw * 1.5f);
                        float v = _HV[i] / raw;
                        float th = e > 0.45f ? PxWeatherLib.Bayer(xi, yi) * 0.06f : 0f;
                        int lv;
                        if (e > 0.86f + th) lv = 6;
                        else if (e > 0.72f + th) lv = 5;
                        else if (e > 0.56f + th) lv = 4;
                        else if (e > 0.4f + th) lv = 3;
                        else if (e > 0.24f) lv = 2;
                        else lv = 1;
                        if (v > 0.35f) lv = Math.Min(lv, 5);
                        uint[] src = v < 0.3f ? _G : (v < 0.5f ? GM : _U);
                        uint c = src[lv];
                        if (lv >= 3)
                        {
                            R.C[xi] = c;
                            R.A[xi] = PxMath.Clamp((e - 0.3f) * 2.2f);
                            R.B[xi] = (byte)(lv < 5 ? 1 : 0);
                        }
                        uint light = lv >= 3 ? (v < 0.4f ? _G[4] : _U[4])
                            : (c == _G[lv] ? _G[4] : (c == _U[lv] ? _U[4] : GM[4]));
                        R.L[xi] = light;
                        k += e * (lv >= 3 ? 0.28f : 0.72f);
                    }
                    else R.L[xi] = _G[4];
                    R.K[xi] = k;
                }
            });

            foreach (var r in rays)
            {
                int n = (int)Math.Round(r.H);
                for (int j = 1; j < n; j++)
                {
                    float u = j / (float)n;
                    uint c = u < 0.35f ? _G[5] : u < 0.6f ? PxColor.Mix(_G[5], _U[5], 0.5f) : _U[5];
                    p.Blend(r.X, r.Hem - j, c, r.K * (float)Math.Pow(1f - u, 1.3));
                }
                p.Px(r.X, r.Hem, _G[6]);
            }
        }
    }
}
