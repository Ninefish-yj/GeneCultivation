using System;

namespace Code.Combat.Fx.PixelFx
{
    // PxTechDomainField 的分册：外沿边界装饰（<see cref="PxRimStyle"/>）。
    // 全部画在 96×72 逻辑格上（整格硬边）；默认 Flame = 引火·留温的 28 扇区阶梯焰舌（与样板逐像素一致）。
    public abstract partial class PxTechDomainField
    {
        private void PaintRim(float k, bool hot)
        {
            switch (Rim)
            {
                case PxRimStyle.Feather: PaintRimFeather(k, hot); break;
                case PxRimStyle.Slash: PaintRimSlash(k, hot); break;
                case PxRimStyle.Rib: PaintRimRib(k, hot); break;
                case PxRimStyle.Wave: PaintRimWave(k, hot); break;
                case PxRimStyle.Petal: PaintRimPetal(k, hot); break;
                case PxRimStyle.Spike: PaintRimSpike(k, hot); break;
                case PxRimStyle.Ash: PaintRimAsh(k, hot); break;
                case PxRimStyle.GoldRay: PaintRimGoldRay(k, hot); break;
                case PxRimStyle.Bell: PaintRimBell(k, hot); break;
                case PxRimStyle.Wheel: PaintRimWheel(k, hot); break;
                case PxRimStyle.Triple: PaintRimTriple(k, hot); break;
                case PxRimStyle.Ring: PaintRimRing(k, hot); break;
                case PxRimStyle.Wall4: PaintRimWall4(k, hot); break;
                case PxRimStyle.Pillar8: PaintRimPillar8(k, hot); break;
                case PxRimStyle.Crack: PaintRimCrack(k, hot); break;
                default: PaintFlames(k, hot); break;
            }
        }

        // ================= Flame：阶梯像素焰舌（留温原版，逐像素不动） =================

        private void PaintFlames(float k, bool hot)
        {
            const int N = 28;
            for (int s = 0; s < N; s++)
            {
                float th = (s + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                if (H1(s * 2.7f + 9.3f) < 0.16f) continue;                       // 留缺口，别一圈等距「梳齿」
                float bx = GridCx + cs * RX * 0.995f * k;
                float by = GridCy + sn * RY * 0.995f * k;
                float topness = Math.Max(0f, -sn);                               // 背沿（屏幕上方）焰舌更高
                float hb = (2.6f + 3.0f * H1(s * 3.1f + 0.5f)) * (0.66f + 0.66f * topness);
                int hh = (int)Math.Round(hb * k);
                if (hh < 1) continue;
                int wb = hh >= 4 ? 4 : 3;                                        // 粗笔触：底宽 3~4 格
                int lean = cs > 0f ? 1 : -1;
                for (int j = 0; j < hh; j++)
                {
                    float q = (float)j / hh;                                     // 0 根部 → 1 焰尖
                    int wj = Math.Max(1, (int)Math.Round(wb * (1f - 0.80f * q)));
                    int yj = (int)Math.Round(by) - 1 - j;
                    int dx = (j >= 2 && wj >= 2) ? lean : 0;
                    int x0 = (int)Math.Round(bx) - (wj / 2) + dx;
                    int ci = q < 0.20f ? CiLyel : q < 0.42f ? CiAmber : q < 0.68f ? CiOrangeRed : CiVerm;
                    if (hot) ci = PulseUp(ci);
                    for (int i = 0; i < wj; i++) Put(x0 + i, yj, ci);
                }
            }
        }

        // ================= Feather：凤羽长焰（羽尖向侧卷） =================

        private void PaintRimFeather(float k, bool hot)
        {
            const int N = 18;
            for (int s = 0; s < N; s++)
            {
                float th = (s + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                if (H1(s * 4.3f + 2.1f) < 0.10f) continue;
                float bx = GridCx + cs * RX * 0.995f * k;
                float by = GridCy + sn * RY * 0.995f * k;
                float topness = Math.Max(0f, -sn);
                float hb = (3.0f + 3.4f * H1(s * 2.3f + 0.7f)) * (0.70f + 0.55f * topness);
                int hh = (int)Math.Round(hb * k);
                if (hh < 1) continue;
                int dir = cs >= 0f ? 1 : -1;
                for (int j = 0; j < hh; j++)
                {
                    float q = (float)j / hh;
                    int wj = Math.Max(1, (int)Math.Round(3f * (1f - 0.72f * q)));
                    int yj = (int)Math.Round(by) - 1 - j;
                    int xoff = (int)Math.Round(dir * (float)(j * j) / (hh * 2.4f));
                    int x0 = (int)Math.Round(bx) - wj / 2 + xoff;
                    int ci = q < 0.22f ? CiLyel : q < 0.45f ? CiAmber : q < 0.70f ? CiOrangeRed : CiVerm;
                    ci = Hot(ci, hot);
                    for (int i = 0; i < wj; i++) Put(x0 + i, yj, ci);
                }
            }
        }

        // ================= Slash：斜切锐焰（统一向右上斜） =================

        private void PaintRimSlash(float k, bool hot)
        {
            const int N = 14;
            for (int s = 0; s < N; s++)
            {
                float th = (s + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                if (H1(s * 3.3f + 1.7f) < 0.12f) continue;
                float bx = GridCx + cs * RX * 0.995f * k;
                float by = GridCy + sn * RY * 0.995f * k;
                int len = (int)Math.Round((3f + 3.2f * H1(s * 1.9f + 0.3f)) * k) + 1;
                if (cs > 0.42f) len = Math.Max(1, (int)(len * 0.5f));     // 右缘收短：斜切不冲出画幅
                int bx0 = (int)Math.Round(bx), by0 = (int)Math.Round(by) - 1;
                for (int j = 0; j < len; j++)
                {
                    int x = bx0 + j;
                    int y = by0 - (j * 2) / 3;
                    if (sn < -0.15f) y -= (j + 1) / 2;                    // 背沿（屏幕上方）焰舌更高，撑起顶沿
                    int ci = j == len - 1 ? CiLyel : (j * 3 < len ? CiOrangeRed : CiAmber);
                    ci = Hot(ci, hot);
                    Put(x, y, ci);
                    if (j < (len + 1) / 2) Put(x, y + 1, Hot(CiOrangeRed, hot));
                }
            }
        }

        // ================= Rib：骨脊短柱（两端骨节） =================

        private void PaintRimRib(float k, bool hot)
        {
            const int N = 14;
            for (int s = 0; s < N; s++)
            {
                float th = (s + 0.5f) / N * Tau - Pi + 0.10f;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                int x = (int)Math.Round(GridCx + cs * RX * 0.995f * k);
                int y0 = (int)Math.Round(GridCy + sn * RY * 0.995f * k) - 1;
                int h = (int)Math.Round((3f + (H1(s * 2.6f + 1.1f) < 0.5f ? 1f : 2f)) * k);
                if (h < 1) h = 1;
                for (int j = 0; j < h; j++)
                {
                    int y = y0 - j;
                    int ci = j == h - 1 ? CiPale : (j == 0 ? CiOrangeRed : CiAmber);
                    ci = Hot(ci, hot);
                    Put(x, y, ci);
                    Put(x + 1, y, Hot(j == h - 1 ? CiAmber : CiOrangeRed, hot));
                    if (j == 0 || j == h - 1)
                    {
                        Put(x - 1, y, Hot(CiPale, hot));
                        Put(x + 2, y, Hot(CiPale, hot));
                    }
                }
            }
        }

        // ================= Wave：连波火浪齿（三角波峰） =================

        private void PaintRimWave(float k, bool hot)
        {
            const int N = 20;
            for (int s = 0; s < N; s++)
            {
                float th = (s + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                float bx = GridCx + cs * RX * 0.995f * k;
                float by = GridCy + sn * RY * 0.995f * k;
                float topness = Math.Max(0f, -sn);
                int hh = (int)Math.Round((2.2f + 2.6f * H1(s * 2.1f + 1.2f)) * (0.72f + 0.55f * topness) * k);
                if (hh < 1) continue;
                for (int j = 0; j < hh; j++)
                {
                    int wj = j == 0 ? 3 : (j == 1 ? 2 : 1);
                    int y = (int)Math.Round(by) - 1 - j;
                    int ci = j == 0 ? CiLyel : (j == 1 ? CiAmber : CiOrangeRed);
                    ci = Hot(ci, hot);
                    int x0 = (int)Math.Round(bx) - wj / 2;
                    for (int i = 0; i < wj; i++) Put(x0 + i, y, ci);
                }
            }
        }

        // ================= Petal：莲瓣火壁（5 宽 4 高，尖朝外） =================

        private void PaintRimPetal(float k, bool hot)
        {
            const int N = 12;
            for (int s = 0; s < N; s++)
            {
                float th = (float)s / N * Tau - Pi * 0.5f;               // 正上 / 正下各落一瓣，撑起上下沿
                float bx = GridCx + (float)Math.Cos(th) * RX * 1.008f * k;
                float by = GridCy + (float)Math.Sin(th) * RY * 1.008f * k;
                int px = (int)Math.Round(bx), py = (int)Math.Round(by);
                for (int d = -2; d <= 2; d++) Put(px + d, py, Hot(Math.Abs(d) == 2 ? CiOrangeRed : CiAmber, hot));
                for (int d = -1; d <= 1; d++) Put(px + d, py - 1, Hot(Math.Abs(d) == 1 ? CiAmber : CiLyel, hot));
                Put(px, py - 2, Hot(CiPale, hot));
                Put(px - 1, py + 1, Hot(CiOrangeRed, hot));
                Put(px + 1, py + 1, Hot(CiOrangeRed, hot));
            }
        }

        // ================= Spike：星裂火环（长短相间星芒） =================

        private void PaintRimSpike(float k, bool hot)
        {
            const int N = 16;
            for (int i = 0; i < N; i++)
            {
                float th = (i + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                float bx = GridCx + cs * RX * 0.995f * k;
                float by = GridCy + sn * RY * 0.995f * k;
                bool longRay = (i % 2) == 0;
                float hb = longRay ? (5f + 4f * H1(i * 1.7f + 0.6f)) : (1.6f + 1.2f * H1(i * 2.3f + 0.9f));
                int len = (int)Math.Round(hb * k);
                if (len < 1) continue;
                for (int j = 0; j < len; j++)
                {
                    int x = (int)Math.Round(bx + cs * j);
                    int y = (int)Math.Round(by + sn * j * 0.62f);
                    if (x < 2 || x > GridW - 3) continue;                 // 左右缘收住：星芒不触画幅边
                    if (y < 3 || y > GridH - 3) continue;
                    int ci = j == len - 1 ? CiWhite : (j >= len - 2 ? CiLyel : (j * 2 < len ? CiAmber : CiOrangeRed));
                    ci = Hot(ci, hot);
                    Put(x, y, ci);
                    if (j == 0 && longRay) Put(x + (cs >= 0f ? 1 : -1), y, Hot(CiOrangeRed, hot));
                }
            }
        }

        // ================= Ash：灰烬堆环（断断续续的低灰堆，灰里带暗红） =================

        private void PaintRimAsh(float k, bool hot)
        {
            const int N = 22;
            for (int s = 0; s < N; s++)
            {
                float th = (s + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                if (H1(s * 3.7f + 4.2f) < 0.34f && Math.Abs(sn) < 0.80f) continue;   // 背沿 / 前沿不留缺口
                int px = (int)Math.Round(GridCx + cs * RX * 0.995f * k);
                int py = (int)Math.Round(GridCy + sn * RY * 0.995f * k) - 1;
                bool tall = H1(s * 1.3f + 2.2f) < 0.42f || Math.Abs(sn) >= 0.80f;
                Put(px - 1, py, Hot(CiSoilL, hot));
                Put(px, py, Hot(tall ? CiVerm : CiDim, hot));
                Put(px + 1, py, Hot(CiSoilL, hot));
                if (tall) Put(px, py - 1, Hot(CiVerm, hot));
                if (tall && sn < -0.45f) Put(px, py - 2, Hot(CiOrangeRed, hot));     // 背沿灰堆冒火舌，撑起顶沿
                if (tall && sn < -0.45f) Put(px, py - 3, Hot(CiAmber, hot));
                if (tall && sn > 0.45f) Put(px, py + 1, Hot(CiSoilL, hot));          // 前沿灰堆压地一格
                if (tall && sn > 0.45f) Put(px, py + 2, Hot(CiDim, hot));
            }
        }

        // ================= GoldRay：金芒（根厚尖亮 + 芒间金珠） =================

        private void PaintRimGoldRay(float k, bool hot)
        {
            const int N = 16;
            for (int i = 0; i < N; i++)
            {
                float th = (i + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                float bx = GridCx + cs * RX * 0.995f * k;
                float by = GridCy + sn * RY * 0.995f * k;
                float topness = Math.Max(0f, -sn);
                int len = (int)Math.Round((2.4f + 2.6f * H1(i * 2.7f + 1.3f)) * (0.78f + 0.5f * topness) * k);
                if (len < 1) continue;
                for (int j = 0; j < len; j++)
                {
                    int x = (int)Math.Round(bx + cs * (j + 0.5f));
                    int y = (int)Math.Round(by + sn * (j + 0.5f) * 0.62f);
                    int ci = j == len - 1 ? CiWhite : (j == len - 2 ? CiPale : (j * 2 < len ? CiYellow : CiLyel));
                    ci = Hot(ci, hot);
                    Put(x, y, ci);
                    if (j < len - 2) Put(x, y + 1, Hot(CiAmber, hot));
                }
            }
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau;
                PutF(GridCx + (float)Math.Cos(th) * RX * 1.022f * k,
                    GridCy + (float)Math.Sin(th) * RY * 1.022f * k, Hot(CiPale, hot));
            }
        }

        // ================= Bell：钟鸣声纹短划（放射状，长短相间） =================

        private void PaintRimBell(float k, bool hot)
        {
            const int N = 16;
            for (int i = 0; i < N; i++)
            {
                float th = (i + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                if (H1(i * 2.9f + 0.8f) < 0.15f) continue;
                float bx = GridCx + cs * RX * 0.995f * k;
                float by = GridCy + sn * RY * 0.995f * k;
                int len = (i % 2) == 0 ? 4 : 2;
                for (int j = 0; j < len; j++)
                {
                    int x = (int)Math.Round(bx + cs * j);
                    int y = (int)Math.Round(by + sn * j * 0.62f);
                    int ci = j == len - 1 ? CiPale : (j == 0 ? CiOrangeRed : CiAmber);
                    Put(x, y, Hot(ci, hot));
                }
            }
        }

        // ================= Wheel：轮齿 + 齿间小刻度 =================

        private void PaintRimWheel(float k, bool hot)
        {
            const int N = 12;
            for (int i = 0; i < N; i++)
            {
                float th = (float)i / N * Tau;
                int px = (int)Math.Round(GridCx + (float)Math.Cos(th) * RX * 1.012f * k);
                int py = (int)Math.Round(GridCy + (float)Math.Sin(th) * RY * 1.012f * k);
                float sn = (float)Math.Sin(th);
                Put(px, py, Hot(CiOrangeRed, hot));
                Put(px + 1, py, Hot(CiOrangeRed, hot));
                Put(px, py - 1, Hot(CiLyel, hot));
                Put(px + 1, py - 1, Hot(CiLyel, hot));
                if (sn < -0.5f) Put(px, py - 2, Hot(CiLyel, hot));      // 顶齿（背沿加高一格，撑起顶沿）
                if (sn > 0.5f) Put(px, py + 1, Hot(CiOrangeRed, hot));   // 底齿（前沿加高一格）
                float th2 = (i + 0.5f) / N * Tau;
                PutF(GridCx + (float)Math.Cos(th2) * RX * 1.045f * k,
                    GridCy + (float)Math.Sin(th2) * RY * 1.045f * k, Hot(CiAmber, hot));
            }
        }

        // ================= Triple：三环（主环 + 中环 ρ0.79 + 内环 ρ0.60） =================

        private void PaintRimTriple(float k, bool hot)
        {
            RingInto(0.790f, CiAmber, k, hot);
            RingInto(0.600f, CiOrangeRed, k, hot);
            // 外环 16 枚向外刻度：撑起上下沿（背沿 / 前沿各伸 3 行），中层环仍保持「三重层环」读感
            const int N = 16;
            for (int i = 0; i < N; i++)
            {
                float th = (i + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                for (int j = 0; j <= 2; j++)
                {
                    int ci = j == 2 ? CiLyel : (j == 1 ? CiAmber : CiOrangeRed);
                    PutF(GridCx + cs * (RX * 0.995f + j * 0.80f) * k,
                        GridCy + sn * (RY * 0.995f + j * 1.50f) * k, Hot(ci, hot));
                }
            }
        }

        /// <summary>在盘面上覆盖一整圈亮环（整格点阵，±0.55 格 → 1 格厚）。</summary>
        private void RingInto(float rho, int ciBase, float k, bool hot)
        {
            int ci = Hot(ciBase, hot);
            for (int gy = 0; gy < GridH; gy++)
                for (int gx = 0; gx < GridW; gx++)
                    if (OnRing(gx - GridCx, gy - GridCy, rho, k, 0.55f))
                        _grid[gy * GridW + gx] = ci;
        }

        // ================= Ring：厚火墙外环（劫焰环火：外环火舌不分昼夜烧着） =================

        private void PaintRimRing(float k, bool hot)
        {
            for (int gy = 0; gy < GridH; gy++)
            {
                float v = (gy - GridCy) / (RY * k);
                int row = gy * GridW;
                for (int gx = 0; gx < GridW; gx++)
                {
                    float u = (gx - GridCx) / (RX * k);
                    float rho = (float)Math.Sqrt(u * u + v * v);
                    if (rho < 0.990f || rho > 1.065f) continue;
                    int ci = rho >= 1.040f ? CiOrangeRed : (rho >= 1.010f ? CiAmber : CiLyel);
                    _grid[row + gx] = Hot(ci, hot);
                }
            }
            // 外环 8 枚向外火冠尖（撑起上下沿，封住锋口）
            for (int c = 0; c < 8; c++)
            {
                float th = (float)c / 8f * Tau;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                float extX = Math.Abs(cs) > 0.9f ? 0.004f : 0.075f;     // 左右两枚贴着盘沿不长出去（不触画幅左右边）
                for (int j = 0; j <= 2; j++)
                {
                    float rrX = 1.05f + j * extX, rrY = 1.05f + j * 0.075f;
                    int ci = j == 2 ? CiPale : (j == 1 ? CiLyel : CiAmber);
                    PutF(GridCx + cs * RX * rrX * k, GridCy + sn * RY * rrY * k, Hot(ci, hot));
                    if (j < 2 && extX > 0.01f)
                    {
                        PutF(GridCx + cs * RX * rrX * k - sn * 0.8f, GridCy + sn * RY * rrY * k + cs * 0.8f, Hot(CiAmber, hot));
                        PutF(GridCx + cs * RX * rrX * k + sn * 0.8f, GridCy + sn * RY * rrY * k - cs * 0.8f, Hot(CiAmber, hot));
                    }
                }
            }
        }

        // ================= Wall4：方框火墙 + 四角塔柱（封界 / 扣界 / 天炉） =================

        private void PaintRimWall4(float k, bool hot)
        {
            int halfW = (int)Math.Round(RX * 0.90f * k);
            int halfH = (int)Math.Round(RY * 0.90f * k);
            int x0 = GridCx - halfW, x1 = GridCx + halfW;
            int y0 = GridCy - halfH, y1 = GridCy + halfH;
            int cOut = Hot(CiOrangeRed, hot), cAmber = Hot(CiAmber, hot), cLyel = Hot(CiLyel, hot);
            for (int x = x0; x <= x1; x++)
            {
                bool tooth = ((x - x0) % 4) == 0;
                int cIn = tooth ? cLyel : cAmber;
                Put(x, y0, cOut); Put(x, y0 + 1, cIn);
                Put(x, y1, cOut); Put(x, y1 - 1, cIn);
                if (tooth)
                {
                    Put(x, y0 - 1, Hot(CiAmber, hot));
                    Put(x, y1 + 1, Hot(CiAmber, hot));
                }
            }
            for (int y = y0; y <= y1; y++)
            {
                bool tooth = ((y - y0) % 4) == 0;
                int cIn = tooth ? cLyel : cAmber;
                Put(x0, y, cOut); Put(x0 + 1, y, cIn);
                Put(x1, y, cOut); Put(x1 - 1, y, cIn);
            }
            int[] cxs = { x0, x1, x0, x1 };
            int[] cys = { y0, y0, y1, y1 };
            for (int c = 0; c < 4; c++)
            {
                int cx0 = cxs[c], cy0 = cys[c];
                for (int j = 0; j < 8; j++)
                {
                    int y = cy0 - j;
                    int ci = Hot(j >= 6 ? CiPale : (j >= 3 ? CiLyel : CiAmber), hot);
                    Put(cx0 - 1, y, Hot(CiAmber, hot));
                    Put(cx0, y, ci);
                    Put(cx0 + 1, y, Hot(CiAmber, hot));
                }
                int ty = cy0 - 8;
                Put(cx0 - 2, ty, Hot(CiOrangeRed, hot));
                Put(cx0 - 1, ty, Hot(CiPale, hot));
                Put(cx0, ty, Hot(CiWhite, hot));
                Put(cx0 + 1, ty, Hot(CiPale, hot));
                Put(cx0 + 2, ty, Hot(CiOrangeRed, hot));
            }
        }

        // ================= Pillar8：八柱环立（封路：炉柱围成一圈） =================

        private void PaintRimPillar8(float k, bool hot)
        {
            const int N = 8;
            for (int i = 0; i < N; i++)
            {
                float th = (i + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                int px = (int)Math.Round(GridCx + cs * RX * 0.995f * k);
                int py = (int)Math.Round(GridCy + sn * RY * 0.995f * k) - 1;
                int h = (int)Math.Round((6f + 2f * H1(i * 2.2f + 1.1f)) * k);
                if (h < 1) h = 1;
                for (int j = 0; j < h; j++)
                {
                    int y = py - j;
                    int ci = Hot(j == h - 1 ? CiPale : (j >= h - 3 ? CiLyel : CiAmber), hot);
                    Put(px - 1, y, Hot(CiOrangeRed, hot));
                    Put(px, y, ci);
                    Put(px + 1, y, Hot(CiOrangeRed, hot));
                }
                int ty = py - h;
                Put(px - 2, ty, Hot(CiOrangeRed, hot));
                Put(px - 1, ty, Hot(CiPale, hot));
                Put(px, ty, Hot(CiWhite, hot));
                Put(px + 1, ty, Hot(CiPale, hot));
                Put(px + 2, ty, Hot(CiOrangeRed, hot));
            }
        }

        // ================= Crack：焦土裂口（断口火口，宽窄相间） =================

        private void PaintRimCrack(float k, bool hot)
        {
            const int N = 18;
            for (int s = 0; s < N; s++)
            {
                float th = (s + 0.5f) / N * Tau - Pi;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                if (H1(s * 3.1f + 6.3f) < 0.28f && Math.Abs(sn) < 0.70f) continue;     // 背沿 / 前沿不留缺口
                int px = (int)Math.Round(GridCx + cs * RX * 0.995f * k);
                int py = (int)Math.Round(GridCy + sn * RY * 0.995f * k);
                Put(px - 1, py, Hot(CiOrangeRed, hot));
                Put(px, py, Hot(CiPale, hot));
                Put(px + 1, py, Hot(CiOrangeRed, hot));
                if (H1(s * 1.7f + 2.4f) < 0.5f || Math.Abs(sn) >= 0.70f)
                {
                    Put(px - 1, py - 1, Hot(CiAmber, hot));
                    Put(px, py - 1, Hot(CiLyel, hot));
                    Put(px + 1, py - 1, Hot(CiAmber, hot));
                }
                else
                {
                    Put(px, py - 1, Hot(CiLyel, hot));
                }
                if (sn < -0.50f)                                                        // 背沿裂口冒火舌，撑起顶沿
                {
                    Put(px - 1, py - 2, Hot(CiOrangeRed, hot));
                    Put(px, py - 2, Hot(CiAmber, hot));
                    Put(px + 1, py - 2, Hot(CiOrangeRed, hot));
                    Put(px, py - 3, Hot(CiLyel, hot));
                }
                else if (sn > 0.50f)                                                    // 前沿裂口压地一格
                {
                    Put(px, py + 1, Hot(CiOrangeRed, hot));
                    Put(px, py + 2, Hot(CiAmber, hot));
                }
            }
        }
    }
}