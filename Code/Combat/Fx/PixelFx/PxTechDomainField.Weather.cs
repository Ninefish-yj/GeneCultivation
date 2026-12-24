using System;

namespace Code.Combat.Fx.PixelFx
{
    // PxTechDomainField 的分册：盘内气象 / 专属动态（<see cref="PxWeather"/> 位标志）。
    // 全部画在 96×72 逻辑格上（整格硬边，1~2 格颗粒）；余烬 / 追逐亮弧 / 涡弧与留温样板逐像素一致。
    public abstract partial class PxTechDomainField
    {
        private const float EmberCycle = 1.25f;    // 余烬上飘周期
        private bool _wHot;                        // 本帧气象是否享呼吸提亮（= PeakGlow && hot）

        /// <summary>气象取色：PeakGlow 且呼吸峰时整阶提亮一档（与盘面 / 阵纹同步呼吸）。</summary>
        private uint WC(uint[] pal, int ci)
        {
            return pal[_wHot ? PulseUp(ci) : ci];
        }

        private void DrawWeather(PxPainter p, uint[] pal, float t, float k, bool hot, float closeQ)
        {
            _wHot = PeakGlow && hot;
            if ((Weather & PxWeather.Embers) != 0) DrawEmbers(p, pal, t, k);
            if ((Weather & PxWeather.AshFall) != 0) DrawAshFall(p, pal, t, k);
            if ((Weather & PxWeather.Inward) != 0) DrawInward(p, pal, t, k);
            if ((Weather & PxWeather.Wind) != 0) DrawWind(p, pal, t, k);
            if ((Weather & PxWeather.Veins) != 0) DrawVeins(p, pal, t, k);
            if ((Weather & PxWeather.Tide) != 0) DrawTide(p, pal, t, k);
            if ((Weather & PxWeather.Heart) != 0) DrawHeart(p, pal, t, k, hot);
            if ((Weather & PxWeather.SkyRain) != 0) DrawSkyRain(p, pal, t, k);
            if ((Weather & PxWeather.Hidden) != 0) DrawHidden(p, pal, t, k);
            if ((Weather & PxWeather.Column) != 0) DrawColumn(p, pal, t, k);
            if ((Weather & PxWeather.TopFlash) != 0) DrawTopFlash(p, pal, t);
            if ((Weather & PxWeather.Ripples) != 0) DrawRipples(p, pal, t, k);
            if ((Weather & PxWeather.WheelSpin) != 0) DrawWheelSpin(p, pal, t, k);
            if ((Weather & PxWeather.Pour) != 0) DrawPourFlow(p, pal, t, k);
            if ((Weather & PxWeather.FeatherDrift) != 0) DrawFeatherDrift(p, pal, t, k);
            if ((Weather & PxWeather.Spiral) != 0) DrawSpiral(p, pal, t, k);
            if ((Weather & PxWeather.Pillars4) != 0) DrawPillars(p, pal, t, k, hot, 4);
            if ((Weather & PxWeather.Pillars8) != 0) DrawPillars(p, pal, t, k, hot, 8);
            if ((Weather & PxWeather.LightRain) != 0) DrawLightRain(p, pal, t, k);
            if ((Weather & PxWeather.Bow) != 0) DrawBow(p, pal, t, k, hot);
        }

        // ================= Embers：余烬亮方块上飘（留温原版，逐像素不动） =================

        private void DrawEmbers(PxPainter p, uint[] pal, float t, float k)
        {
            int n = EmberCount;
            for (int i = 0; i < n; i++)
            {
                float ha = H1(Seed * 13 + i * 3.1f + 1f);
                float hr = H1(Seed * 17 + i * 2.3f + 7f);
                float ph = H1(Seed * 19 + i * 5.7f + 2f);
                float age = Frac(t / EmberCycle + ph);
                float ang = ha * Tau;
                float rr = 0.22f + 0.72f * hr;
                float bx = (float)Math.Cos(ang) * rr * RX * 0.94f;
                float by = (float)Math.Sin(ang) * rr * RY * 0.94f;
                float rise = 13f + 11f * H1(Seed * 23 + i * 1.7f + 5f);
                float sway = 0.9f * (float)Math.Sin(Tau * (age + ha));
                int gx = (int)Math.Round(GridCx + (bx + sway) * k);
                int gy = (int)Math.Round(GridCy + (by - rise * age) * k);
                if (gy < SkyClip) continue;
                int ci = age < 0.16f ? CiWhite : age < 0.38f ? CiLyel : age < 0.58f ? CiYellow
                    : age < 0.76f ? CiOrange : age < 0.90f ? CiVerm : CiRed;
                Blk(p, gx, gy, WC(pal, ci));
                if (age < 0.30f && hr > 0.55f) Blk(p, gx + 1, gy, WC(pal, age < 0.16f ? CiLyel : CiYellow));
                if (age < 0.20f && hr > 0.80f) Blk(p, gx, gy - 1, WC(pal, CiLyel));
            }
        }

        // ================= AshFall：劫灰簌簌自天飘落（灰片 / 暗红余烬片） =================

        private void DrawAshFall(PxPainter p, uint[] pal, float t, float k)
        {
            int n = 18;
            for (int i = 0; i < n; i++)
            {
                float ha = H1(Seed * 7 + i * 2.9f + 1f);
                float hr = H1(Seed * 5 + i * 1.7f + 3f);
                float ph = H1(Seed * 3 + i * 4.1f + 5f);
                float age = Frac(t / 1.7f + ph);
                float x = GridCx + (ha * 2f - 1f) * RX * 0.84f * k;
                float yTop = GridCy - RY * 0.86f * k;
                float y = yTop + age * (2f * RY * 0.86f * k) * (0.75f + 0.25f * hr);
                float sway = 1.2f * (float)Math.Sin(Tau * (age + ha));
                int gx = (int)Math.Round(x + sway * k);
                int gy = (int)Math.Round(y);
                if (gy < SkyClip) continue;
                float u = (gx - GridCx) / (RX * k), v = (gy - GridCy) / (RY * k);
                if (u * u + v * v > 0.95f * 0.95f) continue;
                int ci;
                if (H1(Seed * 11 + i * 3.3f) < 0.26f)
                    ci = age < 0.3f ? CiOrangeRed : (age < 0.6f ? CiVerm : CiDim);
                else
                    ci = age < 0.5f ? CiDim : CiSoilL;
                Blk(p, gx, gy, WC(pal, ci));
                if (age < 0.35f && hr > 0.55f) Blk(p, gx + 1, gy, WC(pal, age < 0.2f ? CiDim : CiSoilL));
            }
        }

        // ================= Inward：向心续火亮块（外圈火被往里续） =================

        private void DrawInward(PxPainter p, uint[] pal, float t, float k)
        {
            for (int i = 0; i < 6; i++)
            {
                float ang = (float)i / 6f * Tau + 0.35f + 0.22f * (float)Math.Sin(t * 0.7f + i);
                float age = Frac(t / 1.25f + H1(Seed * 5 + i * 2.3f));
                float rho = 0.82f - 0.36f * age;
                int gx = (int)Math.Round(GridCx + (float)Math.Cos(ang) * RX * rho * k);
                int gy = (int)Math.Round(GridCy + (float)Math.Sin(ang) * RY * rho * k);
                int ci = age < 0.30f ? CiWhite : age < 0.55f ? CiLyel : age < 0.8f ? CiYellow : CiAmber;
                Blk(p, gx, gy, WC(pal, ci));
                if (age < 0.45f) Blk(p, gx + 1, gy, WC(pal, age < 0.25f ? CiWhite : CiLyel));
                if (age < 0.30f) Blk(p, gx, gy - 1, WC(pal, CiLyel));
            }
        }

        // ================= Wind：斜向风束条掠过盘面 =================

        private void DrawWind(PxPainter p, uint[] pal, float t, float k)
        {
            int n = 6;
            for (int i = 0; i < n; i++)
            {
                float ph = H1(Seed * 3 + i * 2.7f + 1f);
                float lane = (H1(Seed * 7 + i * 1.9f + 4f) * 2f - 1f) * RY * 0.56f;
                float speed = 0.95f + 0.5f * H1(Seed * 11 + i * 3.1f);
                float headX = -RX * 1.06f + Frac(t * speed / 1.9f + ph) * (2f * RX * 1.06f);
                int len = 4 + (i % 3);
                for (int j = 0; j < len; j++)
                {
                    float fx = headX - j * 1.15f;
                    float fy = lane - j * 0.42f + 0.50f * (float)Math.Sin(t * 1.7f + i);
                    int gx = (int)Math.Round(GridCx + fx * k);
                    int gy = (int)Math.Round(GridCy + fy * k);
                    float u = (gx - GridCx) / (RX * k), v = (gy - GridCy) / (RY * k);
                    if (u * u + v * v > 0.93f * 0.93f) continue;
                    int ci = j == 0 ? CiWhite : (j <= 1 ? CiLyel : (j <= 3 ? CiAmber : CiOrangeRed));
                    Blk(p, gx, gy, WC(pal, ci));
                    if (j == 0) Blk(p, gx, gy - 1, WC(pal, CiLyel));
                }
            }
        }

        // ================= Veins：熔脉流光沿裂隙逐段游走 =================

        private void DrawVeins(PxPainter p, uint[] pal, float t, float k)
        {
            for (int v = 0; v < 6; v++)
            {
                float th = (float)v / 6f * Tau + 0.45f;
                float jit = (H1(v * 6.7f + 3f) - 0.5f) * 0.10f;
                float ang = th + jit;
                for (int j = 0; j <= 30; j++)
                {
                    float rho = 0.16f + 0.024f * j;
                    int gx = (int)Math.Round(GridCx + (float)Math.Cos(ang) * RX * rho * k);
                    int gy = (int)Math.Round(GridCy + (float)Math.Sin(ang) * RY * rho * k);
                    float age = Frac(t * 0.85f - j * 0.055f + H1(v * 2.3f + 1f));
                    if (age >= 0.80f) continue;
                    int ci = age < 0.22f ? CiWhite : age < 0.45f ? CiYellow : age < 0.70f ? CiAmber : CiOrangeRed;
                    Blk(p, gx, gy, WC(pal, ci));
                }
            }
        }

        // ================= Tide：连波火浪一圈圈向外推 =================

        private void DrawTide(PxPainter p, uint[] pal, float t, float k)
        {
            for (int q = 0; q < 2; q++)
            {
                float rq = Frac(t / 1.25f + q * 0.5f);
                float rho = 0.30f + 0.62f * rq;
                int ci = rq < 0.33f ? CiLyel : (rq < 0.66f ? CiAmber : CiOrangeRed);
                for (int gy = 0; gy < GridH; gy++)
                    for (int gx = 0; gx < GridW; gx++)
                        if (OnRing(gx - GridCx, gy - GridCy, rho, k, 0.50f))
                            Blk(p, gx, gy, WC(pal, ci));
            }
        }

        // ================= Heart：心灯脉环（两道向外脉动环 + 盘心亮核） =================

        private void DrawHeart(PxPainter p, uint[] pal, float t, float k, bool hot)
        {
            float rq = Frac(t / 1.25f);
            for (int q = 0; q < 2; q++)
            {
                float r2 = Frac(rq + q * 0.5f);
                float rho = 0.22f + 0.64f * r2;
                int ci = r2 < 0.35f ? CiPale : (r2 < 0.7f ? CiLyel : CiOrangeRed);
                for (int gy = 0; gy < GridH; gy++)
                    for (int gx = 0; gx < GridW; gx++)
                        if (OnRing(gx - GridCx, gy - GridCy, rho, k, 0.50f))
                            Blk(p, gx, gy, WC(pal, ci));
            }
            if (hot)
            {
                for (int d = -1; d <= 1; d++)
                {
                    Blk(p, GridCx + d, GridCy, WC(pal, CiPale));
                    Blk(p, GridCx, GridCy + d, WC(pal, CiPale));
                }
            }
        }

        // ================= SkyRain：天火垂落（竖向火雨条） =================

        private void DrawSkyRain(PxPainter p, uint[] pal, float t, float k)
        {
            int n = 10;
            for (int i = 0; i < n; i++)
            {
                float ha = H1(Seed * 9 + i * 3.9f + 2f);
                float ph = H1(Seed * 4 + i * 2.1f + 6f);
                float age = Frac(t / 1.15f + ph);
                float laneX = (ha * 2f - 1f) * RX * 0.78f;
                float y = (GridCy - RY * 0.92f * k) + age * (RY * 1.45f * k);
                int len = 4 + (i % 3);
                int gx = (int)Math.Round(GridCx + laneX * k);
                for (int j = 0; j < len; j++)
                {
                    int gy = (int)Math.Round(y) - j;
                    if (gy < SkyClip) continue;
                    float u = (gx - GridCx) / (RX * k), v = (gy - GridCy) / (RY * k);
                    if (u * u + v * v > 0.97f * 0.97f) continue;
                    int ci = j == 0 ? CiWhite : (j == 1 ? CiLyel : (j == 2 ? CiAmber : CiOrangeRed));
                    Blk(p, gx, gy, WC(pal, ci));
                }
            }
        }

        // ================= Hidden：灰下伏火明灭 =================

        private void DrawHidden(PxPainter p, uint[] pal, float t, float k)
        {
            for (int i = 0; i < 10; i++)
            {
                float ha = H1(Seed * 6 + i * 2.7f + 1f);
                float hr = H1(Seed * 8 + i * 1.3f + 4f);
                float ph = H1(Seed * 2 + i * 3.7f + 9f);
                float ang = ha * Tau;
                float rho = 0.20f + 0.58f * hr;
                int gx = (int)Math.Round(GridCx + (float)Math.Cos(ang) * RX * rho * k);
                int gy = (int)Math.Round(GridCy + (float)Math.Sin(ang) * RY * rho * k);
                float age = Frac(t / 1.6f + ph);
                int ci = age < 0.18f ? CiWhite : age < 0.42f ? CiYellow : (age < 0.66f ? CiOrangeRed : CiVerm);
                Blk(p, gx, gy, WC(pal, ci));
                if (age < 0.30f) Blk(p, gx + 1, gy, WC(pal, age < 0.18f ? CiLyel : CiOrangeRed));
            }
        }

        // ================= Column：中央火柱 / 天柱（自盘心拔起，焰尖抖动） =================

        private void DrawColumn(PxPainter p, uint[] pal, float t, float k)
        {
            int tip = (int)Math.Round(20f * k) + (int)Math.Round(1.8f * Math.Sin(t * 9.1f) + 1.2f * Math.Sin(t * 13.7f + 1f));
            if (tip < 3) tip = 3;
            if (tip > 21) tip = 21;
            for (int j = 0; j < tip; j++)
            {
                int y = GridCy - 1 - j;
                float q = (float)j / tip;
                int w = q < 0.5f ? 5 : (q < 0.8f ? 3 : 1);
                if (q > 0.88f && (j & 1) == 0) continue;
                int x0 = GridCx - w / 2;
                for (int i = 0; i < w; i++)
                {
                    int x = x0 + i;
                    float d = Math.Abs(x - GridCx) / 2f;
                    float shim = 0.5f + 0.5f * (float)Math.Sin(t * 7.3f + j * 0.55f);
                    int ci;
                    if (d < 0.25f) ci = shim > 0.45f ? CiWhite : CiPale;
                    else if (d < 0.75f) ci = shim > 0.5f ? CiLyel : CiYellow;
                    else ci = shim > 0.5f ? CiAmber : CiOrangeRed;
                    Blk(p, x, y, WC(pal, ci));
                }
            }
            for (int dx = -3; dx <= 3; dx++)
                Blk(p, GridCx + dx, GridCy, WC(pal, Math.Abs(dx) >= 2 ? CiOrangeRed : CiAmber));
        }

        // ================= TopFlash：压顶白闪（天顶菱形亮斑） =================

        private void DrawTopFlash(PxPainter p, uint[] pal, float t)
        {
            const int cx = GridCx, cy = 15;
            float pulse = 0.5f + 0.5f * (float)Math.Sin(Tau * t * 1.5f);
            int r = (int)Math.Round(1.5f + 2.8f * pulse);
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                {
                    int m = Math.Abs(dx) + Math.Abs(dy);
                    if (m > r) continue;
                    if (cy + dy < SkyClip) continue;
                    int ci = m <= r - 3 ? CiWhite : (m <= r - 1 ? CiPale : CiLyel);
                    Blk(p, cx + dx, cy + dy, WC(pal, ci));
                }
        }

        // ================= Ripples：扩散冲击环波 =================

        private void DrawRipples(PxPainter p, uint[] pal, float t, float k)
        {
            for (int q = 0; q < 3; q++)
            {
                float rq = Frac(t / 1.6f + q / 3f);
                float rho = 0.20f + 0.72f * rq;
                int ci = rq < 0.35f ? CiLyel : (rq < 0.7f ? CiAmber : CiOrangeRed);
                for (int gy = 0; gy < GridH; gy++)
                    for (int gx = 0; gx < GridW; gx++)
                        if (OnRing(gx - GridCx, gy - GridCy, rho, k, 0.50f))
                            Blk(p, gx, gy, WC(pal, ci));
            }
        }

        // ================= WheelSpin：轮辐旋转（8 根亮辐绕轮毂转） =================

        private void DrawWheelSpin(PxPainter p, uint[] pal, float t, float k)
        {
            float baseAng = Tau * 0.55f * t;
            for (int i = 0; i < 8; i++)
            {
                float th = baseAng + (i + 0.5f) / 8f * Tau + 0.12f;
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                for (int j = 0; j < 22; j++)
                {
                    float rho = 0.35f + 0.0205f * j;
                    int gx = (int)Math.Round(GridCx + cs * RX * rho * k);
                    int gy = (int)Math.Round(GridCy + sn * RY * rho * k);
                    int ci = j >= 18 ? CiWhite : (j >= 11 ? CiPale : (j >= 5 ? CiLyel : CiAmber));
                    Blk(p, gx, gy, WC(pal, ci));
                }
            }
        }

        // ================= Pour：泻釜流光沿流道下泻 =================

        private void DrawPourFlow(PxPainter p, uint[] pal, float t, float k)
        {
            for (int b = 0; b < 5; b++)
            {
                float age = Frac(t / 1.15f + b / 5f);
                float sx = -0.80f + 1.6f * age;
                float sy = -0.62f + 1.24f * age;
                if (sx * sx + sy * sy > 0.86f * 0.86f) continue;
                int gx = (int)Math.Round(GridCx + sx * RX * k);
                int gy = (int)Math.Round(GridCy + sy * RY * k);
                int ci = age < 0.35f ? CiWhite : (age < 0.65f ? CiLyel : CiAmber);
                int ci2 = age < 0.35f ? CiPale : CiLyel;
                Blk(p, gx, gy, WC(pal, ci));
                Blk(p, gx + 1, gy, WC(pal, ci2));
                Blk(p, gx, gy + 1, WC(pal, ci2));
                Blk(p, gx + 1, gy + 1, WC(pal, ci));
            }
        }

        // ================= FeatherDrift：凤羽飘焰（2×2 小羽片） =================

        private void DrawFeatherDrift(PxPainter p, uint[] pal, float t, float k)
        {
            for (int i = 0; i < 10; i++)
            {
                float ha = H1(Seed * 13 + i * 2.9f + 1f);
                float hr = H1(Seed * 17 + i * 1.7f + 7f);
                float ph = H1(Seed * 19 + i * 4.3f + 2f);
                float age = Frac(t / 1.6f + ph);
                float ang = ha * Tau;
                float rho = 0.30f + 0.55f * hr;
                float bx = (float)Math.Cos(ang) * RX * rho;
                float by = (float)Math.Sin(ang) * RY * rho;
                float rise = 10f + 8f * H1(Seed * 23 + i * 1.3f + 5f);
                float sway = 1.6f * (float)Math.Sin(t * 2.2f + i);
                int gx = (int)Math.Round(GridCx + (bx + sway) * k);
                int gy = (int)Math.Round(GridCy + (by - rise * age) * k);
                if (gy < SkyClip) continue;
                int ci = age < 0.25f ? CiLyel : (age < 0.55f ? CiAmber : CiOrangeRed);
                Blk(p, gx, gy, WC(pal, ci));
                Blk(p, gx + 1, gy, WC(pal, ci));
                Blk(p, gx, gy + 1, WC(pal, age < 0.5f ? CiAmber : CiVerm));
            }
        }

        // ================= Spiral：热涡旋臂旋转（3 臂） =================

        private void DrawSpiral(PxPainter p, uint[] pal, float t, float k)
        {
            for (int arm = 0; arm < 3; arm++)
            {
                for (int n = 0; n <= 46; n++)
                {
                    float rho = 0.18f + 0.64f * n / 46f;
                    float ang = Tau * 0.6f * t + arm * Tau / 3f + 4.2f * rho;
                    int gx = (int)Math.Round(GridCx + (float)Math.Cos(ang) * RX * rho * k);
                    int gy = (int)Math.Round(GridCy + (float)Math.Sin(ang) * RY * rho * k);
                    int ci = n >= 40 ? CiWhite : (n >= 28 ? CiLyel : (n >= 15 ? CiAmber : CiOrangeRed));
                    Blk(p, gx, gy, WC(pal, ci));
                    int gx2 = (int)Math.Round(GridCx + (float)Math.Cos(ang + 0.055f) * RX * rho * k);
                    int gy2 = (int)Math.Round(GridCy + (float)Math.Sin(ang + 0.055f) * RY * rho * k);
                    Blk(p, gx2, gy2, WC(pal, ci));
                }
            }
        }

        // ================= Pillars：四柱 / 八柱（3 格宽 / 2 格宽亮柱向上拔起 + 顶帽焰尖） =================

        private void DrawPillars(PxPainter p, uint[] pal, float t, float k, bool hot, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float th = n == 4 ? Pi * 0.25f + i * Pi * 0.5f : (i + 0.5f) / n * Tau - Pi;
                int px = (int)Math.Round(GridCx + (float)Math.Cos(th) * RX * 0.97f * k);
                int py = (int)Math.Round(GridCy + (float)Math.Sin(th) * RY * 0.97f * k) - 1;
                int h = n == 4 ? (int)Math.Round(12f * k) : (int)Math.Round(6f * k);
                if (h < 2) h = 2;
                int wid = n == 4 ? 3 : 2;
                for (int j = 0; j < h; j++)
                {
                    int y = py - j;
                    int ci = j >= h - 3 ? CiLyel : CiAmber;
                    const int edge = CiOrangeRed;
                    for (int w = 0; w < wid; w++)
                    {
                        int x = px - wid / 2 + w;
                        Blk(p, x, y, WC(pal, (w == 0 || w == wid - 1) ? edge : ci));
                    }
                }
                int ty = py - h;
                int capW = n == 4 ? 5 : 3;
                for (int w = -capW / 2; w <= capW / 2; w++)
                    Blk(p, px + w, ty, WC(pal, Math.Abs(w) == capW / 2 ? CiOrangeRed : CiPale));
                Blk(p, px, ty - 1, WC(pal, ((int)(t * 9f + i) & 1) == 0 ? CiWhite : CiLyel));
            }
        }

        // ================= LightRain：万炎归雨（光雨自四方向内坠落） =================

        private void DrawLightRain(PxPainter p, uint[] pal, float t, float k)
        {
            for (int i = 0; i < 16; i++)
            {
                float ha = H1(Seed * 7 + i * 3.3f + 2f);
                float ph = H1(Seed * 5 + i * 2.1f + 8f);
                float age = Frac(t / 1.25f + ph);
                float ang = ha * Tau;
                float rho = 0.86f - 0.66f * age;
                int gx = (int)Math.Round(GridCx + (float)Math.Cos(ang) * RX * rho * k);
                int gy = (int)Math.Round(GridCy + (float)Math.Sin(ang) * RY * rho * k);
                if (gy < SkyClip) continue;
                int ci = age < 0.25f ? CiWhite : (age < 0.55f ? CiLyel : (age < 0.8f ? CiPale : CiYellow));
                Blk(p, gx, gy, WC(pal, ci));
                int gx2 = (int)Math.Round(GridCx + (float)Math.Cos(ang) * RX * (rho + 0.045f) * k);
                int gy2 = (int)Math.Round(GridCy + (float)Math.Sin(ang) * RY * (rho + 0.045f) * k);
                Blk(p, gx2, gy2, WC(pal, age < 0.4f ? CiLyel : CiAmber));
            }
        }

        // ================= Bow：万火俯首（内场 8 撮小火向内倾伏） =================

        private void DrawBow(PxPainter p, uint[] pal, float t, float k, bool hot)
        {
            for (int i = 0; i < 8; i++)
            {
                float th = (float)i / 8f * Tau + 0.20f + 0.15f * (float)Math.Sin(t * 1.3f + i);
                float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
                int bx = (int)Math.Round(GridCx + cs * RX * 0.80f * k);
                int by = (int)Math.Round(GridCy + sn * RY * 0.80f * k);
                const int baseCi = CiAmber;
                Blk(p, bx, by, WC(pal, baseCi));
                Blk(p, bx + 1, by, WC(pal, baseCi));
                Blk(p, (int)Math.Round(GridCx + cs * RX * 0.73f * k), (int)Math.Round(GridCy + sn * RY * 0.73f * k), WC(pal, CiLyel));
                Blk(p, (int)Math.Round(GridCx + cs * RX * 0.68f * k), (int)Math.Round(GridCy + sn * RY * 0.68f * k), WC(pal, CiPale));
            }
        }
    }
}