using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 近战类的共用法则（上游 src/fx/melee/_lib.js 的移植）：倾斜圆面上的挥砍轨迹（月牙弧带、点状拖尾、
    /// 弧上柔光）、斩击残影、刃口碎屑、石材取色与翻滚碎石、地面裂纹、命中星芒、飞散碎弧与折线截断。
    /// 月牙弧带与拖尾配方改编自 Sprite Fusion 的开源斩击（https://www.spritefusion.com/pixel-art-vfx/slash），
    /// MIT License, Copyright (c) 2026 Hugo Duprez；碎石、沙尘与撞击星改编自 Sprite Fusion 的爆炸与撞击，同许可。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public static class PxMeleeLib
    {
        /// <summary>斩击弧带上逐像素着色的出口：C 写实色、A 透明度（对应上游 out.c / out.a）。</summary>
        public sealed class ShadeOut
        {
            public uint C;
            public float A = 1f;
        }

        public delegate void ShadeFn(float u, float r, ShadeOut o, float a);
        public delegate uint ColorFn(float u);
        public delegate float AlphaFn(float u);

        /// <summary>一块石材取色：亮面、体色、暗面、浮尘、破口深色（上游 stone()）。</summary>
        public struct Stone
        {
            public uint Light, Body, Shade, Dust, Dark;
        }

        /// <summary>一条地面裂纹：折线点、起始位置（0..1）、是否分叉。</summary>
        public sealed class Crack
        {
            public List<float[]> Pts = new List<float[]>();
            public float At;
            public bool Fork;
        }

        /// <summary>
        /// 一次挥砍：半径 R 的圆绕 (cx, cy)，按 sy 跨平面压扁（1 正对我们、0.16 贴地），整体转 rot，
        /// 从角 a0 沿 dir（+1 屏幕顺时针）扫出；k 把弧带抬成浅锥：靠刃根一侧高一点。
        /// u 是自 a0 起沿挥砍方向的弧度。
        /// </summary>
        public sealed class Swing
        {
            public float Cx, Cy, R = 30f, Sy = 1f, Rot, A0, Dir = 1f, K;
            public float Span;
            public float W;
            public float T0, Sweep, Hold, Trail;
            public uint[] Ramp;
            public bool Lens;
            public float Hot;

            public Swing Clone()
            {
                return (Swing)MemberwiseClone();
            }
        }

        /// <summary>过 (x, y)、沿角度 th 走向、半径 R 的挥砍；该点位于跨度 span 的 at 位置。</summary>
        public static Swing Through(float x, float y, float th, float dir, float R, float span,
            float at = 0.55f, Action<Swing> extra = null)
        {
            float a = th - dir * (float)Math.PI / 2f;
            var s = new Swing
            {
                Cx = x - (float)Math.Cos(a) * R,
                Cy = y - (float)Math.Sin(a) * R,
                R = R,
                Sy = 1f,
                Rot = 0f,
                A0 = a - dir * span * at,
                Dir = dir,
                Span = span
            };
            if (extra != null) extra(s);
            return s;
        }

        /// <summary>平面半径 r、沿弧 u 弧度处的屏幕坐标（上游 onSwing）。</summary>
        public static float[] OnSwing(Swing s, float r, float u)
        {
            float a = s.A0 + s.Dir * u;
            float lx = (float)Math.Cos(a) * r;
            float ly = (float)Math.Sin(a) * r * s.Sy - s.K * (s.R - r);
            float c = (float)Math.Cos(s.Rot), n = (float)Math.Sin(s.Rot);
            return new[] { s.Cx + lx * c - ly * n, s.Cy + lx * n + ly * c };
        }

        /// <summary>挥砍在 u 处的屏幕走向与平面角（sin &lt; 0 是远半）。</summary>
        public static (float X, float Y, float Dx, float Dy, float A) Travel(Swing s, float u)
        {
            var p0 = OnSwing(s, s.R, u);
            var p1 = OnSwing(s, s.R, u + 0.01f);
            float dx = p1[0] - p0[0], dy = p1[1] - p0[1];
            float l = (float)Math.Sqrt(dx * dx + dy * dy);
            if (l < 1e-6f) l = 1f;
            return (p0[0], p0[1], dx / l, dy / l, s.A0 + s.Dir * u);
        }

        /// <summary>屏幕点反解到平面：半径 r 与平面角 a（含浅锥）。</summary>
        public static (float R, float A) Plane(Swing s, float x, float y)
        {
            float c = (float)Math.Cos(s.Rot), n = (float)Math.Sin(s.Rot);
            float dx = x - s.Cx, dy = y - s.Cy;
            float lx = dx * c + dy * n, ly = -dx * n + dy * c;
            if (Math.Abs(s.K) < 1e-6f)
                return ((float)Math.Sqrt(lx * lx + (ly / s.Sy) * (ly / s.Sy)),
                    (float)Math.Atan2(ly / s.Sy, lx));
            // r sin(a) sy = m - k r, r cos(a) = lx  =>  r²(sy² - k²) + 2mk r - (lx² sy² + m²) = 0
            float m = ly + s.K * s.R;
            float A = s.Sy * s.Sy - s.K * s.K;
            float B = 2f * m * s.K;
            float Cc = lx * lx * s.Sy * s.Sy + m * m;
            float r = (-B + (float)Math.Sqrt(B * B + 4f * A * Cc)) / (2f * A);
            return (r, (float)Math.Atan2((m - s.K * r) / s.Sy, lx));
        }

        /// <summary>
        /// 给挥砍的弧带上色：u0..u1（差不超过一整圈），平面半径 R+pad 到 R-wMax-1。
        /// fn(u, r, out, a) 逐像素着色；half: 0 整带、-1 只远半、1 只近半。
        /// </summary>
        public static void Smear(PxPainter p, Swing s, float u0, float u1, float wMax,
            ShadeFn fn, int half = 0, float pad = 1f)
        {
            if (u1 - u0 < 0.005f) return;
            float c = (float)Math.Cos(s.Rot), n = (float)Math.Sin(s.Rot);
            float A = s.R + pad + 1f;
            float Bn = A * s.Sy + s.K * (wMax + 2f);
            float hx = (float)Math.Sqrt(A * A * c * c + Bn * Bn * n * n) + 1f;
            float hy = (float)Math.Sqrt(A * A * n * n + Bn * Bn * c * c) + 1f;
            float rIn = s.R - wMax - 1f;
            float over = Math.Abs(n) * A + s.K * (wMax + 2f) + 2f;
            float y0 = half > 0 ? s.Cy - over : s.Cy - hy;
            float y1 = half < 0 ? s.Cy + over : s.Cy + hy;
            var o = new ShadeOut();
            p.Shade(s.Cx - hx, y0, s.Cx + hx, y1, (x, y, sh) =>
            {
                var pr = Plane(s, x, y);
                float r = pr.R, a = pr.A;
                if (r > s.R + pad || r < rIn) return;
                if (half != 0 && ((float)Math.Sin(a) < 0 ? -1 : 1) != half) return;
                float u = (s.Dir * (a - s.A0)) % PxMath.TAU;
                if (u < 0) u += PxMath.TAU;
                while (u < u0) u += PxMath.TAU;
                if (u > u1) return;
                o.C = 0u; o.A = 1f;
                fn(u, r, o, a);
                if (o.C != 0u) { sh.C = o.C; sh.A = o.A; }
            });
        }

        /// <summary>弧带上的点状拖尾：平面半径 r，u0..u1 每 step 像素一点，a(u) 逐点透明度。</summary>
        public static void Trace(PxPainter p, Swing s, float r, float u0, float u1, uint c,
            AlphaFn aFn, int half = 0, float step = 0.6f)
        {
            float du = step / Math.Max(4f, r);
            for (float u = u0; u <= u1; u += du)
            {
                float g = s.A0 + s.Dir * u;
                if (half != 0 && ((float)Math.Sin(g) < 0 ? -1 : 1) != half) continue;
                var pt = OnSwing(s, r, u);
                float k = aFn(u);
                if (k > 0f) p.Dot(pt[0], pt[1], c, k);
            }
        }

        /// <summary>弧带上的柔光：从 u0 到 u1 沿线撒加光点。</summary>
        public static void GlowAlong(PxPainter p, Swing s, float r, float u0, float u1, float rad,
            uint c, AlphaFn kFn, int half = 0, float step = 0.35f)
        {
            for (float u = u0; u <= u1; u += step)
            {
                float g = s.A0 + s.Dir * u;
                if (half != 0 && ((float)Math.Sin(g) < 0 ? -1 : 1) != half) continue;
                var pt = OnSwing(s, r, u);
                float kk = kFn(u);
                if (kk > 0.004f) p.Glow(pt[0], pt[1], rad, c, kk);
            }
        }

        /// <summary>
        /// 沿挥砍 s 的斩击残影（Sprite Fusion 配方）：刃口先在 span 弧度内甩出，悬住，尾段再跟上，
        /// 收窄并沿色阶由暗转亮；走过的位置留一条点状拖尾。
        /// s 需带 span、W、t0、sweep、hold、trail、ramp，可选 lens（中间最厚）、hot（0..1 闪白）。
        /// </summary>
        public static void Slash(PxPainter p, Swing s, float t, int half = 0)
        {
            float u = t - s.T0;
            if (u < 0f) return;
            uint[] R = s.Ramp;
            int n = R.Length;
            float life = s.Sweep + s.Hold + s.Trail;
            float hot = s.Hot;
            float head = PxMath.OutExpo(PxMath.Clamp(u / s.Sweep));
            float tail = PxMath.Smooth(s.Sweep + s.Hold, life, u);
            float age = PxMath.Clamp(u / life);
            float U = s.Span * head;
            float T = s.Span * tail;
            float W = s.W * (1f - tail * 0.55f);
            if (tail < 1f && U - T > 0.01f)
            {
                Smear(p, s, T, U, W, (uu, r, o, a) =>
                {
                    float v = (uu - T) / (U - T);
                    float w = W * (float)Math.Pow(Math.Sin(Math.PI * (float)Math.Pow(v, s.Lens ? 1f : 2.2f)),
                        s.Lens ? 0.75f : 0.6f);
                    if (w < 0.35f) return;
                    float q = (s.R - r) / w;
                    if (q < 0f || q > 1f) return;
                    int ci = (q < 0.22f && age < 0.5f) || q < hot * 0.7f
                        ? 0
                        : (int)Math.Round(q * (n - 1) * 0.75f + age * 2.4f - v * 0.8f + 0.4f - hot * 3f);
                    o.C = R[n - 1 - PxMath.ClampInt(ci, 0, n - 1)];
                    o.A = Math.Min(1f, v / (s.Lens ? 0.1f : 0.4f));
                }, half);
                GlowAlong(p, s, s.R - W * 0.4f, T, U, 5f + W, R[n - 3],
                    (uu) => (0.22f + hot * 0.3f) * (1f - age) * ((uu - T) / (U - T)), half, 0.3f);
            }
            float th = 0.7f * (1f - PxMath.Clamp((u - s.Sweep - s.Hold) / (s.Trail + 0.2f)));
            if (tail > 0.02f && th > 0f)
                Trace(p, s, s.R - 0.5f, 0f, T, R[2], (uu) => th * (0.4f + 0.6f * uu / s.Span), half);
        }

        /// <summary>斩击刃口此刻停在哪、走向何处。</summary>
        public static (float X, float Y, float Dx, float Dy, float A) SlashEnd(Swing s)
        {
            var clone = s.Clone();
            clone.R = s.R - s.W * 0.3f;
            return Travel(clone, s.Span);
        }

        /// <summary>从斩击刃口沿圆外甩出的碎屑（Sprite Fusion 斩击）。</summary>
        public static void Shavings(PxParticles ps, PxMath.Rng r, Swing s, int n, uint[] colors, float from = 0.3f)
        {
            for (int i = 0; i < n; i++)
            {
                var pt = OnSwing(s, s.R, s.Span * r.Range(from, 1f));
                float ox = pt[0] - s.Cx, oy = pt[1] - s.Cy;
                float l = (float)Math.Sqrt(ox * ox + oy * oy);
                if (l < 1e-6f) l = 1f;
                float sp = r.Range(30f, 100f);
                ps.Spawn(PxKind.Mote, pt[0], pt[1], (ox / l) * sp,
                    Math.Min(25f, (oy / l) * sp) - 10f, r.Range(0.25f, 0.55f),
                    r.Pick(colors), 0.6f);
            }
        }

        /// <summary>一个体色推出的石材色阶（上游 stone()）。</summary>
        public static Stone StoneFrom(uint c)
        {
            return new Stone
            {
                Light = PxColor.Mix(PxColor.Scale(c, 1.35f), PxColor.White, 0.08f),
                Body = c,
                Shade = PxColor.Scale(c, 0.64f),
                Dust = PxColor.Mix(PxColor.Scale(c, 1.2f), PxColor.Rgb(150, 140, 150), 0.3f),
                Dark = PxColor.Scale(c, 0.42f)
            };
        }

        private static readonly uint MeleeOutline = PxColor.Hex("#1a1422");

        /// <summary>翻滚的碎石：一面受光、一面暗、带描边，寿命末段淡出（上游 rock()）。</summary>
        public static void Rock(PxPainter p, PxBit b, Stone st)
        {
            float r = 0.6f + b.S * 0.75f;
            float fade = Math.Min(1f, b.Life / 0.5f);
            float lx = (float)Math.Cos(b.A) * r * 0.4f;
            float ly = (float)Math.Sin(b.A) * r * 0.4f;
            p.Shade(b.X - r - 1f, b.Y - r - 1f, b.X + r + 1f, b.Y + r + 1f, (x, y, o) =>
            {
                float dx = x - b.X, dy = y - b.Y;
                float d = (float)Math.Sqrt(dx * dx * 1.15f * 1.15f + dy * dy);
                if (d > r + 0.9f) return;
                float lit = dx * lx + dy * ly;
                o.C = d > r ? MeleeOutline : lit < -0.4f ? st.Light : lit > 0.6f ? st.Shade : st.Body;
                o.A = fade;
            });
        }

        /// <summary>
        /// 从 x0 扎出的锯齿裂纹：每条沿地边缘探出、再锯齿扎进地面（y 到 depth 左右），带短分叉。
        /// n 条左右交替（bias &gt; 0 偏向前方）。返回 [{ pts, at (0..1 起始位置), fork }]，一次由 Rng 建完。
        /// </summary>
        public static List<Crack> Cracks(PxMath.Rng R, float x0, int n, float reach,
            float depth = 7f, float bias = 0.3f)
        {
            var outp = new List<Crack>();
            for (int i = 0; i < n; i++)
            {
                float side = R.Chance(0.5f + bias * 0.5f) ? 1f : -1f;
                float L = reach * R.Range(0.45f, 1f) * (i < 2 ? 1f : 0.7f);
                var pts = new List<float[]> { new[] { x0 + side * R.Range(0f, 1.5f), 0f } };
                float x = pts[0][0], y = 0f;
                while (Math.Abs(x - x0) < L && y < depth)
                {
                    x += side * R.Range(1.5f, 3.5f);
                    float stepY = R.Range(-0.6f, 1.6f) * (Math.Abs(x - x0) > 3f ? 1f : 0.3f);
                    y = Math.Min(depth, Math.Max(0f, y + stepY));
                    pts.Add(new[] { (float)Math.Round(x), (float)Math.Round(y) });
                    if (R.Chance(0.18f) && pts.Count > 3 && y < depth - 2f)
                    {
                        var f = new List<float[]> { new[] { (float)Math.Round(x), (float)Math.Round(y) } };
                        float fx = x, fy = y;
                        int steps = R.Int(1, 3);
                        for (int j = steps; j > 0; j--)
                        {
                            fx += side * R.Range(1f, 3f);
                            fy += R.Range(0.8f, 2f);
                            f.Add(new[] { (float)Math.Round(fx), (float)Math.Round(Math.Min(depth + 1f, fy)) });
                        }
                        outp.Add(new Crack { Pts = f, At = Math.Abs(x - x0) / reach, Fork = true });
                    }
                }
                outp.Add(new Crack { Pts = pts, At = 0f, Fork = false });
            }
            return outp;
        }

        /// <summary>
        /// 命中星芒（Sprite Fusion 撞击）：一圈锥形尖刺绕 (x, y)，三遍画（描边、体色、热芯），
        /// 中间一颗白心圆盘。sc 拉长、th 收细。
        /// 参数顺序：core 热芯、body 体色、inner 内段、rim 描边（上游 star()）。
        /// </summary>
        public static void Star(PxPainter p, float x, float y, List<PxSpike> spikes,
            float sc, float th, uint core, uint body, uint inner, uint rim)
        {
            PxImpactsLib.Star(p, x, y, spikes, sc, th, new[] { rim, body, inner, core }, 1f, 2.4f);
        }

        /// <summary>从 (x, y) 飞出的薄弧：半径 r 上、角 a 附近 arc 弧度的一弯，按 k 抖动淡化。</summary>
        public static void Sliver(PxPainter p, float x, float y, float a, float r, float arc, uint c, float k)
        {
            int n = (int)Math.Ceiling(r * arc * 2.2f);
            for (int j = 0; j <= n; j++)
            {
                float u = j / (float)n - 0.5f;
                float th = a + u * arc;
                float w = 1.4f * (1f - Math.Abs(u) * 2f);
                for (float o = -w * 0.5f; o <= w * 0.5f + 0.01f; o += 0.5f)
                    p.Dot(x + (float)Math.Cos(th) * (r + o), y + (float)Math.Sin(th) * (r + o), c, k);
            }
        }

        /// <summary>折线的前 len 像素：逐段回调 fn(x0, y0, x1, y1, d)（d 为累计距离）。</summary>
        public static void Along(List<float[]> pts, float len, Action<float, float, float, float, float> fn)
        {
            float d = 0f;
            for (int i = 1; i < pts.Count && d < len; i++)
            {
                float x0 = pts[i - 1][0], y0 = pts[i - 1][1];
                float x1 = pts[i][0], y1 = pts[i][1];
                float l = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
                float f = Math.Min(1f, (len - d) / l);
                fn(x0, y0, x0 + (x1 - x0) * f, y0 + (y1 - y0) * f, d);
                d += l;
            }
        }

        /// <summary>上游 ease.inOutSine：0→1→0 平滑过冲（PxMath 未收录，近战本类内自用）。</summary>
        public static float InOutSine(float t)
        {
            t = PxMath.Clamp(t);
            return -(float)Math.Cos(t * Math.PI) / 2f + 0.5f;
        }
    }
}
