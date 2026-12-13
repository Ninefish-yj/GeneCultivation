using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 小动物类共用件（上游 src/fx/critters/_lib.js 逐函数移植）：循环相位 shift、关键帧曲线 curve、
    /// 无缝循环噪声 lnoise、阻尼摆 spring、抛体轨迹 toss、弹跳落地 bounce、离屏画板 Grid、
    /// 纯函数粒子群 Swarm、火焰舌 tongue、火焰团 firePuff、气泡 bubble、软阴影 shadow。
    /// 火焰舌/火团与气泡配方改编自 Sprite Fusion 的开源火焰与气泡
    /// （https://www.spritefusion.com/pixel-art-vfx/fire、/bubbles），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// </summary>
    public static class PxCritterLib
    {
        // ---- 纯函数 ----

        /// <summary>循环相位：seed≠1 时从循环里另一个点起跑，同一种小动物不会步调一致。</summary>
        public static float Shift(float t, float D, int seed = 1)
        {
            return PxMath.Wrap(t + (seed - 1) * 0.618f * D, D);
        }

        /// <summary>关键帧曲线 [[x, value], ...]：首尾之外平直保持，段内 Hermite 平滑。</summary>
        public static float Curve(float x, IList<float[]> list)
        {
            if (x <= list[0][0]) return list[0][1];
            for (int i = 1; i < list.Count; i++)
            {
                float x0 = list[i - 1][0], v0 = list[i - 1][1];
                float x1 = list[i][0], v1 = list[i][1];
                if (x <= x1)
                {
                    float u = (x - x0) / (x1 - x0 > 0f ? x1 - x0 : 1f);
                    return v0 + (v1 - v0) * u * u * (3f - 2f * u);
                }
            }
            return list[list.Count - 1][1];
        }

        /// <summary>tileNoise：x 方向每 F 格重复一圈，卷动整圈即可无缝循环。</summary>
        public static float TileNoise(float x, float y, int px, int py, int seed = 0)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            float fx = x - ix, fy = y - iy;
            float ux = fx * fx * (3f - 2f * fx), uy = fy * fy * (3f - 2f * fy);
            int x0 = px != 0 ? PxMath.WrapInt(ix, px) : ix;
            int x1 = px != 0 ? PxMath.WrapInt(ix + 1, px) : ix + 1;
            int y0 = py != 0 ? PxMath.WrapInt(iy, py) : iy;
            int y1 = py != 0 ? PxMath.WrapInt(iy + 1, py) : iy + 1;
            float a = PxMath.Rand(x0, y0, seed), b = PxMath.Rand(x1, y0, seed);
            float c = PxMath.Rand(x0, y1, seed), d = PxMath.Rand(x1, y1, seed);
            return PxMath.Lerp(PxMath.Lerp(a, b, ux), PxMath.Lerp(c, d, ux), uy) * 2f - 1f;
        }

        /// <summary>循环噪声：lnoise(t, D, F, off, seed) 沿一条火焰摆动仍能闭环。</summary>
        public static float Lnoise(float t, float D, int F, float off = 0f, int seed = 0)
        {
            return TileNoise((t / D) * F + off, 0.5f, F, 0, seed);
        }

        /// <summary>被踢一脚后的阻尼摆：age=0 为 1，按 hz 振铃、damp 衰减。</summary>
        public static float Spring(float age, float hz, float damp)
        {
            if (age < 0f) return 0f;
            return (float)Math.Exp(-age * damp) * (float)Math.Cos(age * hz * PxMath.TAU);
        }

        /// <summary>上游 ease.inOutSine：0→1→0 的正弦平滑往返。</summary>
        public static float EaseInOutSine(float t)
        {
            return -(float)(Math.Cos(Math.PI * PxMath.Clamp(t)) - 1.0) / 2f;
        }

        // ---- 抛体 ----

        public struct TossResult
        {
            public float X, Y, Vx, Vy, At, Lx;
            public bool Landed;
        }

        /// <summary>从 (x,y) 以 (vx,vy) 抛出、重力 g（向下为正）、落地 y=floor；返回当前位置/速度/是否落地/落地时刻/落点。</summary>
        public static TossResult Toss(float x, float y, float vx, float vy, float age, float g, float floor = 0f)
        {
            float tl = g > 0f
                ? (-vy + (float)Math.Sqrt(Math.Max(0f, vy * vy + 2f * g * (floor - y)))) / g
                : float.PositiveInfinity;
            if (age < tl)
                return new TossResult
                {
                    X = x + vx * age, Y = y + vy * age + 0.5f * g * age * age,
                    Vx = vx, Vy = vy + g * age, Landed = false, At = tl, Lx = x + vx * tl
                };
            return new TossResult
            {
                X = x + vx * tl, Y = floor, Vx = 0f, Vy = 0f, Landed = true, At = tl, Lx = x + vx * tl
            };
        }

        public struct BounceResult
        {
            public float X, Y, Vx, Vy;
            public int Hops;
            public bool Rest;
        }

        /// <summary>抛体在 floor 上弹跳，每次保留 e 的竖直速度、70% 水平速度，直到停下。</summary>
        public static BounceResult Bounce(float x, float y, float vx, float vy, float age, float g, float floor = 0f, float e = 0.45f)
        {
            int hops = 0;
            for (; hops < 6; hops++)
            {
                TossResult f = Toss(x, y, vx, vy, age, g, floor);
                if (!f.Landed) return new BounceResult { X = f.X, Y = f.Y, Vx = f.Vx, Vy = f.Vy, Hops = hops, Rest = false };
                float vl = vy + g * f.At;
                age -= f.At;
                x = f.Lx; y = floor - 0.01f; vx *= 0.7f; vy = -vl * e;
                if (Math.Abs(vy) < 25f) break;
            }
            return new BounceResult { X = x, Y = floor - 0.25f, Vx = 0f, Vy = 0f, Hops = hops, Rest = true };
        }

        // ---- 离屏画板 Grid ----

        /// <summary>画板单元格出口：写实色 C（0 留空），可带透明度 A 与标签 Tag。</summary>
        public sealed class CritterOut
        {
            public uint C;
            public float A = 1f;
            public int Tag;
        }

        /// <summary>
        /// 上游 Grid：一小块离屏网格，逐格存颜色/透明度/标签；支持椭圆、线、圆管、多边形、描边、改色后盖章到主帧。
        /// </summary>
        public sealed class CritterGrid
        {
            public readonly int X0, Y0, W, H;
            public readonly uint[] C;
            public readonly float[] A;
            public readonly byte[] Tag;
            private byte[] _d;

            public CritterGrid(float x0, float y0, int w, int h)
            {
                X0 = (int)Math.Floor(x0); Y0 = (int)Math.Floor(y0); W = w; H = h;
                C = new uint[w * h]; A = new float[w * h]; Tag = new byte[w * h];
            }

            public int Idx(float x, float y)
            {
                int ix = (int)Math.Floor(x) - X0, iy = (int)Math.Floor(y) - Y0;
                return ix < 0 || iy < 0 || ix >= W || iy >= H ? -1 : iy * W + ix;
            }

            public void Set(float x, float y, uint c, float a = 1f, int tag = 0)
            {
                int i = Idx(x, y);
                if (i >= 0 && c != 0u) { C[i] = c; A[i] = a; Tag[i] = (byte)tag; }
            }

            public uint Get(float x, float y)
            {
                int i = Idx(x, y);
                return i < 0 ? 0u : C[i];
            }

            public byte TagAt(float x, float y)
            {
                int i = Idx(x, y);
                return i < 0 ? (byte)0 : Tag[i];
            }

            public void Erase(float x, float y)
            {
                int i = Idx(x, y);
                if (i >= 0) C[i] = 0u;
            }

            /// <summary>盒内逐格着色：fn(x+0.5, y+0.5, out) 返回颜色（0/留空），可改 out.A / out.Tag。</summary>
            public void Shade(float x0, float y0, float x1, float y1, Func<float, float, CritterOut, uint> fn)
            {
                var o = new CritterOut();
                for (int y = (int)Math.Floor(y0); y <= (int)Math.Floor(y1); y++)
                    for (int x = (int)Math.Floor(x0); x <= (int)Math.Floor(x1); x++)
                    {
                        o.A = 1f; o.Tag = 0;
                        uint c = fn(x + 0.5f, y + 0.5f, o);
                        if (c != 0u) Set(x, y, c, o.A, o.Tag);
                    }
            }

            /// <summary>实心椭圆；c 可为按归一化偏移 (nx,ny) 取色的函数。</summary>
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

            /// <summary>1 像素直线；c 可为沿线进度 u 取色的函数。</summary>
            public void Line(float x0, float y0, float x1, float y1, Func<float, uint> c, float a = 1f)
            {
                int n = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0))));
                for (int i = 0; i <= n; i++)
                {
                    float u = i / (float)n;
                    Set(x0 + (x1 - x0) * u, y0 + (y1 - y0) * u, c(u), a);
                }
            }

            /// <summary>一串圆盘连成的管：尾、触手、腿；r 可按 u(0 头…1 尾) 取半径，c 可按 (u, v: 0 心…1 边) 取色。</summary>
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

            /// <summary>实心多边形（奇偶规则）；c 可为按格坐标取色的函数。</summary>
            public void Poly(IList<float[]> pts, Func<float, float, uint> c, float a = 1f)
            {
                float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
                foreach (var pt in pts)
                {
                    x0 = Math.Min(x0, pt[0]); x1 = Math.Max(x1, pt[0]);
                    y0 = Math.Min(y0, pt[1]); y1 = Math.Max(y1, pt[1]);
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

            /// <summary>各填充格的深度：1 贴边，2 入一层……上限 max；配合 Depth(x,y) 读取。</summary>
            public byte[] Depths(int max = 4)
            {
                _d = new byte[W * H];
                var q = new List<int>();
                for (int i = 0; i < W * H; i++)
                {
                    if (C[i] == 0u) continue;
                    int x = i % W, y = i / W;
                    if (x == 0 || y == 0 || x == W - 1 || y == H - 1 ||
                        C[i - 1] == 0u || C[i + 1] == 0u || C[i - W] == 0u || C[i + W] == 0u)
                    { _d[i] = 1; q.Add(i); }
                }
                for (int k = 0; k < q.Count; k++)
                {
                    int i = q[k], v = _d[i];
                    if (v >= max) continue;
                    int[] js = { i - 1, i + 1, i - W, i + W };
                    foreach (int j in js)
                        if (j >= 0 && j < W * H && C[j] != 0u && _d[j] == 0) { _d[j] = (byte)(v + 1); q.Add(j); }
                }
                for (int i = 0; i < W * H; i++) if (C[i] != 0u && _d[i] == 0) _d[i] = (byte)max;
                return _d;
            }

            public byte Depth(float x, float y)
            {
                int i = Idx(x, y);
                return i < 0 || _d == null ? (byte)0 : _d[i];
            }

            /// <summary>给已画内容包一圈 1px 描边；c 可为 (x,y,nx,ny) 按侧取色（nx/ny 为外法向），返回 0 留缺口。</summary>
            public void Outline(Func<float, float, float, float, uint> c, float a = 1f)
            {
                var src = (uint[])C.Clone();
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int i = y * W + x;
                        if (src[i] != 0u) continue;
                        bool l = x > 0 && src[i - 1] != 0u, r = x < W - 1 && src[i + 1] != 0u;
                        bool u = y > 0 && src[i - W] != 0u, d = y < H - 1 && src[i + W] != 0u;
                        if (!(l || r || u || d)) continue;
                        uint col = c(X0 + x, Y0 + y, (l ? 1f : 0f) - (r ? 1f : 0f), (u ? 1f : 0f) - (d ? 1f : 0f));
                        if (col != 0u) { C[i] = col; A[i] = a; Tag[i] = 255; }
                    }
            }

            /// <summary>逐格改色：fn(x,y,color,alpha,tag) 返回新颜色，返回 0 擦除。</summary>
            public void Recolor(Func<float, float, uint, float, int, uint> fn)
            {
                for (int i = 0; i < W * H; i++)
                {
                    if (C[i] == 0u) continue;
                    uint raw = fn(X0 + (i % W), Y0 + (int)Math.Floor(i / (double)W), C[i], A[i], Tag[i]);
                    if (raw != 0u) C[i] = raw;
                }
            }

            /// <summary>盖到主帧：不透明格按 fade 抖动打点，半透明格按透明度混合；偏移 (dx, dy)。</summary>
            public void Draw(PxPainter p, float fade = 1f, float dx = 0f, float dy = 0f)
            {
                int X = X0 + (int)Math.Round(dx), Y = Y0 + (int)Math.Round(dy);
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int i = y * W + x;
                        if (C[i] == 0u) continue;
                        if (A[i] >= 0.999f) p.Dot(X + x, Y + y, C[i], fade);
                        else p.Blend(X + x, Y + y, C[i], A[i] * fade);
                    }
            }

            /// <summary>把全部已画格的透明度置为同一值（回声帧整体变淡用）。</summary>
            public void FillAlpha(float a)
            {
                for (int i = 0; i < W * H; i++) if (C[i] != 0u) A[i] = a;
            }

            /// <summary>清空本板并丢掉深度缓存。</summary>
            public CritterGrid Clear()
            {
                Array.Clear(C, 0, C.Length);
                Array.Clear(Tag, 0, Tag.Length);
                _d = null;
                return this;
            }
        }

        // ---- 纯函数粒子群 Swarm ----

        /// <summary>
        /// 上游 Swarm：粒子状态是时间的闭式函数，begin(t) 清空，add(...) 按当前存活加入，draw(p, layer) 画出。
        /// </summary>
        public sealed class Swarm
        {
            public readonly PxParticles Ps;

            public Swarm(uint[] sparks = null)
            {
                Ps = new PxParticles(1, null, sparks);
            }

            public Swarm Begin(float t)
            {
                Ps.List.Clear();
                return this;
            }

            /// <summary>加入一颗粒子：age 已活时长、life 总寿命；col 传 0 时让火/烟走自己的色阶。</summary>
            public void Add(PxKind k, float x, float y, float vx, float vy, float age, float life,
                uint col = PxColor.White, float size = 1f, PxFlag flag = PxFlag.None, float seed = 0f)
            {
                if (age < 0f || age >= life) return;
                var p = Ps.Spawn(k, x, y, vx, vy, life - age, col == 0u ? PxColor.None : col, size, 0f, flag);
                p.Max = life;
                p.Seed = seed;
            }

            public void Draw(PxPainter p, string layer = null)
            {
                Ps.Draw(p, layer);
            }
        }

        /// <summary>主帧多边形（奇偶规则）：c 可为按格坐标取色的函数，供 PxPainter 没有逐格色多边形时使用。</summary>
        public static void Poly(PxPainter p, IList<float[]> pts, Func<float, float, uint> c, float a = 1f)
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var pt in pts)
            {
                x0 = Math.Min(x0, pt[0]); x1 = Math.Max(x1, pt[0]);
                y0 = Math.Min(y0, pt[1]); y1 = Math.Max(y1, pt[1]);
            }
            int n = pts.Count;
            p.Shade(x0, y0, x1, y1, (x, y, o) =>
            {
                bool inside = false;
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    float xi = pts[i][0], yi = pts[i][1], xj = pts[j][0], yj = pts[j][1];
                    if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) inside = !inside;
                }
                o.A = a;
                o.C = inside ? c(x, y) : 0u;
            });
        }

        // ---- 配方 ----

        private static readonly float[][] Layers =
        {
            new[] { 1f, 1f, 6f }, new[] { 0.76f, 0.86f, 4f },
            new[] { 0.54f, 0.68f, 2f }, new[] { 0.3f, 0.42f, 0f }
        };

        /// <summary>
        /// 立在 (x,y) 上的火焰舌：h 高、w 根半宽、尖摆 sx；四层嵌套沿 9 级热阶（heat[0] 白热）。
        /// only 传 0..3 只画那一层（外层→芯），-1 全画。
        /// </summary>
        public static void Tongue(PxPainter p, float x, float y, float h, float w, float sx,
            float t, float D, int n, uint[] heat, int only = -1)
        {
            if (h < 1f) return;
            int F1 = Math.Max(1, (int)Math.Round(9 * D));
            int F2 = Math.Max(1, (int)Math.Round(4 * D));
            for (int li = 0; li < Layers.Length; li++)
            {
                if (only >= 0 && li != only) continue;
                float lw = Layers[li][0], lh = Layers[li][1];
                int ri = (int)Layers[li][2];
                float H = h * lh; uint col = heat[ri];
                for (float r = 0f; r <= H; r += 0.5f)
                {
                    float u = r / Math.Max(1f, H);
                    float half = w * lw * (float)Math.Pow(1f - u, 0.85f) * Math.Min(1f, (r + 1.5f) / 3.5f)
                        + Lnoise(t, D, F1, r * 0.45f, n) * 0.5f;
                    float cx = x + sx * u * u * lh + Lnoise(t, D, F2, r * 0.2f, n + 7) * u * 1.1f;
                    if (half < 0.3f) continue;
                    for (float px = (float)Math.Round(cx - half); px <= (float)Math.Round(cx + half); px += 0.5f)
                        p.Px(px, (float)Math.Round(y - r), col);
                }
            }
        }

        /// <summary>
        /// 一团火 k 为剩余寿命（1 新生…0 熄灭）、size 半径；沿 heat（亮→暗 9 级）冷却：暗边、亮芯、顶舌、光。
        /// </summary>
        public static void FirePuff(PxPainter p, float x, float y, float k, float size, float seed, uint[] heat)
        {
            float age = 1f - k;
            int n = heat.Length;
            float hot = Math.Min(0.999f, (float)Math.Pow(age, 0.62) + (seed % 1f) * 0.1f);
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
        /// 半径 r 的气泡：左上受光、右下阴影，淡填充，白高光，一圈微光。
        /// cols = [高光, 亮面, 边, 暗面]；wob 为横向/纵向的轻微压扁。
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

        /// <summary>软阴影：椭圆混合盖在已画内容上，中心满、边缘消散。</summary>
        public static void Shadow(PxPainter p, float cx, float cy, float rx, float ry, uint c, float a)
        {
            if (rx <= 0f || ry <= 0f || a <= 0f) return;
            for (int y = (int)Math.Floor(cy - ry); y <= (int)Math.Ceiling(cy + ry); y++)
                for (int x = (int)Math.Floor(cx - rx); x <= (int)Math.Ceiling(cx + rx); x++)
                {
                    float d = (x + 0.5f - cx) * (x + 0.5f - cx) / (rx * rx)
                            + (y + 0.5f - cy) * (y + 0.5f - cy) / (ry * ry);
                    if (d < 1f) p.Blend(x, y, c, a * (float)Math.Pow(1f - d, 0.7f));
                }
        }
    }
}
