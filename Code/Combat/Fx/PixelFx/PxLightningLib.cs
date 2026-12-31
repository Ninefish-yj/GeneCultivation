using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    // 折线形状与描线方式（深晕、浅体、白芯、沿线光）改编自 Sprite Fusion 开源闪电
    // (https://www.spritefusion.com/pixel-art-vfx/lightning)，MIT License, Copyright (c) 2026 Hugo Duprez。

    /// <summary>一条分叉电弧：主干在前，其后是各层支脉；<see cref="W"/> 为 1 表示主干。</summary>
    public sealed class PxBoltPath
    {
        public List<float[]> Pts = new List<float[]>();
        public float W = 1f;
    }

    /// <summary>一组电弧路径。</summary>
    public sealed class PxBolt
    {
        public List<PxBoltPath> Paths = new List<PxBoltPath>();
    }

    /// <summary>描线选项（对应上游 _lib.js stroke 的 o）。</summary>
    public sealed class PxStrokeOpts
    {
        public float? Light;
        public bool Hero;
        public float? A;
        public float? UpTo;
        public float? Core;
        public float? MinY;
    }

    /// <summary>
    /// 闪电类共用法则（上游 src/fx/lightning/_lib.js 的移植）：分叉折线、鞠躬弧线、三级盖章描线、
    /// 细电弧、冷却通道、地面焦痕、抛射火花、循环粒子与环/弧图元。
    /// </summary>
    public static class PxLightningLib
    {
        /// <summary>默认色阶，暗 → 亮：深紫影、电蓝、冰白。</summary>
        public static readonly uint[] Volt =
        {
            PxColor.Hex("#120a33"), PxColor.Hex("#2a1b78"), PxColor.Hex("#4630c0"), PxColor.Hex("#5a62f0"),
            PxColor.Hex("#58a6ff"), PxColor.Hex("#9ed8ff"), PxColor.Hex("#e4f6ff"), PxColor.Hex("#ffffff")
        };

        /// <summary>等离子火花，头 → 尾：与紫色电弧区分开的青色。</summary>
        public static readonly uint[] Plasma =
        {
            PxColor.Hex("#ffffff"), PxColor.Hex("#c8f8ff"), PxColor.Hex("#7ff3ff"), PxColor.Hex("#1ab8e6")
        };

        public static readonly uint Soot = PxColor.Hex("#110c16");
        public static readonly uint Soot2 = PxColor.Hex("#1c1522");

        /// <summary>链闪/蓄能散出的烟灰色（上游 ASH）。</summary>
        public static readonly uint Ash = PxColor.Hex("#5b5566");

        private const int GridN = 1024;
        private const int GridHalf = 512;
        // 每线程独立的光栅网格/命中表：并行测试或并发渲染多个雷系 fx 时互不污染（原静态共享会删掉对方命中键）。
        [ThreadStatic] private static Dictionary<int, byte> _grid;
        [ThreadStatic] private static List<int> _hit;
        private static Dictionary<int, byte> Grid { get { return _grid ?? (_grid = new Dictionary<int, byte>()); } }
        private static List<int> Hit { get { return _hit ?? (_hit = new List<int>()); } }

        private static float Hyp(float dx, float dy) { return (float)Math.Sqrt(dx * dx + dy * dy); }

        /// <summary>按 (seed, ...salt) 哈希出一个 mulberry32 生成器（等价上游 rng(...)）。</summary>
        public static PxMath.Rng RngOf(params int[] ns)
        {
            return new PxMath.Rng(unchecked((int)PxMath.Hash(ns)));
        }

        /// <summary>可无缝循环的一维噪声（等价上游 loopNoise）：phase 0 与 1 同值。</summary>
        public static float LoopNoise(float phase, float radius = 1f, int seed = 0)
        {
            float a = phase * PxMath.TAU;
            return PxMath.Noise2((float)Math.Cos(a) * radius + 50f, (float)Math.Sin(a) * radius + 50f, seed);
        }

        /// <summary>2D 格点可平铺噪声（等价上游 tileNoise）：px/py 为周期格数，0 表示不平铺。</summary>
        public static float TileNoise(float x, float y, int px = 0, int py = 0, int seed = 0)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            float fx = x - ix, fy = y - iy;
            float ux = fx * fx * (3f - 2f * fx), uy = fy * fy * (3f - 2f * fy);
            int x0 = px > 0 ? PxMath.WrapInt(ix, px) : ix;
            int x1 = px > 0 ? PxMath.WrapInt(ix + 1, px) : ix + 1;
            int y0 = py > 0 ? PxMath.WrapInt(iy, py) : iy;
            int y1 = py > 0 ? PxMath.WrapInt(iy + 1, py) : iy + 1;
            float a = PxMath.Rand(x0, y0, seed), b = PxMath.Rand(x1, y0, seed);
            float c = PxMath.Rand(x0, y1, seed), d = PxMath.Rand(x1, y1, seed);
            return PxMath.Lerp(PxMath.Lerp(a, b, ux), PxMath.Lerp(c, d, ux), uy) * 2f - 1f;
        }

        // ---- 形状 ----

        /// <summary>
        /// 中点位移折线：细分到约 3px 一段（jag 是首段中点可摆动的长度份额），沿途分叉，
        /// 支脉更细（w）并最多再分两层。返回主干在前的路径组。
        /// </summary>
        public static PxBolt Zigzag(PxMath.Rng R, float x0, float y0, float x1, float y1,
            float jag = 0.32f, float forks = 0.35f, float w = 1f, int depth = 0)
        {
            var outp = new PxBolt();
            float L = Hyp(x1 - x0, y1 - y0);
            var pts = new List<float[]> { new[] { x0, y0 }, new[] { x1, y1 } };
            float off = L * jag;
            while (pts.Count < 2 + (int)(L / 3f))
            {
                var nxt = new List<float[]> { pts[0] };
                for (int i = 0; i < pts.Count - 1; i++)
                {
                    float ax = pts[i][0], ay = pts[i][1];
                    float bx = pts[i + 1][0], by = pts[i + 1][1];
                    float l = Math.Max(1f, Hyp(bx - ax, by - ay));
                    float o = R.Range(-off, off);
                    nxt.Add(new[]
                    {
                        (ax + bx) / 2f + (-(by - ay) / l) * o,
                        (ay + by) / 2f + ((bx - ax) / l) * o
                    });
                    nxt.Add(pts[i + 1]);
                }
                pts = nxt;
                off *= 0.52f;
            }
            outp.Paths.Add(new PxBoltPath { Pts = pts, W = w });

            if (depth < 2)
            {
                for (int i = 2; i < pts.Count - 3; i++)
                {
                    if (!R.Chance(forks / (1 + depth) / Math.Max(4f, pts.Count / 6f))) continue;
                    float ax = pts[i][0], ay = pts[i][1];
                    float bx = pts[Math.Min(pts.Count - 1, i + 3)][0];
                    float by = pts[Math.Min(pts.Count - 1, i + 3)][1];
                    float a = (float)Math.Atan2(by - ay, bx - ax) + R.Sign() * R.Range(0.35f, 0.9f);
                    float l = (L - (i / (float)pts.Count) * L) * R.Range(0.25f, 0.55f);
                    var sub = Zigzag(R, ax, ay, ax + (float)Math.Cos(a) * l, ay + (float)Math.Sin(a) * l,
                        jag * 1.1f, forks, w * 0.55f, depth + 1);
                    outp.Paths.AddRange(sub.Paths);
                }
            }
            return outp;
        }

        /// <summary>相对直线在中段弓起 bow px（左 → 右弧时负值向上）的折线。</summary>
        public static PxBolt Bowed(PxMath.Rng R, float x0, float y0, float x1, float y1, float bow,
            float jag = 0.22f, float forks = 0.4f)
        {
            float L = Math.Max(1f, Hyp(x1 - x0, y1 - y0));
            float nx = -(y1 - y0) / L, ny = (x1 - x0) / L;
            float mx = (x0 + x1) / 2f + nx * bow + R.Range(-2f, 2f);
            float my = (y0 + y1) / 2f + ny * bow;
            var a = Zigzag(R, x0, y0, mx, my, jag, forks);
            var b = Zigzag(R, mx, my, x1, y1, jag, forks);

            var merged = new List<float[]>(a.Paths[0].Pts);
            for (int i = 1; i < b.Paths[0].Pts.Count; i++) merged.Add(b.Paths[0].Pts[i]);
            var paths = new List<PxBoltPath> { new PxBoltPath { Pts = merged, W = 1f } };
            for (int i = 1; i < a.Paths.Count; i++) paths.Add(a.Paths[i]);
            for (int i = 1; i < b.Paths.Count; i++) paths.Add(b.Paths[i]);
            return new PxBolt { Paths = paths };
        }

        /// <summary>对整条电弧的每个点做一次坐标变换。</summary>
        public static PxBolt Bend(PxBolt b, Func<float, float, float[]> fn)
        {
            var outp = new PxBolt();
            foreach (var q in b.Paths)
            {
                var path = new PxBoltPath { W = q.W };
                foreach (var pt in q.Pts) path.Pts.Add(fn(pt[0], pt[1]));
                outp.Paths.Add(path);
            }
            return outp;
        }

        // ---- 描线：像素按层级收进网格，一次落盘，支脉的晕不盖主干的体 ----

        private static void Mark(float x, float y, byte lvl)
        {
            int X = (int)Math.Floor(x) + GridHalf;
            int Y = (int)Math.Floor(y) + GridHalf;
            if (X < 0 || Y < 0 || X >= GridN || Y >= GridN) return;
            int i = Y * GridN + X;
            byte v;
            if (!Grid.TryGetValue(i, out v)) { Grid[i] = lvl; Hit.Add(i); return; }
            if (lvl > v) Grid[i] = lvl;
        }

        private static void Stamp(float x, float y, float r, byte lvl)
        {
            if (r <= 0.5f) { Mark((float)Math.Round(x), (float)Math.Round(y), lvl); return; }
            float r2 = r * r;
            for (int py = (int)Math.Floor(y - r); py <= (int)Math.Ceiling(y + r); py++)
            {
                float dy = py + 0.5f - y;
                for (int px = (int)Math.Floor(x - r); px <= (int)Math.Ceiling(x + r); px++)
                {
                    float dx = px + 0.5f - x;
                    if (dx * dx + dy * dy <= r2) Mark(px, py, lvl);
                }
            }
        }

        private static void Walk(List<float[]> pts, Action<float, float> fn)
        {
            for (int i = 0; i < pts.Count - 1; i++)
            {
                float ax = pts[i][0], ay = pts[i][1];
                float bx = pts[i + 1][0], by = pts[i + 1][1];
                float l = Math.Max(1f, Hyp(bx - ax, by - ay));
                for (float d = 0; d <= l; d += 0.5f)
                    fn(ax + (bx - ax) * d / l, ay + (by - ay) * d / l);
            }
        }

        private static void Flush(PxPainter p, uint[] cols, float[] alphas)
        {
            foreach (int i in Hit)
            {
                byte v = Grid[i];
                Grid.Remove(i);
                int x = (i % GridN) - GridHalf;
                int y = (i / GridN) - GridHalf;
                float a = alphas != null ? alphas[v - 1] : 1f;
                if (a >= 1f) p.Px(x, y, cols[v - 1]);
                else if (a > 0f) p.Dot(x, y, cols[v - 1], a);
            }
            Hit.Clear();
        }

        /// <summary>
        /// 满功率电弧：深晕、浅体、主干白芯，隔几点打一次光。k 是笔刷亮度（支脉 0.5 以下退出，
        /// 主干 0.6 以下变细），s 缩放粗细。
        /// </summary>
        public static void Stroke(PxPainter p, PxBolt b, float k, uint[] C, float s = 1f, PxStrokeOpts o = null)
        {
            if (k <= 0.02f) return;
            o = o ?? new PxStrokeOpts();
            float lk = o.Light ?? 0.5f;
            foreach (var q in b.Paths)
            {
                bool trunk = q.W >= 1f;
                if (!trunk && k < 0.5f) continue;
                float rh = (trunk ? (k > 0.6f ? 2.1f : 1.6f) : 1.1f) * s;
                float rb = (trunk ? (k > 0.6f ? 1.3f : 0.8f) : 0.5f) * s;
                List<float[]> pts = q.Pts;
                if (o.UpTo != null && trunk)
                {
                    int n = Math.Max(2, (int)Math.Ceiling(pts.Count * o.UpTo.Value));
                    pts = pts.GetRange(0, Math.Min(n, pts.Count));
                }
                Walk(pts, (x, y) =>
                {
                    Stamp(x, y, rh, 1);
                    Stamp(x, y, rb, (byte)(trunk ? 3 : 2));
                    if (trunk && k > 0.3f)
                    {
                        if (o.Core != null) Stamp(x, y, o.Core.Value, 4);
                        else Mark(x, y, 4);
                    }
                });
                for (int i = 0; i < pts.Count - 1; i += 3)
                {
                    if (o.MinY != null && pts[i][1] <= o.MinY.Value) continue;
                    p.Glow(pts[i][0], pts[i][1], (trunk ? 14f : 7f) * s, C[4], lk * k * q.W);
                }
            }
            float a = o.A ?? 1f;
            uint[] cols = o.Hero
                ? new[] { C[3], C[6], C[7], C[7] }
                : new[] { C[2], C[4], C[5], C[7] };
            Flush(p, cols, new[] { a, a, a, a });
        }

        private static readonly int[,] Cross = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };

        /// <summary>细电弧：1px 芯（亮时主干留白）、2px 浅体、高亮时抖动晕，沿线光。存活一两帧的短弧。</summary>
        public static void Crackle(PxPainter p, PxBolt b, float k, uint[] C, float glowK = 0.5f, float a = 1f)
        {
            if (k <= 0.02f) return;
            foreach (var q in b.Paths)
            {
                bool thick = q.W >= 1f;
                Walk(q.Pts, (x, y) =>
                {
                    if (k > 0.45f && thick)
                        for (int i = 0; i < 4; i++) Mark(x + Cross[i, 0] * 1.5f, y + Cross[i, 1] * 1.5f, 1);
                    if (k > 0.25f && (thick || q.W > 0.4f)) { Mark(x + 1f, y, 2); Mark(x, y + 1f, 2); }
                    Mark(x, y, (byte)(thick && k > 0.3f ? 4 : 3));
                });
                for (int i = 0; i < q.Pts.Count - 1; i += 3)
                    p.Glow(q.Pts[i][0], q.Pts[i][1], (thick ? 9f : 5f) * (0.5f + k * 0.5f), C[4], glowK * k * q.W);
            }
            float[] alphas = { Math.Min(1f, (k - 0.45f) * 1.6f) * a, a, a, a };
            Flush(p, new[] { C[3], C[5], C[5], C[7] }, alphas);
        }

        /// <summary>电弧主干画成单色 1px 线（引导线、残影、冷却通道）。</summary>
        public static void Trace(PxPainter p, List<float[]> pts, uint c, float a = 1f, int from = 0, int to = -1)
        {
            if (to < 0) to = pts.Count - 1;
            for (int i = Math.Max(0, from); i < Math.Min(to, pts.Count - 1); i++)
                p.Line(pts[i][0], pts[i][1], pts[i + 1][0], pts[i + 1][1], c, a);
        }

        /// <summary>按热度 T（1 白热 → 0 冷）取火阶色，冷时返回 0。</summary>
        public static uint Heat(float T)
        {
            if (T <= 0.06f) return 0u;
            var F = PxParticles.FireRamp;
            return F[Math.Min(F.Length - 1, (int)Math.Floor((1 - Math.Min(1f, T)) * (F.Length - 1)))];
        }

        /// <summary>地面余温：扁椭圆，中段白热，沿火阶冷却到焦渣。T0 是热度（1 新、0 冷），fade 带走焦渣。</summary>
        public static void Scorch(PxPainter p, float cx, float cy, float rx, float T0, float fade = 1f, float ry = -1f)
        {
            if (fade <= 0f) return;
            if (ry < 0f) ry = Math.Max(2.5f, rx * 0.12f);
            var F = PxParticles.FireRamp;
            for (int y = (int)Math.Floor(cy); y <= cy + ry; y++)
                for (int x = (int)Math.Floor(cx - rx); x <= (int)Math.Ceiling(cx + rx); x++)
                {
                    float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d > 1f) continue;
                    float n = PxMath.Rand(x, y, 41);
                    float T = T0 * (1.25f - d) - n * 0.35f;
                    if (T > 0.06f)
                    {
                        uint c = F[Math.Min(F.Length - 1, (int)Math.Floor((1 - Math.Min(1f, T)) * (F.Length - 1)))];
                        p.Dot(x, y, c, fade);
                        if ((x & 3) == 0) p.Glow(x + 0.5f, y, 6f, c, 0.18f * T * fade);
                    }
                    else
                        p.Dot(x, y, d < 0.5f ? Soot : Soot2, (d < 0.95f - n * 0.3f ? 1f : 1f - d) * fade);
                }
        }

        /// <summary>火花在 age 秒后的位置（重力、阻力、地面弹跳，与模拟 SPARK 同口径）。返回 [x,y,vx,vy]。</summary>
        public static float[] Flight(float x, float y, float vx, float vy, float age,
            float g = 0.45f, float drag = 2.2f, float floor = float.PositiveInfinity, float bounce = 0.45f)
        {
            float dt = 1f / 120f;
            for (float s = 0f; s < age; s += dt)
            {
                float h = Math.Min(dt, age - s);
                vy += PxParticles.Gravity * g * h;
                vx -= vx * drag * h;
                vy -= vy * drag * h;
                float ny = y + vy * h;
                x += vx * h;
                if (vy > 0f && y <= floor && ny >= floor) { vy = -vy * bounce; vx *= 0.7f; y = floor - 0.25f; }
                else y = ny;
            }
            return new[] { x, y, vx, vy };
        }

        /// <summary>按模拟 SPARK 的画法画一颗火花：速度拉长的拖尾、热头、光。</summary>
        public static void Spark(PxPainter p, float x, float y, float vx, float vy, float k, uint[] S)
        {
            float sp = Math.Max(1f, Hyp(vx, vy));
            float ux = vx / sp, uy = vy / sp;
            uint head = k > 0.6f ? S[0] : k > 0.3f ? S[1] : S[2];
            float len = Math.Min(9f, 1f + sp * 0.022f);
            p.Line(x - ux * len, y - uy * len, x - ux * len * 0.4f, y - uy * len * 0.4f, k > 0.5f ? head : S[S.Length - 1]);
            p.Line(x - ux * len * 0.45f, y - uy * len * 0.45f, x, y, head);
            p.Glow(x, y, 3f, head, 0.45f * k);
        }

        /// <summary>一团年龄 u（0..1）的烟 puff（等价上游 puff），画法同模拟 SMOKE。</summary>
        public static void Puff(PxPainter p, float x, float y, float size, float u, uint c)
        {
            float k = 1f - u;
            float r = size * (0.65f + Math.Min(1f, u * 2.5f) * 0.45f + u * 0.4f);
            float a = Math.Min(1f, u * 12f) * Math.Min(1f, k * 2.4f) * 0.58f;
            if (a <= 0.01f) return;
            var S = PxParticles.SmokeRamp;
            uint col = PxColor.Mix(c, S[Math.Min(S.Length - 1, (int)Math.Floor(u * S.Length))], u);
            p.Disc(x, y, r, col, a * 0.45f);
            p.Disc(x + r * 0.05f, y + r * 0.06f, r * 0.74f, col, a * 0.62f);
            if (u < 0.5f)
                p.Disc(x - r * 0.22f, y - r * 0.3f, r * 0.5f, PxColor.Mix(col, PxColor.White, 0.12f), a * 0.4f * (1f - u * 2f));
        }

        /// <summary>循环粒子：每颗在周期内有自己的出生相位与寿命，每一帧用同种子重算。</summary>
        public delegate void CycleFn(float age, float life, PxMath.Rng q, int i);

        public static void Cycle(float t, float period, int count, int seed, Func<PxMath.Rng, float> life, CycleFn fn)
        {
            for (int i = 0; i < count; i++)
            {
                var g = RngOf(seed, i, 911);
                float born = g.Next() * period;
                float L = life != null ? life(g) : 1f;
                float age = PxMath.Wrap(t - born, period);
                if (age < L) fn(age, L, RngOf(seed, i), i);
            }
        }

        // ---- 环 / 弧图元（上游 painter.ring / painter.arc 的移植）----

        /// <summary>一圈厚 w 的环，颜色与透明度可按 (v: 0 内 → 1 外, 角) 回调。</summary>
        public static void Ring(PxPainter p, float cx, float cy, float r, float w,
            Func<float, float, uint> cFn, Func<float, float, float> aFn = null)
        {
            if (r <= 0f) return;
            float r0 = Math.Max(0f, r - w);
            p.Each(cx - r, cy - r, cx + r, cy + r, (x, y, sx, sy) =>
            {
                float dx = x - cx, dy = y - cy, d2 = dx * dx + dy * dy;
                if (d2 > r * r || d2 < r0 * r0) return;
                float d = (float)Math.Sqrt(d2);
                float v = w > 0f ? (d - r0) / (r - r0) : 1f;
                float ang = (float)Math.Atan2(dy, dx);
                float a = aFn != null ? aFn(v, ang) : 1f;
                if (a <= 0.002f) return;
                p.BlendPx(sx, sy, cFn(v, ang), a);
            });
        }

        /// <summary>圆环上从 a0 到 a1 的一段弧带；cFn 按 u(0→1) 取色。</summary>
        public static void Arc(PxPainter p, float cx, float cy, float r, float w, float a0, float a1,
            Func<float, uint> cFn, float a = 1f)
        {
            float span = a1 - a0;
            p.Each(cx - r, cy - r, cx + r, cy + r, (x, y, sx, sy) =>
            {
                float dx = x - cx, dy = y - cy, d = Hyp(dx, dy);
                if (d > r) return;
                float ang = (float)Math.Atan2(dy, dx) - a0;
                ang -= (float)Math.Floor(ang / PxMath.TAU) * PxMath.TAU;
                if (ang > span) return;
                if (w <= 0f || d < r - w) return;
                float u = ang / span;
                p.BlendPx(sx, sy, cFn(u), a);
            });
        }
    }
}
