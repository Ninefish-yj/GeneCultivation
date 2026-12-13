using System;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 画笔的补充图元（上游 core/painter.js 中 PxPainter 尚未覆盖的 beam/ring/arc/sprite/mask 与
    /// core/math.js 的 rng() 工厂）。只做几何与采样，不持有状态，特效按需调用。
    /// </summary>
    public static class PxArt
    {
        // ---- core/math.js 的 rng(...ns)：由整数哈希出一个确定性随机流

        /// <summary>对应上游 rng(seed, i, ...)：同一组整数永远给出同一串随机数。</summary>
        public static PxMath.Rng RngOf(params int[] ns)
        {
            return new PxMath.Rng((int)PxMath.Hash(ns));
        }

        /// <summary>上游 pingpong(x)：0→1→0 的往返。</summary>
        public static float Pingpong(float x)
        {
            return 1f - Math.Abs(PxMath.Wrap(x, 2f) - 1f);
        }

        /// <summary>上游 invLerp。</summary>
        public static float InvLerp(float a, float b, float x)
        {
            return b == a ? 0f : (x - a) / (b - a);
        }

        /// <summary>上游 remap。</summary>
        public static float Remap(float x, float a0, float a1, float b0, float b1)
        {
            return PxMath.Lerp(b0, b1, InvLerp(a0, a1, x));
        }

        public static float Dist(float x0, float y0, float x1, float y1)
        {
            float dx = x1 - x0, dy = y1 - y0;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public static float AngleTo(float x0, float y0, float x1, float y1)
        {
            return (float)Math.Atan2(y1 - y0, x1 - x0);
        }

        // ---- 字符精灵（上游 painter.sprite）

        /// <summary>
        /// 用字符行画点阵精灵：'.' 与空格为空，(x, y) 是左上角。pal 把字符映射成颜色，
        /// 返回 0 表示该字符不画。scale 大于 1 时按 scale×scale 的实心块放大（与上游一致）。
        /// </summary>
        public static void Sprite(PxPainter p, string[] rows, Func<char, uint> pal, float x, float y,
            float scale = 1f, float a = 1f, bool flip = false, bool flipY = false, uint tint = 0u)
        {
            if (rows == null || rows.Length == 0) return;
            int h = rows.Length, w = rows[0].Length;
            for (int r = 0; r < h; r++)
            {
                string row = rows[r];
                for (int q = 0; q < row.Length; q++)
                {
                    char ch = row[q];
                    if (ch == '.' || ch == ' ') continue;
                    uint c = tint != 0u ? tint : pal(ch);
                    if (c == 0u) continue;
                    int col = flip ? w - 1 - q : q;
                    int rr = flipY ? h - 1 - r : r;
                    if (scale == 1f) p.Dot(x + col, y + rr, c, a);
                    else p.Rect(x + col * scale, y + rr * scale, scale, scale, c, a);
                }
            }
        }

        // ---- 粗线（上游 painter.beam）：圆头、带横向衰减

        public static void Beam(PxPainter p, float x0, float y0, float x1, float y1, float width,
            Func<float, float, uint> c, Func<float, float, float> a)
        {
            float r = width * 0.5f, dx = x1 - x0, dy = y1 - y0;
            float l2 = dx * dx + dy * dy;
            if (l2 < 1e-9f) l2 = 1e-9f;
            p.Shade(Math.Min(x0, x1) - r, Math.Min(y0, y1) - r, Math.Max(x0, x1) + r, Math.Max(y0, y1) + r,
                (x, y, o) =>
                {
                    float u = PxMath.Clamp(((x - x0) * dx + (y - y0) * dy) / l2);
                    float px = x0 + dx * u - x, py = y0 + dy * u - y;
                    float d2 = px * px + py * py;
                    if (d2 > r * r) return;
                    float v = (float)Math.Sqrt(d2) / r;
                    o.C = c(u, v);
                    o.A = a(u, v);
                });
        }

        public static void Beam(PxPainter p, float x0, float y0, float x1, float y1, float width, uint c, float a = 1f)
        {
            Beam(p, x0, y0, x1, y1, width, (u, v) => c, (u, v) => a);
        }

        // ---- 环带（上游 painter.ring）：半径 r-w 到 r

        public static void Ring(PxPainter p, float cx, float cy, float r, float w,
            Func<float, float, uint> c, Func<float, float, float> a)
        {
            float r0 = Math.Max(0f, r - w), r2 = r * r, r02 = r0 * r0;
            p.Shade(cx - r, cy - r, cx + r, cy + r, (x, y, o) =>
            {
                float dx = x - cx, dy = y - cy, d2 = dx * dx + dy * dy;
                if (d2 > r2 || d2 < r02) return;
                float v = w > 0f ? ((float)Math.Sqrt(d2) - r0) / (r - r0 == 0f ? 1f : r - r0) : 1f;
                o.C = c(v, (float)Math.Atan2(dy, dx));
                o.A = a(v, (float)Math.Atan2(dy, dx));
            });
        }

        public static void Ring(PxPainter p, float cx, float cy, float r, float w, uint c, float a = 1f)
        {
            Ring(p, cx, cy, r, w, (v, ang) => c, (v, ang) => a);
        }

        // ---- 弧带（上游 painter.arc）：只画环的一段，w 可随 u 变化

        public static void Arc(PxPainter p, float cx, float cy, float r, float w, float a0, float a1,
            Func<float, float, uint> c, Func<float, float, float> a)
        {
            float span = a1 - a0;
            if (span <= 0f) return;
            p.Shade(cx - r, cy - r, cx + r, cy + r, (x, y, o) =>
            {
                float dx = x - cx, dy = y - cy, d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > r) return;
                float ang = (float)Math.Atan2(dy, dx) - a0;
                ang -= (float)Math.Floor(ang / PxMath.TAU) * PxMath.TAU;
                if (ang > span) return;
                float u = ang / span;
                if (w <= 0f || d < r - w) return;
                float v = (d - (r - w)) / w;
                o.C = c(u, v);
                o.A = a(u, v);
            });
        }

        public static void Arc(PxPainter p, float cx, float cy, float r, float w, float a0, float a1, uint c, float a = 1f)
        {
            Arc(p, cx, cy, r, w, a0, a1, (u, v) => c, (u, v) => a);
        }

        /// <summary>弧带，宽度随 u 变化（两端收尖的新月形）。</summary>
        public static void Arc(PxPainter p, float cx, float cy, float r, Func<float, float> wFn, float a0, float a1,
            Func<float, float, uint> c, Func<float, float, float> a)
        {
            float span = a1 - a0;
            if (span <= 0f) return;
            p.Shade(cx - r, cy - r, cx + r, cy + r, (x, y, o) =>
            {
                float dx = x - cx, dy = y - cy, d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > r) return;
                float ang = (float)Math.Atan2(dy, dx) - a0;
                ang -= (float)Math.Floor(ang / PxMath.TAU) * PxMath.TAU;
                if (ang > span) return;
                float u = ang / span, ww = wFn(u);
                if (ww <= 0f || d < r - ww) return;
                float v = (d - (r - ww)) / ww;
                o.C = c(u, v);
                o.A = a(u, v);
            });
        }

        // ---- 掩膜（上游 painter.mask / outline）

        /// <summary>把一张 w×h 的 0/1 掩膜以左上角 (x, y) 打点，颜色可为逐格函数。</summary>
        public static void Mask(PxPainter p, uint[] data, int w, int h, float x, float y,
            Func<int, int, uint> c, Func<int, int, float> a)
        {
            for (int my = 0; my < h; my++)
                for (int mx = 0; mx < w; mx++)
                    if (data[my * w + mx] != 0u) p.Dot(x + mx, y + my, c(mx, my), a(mx, my));
        }

        public static void Mask(PxPainter p, uint[] data, int w, int h, float x, float y, uint c, float a = 1f)
        {
            Mask(p, data, w, h, x, y, (mx, my) => c, (mx, my) => a);
        }

        /// <summary>掩膜外侧一圈 1 像素描边。</summary>
        public static void Outline(PxPainter p, uint[] data, int w, int h, float x, float y, uint c, float a = 1f)
        {
            Func<int, int, bool> at = (mx, my) =>
                mx >= 0 && my >= 0 && mx < w && my < h && data[my * w + mx] != 0u;
            for (int my = -1; my <= h; my++)
                for (int mx = -1; mx <= w; mx++)
                    if (!at(mx, my) && (at(mx - 1, my) || at(mx + 1, my) || at(mx, my - 1) || at(mx, my + 1)))
                        p.Dot(x + mx, y + my, c, a);
        }

        // ---- 文字（上游 painter.text）：align 取 left/center/right，y 为文字顶端

        public static void Text(PxPainter p, string s, float x, float y, uint c, int scale = 1, string align = "left", float a = 1f)
        {
            float w = PxFont.MeasureText(s, scale);
            float left = align == "center" ? x - w * 0.5f : align == "right" ? x - w : x;
            PxFont.DrawText(p, s, (float)Math.Round(left), (float)Math.Round(y), c, scale, a);
        }
    }
}
