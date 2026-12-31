using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 奥术片公共画法（上游 src/fx/arcane/_lib.js 的移植）：4×4 Bayer 阈值、mote 光粒、贴地环、
    /// 原创符文/纹章字母表，循环闭式粒子与抛射轨迹。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// 抖动色阶与电弧画法改编自 Sprite Fusion 开源黑洞/能量（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// </summary>
    public static class PxArcaneLib
    {
        /// <summary>PAL.arcane 暗→亮（上游 color.js）。</summary>
        public static readonly uint[] ArcanePalette =
        {
            PxColor.Hex("#140a26"), PxColor.Hex("#2b1252"), PxColor.Hex("#481c88"),
            PxColor.Hex("#6b2cc0"), PxColor.Hex("#9a48ec"), PxColor.Hex("#c684ff"),
            PxColor.Hex("#ecc8ff"), PxColor.Hex("#ffffff")
        };

        private static readonly float[] BayerTable =
        {
            0.5f / 16f, 8.5f / 16f, 2.5f / 16f, 10.5f / 16f,
            12.5f / 16f, 4.5f / 16f, 14.5f / 16f, 6.5f / 16f,
            3.5f / 16f, 11.5f / 16f, 1.5f / 16f, 9.5f / 16f,
            15.5f / 16f, 7.5f / 16f, 13.5f / 16f, 5.5f / 16f
        };

        /// <summary>含 (x, y) 像素格的 4×4 有序抖动阈值（0..1）。</summary>
        public static float BayerAt(float x, float y)
        {
            return BayerTable[(((int)Math.Floor(y) & 3) << 2) | ((int)Math.Floor(x) & 3)];
        }

        /// <summary>一颗漂移光粒：亮头、暗尾、加光（对应 _lib.js 的 mote）。</summary>
        public static void Mote(PxPainter p, float x, float y, float vx, float vy, uint c,
            float size = 1f, float k = 1f, float glow = 0.4f)
        {
            float sp = (float)Math.Sqrt(vx * vx + vy * vy);
            if (sp <= 0.0001f) sp = 1f;
            float ux = vx / sp, uy = vy / sp;
            float len = Math.Min(16f, 0.5f + sp * 0.026f) * size;
            float a = k < 0.35f ? k / 0.35f : 1f;
            if (len > 1.2f)
                p.Line(x - ux * len, y - uy * len, x - ux * len * 0.35f, y - uy * len * 0.35f,
                    PxColor.Scale(c, 0.55f), a);
            p.Line(x - ux * len * 0.4f, y - uy * len * 0.4f, x, y, c, a);
            if (glow > 0f) p.Glow(x, y, 2.5f + size, c, glow * k);
        }

        /// <summary>
        /// 一道能量冲刺线（对应 _lib.js 的 streak）：白尖、着色中段、暗淡点状尾；可选光晕。
        /// </summary>
        public static void Streak(PxPainter p, float x, float y, float vx, float vy, uint c,
            float a = 1f, float maxLen = 7f, float glow = 0.4f)
        {
            float sp = (float)Math.Sqrt(vx * vx + vy * vy);
            if (sp <= 0.0001f) sp = 1f;
            float ux = vx / sp, uy = vy / sp;
            float L = PxMath.Clamp(sp / 30f, 1f, maxLen);
            for (float d = L; d >= 0f; d -= 0.5f)
            {
                uint col = d < 1f ? PxColor.White : d < L * 0.5f ? c : PxColor.Scale(c, 0.6f);
                float al = (d < L * 0.5f ? 1f : 1.2f - d / L) * a;
                p.Dot(x - ux * d, y - uy * d, col, al);
            }
            if (glow > 0f) p.Glow(x, y, 4f, c, glow * a);
        }

        /// <summary>
        /// 亮度 I(0..1) 按色阶 R 分级，邻级之间 4×4 有序抖动；lo 以下经抖动淡出返回 0。
        /// 对应 _lib.js 的 tone。
        /// </summary>
        public static uint Tone(uint[] R, float I, float x, float y, float lo = 0.06f, float sharp = 0f)
        {
            float b = BayerAt(x, y);
            if (I < lo && b > I / lo) return 0u;
            int n = R.Length - 1;
            float f = PxMath.Clamp(I) * n;
            int i = (int)Math.Floor(f);
            float q = sharp > 0f ? PxMath.Clamp((f - i - 0.5f) / (1f - sharp) + 0.5f) : f - i;
            if (q > b) i = Math.Min(n, i + 1);
            return R[i];
        }

        /// <summary>一圈厚 w 的环（对应上游 painter.ring：r-w 到 r 之间逐像素写入）。</summary>
        public static void Ring(PxPainter p, float cx, float cy, float r, float w, uint c, float a = 1f)
        {
            if (r <= 0f) return;
            float r0 = Math.Max(0f, r - w);
            p.Shade(cx - r, cy - r, cx + r, cy + r, (x, y, o) =>
            {
                float dx = x - cx, dy = y - cy, d2 = dx * dx + dy * dy;
                if (d2 > r * r || d2 < r0 * r0) return;
                o.C = c;
                o.A = a;
            });
        }

        /// <summary>
        /// 贴地（或任意斜面）环：圆心 (cx, cy)、半径 r、sy 纵向压扁；1px 厚，颜色/透明度按角度取值，
        /// keep 选画哪一半（远半圈 sin(g) &lt; 0）。对应 _lib.js 的 floorRing。
        /// </summary>
        public static void FloorRing(PxPainter p, float cx, float cy, float r, float sy,
            Func<float, uint> cFn, Func<float, float> aFn, Func<float, bool> keep)
        {
            if (r < 0.5f) return;
            float ry = r * sy, ry2 = Math.Max(0.3f, ry);
            p.Shade(cx - r - 1f, cy - ry - 1f, cx + r + 1f, cy + ry + 1f, (x, y, o) =>
            {
                float nx = (x - cx) / r, ny = (y - cy) / ry2;
                float d = (float)Math.Sqrt(nx * nx + ny * ny);
                if (d < 1e-6f) return;
                float g = (float)Math.Sqrt((nx / r) * (nx / r) + (ny / ry2) * (ny / ry2)) / d;
                if (Math.Abs(d - 1f) / g > 0.5f) return;
                float ang = (float)Math.Atan2(ny, nx);
                if (keep != null && !keep(ang)) return;
                o.C = cFn != null ? cFn(ang) : 0u;
                o.A = aFn != null ? aFn(ang) : 1f;
            });
        }

        /// <summary>常数颜色/透明度版本的贴地环。</summary>
        public static void FloorRing(PxPainter p, float cx, float cy, float r, float sy,
            uint c, float a, Func<float, bool> keep)
        {
            FloorRing(p, cx, cy, r, sy, _ => c, _ => a, keep);
        }

        // ---- 原创符文字母表：3×5 直立可读的尖角字形（_lib.js GLYPHS） ----

        private static readonly string[] GlyphRows =
        {
            ".#.", "#.#", ".#.", ".#.", "#.#",
            "#.#", "#.#", ".#.", "#.#", "#.#",
            "##.", "#.#", "##.", "#..", "#..",
            "#..", "#.#", "###", "#.#", "..#",
            ".##", "#..", ".#.", "..#", "##.",
            "###", ".#.", "###", ".#.", ".#.",
            "#.#", "###", "#.#", "..#", "..#",
            ".#.", ".##", ".#.", "##.", ".#."
        };

        /// <summary>符文 i 立在 (x, y)：底行落在 y、以 x 为中心；under 为可选的下移一色厚度边。</summary>
        public static void Glyph(PxPainter p, int i, float x, float y, uint c, float a = 1f, uint under = 0u)
        {
            int g = ((i % 8) + 8) % 8;
            int X = (int)Math.Round(x) - 1;
            int Y = (int)Math.Round(y) - 5 + 1;
            if (under != 0u) DrawGlyph(p, g, X, Y + 1, under, a);
            DrawGlyph(p, g, X, Y, c, a);
        }

        private static void DrawGlyph(PxPainter p, int g, int X, int Y, uint c, float a)
        {
            for (int r = 0; r < 5; r++)
            {
                string row = GlyphRows[g * 5 + r];
                for (int q = 0; q < 3; q++)
                    if (row[q] == '#') p.Dot(X + q, Y + r, c, a);
            }
        }

        // ---- 5×7 纹章：独立漂浮/飞行的符文（_lib.js SIGILS） ----

        private static readonly string[] SigilRows =
        {
            "..#..", ".#.#.", "#.#.#", "..#..", ".###.", "..#..", ".#.#.",
            "#...#", ".#.#.", "..#..", ".###.", "..#..", ".#.#.", "#...#",
            "#....", "##...", "#.#..", "#..#.", "#.#..", "##...", "#....",
            "..#..", "#.#.#", ".###.", "..#..", "..#..", ".#.#.", "#...#",
            "#.#.#", "#.#.#", "#####", "..#..", "..#..", "..#..", ".###.",
            "#...#", "##.##", "#.#.#", "#...#", "#.#.#", "##.##", "#...#",
            "..#..", ".#.#.", "#...#", ".#.#.", "..#..", "..#..", "..#..",
            "#..#.", "#.#..", "##...", "#....", "##...", "#.#..", "#..#."
        };

        /// <summary>纹章 i 居中于 (x, y)；edge 为可选的 1px 深色外描边。</summary>
        public static void Sigil(PxPainter p, int i, float x, float y, uint c, float a = 1f, uint edge = 0u)
        {
            int g = ((i % 8) + 8) % 8;
            int X = (int)Math.Round(x) - 2;
            int Y = (int)Math.Round(y) - 3;
            if (edge != 0u)
            {
                DrawSigil(p, g, X + 1, Y, edge, a);
                DrawSigil(p, g, X - 1, Y, edge, a);
                DrawSigil(p, g, X, Y + 1, edge, a);
                DrawSigil(p, g, X, Y - 1, edge, a);
            }
            DrawSigil(p, g, X, Y, c, a);
        }

        private static void DrawSigil(PxPainter p, int g, int X, int Y, uint c, float a)
        {
            for (int r = 0; r < 7; r++)
            {
                string row = SigilRows[g * 7 + r];
                for (int q = 0; q < 5; q++)
                    if (row[q] == '#') p.Dot(X + q, Y + r, c, a);
            }
        }

        // ---- 闭式循环粒子（对应 particles.js 的 cycle） ----

        /// <summary>周期 period 内循环重生的粒子：life 为常数寿命。</summary>
        public static void Cycle(float t, float period, int count, int seed, float life,
            Action<float, float, PxMath.Rng, int> fn)
        {
            Cycle(t, period, count, seed, g => life, fn);
        }

        /// <summary>周期 period 内循环重生的粒子：life 可按粒子自带随机流取值。</summary>
        public static void Cycle(float t, float period, int count, int seed, Func<PxMath.Rng, float> life,
            Action<float, float, PxMath.Rng, int> fn)
        {
            // g 流用于出生时刻/寿命，r 流用于回调；两个流实例在粒子间复用，按种子重置，
            // 每颗粒子拿到的随机序列与逐粒子 new Rng 完全一致。
            var g = new PxMath.Rng(1);
            var r = new PxMath.Rng(1);
            for (int i = 0; i < count; i++)
            {
                g.Reset(unchecked((int)PxMath.Hash(seed, i, 911)));
                float born = g.Next() * period;
                float L = life(g);
                float age = PxMath.Wrap(t - born, period);
                r.Reset(unchecked((int)PxMath.Hash(seed, i)));
                for (; age < L; age += period) fn(age, L, r, i);
            }
        }

        /// <summary>抛射轨迹（对应 particles.js 的 fly）：g 重力、drag 线性阻力。</summary>
        public static void Fly(float x, float y, float vx, float vy, float t, float g, float drag,
            out float ox, out float oy)
        {
            if (drag <= 0f)
            {
                ox = x + vx * t;
                oy = y + vy * t + 0.5f * g * t * t;
                return;
            }
            float f = (1f - (float)Math.Exp(-drag * t)) / drag;
            float vt = g / drag;
            ox = x + vx * f;
            oy = vt * t + (vy - vt) * f;
        }

        /// <summary>抛射 t 时刻的速度（对应 particles.js 的 flyV）。</summary>
        public static void FlyV(float vx, float vy, float t, float g, float drag,
            out float ovx, out float ovy)
        {
            if (drag <= 0f)
            {
                ovx = vx;
                ovy = vy + g * t;
                return;
            }
            float e = (float)Math.Exp(-drag * t);
            float vt = g / drag;
            ovx = vx * e;
            ovy = vt + (vy - vt) * e;
        }

        /// <summary>循环不接缝的一维噪声（对应 math.js 的 loopNoise）。</summary>
        public static float LoopNoise(float phase, float radius, int seed)
        {
            float a = phase * PxMath.TAU;
            return PxMath.Noise2((float)Math.Cos(a) * radius + 50f, (float)Math.Sin(a) * radius + 50f, seed);
        }

        /// <summary>
        /// 可平铺的 2D 值噪声（对应 math.js 的 tileNoise）：x 方向每 px、y 方向每 py 格重复；0 表示不重复。
        /// </summary>
        public static float TileNoise(float x, float y, int px, int py, int seed)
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
            float lx = PxMath.Lerp(PxMath.Lerp(a, b, ux), PxMath.Lerp(c, d, ux), uy);
            return lx * 2f - 1f;
        }
    }
}
