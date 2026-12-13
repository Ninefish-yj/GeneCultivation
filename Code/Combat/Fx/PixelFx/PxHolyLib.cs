using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 圣光类共用件（上游 fx/holy/_lib.js 逐函数移植）：金/绿/灰三色阶、贴地椭圆环、光之羽毛（含摇摆下落模拟）、
    /// 十字光符、按亮度映射色阶，以及上游 math.js 里本项目数学层缺失的 inOut 缓动。
    /// 十字光符的明暗斜面改编自 Sprite Fusion 的开源治愈特效
    /// （https://www.spritefusion.com/pixel-art-vfx/heal），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// </summary>
    public static class PxHolyLib
    {
        /// <summary>圣光金：暗到亮——梅紫影、锈、琥珀、金、浅金、奶金、米白、白。</summary>
        public static readonly uint[] Gold =
        {
            PxColor.Hex("#3b1d2a"), PxColor.Hex("#7a3a2c"), PxColor.Hex("#c4652e"), PxColor.Hex("#f0a040"),
            PxColor.Hex("#ffd25e"), PxColor.Hex("#fff0a0"), PxColor.Hex("#fffbe0"), PxColor.White
        };

        /// <summary>治愈绿（暖调）：深松、叶、春绿、黄绿高光、奶白。</summary>
        public static readonly uint[] Green =
        {
            PxColor.Hex("#0e2a24"), PxColor.Hex("#14472f"), PxColor.Hex("#1d6e3a"), PxColor.Hex("#2f9a45"),
            PxColor.Hex("#5cc654"), PxColor.Hex("#a0e46c"), PxColor.Hex("#dcffb4"), PxColor.White
        };

        /// <summary>余烬灰：亡者之色，冷灰紫，暗到亮。</summary>
        public static readonly uint[] Ash =
        {
            PxColor.Hex("#16131c"), PxColor.Hex("#26222f"), PxColor.Hex("#3a3546"), PxColor.Hex("#524c5e"),
            PxColor.Hex("#6e6878"), PxColor.Hex("#8c8796")
        };

        // ---- 缓动（PxMath 未覆盖的上游 ease）----

        /// <summary>上游 ease.inOutCubic。</summary>
        public static float InOutCubic(float t)
        {
            t = PxMath.Clamp(t);
            return t < 0.5f ? 4f * t * t * t : 1f - (float)Math.Pow(-2f * t + 2f, 3) / 2f;
        }

        /// <summary>上游 ease.inOutSine。</summary>
        public static float InOutSine(float t)
        {
            return -(float)(Math.Cos(Math.PI * PxMath.Clamp(t)) - 1.0) / 2f;
        }

        // ---- 椭圆环的半圈谓词（sin(g) > 0 为近侧）----

        /// <summary>远侧半圈（贴地平面的后半）。</summary>
        public static bool Far(float g) { return Math.Sin(g) < 0f; }

        /// <summary>近侧半圈（贴地平面的前半）。</summary>
        public static bool Near(float g) { return Math.Sin(g) >= 0f; }

        /// <summary>按像素亮度映射到色阶（保留原画明暗的上色），lift 为亮度增益。</summary>
        public static uint ToneOf(uint[] R, uint c, float lift = 0f)
        {
            int i = (int)Math.Floor((PxColor.Luma(c) * 1.1f + lift) * R.Length);
            return R[PxMath.ClampInt(i, 0, R.Length - 1)];
        }

        // ---- 贴地椭圆环 ----

        /// <summary>
        /// 1 像素椭圆环（倾斜平面上的一圈）：中心 (cx,cy)，半轴 rx/ry。c/a 可为随辐角 g 变化的函数，
        /// keep(g) 挑出要画的半圈（sin(g)>0 为近侧）。
        /// </summary>
        public static void Oval(PxPainter p, float cx, float cy, float rx, float ry,
            Func<float, uint> cFn, Func<float, float> aFn = null, Func<float, bool> keep = null)
        {
            if (rx < 0.5f) return;
            int n = (int)Math.Ceiling(Math.Max(rx, ry) * PxMath.TAU * 1.5f) + 6;
            for (int j = 0; j < n; j++)
            {
                float g = (j / (float)n) * PxMath.TAU;
                if (keep != null && !keep(g)) continue;
                uint c = cFn(g);
                float a = aFn == null ? 1f : aFn(g);
                p.Dot(cx + (float)Math.Cos(g) * rx, cy + (float)Math.Sin(g) * ry, c, a);
            }
        }

        /// <summary>常量颜色/透明度的椭圆环重载。</summary>
        public static void Oval(PxPainter p, float cx, float cy, float rx, float ry, uint c, float a = 1f,
            Func<float, bool> keep = null)
        {
            Oval(p, cx, cy, rx, ry, _ => c, _ => a, keep);
        }

        /// <summary>颜色随辐角、透明度为常量的椭圆环重载。</summary>
        public static void Oval(PxPainter p, float cx, float cy, float rx, float ry, Func<float, uint> cFn, float a,
            Func<float, bool> keep = null)
        {
            Oval(p, cx, cy, rx, ry, cFn, _ => a, keep);
        }

        // ---- 光之羽毛 ----

        /// <summary>
        /// 一根光羽：羽根在 (x,y)，沿 ang 指向，长 len、宽 wid；R 为暗→亮色阶（6 级以上），a 透明度，
        /// side=1 顺时针一侧羽片、-1 另一侧，hot 0..1 泛白（闪光），quill 为羽根收窄起点。
        /// 白羽轴、吃光的前棱、暖暗后缘把相邻羽毛分开，羽身由羽根的奶油色渐到金，羽尖收成光。
        /// </summary>
        public static void Feather(PxPainter p, float x, float y, float ang, float len, float wid, uint[] R,
            float a = 1f, int side = 1, float hot = 0f, float quill = 0.02f)
        {
            if (len < 1.5f || a <= 0.02f) return;
            int n = R.Length;
            float ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang);
            float x1 = x + ca * len, y1 = y + sa * len;
            float pad = wid + 1.2f;
            bool h = hot > 0.5f;
            uint edge = h ? R[n - 3] : R[n - 5];
            uint lead = h ? PxColor.White : R[n - 2];
            uint[] B = h
                ? new[] { PxColor.White, PxColor.White, R[n - 2] }
                : new[] { R[n - 2], R[n - 3], R[n - 4] };
            p.Each(Math.Min(x, x1) - pad, Math.Min(y, y1) - pad, Math.Max(x, x1) + pad, Math.Max(y, y1) + pad,
                (px, py, sx, sy) =>
                {
                    float dx = px - x, dy = py - y;
                    float u = (dx * ca + dy * sa) / len;
                    if (u < 0f || u > 1.05f) return;
                    float v = (-dx * sa + dy * ca) * side;
                    float av = Math.Abs(v);
                    float t1 = PxMath.Clamp((u - quill) / 0.22f);
                    float t2 = Math.Max(0f, (u - 0.55f) / 0.47f);
                    float w = wid * (float)Math.Sqrt(t1) * (float)Math.Sqrt(Math.Max(0f, 1f - t2 * t2));
                    float lim = v < 0f ? w * 0.42f : w;
                    float fade = u < 0.72f ? 1f : 1f - (u - 0.72f) * 1.6f;
                    if (av < 0.5f && u < 0.9f) { p.Put(sx, sy, u < 0.5f ? PxColor.White : B[0], a); return; }
                    if (av > lim + 0.05f || w < 0.5f) return;
                    if (lim - av < 1f)
                    {
                        p.Put(sx, sy, v > 0f ? (u > 0.85f ? B[2] : edge) : lead, a * fade);
                        return;
                    }
                    if (u < 0.72f) { p.Put(sx, sy, u < 0.38f ? B[0] : B[1], a); return; }
                    p.BlendPx(sx, sy, B[2], a * fade);
                });
        }

        /// <summary>
        /// 甩出后急刹、再像钟摆一样摇摆着下沉的散羽；落地后摊平淡出。
        /// add({...}) 喂入初值；update(dt) 积分；draw(p, R, layer) 分层画（layer: "back"/"front"/null）。
        /// </summary>
        public sealed class Feathers
        {
            internal sealed class F
            {
                public float X, Y, VX, VY, A, Len, Wid, Life, Max, Age, Delay;
                public float Ph, W, Amp, Sink, Va, Tilt, Side;
                public bool Back, Landed;
            }

            private readonly PxMath.Rng _r;
            private readonly float _floor;
            private readonly List<F> _list = new List<F>();

            public Feathers(PxMath.Rng rng, float floor = 0f)
            {
                _r = rng;
                _floor = floor;
            }

            public int Count { get { return _list.Count; } }

            /// <summary>列表访问（供特效挑选某根羽毛落点），勿在遍历中改集合。</summary>
            internal List<F> List { get { return _list; } }

            public void Add(float x, float y, float vx, float vy, float a, float len, float wid, float life,
                float delay = 0f, bool back = false, float side = 0f, float sink = 0f, float amp = 0f)
            {
                var f = new F
                {
                    X = x, Y = y, VX = vx, VY = vy, A = a, Len = len, Wid = wid, Life = life, Max = life,
                    Delay = delay, Back = back, Landed = false,
                    Side = side == 0f ? _r.Sign() : side, Ph = _r.Range(0f, PxMath.TAU), W = _r.Range(3.2f, 4.6f),
                    Amp = amp > 0f ? amp : _r.Range(6f, 11f),
                    Sink = sink > 0f ? sink : _r.Range(14f, 24f),
                    Va = _r.Range(-9f, 9f), Tilt = _r.Range(-0.35f, 0.35f)
                };
                _list.Add(f);
            }

            public void Update(float dt)
            {
                for (int i = _list.Count - 1; i >= 0; i--)
                {
                    var f = _list[i];
                    if (f.Delay > 0f) { f.Delay -= dt; continue; }
                    f.Life -= dt;
                    if (f.Life <= 0f) { _list.RemoveAt(i); continue; }
                    f.Age += dt;
                    if (f.Landed)
                    {
                        f.A += ((float)Math.Round(f.A / Math.PI) * (float)Math.PI - f.A) * Math.Min(1f, dt * 10f);
                        continue;
                    }
                    // 甩出：阻力在旋转期间把速度快速吃掉
                    f.VX -= f.VX * 3.4f * dt;
                    f.VY -= f.VY * 3.4f * dt;
                    float s = PxMath.Smooth(0.1f, 0.6f, f.Age);
                    float ph = f.Age * f.W + f.Ph;
                    float c = (float)Math.Cos(ph);
                    // 摇摆：横摆一下，摆到底部时下沉最快
                    f.X += (f.VX + (float)Math.Sin(ph) * f.Amp * s * 0.9f) * dt;
                    f.Y += (f.VY + f.Sink * s * (c * c * 1.5f - 0.2f)) * dt;
                    // 顺着摆向放平，两端翘起
                    float rest = (float)Math.Round(f.A / Math.PI) * (float)Math.PI + f.Tilt + (float)Math.Sin(ph) * 0.6f;
                    f.A += f.Va * dt * (1f - s) + (rest - f.A) * Math.Min(1f, dt * 5f * s);
                    if (f.Y >= _floor - 0.5f)
                    {
                        f.Y = _floor - 0.5f;
                        f.Landed = true;
                        f.Life = Math.Min(f.Life, 0.6f);
                    }
                }
            }

            public void Draw(PxPainter p, uint[] R, string layer = null)
            {
                foreach (var f in _list)
                {
                    if (f.Delay > 0f) continue;
                    if (layer != null && (f.Back ? "back" : "front") != layer) continue;
                    float k = f.Life / f.Max;
                    float a = Math.Min(1f, Math.Min(f.Life / 0.45f, f.Age / 0.06f));
                    float ca = (float)Math.Cos(f.A), sa = (float)Math.Sin(f.A);
                    Feather(p, f.X - ca * f.Len / 2f, f.Y - sa * f.Len / 2f, f.A, f.Len, f.Wid, R, a,
                        (int)f.Side, f.Age < 0.06f ? 1f : 0f, 0.2f);
                    p.Glow(f.X, f.Y, 4f + f.Len * 0.5f, R[R.Length - 3], 0.22f * a * (0.4f + 0.6f * k));
                }
            }
        }

        // ---- 十字光符 ----

        /// <summary>
        /// 十字光符，中心 (x,y)：臂长 L(1..4)、粗细 th(1 或 3)；白芯与光脊，彩色臂左上吃光、右下压暗。
        /// R 为暗→亮色阶。glint 时两臂端点刷白。
        /// </summary>
        public static void Plus(PxPainter p, float x, float y, int L, int th, uint[] R, float a = 1f, bool glint = false)
        {
            int n = R.Length;
            int X = (int)Math.Round(x), Y = (int)Math.Round(y);
            int w = th > 1 ? 1 : 0;
            bool Ins(int i, int j) => (Math.Abs(i) <= w && Math.Abs(j) <= L) || (Math.Abs(j) <= w && Math.Abs(i) <= L);
            for (int j = -L - 1; j <= L + 1; j++)
                for (int i = -L - 1; i <= L + 1; i++)
                {
                    if (!Ins(i, j))
                    {
                        if (w != 0 && (Ins(i - 1, j) || Ins(i + 1, j) || Ins(i, j - 1) || Ins(i, j + 1)))
                            p.Dot(X + i, Y + j, R[Math.Max(0, n - 6)], a * 0.9f);
                        continue;
                    }
                    uint c;
                    if (w == 0) c = i == 0 && j == 0 ? PxColor.White : Math.Abs(i) + Math.Abs(j) >= L ? R[n - 3] : R[n - 2];
                    else if (i == 0 && j == 0) c = PxColor.White;
                    else if (i == 0 || j == 0) c = Math.Abs(i) + Math.Abs(j) < L ? R[n - 2] : R[n - 3];
                    else c = i < 0 || j < 0 ? R[n - 3] : R[n - 5];
                    if (glint && ((i == 0 && j == -L) || (i == -L && j == 0))) c = PxColor.White;
                    p.Dot(X + i, Y + j, c, a);
                }
        }

        /// <summary>实心圆盘，颜色按「到中心的比例 d」与「辐角 a」回调（对应上游 p.circle 的函数色重载）。</summary>
        public static void CircleTint(PxPainter p, float cx, float cy, float r, Func<float, float, uint> cFn)
        {
            if (r < 0.6f) { p.Px(cx, cy, cFn(0f, 0f)); return; }
            float r2 = r * r;
            p.Each(cx - r, cy - r, cx + r, cy + r, (x, y, sx, sy) =>
            {
                float dx = x - cx, dy = y - cy;
                float d2 = dx * dx + dy * dy;
                if (d2 > r2) return;
                p.Put(sx, sy, cFn((float)Math.Sqrt(d2) / r, (float)Math.Atan2(dy, dx)));
            });
        }
    }
}
