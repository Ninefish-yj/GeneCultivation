using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天气特效公共件（上游 src/fx/weather/_lib.js 的移植）：整幅画布的局部盒、有序抖动阈值、
    /// 可平铺烘焙分形噪声、整圈次数飘落槽位、无缝正弦、循环噪声与八芒星闪光。
    /// 所有几何都在特效局部坐标里，跟着画笔镜像/旋转。
    /// </summary>
    public static class PxWeatherLib
    {
        public const float Tau = 6.283185307179586f;

        private static readonly float[] Bayer16 =
        {
            0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5
        };

        /// <summary>画布局部边界：x0 ≤ x < x1，y0 ≤ y < y1。</summary>
        public sealed class Box
        {
            public float X0, Y0, X1, Y1, W, H;
        }

        public static Box MakeBox(int w, int ox, int oy, int h)
        {
            return new Box { X0 = -ox, Y0 = -oy, X1 = w - ox, Y1 = h - oy, W = w, H = h };
        }

        /// <summary>有序抖动阈值（0..1）：a > bayer(x,y) 才落像素。</summary>
        public static float Bayer(int x, int y)
        {
            return (Bayer16[((y & 3) << 2) | (x & 3)] + 0.5f) / 16f;
        }

        /// <summary>整圈次数的无缝正弦：D 秒转 c 整圈，相位 ph（弧度）。</summary>
        public static float Wave(float t, float D, int c, float ph)
        {
            return (float)Math.Sin(Tau * c * t / D + ph);
        }

        /// <summary>确定性随机 [0,1)：与上游 rand(seed,i,j,n) 逐位对齐。</summary>
        public static float Rand(int seed, int i, int j, int n)
        {
            return PxMath.Rand(seed, i, j, n);
        }

        /// <summary>确定性随机 [0,1)：与上游 rand(seed,i,n) 对齐。</summary>
        public static float Rand(int seed, int i, int n)
        {
            return PxMath.Rand(seed, i, n);
        }

        /// <summary>
        /// 循环噪声（上游 loopNoise(phase, radius, seed)）：相位 0 与 1 同值，把相位投到圆上取 2D 值噪声。
        /// </summary>
        public static float LoopNoise(float phase, float radius, int seed)
        {
            float a = phase * Tau;
            return PxMath.Noise2((float)Math.Cos(a) * radius + 50f, (float)Math.Sin(a) * radius + 50f, seed);
        }

        /// <summary>可平铺烘焙分形噪声：w×h 格，cells 格点分辨率八度，取值 0..1，多在 0.5 附近。</summary>
        public sealed class Field
        {
            public readonly int W, H;
            public readonly float[] D;

            public Field(int seed, int w, int h) : this(seed, w, h, new[] { 4, 8, 16, 32 }) { }

            public Field(int seed, int w, int h, int[] cells)
            {
                W = w;
                H = h;
                D = new float[w * h];
                float amp = 0.5f, total = 0f;
                foreach (int n in cells)
                {
                    int cs = (int)Math.Round((float)w / n);
                    int rows = Math.Max(1, (int)Math.Round((float)h / cs));
                    for (int y = 0; y < h; y++)
                    {
                        for (int x = 0; x < w; x++)
                        {
                            float gx = x / (float)cs, gy = (y / (float)h) * rows;
                            int ix = (int)Math.Floor(gx), iy = (int)Math.Floor(gy);
                            float u = gx - ix, v = gy - iy;
                            float su = u * u * (3f - 2f * u), sv = v * v * (3f - 2f * v);
                            float At(int a, int b)
                            {
                                return PxMath.Rand(PxMath.WrapInt(a, n), PxMath.WrapInt(b, rows), seed, n);
                            }
                            float top = At(ix, iy) + (At(ix + 1, iy) - At(ix, iy)) * su;
                            float bot = At(ix, iy + 1) + (At(ix + 1, iy + 1) - At(ix, iy + 1)) * su;
                            D[y * w + x] += (top + (bot - top) * sv) * amp;
                        }
                    }
                    total += amp;
                    amp *= 0.5f;
                }
                for (int i = 0; i < D.Length; i++) D[i] /= total;
            }

            /// <summary>按自身格点在 (u,v) 取样，环绕边界，格间平滑（上游 sample）。</summary>
            public float Sample(float u, float v)
            {
                int x = (int)Math.Floor(u), y = (int)Math.Floor(v);
                float fx = u - x, fy = v - y;
                int m = W - 1, n = H - 1;
                int x0 = x & m, x1 = (x + 1) & m;
                int y0 = (y & n) * W, y1 = ((y + 1) & n) * W;
                float a = D[y0 + x0], b = D[y0 + x1], c = D[y1 + x0], e = D[y1 + x1];
                return a + (b - a) * fx + (c - a + (a - b - c + e) * fx) * fy;
            }
        }

        /// <summary>
        /// 一整圈 D 秒内飘落的粒子：n 个槽，每个整圈落 m 次（m ∈ [m0,m1]），每次落到新位置。
        /// fn(u, k, m, i)：u 0..1 走过当前一次下落，k 是次数（wrap(k,m) 给它自己的随机），m、槽位 i。
        /// </summary>
        public static void Trips(float t, float D, int n, int seed, int m0, int m1,
            Action<float, int, int, int> fn)
        {
            for (int i = 0; i < n; i++)
            {
                int m = m0 + (int)Math.Floor(Rand(seed, i, 72) * (m1 - m0 + 1));
                float s = (t / D) * m + Rand(seed, i, 71);
                int k = (int)Math.Floor(s);
                fn(s - k, k, m, i);
            }
        }

        /// <summary>一行的逐列着色出口：写实色 C（配 A，B=1 真混 / B=0 抖动），加光 L（配 K）。</summary>
        public sealed class Row
        {
            public readonly int W;
            public readonly uint[] C;
            public readonly float[] A;
            public readonly byte[] B;
            public readonly uint[] L;
            public readonly float[] K;

            public Row(int w)
            {
                W = w;
                C = new uint[w];
                A = new float[w];
                B = new byte[w];
                L = new uint[w];
                K = new float[w];
            }

            public void Reset()
            {
                Array.Clear(C, 0, C.Length);
                Array.Clear(K, 0, K.Length);
                Array.Clear(L, 0, L.Length);
                for (int i = 0; i < W; i++) { A[i] = 1f; B[i] = 0; }
            }

            public void FillC(uint c) { for (int i = 0; i < W; i++) C[i] = c; }
            public void FillA(float a) { for (int i = 0; i < W; i++) A[i] = a; }
            public void FillB(byte b) { for (int i = 0; i < W; i++) B[i] = b; }
        }

        /// <summary>整幅天空逐行着色器：fn(y) 按列填 R，本助手在框内落色 / 混色 / 加光。</summary>
        public static void Rows(PxPainter p, Box B, float y0, float y1, Action<float, Row> fn)
        {
            var R = new Row((int)B.W);
            y0 = Math.Max(B.Y0, (float)Math.Floor(y0));
            y1 = Math.Min(B.Y1 - 1f, (float)Math.Ceiling(y1));
            if (y0 > y1) return;
            for (float y = y0; y <= y1; y++)
            {
                R.Reset();
                fn(y + 0.5f, R);
                for (int i = 0; i < R.W; i++)
                {
                    float x = B.X0 + i;
                    uint c = R.C[i];
                    float kk = R.K[i];
                    if (c != 0u)
                    {
                        if (R.B[i] == 1) p.Blend(x, y, c, R.A[i]);
                        else p.Dot(x, y, c, R.A[i]);
                    }
                    if (kk > 0f) p.Light(x, y, R.L[i] != 0u ? R.L[i] : c, kk);
                }
            }
        }

        private static readonly int[][] Cross =
        {
            new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }
        };
        private static readonly int[][] Diag =
        {
            new[] { 1, 1 }, new[] { 1, -1 }, new[] { -1, 1 }, new[] { -1, -1 }
        };

        /// <summary>八芒星闪光（上游 sim.sparkle）：轴臂长 arm，远端换 tip，中心白芯加一圈光。</summary>
        public static void Sparkle(PxPainter p, float x, float y, int arm, uint c, uint tip, float k)
        {
            int n = arm;
            if (n < 1) return;
            int X = (int)Math.Round(x), Y = (int)Math.Round(y);
            for (int d = 1; d <= n; d++)
            {
                uint cc = d > n * 0.6f ? tip : c;
                foreach (var q in Cross) p.Px(X + q[0] * d, Y + q[1] * d, cc);
            }
            if (n >= 3) foreach (var q in Diag) p.Px(X + q[0], Y + q[1], c);
            if (n >= 6) foreach (var q in Diag) p.Px(X + q[0] * 2, Y + q[1] * 2, tip);
            p.Px(X, Y, PxColor.White);
            p.Glow(x, y, 4f + n * 2f, c, k);
        }

        /// <summary>逐像素盒着色器出口（对应上游 pass 的 out）：C 写实色（配 A，B=1 真混 / B=0 抖动），L/K 加光。</summary>
        public sealed class PassOut
        {
            public uint C;
            public float A = 1f;
            public byte B;
            public uint L;
            public float K;
        }

        /// <summary>
        /// 整幅盒逐像素着色器（上游 _lib.js pass 的非旋转分支）：fn(x, y, out) 决定色/透明度/加光；
        /// B=1 走半透明 Blend，B=0 走有序抖动 Dot，K>0 加 Light。
        /// </summary>
        public static void Pass(PxPainter p, Box B, float y0, float y1, Action<float, float, PassOut> fn)
        {
            y0 = Math.Max(B.Y0, (float)Math.Floor(y0));
            y1 = Math.Min(B.Y1 - 1f, (float)Math.Ceiling(y1));
            if (y0 > y1) return;
            var o = new PassOut();
            p.Each(B.X0, y0, B.X1, y1, (x, y, sx, sy) =>
            {
                o.C = 0u; o.A = 1f; o.B = 0; o.L = 0u; o.K = 0f;
                fn(x, y, o);
                if (o.C != 0u)
                {
                    if (o.B == 1) p.Blend(x, y, o.C, o.A);
                    else p.Dot(x, y, o.C, o.A);
                }
                if (o.K > 0f) p.Light(x, y, o.L != 0u ? o.L : o.C, o.K);
            });
        }

        /// <summary>一条分叉雷电路径：pts 折线、w 粗细（主干 1、枝杈 <1）、depth 递归层。</summary>
        public sealed class TreeBranch
        {
            public List<float[]> Pts = new List<float[]>();
            public float W;
            public int Depth;
        }

        /// <summary>
        /// 中点位移分叉雷电路径（上游 _lib.js tree）：主干逐级细分到 ~3px，按概率剥出枝杈（枝杈再分杈）。
        /// </summary>
        public static List<TreeBranch> Tree(PxMath.Rng R, float x0, float y0, float x1, float y1,
            float jag = 0.3f, float forks = 0.4f, float w = 1f, int depth = 0)
        {
            var outp = new List<TreeBranch>();
            float L = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
            var pts = new List<float[]> { new[] { x0, y0 }, new[] { x1, y1 } };
            float off = L * jag;
            while (pts.Count < 2 + L / 3)
            {
                var nxt = new List<float[]> { pts[0] };
                for (int i = 0; i < pts.Count - 1; i++)
                {
                    float ax = pts[i][0], ay = pts[i][1], bx = pts[i + 1][0], by = pts[i + 1][1];
                    float l = (float)Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));
                    if (l <= 0f) l = 1f;
                    float o = R.Range(-off, off);
                    nxt.Add(new[]
                    {
                        (ax + bx) / 2f + (-(by - ay) / l) * o,
                        (ay + by) / 2f + ((bx - ax) / l) * o
                    });
                    nxt.Add(new[] { bx, by });
                }
                pts = nxt;
                off *= 0.52f;
            }
            outp.Add(new TreeBranch { Pts = pts, W = w, Depth = depth });
            if (depth < 2)
            {
                for (int i = 2; i < pts.Count - 3; i++)
                {
                    float prob = forks / (1 + depth) / Math.Max(4, pts.Count / 6);
                    if (!R.Chance(prob)) continue;
                    float ax = pts[i][0], ay = pts[i][1];
                    float bx = pts[Math.Min(pts.Count - 1, i + 3)][0], by = pts[Math.Min(pts.Count - 1, i + 3)][1];
                    float a = (float)Math.Atan2(by - ay, bx - ax) + R.Sign() * R.Range(0.35f, 0.95f);
                    float l = (L - (i / (float)pts.Count) * L) * R.Range(0.25f, 0.55f);
                    outp.AddRange(Tree(R, ax, ay, ax + (float)Math.Cos(a) * l, ay + (float)Math.Sin(a) * l,
                        jag * 1.1f, forks, w * 0.55f, depth + 1));
                }
            }
            return outp;
        }

        /// <summary>落地溅滴（上游 splash）：白皇冠一帧、外扩扁环、抛起回落的小滴。size 0..1（远→近）。</summary>
        public static void Splash(PxPainter q, float x, float z, float age, float size,
            (uint Hot, uint Cool) c, float h)
        {
            float L = 0.3f + 0.12f * size, u = age / L;
            if (u >= 1f) return;
            if (age < 0.07f)
            {
                q.Px(x, z - 1f, c.Hot);
                if (size > 0.3f)
                {
                    q.Px(x - 1f, z - 1f - (age > 0.035f ? 1f : 0f), c.Hot);
                    q.Px(x + 1f, z - 1f - (age > 0.035f ? 1f : 0f), c.Hot);
                }
                if (size > 0.65f && age > 0.03f)
                {
                    q.Px(x - 2f, z - 2f, c.Cool);
                    q.Px(x + 2f, z - 2f, c.Cool);
                }
            }
            float rx = 1f + (1.2f + 3.6f * size) * (float)Math.Sqrt(u);
            float ry = Math.Max(0.5f, rx * 0.26f);
            int n = (int)Math.Ceiling(rx * 6.5f);
            for (int j = 0; j < n; j++)
            {
                float a = (j / (float)n) * Tau, s = (float)Math.Sin(a);
                if (s < -0.25f) continue;
                q.Dot(x + (float)Math.Cos(a) * rx, z + s * ry,
                    u < 0.3f && s > 0f ? c.Hot : c.Cool,
                    u < 0.45f ? (s > 0.2f ? 1f : 0.7f) : (1f - u) * 1.6f * (s > 0.2f ? 1f : 0.6f));
            }
            int nd = size > 0.55f ? 3 : 2;
            int H = (int)Math.Floor(h * 1e6f);
            for (int d = 0; d < nd; d++)
            {
                float vx = (Rand(H, d, 1) - 0.5f) * 2f * (25f + 35f * size);
                float vy = -(55f + Rand(H, d, 2) * 70f * (0.5f + size));
                float y = z - 1f + vy * age + 475f * age * age;
                if (y > z - 0.5f || age > 0.34f) continue;
                float xx = x + vx * age;
                q.Px(xx, y, age < 0.12f ? c.Hot : c.Cool);
                if (vy + 950f * age < -40f) q.Dot(xx - vx * 0.012f, y + 1f, c.Cool, 0.7f);
            }
        }

        /// <summary>地面线 crisp 溅点（上游 crown）：白心/双臂隆起，再外扩成两段短划与小滴。返回是否仍在溅。</summary>
        public static bool Crown(PxPainter q, float x, float z, float age, float size,
            (uint Hot, uint Cool, uint White) c, float h)
        {
            float L = 0.22f + 0.14f * size, u = age / L;
            if (u >= 1f) return false;
            float X = (float)Math.Round(x), Z = (float)Math.Round(z);
            if (age < 0.1f)
            {
                int up = age < 0.033f ? 1 : age < 0.067f ? 2 : 2 + (size > 0.5f ? 1 : 0);
                q.Px(X, Z - 1f, age < 0.05f ? c.White : c.Hot);
                for (int d = 1; d <= Math.Min(up, size > 0.5f ? 3 : 1); d++)
                {
                    q.Px(X - d, Z - 1f - (d > 1 ? d - 1 : 0), d == 1 ? c.Hot : c.Cool);
                    q.Px(X + d, Z - 1f - (d > 1 ? d - 1 : 0), d == 1 ? c.Hot : c.Cool);
                }
            }
            if (u > 0.15f)
            {
                int w = (int)Math.Round(1f + (1.5f + 3.5f * size) * (float)Math.Sqrt(u));
                int gap = u > 0.55f ? Math.Max(0, w - 2) : -1;
                for (int d = -w; d <= w; d++)
                {
                    if (Math.Abs(d) > gap) q.Px(X + d, Z, Math.Abs(d) >= w - 1 && u < 0.6f ? c.Hot : c.Cool);
                }
            }
            int nd = size > 0.5f ? 2 : 1;
            int H = (int)Math.Floor(h * 1e6f);
            for (int d = 0; d < nd; d++)
            {
                float vx = (Rand(H, d, 1) - 0.5f) * 2f * (20f + 30f * size);
                float vy = -(50f + Rand(H, d, 2) * 60f * (0.4f + size));
                float y = Z - 1f + vy * age + 475f * age * age;
                if (y < Z - 0.5f && age < 0.3f)
                    q.Px(x + vx * age, y, age < 0.1f ? c.White : c.Hot);
            }
            return true;
        }
    }
}
