using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 35 条技巧重做共用自绘原语：蛇蟒身（描边 + 身 + 腹暗 + 脊亮 + 节环）、鳞片、环火舌、贴地实心环带、锯齿地裂。
    /// 全部纯 PxPainter、确定性哈希，无 UnityEngine 依赖；各条技巧的意象主体仍在自己 PxTech*.cs 里单独设计。
    /// </summary>
    internal static class PxTechFamKit
    {
        /// <summary>参数化路径：s∈[0,1] → 局部坐标 (x, y)。</summary>
        public delegate void PathFn(float s, out float x, out float y);

        /// <summary>五阶暖色：Edge 最暗描边 → Dark 腹暗 → Mid 身 → Hot 脊亮 → Hi 高光。</summary>
        public struct Ramp
        {
            public uint Edge, Dark, Mid, Hot, Hi;

            public Ramp(uint edge, uint dark, uint mid, uint hot, uint hi)
            {
                Edge = edge; Dark = dark; Mid = mid; Hot = hot; Hi = hi;
            }
        }

        private static float Lerp(float a, float b, float k) { return a + (b - a) * k; }

        /// <summary>临时切到旋转局部坐标系（原点 (x,y)，+x 为 ang 方向）画完再恢复画笔原定位。</summary>
        public static void Frame(PxPainter p, float x, float y, float ang, Action draw)
        {
            float tx = p.Tx, ty = p.Ty, fx = p.Fx, cs = p.Cs, sn = p.Sn;
            // (x, y) 是当前局部坐标：先经画笔现有定位换算成屏幕坐标，再切到新原点/角度
            p.Place(p.ToX(x, y), p.ToY(x, y), false, ang);
            draw();
            p.Tx = tx; p.Ty = ty; p.Fx = fx; p.Cs = cs; p.Sn = sn;
        }

        /// <summary>
        /// 沿路径画一条有体量的蛇/蟒身：先铺暗描边、再落身色、下侧压腹暗、上侧提脊亮 + 脊高光点。
        /// r0 为 s0 端半径、r1 为 s1 端半径（头端给大值）；bands&gt;0 时每隔 bands 个采样落一道暗节环。
        /// </summary>
        public static void Serpent(PxPainter p, PathFn path, float s0, float s1, float r0, float r1,
            Ramp c, float a, float wave = 0f, float waveFreq = 9f, float wavePhase = 0f, int bands = 0)
        {
            // a 只作可见性闸门：所有落色必须 alpha=1 实心（alpha<1 会走 4×4 Bayer 抖动网点）
            if (a <= 0.06f || s1 - s0 < 0.005f) return;
            int n = Math.Max(10, (int)((s1 - s0) * 120f) + 10);
            var xs = new float[n + 1];
            var ys = new float[n + 1];
            var rs = new float[n + 1];
            for (int i = 0; i <= n; i++)
            {
                float s = s0 + (s1 - s0) * i / (float)n;
                float x, y;
                path(s, out x, out y);
                if (wave != 0f)
                {
                    float u = i / (float)n;
                    y += (float)Math.Sin(wavePhase + u * waveFreq) * wave * (0.25f + 0.75f * u);
                }
                xs[i] = x; ys[i] = y;
                float uu = (s - s0) / (s1 - s0);
                rs[i] = r0 + (r1 - r0) * uu;
            }
            for (int i = 0; i <= n; i++) p.Circle(xs[i], ys[i], rs[i] + 1.2f, c.Edge, 1f);
            for (int i = 0; i <= n; i++) p.Circle(xs[i], ys[i], rs[i], c.Mid, 1f);
            for (int i = 0; i <= n; i++)
                if (rs[i] > 1.8f) p.Circle(xs[i], ys[i] + rs[i] * 0.46f, rs[i] * 0.56f, c.Dark, 1f);
            for (int i = 0; i <= n; i++)
                if (rs[i] > 1.6f) p.Circle(xs[i] - rs[i] * 0.10f, ys[i] - rs[i] * 0.40f, rs[i] * 0.36f, c.Hot, 1f);
            for (int i = 0; i <= n; i++)
            {
                if (rs[i] < 1.8f) continue;
                if ((i & 1) == 0)
                    p.Dot(xs[i] - rs[i] * 0.18f, ys[i] - rs[i] * 0.52f, c.Hi, 1f);
                if (bands > 0 && i > 0 && i < n && i % bands == 0)
                {
                    float rr = rs[i];
                    p.Line(xs[i] - rr * 0.78f, ys[i] + rr * 0.10f, xs[i] + rr * 0.10f, ys[i] + rr * 0.78f, c.Dark, 1f);
                }
            }
        }

        /// <summary>
        /// 实心火舌（不抖动）：与 PxArtBrush.Flame 同形，但三层全 alpha=1 的整阶跳变落色——外焰 → 中亮 → 白芯，
        /// 像素边界干净，不出现棋盘网点。k 为高度/粗细缩放（收束时缩矮而非淡出）。
        /// </summary>
        public static void SolidFlame(PxPainter p, float x, float y, float h, float w, float lean, float wave,
            float t, int seed, uint cOut, uint cMid, uint cCore, float k)
        {
            float hh = h * k;
            if (hh < 1.5f || w < 0.8f || k <= 0.02f) return;
            int rows = Math.Max(2, (int)hh);
            float ph = PxStick.H(seed, 3) * 6.283f;
            float wk = w * Math.Min(1f, 0.45f + 0.55f * k);
            for (int pass = 0; pass < 3; pass++)
            {
                float scale = pass == 0 ? 1f : pass == 1 ? 0.62f : 0.30f;
                uint col = pass == 0 ? cOut : pass == 1 ? cMid : cCore;
                for (int i = 0; i < rows; i++)
                {
                    float u = i / (float)(rows - 1);
                    if (pass == 1 && u > 0.86f) continue;
                    if (pass == 2 && u > 0.62f) continue;
                    float prof = (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(PxMath.Clamp(u), 0.58f)), 0.85f);
                    float hw = wk * 0.5f * scale * prof;
                    if (hw < 0.35f) continue;
                    float yy = y - hh * u;
                    float cx = x + lean * u + wave * u * u * (float)Math.Sin(t * 7.5f + ph + u * 3.4f);
                    p.Line(cx - hw, yy, cx + hw, yy, col, 1f);
                }
            }
        }

        /// <summary>
        /// 一片龙鳞/鳞甲片：盾形（上平下尖），暗描边 + 中间身色 + 上缘亮边 + 右下暗角。ang 为整体旋转（0 尖端朝下）。
        /// </summary>
        public static void Scale(PxPainter p, float x, float y, float s, float ang, Ramp c, float a)
        {
            if (s < 1.1f || a <= 0.06f) return;
            float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
            p.Poly(Shape(x, y, s, cs, sn,
                new[] { -0.62f, 0.62f, 0.98f, 0.52f, 0f, -0.52f },
                new[] { -0.60f, -0.60f, 0.02f, 0.62f, 0.95f, 0.62f }), c.Edge, 1f);
            p.Poly(Shape(x, y, s, cs, sn,
                new[] { -0.46f, 0.46f, 0.76f, 0.38f, 0f, -0.38f },
                new[] { -0.46f, -0.46f, 0.02f, 0.50f, 0.72f, 0.50f }), c.Mid, 1f);
            // 上缘亮鳞边
            p.Poly(Shape(x, y, s, cs, sn,
                new[] { -0.40f, 0.38f, 0.30f, 0f, -0.30f },
                new[] { -0.42f, -0.42f, -0.22f, -0.30f, -0.22f }), c.Hot, 1f);
            // 顶尖一点高光
            if (s > 3f) p.Dot(x - s * 0.10f * cs + s * 0.30f * sn, y - s * 0.10f * sn - s * 0.30f * cs, c.Hi, 1f);
            // 右下暗角
            p.Poly(Shape(x, y, s, cs, sn,
                new[] { 0.30f, 0.62f, 0.34f, 0.05f },
                new[] { 0.16f, 0.20f, 0.46f, 0.56f }), c.Dark, 1f);
        }

        private static float[][] Shape(float x, float y, float s, float cs, float sn, float[] px, float[] py)
        {
            var pts = new float[px.Length][];
            for (int i = 0; i < px.Length; i++)
            {
                float lx = px[i] * s, ly = py[i] * s;
                pts[i] = new[] { x + lx * cs - ly * sn, y + lx * sn + ly * cs };
            }
            return pts;
        }

        /// <summary>
        /// 沿地面椭圆环铺一圈小火舌：每根火舌根部落在椭圆上、尖端向外倾（leanOut&gt;0 向外、&lt;0 向内）。
        /// arc0/arc1 限定环段（默认整圈）；h 基准高、w 根宽；a0 为缺口角（让环有迎面的"口子"感）。
        /// </summary>
        public static void FlameRing(PxPainter p, float cx, float cy, float rx, float ry, int n, float h, float w,
            float leanOut, float t, int seed, uint cOut, uint cMid, uint cCore, float a,
            float arc0 = 0f, float arc1 = PxMath.TAU, float a0 = 0f)
        {
            if (a <= 0.06f || n <= 0) return;
            float span = arc1 - arc0;
            for (int i = 0; i < n; i++)
            {
                float ang = a0 + arc0 + span * (i + 0.5f) / n;
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                float ex = cx + cs * rx, ey = cy + sn * ry;
                float hh = h * (0.72f + 0.42f * PxStick.H(seed, i, 3));
                if (hh < 1.8f) continue;
                float ww = w * (0.78f + 0.34f * PxStick.H(seed, i, 5));
                float lean = cs * leanOut * (0.7f + 0.5f * PxStick.H(seed, i, 7));
                float wave = 1.5f + 0.10f * hh;
                SolidFlame(p, ex, ey - 1f, hh, ww, lean, wave, t + PxStick.H(seed, i, 9) * 0.4f, seed + i * 7,
                    cOut, cMid, cCore, 1f);
            }
        }

        /// <summary>贴地实心椭圆环带（冲击环/阵环）：inner 为内径比例（0.6~0.85），由外到内按 外暗→中亮→内热 上色。</summary>
        public static void GroundBand(PxPainter p, float cx, float cy, float rx, float ry, float inner,
            uint cOut, uint cMid, uint cHot, float a)
        {
            if (rx < 1.5f || ry < 0.8f || a <= 0.06f) return;
            p.Ellipse(cx, cy, rx, ry, (d, ang) =>
            {
                if (d < inner) return 0u;
                float q = (d - inner) / Math.Max(1e-3f, 1f - inner);
                if (q < 0.30f) return cHot;
                if (q < 0.68f) return cMid;
                return cOut;
            }, 1f);
        }

        /// <summary>同 <see cref="GroundBand"/>，但只铺角度 [ang0, ang1] 的一段弧（环火逐段点亮用）。</summary>
        public static void GroundBandArc(PxPainter p, float cx, float cy, float rx, float ry, float inner,
            uint cOut, uint cMid, uint cHot, float a, float ang0, float ang1)
        {
            if (rx < 1.5f || ry < 0.8f || a <= 0.06f || ang1 <= ang0) return;
            float span = ang1 - ang0;
            p.Ellipse(cx, cy, rx, ry, (d, ang) =>
            {
                if (d < inner) return 0u;
                float rel = ang - ang0;
                while (rel < 0f) rel += PxMath.TAU;
                while (rel >= PxMath.TAU) rel -= PxMath.TAU;
                if (rel > span) return 0u;
                float q = (d - inner) / Math.Max(1e-3f, 1f - inner);
                if (q < 0.30f) return cHot;
                if (q < 0.68f) return cMid;
                return cOut;
            }, 1f);
        }

        /// <summary>锯齿地裂：自 (x0,y0) 朝 ang 方向裂出 len 长，暗沟 + 熔红芯；grow 控制长度进度。</summary>
        public static void Crack(PxPainter p, float x0, float y0, float ang, float len, int seed,
            uint cDark, uint cHot, uint cCore, float a, float grow = 1f)
        {
            if (a <= 0.06f || grow <= 0.02f) return;
            float px = x0, py = y0;
            int steps = 8;
            float total = len * grow;
            for (int i = 1; i <= steps; i++)
            {
                float u = i / (float)steps;
                float wob = (PxStick.H(seed, i, 3) - 0.5f) * 0.55f;
                float dir = ang + wob;
                float nx = px + (float)Math.Cos(dir) * total / steps;
                float ny = py + (float)Math.Sin(dir) * total / steps * 0.55f;
                PxStick.Seg(p, px, py, nx, ny, i <= 3 ? 2 : 1, cDark, 1f);
                p.Line(px, py, nx, ny, cHot, 1f);
                if (i >= steps - 1) p.Dot(nx, ny, cCore, 1f);
                px = nx; py = ny;
            }
            p.Dot(x0, y0, cCore, 1f);
        }
    }
}