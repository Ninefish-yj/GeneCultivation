using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 状态类（status）共用件，逐函数移植上游 fx/status/_lib.js 与 core/particles.js、core/math.js 中
    /// 不依赖角色 actor.mask 的部分：确定性循环粒子 cycle、闭环位移 travel、周期噪声 tnoise / tileFbm、
    /// 火舌 tongue / 火球 flame / 烟团 smoke / 余烬 ember / 光雾 haze，以及位图 bitmap、描边图标 icon、
    /// 单位形状 shaped（心形 heartShape / 星形 starShape）。
    /// 本工程无 actor 剪影：角色身体上的染色、烙印、眼妆等依赖 mask 的层不在此 Lib 内，由各特效自行按
    /// 无 actor 版本处理并在类注释写明差异。
    /// 火舌、烟团、余烬配方改编自 Sprite Fusion 的开源火（https://www.spritefusion.com/pixel-art-vfx/fire），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 描边着色图标改编自 Sprite Fusion 的开源治愈（https://www.spritefusion.com/pixel-art-vfx/heal），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// </summary>
    public static class PxStatusLib
    {
        // ---- 确定性随机：与上游 rng(seed, i) 的 mulberry32 一致，按 (seed, 序号, 盐值) 起种 ----

        /// <summary>按整数组起种的确定性随机流（mulberry32），供 cycle 每个粒子使用。</summary>
        public sealed class StatusRng
        {
            private uint _s;

            public StatusRng(params int[] seed)
            {
                _s = PxMath.Hash(seed);
                if (_s == 0u) _s = 1u;
            }

            public float Next()
            {
                unchecked
                {
                    _s = _s + 0x6d2b79f5u;
                    uint t = _s;
                    t = (uint)((int)(t ^ (t >> 15)) * (int)(t | 1u));
                    t ^= t + (uint)((int)(t ^ (t >> 7)) * (int)(t | 61u));
                    return (t ^ (t >> 14)) / 4294967296f;
                }
            }

            public float Range(float a, float b) { return a + (b - a) * Next(); }
            public int Int(int a, int b) { return (int)Math.Floor(Range(a, b + 1f)); }
            public bool Chance(float p) { return Next() < p; }
            public float Sign() { return Next() < 0.5f ? -1f : 1f; }
        }

        // ---- cycle：每 period 秒一轮的闭环粒子，位置是年龄的闭式函数，循环不接缝 ----

        /// <summary>
        /// 上游 particles.js 的 cycle：count 个粒子在 period 内各自出生，寿命 lifeMin~lifeMax 秒；
        /// 每个存活副本回调 fn(age, life, rng, i)，rng 对同一粒子每轮重复同一组数。
        /// </summary>
        public static void Cycle(float t, float period, int count, int seed, float lifeMin, float lifeMax,
            Action<float, float, StatusRng, int> fn)
        {
            for (int i = 0; i < count; i++)
            {
                var bornRng = new StatusRng(seed, i, 911);
                float born = bornRng.Next() * period;
                float L = lifeMin + (lifeMax - lifeMin) * bornRng.Next();
                float age = PxMath.Wrap(t - born, period);
                var fnRng = new StatusRng(seed, i);
                for (; age < L; age += period) fn(age, L, fnRng, i);
            }
        }

        /// <summary>上游 travel：初速 v、加速度 g、线性阻力 d 下，经过年龄 a 的位移。</summary>
        public static float Travel(float v, float g, float d, float a)
        {
            if (d > 0f) return (g / d) * a + ((v - g / d) * (1f - (float)Math.Exp(-d * a))) / d;
            return v * a + 0.5f * g * a * a;
        }

        // ---- 噪声：周期闭环，循环不接缝 ----

        /// <summary>上游 wnoise：晶格每 P 格环绕的一维值噪声，[-1,1]。</summary>
        public static float Wnoise(float x, int P, int seed)
        {
            float fl = (float)Math.Floor(x);
            int i = (int)fl;
            float f = x - fl, u = f * f * (3f - 2f * f);
            float a = PxMath.Rand(PxMath.WrapInt(i, P), seed);
            float b = PxMath.Rand(PxMath.WrapInt(i + 1, P), seed);
            return (a + (b - a) * u) * 2f - 1f;
        }

        /// <summary>上游 tnoise：时长 D 秒重复、约 f 次/秒抖动的时间噪声；off 为沿噪声的滑移量。</summary>
        public static float Tnoise(float t, float D, float f, int seed = 0, float off = 0f)
        {
            int P = Math.Max(2, (int)Math.Round(f * D));
            return Wnoise((t / D) * P + off, P, seed);
        }

        private static float TileNoise(float x, float y, int px, int py, int seed)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            float fx = x - ix, fy = y - iy;
            float ux = fx * fx * (3f - 2f * fx), uy = fy * fy * (3f - 2f * fy);
            int x0 = px != 0 ? PxMath.WrapInt(ix, px) : ix, x1 = px != 0 ? PxMath.WrapInt(ix + 1, px) : ix + 1;
            int y0 = py != 0 ? PxMath.WrapInt(iy, py) : iy, y1 = py != 0 ? PxMath.WrapInt(iy + 1, py) : iy + 1;
            float a = PxMath.Rand(x0, y0, seed), b = PxMath.Rand(x1, y0, seed);
            float c = PxMath.Rand(x0, y1, seed), d = PxMath.Rand(x1, y1, seed);
            return PxMath.Lerp(PxMath.Lerp(a, b, ux), PxMath.Lerp(c, d, ux), uy) * 2f - 1f;
        }

        /// <summary>上游 tileFbm：每倍频程都保持晶格环绕的分形值噪声，滚动相位也不接缝。</summary>
        public static float TileFbm(float x, float y, int px, int py, int seed, int octaves = 3)
        {
            float s = 0f, a = 0.5f, n = 0f, k = 1f;
            for (int o = 0; o < octaves; o++)
            {
                s += TileNoise(x * k, y * k, (int)(px * k), (int)(py * k), seed + o * 101) * a;
                n += a;
                a *= 0.5f;
                k *= 2f;
            }
            return s / n;
        }

        // ---- 火、烟、余烬（只按年龄 u∈[0,1] 绘制，循环无缝） ----

        /// <summary>火舌嵌套层：[半宽, 半高, 色阶步(0 最亮)]：深边、橙、黄、白心。</summary>
        private static readonly float[][] Layers =
        {
            new[] { 1f, 1f, 6f }, new[] { 0.76f, 0.86f, 4f },
            new[] { 0.54f, 0.68f, 2f }, new[] { 0.3f, 0.42f, 0f }
        };

        /// <summary>
        /// 上游 tongue：立在 (x,y) 的火舌，高 h、根半宽 w，尖端侧扫 sx；F 为亮→暗 9 级色阶。
        /// 各行用每 D 秒闭环的噪声抖动（seed n）。
        /// </summary>
        public static void Tongue(PxPainter p, float x, float y, float h, float w, float sx, uint[] F,
            float t, float D, int n)
        {
            if (h < 1f) return;
            for (int li = 0; li < Layers.Length; li++)
            {
                float lw = Layers[li][0], lh = Layers[li][1], ri = Layers[li][2];
                if (ri == 0f && h < 4f) continue;
                float H = h * lh;
                uint col = F[(int)ri];
                for (float r = 0; r <= H; r++)
                {
                    float u = r / Math.Max(1f, H);
                    float half = w * lw * (float)Math.Pow(1f - u, 0.85f) * Math.Min(1f, (r + 1.5f) / 3.5f)
                        + Tnoise(t, D, 9f, n, r * 0.45f) * 0.5f;
                    if (half < 0.3f) continue;
                    float cx = x + sx * u * u * lh + Tnoise(t, D, 4f, n + 7, r * 0.2f) * u * 1.1f;
                    for (int px = (int)Math.Round(cx - half); px <= (int)Math.Round(cx + half); px++)
                        p.Px(px, (int)Math.Round(y - r), col);
                }
            }
        }

        /// <summary>上游 flame：年龄 u(0..1) 的一团火，半径 size，边升边凉，F 亮→暗。</summary>
        public static void Flame(PxPainter p, float x, float y, float size, float u, uint[] F, float heatSeed = 0f)
        {
            int n = F.Length;
            float k = 1f - u;
            float heat = Math.Min(0.999f, (float)Math.Pow(u, 0.62) + heatSeed * 0.1f);
            int idx = Math.Min(n - 2, (int)Math.Floor(heat * (n - 1)));
            float r = size * (0.55f + 0.45f * Math.Min(1f, u * 7f)) * (1f - u * 0.55f);
            uint c = F[idx];
            if (idx >= n - 2) { p.Disc(x, y, r, c, Math.Min(1f, k * 3f) * 0.85f); return; }
            p.Circle(x, y, r, F[Math.Min(n - 1, idx + 2)]);
            p.Circle(x - r * 0.16f, y - r * 0.22f, r * 0.78f, c);
            if (r > 1.6f) p.Circle(x, y - r * 0.9f, r * 0.42f, c);
            if (idx <= 3 && r > 1.8f) p.Circle(x - r * 0.28f, y - r * 0.34f, r * 0.36f, F[Math.Max(0, idx - 1)]);
            if (idx < 6f) p.Glow(x, y, r * 2.4f + 2f, c, 0.18f * k);
        }

        private static uint RampAt(uint[] r, float t)
        {
            int i = (int)Math.Floor(t * r.Length);
            return r[PxMath.ClampInt(i, 0, r.Length - 1)];
        }

        /// <summary>
        /// 上游 smoke：年龄 u(0..1) 的一团烟，三枚软盘（主体、压得偏低的芯、年轻时的亮顶），
        /// 膨起又变薄；col 为染色（0 表示走烟灰色阶），warm 从底部照亮。
        /// </summary>
        public static void Smoke(PxPainter p, float x, float y, float size, float u, uint col, float k = 1f, uint warm = 0u)
        {
            var ramp = PxParticles.SmokeRamp;
            float r = size * (0.65f + Math.Min(1f, u * 2.5f) * 0.45f + u * 0.4f);
            float a = Math.Min(1f, u * 12f) * Math.Min(1f, (1f - u) * 2.4f) * 0.58f * k;
            if (a <= 0.01f) return;
            uint c = col != 0u ? PxColor.Mix(col, RampAt(ramp, u), u) : RampAt(ramp, u * 1.05f);
            p.Disc(x, y, r, c, a * 0.45f);
            p.Disc(x + r * 0.05f, y + r * 0.06f, r * 0.74f, c, a * 0.62f);
            if (warm != 0u && u < 0.6f) p.Disc(x + r * 0.1f, y + r * 0.3f, r * 0.56f, PxColor.Mix(c, warm, 0.5f), a * 0.7f * (1f - u / 0.6f));
            if (u < 0.5f) p.Disc(x - r * 0.22f, y - r * 0.3f, r * 0.5f, PxColor.Mix(c, PxColor.White, 0.12f), a * 0.4f * (1f - u * 2f));
        }

        /// <summary>上游 ember：年龄 u 的余烬，炽热闪烁，凉到暗红后熄灭；E=[亮, 温, 暗]。</summary>
        public static void Ember(PxPainter p, float x, float y, float u, uint[] E, float ph, float k = 1f)
        {
            float left = 1f - u;
            if (left < 0.22f && Math.Sin(ph * 40f) < 0f) return;
            uint c = left > 0.5f ? (Math.Sin(ph * 22f) > -0.2f ? E[0] : E[1]) : left > 0.22f ? E[1] : E[2];
            p.Px(x, y, c);
            p.Glow(x, y, 3f, c, 0.32f * left * k);
        }

        /// <summary>上游 haze：以 (x,y) 为心、rx×ry 的半透明雾层，向边缘收到无。</summary>
        public static void Haze(PxPainter p, float x, float y, float rx, float ry, uint col, float a)
        {
            if (a <= 0.01f || rx < 0.5f || ry < 0.5f) return;
            p.Each(x - rx, y - ry, x + rx, y + ry, (dx, dy, sx, sy) =>
            {
                float ex = (dx + 0.5f - x) / rx, ey = (dy + 0.5f - y) / ry;
                float d = ex * ex + ey * ey;
                if (d < 1f) p.BlendPx(sx, sy, col, a * (1f - d));
            });
        }

        // ---- 位图 / 图标 / 单位形状 ----

        /// <summary>
        /// 上游 bitmap：字符串位图（"." 为空），按整 k 放大、以 (0,0) 居中，flip 时水平镜像；
        /// 返回 inside(dx,dy)，取到位图字符（空串表示无）。
        /// </summary>
        public static Func<float, float, string> Bitmap(string[] rows, int k = 1, bool flip = false)
        {
            int h = rows.Length, w = rows[0].Length;
            int ox = (w * k) / 2, oy = (h * k) / 2;
            return (dx, dy) =>
            {
                int bx = (int)Math.Floor((dx + ox) / k);
                int by = (int)Math.Floor((dy + oy) / k);
                if (bx < 0 || by < 0 || bx >= w || by >= h) return "";
                if (flip) bx = w - 1 - bx;
                char ch = rows[by][bx];
                return ch == '.' ? "" : ch.ToString();
            };
        }

        /// <summary>单位空间形状回调：(u, v) 是否在形状内。</summary>
        public delegate bool ShapeFn(float u, float v);

        /// <summary>上游 shaped：把单位空间形状 f 按 s 像素、ang 弧度旋转，返回 inside(dx,dy)。</summary>
        public static Func<float, float, string> Shaped(ShapeFn f, float s, float ang = 0f)
        {
            float c = (float)Math.Cos(ang), n = (float)Math.Sin(ang);
            return (dx, dy) =>
            {
                float x = dx + 0.5f, y = dy + 0.5f;
                return f((x * c + y * n) / s, (-x * n + y * c) / s) ? "#" : "";
            };
        }

        /// <summary>上游 heartShape：心形（两瓣一尖，约 2×2，居中）。</summary>
        public static bool HeartShape(float u, float v)
        {
            return (u + 0.5f) * (u + 0.5f) + (v + 0.32f) * (v + 0.32f) <= 0.55f * 0.55f
                || (u - 0.5f) * (u - 0.5f) + (v + 0.32f) * (v + 0.32f) <= 0.55f * 0.55f
                || (v >= -0.32f && v <= 1f && Math.Abs(u) <= 1.04f * (float)Math.Pow(1f - (v + 0.32f) / 1.32f, 0.75f));
        }

        /// <summary>上游 starShape：五角星（外半径 1、内凹 r0）。</summary>
        public static bool StarShape(float r0, float u, float v)
        {
            float a = (float)Math.Atan2(v, u) + (float)Math.PI / 2f;
            float d = (float)Math.Sqrt(u * u + v * v);
            float seg = PxMath.TAU / 5f;
            float k = 1f - Math.Abs((((a % seg) + seg) % seg) - seg / 2f) / (seg / 2f);
            return d <= 1f - (1f - r0) * (float)Math.Pow(k, 0.8f);
        }

        /// <summary>上游 polyline：沿一串点连线，颜色随沿线进度 u 变化。</summary>
        public static void Polyline(PxPainter p, float[][] pts, Func<float, uint> cFn, float a = 1f)
        {
            if (pts == null || pts.Length < 2) return;
            int n = pts.Length - 1;
            for (int i = 0; i < n; i++)
            {
                float u0 = i / (float)n, u1 = (i + 1f) / (float)n;
                p.Line(pts[i][0], pts[i][1], pts[i + 1][0], pts[i + 1][1],
                    v => cFn(u0 + (u1 - u0) * v), a);
            }
        }

        /// <summary>
        /// 上游 icon：在 (x,y) 画一枚带描边的小图标。ext 为中心到外缘的格数；inside(dx,dy) 取形状字符；
        /// R=[描边, 暗部, 主体, 亮部]——上/左边取亮、下/右边取暗；paint 可把特定字符重着色（如 e→眼色）。
        /// </summary>
        public static void Icon(PxPainter p, float x, float y, int ext, Func<float, float, string> inside,
            uint[] R, float a = 1f, Dictionary<string, uint> paint = null)
        {
            int X = (int)Math.Round(x), Y = (int)Math.Round(y);
            bool At(float dx, float dy) => inside(dx, dy) != "";
            for (int dy = -ext - 1; dy <= ext + 1; dy++)
                for (int dx = -ext - 1; dx <= ext + 1; dx++)
                {
                    string ch = inside(dx, dy);
                    uint c;
                    if (ch != "")
                    {
                        if (paint != null && paint.ContainsKey(ch)) c = paint[ch];
                        else
                        {
                            bool top = !At(dx, dy - 1), left = !At(dx - 1, dy);
                            bool bottom = !At(dx, dy + 1), right = !At(dx + 1, dy);
                            c = top || left ? R[3] : bottom || right ? R[1] : R[2];
                        }
                    }
                    else if (R[0] != 0u && (At(dx - 1, dy) || At(dx + 1, dy) || At(dx, dy - 1) || At(dx, dy + 1)))
                        c = R[0];
                    else continue;
                    p.Dot(X + dx, Y + dy, c, a);
                }
        }
    }
}
