using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 牵引光束（上游 src/fx/scifi/tractor-beam.js 移植）：悬浮舱向地面投射光锥，岩石在尘雾中脱出、螺旋旋入透镜，
    /// 光环沿光束爬升。120×132、原点 (60, 114)、时长 3s 循环、30fps、地面底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTractorBeam : IPxEffect
    {
        public const int FrameW = 120;
        public const int FrameH = 132;
        public const int FrameOx = 60;
        public const int FrameOy = 114;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("tractor-beam", "牵引光束",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float LENS = -84f, TOPW = 5.5f, BOTW = 32f;
        private const float POP = 0.1f, HOVER = 0.32f, RISE = 1.4f;
        private static readonly float LIFE = POP + HOVER + RISE;

        private sealed class Rock
        {
            public int Id; public float Born, R0, Th0, Dir, S, A0, Va;
        }

        private readonly uint[] _C, _S, _H;
        private readonly List<Rock> _rocks = new List<Rock>();
        private readonly PxGhosts _ghosts;
        private readonly int _seed;
        private float _t;

        public PxTractorBeam() : this(null, 9) { }

        public PxTractorBeam(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#06161a"), PxColor.Hex("#0b2e33"), PxColor.Hex("#11505a"), PxColor.Hex("#1a7f84"),
                PxColor.Hex("#2bb5a8"), PxColor.Hex("#7ef0c8"), PxColor.Hex("#d6fff0"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _S = PxColor.Fit(new[]
            {
                PxColor.Hex("#1a1622"), PxColor.Hex("#2e2838"), PxColor.Hex("#4a4258"), PxColor.Hex("#6d6480"),
                PxColor.Hex("#9a90aa")
            }, 5);
            _H = PxColor.Fit(new[]
            {
                PxColor.Hex("#0d0f17"), PxColor.Hex("#1c2030"), PxColor.Hex("#2e3448"), PxColor.Hex("#4a5470"),
                PxColor.Hex("#7a86a8"), PxColor.Hex("#b8c4e0")
            }, 6);
            _seed = seed;

            _ghosts = new PxGhosts(Duration, ground: x => 0f,
                box: (x, y) => x >= -58f && x <= 58f && y >= -112f && y <= 14f);

            var rn = PxScifiLib.RngOf(seed);
            for (int i = 0; i < 7; i++)
            {
                var r = new Rock
                {
                    Id = i + seed * 31,
                    Born = (i / 7f) * Duration + rn.Range(-0.06f, 0.06f),
                    R0 = rn.Range(8f, 25f),
                    Th0 = (i % 2 == 0 ? 0f : PxMath.PI) + rn.Range(-0.45f, 0.45f),
                    Dir = rn.Sign(),
                    S = rn.Range(2.4f, 4.4f),
                    A0 = rn.Range(0f, PxMath.TAU),
                    Va = rn.Range(-7f, 7f)
                };
                _rocks.Add(r);
                float x = (float)Math.Cos(r.Th0) * r.R0;
                for (int k = 0; k < 5; k++)
                    _ghosts.Add(r.Born + 0.02f, PxKind.Dust, x + rn.Range(-3f, 3f), -1f,
                        rn.Range(-34f, 34f), -rn.Range(8f, 26f), rn.Range(0.5f, 0.9f),
                        PxColor.Mix(_S[3], _C[4], 0.3f), rn.Range(2.2f, 3.6f));
                for (int k = 0; k < 6; k++)
                    _ghosts.Add(r.Born + 0.02f, PxKind.Grit, x + rn.Range(-2f, 2f), -2f,
                        rn.Range(-45f, 45f), -rn.Range(60f, 150f), rn.Range(0.5f, 0.9f),
                        rn.Pick(new[] { _S[2], _S[3], _S[4] }), rn.Chance(0.3f) ? 2f : 1f);
            }
            for (int i = 0; i < 16; i++)
            {
                float s = rn.Sign();
                _ghosts.Add(rn.Range(0f, Duration), PxKind.Dust, s * rn.Range(14f, 34f), -rn.Range(0f, 3f),
                    -s * rn.Range(6f, 22f), -rn.Range(4f, 14f), rn.Range(0.9f, 1.5f),
                    PxColor.Mix(_S[3], _C[5], 0.3f), rn.Range(2.6f, 4.4f));
            }
        }

        private static float Half(float y) { return PxMath.Lerp(BOTW, TOPW, PxMath.Clamp(y / LENS)); }

        private float[] Haul(float r0, float th0, float dir, float turns, float k)
        {
            float s = (float)Math.Pow(PxMath.Clamp(k), 1.8);
            float y = PxMath.Lerp(-2f, LENS + 5f, s);
            float th = th0 + dir * PxMath.TAU * turns * s;
            float rr = r0 * (Half(y) / BOTW) * (1f - 0.5f * s);
            return new[] { (float)Math.Cos(th) * rr, y, (float)Math.Sin(th) };
        }

        private sealed class Q { public float X, Y, Z, Px, Py, Size, A, Lift; }

        private Q RockAt(Rock r, float age)
        {
            float lift = PxMath.Clamp((age - POP - HOVER) / RISE);
            var q = new Q();
            if (lift > 0f)
            {
                var h = Haul(r.R0, r.Th0, r.Dir, 1.3f, lift);
                var h1 = Haul(r.R0, r.Th0, r.Dir, 1.3f, lift - 0.07f);
                q.X = h[0]; q.Y = h[1]; q.Z = h[2]; q.Px = h1[0]; q.Py = h1[1];
                q.Size = r.S * (1f - 0.6f * (float)Math.Pow(lift, 2.5));
                q.A = r.A0 + r.Va * age * (0.3f + lift * 2f);
                q.Lift = lift;
                return q;
            }
            float y = age < POP ? PxMath.Lerp(3f, -2f, age / POP) : -2f - 2f * PxMath.Smooth(0f, HOVER, age - POP);
            float wob = age > POP ? (float)Math.Sin(age * 55f + r.Th0 * 9f) * 0.7f : 0f;
            q.X = (float)Math.Cos(r.Th0) * r.R0 + wob; q.Y = y; q.Z = 1f;
            q.Size = r.S; q.A = r.A0 + r.Va * age * 0.3f; q.Lift = 0f;
            return q;
        }

        private void DrawRock(PxPainter p, Q q, Rock r, bool back)
        {
            int n = 6;
            float R = Math.Max(0.9f, q.Size), ca = (float)Math.Cos(q.A), sa = (float)Math.Sin(q.A);
            uint lit = PxColor.Mix(_S[4], _C[6], 0.3f + 0.6f * q.Lift);
            float Rad(float ang)
            {
                float f = ((((ang / PxMath.TAU) * n) % n) + n) % n;
                int ii = (int)Math.Floor(f); float kk = f - ii;
                return R * (0.75f + 0.35f * PxMath.Lerp(PxMath.Rand(r.Id, ii), PxMath.Rand(r.Id, (ii + 1) % n), kk));
            }
            if (q.Lift > 0.15f && !back)
            {
                p.Line(q.Px, q.Py, q.X, q.Y, u => u > 0.6f ? _C[5] : _C[3], u => 0.7f * u);
                for (int i = 1; i <= 3; i++)
                    p.Disc(PxMath.Lerp(q.X, q.Px, i / 3f), PxMath.Lerp(q.Y, q.Py, i / 3f) + 1f,
                        R * (0.5f + 0.25f * i), PxColor.Mix(_S[3], _C[5], 0.4f), 0.22f * (1f - i / 4f) * q.Lift);
            }
            p.Shade(q.X - R - 2f, q.Y - R - 2f, q.X + R + 2f, q.Y + R + 2f, (x, y, o) =>
            {
                float dx = x - q.X, dy = y - q.Y;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                float d = (float)Math.Sqrt(u * u + v * v), e = Rad((float)Math.Atan2(v, u));
                if (d > e + 0.8f) return;
                if (d > e) o.C = _S[0];
                else if (back) o.C = dy < -0.3f * R ? _S[3] : _S[1];
                else if (dy < -0.45f * R) o.C = q.Lift > 0.35f && d > e - 1f ? _C[6] : lit;
                else if (dy < -0.1f * R) o.C = dx < 0 ? _S[4] : _S[3];
                else o.C = dy > 0.35f * R ? _S[1] : _S[2];
            });
            if (!back && q.Lift > 0f) p.Glow(q.X, q.Y - R, 5f + R, _C[5], 0.25f * q.Lift);
        }

        private void Pod(PxPainter p, float t, uint[] C, uint[] H, float y0)
        {
            float y = (float)Math.Round(y0);
            p.Shade(-21f, y - 12f, 21f, y + 6f, (x, yy, o) =>
            {
                float dy = yy - y;
                float cx = x / 8.5f, cy = (dy + 5f) / 6f;
                if (cy < 0f && cx * cx + cy * cy <= 1f)
                {
                    float d = cx * cx + cy * cy, l = -cx * 0.6f - cy * 0.8f;
                    o.C = d > 0.8f ? _H[0] : l > 0.85f ? PxColor.White : l > 0.6f ? _C[6] : l > 0.2f ? _C[4] : _C[3];
                    return;
                }
                float hx = x / 20f, hy = (dy + 0.5f) / 4.5f;
                if (dy <= 0f && hx * hx + hy * hy <= 1f)
                {
                    float d = hx * hx + hy * hy, l = -hx * 0.55f - hy * 0.7f;
                    o.C = d > 0.88f ? _H[0] : dy == -2f ? _H[1] : l > 0.55f ? _H[5] : l > 0.25f ? _H[4] : l > -0.1f ? _H[3] : _H[2];
                    return;
                }
                float w = 19.5f - dy * 2.4f;
                if (dy > 0f && dy <= 5f && Math.Abs(x) <= w)
                    o.C = Math.Abs(x) > w - 1f ? _H[0] : dy == 1f ? _H[2] : dy >= 4f && Math.Abs(x) < 9f ? _C[3] : _H[1];
            });
            for (int i = 0; i < 6; i++)
            {
                float lx = -15f + i * 6f;
                float k = 0.5f + 0.5f * (float)Math.Cos(PxMath.TAU * (4f * (t / Duration) - i / 6f));
                p.Px(lx, y + 1f, k > 0.7f ? PxColor.White : k > 0.35f ? _C[5] : _C[2]);
                if (k > 0.5f) p.Glow(lx, y + 1f, 5f, _C[5], 0.35f * k);
            }
            p.Ellipse(0f, y + 5.5f, 7.5f, 2.2f, d => d < 0.45f ? PxColor.White : d < 0.75f ? _C[6] : d < 0.9f ? _C[5] : _C[3]);
        }

        private static void Hoop(PxPainter p, float y, float rx, uint c, bool back)
        {
            float ry = rx * 0.17f;
            int n = (int)Math.Ceiling(rx * 7f);
            for (int i = 0; i < n; i++)
            {
                float g = (i / (float)n) * PxMath.TAU, s = (float)Math.Sin(g);
                if ((s >= 0f) != back) continue;
                p.Px((float)Math.Cos(g) * rx, y + s * ry, c);
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            for (float y = -6f; y <= 6f; y++)
                for (float x = -BOTW; x <= BOTW; x++)
                {
                    float d = (float)Math.Sqrt(((x + 0.5f) / BOTW) * ((x + 0.5f) / BOTW) + ((y + 0.5f) / 5.5f) * ((y + 0.5f) / 5.5f));
                    if (d <= 1f) p.Blend(x + 0.5f, y + 0.5f, d < 0.35f ? _C[6] : _C[5], 0.2f + 0.55f * (float)Math.Pow(1f - d, 1.5f));
                }
            Hoop(p, 0f, BOTW + 1f, _C[5], true);
            _ghosts.At(_t).Draw(p, "back");
            foreach (var r in _rocks)
            {
                float age = PxScifiLib.Since(_t, r.Born, Duration);
                if (age >= LIFE) continue;
                var q = RockAt(r, age);
                if (q.Z < 0f && q.Lift > 0f) DrawRock(p, q, r, true);
            }
        }

        public void Draw(PxPainter p)
        {
            float ph = _t / Duration;
            float podY = LENS - 5f + 1.5f * (float)Math.Sin(PxMath.TAU * 2f * ph);

            // 光锥
            for (float y = (float)Math.Ceiling(LENS + 3f); y < 0f; y++)
            {
                float w = Half(y), v = (y - LENS) / -LENS;
                float pulse = PxMath.Wrap(v * 3.2f + ph * 6f, 1f) < 0.08f ? 1f : 0f;
                for (float x = (float)Math.Floor(-w) - 1f; x <= (float)Math.Ceiling(w); x++)
                {
                    float q = Math.Abs(x + 0.5f) / w;
                    if (q > 1f + 1.2f / w) continue;
                    if (q > 1f) p.Dot(x, y, _C[4], 0.6f - 0.3f * v);
                    else if (q > 1f - 1f / w) p.Px(x, y, v < 0.2f ? PxColor.White : v < 0.45f ? _C[6] : _C[5]);
                    else
                    {
                        int curtain = 0;
                        for (int s = 0; s < 4; s++)
                            if (Math.Abs((x + 0.5f) / w - (PxMath.Rand(_seed, s, 7) - 0.5f) * 1.4f - 0.12f * (float)Math.Sin(PxMath.TAU * ph + s * 1.7f)) < 0.045f) curtain = 1;
                        float core = (1f - q) * (1f - q) * (float)Math.Pow(1f - v, 1.6f);
                        float a = 0.08f + 0.22f * (float)Math.Pow(q, 4f) + 0.6f * core + 0.12f * pulse + 0.18f * curtain;
                        p.Blend(x + 0.5f, y + 0.5f, core > 0.45f ? PxColor.White : curtain == 1 || pulse > 0f || v < 0.35f ? _C[5] : _C[4], PxMath.Clamp(a));
                    }
                }
                if (((int)y & 3) == 0) foreach (var s in new[] { -1f, 1f }) p.Glow(s * w, y, 8f, _C[4], 0.18f);
            }

            // 爬升光环
            for (int i = 0; i < 5; i++)
            {
                float k = PxScifiLib.Since(_t, (i / 5f) * Duration, Duration) / 1.1f;
                if (k >= 1f) continue;
                float y = PxMath.Lerp(0f, LENS + 5f, PxMath.InQuad(k));
                float w = Half(y) + 1f;
                Hoop(p, y, w, _C[3], true);
                Hoop(p, y, w, k < 0.12f ? PxColor.White : _C[6], false);
                p.Glow(0f, y + w * 0.17f, w + 4f, _C[5], 0.12f);
            }

            // 沿光束上提的光丝
            PxScifiLib.Cycle(_t, Duration, 22, _seed + 1, r => r.Range(0.6f, 1f), (age, life, r, i) =>
            {
                float k = age / life;
                float y = PxMath.Lerp(-2f, LENS + 5f, k * k);
                float w = Half(y);
                float x = r.Range(-0.85f, 0.85f) * w, L = 2f + 6f * k;
                p.Line(x, y, x, y + L, u => u < 0.3f ? PxColor.White : _C[5], Math.Min(1f, (1f - k) * 3f));
            });

            // 尘雾团
            PxScifiLib.Cycle(_t, Duration, 9, _seed + 3, r => r.Range(1.4f, 2f), (age, life, r, i) =>
            {
                float k = age / life;
                var h = Haul(r.Range(8f, 26f), r.Range(0f, PxMath.TAU), r.Sign(), 0.8f, k);
                p.Disc(h[0], h[1], PxMath.Lerp(4f, 1.5f, k), PxColor.Mix(_S[3], _C[5], 0.25f + 0.5f * k),
                    0.4f * Math.Min(1f, k * 6f) * (1f - k));
            });

            // 碎石螺旋
            PxScifiLib.Cycle(_t, Duration, 46, _seed + 2, r => r.Range(0.8f, 1.3f), (age, life, r, i) =>
            {
                float k = age / life;
                float r0 = r.Range(6f, 30f), th0 = r.Range(0f, PxMath.TAU), dir = r.Sign(), turns = r.Range(1f, 1.8f);
                bool mote = r.Chance(0.45f);
                var h = Haul(r0, th0, dir, turns, k);
                var h1 = Haul(r0, th0, dir, turns, k - (mote ? 0.13f : 0.06f));
                uint c = mote ? (r.Chance(0.5f) ? PxColor.White : _C[6]) : r.Pick(new[] { _S[3], _S[4], _S[4] });
                p.Line(h1[0], h1[1], h[0], h[1], u => u > 0.5f ? (h[2] > 0f ? c : PxColor.Scale(c, 0.7f)) : mote ? _C[4] : _S[2]);
                if (mote) { p.Px(h[0], h[1], PxColor.White); p.Glow(h[0], h[1], 4f, _C[5], 0.45f); }
            });

            // 微光闪烁
            PxScifiLib.Cycle(_t, Duration, 8, _seed + 4, r => 0.5f, (age, life, r, i) =>
            {
                float k = age / life;
                var h = Haul(r.Range(4f, 24f), r.Range(0f, PxMath.TAU), r.Sign(), 0.6f, r.Range(0.1f, 0.7f) + k * 0.15f);
                int arm = (int)Math.Round(2f * (float)Math.Sin(PxMath.PI * k));
                if (arm > 0) PxSim.Sparkle(p, h[0], h[1], arm, _C[6], _C[5], 0.4f);
            });

            foreach (var r in _rocks)
            {
                float age = PxScifiLib.Since(_t, r.Born, Duration);
                if (age >= LIFE) continue;
                var q = RockAt(r, age);
                if (q.Z >= 0f || q.Lift <= 0f) DrawRock(p, q, r, false);
                if (age > LIFE - 0.1f) PxSim.Sparkle(p, q.X, LENS + 3f, 5f, _C[6], _C[5], 0.5f);
            }
            foreach (var r in _rocks)
                PxScifiLib.Flash(p, _t, r.Born + LIFE - 0.08f, 0f, LENS + 3f, 30f, _C[5], 0.7f, 0.28f);

            _ghosts.At(_t).Draw(p, "front");
            Hoop(p, 0f, BOTW + 1f, PxColor.White, false);
            Hoop(p, 1f, BOTW, _C[5], false);
            Pod(p, _t, _C, _H, podY);

            float fl = 0.85f + 0.15f * (float)Math.Sin(PxMath.TAU * 6f * ph);
            p.Glow(0f, LENS + 6f, 36f, _C[5], 0.7f * fl);
            p.Glow(0f, LENS + 6f, 12f, PxColor.White, 0.7f * fl);
            for (float y = LENS + 16f; y < -8f; y += 14f) p.Glow(0f, y, Half(y) + 10f, _C[4], 0.16f);
            foreach (var x in new[] { -20f, 0f, 20f }) p.Glow(x, -2f, 22f, _C[4], 0.26f);
        }
    }
}
