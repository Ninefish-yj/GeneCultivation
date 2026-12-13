using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 全息投影（上游 src/fx/scifi/hologram.js 移植）：地面投影筒射出光锥，托起一颗转动的线框水晶；
    /// 扫描线扫过，数据环环绕，闪烁、撕裂、抖动。112×104、原点 (56, 92)、时长 4s 循环、30fps、地面底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHologram : IPxEffect
    {
        public const int FrameW = 112;
        public const int FrameH = 104;
        public const int FrameOx = 56;
        public const int FrameOy = 92;
        public const float Duration = 4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("hologram", "全息投影",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float OY = -50f, RAD = 16f, LENS = -6f;

        private readonly uint[] _C;
        private readonly uint[] _H;
        private readonly uint _split;
        private readonly int _seed;
        private float _t;

        public PxHologram() : this(null, 21) { }

        public PxHologram(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#050c1e"), PxColor.Hex("#0a1f48"), PxColor.Hex("#123b80"), PxColor.Hex("#1d64b8"),
                PxColor.Hex("#2e98e8"), PxColor.Hex("#6cd0ff"), PxColor.Hex("#c8f0ff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _H = PxColor.Fit(new[]
            {
                PxColor.Hex("#0e0d14"), PxColor.Hex("#1e1c27"), PxColor.Hex("#312e3e"), PxColor.Hex("#4b4759"),
                PxColor.Hex("#6f6a82"), PxColor.Hex("#9d98b0")
            }, 6);
            _split = PxColor.Hex("#ff4fd8");
            _seed = seed;
        }

        private static readonly float[][] Verts = BuildVerts();

        private static float[][] BuildVerts()
        {
            var v = new List<float[]> { new[] { 0f, 1.45f, 0f }, new[] { 0f, -1.45f, 0f } };
            for (int i = 0; i < 6; i++)
            {
                float a = (i / 6f) * PxMath.TAU;
                v.Add(new[] { (float)Math.Cos(a) * 0.9f, 0.12f, (float)Math.Sin(a) * 0.9f });
            }
            return v.ToArray();
        }

        private static readonly int[][] Faces = BuildFaces();

        private static int[][] BuildFaces()
        {
            var f = new List<int[]>();
            for (int i = 0; i < 6; i++)
            {
                f.Add(new[] { 0, 2 + i, 2 + (i + 1) % 6 });
                f.Add(new[] { 1, 2 + (i + 1) % 6, 2 + i });
            }
            return f.ToArray();
        }

        private static readonly int[][] Edges = BuildEdges();

        private static int[][] BuildEdges()
        {
            var e = new List<int[]>();
            for (int i = 0; i < 6; i++)
            {
                e.Add(new[] { 0, 2 + i });
                e.Add(new[] { 1, 2 + i });
                e.Add(new[] { 2 + i, 2 + (i + 1) % 6 });
            }
            return e.ToArray();
        }

        private sealed class Tear { public int Y0, H, Dx; }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            int S = _seed;
            float ph = _t / Duration;
            int frame = (int)Math.Floor(_t * 30f);

            // 故障段：[起, 长, 强度]
            float gl = 0f;
            foreach (var g in new[] { new[] { 0.92f, 0.12f, 1f }, new[] { 2.55f, 0.2f, 1.4f }, new[] { 3.42f, 0.06f, 0.7f } })
                if (_t >= g[0] && _t < g[0] + g[1]) gl = Math.Max(gl, g[2]);
            bool flick = gl > 0f && PxMath.Rand(S, frame) < 0.5f;

            float cx = gl > 0f ? (PxMath.Rand(S, frame, 2) < 0.5f ? -2f : 2f) * gl : 0f;
            float cy = OY + 1.5f * (float)Math.Sin(PxMath.TAU * ph * 2f);

            // 本帧撕裂的横带
            var tears = new List<Tear>();
            if (gl > 0f)
                for (int i = 0; i < 2; i++)
                    tears.Add(new Tear
                    {
                        Y0 = (int)Math.Floor(cy - RAD + PxMath.Rand(S, frame, i) * RAD * 2f),
                        H = 2 + (int)Math.Floor(PxMath.Rand(S, frame, i, 1) * 4f),
                        Dx = (int)Math.Round((PxMath.Rand(S, frame, i, 2) - 0.5f) * 10f * gl)
                    });

            int TearAt(float y)
            {
                foreach (var t in tears) if (y >= t.Y0 && y < t.Y0 + t.H) return t.Dx;
                return 0;
            }

            void Put(float x, float y, uint c, float a = 1f)
            {
                int yy = (int)Math.Floor(y);
                if (flick && (yy & 1) != 0) return;
                int dx = TearAt(yy);
                if (dx != 0)
                {
                    p.Dot(x + dx, y, _split, a * 0.8f);
                    p.Dot(x + dx + Math.Sign(dx), y, c, a);
                    return;
                }
                p.Dot(x, y, c, a);
            }

            // 投影筒：钢鼓 + 顶部透镜 + 一圈灯
            p.Shade(-16f, -8f, 16f, 2f, (x, y, out_) =>
            {
                bool onTop = (x / 15f) * (x / 15f) + ((y + 5f) / 3f) * ((y + 5f) / 3f) <= 1f;
                bool side = Math.Abs(x) <= 15f && y > -5f && y <= 0f;
                if (!onTop && !side) return;
                if (onTop) out_.C = (x / 15f) * (x / 15f) + ((y + 5f) / 3f) * ((y + 5f) / 3f) > 0.8f ? H0() : y < -6f ? H5() : H3();
                else out_.C = Math.Abs(x) > 14f || y == 0f ? H0() : y == -4f ? H4() : x < -6f ? H3() : x > 6f ? H1() : H2();
            });
            p.Ellipse(0f, LENS + 0.5f, 5.5f, 1.6f, d => d < 0.4f ? PxColor.White : d < 0.8f ? C6() : C4());
            for (int i = 0; i < 4; i++)
            {
                float k = 0.5f + 0.5f * (float)Math.Cos(PxMath.TAU * (2f * ph - i / 4f));
                p.Px(-9f + i * 6f, -2f, k > 0.7f ? C6() : C3());
            }

            // 光锥：细而淡，越升越淡，扫描线爬升
            float top = cy + RAD * 1.3f;
            for (int y = (int)Math.Ceiling(top); y < (int)LENS; y++)
            {
                float v = (y - LENS) / (top - LENS);
                float w = PxMath.Lerp(4f, RAD + 4f, v);
                bool lineOn = PxMath.Wrap(y + _t * 24f, 5f) < 1f;
                for (int x = (int)Math.Floor(-w); x <= (int)Math.Ceiling(w); x++)
                {
                    float q = Math.Abs(x + 0.5f) / w;
                    if (q > 1f) continue;
                    if (q > 1f - 1f / w) Put(x, y, v < 0.5f ? C5() : C4());
                    else p.Blend(x + 0.5f, y + 0.5f, lineOn ? C5() : C4(),
                        (0.05f + 0.12f * (1f - v)) * (1f - 0.6f * q * q) + (lineOn ? 0.06f : 0f));
                }
            }
            p.Glow(0f, LENS, 12f, C5(), 0.6f);

            // 模型立足细环
            for (int i = 0; i < 56; i++)
            {
                float a = (i / 56f) * PxMath.TAU - ph * PxMath.TAU;
                float x = (float)Math.Cos(a) * (RAD + 4f);
                float y = top + (float)Math.Sin(a) * 3f;
                if (i % 7 < 5) Put(x, y, (float)Math.Sin(a) > 0f ? C6() : C4(), (float)Math.Sin(a) > 0f ? 1f : 0.7f);
            }
            p.GlowLine(-RAD - 4f, top, RAD + 4f, top, 4f, C4(), 0.2f);

            // 数据点穿锥而上
            PxScifiLib.Cycle(_t, Duration, 18, S + 1, r => r.Range(0.8f, 1.4f), (age, life, r, i) =>
            {
                float k = age / life;
                float y = PxMath.Lerp(LENS - 2f, top, k);
                float w = PxMath.Lerp(4f, RAD + 2f, k);
                Put(r.Range(-0.8f, 0.8f) * w, y, r.Chance(0.3f) ? PxColor.White : C5(), Math.Min(1f, (1f - k) * 2f));
            });

            // 模型：一转一圈，向我们倾斜
            float spin = PxMath.TAU * ph, tilt = 0.32f;
            var P3 = new List<float[]>();
            foreach (var v in Verts)
            {
                float x1 = v[0] * (float)Math.Cos(spin) + v[2] * (float)Math.Sin(spin);
                float z1 = -v[0] * (float)Math.Sin(spin) + v[2] * (float)Math.Cos(spin);
                float y2 = v[1] * (float)Math.Cos(tilt) - z1 * (float)Math.Sin(tilt);
                float z2 = v[1] * (float)Math.Sin(tilt) + z1 * (float)Math.Cos(tilt);
                P3.Add(new[] { cx + x1 * RAD, cy - y2 * RAD, z2 });
            }

            float scanY = PxMath.Lerp(cy + RAD * 1.5f, cy - RAD * 1.5f, ((ph * 2f) % 1f) / 0.8f);

            // 朝向我们的面，扫描线填色
            foreach (var f in Faces)
            {
                var a = P3[f[0]]; var b = P3[f[1]]; var c = P3[f[2]];
                float nz = (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]);
                if (nz >= 0f) continue;
                float shade = PxMath.Clamp(0.3f + 0.7f * ((a[2] + b[2] + c[2]) / 3f + 0.5f));
                var tri = new List<float[]> { a, b, c };
                PxScifiLib.PolyFill(p, tri, (x, y) =>
                {
                    return Math.Abs(y - scanY) < 2f ? C6() : shade > 0.6f ? C4() : C3();
                }, (x, y) =>
                {
                    int yy = (int)Math.Floor(y);
                    return (yy % 3 == 0 && !(flick && (yy & 1) != 0)) || Math.Abs(y - scanY) < 1.5f ? 1f : 0f;
                });
            }

            // 边：远边暗、近边亮，扫描线交叉处发热
            var edges = new List<float[]>();
            foreach (var e in Edges) edges.Add(new[] { P3[e[0]][0], P3[e[0]][1], (P3[e[0]][2] + P3[e[1]][2]) / 2f });
            edges.Sort((x, y) => x[2].CompareTo(y[2]));
            foreach (var e in Edges)
            {
                var A = P3[e[0]]; var B = P3[e[1]];
                float L = (float)Math.Sqrt((B[0] - A[0]) * (B[0] - A[0]) + (B[1] - A[1]) * (B[1] - A[1]));
                for (float d = 0f; d <= L; d += 0.5f)
                {
                    float x = PxMath.Lerp(A[0], B[0], d / L);
                    float y = PxMath.Lerp(A[1], B[1], d / L);
                    bool hot = Math.Abs(y - scanY) < 1.5f;
                    float z = (A[2] + B[2]) / 2f;
                    if (z < -0.15f) Put(x, y, hot ? C5() : C3(), 0.7f);
                    else Put(x, y, hot ? PxColor.White : z > 0.4f ? C6() : C5());
                }
            }

            // 顶点
            foreach (var q in P3)
            {
                if (q[2] < -0.15f) continue;
                Put(q[0], q[1], PxColor.White);
                p.Glow(q[0], q[1], 4f, C5(), 0.3f);
            }

            // 腰间虚线数据环
            for (int i = 0; i < 64; i++)
            {
                float a = (i / 64f) * PxMath.TAU + ph * PxMath.TAU * 2f;
                float x = cx + (float)Math.Cos(a) * (RAD + 9f);
                float y = cy + 3f + (float)Math.Sin(a) * 4f;
                if (Math.Floor(i / 3f) % 3 == 2) continue;
                Put(x, y, (float)Math.Sin(a) > 0f ? (i % 9 == 0 ? PxColor.White : C5()) : C3(), (float)Math.Sin(a) > 0f ? 1f : 0.6f);
            }

            // 光
            float lk = flick ? 0.5f : 1f;
            p.Glow(cx, cy, RAD * 2.2f, C4(), 0.36f * lk);
            p.Glow(cx, cy - RAD * 0.6f, RAD, C5(), 0.15f * lk);
            if (Math.Abs(scanY - cy) < RAD * 1.4f) p.GlowLine(cx - RAD, scanY, cx + RAD, scanY, 5f, C5(), 0.3f * lk);
            p.Glow(0f, -2f, 22f, C4(), 0.2f);
        }

        private uint C3() { return _C[3]; }
        private uint C4() { return _C[4]; }
        private uint C5() { return _C[5]; }
        private uint C6() { return _C[6]; }
        private uint H0() { return _H[0]; }
        private uint H1() { return _H[1]; }
        private uint H2() { return _H[2]; }
        private uint H3() { return _H[3]; }
        private uint H4() { return _H[4]; }
        private uint H5() { return _H[5]; }
    }
}
