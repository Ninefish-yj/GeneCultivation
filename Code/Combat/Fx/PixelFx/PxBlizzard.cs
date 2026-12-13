using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暴风雪（上游 src/fx/weather/blizzard.js 的移植）：三层雪条被风刮成近水平斜掠，阵风掀起半透明
    /// 风雪幕，地面雪脊带 crest 与碎雪流。320×180、原点 (160,170)、时长 8s 循环。
    /// 雪幕配方改编自 Sprite Fusion 开源雪（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBlizzard : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 170;
        public const float Duration = 8f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("blizzard", "暴风雪",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private const float Tau = PxWeatherLib.Tau;

        private sealed class Layer
        {
            public int N;
            public int M0, M1;
            public float L0, L1, Drop0, Drop1;
            public int[] Col;
            public bool Near;
        }

        private static readonly Layer[] Layers =
        {
            new Layer { N = 240, M0 = 3, M1 = 4, L0 = 2,  L1 = 4,  Drop0 = 10, Drop1 = 40, Col = new[] { 3, 4, 5 } },
            new Layer { N = 130, M0 = 4, M1 = 5, L0 = 5,  L1 = 8,  Drop0 = 20, Drop1 = 60, Col = new[] { 4, 5, 6 } },
            new Layer { N = 34,  M0 = 6, M1 = 7, L0 = 10, L1 = 16, Drop0 = 30, Drop1 = 70, Col = new[] { 4, 6, 7 }, Near = true },
        };

        private readonly uint[] _C;
        private readonly int _s;
        private readonly float[] _gx = new float[320];
        private readonly float[] _wv = new float[320];
        private float _t;

        public PxBlizzard() : this(null, 9) { }
        public PxBlizzard(uint[] palette = null, int seed = 9)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#0d111f"), PxColor.Hex("#182035"), PxColor.Hex("#27324d"),
                PxColor.Hex("#3e4d6e"), PxColor.Hex("#64779c"), PxColor.Hex("#9cb0d0"),
                PxColor.Hex("#d8e4f6"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private float GustAt(float x, float t)
        {
            return 0.5f + 0.5f * (float)Math.Sin(Tau * ((x + 160f) / 400f - (2f * t) / D) + 0.8f);
        }

        private float Bank(float x)
        {
            return -2f + 1.2f * (float)Math.Sin(x * 0.05f + 2f) + 0.8f * (float)Math.Sin(x * 0.15f + 1f);
        }

        private static readonly int[] Cells = { 4, 8, 16, 32 };

        private void Sheets(PxPainter p, bool near)
        {
            var F = new PxWeatherLib.Field(_s * 3 + 7 + (near ? 1 : 0), 256, 128, Cells);
            float shift = 256f * (near ? 3 : 2) * _t / D;
            uint c = near ? _C[6] : _C[5];
            float y0 = near ? -110f : -170f;
            uint haze = PxColor.Mix(_C[2], _C[3], 0.5f);
            float sy = near ? 4.5f : 3.2f, th = near ? 0.58f : 0.54f;
            for (int i = 0; i < 320; i++)
            {
                _gx[i] = GustAt(i - 160f + 0.5f, _t);
                _wv[i] = 5f * (float)Math.Sin((i - 160f) * 0.021f - Tau * _t / D + (near ? 2f : 0f));
            }
            var B = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Rows(p, B, y0, 4f, (y, R) =>
            {
                float fade = near ? PxMath.Smooth(-110f, -40f, y) : 1f;
                for (int i = 0; i < 320; i++)
                {
                    float g = _gx[i];
                    float n = F.Sample((i - 160f) * 0.16f - shift, (y + _wv[i]) * sy + 40f);
                    float d = (n - th) * 2.2f * (0.35f + g) * fade;
                    if (near)
                    {
                        if (d <= 0.02f) continue;
                        R.C[i] = c;
                        R.A[i] = Math.Min(0.5f, d);
                    }
                    else
                    {
                        R.C[i] = d > 0.08f ? c : haze;
                        R.A[i] = 0.3f + 0.12f * g + Math.Min(0.42f, Math.Max(0f, d));
                    }
                    R.B[i] = 1;
                    if (d > 0.05f) { R.L[i] = _C[5]; R.K[i] = d * 0.08f; }
                }
            });
        }

        private void Streaks(PxPainter p, int L)
        {
            var Ly = Layers[L];
            int sd = _s * 17 + L;
            uint c0 = _C[Ly.Col[0]], c1 = _C[Ly.Col[1]], c2 = _C[Ly.Col[2]];
            PxWeatherLib.Trips(_t, D, Ly.N, sd, Ly.M0, Ly.M1, (u, k, m, i) =>
            {
                int j = PxMath.WrapInt(k, m);
                float R(int n) => PxMath.Rand(sd, i, j, n);
                float drop = Ly.Drop0 + R(3) * (Ly.Drop1 - Ly.Drop0);
                float x = -190f + 380f * u;
                float y = -178f + R(1) * 182f + drop * u + 3f * (float)Math.Sin(u * Tau * (1 + R(5)) + R(6) * 6f);
                if (y > Bank(x) - 1f) return;
                float g = GustAt(x, _t);
                if (!Ly.Near && R(7) > 0.45f + 0.75f * g) return;
                float len = (Ly.L0 + R(2) * (Ly.L1 - Ly.L0)) * (0.7f + 0.6f * g);
                float dx = 380f / (D / m), dy = drop / (D / m);
                float l = (float)Math.Sqrt(dx * dx + dy * dy);
                float ux = dx / l, uy = dy / l;
                p.Line(x - ux * len, y - uy * len, x - ux * len * 0.45f, y - uy * len * 0.45f,
                    (v) => c0, (v) => 0.3f + 0.7f * v);
                p.Line(x - ux * len * 0.45f, y - uy * len * 0.45f, x - ux * len, y - uy * len, c1);
                p.Px(x, y, g > 0.6f && Ly.Near ? PxColor.White : c2);
                if (Ly.Near) p.Glow(x, y, 5f, _C[5], 0.12f + 0.12f * g);
            });
        }

        private void Ground(PxPainter p)
        {
            var F = new PxWeatherLib.Field(_s * 5 + 1, 256, 128, Cells);
            float shift = 256f * 4f * _t / D;
            for (int i = 0; i < 320; i++)
            {
                _gx[i] = GustAt(i - 160f + 0.5f, _t);
                _wv[i] = Bank(i - 160f + 0.5f);
            }
            var B = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Rows(p, B, -16f, 9f, (y, R) =>
            {
                for (int i = 0; i < 320; i++)
                {
                    float x = i - 160f + 0.5f, top = _wv[i], d = y - top;
                    if (d >= 0f)
                    {
                        R.C[i] = d < 1f ? PxColor.White : d < 2f ? _C[6] : d < 4f ? _C[5] : _C[4];
                        if (d < 1f) { R.L[i] = _C[6]; R.K[i] = 0.1f; }
                        continue;
                    }
                    if (y < -14f) continue;
                    float n = F.Sample(x * 0.5f - shift, y * 3f + 9f);
                    float s = (n - 0.5f) * 3f * PxMath.Smooth(-14f, -1f, y) * (0.4f + _gx[i]);
                    if (s > 0.02f) { R.C[i] = _C[6]; R.A[i] = Math.Min(0.55f, s); R.B[i] = 1; }
                }
            });
            PxWeatherLib.Trips(_t, D, 40, _s * 23, 8, 10, (u, k, m, i) =>
            {
                int j = PxMath.WrapInt(k, m);
                float x = -175f + 350f * u;
                float y = Bank(x) - 1f - PxMath.Rand(_s, i, j, 1) * 6f * Math.Abs((float)Math.Sin(u * 9f + i));
                p.Px(x, y, PxMath.Rand(_s, i, j, 2) < 0.5f ? PxColor.White : _C[6]);
                p.Px(x - 1, y, _C[5]);
            });
        }

        public void DrawBack(PxPainter p)
        {
            Sheets(p, false);
            Streaks(p, 0);
            Streaks(p, 1);
            Ground(p);
        }

        public void Draw(PxPainter p)
        {
            Sheets(p, true);
            Streaks(p, 2);
        }
    }
}
