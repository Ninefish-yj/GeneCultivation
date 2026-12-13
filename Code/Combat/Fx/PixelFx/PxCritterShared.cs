using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// critters 分类本线（frog/ghost/jellyfish/slime/snake/wisp）共用工具：离屏网格、循环粒子、
    /// 弹道、周期噪声、弹簧、火焰舌/火球/气泡/影子等图元。与本机线独占的 PxCritterLib 互不冲突。
    /// </summary>
    public static class PxCritterShared
    {
        /// <summary>循环相位：seed≠1 时把循环起点错开，一群同一种 critter 不会齐步走。</summary>
        public static float Shift(float t, float D, float seed = 1f)
        {
            return PxMath.Wrap(t + (seed - 1f) * 0.618f * D, D);
        }

        /// <summary>周期重复的确定性粒子：粒子 i 生于自己的相位，寿命 L 内每帧回调。</summary>
        public static void Cycle(float t, float period, int count, int seed, Func<PxMath.Rng, float> life,
            Action<float, float, PxMath.Rng, int> fn)
        {
            for (int i = 0; i < count; i++)
            {
                var g = new PxMath.Rng(unchecked((int)PxMath.Hash(seed, i, 911)));
                float born = g.Next() * period;
                float L = life(g);
                float age = PxMath.Wrap(t - born, period);
                for (; age < L; age += period) fn(age, L, new PxMath.Rng(unchecked((int)PxMath.Hash(seed, i))), i);
            }
        }

        /// <summary>inOutSine 缓动（0→1）。</summary>
        public static float InOutSine(float t)
        {
            return -(float)(Math.Cos(Math.PI * t) - 1.0) / 2f;
        }

        /// <summary>周期重复的确定性粒子：寿命为常数的重载。</summary>
        public static void Cycle(float t, float period, int count, int seed, float life,
            Action<float, float, PxMath.Rng, int> fn)
        {
            Cycle(t, period, count, seed, _ => life, fn);
        }

        /// <summary>闭形式飞行：(x,y) 从 (x0,y0) 以 (vx,vy) 出发，重力 g（向下为正）、线性阻力 drag。</summary>
        public static void Fly(float x0, float y0, float vx, float vy, float t, float g, float drag,
            out float x, out float y)
        {
            if (drag <= 0f)
            {
                x = x0 + vx * t;
                y = y0 + vy * t + 0.5f * g * t * t;
                return;
            }
            float f = (1f - (float)Math.Exp(-drag * t)) / drag;
            float vt = g / drag;
            x = x0 + vx * f;
            y = vt * t + (vy - vt) * f;
        }

        /// <summary>周期平滑值噪声，[-1,1]（循环不接缝）。对应上游 tileNoise((t/D)*F+off, 0.5, F, 0, seed)。</summary>
        public static float Lnoise(float t, float D, int F, float off = 0f, int seed = 0)
        {
            return PxMath.Pnoise((t / D) * F + off, F, seed);
        }

        /// <summary>阻尼弹簧摆动：age=0 时为 1，按 hz 频率振荡、damp 速率衰减。</summary>
        public static float Spring(float age, float hz, float damp)
        {
            if (age < 0f) return 0f;
            return (float)Math.Exp(-age * damp) * (float)Math.Cos(age * hz * PxMath.TAU);
        }

        /// <summary>过关键帧 [[x,value],...] 的曲线：首帧之前、末帧之后平直保持，段内 smoothstep 插值。</summary>
        public static float Curve(float x, float[,] list)
        {
            int n = list.GetLength(0);
            if (x <= list[0, 0]) return list[0, 1];
            for (int i = 1; i < n; i++)
            {
                float x0 = list[i - 1, 0], v0 = list[i - 1, 1], x1 = list[i, 0], v1 = list[i, 1];
                if (x <= x1)
                {
                    float u = (x - x0) / (x1 - x0 <= 0f ? 1f : x1 - x0);
                    return v0 + (v1 - v0) * u * u * (3f - 2f * u);
                }
            }
            return list[n - 1, 1];
        }

        /// <summary>弹道落点结果：抛体落地前返回位置/速度，落地后 landed=true、at 为落地时刻、lx 为落地点。</summary>
        public struct TossResult
        {
            public float X, Y, VX, VY;
            public bool Landed;
            public float At, Lx;
        }

        /// <summary>抛体从 (x,y) 以 (vx,vy) 抛出，重力 g（向下为正），在 y=floor 处停下。</summary>
        public static TossResult Toss(float x, float y, float vx, float vy, float age, float g, float floor = 0f)
        {
            float tl = g > 0f
                ? (-vy + (float)Math.Sqrt(Math.Max(0f, vy * vy + 2f * g * (floor - y)))) / g
                : float.PositiveInfinity;
            var r = new TossResult { VX = vx, VY = vy, At = tl, Lx = x + vx * tl };
            if (age < tl)
            {
                r.X = x + vx * age;
                r.Y = y + vy * age + 0.5f * g * age * age;
                r.VY = vy + g * age;
                r.Landed = false;
            }
            else
            {
                r.X = x + vx * tl;
                r.Y = floor;
                r.VX = 0f;
                r.VY = 0f;
                r.Landed = true;
            }
            return r;
        }

        /// <summary>软影子：中心实、边缘渐隐的椭圆叠加。</summary>
        public static void Shadow(PxPainter p, float cx, float cy, float rx, float ry, uint c, float a)
        {
            if (rx <= 0f || ry <= 0f || a <= 0f) return;
            for (int y = (int)Math.Floor(cy - ry); y <= (int)Math.Ceiling(cy + ry); y++)
                for (int x = (int)Math.Floor(cx - rx); x <= (int)Math.Ceiling(cx + rx); x++)
                {
                    float d = ((x + 0.5f - cx) / rx) * ((x + 0.5f - cx) / rx)
                            + ((y + 0.5f - cy) / ry) * ((y + 0.5f - cy) / ry);
                    if (d < 1f) p.Blend(x, y, c, a * (float)Math.Pow(1f - d, 0.7));
                }
        }

        // ---- 火焰舌 / 火球 / 气泡（改编自 Sprite Fusion 开源 fire、bubbles，MIT，Copyright 2026 Hugo Duprez） ----

        private static readonly float[,] FlameLayers =
        {
            { 1f, 1f, 6f }, { 0.76f, 0.86f, 4f }, { 0.54f, 0.68f, 2f }, { 0.3f, 0.42f, 0f }
        };

        /// <summary>
        /// 立在 (x,y) 的一团火舌：h 高、根部半宽 w、尖端摆 sx；四层嵌套下 9 级热色阶（heat[0] 白热）。
        /// only≥0 时只画指定层（0 外层…3 火心），便于多团火逐层叠成一团。
        /// </summary>
        public static void Tongue(PxPainter p, float x, float y, float h, float w, float sx, float t, float D,
            int n, uint[] heat, int only = -1)
        {
            if (h < 1f) return;
            int F1 = Math.Max(1, (int)Math.Round(9f * D));
            int F2 = Math.Max(1, (int)Math.Round(4f * D));
            for (int li = 0; li < FlameLayers.GetLength(0); li++)
            {
                if (only >= 0 && li != only) continue;
                float lw = FlameLayers[li, 0], lh = FlameLayers[li, 1], ri = FlameLayers[li, 2];
                float H = h * lh;
                uint col = heat[(int)ri];
                for (int r = 0; r <= H; r++)
                {
                    float u = r / Math.Max(1f, H);
                    float half = w * lw * (float)Math.Pow(1f - u, 0.85f) * Math.Min(1f, (r + 1.5f) / 3.5f)
                        + Lnoise(t, D, F1, r * 0.45f, n) * 0.5f;
                    float cx = x + sx * u * u * lh + Lnoise(t, D, F2, r * 0.2f, n + 7) * u * 1.1f;
                    if (half < 0.3f) continue;
                    for (int px = (int)Math.Round(cx - half); px <= (int)Math.Round(cx + half); px++)
                        p.Px(px, (float)Math.Round(y - r), col);
                }
            }
        }

        /// <summary>生命比例 k（1 新生…0 散尽）的一团火：暗边、亮心、舌尖、光晕。heat 为 bright-first 9 级。</summary>
        public static void FirePuff(PxPainter p, float x, float y, float k, float size, float seed, uint[] heat)
        {
            float age = 1f - k;
            int n = heat.Length;
            float hot = Math.Min(0.999f, (float)Math.Pow(age, 0.62f) + (seed % 1f) * 0.1f);
            int idx = Math.Min(n - 2, (int)Math.Floor(hot * (n - 1)));
            float r = size * (0.55f + 0.45f * Math.Min(1f, age * 7f)) * (1f - age * 0.55f);
            uint c = heat[idx];
            if (idx >= n - 2)
            {
                p.Disc(x, y, r, c, Math.Min(1f, k * 3f) * 0.85f);
                return;
            }
            p.Circle(x, y, r, heat[Math.Min(n - 1, idx + 2)]);
            p.Circle(x - r * 0.16f, y - r * 0.22f, r * 0.78f, c);
            if (r > 1.6f) p.Circle(x, y - r * 0.9f, r * 0.42f, c);
            if (idx <= 3 && r > 1.8f) p.Circle(x - r * 0.28f, y - r * 0.34f, r * 0.36f, heat[Math.Max(0, idx - 1)]);
            if (idx < 6) p.Glow(x, y, r * 2.4f + 2f, c, 0.18f * k);
        }

        /// <summary>
        /// 气泡：左上亮、右下暗，淡填充、白色高光、光晕。cols=[高光, 亮, 边, 暗]。
        /// 改编自 Sprite Fusion 开源 bubbles，MIT，Copyright 2026 Hugo Duprez。
        /// </summary>
        public static void Bubble(PxPainter p, float cx, float cy, float r, uint[] cols, float a = 1f, float wob = 0f)
        {
            uint HI = cols[0], LIT = cols[1], RIM = cols[2], SHADE = cols[3];
            if (r < 0.9f) { p.Dot(cx, cy, r < 0.7f ? RIM : LIT, a); return; }
            if (r < 1.5f)
            {
                int px = (int)Math.Floor(cx), py = (int)Math.Floor(cy);
                p.Dot(px, py, HI, a); p.Dot(px + 1, py, LIT, a);
                p.Dot(px, py + 1, RIM, a); p.Dot(px + 1, py + 1, SHADE, a);
                p.Glow(cx + 0.5f, cy + 0.5f, 3f, LIT, 0.12f * a);
                return;
            }
            float rx = r * (1f + wob), ry = r * (1f - wob);
            for (int y = (int)Math.Floor(cy - ry - 1); y <= (int)Math.Ceiling(cy + ry + 1); y++)
                for (int x = (int)Math.Floor(cx - rx - 1); x <= (int)Math.Ceiling(cx + rx + 1); x++)
                {
                    float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy) * r;
                    if (d > r + 0.5f) continue;
                    float l = (-dx - dy) / (float)Math.Sqrt(2f) / Math.Max(0.01f, d / r);
                    if (d > r - 0.6f) p.Dot(x, y, l > 0.45f ? LIT : l < -0.55f ? SHADE : RIM, a);
                }
            int hx = (int)Math.Round(cx - rx * 0.45f), hy = (int)Math.Round(cy - ry * 0.45f);
            p.Dot(hx, hy, HI, a);
            if (r >= 2.5f) { p.Dot(hx + 1, hy, LIT, a); p.Dot(hx, hy + 1, LIT, a); }
            if (r >= 2f) p.Dot((int)Math.Round(cx + rx * 0.5f), (int)Math.Round(cy + ry * 0.5f), LIT, a);
            p.Glow(cx, cy, r * 2.4f + 2f, RIM, 0.14f * a);
        }
    }

    /// <summary>
    /// critter 离屏小网格：在局部坐标里由分色部件拼成一只生物，可描 1px 外轮廓、按深度分色，
    /// 最后整体贴到画笔上（不透明点抖动淡出，半透明叠加）。移植自 critters/_lib.js 的 Grid。
    /// </summary>
    public sealed class PxCritterGrid
    {
        public sealed class ShadeOut
        {
            public float A = 1f;
            public int Tag;
        }

        public readonly int X0, Y0, W, H;
        private readonly uint[] _c;
        private readonly float[] _a;
        private readonly byte[] _tag;
        private byte[] _d;
        private readonly ShadeOut _o = new ShadeOut();

        public PxCritterGrid(int x0, int y0, int w, int h)
        {
            X0 = x0; Y0 = y0; W = w; H = h;
            _c = new uint[w * h];
            _a = new float[w * h];
            _tag = new byte[w * h];
        }

        public int Idx(float x, float y)
        {
            int ix = (int)Math.Floor(x) - X0, iy = (int)Math.Floor(y) - Y0;
            return ix < 0 || iy < 0 || ix >= W || iy >= H ? -1 : iy * W + ix;
        }

        public void Set(float x, float y, uint c, float a = 1f, int tag = 0)
        {
            int i = Idx(x, y);
            if (i >= 0 && c != 0u) { _c[i] = c; _a[i] = a; _tag[i] = (byte)tag; }
        }

        public uint Get(float x, float y)
        {
            int i = Idx(x, y);
            return i < 0 ? 0u : _c[i];
        }

        public void Erase(float x, float y)
        {
            int i = Idx(x, y);
            if (i >= 0) _c[i] = 0u;
        }

        /// <summary>盒内逐格着色：回调拿到格心 (x+0.5, y+0.5) 与可写的 A/Tag，返回 0 留空。</summary>
        public void Shade(float x0, float y0, float x1, float y1, Func<float, float, ShadeOut, uint> fn)
        {
            for (int y = (int)Math.Floor(y0); y <= (int)Math.Floor(y1); y++)
                for (int x = (int)Math.Floor(x0); x <= (int)Math.Floor(x1); x++)
                {
                    _o.A = 1f; _o.Tag = 0;
                    uint c = fn(x + 0.5f, y + 0.5f, _o);
                    if (c != 0u) Set(x, y, c, _o.A, _o.Tag);
                }
        }

        /// <summary>实心椭圆：颜色可为常数，或按归一化偏移 (nx,ny) 取色。</summary>
        public void Ellipse(float cx, float cy, float rx, float ry, Func<float, float, uint> c, float a = 1f)
        {
            if (rx <= 0f || ry <= 0f) return;
            Shade(cx - rx, cy - ry, cx + rx, cy + ry, (x, y, o) =>
            {
                float nx = (x - cx) / rx, ny = (y - cy) / ry;
                if (nx * nx + ny * ny > 1f) return 0u;
                o.A = a;
                return c(nx, ny);
            });
        }

        /// <summary>实心椭圆：常数色重载。</summary>
        public void Ellipse(float cx, float cy, float rx, float ry, uint c, float a = 1f)
        {
            Ellipse(cx, cy, rx, ry, (nx, ny) => c, a);
        }

        /// <summary>1px 线段：颜色可为常数或按进度 u 取色。</summary>
        public void Line(float x0, float y0, float x1, float y1, Func<float, uint> c, float a = 1f)
        {
            int n = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0))));
            for (int i = 0; i <= n; i++)
            {
                float u = i / (float)n;
                Set(x0 + (x1 - x0) * u, y0 + (y1 - y0) * u, c(u), a);
            }
        }

        /// <summary>1px 线段：常数色重载。</summary>
        public void Line(float x0, float y0, float x1, float y1, uint c, float a = 1f)
        {
            Line(x0, y0, x1, y1, u => c, a);
        }

        /// <summary>圆盘串成的管：尾巴、触手、腿。r 可按 u 变细，c 可按 (u, v) 取色（v=0 心、1 边）。</summary>
        public void Tube(IList<float[]> pts, Func<float, float> r, Func<float, float, uint> c, float a = 1f)
        {
            for (int k = 1; k < pts.Count; k++)
            {
                float ax = pts[k - 1][0], ay = pts[k - 1][1];
                float bx = pts[k][0], by = pts[k][1];
                float L = Math.Max(1f, (float)Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)));
                for (float s = 0f; s <= L; s += 0.5f)
                {
                    float u = (k - 1 + s / L) / (pts.Count - 1);
                    float rr = r(u);
                    float x = ax + (bx - ax) * s / L, y = ay + (by - ay) * s / L;
                    if (rr < 0.75f) { Set(x, y, c(u, 0f), a); continue; }
                    Shade(x - rr, y - rr, x + rr, y + rr, (px, py, o) =>
                    {
                        float d = (float)Math.Sqrt((px - x) * (px - x) + (py - y) * (py - y)) / rr;
                        o.A = a;
                        return d > 1f ? 0u : c(u, d);
                    });
                }
            }
        }

        /// <summary>实心多边形（奇偶规则）。</summary>
        public void Poly(IList<float[]> pts, Func<float, float, uint> c, float a = 1f)
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var q in pts)
            {
                x0 = Math.Min(x0, q[0]); x1 = Math.Max(x1, q[0]);
                y0 = Math.Min(y0, q[1]); y1 = Math.Max(y1, q[1]);
            }
            int n = pts.Count;
            Shade(x0, y0, x1, y1, (x, y, o) =>
            {
                bool inside = false;
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    float xi = pts[i][0], yi = pts[i][1], xj = pts[j][0], yj = pts[j][1];
                    if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) inside = !inside;
                }
                o.A = a;
                return inside ? c(x, y) : 0u;
            });
        }

        /// <summary>逐格填色深度（1 边缘…max 内腹），供后续按深度分色。</summary>
        public void Depths(int max = 4)
        {
            var d = new byte[W * H];
            var q = new List<int>();
            for (int i = 0; i < W * H; i++)
            {
                if (_c[i] == 0u) continue;
                int x = i % W, y = i / W;
                if (x == 0 || y == 0 || x == W - 1 || y == H - 1 || _c[i - 1] == 0u || _c[i + 1] == 0u
                    || _c[i - W] == 0u || _c[i + W] == 0u)
                { d[i] = 1; q.Add(i); }
            }
            for (int k = 0; k < q.Count; k++)
            {
                int i = q[k], v = d[i];
                if (v >= max) continue;
                foreach (int j in new[] { i - 1, i + 1, i - W, i + W })
                    if (j >= 0 && j < W * H && _c[j] != 0u && d[j] == 0) { d[j] = (byte)(v + 1); q.Add(j); }
            }
            for (int i = 0; i < W * H; i++) if (_c[i] != 0u && d[i] == 0u) d[i] = (byte)max;
            _d = d;
        }

        public int DepthAt(float x, float y)
        {
            int i = Idx(x, y);
            return i < 0 || _d == null ? 0 : _d[i];
        }

        public float AlphaAt(float x, float y)
        {
            int i = Idx(x, y);
            return i < 0 ? 0f : _a[i];
        }

        public void SetAlpha(float x, float y, float a)
        {
            int i = Idx(x, y);
            if (i >= 0) _a[i] = a;
        }

        /// <summary>外描边：c 为常数，或按 (x,y,nx,ny) 逐边取色（nx/ny 为向外方向），返回 0 留缺口。</summary>
        public void Outline(Func<float, float, float, float, uint> c, float a = 1f)
        {
            var src = (uint[])_c.Clone();
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x;
                    if (src[i] != 0u) continue;
                    bool l = x > 0 && src[i - 1] != 0u, r = x < W - 1 && src[i + 1] != 0u;
                    bool u = y > 0 && src[i - W] != 0u, d = y < H - 1 && src[i + W] != 0u;
                    if (!(l || r || u || d)) continue;
                    uint col = c(X0 + x, Y0 + y, (l ? 1f : 0f) - (r ? 1f : 0f), (u ? 1f : 0f) - (d ? 1f : 0f));
                    if (col != 0u) { _c[i] = col; _a[i] = a; _tag[i] = 255; }
                }
        }

        /// <summary>外描边：常数色重载。</summary>
        public void Outline(uint c, float a = 1f)
        {
            Outline((x, y, nx, ny) => c, a);
        }

        /// <summary>重写每个填色格：回调返回新色（0 擦除）。</summary>
        public void Recolor(Func<float, float, uint, float, int, uint> fn)
        {
            for (int i = 0; i < W * H; i++)
            {
                if (_c[i] == 0u) continue;
                uint nc = fn(X0 + (i % W), Y0 + (i / W), _c[i], _a[i], _tag[i]);
                _c[i] = nc;
            }
        }

        /// <summary>贴到画笔：不透明格按抖动淡出，半透明格叠加；dx/dy 为整像素偏移。</summary>
        public void Draw(PxPainter p, float fade = 1f, float dx = 0f, float dy = 0f)
        {
            int X = X0 + (int)Math.Round(dx), Y = Y0 + (int)Math.Round(dy);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x;
                    uint c = _c[i];
                    if (c == 0u) continue;
                    float a = _a[i];
                    if (a >= 0.999f) p.Dot(X + x, Y + y, c, fade);
                    else p.Blend(X + x, Y + y, c, a * fade);
                }
        }

        public PxCritterGrid Clear()
        {
            Array.Clear(_c, 0, _c.Length);
            Array.Clear(_tag, 0, _tag.Length);
            _d = null;
            return this;
        }
    }
}
