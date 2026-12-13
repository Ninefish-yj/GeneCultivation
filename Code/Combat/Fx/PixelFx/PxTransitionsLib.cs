using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 转场公共件（上游 src/fx/transitions/_lib.js 移植）：320×180 全屏擦除类转场共用。
    /// 水平场 LevelField、凸多边形扫描填充 FillConvex、半平面切割 HalfPlane、八芒星 Glint、
    /// 按索引直写帧的 PixelWriter，以及上游 ease 中本侧 PxMath 尚未收录的两条曲线。
    /// 所有转场原点 (0,0)、不旋转，故局部坐标即屏幕坐标。
    /// </summary>
    public static class PxTransitionsLib
    {
        public const int W = 320;
        public const int H = 180;

        // ---- ease 补全（PxMath 已有的不再重复）----

        public static float InOutCubic(float t)
        {
            t = PxMath.Clamp(t);
            return t < 0.5f ? 4f * t * t * t : 1f - (float)Math.Pow(-2f * t + 2f, 3) / 2f;
        }

        /// <summary>粒子寿命截断：不超过剩余到 end 的时间。</summary>
        public static float LifeLeft(float life, float t, float end)
        {
            return Math.Min(life, end - t);
        }

        /// <summary>
        /// 屏幕标量场：fn(x+0.5,y+0.5) 取值；G 为梯度长度倒数（(k-f[i])*G[i] 约等于到等值面的像素距离），
        /// Ny 为梯度竖直分量（-1 朝上 .. 1 朝下）；Order 按 f 升序排列像素索引，Below(v) 给出 f&lt;v 的像素数。
        /// </summary>
        public sealed class LevelField
        {
            public readonly float[] F;
            public readonly float[] G;
            public readonly float[] Ny;
            public readonly int[] Order;
            public float Lo, Hi;
            private readonly float[] _sorted;

            public LevelField(Func<float, float, float> fn, float gmin = 0.45f, float gmax = 3f)
            {
                int n = W * H;
                F = new float[n];
                G = new float[n];
                Ny = new float[n];
                Order = new int[n];
                Lo = float.MaxValue;
                Hi = float.MinValue;
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int i = y * W + x;
                        float v = fn(x + 0.5f, y + 0.5f);
                        F[i] = v;
                        if (v < Lo) Lo = v;
                        if (v > Hi) Hi = v;
                        Order[i] = i;
                    }
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int xa = Math.Max(0, x - 1), xb = Math.Min(W - 1, x + 1);
                        int ya = Math.Max(0, y - 1), yb = Math.Min(H - 1, y + 1);
                        int i = y * W + x;
                        float gx = (F[y * W + xb] - F[y * W + xa]) / (xb - xa);
                        float gy = (F[yb * W + x] - F[ya * W + x]) / (yb - ya);
                        float L = (float)Math.Sqrt(gx * gx + gy * gy);
                        G[i] = 1f / PxMath.Clamp(L, gmin, gmax);
                        Ny[i] = L > 1e-6f ? gy / L : 0f;
                    }
                Array.Sort(Order, (a, b) => F[a].CompareTo(F[b]));
                _sorted = new float[n];
                for (int k = 0; k < n; k++) _sorted[k] = F[Order[k]];
            }

            /// <summary>Order 中值小于 v 的切片长度（f &lt; v 为 Order[0 .. Below(v))）。</summary>
            public int Below(float v)
            {
                int a = 0, b = _sorted.Length;
                while (a < b)
                {
                    int m = (a + b) >> 1;
                    if (_sorted[m] < v) a = m + 1;
                    else b = m;
                }
                return a;
            }
        }

        /// <summary>凸多边形 [[x,y],...] 逐行扫描填充，裁剪到屏幕；c 可为常量或逐像素颜色（0 跳过）。</summary>
        public static void FillConvex(PxPainter p, IList<float[]> pts, uint c, float a = 1f)
        {
            Fill(p, pts, null, c, a);
        }

        public static void FillConvex(PxPainter p, IList<float[]> pts, Func<float, float, uint> fn, float a = 1f)
        {
            Fill(p, pts, fn, 0u, a);
        }

        private static void Fill(PxPainter p, IList<float[]> pts, Func<float, float, uint> fn, uint c, float a)
        {
            if (pts == null || pts.Count < 3) return;
            float y0 = float.MaxValue, y1 = float.MinValue;
            for (int k = 0; k < pts.Count; k++)
            {
                if (pts[k][1] < y0) y0 = pts[k][1];
                if (pts[k][1] > y1) y1 = pts[k][1];
            }
            int r0 = Math.Max(0, (int)Math.Ceiling(y0 - 0.5f));
            int r1 = Math.Min(H - 1, (int)Math.Floor(y1 - 0.5f));
            int n = pts.Count;
            for (int y = r0; y <= r1; y++)
            {
                float yc = y + 0.5f;
                float xl = float.MaxValue, xr = float.MinValue;
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    float xi = pts[i][0], yi = pts[i][1];
                    float xj = pts[j][0], yj = pts[j][1];
                    if (yi > yc == yj > yc) continue;
                    float x = xi + ((yc - yi) * (xj - xi)) / (yj - yi);
                    if (x < xl) xl = x;
                    if (x > xr) xr = x;
                }
                int c0 = Math.Max(0, (int)Math.Ceiling(xl - 0.5f));
                int c1 = Math.Min(W - 1, (int)Math.Floor(xr - 0.5f));
                for (int x = c0; x <= c1; x++)
                {
                    uint col = fn != null ? fn(x + 0.5f, yc) : c;
                    if (col == 0u) continue;
                    p.Put(x, y, col, a);
                }
            }
        }

        /// <summary>多边形被过 (cx,cy)、法线 (nx,ny) 分割后，法线所指一侧的顶点（含交点插值）。</summary>
        public static List<float[]> HalfPlane(IList<float[]> pts, float cx, float cy, float nx, float ny)
        {
            var side = new Func<float[], float>(q => (q[0] - cx) * nx + (q[1] - cy) * ny);
            var outp = new List<float[]>();
            for (int i = 0; i < pts.Count; i++)
            {
                var a = pts[i];
                var b = pts[(i + 1) % pts.Count];
                float sa = side(a), sb = side(b);
                if (sa >= 0f) outp.Add(new[] { a[0], a[1] });
                if (sa >= 0f != sb >= 0f)
                {
                    float k = sa / (sa - sb);
                    outp.Add(new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k });
                }
            }
            return outp;
        }

        /// <summary>旋转八芒星闪光：长轴白心→c1→c2，短对角 c1/c2，近心加粗，两圈光晕。</summary>
        public static void Glint(PxPainter p, float x, float y, float L, float ang, uint c1, uint c2, float a = 1f)
        {
            if (L < 0.8f || a <= 0f) return;
            for (int i = 0; i < 8; i++)
            {
                bool diag = i % 2 == 1;
                float an = ang + (i * PxMath.TAU) / 8f;
                float len = diag ? L * 0.42f : L;
                float ca = (float)Math.Cos(an), sa = (float)Math.Sin(an);
                for (float d = 0f; d <= len; d += 0.5f)
                {
                    float u = d / len;
                    uint col = diag ? (u < 0.5f ? c1 : c2)
                        : u < 0.3f ? PxColor.White : u < 0.65f ? c1 : c2;
                    p.Dot(x + ca * d, y + sa * d, col, a * (u < 0.7f ? 1f : 1f - (u - 0.7f) / 0.35f));
                    if (!diag && u < 0.22f && L > 4f)
                    {
                        p.Dot(x + ca * d - sa, y + sa * d + ca, c1, a);
                        p.Dot(x + ca * d + sa, y + sa * d - ca, c1, a);
                    }
                }
            }
            p.Dot(x, y, PxColor.White, a);
            p.Glow(x, y, 4f + L * 1.4f, c1, 0.5f * a);
            p.Glow(x, y, 2f + L * 0.5f, PxColor.White, 0.4f * a);
        }

        /// <summary>按像素索引 i=y*W+x 直写帧（未旋转即直写 frame）。</summary>
        public sealed class PixelWriter
        {
            private readonly PxPainter _p;
            private int _sx, _sy;

            public PixelWriter(PxPainter p) { _p = p; }

            public void At(int i)
            {
                _sy = i / W;
                _sx = i % W;
            }

            public void Put(uint c, float a = 1f) { _p.Put(_sx, _sy, c, a); }
            public void Add(uint c, float k) { _p.Add(_sx, _sy, c, k); }
            public void Blend(uint c, float a) { _p.BlendPx(_sx, _sy, c, a); }
        }
    }
}
