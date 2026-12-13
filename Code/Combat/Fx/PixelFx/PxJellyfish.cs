using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水母（上游 src/fx/critters/jellyfish.js 的移植）：透明伞体一收一放推进、放松时下沉，
    /// 口腕与长触手拖曳摆动，体内发光，气泡与浮游微粒漂过。96×120、原点 (48,38)、时长 3.2s 循环，深底。
    /// 气泡配方改编自 Sprite Fusion 开源 bubbles（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxJellyfish : IPxEffect
    {
        public const int FrameW = 96;
        public const int FrameH = 120;
        public const int FrameOx = 48;
        public const int FrameOy = 38;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("jellyfish", "水母",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;
        private const float BEAT = D / 2f;
        private const float W0 = 32f, H0 = 18f;

        private readonly uint[] _C;
        private readonly uint[] _G;
        private readonly int _seed;
        private readonly PxCritterGrid _bell = new PxCritterGrid(-22, -28, 44, 36);
        private readonly PxCritterGrid _arms = new PxCritterGrid(-40, -40, 80, 100);
        private float _t;

        private sealed class Bell
        {
            public float X, Y, C, W, H;
        }

        private sealed class Strand
        {
            public bool Back;
            public int Idx;
            public List<float[]> Pts;
        }

        public PxJellyfish() : this(null, null, 1) { }

        public PxJellyfish(uint[] palette = null, uint[] glow = null, int seed = 1)
        {
            _C = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#140b2b"), PxColor.Hex("#2a1650"), PxColor.Hex("#4b2386"), PxColor.Hex("#7a3cb8"),
                PxColor.Hex("#b066e0"), PxColor.Hex("#e09cf5"), PxColor.Hex("#ffd6ff"), PxColor.Hex("#ffffff")
            }, 8);
            _G = PxColor.Fit(glow ?? new[]
            {
                PxColor.Hex("#0b3550"), PxColor.Hex("#1f7fa8"), PxColor.Hex("#4fd2e8"), PxColor.Hex("#b8fbff")
            }, 4);
            _seed = seed;
        }

        private static float Squeeze(float u)
        {
            if (u < 0.16f) return PxMath.OutCubic(u / 0.16f);
            if (u < 0.22f) return 1f;
            if (u < 0.72f) return PxMath.Lerp(1f, -0.14f, PxCritterShared.InOutSine((u - 0.22f) / 0.5f));
            return PxMath.Lerp(-0.14f, 0f, PxCritterShared.InOutSine((u - 0.72f) / 0.28f));
        }

        private static float Lift(float u)
        {
            if (u < 0.42f) return -6f * PxMath.OutCubic(PxMath.Seg(u, 0.04f, 0.42f));
            return -6f + 6f * PxCritterShared.InOutSine((u - 0.42f) / 0.58f);
        }

        private Bell BellAt(float t)
        {
            t = PxMath.Wrap(t, D);
            float u = (t % BEAT) / BEAT;
            float c = Squeeze(u);
            return new Bell
            {
                X = 2f * (float)Math.Sin((t / D) * PxMath.TAU),
                Y = Lift(u),
                C = c,
                W = W0 * (1f - 0.3f * c),
                H = H0 * (1f + 0.24f * c)
            };
        }

        private static float HalfW(Bell B, float h)
        {
            if (h > B.H) return -1f;
            float hh = Math.Max(0f, h) / B.H;
            float hw = (B.W / 2f) * (float)Math.Sqrt(Math.Max(0f, 1f - hh * hh));
            if (h < B.H * 0.3f) hw -= B.C * 2.4f * (1f - h / (B.H * 0.3f));
            return hw;
        }

        private static float Scallop(float dx, Bell B)
        {
            return 1.1f * Math.Max(0f, (float)Math.Sin((dx / (B.W / 2f)) * PxMath.TAU * 4f + (float)Math.PI / 2f));
        }

        private List<float[]> StrandPts(float t, Func<Bell, float[]> off, float len, float step, float lag,
            float sway, float ph, float pull)
        {
            var pts = new List<float[]>();
            Bell B1 = BellAt(t);
            float[] o1 = off(B1);
            for (float s = 0f; s <= len; s += step)
            {
                Bell B = BellAt(t - s * lag);
                float relax = 1f - PxMath.Clamp(B.C);
                float ox = PxMath.Lerp(o1[0], off(B)[0], 0.4f);
                float w = (0.3f + s * sway) * (0.55f + 0.65f * relax)
                    * (float)Math.Sin((t / D) * PxMath.TAU * 2f - s * 0.11f + ph);
                pts.Add(new[]
                {
                    B.X + ox + w + ox * s * (0.009f * relax - 0.005f * pull * B.C),
                    B.Y + o1[1] + s * (0.88f + 0.05f * B.C)
                });
            }
            return pts;
        }

        private void DrawBell(PxPainter p, Bell B, float t)
        {
            var g = _bell;
            g.Clear();
            int bx = (int)Math.Round(B.X), by = (int)Math.Round(B.Y);

            bool Inside(float x, float y)
            {
                float dx = x - B.X, h = B.Y - y;
                if (h < -Scallop(dx, B)) return false;
                float hw = HalfW(B, Math.Max(0f, h));
                return hw >= 0f && Math.Abs(dx) <= hw;
            }

            g.Shade(-20, -26, 20, 3, (x, y, o) =>
            {
                float X = x + bx, Y = y + by;
                if (!Inside(X, Y)) return 0u;
                o.Tag = 1;
                return _C[3];
            });
            g.Depths(4);

            float iw = B.W * 0.36f, ih = B.H * 0.66f;
            float lx = B.X - B.W * 0.22f, ly = B.Y - B.H * 0.78f;
            g.Recolor((x, y, c, a, tag) =>
            {
                if (tag != 1) return c;
                float X = x + bx + 0.5f, Y = y + by + 0.5f;
                int d = g.DepthAt(x, y);
                float dx = X - B.X, h = B.Y - Y, v = h / B.H;
                uint col = _C[3];
                float al = 0.26f + 0.2f * PxMath.Clamp(v);
                float ie = (dx / iw) * (dx / iw) + (Math.Max(0f, h) / ih) * (Math.Max(0f, h) / ih);
                if (ie > 0.8f && ie < 1.12f && h > 0.5f) { col = _C[4]; al = 0.55f; }
                if (h < 1f) { col = _C[5]; al = 0.85f; }
                if (d == 2) { col = v > 0.5f && dx < 0f ? _C[5] : _C[4]; al = 0.75f; }
                if (d == 1) { col = dx < 0f && v > 0.25f ? _C[6] : _C[5]; al = 0.92f; }
                float gx = X - lx, gy = Y - ly;
                if (d == 2 && dx < -1f && v > 0.45f && gx * gx + gy * gy < 26f) { col = _C[7]; al = 1f; }
                g.SetAlpha(x, y, al);
                return col;
            });

            // 自伞顶向下的放射管
            foreach (float s in new[] { -0.62f, 0.62f })
            {
                for (float h = 2f; h < B.H - 2f; h++)
                {
                    float hw = HalfW(B, h);
                    float x = B.X + s * hw * 0.9f, y = B.Y - h;
                    if (g.DepthAt(x - bx, y - by) >= 3) g.Set(x - bx, y - by, _C[4], 0.5f);
                }
            }

            // 胃与生殖腺：伞内一团柔光，收缩时更亮
            float pulse = 0.5f + 0.5f * B.C;
            float cy = B.Y - B.H * 0.42f, rx = B.W * 0.2f, ry = B.H * 0.2f;
            for (int y = (int)Math.Floor(cy - ry); y <= (int)Math.Floor(cy + ry); y++)
                for (int x = (int)Math.Floor(B.X - rx); x <= (int)Math.Floor(B.X + rx); x++)
                {
                    float d = ((x + 0.5f - B.X) / rx) * ((x + 0.5f - B.X) / rx)
                            + ((y + 0.5f - cy) / ry) * ((y + 0.5f - cy) / ry);
                    if (d > 1f || g.DepthAt(x - bx, y - by) < 2) continue;
                    g.Set(x - bx, y - by, d < 0.3f ? _C[6] : d < 0.65f ? _C[5] : _C[4], d < 0.3f ? 0.9f : 0.6f);
                }

            g.Outline((x, y, nx, ny) => ny > 0f ? 0u : _C[1], 0.9f);
            g.Draw(p, 1f, bx, by);

            p.Glow(B.X, B.Y - B.H * 0.45f, 30f + 6f * B.C, _C[4], 0.22f + 0.12f * pulse);
            p.Glow(B.X, B.Y - B.H * 0.45f, 11f, _C[6], 0.14f + 0.16f * pulse);

            // 伞缘小灯
            foreach (float s in new[] { -1f, 1f })
                foreach (float q in new[] { 0.14f, 0.42f, 0.78f })
                {
                    float x = B.X + s * HalfW(B, 0.5f) * q;
                    float y = B.Y + 1f;
                    float tw = 0.6f + 0.4f * (float)Math.Sin((t / D) * PxMath.TAU * 3f + q * 9f + s);
                    p.Px(x, y, tw > 0.85f ? _G[3] : _G[2]);
                    p.Glow(x, y, 4f, _G[2], 0.4f * tw);
                }
        }

        private void DrawTentacle(PxPainter p, List<float[]> pts, bool back, float t, int i)
        {
            int n = pts.Count;
            for (int k = 1; k < n; k++)
            {
                float u = k / (float)(n - 1);
                float x0 = pts[k - 1][0], y0 = pts[k - 1][1];
                float x1 = pts[k][0], y1 = pts[k][1];
                uint c = back
                    ? (u < 0.3f ? _C[3] : u < 0.7f ? _C[2] : _C[1])
                    : u < 0.2f ? _C[5] : u < 0.45f ? _C[4] : u < 0.78f ? _C[3] : _C[2];
                p.Line(x0, y0, x1, y1, c);
            }
            if (back) return;
            for (int k = 3; k < n; k += 4)
            {
                float tw = (float)Math.Sin((t / D) * PxMath.TAU * 2f - k * 0.5f + i * 1.7f);
                if (tw < 0.3f) continue;
                float x = pts[k][0], y = pts[k][1];
                p.Px(x, y, tw > 0.8f ? _G[3] : _G[2]);
                p.Glow(x, y, 3.5f, _G[2], 0.35f * tw);
            }
        }

        private void DrawArms(PxPainter p, List<Strand> arms, bool back)
        {
            var g = _arms;
            g.Clear();
            float a = back ? 0.6f : 0.88f;
            foreach (var arm in arms)
            {
                if (arm.Back != back) continue;
                var pts = arm.Pts;
                int n = pts.Count;
                int lastRow = int.MinValue;
                for (int k = 1; k < n; k++)
                {
                    float x0 = pts[k - 1][0], y0 = pts[k - 1][1];
                    float x1 = pts[k][0], y1 = pts[k][1];
                    int m = Math.Max(1, (int)Math.Ceiling(Math.Abs(y1 - y0) * 2f));
                    for (int j = 0; j < m; j++)
                    {
                        float q = j / (float)m;
                        float x = PxMath.Lerp(x0, x1, q), y = PxMath.Lerp(y0, y1, q);
                        float u = (k - 1 + q) / (n - 1f);
                        float wd = PxMath.Lerp(2.2f, 0.6f, u);
                        for (int i = -(int)Math.Ceiling(wd); i <= (int)Math.Ceiling(wd); i++)
                        {
                            if (Math.Abs(i) > wd + 0.2f) continue;
                            uint c = i < 0 ? _C[back ? 4 : 6] : i > 0 ? _C[back ? 2 : 4] : _C[back ? 3 : 5];
                            g.Set(x + i, y, c, a);
                        }
                        int row = (int)Math.Floor(y);
                        if (row != lastRow && row % 3 == 0 && u < 0.85f)
                            g.Set(x + ((row / 3) % 2 != 0 ? -wd - 1.2f : wd + 1.2f), y, _C[back ? 4 : 6], a);
                        lastRow = row;
                    }
                }
            }
            g.Draw(p);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            Bell B = BellAt(t);

            // 水中浮游微粒
            PxCritterShared.Cycle(t, D, 16, _seed * 5 + 1, D, (age, L, r, i) =>
            {
                float x = r.Range(-42f, 42f) + (float)Math.Sin(age * 0.8f + r.Next() * 6f) * 3f;
                float y = r.Range(-34f, 66f) + age * r.Range(1f, 4f);
                float tw = (float)Math.Sin(age * 2.2f + r.Next() * 6f);
                float al = Math.Min(1f, age * 2f) * Math.Min(1f, (L - age) * 2f) * (0.35f + 0.35f * tw);
                p.Dot(x, y, tw > 0.8f ? _G[2] : _C[3], al);
            });

            var tents = new List<Strand>();
            var arms = new List<Strand>();
            for (int i = 0; i < 9; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash(_seed, i, 4)));
                float q = -0.88f + (1.76f * i) / 8f + r.Range(-0.05f, 0.05f);
                bool back = i % 2 == 1;
                tents.Add(new Strand
                {
                    Back = back,
                    Idx = i,
                    Pts = StrandPts(t, b => new[] { q * HalfW(b, 0.5f), 0.5f },
                        r.Range(36f, 50f), 1.5f, 0.022f, 0.065f, r.Range(0f, PxMath.TAU), 1f)
                });
            }
            float[] aq = { -0.32f, -0.1f, 0.12f, 0.3f };
            for (int i = 0; i < 4; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash(_seed, i, 9)));
                bool back = i == 1 || i == 2;
                arms.Add(new Strand
                {
                    Back = back,
                    Idx = i,
                    Pts = StrandPts(t, b => new[] { aq[i] * b.W * 0.5f, -1f },
                        r.Range(20f, 27f), 1f, 0.03f, 0.06f, r.Range(0f, PxMath.TAU) + i, 0.4f)
                });
            }

            // 每次收缩自伞下推出一圈水光
            for (int b = 0; b < 2; b++)
            {
                float age = PxMath.Wrap(t - b * BEAT - 0.05f, D);
                if (age > 0.9f) continue;
                Bell B0 = BellAt(b * BEAT + 0.05f);
                float e = PxMath.OutCubic(age / 0.9f), k = 1f - age / 0.9f;
                float cx = B0.X, cy = B0.Y + 3f + 14f * e;
                float rx = B0.W * 0.32f + 9f * e, ry = 1.5f + 2.5f * e;
                for (int j = 0; j < 8; j++)
                {
                    float a = (j / 8f) * PxMath.TAU + e * 0.8f;
                    p.Glow(cx + (float)Math.Cos(a) * rx, cy + (float)Math.Sin(a) * ry, 5f + 3f * e, _C[5], 0.14f * k);
                }
                for (int j = 0; j < 7; j++)
                {
                    float a = (j / 7f) * PxMath.TAU + e * 2.4f + b;
                    float x = cx + (float)Math.Cos(a) * rx * 1.05f;
                    float y = cy + (float)Math.Sin(a) * ry * 1.4f - (float)Math.Cos(a * 2f) * 0.6f;
                    if (k < 0.15f && j % 2 != 0) continue;
                    p.Dot(x, y, (float)Math.Sin(a) > 0f ? _G[3] : _G[2], Math.Min(1f, k * 2.5f));
                    p.Glow(x, y, 3f, _G[2], 0.3f * k);
                }
                for (int i = 0; i < 4; i++)
                {
                    var r = new PxMath.Rng(unchecked((int)PxMath.Hash(_seed, b, i, 13)));
                    float L = r.Range(1.4f, 2.2f);
                    float ag = PxMath.Wrap(t - b * BEAT - 0.08f - i * 0.04f, D);
                    if (ag > L) continue;
                    float rad = r.Range(0.6f, 1.5f), sx = r.Sign();
                    float x = B0.X + sx * (B0.W * 0.4f + r.Range(0f, 4f) + ag * r.Range(4f, 10f));
                    float y = B0.Y + 2f - (14f + 10f * rad) * ag + 6f * (float)Math.Exp(-ag * 4f);
                    if (y < -33f) continue;
                    PxCritterShared.Bubble(p, x + (float)Math.Sin(ag * 5f + i) * 0.8f, y, rad,
                        new[] { _G[3], _G[3], _G[2], _G[1] }, Math.Min(1f, Math.Min(ag * 6f, (L - ag) * 3f)) * Math.Min(1f, (y + 33f) / 6f));
                }
            }

            foreach (var a in tents) if (a.Back) DrawTentacle(p, a.Pts, true, t, a.Idx);
            DrawArms(p, arms, true);
            DrawBell(p, B, t);
            DrawArms(p, arms, false);
            foreach (var a in tents) if (!a.Back) DrawTentacle(p, a.Pts, false, t, a.Idx);

            // 向上漂过的气泡
            PxCritterShared.Cycle(t, D, 7, _seed * 5 + 2, r => r.Range(1.8f, 3f), (age, L, r, i) =>
            {
                float rad = r.Chance(0.6f) ? r.Range(0.6f, 1.4f) : r.Range(1.6f, 2.6f);
                float x0 = r.Range(-30f, 30f), y0 = r.Range(10f, 70f);
                float v = 20f + 13f * rad;
                float end = Math.Min(L, (y0 + 30f) / v);
                if (age > end) return;
                float ph = r.Next() * PxMath.TAU;
                float x = x0 + (float)Math.Sin(age * (4f + 2f / rad) + ph) * (0.6f + rad * 0.8f);
                float y = y0 - v * age;
                PxCritterShared.Bubble(p, x, y, rad, new[] { _G[3], _G[3], _G[2], _G[1] },
                    Math.Min(1f, Math.Min(age * 3f, (end - age) * 3f)), 0.1f * (float)Math.Sin(age * 9f + ph));
            });

            p.Glow(B.X, B.Y + 6f, 58f, _C[3], 0.14f);
        }
    }
}
