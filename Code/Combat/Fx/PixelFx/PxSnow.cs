using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雪（上游 src/fx/weather/snow.js 的移植）：三层雪粒各以速度飘落并随风摆，远景小点、中景雪片、
    /// 近景六臂晶雪旋转发光；落定在闪光雪脊上片刻后消融。320×180、原点 (160,170)、时长 12s 循环。
    /// 飘雪配方改编自 Sprite Fusion 开源雪（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSnow : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 170;
        public const float Duration = 12f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("snow", "降雪",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private static readonly int[,] Axis = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
        private static readonly int[,] Diag = { { 1, 1 }, { -1, -1 }, { 1, -1 }, { -1, 1 } };

        private sealed class LayerCfg
        {
            public int N, M0, M1;
            public float Air, Wind, Gust;
            public float Sw0, Sw1;
        }

        private static readonly LayerCfg[] Layers =
        {
            new LayerCfg { N = 230, M0 = 1, M1 = 2, Air = 1f,    Sw0 = 1, Sw1 = 3, Wind = 3, Gust = 0.4f },
            new LayerCfg { N = 140, M0 = 2, M1 = 3, Air = 0.8f,  Sw0 = 3, Sw1 = 7, Wind = 6, Gust = 0.7f },
            new LayerCfg { N = 24,  M0 = 2, M1 = 3, Air = 0.74f, Sw0 = 8, Sw1 = 15, Wind = 9, Gust = 1f },
        };

        private readonly uint[] _C;
        private readonly int _s;
        private float _t;

        public PxSnow() : this(null, 6) { }

        public PxSnow(uint[] palette = null, int seed = 6)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#0c1020"), PxColor.Hex("#161d36"), PxColor.Hex("#24304f"),
                PxColor.Hex("#3a4a72"), PxColor.Hex("#5f74a3"), PxColor.Hex("#93abd6"),
                PxColor.Hex("#cfe0fa"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private float Bank(float x)
        {
            return -3f + 1.6f * (float)Math.Sin(x * 0.045f + 1.3f)
                 + 1.1f * (float)Math.Sin(x * 0.12f + 0.4f)
                 + 0.6f * (float)Math.Sin(x * 0.31f + 2f);
        }

        private float Gust(float t)
        {
            return 10f * (float)Math.Sin(PxWeatherLib.Tau * t / D + 0.6f)
                 + 4f * (float)Math.Sin(PxWeatherLib.Tau * 2f * t / D + 2.1f);
        }

        private void Crystal(PxPainter p, float x, float y, int r, int turn)
        {
            int X = (int)Math.Round(x), Y = (int)Math.Round(y);
            var longA = turn == 1 ? Diag : Axis;
            var shortA = turn == 1 ? Axis : Diag;
            int R = turn == 1 ? r - 1 : r;
            for (int a = 0; a < 4; a++)
            {
                int dx = longA[a, 0], dy = longA[a, 1];
                for (int d = 1; d <= R; d++)
                    p.Px(X + dx * d, Y + dy * d, d == R ? PxColor.White : _C[6]);
                int[] nubs = turn == 1
                    ? (R >= 3 ? new[] { R - 1 } : new int[0])
                    : R >= 5 ? new[] { R - 1, R - 2 } : R >= 4 ? new[] { R - 1 } : new int[0];
                foreach (int n in nubs)
                {
                    int ox = turn == 1 ? dx : dy;
                    int oy = turn == 1 ? -dy : -dx;
                    p.Px(X + dx * n + (turn == 1 ? 0 : ox), Y + dy * n + oy, _C[4]);
                    p.Px(X + dx * n + (turn == 1 ? -dx : -ox) + (turn == 1 ? dx : 0),
                         Y + dy * n - oy, _C[4]);
                }
            }
            for (int a = 0; a < 4; a++)
            {
                int dx = shortA[a, 0], dy = shortA[a, 1];
                int lim = turn == 1 ? 1 : Math.Max(1, R / 2);
                for (int d = 1; d <= lim; d++)
                    p.Px(X + dx * d, Y + dy * d, d == 1 ? _C[6] : _C[5]);
            }
            p.Px(X, Y, PxColor.White);
            p.Glow(X + 0.5f, Y + 0.5f, r * 2.5f + 5f, _C[5], 0.13f);
            p.Light(X, Y, _C[6], 0.4f);
        }

        private void Layer(PxPainter p, int L)
        {
            var Ly = Layers[L];
            int sd = _s * 13 + L;
            PxWeatherLib.Trips(_t, D, Ly.N, sd, Ly.M0, Ly.M1, (u, k, m, i) =>
            {
                int j = PxMath.WrapInt(k, m);
                float dur = D / m;
                float R(int n) => PxMath.Rand(sd, i, j, n);
                float tf = dur * Ly.Air;
                float age = Math.Min(u * dur, tf);
                float sw = Ly.Sw0 + R(3) * (Ly.Sw1 - Ly.Sw0);
                float f = 0.25f + R(4) * 0.35f;
                float ph = R(5) * PxWeatherLib.Tau;
                float XAt(float a) => -175f + R(2) * 350f + Ly.Wind * a
                    + (Gust(_t - u * dur + a) - Gust(_t - u * dur)) * Ly.Gust
                    + sw * (float)Math.Sin(PxWeatherLib.Tau * f * a + ph);
                float x = XAt(age), xl = XAt(tf);
                float y0 = -176f;
                float y1 = L != 0 ? Bank(xl) - 0.5f : -110f + R(1) * 106f;
                float y = y0 + (y1 - y0) * (age / tf);
                float rest = u * dur - tf;

                if (L == 0)
                {
                    float a = Math.Min(1f, (1f - u) * 6f);
                    p.Dot(x, y, R(6) < 0.5f ? _C[4] : _C[5], a);
                    return;
                }
                float fade = rest > 0 ? 1f - rest / (dur - tf) : 1f;
                if (L == 1)
                {
                    bool big = R(6) < 0.3f;
                    if (rest > 0) { p.Dot(xl, y1, _C[7], fade * 0.9f); return; }
                    p.Px(x, y, big ? PxColor.White : _C[7]);
                    if (big)
                    {
                        for (int a = 0; a < 4; a++) p.Px(x + Axis[a, 0], y + Axis[a, 1], _C[5]);
                    }
                    else
                    {
                        p.Px(x + 1, y, _C[6]);
                        p.Px(x, y + 1, _C[6]);
                        p.Px(x + 1, y + 1, _C[5]);
                    }
                    return;
                }
                int r = R(6) < 0.4f ? 3 : R(6) < 0.8f ? 4 : 5;
                float spin = 1.5f + R(7) * 2.5f;
                if (rest > 0)
                {
                    p.Dot(xl - 1, y1, _C[6], fade);
                    p.Dot(xl, y1, PxColor.White, fade);
                    p.Dot(xl + 1, y1, _C[6], fade);
                    p.Glow(xl, y1, 5f, _C[5], 0.25f * fade);
                    return;
                }
                Crystal(p, x, y, r, (int)Math.Floor(age * spin + R(8) * 2) % 2);
            });
        }

        private void Drift(PxPainter p)
        {
            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Pass(p, box, -7f, 9f, (x, y, o) =>
            {
                float top = Bank(x), d = y - top;
                if (d < 0) return;
                o.C = d < 1 ? PxColor.White : d < 2 ? _C[7] : d < 3.5f ? _C[6] : d < 6 ? _C[5] : _C[4];
                if (d < 1) { o.L = _C[6]; o.K = 0.12f; }
            });
            for (int i = 0; i < 18; i++)
            {
                float x = -156f + PxMath.Rand(_s, i, 81) * 312f;
                int c = 1 + (int)Math.Floor(PxMath.Rand(_s, i, 82) * 3);
                float tw = (float)Math.Sin(PxWeatherLib.Tau * c * _t / D + PxMath.Rand(_s, i, 83) * PxWeatherLib.Tau);
                if (tw < 0.55f) continue;
                float y = (float)Math.Ceiling(Bank(x)) + (float)Math.Floor(PxMath.Rand(_s, i, 84) * 3);
                float k = (tw - 0.55f) / 0.45f;
                p.Px(x, y, PxColor.White);
                if (k > 0.5f)
                    for (int a = 0; a < 3; a++) p.Px(x + Axis[a, 0], y + Axis[a, 1], _C[6]);
                p.Glow(x + 0.5f, y + 0.5f, 6f, _C[6], 0.35f * k);
            }
        }

        public void DrawBack(PxPainter p)
        {
            uint haze = PxColor.Mix(_C[1], _C[2], 0.4f);
            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Pass(p, box, -170f, 9f, (x, y, o) =>
            {
                o.C = haze;
                o.A = 0.26f + 0.22f * PxMath.Smooth(-170f, 0f, y);
                o.B = 1;
            });
            Layer(p, 0);
            Drift(p);
            Layer(p, 1);
        }

        public void Draw(PxPainter p)
        {
            Layer(p, 2);
        }
    }
}
