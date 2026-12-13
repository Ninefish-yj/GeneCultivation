using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 萤火虫（上游 src/fx/weather/fireflies.js 的移植）：夜草地上 32 只萤火虫分三深度游走，
    /// 各自节律明灭、拖光、点亮草尖；近处虫体带暗身、振翅与灯笼。320×180、原点 (160,170)、时长 12s 循环。
    /// 萤火虫配方改编自 Sprite Fusion 开源成品（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFireflies : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 170;
        public const float Duration = 12f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fireflies", "萤火虫",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;

        private sealed class Fly
        {
            public int I, Depth;
            public float Glow;
            public float Cx, Cy, Ax, Ay, N1, N2, Ph1, Ph2, K;
        }

        private readonly uint[] _C;
        private readonly uint[] _G;
        private readonly int _s;
        private float _t;

        public PxFireflies() : this(null, null, 2) { }

        public PxFireflies(uint[] palette = null, uint[] grass = null, int seed = 2)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#2a3a10"), PxColor.Hex("#5a7a1a"), PxColor.Hex("#9ad02a"),
                PxColor.Hex("#d6ff5a"), PxColor.Hex("#f4ffb8"), PxColor.Hex("#ffffff")
            };
            var gr = grass ?? new[]
            {
                PxColor.Hex("#070f0b"), PxColor.Hex("#0c1a12"), PxColor.Hex("#13281a"),
                PxColor.Hex("#1d3a24"), PxColor.Hex("#2b5232"), PxColor.Hex("#3f6e40")
            };
            _C = PxColor.Fit(pal, 6);
            _G = PxColor.Fit(gr, 6);
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private static float Pulse(float v)
        {
            return v < 0.06f ? v / 0.06f : v < 0.14f ? 1f : v < 0.4f ? 1f - (v - 0.14f) / 0.26f : 0f;
        }

        private Fly BuildFly(int i)
        {
            Fly f = new Fly { I = i };
            int seed = _s;
            float R(int n) => PxMath.Rand(seed, i, n);
            f.Depth = i < 14 ? 0 : i < 26 ? 1 : 2;
            f.K = new[] { 0.5f, 0.8f, 1f }[f.Depth];
            f.Cx = -150f + R(1) * 300f;
            f.Cy = -16f - R(2) * (f.Depth == 2 ? 70f : 130f);
            f.Ax = (14f + R(3) * 26f) * f.K;
            f.Ay = (8f + R(4) * 14f) * f.K;
            f.N1 = 1f + (int)Math.Floor(R(5) * 2f);
            f.N2 = 1f + (int)Math.Floor(R(6) * 3f);
            f.Ph1 = R(7) * PxWeatherLib.Tau;
            f.Ph2 = R(8) * PxWeatherLib.Tau;
            float per = D / (3f + (int)Math.Floor(R(9) * 4f));
            float u = PxMath.Wrap(_t / per + R(10), 1f);
            bool two = R(11) < 0.35f;
            f.Glow = Math.Max(Pulse(u), two ? Pulse(u - 0.22f) * 0.8f : 0f);
            return f;
        }

        private void Pos(Fly f, float tt, out float x, out float y)
        {
            int sd = f.I * 3;
            x = f.Cx + f.Ax * (float)Math.Sin(PxWeatherLib.Tau * f.N1 * tt / D + f.Ph1)
                + 10f * f.K * PxWeatherLib.LoopNoise(tt / D, 1.5f, sd);
            y = f.Cy + f.Ay * (float)Math.Sin(PxWeatherLib.Tau * f.N2 * tt / D + f.Ph2)
                + 6f * f.K * PxWeatherLib.LoopNoise(tt / D, 1.5f, sd + 1);
        }

        private List<Fly> Flies()
        {
            var list = new List<Fly>(32);
            for (int i = 0; i < 32; i++) list.Add(BuildFly(i));
            return list;
        }

        private void Firefly(PxPainter p, Fly f)
        {
            Pos(f, _t, out float x, out float y);
            float g = f.Glow;
            int X = (int)Math.Round(x), Y = (int)Math.Round(y);
            if (f.Depth == 0)
            {
                if (g < 0.08f) return;
                p.Dot(X, Y, g > 0.6f ? _C[4] : _C[3], Math.Min(1f, g * 1.6f));
                p.Glow(x, y, 6f, _C[2], 0.45f * g);
                return;
            }
            if (g > 0.3f)
            {
                for (int j = 1; j <= 4; j++)
                {
                    Pos(f, _t - j * 0.05f, out float tx, out float ty);
                    p.Dot(tx, ty, _C[2], (g - 0.3f) * (1f - j / 5f) * 1.3f);
                }
            }
            if (f.Depth == 1)
            {
                p.Px(X, Y, g > 0.5f ? _C[5] : g > 0.15f ? _C[3] : _C[1]);
                if (g > 0.4f) p.Px(X, Y + 1, _C[2]);
                p.Glow(x, y, 9f, _C[2], 0.5f * g);
                p.Glow(x, y, 3f, _C[4], 0.5f * g);
                return;
            }
            Pos(f, _t + 0.05f, out float nx, out _);
            int dir = nx >= x ? 1 : -1;
            int beat = (int)Math.Floor(_t * 30f) % 2;
            p.Px(X + dir, Y, _C[0]);
            p.Px(X + dir * 2, Y, _C[0]);
            uint wing = PxColor.Mix(_C[1], PxColor.White, 0.4f);
            p.Dot(X, Y - 1 - beat, wing, 0.7f);
            p.Dot(X + dir, Y - 1 - beat, wing, 0.7f);
            p.Px(X, Y, g > 0.3f ? _C[5] : _C[1]);
            p.Px(X - dir, Y, g > 0.5f ? _C[4] : g > 0.15f ? _C[3] : _C[1]);
            if (g > 0.6f) p.Px(X - dir, Y + 1, _C[3]);
            if (g > 0.7f)
            {
                int[][] off = { new[] { 0, -2 }, new[] { 0, 2 }, new[] { -2, 0 }, new[] { 2, 0 } };
                foreach (var q in off) p.Dot(X - dir + q[0], Y + q[1], _C[3], (g - 0.7f) * 3f);
            }
            p.Glow(x, y, 28f, _C[2], 0.45f * g);
            p.Glow(x, y, 10f, _C[4], 0.5f * g);
            p.Glow(x, y, 4f, _C[5], 0.5f * g);
        }

        private void Grass(PxPainter p, List<Fly> flies, bool front)
        {
            var lit = new List<float[]>();
            foreach (var f in flies)
            {
                if (f.Glow > 0.25f && f.Depth > 0)
                {
                    Pos(f, _t, out float lx, out float ly);
                    lit.Add(new[] { lx, ly, f.Glow });
                }
            }
            int n = front ? 150 : 230;
            int sd = _s * 3 + (front ? 1 : 0);
            for (int i = 0; i < n; i++)
            {
                float R(int k) => PxMath.Rand(sd, i, k);
                float x = -162f + (i + R(1)) * (324f / n);
                float h = (front ? 4f : 5f) + R(2) * (front ? 8f : 11f) + (R(3) < 0.1f ? 6f : 0f);
                float baseY = (front ? 9f : 2f) - R(4) * 3f;
                float sway = (1.2f + R(5)) * (float)Math.Sin(PxWeatherLib.Tau * 2 * _t / D - x * 0.03f + R(6))
                             + 0.6f * (float)Math.Sin(PxWeatherLib.Tau * 5 * _t / D + x * 0.07f);
                int tone = front ? 1 + (int)Math.Floor(R(7) * 3f) : 1 + (int)Math.Floor(R(7) * 2f);
                float tipLight = 0f;
                foreach (var q in lit)
                {
                    float d = (float)Math.Sqrt((q[0] - (x + sway)) * (q[0] - (x + sway)) + (q[1] - (baseY - h)) * (q[1] - (baseY - h)));
                    if (d < 28f) tipLight = Math.Max(tipLight, q[2] * (1f - d / 28f));
                }
                for (int r = 0; r < h; r++)
                {
                    float u = r / h;
                    uint c = u > 0.8f && tipLight > 0.2f
                        ? (tipLight > 0.55f && u > 0.9f ? _C[3] : _C[2])
                        : u > 0.7f ? _G[Math.Min(5, tone + 1)] : _G[tone];
                    p.Px(x + sway * u * u, baseY - r, c);
                }
                if (R(8) < 0.07f)
                {
                    float sx = x + sway, sy = baseY - h;
                    p.Px(sx, sy - 1, tipLight > 0.2f ? _C[3] : _G[5]);
                    p.Px(sx - 1, sy, _G[4]);
                    p.Px(sx + 1, sy, _G[4]);
                }
            }
        }

        public void DrawBack(PxPainter p)
        {
            var B = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Rows(p, B, -170f, 9f, (y, R) =>
            {
                float k = (y + 170f) / 180f;
                R.FillC(PxColor.Mix(_G[0], _G[1], k));
                R.FillA(0.48f + 0.14f * k);
                R.FillB(1);
            });
            var flies = Flies();
            Grass(p, flies, false);
            foreach (var f in flies) if (f.Depth < 2) Firefly(p, f);
        }

        public void Draw(PxPainter p)
        {
            var flies = Flies();
            Grass(p, flies, true);
            foreach (var f in flies) if (f.Depth == 2) Firefly(p, f);
        }
    }
}
