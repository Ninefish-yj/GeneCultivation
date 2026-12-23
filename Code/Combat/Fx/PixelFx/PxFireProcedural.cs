using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 新管线特效类（帧书主画面 + 辅层）共用的<b>纯程序化粗笔触像素火</b>绘制。
    ///
    /// 旧共享图元（火星粒 / 粗笔触焰舌 / 冲击环 / 地面焦痕 / 白热芯 / 薄烟 /
    /// 横向焰带 / 爆闪焰团 / 流星火核 / 旋转弧光 / 拖尾厚焰）已随旧图集清理下线；
    /// 本类按原调用语义（画布绝对坐标、锚点与缩放、8/多阶色板暗→亮）用 PxPainter 点/短划/色块
    /// 现场手绘，风格对齐 slash8：粗笔触焰带、干净火舌、火星、无写实光晕。
    /// </summary>
    internal static class PxProc
    {
        // ───────────── 基础工具（画布绝对像素坐标，直接写 PxFrame，不走画笔 Place 位移）─────────────

        private static uint Shade(uint[] pPal, float pK)
        {
            if (pPal == null || pPal.Length == 0) return 0u;
            int n = pPal.Length;
            int i = (int)(pK * (n - 1) + 0.5f);
            if (i < 0) i = 0;
            if (i >= n) i = n - 1;
            return pPal[i];
        }

        private static float Frac(float pV) { return pV - (float)Math.Floor(pV); }

        private static float H(float pU, int pSeed)
        {
            float v = (float)Math.Sin(pU * 127.1f + pSeed * 311.7f) * 43758.5453f;
            return v - (float)Math.Floor(v);
        }

        private static float Hash(float pX, float pY, int pSeed)
        {
            float v = (float)Math.Sin(pX * 12.9898f + pY * 78.233f + pSeed * 37.719f) * 43758.5453f;
            return v - (float)Math.Floor(v);
        }

        private static void Ell(PxPainter pP, float pCx, float pCy, float pRx, float pRy, uint pC, float pA)
        {
            if (pRx < 0.35f || pRy < 0.35f || pA <= 0.004f) return;
            int x0 = (int)Math.Floor(pCx - pRx), x1 = (int)Math.Ceiling(pCx + pRx);
            int y0 = (int)Math.Floor(pCy - pRy), y1 = (int)Math.Ceiling(pCy + pRy);
            for (int y = y0; y <= y1; y++)
            {
                float dy = (y + 0.5f - pCy) / pRy;
                for (int x = x0; x <= x1; x++)
                {
                    float dx = (x + 0.5f - pCx) / pRx;
                    if (dx * dx + dy * dy <= 1f) Wr(pP, x, y, pC, pA);
                }
            }
        }

        /// <summary>一段带粗细变化的粗笔触（像素圆点串联），用于火舌分叉/爆闪尖刺/弧光。</summary>
        private static void StrokeDot(PxPainter pP, float pX, float pY, float pR, uint pC, float pA)
        {
            if (pR <= 0.45f) { Wr(pP, (int)Math.Floor(pX), (int)Math.Floor(pY), pC, pA); return; }
            int x0 = (int)Math.Floor(pX - pR), x1 = (int)Math.Ceiling(pX + pR);
            int y0 = (int)Math.Floor(pY - pR), y1 = (int)Math.Ceiling(pY + pR);
            float r2 = pR * pR;
            for (int y = y0; y <= y1; y++)
            {
                float dy = y + 0.5f - pY;
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - pX;
                    if (dx * dx + dy * dy <= r2) Wr(pP, x, y, pC, pA);
                }
            }
        }


        /// <summary>写一个像素：alpha 先夹到 [0,1]（调用方叠算出的总不透明度可能略大于 1，直接混色会翻符号串色）。</summary>
        private static void Wr(PxPainter pP, int pX, int pY, uint pC, float pA)
        {
            if (pA > 1f) pA = 1f;
            if (pA <= 0.004f) return;
            pP.BlendPx(pX, pY, pC, pA);
        }

        // ───────────── 旧通用图元的程序化等价物（签名与原旧图元贴图调用一致）─────────────

        /// <summary>火星粒：中心亮点 + 沿 u 方向的短划拖尾。</summary>
        public static void EmberGrain(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0) return;
            float r = Math.Max(0.75f, 5.2f * Math.Min(pSx, pSy) / 0.30f);
            if (r > 9f) r = 9f;
            float ang = H(pU, 3) * 6.2831853f;
            float dx = (float)Math.Cos(ang), dy = (float)Math.Sin(ang) * 0.72f;
            uint hot = Shade(pPal, 0.95f), mid = Shade(pPal, 0.62f), dim = Shade(pPal, 0.36f);
            int steps = Math.Max(2, (int)(r * 1.35f));
            for (int i = steps; i >= 1; i--)
            {
                float t = i / (float)steps;
                int sx = (int)Math.Floor(pX + dx * r * t), sy = (int)Math.Floor(pY + dy * r * t);
                Wr(pP, sx, sy, t < 0.45f ? mid : dim, pA * (0.75f - 0.2f * t));
                if (r > 3f && i % 2 == 0) Wr(pP, sx, sy + 1, dim, pA * 0.45f);
            }
            StrokeDot(pP, pX, pY, Math.Max(0.85f, r * 0.42f), mid, pA * 0.9f);
            StrokeDot(pP, pX, pY, Math.Max(0.55f, r * 0.20f), hot, pA);
        }

        /// <summary>白热芯：同心椭圆渐亮 + 短促放射焰芒（紧收，不做大面积柔光）。</summary>
        public static void WhiteCore(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0) return;
            float rx = 86f * pSx, ry = 100f * pSy;
            if (rx < 0.6f || ry < 0.6f) return;
            Ell(pP, pX, pY, rx, ry, Shade(pPal, 0.40f), pA * 0.34f);
            Ell(pP, pX, pY, rx * 0.72f, ry * 0.72f, Shade(pPal, 0.64f), pA * 0.58f);
            Ell(pP, pX, pY, rx * 0.44f, ry * 0.45f, Shade(pPal, 0.88f), pA * 0.86f);
            Ell(pP, pX, pY, rx * 0.24f, ry * 0.25f, Shade(pPal, 1f), pA * 0.97f);
            // 放射焰芒（粗短划，让白芯手脚不圆滑）
            int n = 7;
            for (int k = 0; k < n; k++)
            {
                float a0 = k * 6.2831853f / n + H(pU + k * 0.13f, 7) * 0.5f;
                float len = rx * (0.72f + 0.42f * H(pU + k * 0.17f, 11));
                float cx = (float)Math.Cos(a0), cy = (float)Math.Sin(a0);
                int steps = Math.Max(2, (int)(len / 3.2f));
                for (int s = 1; s <= steps; s++)
                {
                    float t = s / (float)steps;
                    float rr = rx * 0.56f + (len - rx * 0.56f) * t;
                    StrokeDot(pP, pX + cx * rr, pY + cy * rr * (ry / rx), Math.Max(0.7f, 2.6f * pSx * (1f - 0.65f * t)),
                              Shade(pPal, 0.86f - 0.35f * t), pA * (0.90f - 0.46f * t));
                }
            }
        }

        /// <summary>贴地冲击环：椭圆环粗笔触（沿环断墨抖动，前缘更亮）。</summary>
        public static void ShockRing(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0 || pSx <= 0.01f || pSy <= 0.01f) return;
            float rx = 140f * pSx, ry = 52f * pSy;
            float th = Math.Max(1.0f, 5.6f * pSy * 1.6f);
            int steps = Math.Max(48, (int)(6.2831853f * rx / 2.2f));
            float ph = pU * 6.2831853f;
            for (int i = 0; i < steps; i++)
            {
                float ang = i * 6.2831853f / steps;
                float wob = 1f + 0.035f * (float)Math.Sin(ang * 3f + ph) + 0.020f * (float)Math.Sin(ang * 7f + ph * 2f);
                float cx = (float)Math.Cos(ang), cy = (float)Math.Sin(ang);
                float px = pX + cx * rx * wob, py = pY + cy * ry * wob;
                // 断墨：粗笔触环不画成规整几何线圈
                float seg = 0.5f + 0.5f * (float)Math.Sin(ang * 5f + ph * 1.7f);
                float gap = H(i * 0.37f + pU, 13);
                if (seg < 0.18f && gap < 0.55f) continue;
                float front = 0.5f + 0.5f * (float)Math.Cos(ang - ph);
                float bright = 0.42f + 0.46f * front + 0.12f * gap;
                uint c = Shade(pPal, bright);
                for (int k = 0; k < (int)Math.Ceiling(th); k++)
                {
                    float off = (k - th * 0.5f);
                    float px2 = px + cx * off, py2 = py + cy * off * 0.65f;
                    Wr(pP, (int)Math.Floor(px2), (int)Math.Floor(py2), c, pA * (0.86f - 0.06f * k / Math.Max(1f, th)));
                }
            }
        }

        /// <summary>地面焦红烙痕：扁椭圆暗红底 + 粗笔触焦块 + 少量余烬亮划。</summary>
        public static void ScorchPatch(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0) return;
            float rx = 152f * pSx, ry = 19f * pSy;
            if (rx < 0.8f || ry < 0.6f) return;
            Ell(pP, pX, pY, rx, ry, Shade(pPal, 0.16f), pA * 0.60f);
            Ell(pP, pX - 4f * pSx, pY + 1f * pSy, rx * 0.78f, ry * 0.76f, Shade(pPal, 0.28f), pA * 0.66f);
            Ell(pP, pX + 10f * pSx, pY, rx * 0.48f, ry * 0.52f, Shade(pPal, 0.40f), pA * 0.55f);
            // 粗笔触焦块/余烬划
            int dabs = 18;
            for (int i = 0; i < dabs; i++)
            {
                float sa = Frac(i * 0.6180339f + 0.11f);
                float sd = H(pU + i * 0.19f, 17);
                float dx = (sa - 0.5f) * 2f * rx * 0.86f;
                float dy = (sd - 0.5f) * 2f * ry * 0.72f;
                float len = (4f + 9f * H(i * 0.71f + pU, 19)) * pSx;
                uint c = Shade(pPal, 0.34f + 0.34f * sd);
                for (int x = 0; x < (int)len; x++)
                {
                    float fall = 1f - x / Math.Max(1f, len);
                    Wr(pP, (int)Math.Floor(pX + dx + x - len * 0.5f), (int)Math.Floor(pY + dy + (x % 3 == 0 ? 1 : 0)),
                           c, pA * (0.55f + 0.32f * fall));
                }
            }
        }

        /// <summary>粗笔触手绘火舌：底宽上尖、带弯曲与分叉舔火，核心亮、边缘暗红。</summary>
        public static void FlameTongue(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0 || pSx <= 0.01f || pSy <= 0.01f) return;
            float baseY = pY + 6f * pSy;
            float h = 94f * pSy * (0.86f + 0.20f * H(pU, 3));
            float w = 30f * pSx * (0.88f + 0.22f * H(pU, 7));
            float bend = (H(pU, 11) - 0.5f) * 0.70f * w;
            if (h < 1.2f || w < 0.6f) return;
            int yTop = (int)Math.Floor(baseY - h), yBot = (int)Math.Ceiling(baseY);
            for (int yy = yTop; yy <= yBot; yy++)
            {
                float t = (baseY - (yy + 0.5f)) / h;
                if (t < 0f || t > 1f) continue;
                float prof = (float)Math.Pow(Math.Sin(Math.PI * Math.Min(0.999f, t * 0.86f + 0.07f)), 0.74f);
                // 顶部细尖：靠近尖部收窄并让边缘随机缺墨
                float hw = w * prof;
                if (hw < 0.55f) continue;
                float cx = pX + bend * t * t;
                int xa = (int)Math.Floor(cx - hw), xb = (int)Math.Ceiling(cx + hw);
                float jag = 0.80f + 0.20f * H(pU + yy * 0.037f, 23);
                for (int xx = xa; xx <= xb; xx++)
                {
                    float dx = Math.Abs(xx + 0.5f - cx) / Math.Max(0.45f, hw);
                    if (dx > 1f) continue;
                    // 粗笔触毛边：外缘/顶部偶发漏像素
                    if (dx > 0.78f && Hash(xx * 0.31f, yy * 0.47f + pU * 17f, 29) < 0.34f) continue;
                    if (t > 0.82f && Hash(xx * 0.57f, yy * 0.33f, 31) < 0.28f) continue;
                    float heat = (1f - 0.86f * dx) * (1.02f - 0.46f * t);
                    if (dx < 0.52f && t > 0.10f && t < 0.84f) heat += 0.20f;
                    uint c = Shade(pPal, 0.16f + 0.86f * Math.Min(1f, heat));
                    Wr(pP, xx, yy, c, pA * (0.78f + 0.20f * jag));
                }
            }
            // 侧舔火舌 1–2 支（破轮廓，显手绘）
            for (int k = 0; k < 2; k++)
            {
                float du = H(pU + k * 3.7f, 5);
                if (du < 0.34f) continue;
                float dir = k == 0 ? -1f : 1f;
                float bx = pX + dir * w * (0.34f + 0.22f * du);
                float by = baseY - h * (0.10f + 0.20f * du);
                float sh = h * (0.26f + 0.24f * du), sw = w * (0.22f + 0.10f * du);
                for (int yy = 0; yy <= (int)sh; yy++)
                {
                    float t = yy / Math.Max(1f, sh);
                    float hw = sw * (float)Math.Sin(Math.PI * Math.Min(0.999f, 0.12f + 0.88f * (1f - t)));
                    if (hw < 0.5f) continue;
                    float cx = bx + dir * (4f * pSx + 9f * pSx * t);
                    for (int xx = (int)Math.Floor(cx - hw); xx <= (int)Math.Ceiling(cx + hw); xx++)
                    {
                        float dx = Math.Abs(xx + 0.5f - cx) / hw;
                        if (dx > 1f) continue;
                        uint c = Shade(pPal, 0.40f + 0.42f * (1f - dx) * (1f - 0.4f * t));
                        Wr(pP, xx, (int)Math.Floor(by - yy), c, pA * 0.82f);
                    }
                }
            }
        }

        /// <summary>横向厚焰带（锚在右端中心，向左铺开）：中部厚两头收，粗笔触明暗叠层。</summary>
        public static void FlameRibbon(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0 || pSx <= 0.01f || pSy <= 0.01f) return;
            float len = 312f * pSx, halfH = 72f * pSy;
            int x0 = (int)Math.Floor(pX - len), x1 = (int)Math.Ceiling(pX);
            for (int xx = x0; xx <= x1; xx++)
            {
                float t = (xx - (pX - len)) / Math.Max(1f, len); // 0 左尾 → 1 右端
                if (t < 0f || t > 1f) continue;
                float env = (float)Math.Pow(Math.Sin(Math.PI * Math.Min(0.999f, 0.05f + 0.90f * t)), 0.56f);
                float jag = 0.74f + 0.18f * (float)Math.Sin(xx * 0.061f + pU * 9f) + 0.14f * (float)Math.Sin(xx * 0.191f + pU * 23f);
                float hh = halfH * env * Math.Max(0.22f, jag);
                if (hh < 0.55f) continue;
                float cy = pY + (float)Math.Sin(t * 5.2f + pU * 6f) * halfH * 0.15f + (0.5f - t) * 5f * pSy;
                int ya = (int)Math.Floor(cy - hh), yb = (int)Math.Ceiling(cy + hh);
                for (int yy = ya; yy <= yb; yy++)
                {
                    float dy = Math.Abs(yy + 0.5f - cy) / Math.Max(0.45f, hh);
                    if (dy > 1f) continue;
                    if (dy > 0.80f && Hash(xx * 0.19f, yy * 0.23f + pU * 13f, 37) < 0.36f) continue;
                    float bright = (1f - 0.88f * dy) * (0.44f + 0.56f * t);
                    if (dy < 0.36f) bright += 0.16f * t;
                    uint c = Shade(pPal, 0.14f + 0.86f * Math.Min(1f, bright));
                    Wr(pP, xx, yy, c, pA * (0.78f + 0.20f * env));
                }
            }
        }

        /// <summary>流星火核：外暗内亮圆团 + 短焰芒。</summary>
        public static void CometOrb(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0) return;
            float rx = 88f * pSx, ry = 88f * pSy;
            if (rx < 0.8f || ry < 0.8f) return;
            Ell(pP, pX, pY, rx, ry, Shade(pPal, 0.34f), pA * 0.42f);
            Ell(pP, pX, pY, rx * 0.66f, ry * 0.66f, Shade(pPal, 0.62f), pA * 0.68f);
            Ell(pP, pX, pY, rx * 0.36f, ry * 0.36f, Shade(pPal, 0.88f), pA * 0.90f);
            Ell(pP, pX, pY, rx * 0.18f, ry * 0.18f, Shade(pPal, 1f), pA * 0.98f);
            for (int k = 0; k < 6; k++)
            {
                float ang = k * 6.2831853f / 6 + H(pU + k * 0.21f, 41) * 0.8f;
                float len = rx * (0.70f + 0.35f * H(pU + k * 0.33f, 43));
                float cx = (float)Math.Cos(ang), cy = (float)Math.Sin(ang);
                for (int s = 2; s <= (int)(len / 3f); s += 1)
                {
                    float t = s / (len / 3f);
                    StrokeDot(pP, pX + cx * len * t * 0.9f, pY + cy * len * t * 0.9f,
                              Math.Max(0.6f, 2.4f * pSx * (1f - 0.6f * t)), Shade(pPal, 0.78f - 0.3f * t), pA * (0.8f - 0.4f * t));
                }
            }
        }

        /// <summary>拖尾厚焰（锚右端，向左收尖）。</summary>
        public static void StreakTail(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0 || pSx <= 0.01f || pSy <= 0.01f) return;
            float len = 200f * pSx, halfH = 32f * pSy;
            int x0 = (int)Math.Floor(pX - len), x1 = (int)Math.Ceiling(pX);
            for (int xx = x0; xx <= x1; xx++)
            {
                float t = 1f - (pX - xx) / Math.Max(1f, len); // 0 尾端 → 1 头端
                if (t < 0f || t > 1f) continue;
                float hh = halfH * (float)Math.Pow(t, 0.72f) * (0.78f + 0.22f * (float)Math.Sin(xx * 0.09f + pU * 11f));
                if (hh < 0.55f) continue;
                float cy = pY + (float)Math.Sin(xx * 0.055f + pU * 5f) * halfH * 0.22f;
                int ya = (int)Math.Floor(cy - hh), yb = (int)Math.Ceiling(cy + hh);
                for (int yy = ya; yy <= yb; yy++)
                {
                    float dy = Math.Abs(yy + 0.5f - cy) / Math.Max(0.45f, hh);
                    if (dy > 1f) continue;
                    if (dy > 0.80f && Hash(xx * 0.23f, yy * 0.31f + pU * 7f, 47) < 0.38f) continue;
                    float bright = (1f - 0.85f * dy) * (0.32f + 0.68f * t);
                    uint c = Shade(pPal, 0.16f + 0.84f * Math.Min(1f, bright));
                    Wr(pP, xx, yy, c, pA * 0.86f);
                }
            }
        }

        /// <summary>爆闪焰团：中心白热 + 放射状粗笔触尖刺（slash8 式爆闪，无米白碎块/柔光滤镜）。</summary>
        public static void BlastBurst(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0 || pSx <= 0.01f || pSy <= 0.01f) return;
            float core = 42f * pSx;
            float maxR = (126f + 34f * H(pU, 3)) * pSx;
            // 外层短焰芒团 + 中心
            Ell(pP, pX, pY, core * 1.70f, core * 1.55f, Shade(pPal, 0.36f), pA * 0.48f);
            int spikes = 15;
            for (int k = 0; k < spikes; k++)
            {
                float ang = k * 6.2831853f / spikes + (H(pU + k * 0.17f, 53) - 0.5f) * 0.36f;
                float len = core * 1.5f + (maxR - core * 1.5f) * (0.52f + 0.48f * H(pU + k * 0.29f, 59));
                float cx = (float)Math.Cos(ang), cy = (float)Math.Sin(ang);
                float baseW = (9.5f + 4.5f * H(pU + k * 0.41f, 61)) * pSx;
                int steps = Math.Max(3, (int)(len / 2.6f));
                for (int s = 0; s <= steps; s++)
                {
                    float t = s / (float)steps;
                    float rr = core * 0.45f + (len - core * 0.45f) * t;
                    float wv = baseW * (1f - 0.78f * t);
                    float dx = pX + cx * rr, dy = pY + cy * rr * (pSy / pSx);
                    uint c = Shade(pPal, 0.44f + 0.44f * (1f - t) * (0.75f + 0.25f * H(pU + k, 67)));
                    StrokeDot(pP, dx, dy, Math.Max(0.55f, wv * 0.5f), c, pA * (0.88f - 0.35f * t));
                }
            }
            Ell(pP, pX, pY, core * 0.92f, core * 0.90f, Shade(pPal, 0.66f), pA * 0.86f);
            Ell(pP, pX, pY, core * 0.55f, core * 0.54f, Shade(pPal, 0.90f), pA * 0.94f);
            Ell(pP, pX, pY, core * 0.28f, core * 0.27f, Shade(pPal, 1f), pA * 0.98f);
        }

        /// <summary>旋转弧光（弧刃/音弧）：绕 (x,y) 120° 扇形粗笔触弧，角度由 u∈[0,1] 映射 -52°→52°。</summary>
        public static void ArcRot(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0 || pSx <= 0.01f || pSy <= 0.01f) return;
            float deg = -52f + 104f * pU;
            float center = deg * 0.0174532925f;
            float radius = 122f * pSx;
            float span = 1.25f; // 半张角 ≈ 72°
            float thick = 13f * pSy;
            int steps = Math.Max(36, (int)(radius * span * 2f / 1.6f));
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float ang = center - span + t * 2f * span;
                float env = (float)Math.Sin(Math.PI * Math.Min(0.999f, 0.06f + 0.88f * t));
                float r = radius * (1f + 0.05f * (float)Math.Sin(t * 9f + pU * 12f));
                float dx = (float)Math.Cos(ang), dy = (float)Math.Sin(ang) * (pSy / pSx);
                float px = pX + dx * r, py = pY + dy * r;
                float wdt = thick * env;
                if (wdt < 0.7f) continue;
                int n = (int)Math.Ceiling(wdt);
                for (int k = -n; k <= n; k++)
                {
                    float rr = k / Math.Max(1f, n);
                    if (Math.Abs(rr) > 1f) continue;
                    float heat = (1f - 0.8f * Math.Abs(rr)) * (0.42f + 0.56f * t);
                    uint c = Shade(pPal, 0.20f + 0.78f * Math.Min(1f, heat));
                    Wr(pP, (int)Math.Floor(px + dx * k), (int)Math.Floor(py + dy * k), c, pA * (0.78f + 0.20f * env));
                }
            }
        }

        /// <summary>薄烟：多团粗颗粒低透明烟块（暗红褐，降阶，不抢主体）。</summary>
        public static void SmokePuff(PxPainter pP, float pU, float pX, float pY, float pSx, float pSy, float pA, uint[] pPal)
        {
            if (pA <= 0.004f || pPal == null || pPal.Length == 0 || pSx <= 0.01f || pSy <= 0.01f) return;
            for (int k = 0; k < 4; k++)
            {
                float h1 = H(pU + k * 0.27f, 73), h2 = H(pU + k * 0.41f, 79);
                float ox = (h1 - 0.5f) * 76f * pSx;
                float oy = (h2 - 0.5f) * 42f * pSy - (k - 1.5f) * 11f * pSy;
                float rad = (46f - k * 7f) * pSx * (0.85f + 0.25f * h1);
                Ell(pP, pX + ox, pY + oy, rad, rad * 0.76f * (pSy / pSx), Shade(pPal, 0.26f + 0.10f * k), pA * (0.30f + 0.07f * k));
            }
        }
    }
}