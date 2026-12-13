using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 史莱姆（上游 src/fx/critters/slime.js 的移植）：原地蹦跳——下蹲蓄力、拉伸起跳、空中团身、
    /// 落地甩出水珠再爬回，随后晃动眨眼。112×88、原点 (56,72)、时长 1.8s 循环，地面底色。
    /// 水洼配方改编自 Sprite Fusion 开源 poison puddle（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSlime : IPxEffect
    {
        public const int FrameW = 112;
        public const int FrameH = 88;
        public const int FrameOx = 56;
        public const int FrameOy = 72;
        public const float Duration = 1.8f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("slime", "史莱姆",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float T_SQ = 0.5f, T_UP = 0.84f, T_LIFT = 0.9f, T_LAND = 1.44f, SNAP = 0.965f;
        private const float W0 = 30f, H0 = 22f, VC = 0.4f, G = 640f, NDROP = 12f, POP = 0.4f;

        private readonly uint[] _C;
        private readonly float _hop;
        private readonly int _seed;
        private readonly PxCritterGrid _g = new PxCritterGrid(-30, -64, 60, 66);
        private float _t;

        private sealed class Pose
        {
            public float S, By, Lean, Round, Q, Age, W, H;
        }

        private sealed class Droplet
        {
            public float X, Y, VX, VY;
            public bool Landed;
            public float At, Lx;
            public int Size;
            public float K, Splat;
            public bool Gone;
        }

        public PxSlime() : this(null, 24f, 1) { }

        public PxSlime(uint[] palette = null, float hop = 24f, int seed = 1)
        {
            _C = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#061412"), PxColor.Hex("#0b2f2b"), PxColor.Hex("#12594a"), PxColor.Hex("#1f8f4f"),
                PxColor.Hex("#47c752"), PxColor.Hex("#a6f06a"), PxColor.Hex("#f0ffd2")
            }, 7);
            _hop = hop;
            _seed = seed;
        }

        private Pose PoseAt(float t)
        {
            var p = new Pose();
            float age = PxMath.Wrap(t - T_LAND, D);
            p.Age = age;
            float s = 0f, by = 0f, lean = 0f, round = 0.1f, q = -1f;
            if (t >= T_LIFT && t < T_LAND)
            {
                q = (t - T_LIFT) / (T_LAND - T_LIFT);
                by = -_hop * 4f * q * (1f - q);
                float[,] kf = { { 0f, 0.36f }, { 0.4f, 0.02f }, { 0.55f, -0.05f }, { 0.85f, 0.08f }, { 1f, 0.16f } };
                s = PxCritterShared.Curve(q, kf);
                round = 0.1f + 0.8f * PxMath.Smooth(0f, 0.16f, q) * (1f - PxMath.Smooth(0.86f, 1f, q));
            }
            else if (t >= T_UP && t < T_LIFT)
            {
                s = PxMath.Lerp(-0.3f, 0.36f, PxMath.OutCubic(PxMath.Seg(t, T_UP, T_LIFT)));
            }
            else if (t >= T_SQ && t < T_UP)
            {
                float u = PxMath.Seg(t, T_SQ, T_UP);
                s = -0.3f * PxCritterShared.InOutSine(u)
                    + 0.018f * (float)Math.Sin(t * PxMath.TAU * 16f) * PxMath.Smooth(0.55f, 1f, u);
            }
            else
            {
                s = age < 0.06f ? -0.46f : -0.46f * PxCritterShared.Spring(age - 0.06f, 2.1f, 4.6f);
                lean = 0.07f * (float)Math.Exp(-age * 4f) * (float)Math.Sin(age * PxMath.TAU * 1.9f);
                if (t < T_SQ) s += 0.02f * (float)Math.Sin((t / T_SQ) * PxMath.TAU);
            }
            p.S = s; p.By = by; p.Lean = lean; p.Round = round; p.Q = q;
            p.W = W0 / (float)Math.Sqrt(1f + s);
            p.H = H0 * (1f + s);
            return p;
        }

        private float HalfW(float v, Pose p)
        {
            if (v < 0f || v > 1f) return -1f;
            float W = p.W, H = p.H, round = p.Round;
            if (v >= VC)
            {
                float q = (v - VC) / (1f - VC);
                return (W / 2f) * (float)Math.Sqrt(1f - q * q);
            }
            float q2 = (VC - v) / VC, hb = v * H, rc = 3f;
            float hw = (W / 2f) * (float)Math.Sqrt(Math.Max(0f, 1f - round * q2 * q2));
            if (hb < rc) hw -= rc - (float)Math.Sqrt(Math.Max(0f, rc * rc - (rc - hb) * (rc - hb)));
            return hw;
        }

        private bool Inside(Pose p, float x, float y)
        {
            float v = (p.By - 1f - y) / p.H;
            float hw = HalfW(v, p);
            return hw >= 0f && Math.Abs(x - p.Lean * v * p.H) <= hw;
        }

        private void Body(PxCritterGrid g, Pose p)
        {
            float yb = p.By - 1f, half = p.W / 2f + 3f;
            float cx = p.Lean * 0.45f * p.H, cy = yb - p.H * 0.5f;
            float lx = cx - p.W * 0.24f, ly = cy - p.H * 0.36f;
            bool Lit(float x, float y, float k) => Inside(p, lx + (x - lx) / k, ly + (y - ly) / k);

            g.Clear();
            g.Shade(-half, yb - p.H - 1f, half, yb, (x, y, o) =>
            {
                if (!Inside(p, x, y)) return 0u;
                o.Tag = 1;
                o.A = 0.92f;
                int i = Lit(x, y, 0.42f) ? 5 : Lit(x, y, 0.7f) ? 4 : 3;
                float v = (yb - y) / p.H;
                if (v < 0.3f && Inside(p, x, y + 1.4f))
                    i = !Inside(p, x, y + 2.4f) ? 5 : v < 0.2f ? 4 : i;
                if (!Inside(p, x + 2f, y + 2.4f)) { i = 2; o.A = 1f; }
                float ang = (float)Math.Atan2(y - cy, (x - cx) * (p.H / p.W));
                if (!Inside(p, x - 1.6f, y - 1.6f) && Inside(p, x - 0.7f, y - 0.7f) && ang > -2.75f && ang < -1.55f)
                { i = ang > -2.45f && ang < -1.8f ? 6 : 5; o.A = 1f; }
                if (i == 2 && Inside(p, x + 1f, y + 1.2f) && !Inside(p, x + 2f, y + 2.4f) && ang > 0.3f && ang < 1.5f) i = 4;
                return _C[i];
            });

            float hx = (float)Math.Round(cx - p.W * 0.27f), hy = (float)Math.Round(cy - p.H * 0.14f);
            if (Inside(p, hx - 1f, hy) && Inside(p, hx + 1f, hy + 1f))
            {
                g.Set(hx, hy, _C[6]);
                g.Set(hx, hy + 1f, _C[5]);
            }
        }

        private void Face(PxCritterGrid g, Pose p, float t)
        {
            float yb = p.By - 1f, ev = 0.47f;
            float ey = (float)Math.Round(yb - p.H * ev);
            float ex = Math.Max(3f, (float)Math.Round(p.W * 0.16f));
            float xc = (float)Math.Round(p.Lean * ev * p.H);
            bool air = p.Q >= 0f;
            bool shut = p.Age < 0.16f && !air;
            bool blink = t > 0.22f && t < 0.29f;
            float wind = t >= T_SQ && t < T_LIFT ? PxMath.Seg(t, T_SQ, T_UP) : 0f;
            int look = air ? (p.Q < 0.45f ? -1 : p.Q > 0.7f ? 1 : 0) : 0;
            int eh = PxMath.ClampInt((int)Math.Round(4f * (1f + p.S * 0.8f) - wind * 2f + (air && p.Q < 0.6f ? 1f : 0f)), 1, 5);

            foreach (int side in new[] { -1, 1 })
            {
                float x = xc + side * ex - (side > 0 ? 1f : 0f);
                if (shut)
                {
                    int a = side < 0 ? 0 : 1, b = 1 - a;
                    g.Set(x + a, ey - 1f, _C[0]); g.Set(x + b, ey, _C[0]); g.Set(x + a, ey + 1f, _C[0]);
                    continue;
                }
                if (blink) { g.Set(x, ey + 1f, _C[0]); g.Set(x + 1, ey + 1f, _C[0]); continue; }
                float top = ey + 2f - eh + look;
                for (int k = 0; k < eh; k++) { g.Set(x, top + k, _C[0]); g.Set(x + 1, top + k, _C[0]); }
                g.Set(x + (look > 0 ? 1f : 0f), top + (look > 0 ? 1f : 0f), _C[6]);
                if (eh >= 4) g.Set(x + 1, top + eh - 1, _C[2]);
            }
            float my = (float)Math.Round(yb - p.H * 0.31f);
            if (air && p.Q < 0.75f)
            {
                g.Set(xc, my, _C[0]); g.Set(xc - 1, my, _C[0]);
                g.Set(xc, my + 1, _C[1]); g.Set(xc - 1, my + 1, _C[1]);
            }
            else if (!shut) { g.Set(xc, my, _C[1]); g.Set(xc - 1, my, _C[1]); }
        }

        private void BubbleIn(PxCritterGrid g, Pose p, float t)
        {
            if (t > POP) return;
            float v = PxMath.Lerp(0.18f, 0.86f, t * t / POP);
            float hw = HalfW(v, p);
            float x = p.Lean * v * p.H - hw * PxMath.Lerp(0.35f, 0.05f, t / POP);
            float y = p.By - 1f - v * p.H;
            g.Set(x, y, _C[6]); g.Set(x + 1, y, _C[5]); g.Set(x, y + 1, _C[5]); g.Set(x + 1, y + 1, _C[4]);
        }

        private Droplet Drop(int i, float age)
        {
            var r = new PxMath.Rng(unchecked((int)PxMath.Hash(_seed, i, 7)));
            float a = -(float)Math.PI / 2f + r.Range(-1.2f, 1.2f);
            float sp = r.Range(60f, 118f);
            int size = r.Chance(0.35f) ? 1 : r.Chance(0.7f) ? 2 : 3;
            float fa = a + (float)Math.PI / 2f;
            float x0 = (float)Math.Sin(fa) * 21f, y0 = -1f - (float)Math.Cos(fa) * 12.5f;
            var f = new Droplet
            {
                VX = (float)Math.Cos(a) * sp * 0.75f,
                VY = (float)Math.Sin(a) * sp,
                Size = size
            };
            var bt = PxCritterShared.Toss(x0, y0, f.VX, f.VY, age, G, -1f);
            f.X = bt.X; f.Y = bt.Y; f.VX = bt.VX; f.VY = bt.VY; f.Landed = bt.Landed; f.At = bt.At; f.Lx = bt.Lx;
            if (f.Landed)
            {
                float home = Math.Sign(f.Lx == 0f ? 1f : f.Lx) * (W0 / 2f - 2f);
                float dur = Math.Min(0.55f, 0.22f + Math.Abs(f.Lx - home) / 60f);
                float u = PxMath.Seg(age - f.At - 0.14f, 0f, dur);
                f.X = PxMath.Lerp(f.Lx, home, PxCritterShared.InOutSine(u));
                f.K = 1f - u;
                f.Gone = u >= 1f;
                f.Splat = PxMath.Clamp(1f - (age - f.At) / 0.14f);
            }
            return f;
        }

        private float PuddleR(Pose p, float t)
        {
            if (p.Q >= 0f) return (W0 / (float)Math.Sqrt(1.36f) / 2f + 3f) * (1f - 0.22f * p.Q);
            return p.W / 2f + 3f + 9f * (float)Math.Exp(-p.Age * 5f) * (1f - (float)Math.Exp(-p.Age * 40f))
                * (t >= T_LAND || t < T_SQ ? 1f : 0f);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            Pose P = PoseAt(t);
            float R = PuddleR(P, t);
            float hp = Math.Min(2.4f, 0.9f + R * 0.06f);

            // 果胶水洼：顶面有滑动高光，贴地处更暗
            for (int x = (int)Math.Floor(-R); x <= (int)Math.Ceiling(R); x++)
            {
                float d = Math.Abs(x + 0.5f) / R;
                if (d > 1f) continue;
                int top = -1 - (int)Math.Round((float)Math.Sqrt(1f - d * d) * hp);
                for (int y = top; y <= 0; y++)
                {
                    uint c = y == top ? _C[5] : y == 0 ? _C[2] : _C[4];
                    if (d > 0.88f) c = y == top ? _C[4] : _C[3];
                    if (y == top && d < 0.88f)
                    {
                        float n = PxCritterShared.Lnoise(t, D, 7, x * 0.18f, 3)
                                + PxCritterShared.Lnoise(t, D, 4, x * 0.07f, 4) * 0.6f;
                        if (n > 0.55f) c = _C[6];
                    }
                    else if (y == top + 1 && d < 0.8f && PxCritterShared.Lnoise(t, D, 3, x * 0.12f, 5) > 0.3f) c = _C[5];
                    p.Px(x, y, c);
                }
                if (d > 0.96f) p.Px(x, top - 1, _C[1]);
            }

            // 水洼里鼓起又破开的泡
            PxCritterShared.Cycle(t, D, 4, _seed * 17 + 3, r => r.Range(0.45f, 0.75f), (ag, L, r, i) =>
            {
                float x = r.Range(-0.85f, 0.85f) * R;
                float k = ag / L;
                float rb = r.Range(1.4f, 2.6f) * (0.3f + 0.7f * PxMath.OutCubic(Math.Min(1f, k * 1.25f)));
                if (Math.Abs(x) < P.W / 2f + 1f && P.Q < 0f) return;
                float sy = -1f - (float)Math.Round((float)Math.Sqrt(Math.Max(0f, 1f - (x / R) * (x / R))) * hp);
                if (k < 0.85f)
                {
                    for (int y = (int)Math.Floor(sy - rb); y <= sy; y++)
                        for (int xx = (int)Math.Floor(x - rb - 1); xx <= (int)Math.Ceiling(x + rb + 1); xx++)
                        {
                            float dx = xx + 0.5f - x, dy = y + 0.5f - sy;
                            float dd = (float)Math.Sqrt(dx * dx + dy * dy);
                            if (dd > rb + 0.5f) continue;
                            if (dd > rb - 0.7f) p.Px(xx, y, dx < 0f && dy < -rb * 0.3f ? _C[6] : _C[4]);
                            else p.Blend(xx, y, _C[5], 0.3f);
                        }
                    p.Glow(x, sy - rb * 0.5f, rb * 2f + 3f, _C[5], 0.2f);
                }
                else
                {
                    float q = (k - 0.85f) / 0.15f;
                    foreach (var off in new[] { new[] { 1f, 0f }, new[] { -1f, 0f }, new[] { 0.6f, -0.7f }, new[] { -0.6f, -0.7f }, new[] { 0f, -1f } })
                        p.Dot(x + off[0] * (2f + 3f * q), sy + off[1] * (2f + 3f * q), _C[6], 1.2f - q);
                }
            });

            // 落地水珠：压扁一摊，爬回的果胶珠，身后湿痕
            for (int i = 0; i < (int)NDROP; i++)
            {
                var f = Drop(i, P.Age);
                if (!f.Landed || f.Gone) continue;
                int x = (int)Math.Round(f.X);
                int w = f.Size + (f.Splat > 0f ? 1 : 0);
                for (int j = 0; j < w; j++) p.Px(x - (w >> 1) + j, -1f, j == 0 ? _C[5] : _C[4]);
                if (f.Size >= 2 && f.Splat <= 0f) { p.Px(x, -2f, _C[5]); p.Px(x - 1, -2f, _C[4]); }
                p.Px(x, 0f, _C[3]);
                float dir = Math.Sign(f.Lx - f.X);
                for (int j = 1; j < Math.Min(8f, Math.Abs(f.Lx - f.X)); j++)
                    p.Dot(x + dir * j, 0f, _C[2], 0.7f - j * 0.08f);
                p.Glow(x, -1f, 5f, _C[4], 0.25f * f.K + 0.1f);
            }

            // 起跳时拽离地面的果胶丝；绷断后一滴回落、余丝收回
            if (t >= T_LIFT && t < SNAP)
            {
                float bot = P.By - 1f, u = (t - T_LIFT) / (SNAP - T_LIFT);
                for (int y = (int)Math.Floor(bot); y < 0; y++)
                {
                    float m = (float)Math.Sin(((y - bot) / -bot) * (float)Math.PI);
                    p.Px(-1f, y, _C[4]);
                    if (m * u < 0.45f) p.Px(0f, y, _C[3]);
                }
            }
            else if (t >= SNAP && t < SNAP + 0.3f)
            {
                float a2 = t - SNAP;
                Pose Ps = PoseAt(SNAP);
                var f = PxCritterShared.Toss(-1f, (Ps.By - 1f) * 0.45f, 0f, 0f, a2, G * 1.3f, -2f);
                if (!f.Landed) { p.Px(-1f, f.Y, _C[5]); p.Px(-1f, f.Y - 1f, _C[3]); }
                int nub = (int)Math.Round(3f * (1f - a2 / 0.12f));
                for (int j = 0; j < nub; j++) p.Px(-1f, P.By + j, j == 0 ? _C[3] : _C[4]);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            Pose P = PoseAt(t);
            float yb = P.By - 1f, age = P.Age;

            Body(_g, P);
            Face(_g, P, t);
            BubbleIn(_g, P, t);
            _g.Outline((x, y, nx, ny) => ny < 0f && nx <= 0f && y < yb - P.H * 0.5f ? _C[1] : _C[0]);
            _g.Draw(p);

            // 泡自顶部破开：一圈环加两瓣碎点
            if (t >= POP && t < POP + 0.16f)
            {
                float k = (t - POP) / 0.16f;
                float x = P.Lean * P.H - HalfW(0.86f, P) * 0.05f;
                float y = yb - P.H - 0.5f;
                for (float a = 0f; a < PxMath.TAU; a += 0.6f)
                    p.Dot(x + (float)Math.Cos(a) * (1f + k * 3f), y + (float)Math.Sin(a) * (1f + k * 3f) * 0.7f, _C[6], 1.2f - k);
                foreach (float s in new[] { -1f, 1f })
                    p.Dot(x + s * (1f + k * 4f), y - 1f - k * 6f + k * k * 4f, _C[5], 1.3f - k);
                p.Glow(x, y, 6f, _C[5], 0.4f * (1f - k));
            }

            // 飞行中的水珠
            for (int i = 0; i < (int)NDROP; i++)
            {
                var f = Drop(i, age);
                if (f.Landed || Inside(P, f.X, f.Y)) continue;
                float sv = (float)Math.Sqrt(f.VX * f.VX + f.VY * f.VY);
                if (sv <= 0.0001f) sv = 1f;
                float ux = f.VX / sv, uy = f.VY / sv;
                float L = Math.Min(2.5f, sv / 50f);
                p.Line(f.X - ux * L, f.Y - uy * L, f.X, f.Y, _C[3]);
                if (f.Size >= 2)
                {
                    p.Px(f.X - 1, f.Y, _C[4]); p.Px(f.X - 1, f.Y + 1, _C[3]); p.Px(f.X, f.Y + 1, _C[2]);
                }
                if (f.Size >= 3)
                {
                    p.Px(f.X + 1, f.Y, _C[3]); p.Px(f.X - 1, f.Y - 1, _C[4]); p.Px(f.X, f.Y - 1, _C[5]);
                }
                p.Px(f.X, f.Y, f.Size >= 2 ? _C[6] : _C[5]);
                p.Glow(f.X, f.Y, 5f + f.Size, _C[4], 0.32f);
            }

            // 自水洼升起的孢子微光
            PxCritterShared.Cycle(t, D, 7, _seed * 13 + 1, r => r.Range(1.2f, 1.8f), (ag, L, r, i) =>
            {
                float k = ag / L;
                float x = r.Range(-24f, 24f) + (float)Math.Sin(ag * 2.1f + i * 1.7f) * 3f;
                float y = -2f - r.Range(9f, 17f) * ag - 5f * ag * ag;
                float a = Math.Min(1f, k * 4f) * Math.Min(1f, (1f - k) * 2.5f);
                float tw = 0.6f + 0.4f * (float)Math.Sin(ag * 7f + i * 2.3f);
                bool big = r.Chance(0.35f);
                p.Dot(x, y, tw > 0.8f ? _C[6] : _C[5], a);
                if (big)
                {
                    p.Dot(x + 1, y, _C[5], a); p.Dot(x, y + 1, _C[4], a); p.Dot(x + 1, y + 1, _C[4], a * 0.6f);
                }
                p.Glow(x, y, big ? 9f : 6f, _C[5], (big ? 0.45f : 0.32f) * a * tw);
            });

            // 空中自腹底滴落的水珠
            var drips = new[] { new[] { 1.02f, -4f }, new[] { 1.18f, 3f } };
            foreach (var d in drips)
            {
                float t0 = d[0], dx = d[1];
                float a2 = PxMath.Wrap(t - t0, D);
                if (a2 > 0.6f) continue;
                Pose P0 = PoseAt(t0);
                var f = PxCritterShared.Toss(dx, P0.By - 0.5f, 0f, 12f, a2, G, -1f);
                if (!f.Landed)
                {
                    p.Px(dx, f.Y, _C[5]); p.Px(dx, f.Y - 1f, _C[4]); p.Glow(dx, f.Y, 4f, _C[4], 0.3f);
                }
                else if (a2 - f.At < 0.14f)
                {
                    float k = (a2 - f.At) / 0.14f;
                    foreach (float s2 in new[] { -1f, 1f })
                        p.Dot(dx + s2 * (1f + k * 3f), -2f - k * 3f + k * k * 3f, _C[5], 1.2f - k);
                }
            }

            // 跳到最高点时的一道高光
            if (P.Q > 0.4f && P.Q < 0.64f)
            {
                float k = (float)Math.Sin(Math.PI * PxMath.Seg(P.Q, 0.4f, 0.64f));
                PxSim.Sparkle(p, P.Lean * 0.8f * P.H - P.W * 0.21f, yb - P.H * 0.8f, 1f + 2.5f * k, _C[6], _C[5], 0.5f * k);
            }

            // 光：通体透光、周围染色，水洼映亮地面，落地一闪
            float cx = P.Lean * P.H * 0.4f, cy = yb - P.H * 0.45f;
            float near = PxMath.Clamp(1f + P.By / (_hop * 1.1f));
            float R = PuddleR(P, t);
            float br = 0.9f + 0.1f * (float)Math.Sin((t / D) * PxMath.TAU * 2f);
            p.Glow(cx * 0.5f, -14f, 64f, _C[3], 0.3f * br);
            p.Glow(cx, cy, 30f + P.W * 0.3f, _C[4], 0.2f);
            p.Glow(cx, cy + 3f, 14f, _C[5], 0.16f);
            p.Glow(0f, -2f, R * 1.3f + 6f, _C[4], 0.12f + 0.08f * near);
            if (t >= T_LAND || t < T_SQ) p.Glow(0f, -3f, 40f, _C[5], 0.42f * (float)Math.Exp(-age * 9f));
        }
    }
}
