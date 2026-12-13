using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 神光（上游 src/fx/weather/god-rays.js 的移植）：左上方斜下的光束扇呼吸摆动，落到地面聚光，
    /// 尘埃微粒穿过光束时被点亮。320×180、原点 (160,170)、时长 10s 循环。
    /// 光束分层配方改编自 Sprite Fusion 开源圣光（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGodRays : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 170;
        public const float Duration = 10f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("god-rays", "神光",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private const int W = FrameW;
        private const float SX = -230f, SY = -300f;
        private static readonly float Ax = (float)Math.Cos(0.94f), Ay = (float)Math.Sin(0.94f);
        private static readonly float Nx = -Ay, Ny = Ax;

        private sealed class Shaft
        {
            public float C, H, K, B, Sw;
            public float C0, H0, K0;
        }

        private static readonly Shaft[] Base =
        {
            new Shaft { C = -0.27f, H = 0.03f,  K = 0.65f, B = 1, Sw = 0.006f },
            new Shaft { C = -0.17f, H = 0.022f, K = 0.55f, B = 2, Sw = 0.005f },
            new Shaft { C = -0.07f, H = 0.05f,  K = 1f,    B = 1, Sw = 0.008f },
            new Shaft { C = 0.03f,  H = 0.018f, K = 0.6f,  B = 3, Sw = 0.004f },
            new Shaft { C = 0.12f,  H = 0.042f, K = 0.85f, B = 2, Sw = 0.007f },
            new Shaft { C = 0.23f,  H = 0.026f, K = 0.6f,  B = 1, Sw = 0.005f },
        };

        private readonly uint[] _C;
        private readonly int _s;
        private readonly float[] _str = new float[512];
        private readonly List<Shaft> _sh = new List<Shaft>();
        private float _t;

        public PxGodRays() : this(null, 3) { }

        public PxGodRays(uint[] palette = null, int seed = 3)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1a1208"), PxColor.Hex("#3a2810"), PxColor.Hex("#7a5a24"),
                PxColor.Hex("#c89a44"), PxColor.Hex("#f2d27a"), PxColor.Hex("#fff2c4"),
                PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 7);
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private void Shafts()
        {
            for (int i = 0; i < 512; i++)
            {
                float a = i / 512f;
                _str[i] = 0.5f + 0.5f * (float)Math.Sin(a * 190f + (float)Math.Sin(PxWeatherLib.Tau * _t / D) * 2f + _s)
                    * (float)Math.Sin(a * 77f - PxWeatherLib.Tau * _t / D + _s * 2);
            }
            _sh.Clear();
            for (int i = 0; i < Base.Length; i++)
            {
                var b = Base[i];
                _sh.Add(new Shaft
                {
                    C0 = b.C + b.Sw * (float)Math.Sin(PxWeatherLib.Tau * _t / D + i * 1.3f),
                    H0 = b.H * (1f + 0.15f * (float)Math.Sin(PxWeatherLib.Tau * b.B * _t / D + i)),
                    K0 = b.K * (0.72f + 0.28f * (float)Math.Sin(PxWeatherLib.Tau * b.B * _t / D + i * 2.1f))
                });
            }
        }

        private float LightAt(float x, float y)
        {
            float dx = x - SX, dy = y - SY;
            float r = dx * Ax + dy * Ay;
            float ang = (dx * Nx + dy * Ny) / r;
            float e = 0f;
            foreach (var s in _sh)
            {
                float q = Math.Abs(ang - s.C0) / s.H0;
                if (q < 1f) e += s.K0 * (float)Math.Pow(1f - q * q, 1.5);
            }
            if (e <= 0f) return 0f;
            int si = PxMath.ClampInt((int)Math.Floor((ang + 0.36f) * 700f), 0, 511);
            float fall = PxMath.Clamp(1.25f - (r - 230f) / 420f);
            return e * fall * (0.7f + 0.45f * _str[si]);
        }

        private void Motes(PxPainter p, bool front)
        {
            int lo = front ? 0 : 50, hi = front ? 50 : 160;
            for (int i = lo; i < hi; i++)
            {
                float R(int k) => PxMath.Rand(_s, i, k);
                int n1 = 1 + (int)Math.Floor(R(1) * 2);
                int n2 = 1 + (int)Math.Floor(R(2) * 2);
                float x = -170f + R(3) * 340f + (8f + R(4) * 14f) * (float)Math.Sin(PxWeatherLib.Tau * n1 * _t / D + R(5) * PxWeatherLib.Tau);
                float y = -170f + R(6) * 172f + (6f + R(7) * 10f) * (float)Math.Sin(PxWeatherLib.Tau * n2 * _t / D + R(8) * PxWeatherLib.Tau)
                    + 4f * (float)Math.Sin(PxWeatherLib.Tau * 3f * _t / D + i);
                float e = LightAt(x, y);
                if (e < 0.12f) continue;
                bool big = front && R(9) < 0.5f;
                float k = Math.Min(1f, e);
                p.Px(x, y, k > 0.6f ? PxColor.White : k > 0.3f ? _C[5] : _C[4]);
                if (big && k > 0.5f) { p.Px(x + 1, y, _C[4]); p.Px(x, y + 1, _C[4]); }
                p.Glow(x, y, big ? 6f : 4f, _C[4], 0.4f * k);
            }
        }

        public void DrawBack(PxPainter p)
        {
            Shafts();
            var L = new uint[7];
            for (int i = 0; i < 7; i++) L[i] = PxColor.Mix(_C[0], _C[i], 0.75f);
            int n = _sh.Count;
            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Rows(p, box, -170f, 9f, (y, R) =>
            {
                bool floor = y > 0;
                float dy = y - SY;
                float air = floor ? 0.8f : 0.66f;
                float boost = floor ? 1.6f : 1f;
                float r = (-160f + 0.5f - SX) * Ax + dy * Ay;
                float nn = (-160f + 0.5f - SX) * Nx + dy * Ny;
                for (int i = 0; i < W; i++, r += Ax, nn += Nx)
                {
                    float ang = nn / r;
                    float e = 0f;
                    for (int j = 0; j < n; j++)
                    {
                        var s = _sh[j];
                        float q2 = (ang - s.C0) / s.H0;
                        if (q2 > -1f && q2 < 1f)
                        {
                            float w = 1f - q2 * q2;
                            e += s.K0 * w * (float)Math.Sqrt(w);
                        }
                    }
                    if (e <= 0f) continue;
                    float fall = 1.35f - (r - 200f) / 330f;
                    fall = fall > 1 ? 1 : fall < 0 ? 0 : fall;
                    int si = PxMath.ClampInt((int)Math.Floor(((ang + 0.36f) * 700f)), 0, 511);
                    e *= fall * (0.7f + 0.45f * _str[si]) * boost;
                    if (e < 0.06f) continue;
                    int lv = e > 1.05f ? 6 : e > 0.78f ? 5 : e > 0.52f ? 4 : e > 0.3f ? 3 : 2;
                    R.C[i] = floor ? _C[lv] : L[lv];
                    R.A[i] = floor ? 0.85f : Math.Min(0.78f, 0.12f + e * 0.5f);
                    R.L[i] = _C[4];
                    R.K[i] = e * (floor ? 0.32f : 0.26f);
                    R.B[i] = 1;
                }
            });
            p.Glow(-168, -178, 130f, _C[3], 0.3f);
            p.Glow(-168, -178, 50f, _C[5], 0.35f);
            Motes(p, false);
        }

        public void Draw(PxPainter p)
        {
            Shafts();
            Motes(p, true);
        }
    }
}
