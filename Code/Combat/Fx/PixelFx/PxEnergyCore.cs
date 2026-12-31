using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 能量核心（上游 src/fx/scifi/energy-core.js 移植）：品红等离子核心在钢笼中搏动，每拍甩出冲击波环，
    /// 两条倾斜环环绕其外，电弧跳向笼条并在落点溅出火花。112×100、原点 (56, 88)、时长 2.4s 循环、30fps、地面底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxEnergyCore : IPxEffect
    {
        public const int FrameW = 112;
        public const int FrameH = 100;
        public const int FrameOx = 56;
        public const int FrameOy = 88;
        public const float Duration = 2.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("energy-core", "能量核心",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        /// <summary>火系配色变体色阶（暗炭→深红→橙红→暖金→白），结构对齐上游品红色阶。</summary>
        public static readonly uint[] FirePalette =
        {
            PxColor.Hex("#160606"), PxColor.Hex("#3d0d08"), PxColor.Hex("#70180c"), PxColor.Hex("#b02a12"),
            PxColor.Hex("#f55a24"), PxColor.Hex("#ff9a4a"), PxColor.Hex("#ffd89a"), PxColor.Hex("#ffffff")
        };

        /// <summary>火系变体登记元数据（fire-core）：钢笼骨架不变，仅核心等离子体按暖橙红着色。</summary>
        public static readonly PxEffectMeta FireMeta = new PxEffectMeta("fire-core", "心火核心",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float CY = -36f, R0 = 11f, RC = 24f, TOPY = -64f, BOTY = -9f;
        private const float SLOT = 0.1f;
        private static readonly int NS = (int)Math.Round(Duration / SLOT);

        // [拍点, 强度, 是否重拍]
        private static readonly float[][] BEATS =
        {
            new[] { 0.05f, 1f, 1f }, new[] { 0.25f, 0.5f, 0f },
            new[] { 1.25f, 1f, 1f }, new[] { 1.45f, 0.5f, 0f },
        };

        private sealed class Bar { public float X, Z; }
        private sealed class Arc { public int S; public List<float[]> Path; public List<List<float[]>> Fk; }
        private sealed class RingDef { public float R, Tilt; public Func<float, float> Spin; }

        private readonly uint[] _C;
        private readonly uint[] _H;
        private readonly List<Bar> _bars = new List<Bar>();
        private readonly List<Arc> _arcs = new List<Arc>();
        private readonly List<RingDef> _rings = new List<RingDef>();
        private readonly PxGhosts _ghosts;
        private float _t;

        public PxEnergyCore() : this(null, 35) { }

        public PxEnergyCore(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1a0516"), PxColor.Hex("#3d0a33"), PxColor.Hex("#701560"), PxColor.Hex("#b0228f"),
                PxColor.Hex("#f53cd1"), PxColor.Hex("#ff86e6"), PxColor.Hex("#ffd2f6"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _H = PxColor.Fit(new[]
            {
                PxColor.Hex("#0e0d14"), PxColor.Hex("#1e1c27"), PxColor.Hex("#312e3e"), PxColor.Hex("#4b4759"),
                PxColor.Hex("#6f6a82"), PxColor.Hex("#9d98b0")
            }, 6);

            _ghosts = new PxGhosts(Duration, ground: x => 0f,
                box: (x, y) => x >= -54f && x <= 54f && y >= -98f && y <= 11f,
                sparks: new[] { PxColor.White, _C[6], _C[5], _C[4] }, haze: _C[5]);

            for (int i = 0; i < 6; i++)
            {
                float a = (i / 6f) * PxMath.TAU + PxMath.PI / 6f;
                _bars.Add(new Bar { X = RC * (float)Math.Sin(a), Z = (float)Math.Cos(a) });
            }

            _rings.Add(new RingDef { R = 17f, Tilt = 1.15f, Spin = t => PxMath.TAU * (t / Duration) });
            _rings.Add(new RingDef { R = 19f, Tilt = -0.9f, Spin = t => -PxMath.TAU * 2f * (t / Duration) + 1f });

            // 电弧：每个时隙可放一两条，重拍刚过更密
            var rn = PxScifiLib.RngOf(seed);
            for (int s = 0; s < NS; s++)
            {
                float ts = s * SLOT;
                bool hot = false;
                foreach (var b in BEATS)
                    if (b[2] > 0.5f && PxScifiLib.Since(ts, b[0], Duration) < 0.16f) hot = true;
                int n = hot ? 2 : 1;
                if (!hot && !rn.Chance(0.4f)) continue;
                var avail = _bars.FindAll(b => b.Z > -0.2f);
                for (int k = 0; k < n; k++)
                {
                    var bar = avail[rn.Int(0, avail.Count - 1)];
                    float ty = rn.Range(TOPY + 8f, BOTY - 6f);
                    float ang = (float)Math.Atan2(ty - CY, bar.X);
                    float sx = (float)Math.Cos(ang) * R0, sy = CY + (float)Math.Sin(ang) * R0;
                    float ex = bar.X - Math.Sign(bar.X) * 1.5f;
                    var path = PxArc.Bolt(rn, sx, sy, ex, ty, 0.3f, 4);
                    var fk = PxArc.Forks(rn, path, rn.Int(0, 1), 7f, 0.35f, 0.9f);
                    _arcs.Add(new Arc { S = s, Path = path, Fk = fk });
                    for (int i = 0; i < 5; i++)
                    {
                        float a2 = (float)Math.Atan2(ty - sy, bar.X - sx) + PxMath.PI + rn.Range(-1.2f, 1.2f);
                        float sp = rn.Range(60f, 170f);
                        _ghosts.Add(ts, PxKind.Spark, bar.X, ty,
                            (float)Math.Cos(a2) * sp, (float)Math.Sin(a2) * sp - 40f,
                            rn.Range(0.2f, 0.5f));
                    }
                }
            }

            // 每个重拍把微粒甩出核心
            foreach (var b in BEATS)
            {
                if (b[2] <= 0.5f) continue;
                for (int i = 0; i < 12; i++)
                {
                    float a = rn.Range(0f, PxMath.TAU), sp = rn.Range(40f, 110f);
                    _ghosts.Add(b[0] + 0.02f, PxKind.Mote, (float)Math.Cos(a) * R0, CY + (float)Math.Sin(a) * R0,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, rn.Range(0.25f, 0.5f),
                        rn.Pick(new[] { PxColor.White, _C[6], _C[5] }), 0.7f);
                }
            }
        }

        private float Env(float a)
        {
            return a < 0.03f ? a / 0.03f : (float)Math.Exp(-(a - 0.03f) / 0.12f);
        }

        private float PulseAt(float t)
        {
            float m = 0f;
            foreach (var b in BEATS)
                m = Math.Max(m, b[1] * Env(PxScifiLib.Since(t, b[0], Duration)));
            return m;
        }

        private float[] RingPt(float r, float tilt, float spin, float a)
        {
            float x = r * (float)Math.Cos(a), z0 = r * (float)Math.Sin(a);
            float y = -z0 * (float)Math.Sin(tilt), z = z0 * (float)Math.Cos(tilt);
            return new[]
            {
                x * (float)Math.Cos(spin) + z * (float)Math.Sin(spin),
                CY - y,
                -x * (float)Math.Sin(spin) + z * (float)Math.Cos(spin)
            };
        }

        private void Plinth(PxPainter p, float t, float pulse)
        {
            p.Shade(-30f, -10f, 30f, 2f, (x, y, o) =>
            {
                bool top = ((x / 29f) * (x / 29f) + ((y + 7f) / 4f) * ((y + 7f) / 4f)) <= 1f;
                bool side = Math.Abs(x) <= 29f && y > -7f && y <= 0f;
                if (!top && !side) return;
                if (top) o.C = ((x / 29f) * (x / 29f) + ((y + 7f) / 4f) * ((y + 7f) / 4f)) > 0.82f ? _H[0]
                    : y < -8f ? _H[5] : x < 0f ? _H[4] : _H[3];
                else o.C = Math.Abs(x) > 28f || y == 0f ? _H[0] : y == -6f ? _H[4] : x < -14f ? _H[3] : x > 14f ? _H[1] : _H[2];
            });
            for (int i = 0; i < 7; i++)
            {
                float x = -18f + i * 6f;
                float k = 0.5f + 0.5f * (float)Math.Cos(PxMath.TAU * (2f * (t / Duration) - i / 7f));
                p.Px(x, -3f, k > 0.75f ? PxColor.White : k > 0.4f ? _C[5] : _C[2]);
                if (k > 0.6f) p.Glow(x, -3f, 4f, _C[4], 0.3f * k);
            }
            p.Glow(0f, -8f, 26f, _C[4], 0.25f + 0.3f * pulse);
        }

        private void BarDraw(PxPainter p, Bar b, float pulse, bool back)
        {
            uint lit = back ? _C[3] : pulse > 0.5f ? _C[6] : _C[5];
            int inward = -Math.Sign(b.X);
            for (float y = TOPY + 2f; y < BOTY; y++)
                for (int i = -1; i <= 1; i++)
                {
                    bool face = i == inward;
                    p.Px(b.X + i, y, back ? (face ? lit : _H[1]) : face ? lit : i == 0 ? _H[3] : _H[1]);
                }
        }

        private void Hoop(PxPainter p, float y, float rx, bool near, float pulse)
        {
            int n = (int)Math.Ceiling(rx * 8f);
            for (int i = 0; i < n; i++)
            {
                float g = (i / (float)n) * PxMath.TAU, s = (float)Math.Sin(g);
                if ((s >= 0f) != near) continue;
                float x = (float)Math.Cos(g) * rx, yy = y + s * 4f;
                p.Px(x, yy, near ? (s > 0.6f ? _H[4] : _H[3]) : _H[1]);
                p.Px(x, yy + 1f, near ? _H[1] : _H[0]);
                if (near && s < 0.3f) p.Px(x, yy - 1f, pulse > 0.5f ? _C[5] : _C[3]);
            }
        }

        private void Core(PxPainter p, float t, float R, float pulse, int seed)
        {
            float ph = t / Duration;
            p.Shade(-R - 2f, CY - R - 2f, R + 2f, CY + R + 2f, (x, y, o) =>
            {
                float dx = x, dy = y - CY, d = (float)Math.Sqrt(dx * dx + dy * dy) / R;
                if (d > 1.1f) return;
                if (d > 1f) { o.C = _C[2]; return; }
                if (d > 0.9f) { o.C = dy < -R * 0.3f && dx < R * 0.3f ? _C[6] : _C[4]; return; }
                float a = (float)Math.Atan2(dy, dx);
                float n = 0.5f + 0.5f * PxScifiLib.TileFbm((a / PxMath.TAU) * 6f + ph * 6f + d * 1.5f,
                    d * 2.2f - ph * 4f, 6, 4, seed, 2);
                bool band = Math.Abs(n - 0.5f) < 0.05f + 0.05f * pulse;
                float heat = (1f - d) * (1f - d) + pulse * 0.45f;
                if (band) o.C = heat > 0.5f ? PxColor.White : heat > 0.2f ? _C[6] : _C[5];
                else o.C = heat > 0.7f ? _C[6] : heat > 0.42f ? _C[5] : heat > 0.2f ? _C[3] : n > 0.5f ? _C[2] : _C[1];
            });

            int f = (int)Math.Floor(t * 15f);
            var r = PxScifiLib.RngOf(seed, f, 5);
            for (int i = 0; i < 3; i++)
            {
                float a = (i / 3f) * PxMath.TAU + f * 0.7f + r.Range(-0.4f, 0.4f);
                var pts = PxArc.Bolt(r, 0f, CY, (float)Math.Cos(a) * R * 0.88f,
                    CY + (float)Math.Sin(a) * R * 0.88f, 0.32f, 3);
                PxScifiLib.Polyline(p, pts, u => u < 0.4f ? PxColor.White : _C[6]);
                float ex = pts[pts.Count - 1][0], ey = pts[pts.Count - 1][1];
                p.Px(ex, ey, PxColor.White);
                p.Glow(ex, ey, 4f, _C[5], 0.4f);
            }
            p.Circle(0f, CY, 1.8f + pulse * 2f, PxColor.White);
            // 玻璃高光：左上两点
            p.Px(-R * 0.45f, CY - R * 0.55f, PxColor.White);
            p.Px(-R * 0.45f + 1f, CY - R * 0.55f, _C[6]);
        }

        private void Ring(PxPainter p, float t, RingDef rg, bool front, float pulse)
        {
            float spin = rg.Spin(t), bead = (t / Duration) * PxMath.TAU * 3f;
            int n = (int)Math.Ceiling(rg.R * 9f);
            for (int i = 0; i < n; i++)
            {
                float a = (i / (float)n) * PxMath.TAU;
                var q = RingPt(rg.R, rg.Tilt, spin, a);
                if ((q[2] >= 0f) != front) continue;
                float u = PxMath.Wrap(a - bead, PxMath.TAU) / PxMath.TAU;
                bool head = u > 0.9f;
                p.Px(q[0], q[1], head ? PxColor.White : !front ? _C[3] : q[2] > 0.5f * rg.R || pulse > 0.6f ? _C[6] : _C[5]);
            }
            if (front)
            {
                var q = RingPt(rg.R, rg.Tilt, spin, bead);
                p.Glow(q[0], q[1], 6f, _C[5], 0.5f);
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float pulse = PulseAt(_t);
            Hoop(p, BOTY, RC, false, pulse);
            Hoop(p, TOPY, RC, false, pulse);
            foreach (var b in _bars) if (b.Z < 0f) BarDraw(p, b, pulse, true);
            foreach (var rg in _rings) Ring(p, _t, rg, false, pulse);
        }

        public void Draw(PxPainter p)
        {
            float pulse = PulseAt(_t);
            float R = R0 * (1f + 0.14f * pulse);
            Plinth(p, _t, pulse);
            Core(p, _t, R, pulse, 35);
            foreach (var rg in _rings) Ring(p, _t, rg, true, pulse);
            foreach (var b in _bars) if (b.Z >= 0f) BarDraw(p, b, pulse, false);
            Hoop(p, BOTY, RC, true, pulse);
            Hoop(p, TOPY, RC, true, pulse);

            // 顶部钢帽 + 发射极
            p.Shade(-15f, TOPY - 7f, 15f, TOPY, (x, y, o) =>
            {
                float d = (x / 14.5f) * (x / 14.5f) + ((y - TOPY) / 6.5f) * ((y - TOPY) / 6.5f);
                if (d > 1f) return;
                float l = -x * 0.05f - (y - TOPY) * 0.12f;
                o.C = d > 0.8f ? _H[0] : l > 0.55f ? _H[5] : l > 0.3f ? _H[4] : _H[3];
            });
            p.Px(0f, TOPY - 7f, pulse > 0.4f ? PxColor.White : _C[5]);
            p.Glow(0f, TOPY - 7f, 5f, _C[4], 0.4f + 0.4f * pulse);

            // 本时隙放出的电弧
            int s = (int)Math.Floor(_t / SLOT) % NS;
            float slotBase = (float)Math.Floor(_t / SLOT) * SLOT;
            float k = 1f - (_t - slotBase) / SLOT;
            foreach (var a in _arcs)
            {
                if (a.S != s) continue;
                PxScifiLib.StrokeArc(p, a.Path, _C[2], _C[5], _C[4], k);
                foreach (var f in a.Fk) PxScifiLib.StrokeArc(p, f, _C[2], _C[5], _C[4], k, 0.6f);
                float ex = a.Path[a.Path.Count - 1][0], ey = a.Path[a.Path.Count - 1][1];
                p.Glow(ex, ey, 8f, _C[5], 0.6f * k);
            }

            // 重拍冲击波环
            foreach (var b in BEATS)
            {
                float age = PxScifiLib.Since(_t, b[0], Duration);
                if (b[2] <= 0.5f || age > 0.45f) continue;
                float q = age / 0.45f, r = R0 + 34f * PxMath.OutCubic(q);
                PxScifiLib.Ring(p, 0f, CY, r, Math.Max(1f, 3f * (1f - q)),
                    v => q < 0.25f ? PxColor.White : q < 0.5f ? _C[6] : _C[5], v => 1.1f - q);
                p.GlowRing(0f, CY, r, 6f, _C[4], 0.35f * (1f - q));
            }

            _ghosts.At(_t).Draw(p);
            p.Glow(0f, CY, 46f, _C[4], 0.2f + 0.3f * pulse);
            p.Glow(0f, CY, 9f, PxColor.White, 0.35f + 0.4f * pulse);
        }
    }
}
