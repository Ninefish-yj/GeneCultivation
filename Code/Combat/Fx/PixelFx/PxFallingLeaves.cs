using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 落叶（上游 src/fx/weather/falling-leaves.js 的移植）：秋叶按摆锤积分路径摆落，倾斜、翻转露出
    /// 叶背，乘风起伏，落地平铺成枯落叶堆并淡出。320×180、原点 (160,170)、时长 10s 循环。
    /// 飘落物配方改编自 Sprite Fusion 开源落叶（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFallingLeaves : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 170;
        public const float Duration = 10f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("falling-leaves", "落叶",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private const float Floor = 1f;
        private const float Tau = PxWeatherLib.Tau;

        private readonly uint[][] _R3;
        private readonly uint _top, _low;
        private readonly int _s;
        private readonly List<float[]> _litter = new List<float[]>();
        private float _t;

        public PxFallingLeaves() : this(null, null, null, 8) { }
        public PxFallingLeaves(uint[] palette = null, uint[] reds = null, uint[] golds = null, int seed = 8)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1d0c"), PxColor.Hex("#8a3a14"), PxColor.Hex("#c8621e"),
                PxColor.Hex("#f0982e"), PxColor.Hex("#ffcf72"), PxColor.Hex("#fff0c4")
            };
            var rd = reds ?? new[]
            {
                PxColor.Hex("#40101a"), PxColor.Hex("#7c1c22"), PxColor.Hex("#b8302a"),
                PxColor.Hex("#e85a3c"), PxColor.Hex("#ff9a72"), PxColor.Hex("#ffd8c4")
            };
            var gd = golds ?? new[]
            {
                PxColor.Hex("#3e300c"), PxColor.Hex("#7a5c14"), PxColor.Hex("#b8901e"),
                PxColor.Hex("#e8c23a"), PxColor.Hex("#fff09a"), PxColor.Hex("#fffbe0")
            };
            _R3 = new[] { PxColor.Fit(pal, 6), PxColor.Fit(rd, 6), PxColor.Fit(gd, 6) };
            _top = PxColor.Hex("#0e0a12");
            _low = PxColor.Mix(PxColor.Hex("#140c14"), _R3[0][0], 0.3f);
            _s = seed;
            BuildLitter();
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private float Gust(float t)
        {
            return 16f * (float)Math.Sin(Tau * t / D - 1.2f) + 5f * (float)Math.Sin(Tau * 3 * t / D);
        }

        /// <summary>∫|cos|：摆锤在弧底加速，下落也跟着加速。</summary>
        private static float Hc(float th)
        {
            float k = (float)Math.Floor((th + (float)Math.PI / 2f) / (float)Math.PI);
            return 2f * k + 1f + (float)Math.Sin(th - k * (float)Math.PI);
        }

        private static float ShapeDist(int shape, float u, float v)
        {
            switch (shape)
            {
                case 0: // 山毛榉：长椭圆、叶尖尖
                    return Math.Abs(u) >= 1f ? 9f : (v * v) / (0.36f * (1f - u * u) * (1.15f - 0.3f * u));
                case 1: // 枫：五裂
                {
                    float r = (float)Math.Sqrt(u * u + v * v * 1.1f * 1.1f);
                    float a = (float)Math.Atan2(v, u);
                    return r / (0.62f + 0.38f * (float)Math.Pow(Math.Abs((float)Math.Cos(2.5f * a)), 1.5));
                }
                default: // 柳：细长
                    return Math.Abs(u) >= 1f ? 9f : (v * v) / (0.16f * (1f - u * u));
            }
        }

        private static uint LeafColor(int shape, float lu, float lv, float wd, float fs,
            uint[] face, uint rim, uint vein)
        {
            if (lu < -1.25f || lu > 1.1f) return 0u;
            float across = lv * wd * fs;
            if (lu < -0.92f && Math.Abs(across) < 0.5f) return rim;
            float d = ShapeDist(shape, lu, lv);
            if (d > 1.32f) return 0u;
            if (d > 1f) return rim;
            if (Math.Abs(across) < 0.45f && lu > -0.9f && lu < 0.75f) return vein;
            return lv < -0.15f ? face[2] : lv < 0.35f ? face[1] : face[0];
        }

        private void Leaf(PxPainter p, float x, float y, float size, float ang, float flip,
            int shape, uint[] col, float a)
        {
            bool back = flip < -0.25f;
            float fs = 0.35f + 0.65f * Math.Abs(flip);
            float c = (float)Math.Cos(ang), s = (float)Math.Sin(ang);
            float L = size, wd = size * 0.9f, ext = L + 1.5f;
            uint[] face = back
                ? new[]
                {
                    PxColor.Mix(col[1], PxColor.Hex("#9c8a78"), 0.2f),
                    PxColor.Mix(col[2], PxColor.Hex("#c8b49c"), 0.22f),
                    PxColor.Mix(col[3], PxColor.Hex("#e0d0b8"), 0.22f)
                }
                : new[] { col[2], col[3], col[4] };
            uint rim = col[0];
            uint vein = back ? PxColor.Mix(col[2], PxColor.Hex("#e8dcc8"), 0.5f) : col[1];
            p.Shade(x - ext, y - ext, x + ext, y + ext, (px, py, o) =>
            {
                float dx = px - x, dy = py - y;
                float lu = (dx * c + dy * s) / L;
                float lv = (-dx * s + dy * c) / (wd * fs);
                uint colr = LeafColor(shape, lu, lv, wd, fs, face, rim, vein);
                if (colr != 0u) { o.C = colr; o.A = a; }
            });
        }

        private void BuildLitter()
        {
            for (int i = 0; i < 64; i++)
            {
                float x = -164f + PxMath.Rand(_s, i, 91) * 328f;
                float y = Floor - 2f + (int)Math.Floor(PxMath.Rand(_s, i, 92) * 4f) * 2f;
                uint[] col = _R3[(int)Math.Floor(PxMath.Rand(_s, i, 93) * 3f)];
                var dark = new uint[6];
                for (int q = 0; q < 6; q++) dark[q] = PxColor.Mix(col[q], col[0], 0.12f);
                float size = 3.6f + PxMath.Rand(_s, i, 94) * 1.8f;
                float ang = (PxMath.Rand(_s, i, 95) - 0.5f) * 0.7f;
                float flip = 0.45f + PxMath.Rand(_s, i, 96) * 0.25f;
                int shape = (int)Math.Floor(PxMath.Rand(_s, i, 97) * 3f);
                bool back = false;
                float fs = 0.35f + 0.65f * Math.Abs(flip);
                float cc = (float)Math.Cos(ang), ss = (float)Math.Sin(ang);
                float L = size, wd = size * 0.9f, ext = L + 1.5f;
                uint[] face = new[] { dark[2], dark[3], dark[4] };
                for (int py = (int)Math.Floor(y - ext); py <= Math.Ceiling(y + ext); py++)
                for (int px = (int)Math.Floor(x - ext); px <= Math.Ceiling(x + ext); px++)
                {
                    float dx = px + 0.5f - x, dy = py + 0.5f - y;
                    float lu = (dx * cc + dy * ss) / L;
                    float lv = (-dx * ss + dy * cc) / (wd * fs);
                    uint colr = LeafColor(shape, lu, lv, wd, fs, face, dark[0], dark[1]);
                    if (colr != 0u) _litter.Add(new[] { px + 0.5f, py + 0.5f, (int)colr, 1f });
                }
            }
        }

        private void Litter(PxPainter p)
        {
            foreach (var q in _litter) p.Dot(q[0], q[1], (uint)q[2], q[3]);
        }

        private void Leaves(PxPainter p, bool front)
        {
            int sd = _s * 19;
            PxWeatherLib.Trips(_t, D, 62, sd, 2, 3, (u, k, m, i) =>
            {
                int j = PxMath.WrapInt(k, m);
                float R(int n) => PxMath.Rand(sd, i, j, n);
                bool near = R(1) < 0.35f;
                if (near != front) return;
                float dur = D / m, air = 0.72f, tf = dur * air, a = Math.Min(u * dur, tf), rest = u * dur - tf;
                float w = 1.7f + R(2) * 1.2f, ph0 = R(3) * Tau;
                float amp = (near ? 14f : 8f) + R(4) * 10f;
                float x0 = -180f + R(5) * 340f, y0 = -186f;
                float Path(float aa) => 0.45f * aa + 0.9f * (Hc(w * aa + ph0) - Hc(ph0)) / w;
                float vy = (Floor - y0) / Path(tf);
                float born = _t - u * dur;
                float XAt(float aa) => x0 + 7f * aa + (float)Math.Sin(w * aa + ph0) * amp
                    + (Gust(born + aa) - Gust(born)) * (near ? 1f : 0.7f);
                float size = (near ? 5.8f : 4.2f) + R(6) * 1.6f;
                int shape = (int)Math.Floor(R(7) * 3f);
                uint[] col = _R3[(int)Math.Floor(R(8) * 3f)];
                if (rest > 0f)
                {
                    float fade = 1f - rest / (dur - tf);
                    Leaf(p, XAt(tf), Floor - 1f, size, (R(9) - 0.5f) * 0.5f, 0.42f, shape, col, fade);
                    return;
                }
                float x = XAt(a), y = y0 + vy * Path(a);
                float tilt = (float)Math.Cos(w * a + ph0) * 0.75f + (near ? 0f : 0.3f);
                float flip = (float)Math.Cos(R(10) * Tau + a * (R(11) < 0.3f ? 5f : 1.2f));
                Leaf(p, x, y, size, tilt, flip, shape, col, 1f);
                if (flip > 0.86f)
                {
                    float bright = (flip - 0.86f) / 0.14f;
                    float hx = x - (float)Math.Cos(tilt) * size * 0.3f;
                    float hy = y - (float)Math.Sin(tilt) * size * 0.3f - 1f;
                    p.Px(hx, hy, col[5]);
                    p.Glow(hx, hy, 5f + size * 0.5f, col[4], 0.22f * bright);
                }
            });
        }

        public void DrawBack(PxPainter p)
        {
            var B = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Rows(p, B, -170f, 9f, (y, R) =>
            {
                float k = (y + 170f) / 180f;
                R.FillC(PxColor.Mix(_top, _low, k * k));
                R.FillA(0.32f + 0.1f * k);
                R.FillB(1);
            });
            Litter(p);
            Leaves(p, false);
        }

        public void Draw(PxPainter p)
        {
            Leaves(p, true);
        }
    }
}
