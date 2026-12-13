using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 樱花（上游 src/fx/weather/cherry-blossoms.js 的移植）：暮紫天色里花瓣螺旋翻转飘落、受光闪白，
    /// 少量整朵五瓣花旋转下沉，地面一层散落花瓣。320×180、原点 (160,170)、时长 10s 循环。
    /// 飘落物配方改编自 Sprite Fusion 开源落叶（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCherry : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 170;
        public const float Duration = 10f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("cherry-blossoms", "樱花",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private const float Floor = 1f;
        private const float Tau = PxWeatherLib.Tau;

        private readonly uint[] _C;
        private readonly uint _top, _low;
        private readonly int _s;
        private readonly List<float[]> _scatter = new List<float[]>();
        private float _t;

        public PxCherry() : this(null, 12) { }
        public PxCherry(uint[] palette = null, int seed = 12)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1832"), PxColor.Hex("#8e3460"), PxColor.Hex("#d26a94"),
                PxColor.Hex("#f2a2c0"), PxColor.Hex("#ffd2e2"), PxColor.Hex("#fff4f8")
            };
            _C = PxColor.Fit(pal, 6);
            _top = PxColor.Hex("#0e0a14");
            _low = PxColor.Mix(PxColor.Hex("#1a0e1a"), _C[0], 0.4f);
            _s = seed;
            BuildScatter();
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private float Gust(float t)
        {
            return 22f * (float)Math.Sin(Tau * t / D + 0.4f) + 7f * (float)Math.Sin(Tau * 2 * t / D - 1f);
        }

        private static uint PetalColor(float x, float y, float cx, float cy, float len, float ang,
            float flip, uint[] face, uint tip)
        {
            float c = (float)Math.Cos(ang), s = (float)Math.Sin(ang);
            float dx = x - cx, dy = y - cy;
            float fs = 0.3f + 0.7f * Math.Abs(flip);
            float u = (dx * c + dy * s) / len;
            float v = (-dx * s + dy * c) / (len * fs);
            if (u < -1f || u > 1f) return 0u;
            float hw = 0.55f * (float)Math.Sqrt(1f - u * u) * (1f + 0.35f * u);
            if (Math.Abs(v) > hw || (u > 0.7f && Math.Abs(v) < 0.12f)) return 0u;
            return u > 0.45f && v < 0.1f ? tip : u < -0.45f ? face[0] : v < 0f ? face[2] : face[1];
        }

        private void Petal(PxPainter p, float x, float y, float len, float ang, float flip, uint[] C, float a)
        {
            bool back = flip < -0.2f;
            uint[] face = back ? new[] { C[1], C[2], C[3] } : new[] { C[2], C[3], C[4] };
            uint tip = back ? C[3] : C[5];
            float e = len + 1f;
            p.Shade(x - e, y - e, x + e, y + e, (px, py, o) =>
            {
                uint col = PetalColor(px, py, x, y, len, ang, flip, face, tip);
                if (col != 0u) { o.C = col; o.A = a; }
            });
        }

        private void BuildScatter()
        {
            for (int i = 0; i < 46; i++)
            {
                float x = -164f + PxMath.Rand(_s, i, 71) * 328f;
                float y = Floor + (int)Math.Floor(PxMath.Rand(_s, i, 72) * 3f) * 2f;
                float len = 2.6f + PxMath.Rand(_s, i, 73);
                float ang = (PxMath.Rand(_s, i, 74) - 0.5f) * 1.2f;
                bool back = false;
                uint[] face = new[] { _C[2], _C[3], _C[4] };
                uint tip = _C[5];
                float e = len + 1f;
                for (int py = (int)Math.Floor(y - e); py <= Math.Ceiling(y + e); py++)
                for (int px = (int)Math.Floor(x - e); px <= Math.Ceiling(x + e); px++)
                {
                    uint col = PetalColor(px + 0.5f, py + 0.5f, x, y, len, ang, back ? -1f : 0.5f, face, tip);
                    if (col != 0u) _scatter.Add(new[] { px + 0.5f, py + 0.5f, (int)col, 1f });
                }
            }
        }

        private void Scatter(PxPainter p)
        {
            foreach (var q in _scatter) p.Dot(q[0], q[1], (uint)q[2], q[3]);
        }

        private void Petals(PxPainter p, bool near)
        {
            int n = near ? 54 : 90;
            int sd = _s * 7 + (near ? 1 : 0);
            PxWeatherLib.Trips(_t, D, n, sd, 1, 2, (u, k, m, i) =>
            {
                int j = PxMath.WrapInt(k, m);
                float R(int c) => PxMath.Rand(sd, i, j, c);
                float dur = D / m, tf = dur * 0.84f, a = Math.Min(u * dur, tf), rest = u * dur - tf;
                float born = _t - u * dur;
                float x0 = -200f + R(1) * 330f, y0 = -184f;
                float vy = (Floor + (near ? 2 : 0) - y0) / tf, vx = 9f + R(2) * 10f;
                float rho = (near ? 3 : 2) + R(3) * 3f, w = 2.2f + R(4) * 2.8f;
                float ph = R(5) * Tau, gk = near ? 1f : 0.6f;
                float AtX(float aa) => x0 + vx * aa + (Gust(born + aa) - Gust(born)) * gk + rho * (float)Math.Cos(w * aa + ph);
                float AtY(float aa) => y0 + vy * aa + rho * 0.6f * (float)Math.Sin(w * aa + ph);
                float len = (near ? 3.6f : 2.6f) + R(6) * 1.1f;
                if (rest > 0f)
                {
                    float fade = 1f - rest / (dur - tf);
                    if (fade > 0.15f) Petal(p, AtX(tf), AtY(tf), len * (0.35f + 0.65f * fade),
                        (R(7) - 0.5f) * 1.2f, 0.5f, _C, 1f);
                    return;
                }
                float x = AtX(a), y = AtY(a);
                float flip = (float)Math.Cos(R(8) * Tau + a * (3f + R(9) * 5f));
                float ang = R(10) * Tau + a * (R(11) - 0.5f) * 3f;
                Petal(p, x, y, len, ang, flip, _C, 1f);
                if (flip > 0.9f)
                {
                    float g = (flip - 0.9f) / 0.1f;
                    p.Px(x, y - 1, PxColor.White);
                    p.Glow(x, y, near ? 7f : 5f, _C[4], (near ? 0.32f : 0.22f) * g);
                }
            });
        }

        private void Blossoms(PxPainter p)
        {
            int sd = _s * 31;
            PxWeatherLib.Trips(_t, D, 7, sd, 1, 1, (u, k, m, i) =>
            {
                float R(int c) => PxMath.Rand(sd, i, c);
                float y = -190f + (Floor + 2f + 190f) * Math.Min(1f, u / 0.9f);
                float born = _t - u * D;
                if (u > 0.9f) return;
                float x = -190f + R(1) * 330f + 14f * u * D * 0.1f + (Gust(_t) - Gust(born))
                          + 6f * (float)Math.Sin(u * Tau * 2f + R(2) * 6f);
                float rot = R(3) * Tau + u * D * (R(4) - 0.5f) * 2f;
                float r = 3.6f + R(5) * 1.2f;
                for (int q = 0; q < 5; q++)
                {
                    float an = rot + q * Tau / 5f;
                    Petal(p, x + (float)Math.Cos(an) * r * 0.75f, y + (float)Math.Sin(an) * r * 0.75f,
                        r * 0.7f, an, 1f, _C, 1f);
                }
                p.Px(x, y, PxColor.Hex("#ffe08a"));
                p.Glow(x, y, 8f, _C[4], 0.2f);
            });
        }

        public void DrawBack(PxPainter p)
        {
            var B = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Rows(p, B, -170f, 9f, (y, R) =>
            {
                float k = (y + 170f) / 180f;
                R.FillC(PxColor.Mix(_top, _low, k * k));
                R.FillA(0.3f + 0.12f * k);
                R.FillB(1);
            });
            Scatter(p);
            Petals(p, false);
        }

        public void Draw(PxPainter p)
        {
            Petals(p, true);
            Blossoms(p);
        }
    }
}
