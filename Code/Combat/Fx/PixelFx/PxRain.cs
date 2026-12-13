using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雨（上游 src/fx/weather/rain.js 的移植）：四层斜雨，远景空中变淡、近景落地溅起 crown 与水洼涟漪，
    /// 贴地一层薄雾。320×180、原点 (160,170)、时长 8s 循环。
    /// 雨落配方改编自 Sprite Fusion 开源雨（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxRain : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 170;
        public const float Duration = 8f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("rain", "降雨",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private const float SLANT = -0.2f;
        private static readonly float Ux = SLANT / (float)Math.Sqrt(SLANT * SLANT + 1);
        private static readonly float Uy = 1f / (float)Math.Sqrt(SLANT * SLANT + 1);

        private sealed class LayerCfg
        {
            public int N, M0, M1, Len;
            public int C0, C1, C2;
            public bool HasZ;
            public float Z0, Z1, Size0, Size1, Stop0, Stop1;
            public bool Near;
        }

        private static readonly LayerCfg[] Layers =
        {
            new LayerCfg { N = 200, M0 = 10, M1 = 13, Len = 2,  C0 = 2, C1 = 2, C2 = 3, HasZ = false, Stop0 = -80, Stop1 = -6 },
            new LayerCfg { N = 150, M0 = 14, M1 = 17, Len = 4,  C0 = 2, C1 = 3, C2 = 4, HasZ = false, Stop0 = -45, Stop1 = -2 },
            new LayerCfg { N = 96,  M0 = 19, M1 = 23, Len = 7,  C0 = 3, C1 = 4, C2 = 5, HasZ = true,  Z0 = 0, Z1 = 1.4f, Size0 = 0.15f, Size1 = 0.4f },
            new LayerCfg { N = 42,   M0 = 25, M1 = 29, Len = 13, C0 = 3, C1 = 5, C2 = 7, HasZ = true,  Z0 = 2, Z1 = 6.5f, Size0 = 0.6f, Size1 = 1f, Near = true },
        };

        private sealed class Pool { public float X0, X1; public int Y; }

        private readonly uint[] _C;
        private readonly int _s;
        private List<Pool> _pools;
        private float _t;

        public PxRain() : this(null, 4) { }

        public PxRain(uint[] palette = null, int seed = 4)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#0e1322"), PxColor.Hex("#1a2440"), PxColor.Hex("#283a5e"),
                PxColor.Hex("#3a5482"), PxColor.Hex("#5674a8"), PxColor.Hex("#84a6d6"),
                PxColor.Hex("#c0dcf8"), PxColor.Hex("#f2f8ff")
            };
            _C = PxColor.Fit(pal, 8);
            _s = seed;
            _pools = BuildPools();
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private List<Pool> BuildPools()
        {
            var list = new List<Pool>();
            for (int i = 0; i < 5; i++)
            {
                float x = -150f + i * 66f + PxMath.Rand(_s, i, 61) * 30f;
                float w = 16f + PxMath.Rand(_s, i, 63) * 26f;
                list.Add(new Pool { X0 = x, X1 = x + w, Y = 3 + (int)Math.Floor(PxMath.Rand(_s, i, 62) * 3) });
            }
            return list;
        }

        private Pool PoolAt(float x, float y)
        {
            foreach (var p in _pools)
                if (x >= p.X0 + 2 && x <= p.X1 - 2 && Math.Abs(y - p.Y) < 1.5f) return p;
            return null;
        }

        private void Rings(PxPainter q, float x, Pool pool, float age)
        {
            int X = (int)Math.Round(x), y = pool.Y;
            if (age < 0.05f) q.Px(X, y, _C[7]);
            for (int r = 0; r < 2; r++)
            {
                float a = age - r * 0.16f, u = a / 0.5f;
                if (u <= 0 || u >= 1) continue;
                int w = (int)Math.Round(1 + 7 * (float)Math.Sqrt(u));
                uint c = u < 0.4f && r == 0 ? _C[6] : _C[5];
                for (int s = -1; s <= 1; s += 2)
                    for (int d = 0; d < (u < 0.6f ? 2 : 1); d++)
                    {
                        int px = X + s * (w - d);
                        if (px > pool.X0 && px < pool.X1) q.Px(px, y, c);
                    }
            }
        }

        private void Layer(PxPainter q, int L)
        {
            var Ly = Layers[L];
            int sd = _s * 11 + L;
            uint c0 = _C[Ly.C0], c1 = _C[Ly.C1], c2 = _C[Ly.C2];
            float len = Ly.Len;
            int n = (int)Math.Round(Ly.N * 1f);
            var G = new PxWeatherLib.Field(_s + 21, 256, 128, new[] { 4, 8, 16 });
            float sweep = (256f * _t) / D;
            PxWeatherLib.Trips(_t, D, n, sd, Ly.M0, Ly.M1, (u, k, m, i) =>
            {
                int j = PxMath.WrapInt(k, m);
                float R(int nn) => PxMath.Rand(sd, i, j, nn);
                if (L < 2 && R(7) > 0.35f + 1.3f * (G.Sample((-166f + R(2) * 332f) * 0.8f + sweep, 9 + L * 40) - 0.32f)) return;
                float end = Ly.HasZ ? Ly.Z0 + R(1) * (Ly.Z1 - Ly.Z0) : Ly.Stop0 + R(1) * (Ly.Stop1 - Ly.Stop0);
                float y0 = -172f - len, y = y0 + (end - y0) * u;
                float x = -166f + R(2) * 332f - (end - y) * SLANT;
                float a = Ly.HasZ ? 1f : Math.Min(1f, (1 - u) * 5f);
                if (len <= 2)
                {
                    q.Dot(x, y, c2, a);
                    q.Dot(x - Ux, y - Uy, c1, a * 0.8f);
                }
                else
                {
                    q.Line(x - Ux * len, y - Uy * len, x - Ux * len * 0.45f, y - Uy * len * 0.45f, c0, a * 0.35f);
                    q.Line(x - Ux * len * 0.45f, y - Uy * len * 0.45f, x - Ux, y - Uy, c1, a);
                    q.Dot(x, y, c2, a);
                }
                if (Ly.Near) q.Glow(x, y - 2, 4f, _C[5], 0.12f);
                if (!Ly.HasZ) return;

                float dur = D / m;
                for (int back = 1; back < 4; back++)
                {
                    float age = u * dur + (back - 1) * dur;
                    if (age > 0.7f) break;
                    int jp = PxMath.WrapInt(k - back, m);
                    float z = Ly.Z0 + PxMath.Rand(sd, i, jp, 1) * (Ly.Z1 - Ly.Z0);
                    float xp = -166f + PxMath.Rand(sd, i, jp, 2) * 332f;
                    if (PxMath.Rand(sd, i, jp, 5) > (Ly.Near ? 1f : 0.7f)) continue;
                    float size = Ly.Size0 + ((z - Ly.Z0) / (Ly.Z1 - Ly.Z0)) * (Ly.Size1 - Ly.Size0);
                    var pool = Ly.Near ? PoolAt(xp, z) : null;
                    if (pool != null) Rings(q, xp, pool, age);
                    else
                    {
                        var col = (_C[6], _C[4], PxColor.White);
                        if (PxWeatherLib.Crown(q, xp, z, age, size, col, PxMath.Rand(sd, i, jp, 4)) && Ly.Near && age < 0.1f)
                            q.Glow(xp, z - 1, 5f, _C[5], 0.3f * (1 - age / 0.1f));
                    }
                }
            });
        }

        private void Floor(PxPainter q)
        {
            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Pass(q, box, 0f, 9.5f, (x, y, o) =>
            {
                if (y < 1) { o.C = _C[4]; o.L = _C[5]; o.K = 0.08f; return; }
                if (y < 2) { o.C = _C[1]; return; }
                o.C = _C[0]; o.A = 0.55f; o.B = 1;
                foreach (var p in _pools)
                {
                    if (x >= p.X0 && x < p.X1 && (int)Math.Floor(y) == p.Y)
                    {
                        bool edge = x < p.X0 + 2 || x >= p.X1 - 2;
                        o.C = edge ? _C[3] : _C[4];
                        o.A = 1f; o.B = 0;
                        o.L = _C[5]; o.K = 0.06f;
                    }
                }
            });
            for (int i = 0; i < _pools.Count; i++)
            {
                var p = _pools[i];
                float gx = (float)Math.Round(p.X0 + 3 + (p.X1 - p.X0 - 6) * (0.5f + 0.5f * (float)Math.Sin(PxWeatherLib.Tau * _t / D + i * 1.9f)));
                q.Px(gx, p.Y, _C[6]);
                q.Glow(gx, p.Y, 4f, _C[5], 0.2f);
            }
        }

        private void Mist(PxPainter p)
        {
            var M = new PxWeatherLib.Field(_s + 9, 256, 128, new[] { 4, 8, 16, 32 });
            float drift = (256f * _t) / D;
            uint crest = PxColor.Mix(_C[4], _C[5], 0.5f);
            float Dens(float x, float y)
            {
                float prof = PxMath.Smooth(-22f, -4f, y) * (1 - PxMath.Smooth(7f, 10f, y));
                return prof * (0.62f + (M.Sample(x * 0.45f + drift, y * 4 + 30) - 0.5f) * 2);
            }
            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Pass(p, box, -20f, 9f, (x, y, o) =>
            {
                float d = Dens(x, y);
                if (d < 0.28f) return;
                float th = PxWeatherLib.Bayer((int)x, (int)y) * 0.06f;
                o.B = 1;
                if (d > 0.46f + th && Dens(x, y - 1) < 0.43f) { o.C = crest; o.A = 0.5f; }
                else { o.C = d > 0.58f + th ? _C[4] : _C[3]; o.A = PxMath.Clamp((d - 0.28f) * 1.6f) * 0.5f; }
                o.L = _C[4];
                o.K = (d - 0.3f) * 0.1f;
            });
        }

        public void DrawBack(PxPainter p)
        {
            uint haze = PxColor.Mix(_C[0], _C[1], 0.6f);
            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Pass(p, box, -170f, -0.5f, (x, y, o) =>
            {
                o.C = haze;
                o.A = 0.3f + 0.26f * PxMath.Smooth(-170f, 0f, y);
                o.B = 1;
            });
            Floor(p);
            for (int L = 0; L < 3; L++) Layer(p, L);
            Mist(p);
        }

        public void Draw(PxPainter p)
        {
            Layer(p, 3);
        }
    }
}
