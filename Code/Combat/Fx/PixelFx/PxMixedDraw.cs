using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 手写旗舰（龙口/凤翼/天柱等）共用的程序化画笔（0 字节资产）：火柴人实机特效口径 ——
    /// 硬边块面（实心椭圆/三角，不做柔和渐变）、粗轮廓暗边、白热核、放射状锐利星爆、硬边冲击环、块状薄烟。
    /// 一律用屏幕绝对坐标经 <see cref="PxPainter.BlendPx"/> 写入（alpha 夹在 [0,1]，防止通道串色出蓝）。
    /// </summary>
    internal static class PxMixedDraw
    {
        public static float Fr(float v) { return v - (float)Math.Floor(v); }

        public static float Hash(float k, float s)
        {
            return Fr((float)Math.Sin(k * 12.9898f + s * 37.719f) * 43758.5453f);
        }

        private static float Clamp01(float v) { return v < 0f ? 0f : (v > 1f ? 1f : v); }

        /// <summary>硬边实心椭圆（逐行扫，alpha 混合）。</summary>
        public static void Ell(PxPainter p, float cx, float cy, float rx, float ry, uint c, float a)
        {
            if (rx <= 0.4f || ry <= 0.4f || a <= 0.004f) return;
            if (a > 1f) a = 1f;
            int y0 = (int)Math.Floor(cy - ry), y1 = (int)Math.Ceiling(cy + ry);
            float iry = 1f / (ry * ry);
            for (int y = y0; y <= y1; y++)
            {
                float dy = y + 0.5f - cy;
                float dy2 = dy * dy * iry;
                if (dy2 >= 1f) continue;
                float half = rx * (float)Math.Sqrt(1f - dy2);
                int xa = (int)Math.Ceiling(cx - half - 0.5f), xb = (int)Math.Floor(cx + half - 0.5f);
                if (xb >= xa) p.BlendSpan(xa, xb, y, c, a);
            }
        }

        /// <summary>硬边椭圆环（冲击环）：外椭圆 (rx,ry) 内扣一圈厚 th 的同形环带。</summary>
        public static void RingEll(PxPainter p, float cx, float cy, float rx, float ry, float th, uint c, float a)
        {
            if (th <= 0.5f || rx <= th + 1f) return;
            if (a <= 0.004f) return;
            if (a > 1f) a = 1f;
            float sc = ry / rx;
            float ix = rx - th, iy = ry - th * sc;
            if (ix <= 1f || iy <= 1f) return;
            int y0 = (int)Math.Floor(cy - ry), y1 = (int)Math.Ceiling(cy + ry);
            float ory = 1f / (ry * ry);
            float iry = 1f / (iy * iy);
            // 逐行只扫外椭圆跨度、扣掉内椭圆整段空白（两翼填充）
            for (int y = y0; y <= y1; y++)
            {
                float dy = y + 0.5f - cy;
                float dy2 = dy * dy;
                float dOut = dy2 * ory;
                if (dOut >= 1f) continue;
                float ho = rx * (float)Math.Sqrt(1f - dOut);
                float dIn = dy2 * iry;
                float hi = dIn < 1f ? ix * (float)Math.Sqrt(1f - dIn) : 0f;
                int oL = (int)Math.Ceiling(cx - ho - 0.5f), oR = (int)Math.Floor(cx + ho - 0.5f);
                if (hi > 0f)
                {
                    // 环带两翼：[oL, 内左] 与 [内右, oR]（逐行 sqrt 得跨度，内椭圆整段空白不扫）
                    int inL = (int)Math.Ceiling(cx - hi - 0.5f), inR = (int)Math.Floor(cx + hi - 0.5f);
                    int le = Math.Min(oR, inL - 1), rs = Math.Max(oL, inR + 1);
                    if (le >= oL) p.BlendSpan(oL, le, y, c, a);
                    if (oR >= rs) p.BlendSpan(rs, oR, y, c, a);
                }
                else if (oR >= oL)
                {
                    p.BlendSpan(oL, oR, y, c, a);
                }
            }
        }

        /// <summary>硬边实心三角形（扫描线交点法：每行求三条边与水平线交点取 [lo,hi] 一段；细长斜刺不再扫整块 bbox）。</summary>
        public static void Tri(PxPainter p, float x1, float y1, float x2, float y2, float x3, float y3, uint c, float a)
        {
            if (a <= 0.004f) return;
            if (a > 1f) a = 1f;
            float minY = Math.Min(y1, Math.Min(y2, y3)), maxY = Math.Max(y1, Math.Max(y2, y3));
            int iy0 = (int)Math.Floor(minY), iy1 = (int)Math.Ceiling(maxY);
            bool e12 = y1 != y2, e23 = y2 != y3, e31 = y3 != y1;
            float m12 = Math.Min(y1, y2), x12 = Math.Max(y1, y2), m23 = Math.Min(y2, y3), x23 = Math.Max(y2, y3), m31 = Math.Min(y3, y1), x31 = Math.Max(y3, y1);
            float i12 = e12 ? 1f / (y2 - y1) : 0f, i23 = e23 ? 1f / (y3 - y2) : 0f, i31 = e31 ? 1f / (y1 - y3) : 0f;
            for (int y = iy0; y <= iy1; y++)
            {
                float py = y + 0.5f;
                float lo = float.MaxValue, hi = float.MinValue;
                bool any = false;
                if (e12 && py >= m12 && py < x12)
                {
                    float t = x1 + (py - y1) * (x2 - x1) * i12;
                    if (t < lo) lo = t;
                    if (t > hi) hi = t;
                    any = true;
                }
                if (e23 && py >= m23 && py < x23)
                {
                    float t = x2 + (py - y2) * (x3 - x2) * i23;
                    if (t < lo) lo = t;
                    if (t > hi) hi = t;
                    any = true;
                }
                if (e31 && py >= m31 && py < x31)
                {
                    float t = x3 + (py - y3) * (x1 - x3) * i31;
                    if (t < lo) lo = t;
                    if (t > hi) hi = t;
                    any = true;
                }
                if (!any) continue;
                int xa = (int)Math.Ceiling(lo - 0.5f - 1e-4f), xb = (int)Math.Floor(hi - 0.5f + 1e-4f);
                if (xb >= xa) p.BlendSpan(xa, xb, y, c, a);
            }
        }

        /// <summary>白热核：外晕(4阶) → 内焰(6阶) → 白热芯(最亮阶) 三层硬边同心椭圆。</summary>
        public static void Core(PxPainter p, float cx, float cy, float r, uint[] pal, float a)
        {
            int n = pal.Length;
            Ell(p, cx, cy, r, r, pal[Math.Min(4, n - 1)], a * 0.85f);
            Ell(p, cx, cy, r * 0.62f, r * 0.62f, pal[Math.Min(6, n - 1)], a);
            Ell(p, cx, cy, r * 0.34f, r * 0.34f, pal[n - 1], a);
        }

        /// <summary>
        /// 放射状锐利星爆（火柴人实机风）：n 根长短交错尖刺（先铺一圈暗阶粗轮廓再压亮阶）+ 内层短亮刺 + 白热核。
        /// R 为外刺基准半径；seed 决定每根刺的长度抖动。
        /// </summary>
        public static void Star(PxPainter p, float cx, float cy, float R, int n, float rot, float seed, uint[] pal, float a)
        {
            int pn = pal.Length;
            uint cOut = pal[0];
            uint cMid = pal[Math.Min(4, pn - 1)];
            uint cHot = pal[Math.Min(7, pn - 1)];
            float hw = R * 0.072f;
            // 1) 粗轮廓（暗阶，稍长稍粗）
            for (int k = 0; k < n; k++)
            {
                float ang = rot + (float)(2.0 * Math.PI * k / n);
                float len = R * (0.50f + 0.52f * Hash(k * 1.7f + 0.3f, seed));
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                float bx = cx + cs * R * 0.08f, by = cy + sn * R * 0.08f;
                Tri(p, bx + cs * (len + 4f), by + sn * (len + 4f),
                    bx - sn * (hw * 1.25f + 1.5f), by + cs * (hw * 1.25f + 1.5f),
                    bx + sn * (hw * 1.25f + 1.5f), by - cs * (hw * 1.25f + 1.5f), cOut, a);
            }
            // 2) 亮阶主刺
            for (int k = 0; k < n; k++)
            {
                float ang = rot + (float)(2.0 * Math.PI * k / n);
                float len = R * (0.50f + 0.52f * Hash(k * 1.7f + 0.3f, seed));
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                float bx = cx + cs * R * 0.08f, by = cy + sn * R * 0.08f;
                Tri(p, bx + cs * len, by + sn * len,
                    bx - sn * hw, by + cs * hw,
                    bx + sn * hw, by - cs * hw, cMid, a);
            }
            // 3) 内层错位短亮刺
            for (int k = 0; k < n; k++)
            {
                float ang = rot + (float)(2.0 * Math.PI * (k + 0.5f) / n);
                float len = R * (0.26f + 0.26f * Hash(k * 2.3f + 9.1f, seed));
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                float bx = cx + cs * R * 0.06f, by = cy + sn * R * 0.06f;
                float hw2 = hw * 0.50f;
                Tri(p, bx + cs * len, by + sn * len,
                    bx - sn * hw2, by + cs * hw2,
                    bx + sn * hw2, by - cs * hw2, cHot, a);
            }
            // 4) 白热核
            Ell(p, cx, cy, R * 0.26f, R * 0.26f, cHot, a);
            Ell(p, cx, cy, R * 0.14f, R * 0.14f, pal[pn - 1], a);
        }

        /// <summary>命中爆闪 Nova：星爆 + 两圈硬边冲击环（扁椭圆）+ 白热核。</summary>
        public static void Nova(PxPainter p, float cx, float cy, float R, int n, float rot, float seed, uint[] pal, float a)
        {
            int pn = pal.Length;
            // 先垫一圈大暗环当"冲击波底"
            RingEll(p, cx, cy, R * 1.06f, R * 0.64f, R * 0.085f, pal[Math.Min(3, pn - 1)], a * 0.95f);
            Star(p, cx, cy, R, n, rot, seed, pal, a);
            RingEll(p, cx, cy, R * 1.06f, R * 0.64f, R * 0.045f, pal[Math.Min(6, pn - 1)], a);
            RingEll(p, cx, cy, R * 0.70f, R * 0.43f, R * 0.050f, pal[Math.Min(7, pn - 1)], a * 0.95f);
            Ell(p, cx, cy, R * 0.12f, R * 0.12f, pal[pn - 1], a);
        }

        /// <summary>块状薄烟：2~3 团硬边椭圆叠成，暗阶半透明。</summary>
        public static void Smoke(PxPainter p, float cx, float cy, float r, float seed, uint[] pal, float a)
        {
            if (a <= 0.004f) return;
            int pn = pal.Length;
            Ell(p, cx, cy, r, r * 0.60f, pal[Math.Min(2, pn - 1)], a);
            Ell(p, cx + r * 0.42f * (Hash(1f, seed) - 0.15f), cy - r * 0.26f, r * 0.70f, r * 0.44f, pal[Math.Min(2, pn - 1)], a * 0.9f);
            Ell(p, cx - r * 0.38f, cy - r * 0.32f, r * 0.54f, r * 0.36f, pal[Math.Min(1, pn - 1)], a * 0.85f);
        }

        /// <summary>命中拍白热十字爆闪（火柴人风：全宽横矛 + 全高竖矛 + 白热爆心 + 外荡冲击环 + 4 根斜向短锐刺）。u∈[0,1) 收势，scale 调体量。</summary>
        public static void HitCross(PxPainter p, float cx, float cy, float u, float a, float scale, uint[] pal)
        {
            int pn = pal.Length;
            float fk = (1f - 0.35f * u) * scale;
            uint cSpike = pal[Math.Min(6, pn - 1)];
            uint cHot = pal[pn - 1];
            // 全宽横矛 + 全高竖矛（硬边光带，短促爆闪）
            Ell(p, cx, cy, 244f * scale, 16f * fk, cSpike, 0.95f * a);
            Ell(p, cx, cy, 16f * fk, 150f * scale, cSpike, 0.95f * a);
            // 外荡硬边冲击环
            RingEll(p, cx, cy, (150f + 40f * u) * scale, (88f + 24f * u) * scale, 18f * fk, cSpike, 0.92f * a);
            // 白热爆心
            Ell(p, cx, cy, 58f * fk, 42f * fk, cHot, 0.98f * a);
            // 4 根斜向短锐刺（放射冲击感）
            for (int sr = 0; sr < 4; sr++)
            {
                float sa = 0.7854f + sr * 1.5708f;
                float cs = (float)Math.Cos(sa), sn = (float)Math.Sin(sa);
                Ell(p, cx + cs * 108f * fk, cy + sn * 80f * fk, 46f * fk, 9f * fk, cSpike, 0.90f * a);
            }
        }

        /// <summary>
        /// 手写旗舰类共用的「余韵块面」（火柴人风硬边块面，0 字节资产）：地面余火焦床 + 三团块状薄烟。
        /// u∈[0,1] 余韵进度（焦床渐窄、烟团上收），a 整体强度（0..1）。
        /// </summary>
        public static void TailBed(PxPainter p, float cx, float cy, float gy, float u, float a, uint[] pal, uint[] palSmoke)
        {
            int pn = pal.Length;
            Ell(p, cx, gy - 4f, 156f - 30f * u, 32f - 6f * u, pal[Math.Min(2, pn - 1)], 0.62f * a);
            Ell(p, cx - 18f, gy - 3f, 90f - 16f * u, 18f - 3f * u, pal[Math.Min(4, pn - 1)], 0.58f * a);
            Ell(p, cx + 28f, gy - 5f, 50f - 8f * u, 10f - 2f * u, pal[Math.Min(6, pn - 1)], 0.52f * a);
            Smoke(p, cx - 70f, cy - 16f - 34f * u, 70f * (1f - 0.18f * u), 1.3f, palSmoke, (0.44f - 0.16f * u) * a);
            Smoke(p, cx + 68f, cy - 40f - 30f * u, 60f * (1f - 0.18f * u), 4.1f, palSmoke, (0.40f - 0.14f * u) * a);
            Smoke(p, cx + 2f, cy - 56f - 26f * u, 52f * (1f - 0.18f * u), 7.7f, palSmoke, (0.36f - 0.12f * u) * a);
        }

        /// <summary>短促的横向光带（速度/拖尾）：以 (cx,cy) 为中心、沿 ang 方向长 len、厚 halfW 的硬边胶囊带。</summary>
        public static void Streak(PxPainter p, float cx, float cy, float ang, float len, float halfW, uint c, float a)
        {
            float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
            float tx = cx + cs * len * 0.5f, ty = cy + sn * len * 0.5f;
            float bx = cx - cs * len * 0.5f, by = cy - sn * len * 0.5f;
            float nx = -sn * halfW, ny = cs * halfW;
            // 近似为四边形（两端略收尖）
            Tri(p, tx + cs * halfW * 0.9f, ty + sn * halfW * 0.9f, bx - nx, by - ny, bx + nx, by + ny, c, a);
            Tri(p, tx + cs * halfW * 0.9f, ty + sn * halfW * 0.9f, tx - nx * 0.9f, ty - ny * 0.9f, bx + nx, by + ny, c, a);
        }
    }
}