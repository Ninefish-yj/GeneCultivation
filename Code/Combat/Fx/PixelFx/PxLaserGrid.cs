using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 激光栅（上游 src/fx/scifi/laser-grid.js 移植）：两根钢立柱之间红色光束滑动、交错，尘雾只在被光束扫过时亮起，
    /// 地面扫线灼出光点并溅出火花。128×84、原点 (64, 76)、时长 3s 循环、30fps、地面底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxLaserGrid : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 84;
        public const int FrameOx = 64;
        public const int FrameOy = 76;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("laser-grid", "激光栅",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float PX = 48f, TOP = -64f, IN = PX - 4f;
        private static readonly float[][] SLIDE =
        {
            new[] { -14f, 8f, 1f, 0f }, new[] { -31f, 12f, 2f, 1.3f }, new[] { -48f, 9f, 1f, 3.6f },
        };

        private readonly uint[] _C;
        private readonly uint[] _H;
        private readonly PxGhosts _ghosts;
        private readonly int _seed;
        private float _t;

        public PxLaserGrid() : this(null, 31) { }

        public PxLaserGrid(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1a0408"), PxColor.Hex("#4a0a12"), PxColor.Hex("#8a1020"), PxColor.Hex("#d01c2a"),
                PxColor.Hex("#ff4a4a"), PxColor.Hex("#ff9a90"), PxColor.Hex("#ffe4e0"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _H = PxColor.Fit(new[]
            {
                PxColor.Hex("#0e0d14"), PxColor.Hex("#1e1c27"), PxColor.Hex("#312e3e"), PxColor.Hex("#4b4759"),
                PxColor.Hex("#6f6a82"), PxColor.Hex("#9d98b0")
            }, 6);
            _seed = seed;

            _ghosts = new PxGhosts(Duration, ground: x => 0f,
                box: (x, y) => x >= -62f && x <= 62f && y >= -80f && y <= 7f,
                sparks: new[] { PxColor.White, _C[6], _C[4], _C[3] });

            var rn = PxScifiLib.RngOf(seed);
            for (int i = 0; i < 36; i++)
            {
                float tb = (i / 36f) * Duration + rn.Range(0f, 0.05f);
                float s = i % 2 == 0 ? -1f : 1f;
                float x = SweepX(tb, s);
                float dir = Math.Sign(SweepX(tb + 0.02f, s) - x);
                if (dir == 0f) dir = 1f;
                float a = -PxMath.PI / 2f - dir * rn.Range(0.2f, 1.1f);
                _ghosts.Add(tb, PxKind.Spark, x, -1f,
                    (float)Math.Cos(a) * rn.Range(50f, 140f), (float)Math.Sin(a) * rn.Range(50f, 140f),
                    rn.Range(0.2f, 0.45f));
                if (i % 4 == 0)
                    _ghosts.Add(tb, PxKind.Smoke, x, -2f, rn.Range(-4f, 4f), -rn.Range(6f, 14f),
                        rn.Range(0.8f, 1.2f), PxColor.Hex("#3a2a30"), rn.Range(1.6f, 2.4f));
            }
        }

        private float SweepX(float t, float s)
        {
            float inner = 0.5f - 0.5f * (float)Math.Cos(PxMath.TAU * (t / Duration) + (s > 0f ? 0f : 1.9f));
            return s * (34f - 68f * inner);
        }

        private static float SlideY(float t, float[] b)
        {
            return b[0] + b[1] * (float)Math.Sin(PxMath.TAU * b[2] * (t / Duration) + b[3]);
        }

        private List<float[]> Beams()
        {
            var outp = new List<float[]>();
            foreach (var b in SLIDE) outp.Add(new[] { -IN, SlideY(_t, b), IN, SlideY(_t, b) });
            foreach (var s in new[] { -1f, 1f }) outp.Add(new[] { s * IN, TOP + 6f, SweepX(_t, s), 0f });
            return outp;
        }

        private static float Near(float[] b, float x, float y)
        {
            float dx = b[2] - b[0], dy = b[3] - b[1];
            float u = PxMath.Clamp(((x - b[0]) * dx + (y - b[1]) * dy) / (dx * dx + dy * dy));
            float ex = b[0] + dx * u - x, ey = b[1] + dy * u - y;
            return (float)Math.Sqrt(ex * ex + ey * ey);
        }

        private static float[] Cross(float[] a, float[] b)
        {
            float d = (a[0] - a[1]) * (b[3] - b[2]) - (a[1] - a[3]) * (b[0] - b[1]);
            if (Math.Abs(d) < 1e-6f) return null;
            float u = ((a[0] - b[2]) * (b[3] - b[2]) - (a[1] - b[3]) * (b[0] - b[1])) / d;
            float v = -((a[0] - a[1]) * (a[1] - b[3]) - (a[1] - a[3]) * (a[0] - b[1])) / d;
            if (u < 0f || u > 1f || v < 0f || v > 1f) return null;
            return new[] { a[0] + u * (a[1] - a[0]), a[1] + u * (a[3] - a[1]) };
        }

        private void Laser(PxPainter p, float[] b)
        {
            float x0 = b[0], y0 = b[1], x1 = b[2], y1 = b[3];
            bool steep = Math.Abs(y1 - y0) > Math.Abs(x1 - x0);
            float ox = steep ? 1f : 0f, oy = steep ? 0f : 1f;
            foreach (var s in new[] { -1f, 1f })
                p.Line(x0 + s * ox, y0 + s * oy, x1 + s * ox, y1 + s * oy, s < 0f ? _C[4] : _C[3]);
            p.Line(x0, y0, x1, y1, u =>
            {
                float v = (((u * 5f - _t * 3f) % 1f) + 1f) % 1f;
                return v < 0.12f ? _C[6] : PxColor.White;
            });
            float L = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
            for (float d = 0f; d <= L; d += 5f)
            {
                float x = PxMath.Lerp(x0, x1, d / L), y = PxMath.Lerp(y0, y1, d / L);
                float h = 0.5f + 0.5f * PxScifiLib.TileFbm(x / 14f + (_t / Duration) * 4f, y / 10f, 4, 0, _seed);
                p.Glow(x, y, 6f + 4f * h, _C[3], 0.14f + 0.3f * h * h);
            }
        }

        private void Post(PxPainter p, float s)
        {
            float x0 = s * PX - 4f;
            var B = new List<float[]>();
            foreach (var b in SLIDE) B.Add(new[] { SlideY(_t, b) });
            for (float y = TOP + 4f; y < 0f; y++)
            {
                float glint = 0f;
                foreach (var by in B) glint = Math.Max(glint, (float)Math.Exp(-((y - by[0]) / 2.5f) * ((y - by[0]) / 2.5f)));
                for (int i = 0; i < 8; i++)
                {
                    float x = x0 + i;
                    bool inner = s < 0f ? i >= 6 : i <= 1;
                    uint c = i == 0 || i == 7 ? _H[0] : i == 1 ? _H[4] : i == 2 ? _H[3] : i == 4 ? _H[1] : i == 6 ? _H[2] : _H[3];
                    if (inner && i != 0 && i != 7 && glint > 0.35f) c = glint > 0.75f ? _C[5] : _C[3];
                    p.Px(x, y, c);
                }
            }
            for (float y = TOP + 12f; y < -4f; y += 9f) p.Px(x0 + 3f, y, _H[5]);
            for (float y = TOP; y < TOP + 10f; y++)
                for (int i = -1; i < 9; i++)
                    p.Px(x0 + i, y, i == -1 || i == 8 || y == TOP || y == TOP + 9 ? _H[0] : y == TOP + 1 ? _H[5] : i < 3 ? _H[4] : _H[2]);
            p.Px(s * IN, TOP + 6f, PxColor.White);
            p.Px(s * IN, TOP + 5f, _C[5]);
            p.Px(s * IN, TOP + 7f, _C[4]);
            for (int i = -3; i < 11; i++)
            {
                p.Px(x0 + i, -2f, i == -3 || i == 10 ? _H[0] : _H[4]);
                p.Px(x0 + i, -1f, i == -3 || i == 10 ? _H[0] : _H[2]);
                p.Px(x0 + i, 0f, _H[1]);
            }
            foreach (var by in B)
            {
                int y = (int)Math.Round(by[0]);
                for (int j = -2; j <= 2; j++)
                    for (int i = 0; i < 4; i++)
                    {
                        float x = s < 0f ? x0 + 5f + i : x0 - 1f + i;
                        p.Px(x, y + j, Math.Abs(j) == 2 || i == (s < 0f ? 3 : 0) ? _H[0] : j < 0f ? _H[5] : _H[3]);
                    }
                p.Px(s * IN, y, PxColor.White);
                p.Glow(s * IN, y, 7f, _C[4], 0.55f);
            }
            p.Glow(s * IN, TOP + 6f, 8f, _C[4], 0.55f);
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            // 地面灼痕：扫线刚过的位置由白转深红
            foreach (var s in new[] { -1f, 1f })
                for (int k = 0; k < 14; k++)
                {
                    float ago = k * 0.025f;
                    float x = SweepX(_t - ago, s);
                    uint c = k < 2 ? PxColor.White : k < 5 ? _C[6] : k < 9 ? _C[4] : _C[3];
                    p.Dot(x, 0f, c, 1f - k / 14f);
                    p.Dot(x, 1f, _C[3], 0.6f - k / 24f);
                }
            for (float x = -40f; x <= 40f; x += 20f) p.Glow(x, -2f, 20f, _C[3], 0.12f);

            var B = Beams();
            // 尘雾：只在被光束扫到时亮起
            float ph = _t / Duration;
            for (float y = -60f; y < 0f; y++)
                for (float x = -IN + 1f; x < IN; x++)
                {
                    float d = 99f;
                    foreach (var b in B) d = Math.Min(d, Near(b, x + 0.5f, y + 0.5f));
                    if (d > 11f) continue;
                    float low = 0.35f + 0.65f * PxMath.Clamp((y + 60f) / 50f);
                    float n = 0.5f + 0.5f * PxScifiLib.TileFbm((x + 0.5f) / 18f + ph * 3f,
                        (y + 0.5f) / 7f + 0.4f * (float)Math.Sin(PxMath.TAU * ph), 3, 0, _seed + 7, 2);
                    float dens = PxMath.Clamp((n - 0.42f) * 2.2f) * low;
                    if (dens <= 0.02f) continue;
                    float lit = (float)Math.Exp(-d / 4.5f);
                    p.Blend(x + 0.5f, y + 0.5f, lit > 0.5f ? _C[4] : lit > 0.15f ? _C[3] : _C[1], dens * 0.8f * lit);
                }

            foreach (var s in new[] { -1f, 1f }) Post(p, s);
            foreach (var b in B) Laser(p, b);

            // 被光束捕获的尘埃
            for (int i = 0; i < 90; i++)
            {
                float x = (PxMath.Rand(_seed, i) * 2f - 1f) * (IN - 3f) + 4f * (float)Math.Sin(PxMath.TAU * (ph) + i);
                float y = -2f - PxMath.Rand(_seed, i, 1) * 62f + 3f * (float)Math.Sin(PxMath.TAU * 2f * ph + i * 1.7f);
                float d = 9f;
                foreach (var b in B) d = Math.Min(d, Near(b, x, y));
                if (d < 1.6f)
                {
                    p.Px(x, y, d < 0.9f ? PxColor.White : _C[6]);
                    p.Glow(x, y, 3f, _C[5], 0.45f);
                }
            }

            // 光束交点爆闪
            for (int i = 0; i < B.Count; i++)
                for (int j = i + 1; j < B.Count; j++)
                {
                    var c = Cross(B[i], B[j]);
                    if (c == null) continue;
                    p.Glow(c[0], c[1], 9f, _C[5], 0.4f);
                    PxSim.Sparkle(p, c[0], c[1], 2f, _C[6], _C[5], 0.3f);
                }

            // 扫线热点
            foreach (var s in new[] { -1f, 1f })
            {
                float x = SweepX(_t, s);
                p.Px(x, -1f, PxColor.White);
                p.Px(x - 1f, 0f, _C[6]);
                p.Px(x + 1f, 0f, _C[6]);
                p.Glow(x, -1f, 10f, _C[4], 0.55f);
                p.Glow(x, -1f, 4f, PxColor.White, 0.35f);
            }

            _ghosts.At(_t).Draw(p);
        }
    }
}
