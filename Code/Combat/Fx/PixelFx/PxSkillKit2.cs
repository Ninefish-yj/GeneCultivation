using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>其余 126 条超能 · 技巧像素特效母题库（第二册：牢/链/束/波/身法/天降/回复/标记/啸/旋/召唤/墙/冠）。</summary>
    internal static partial class PxSkillKit
    {
        private static void Pillar(PxPainter p, float x, float h, float w, uint col, uint hi, float a, bool top)
        {
            if (a <= 0.02f || h < 2f) return;
            int n = (int)Math.Ceiling(h);
            for (int i = 0; i <= n; i++)
            {
                float q = i / Math.Max(1f, h);
                float wob = (float)Math.Sin(q * 7f + x * 0.3f) * 0.8f * q;
                uint c = q > 0.72f ? hi : col;
                p.Dot(x + wob, -q * h, c, 0.85f * a);
                if (w >= 2.2f) p.Dot(x + wob + 1f, -q * h, c, 0.55f * a);
                if (w >= 3.4f) p.Dot(x + wob - 1f, -q * h, col, 0.55f * a);
            }
            if (top) { p.Glow(x, -h, 4f, hi, 0.4f * a); p.Dot(x, -h, hi, a); }
        }

        // ======================= 8. Cage 牢笼 =======================

        private static void BackCage(PxPainter p, PxSkillRecipe r, float t)
        {
            float k = FieldK(r, t);
            if (k <= 0.02f) return;
            float R = r.Radius;
            p.Ellipse(0f, 0.5f, R * 0.85f * k, R * 0.30f * k, r.Pal[6], 0.45f * k);
            PxStick.Ring(p, 0f, 0f, R * 0.86f * k, R * 0.30f * k, 2.4f, r.Pal[4], 0.7f * k, 0.10f, t * 0.4f, 0);
        }

        private static void DrawCage(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float k = FieldK(r, t);
            if (k <= 0.02f) return;
            float rise = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, 0.04f, hit));
            float h = R * 1.25f * rise;
            float cy = -R * 0.55f;

            float[] ax = new float[8];
            float[] ay = new float[8];
            int n = r.Variant == 1 ? 6 : 4;
            for (int i = 0; i < n; i++)
            {
                float ang = Tau * (i + 0.5f) / n;
                ax[i] = (float)Math.Cos(ang) * R * 0.80f;
                ay[i] = (float)Math.Sin(ang) * R * 0.28f;
            }

            if (r.Variant == 2)
            {
                // 穹顶网格
                for (int i = 1; i < 5; i++)
                {
                    float q = i / 5f;
                    float xr = R * (0.20f + 0.62f * q);
                    PxStick.Arc(p, 0f, 0f, xr, (float)Math.PI, Tau, r.Pal[3], 0.7f * k, R * 1.15f / Math.Max(1f, xr), 1.6f);
                    PxStick.Arc(p, 0f, 0f, xr, (float)Math.PI, Tau, r.Pal[2], 0.7f * k, R * 1.15f / Math.Max(1f, xr), 1f);
                }
                for (int i = 1; i <= 3; i++)
                {
                    float yy = -h * i / 3.2f;
                    float rr = R * 0.86f * (float)Math.Sqrt(Math.Max(0.05f, 1f - (yy / (h * 1.05f)) * (yy / (h * 1.05f))));
                    PxStick.Ring(p, 0f, yy, Math.Max(3f, rr), Math.Max(1.4f, rr * 0.28f), 1.8f, i == 3 ? r.Pal[1] : r.Pal[3], 0.75f * k, 0f, 0f, 0);
                }
            }
            else if (r.Variant == 3)
            {
                // 锁链柱
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * R * 0.62f;
                    for (int j = 0; j < 12; j++)
                    {
                        float q = j / 11f;
                        float yy = -q * h;
                        float xx = x + (float)Math.Sin(q * 9f + t * 2f + side) * 3f;
                        p.Dot(xx, yy, j % 2 == 0 ? r.Pal[1] : r.Pal[3], 0.85f * k);
                    }
                    p.Glow(x, -h * 0.6f, 6f, r.Pal[3], 0.25f * k);
                }
                PxStick.Ring(p, 0f, -h * 0.55f, R * 0.62f, R * 0.20f, 2f, r.Pal[2], 0.6f * k, 0.22f, t, 0);
            }
            else if (r.Variant == 4)
            {
                // 收拢火墙/环
                float close = PxMath.Lerp(1f, 0.52f, PxStick.EaseT(PxStick.Ease.InOut, PxMath.Seg(t, 0.08f, Math.Min(r.Dur * 0.8f, r.Dur - 0.1f))));
                float rr = R * close;
                PxStick.Ring(p, 0f, 0f, rr, rr * 0.34f, 3f, r.Pal[1], 0.85f * k, 0.10f, t * 0.7f, 0);
                FieldFlames(p, r, t, k, rr * 0.9f, rr * 0.30f, 10);
                FieldFlames(p, r, t, k, rr * 0.55f, rr * 0.18f, 5);
            }
            else if (r.Variant == 5)
            {
                // 四角火柱 + 横梁
                for (int i = 0; i < 4; i++)
                    Pillar(p, ax[i], h * (i < 2 ? 1f : 0.92f), 3.4f, r.Pal[4], r.Pal[1], k, true);
                for (int i = 0; i < 2; i++)
                {
                    float q = i == 0 ? 0.45f : 1f;
                    p.Line(ax[i], -h * q, ax[i + 2], -h * q, r.Pal[2], 0.6f * k);
                    p.Line(ax[i], -h * q - 0.8f, ax[i + 2], -h * q - 0.8f, r.Pal[4], 0.5f * k);
                }
                p.Glow(0f, -h, R * 0.3f, r.Pal[3], 0.2f * k);
            }
            else
            {
                // 2~6 根火柱围圈 + 顶环
                for (int i = 0; i < n; i++)
                    Pillar(p, ax[i], h * (0.88f + 0.12f * PxStick.H(r.Seed, i, 9)), 3.0f, r.Pal[4], r.Pal[1], k, true);
                PxStick.Ring(p, 0f, -h * 0.95f, R * 0.80f, R * 0.28f, 2.2f, r.Pal[2], 0.75f * k, 0.14f, t * 0.6f, 0);
                PxStick.Ring(p, 0f, -h * 0.45f, R * 0.84f, R * 0.29f, 1.4f, r.Pal[4], 0.45f * k, 0f, 0f, 0);
            }

            // 中心热光与命中闪
            p.Ellipse(0f, cy, R * 0.45f, R * 0.58f, r.Pal[4], 0.18f * k);
            PxStick.Impact(p, 0f, cy, t, hit, R * 0.34f, 0.95f, r.Pal[0], r.Pal[2], r.Pal[1], r.Seed + 43, 8, 0.18f);
            for (int i = 0; i < 8; i++)
            {
                float cyc = PxMath.Wrap(t / (0.8f + 0.4f * PxStick.H(r.Seed, i, 51)) + PxStick.H(r.Seed, i, 52), 1f);
                float kk = (1f - cyc) * k;
                if (kk <= 0.04f) continue;
                float ang = Tau * PxStick.H(r.Seed, i, 53);
                PxEmberBrush.Ember(p, (float)Math.Cos(ang) * R * 0.5f, (float)Math.Sin(ang) * R * 0.18f - cyc * R,
                    kk, 1f, r.Spark, 0.3f);
            }
        }

        // ======================= 9. Chain 连锁/蛇形 =======================

        private static void ZigLine(PxPainter p, float x0, float y0, float x1, float y1, int steps, int seed, float t,
            float headQ, uint hot, uint mid, uint dim, float a)
        {
            float px = x0, py = y0;
            int n = Math.Max(3, steps);
            for (int i = 1; i <= n; i++)
            {
                float q = i / (float)n;
                if (q > headQ) break;
                float jx = PxStick.HS(seed, i, 3) * 7f;
                float jy = PxStick.HS(seed, i, 5) * 9f;
                float nx = PxMath.Lerp(x0, x1, q) + (i < n ? jx : 0f);
                float ny = PxMath.Lerp(y0, y1, q) + (i < n ? jy : 0f);
                p.Line(px, py, nx, ny, mid, 0.85f * a);
                p.Line(px, py - 0.8f, nx, ny - 0.8f, hot, 0.9f * a);
                p.Line(px, py + 0.8f, nx, ny + 0.8f, dim, 0.7f * a);
                p.GlowLine(px, py, nx, ny, 2.6f, hot, 0.22f * a);
                px = nx; py = ny;
            }
            if (headQ > 0.02f && headQ < 1.02f)
            {
                p.Glow(px, py, 5f, hot, 0.5f * a);
                p.Dot(px, py, PxColor.White, a);
            }
        }

        private static void DrawChain(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float y = -R * 0.46f;
            float st = Math.Max(0.04f, hit - 0.28f);
            float q = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, st, hit));
            float post = 1f - PxMath.Seg(t, hit + 0.03f, hit + 0.30f);

            PxStick.Shake(t, hit, 0.18f, 2.2f, r.Seed + 21, out float shx, out float shy);
            y += shy;

            switch (r.Variant)
            {
                case 0: // 折线连锁：左→中→右上
                    ZigLine(p, -R * 0.9f, y, 0f, y + 2f, 9, r.Seed + 3, t, q, r.Pal[1], r.Pal[3], r.Pal[5], post * fade);
                    if (t > hit - 0.04f)
                    {
                        float q2 = PxMath.Seg(t, hit - 0.04f, hit + 0.12f);
                        ZigLine(p, 0f, y + 2f, R * 0.50f, y - R * 0.22f, 6, r.Seed + 13, t, q2, r.Pal[1], r.Pal[3], r.Pal[5], post * fade);
                    }
                    break;
                case 1: // 蛇形缎带
                    for (int i = 0; i < 26; i++)
                    {
                        float u = i / 25f;
                        if (u > q) break;
                        float xx = PxMath.Lerp(-R * 1.0f, 0f, u);
                        float yy = y + (float)Math.Sin(u * 14f - t * 12f) * R * 0.16f * (0.4f + 0.6f * u);
                        p.Dot(xx, yy, u > 0.55f ? r.Pal[0] : r.Pal[2], 0.9f * post * fade);
                        p.Dot(xx, yy + 1f, r.Pal[4], 0.8f * post * fade);
                        if (i % 3 == 0) p.Glow(xx, yy, 2.8f, r.Pal[3], 0.25f * post * fade);
                    }
                    break;
                case 2: // 缠身收束
                    for (int i = 0; i < 3; i++)
                    {
                        float rr = R * (0.65f - i * 0.14f) * (0.7f + 0.3f * q);
                        PxStick.Ring(p, 0f, y + (i - 1) * R * 0.16f, rr, rr * 0.34f, 2.2f, i == 0 ? r.Pal[1] : r.Pal[3],
                            0.8f * q * post * fade, 0.18f, t * (1.2f + i * 0.4f) * (i % 2 == 0 ? 1f : -1f), 0);
                    }
                    ZigLine(p, -R * 0.95f, y, R * 0.1f, y, 8, r.Seed + 5, t, q, r.Pal[1], r.Pal[3], r.Pal[5], post * fade);
                    break;
                case 3: // 多目标三连跳
                    ZigLine(p, -R * 0.9f, y, -R * 0.25f, y - R * 0.2f, 6, r.Seed + 3, t, PxMath.Seg(t, st, hit - 0.1f), r.Pal[1], r.Pal[3], r.Pal[5], post * fade);
                    ZigLine(p, -R * 0.25f, y - R * 0.2f, R * 0.3f, y + 4f, 6, r.Seed + 9, t, PxMath.Seg(t, hit - 0.12f, hit), r.Pal[1], r.Pal[3], r.Pal[5], post * fade);
                    ZigLine(p, R * 0.3f, y + 4f, R * 0.55f, y - R * 0.36f, 5, r.Seed + 15, t, PxMath.Seg(t, hit - 0.02f, hit + 0.14f), r.Pal[1], r.Pal[3], r.Pal[5], post * fade);
                    break;
                case 4: // 长鞭甩击
                    if (q > 0f)
                    {
                        float a0 = 2.35f, a1 = 0.45f;
                        float head = PxMath.Lerp(a0, a1, q);
                        PxStick.Arc(p, R * 0.15f, -R * 1.15f, R * 1.15f, a0, head, r.Pal[1], 0.9f * post * fade, 0.86f, 2.4f);
                        PxStick.Arc(p, R * 0.15f, -R * 1.15f, R * 1.15f - 2f, a0, head, r.Pal[3], 0.7f * post * fade, 0.86f, 1.4f);
                        float hx = R * 0.15f + (float)Math.Cos(head) * R * 1.15f;
                        float hy = -R * 1.15f + (float)Math.Sin(head) * R * 1.15f * 0.86f;
                        p.Glow(hx, hy, 5f, r.Pal[1], 0.5f * post * fade);
                    }
                    break;
                default: // 巨口合拢
                    {
                        float gap = PxMath.Lerp(0.55f, 0.06f, q);
                        PxStick.Crescent(p, 0f, y - R * 0.10f, R * 0.82f, -gap - 1.15f, -gap - 0.15f, R * 0.22f, 0.9f, r.Pal[0], r.Pal[2], r.Pal[5], 0.9f * post * fade, 2, 0.1f, 0.5f);
                        PxStick.Crescent(p, 0f, y + R * 0.14f, R * 0.78f, gap + 0.15f, gap + 1.15f, R * 0.22f, 0.9f, r.Pal[0], r.Pal[2], r.Pal[5], 0.9f * post * fade, 2, 0.1f, 0.5f);
                        for (int i = -1; i <= 1; i++)
                            p.Line(i * R * 0.16f, y - R * 0.06f, i * R * 0.16f, y + 2f, r.Pal[1], 0.8f * q * post);
                    }
                    break;
            }

            HitBurst(p, r, t, 0f, y, R * 0.36f, 0.88f, 0.20f);
            SparkFan(p, r, t, 0f, y, -2.6f, 0.6f, 12, 30f, 110f, 260f, 0.55f);
            Residue(p, r, t, 0f, y, R * 0.7f, fade);
        }

        // ======================= 10. Beam 光束/喷射 =======================

        private static void DrawBeam(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float cy = -R * 0.46f;
            float x0 = -R * 1.05f;
            float t0 = Math.Max(0.03f, hit - 0.30f);
            float tEnd = Math.Min(r.Dur - 0.12f, hit + 0.75f);
            float grow = PxStick.EaseT(PxStick.Ease.Snap, PxMath.Seg(t, t0, hit));
            float sustain = 1f - PxMath.Smooth(tEnd - 0.28f, tEnd, t);
            float k = grow * sustain * fade;

            PxStick.Shake(t, hit, 0.2f, 2.2f, r.Seed + 21, out float shx, out float shy);
            cy += shy;

            // 蓄气：源点收束
            float ch = PxMath.Smooth(0f, t0, t) * (1f - PxMath.Seg(t, hit - 0.02f, hit + 0.1f));
            if (ch > 0.02f)
            {
                p.Glow(x0, cy, 6f + 4f * ch, r.Pal[2], 0.45f * ch);
                PxStick.Rays(p, x0, cy, 4f, 12f, 6, -0.5f, 0.5f, r.Seed + 5, r.Pal[2], 0.5f * ch, 1f, 0.3f);
            }
            if (k > 0.02f)
            {
                float xe = PxMath.Lerp(x0, R * 0.08f, grow);
                float tilt = r.Tilt * PxStick.Deg;
                switch (r.Variant)
                {
                    case 1: // 锥形喷射
                        for (int i = 0; i < 11; i++)
                        {
                            float a = tilt + PxStick.HS(r.Seed, i, 3) * r.Spread * 0.5f;
                            float len = (xe - x0) * (0.65f + 0.35f * PxStick.H(r.Seed, i, 5));
                            float ex = x0 + (float)Math.Cos(a) * len;
                            float ey = cy + (float)Math.Sin(a) * len;
                            p.Line(x0, cy, ex, ey, i % 3 == 0 ? r.Pal[1] : r.Pal[3], 0.7f * k);
                            if (i % 2 == 0) p.GlowLine(x0, cy, ex, ey, 2.4f, r.Pal[2], 0.22f * k);
                        }
                        break;
                    case 2: // 扫射
                        {
                            float sw = (float)Math.Sin(t * 4.5f + r.Seed) * r.Spread;
                            float ex = xe, ey = cy + (float)Math.Tan(sw) * (ex - x0);
                            p.Line(x0, cy, ex, ey, r.Pal[3], 0.85f * k);
                            p.Line(x0, cy - 0.8f, ex, ey - 0.8f, r.Pal[1], 0.9f * k);
                            p.Line(x0, cy + 0.8f, ex, ey + 0.8f, r.Pal[1], 0.9f * k);
                            p.Glow(xe, ey, 6f, r.Pal[1], 0.45f * k);
                            break;
                        }
                    case 3: // 双叉
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float oy = s * R * 0.16f;
                            p.Line(x0, cy + oy, xe, cy + oy + (float)Math.Sin(t * 6f + s) * 1.6f, r.Pal[1], 0.9f * k);
                            p.GlowLine(x0, cy + oy, xe, cy + oy, 3f, r.Pal[2], 0.3f * k);
                        }
                        break;
                    case 4: // 洪流（粗束）
                        for (int i = -2; i <= 2; i++)
                        {
                            float oy = i * R * 0.07f;
                            float wob = (float)Math.Sin(t * 13f + i * 1.7f) * 2.2f;
                            p.Line(x0, cy + oy + wob, xe, cy + oy * 0.4f + wob * 0.6f, i == 0 ? r.Pal[0] : r.Pal[3], 0.8f * k);
                        }
                        p.GlowLine(x0, cy, xe, cy, R * 0.16f, r.Pal[2], 0.34f * k);
                        break;
                    case 5: // 炉喉：大锥 + 余烬
                        for (int i = 0; i < 9; i++)
                        {
                            float u = i / 8f;
                            float xx = PxMath.Lerp(x0, xe, u);
                            float yy = cy + ((float)Math.Sin(t * 9f + i * 2.1f) * r.Spread * 0.5f) * (0.2f + 0.8f * u) * R * 0.5f;
                            p.Disc(xx, yy, R * (0.08f + 0.22f * u), i % 2 == 0 ? r.Pal[2] : r.Pal[3], 0.55f * k);
                            p.Dot(xx, yy, r.Pal[0], 0.8f * k);
                        }
                        p.Glow(xe, cy, R * 0.25f, r.Pal[1], 0.4f * k);
                        break;
                    default: // 细束
                        p.Line(x0, cy, xe, cy + tilt * (xe - x0) * 0.5f, r.Pal[3], 0.85f * k);
                        p.Line(x0, cy - 0.7f, xe, cy - 0.7f, r.Pal[1], 0.95f * k);
                        p.Line(x0, cy + 0.7f, xe, cy + 0.7f, r.Pal[1], 0.95f * k);
                        p.Line(x0, cy, xe, cy, r.Pal[0], 0.9f * k);
                        p.GlowLine(x0, cy, xe, cy, 3.2f, r.Pal[2], 0.32f * k);
                        break;
                }
                PxStick.SpeedLines(p, (x0 + xe) * 0.5f, cy, 1f, 0f, R * 0.9f, R * 0.5f, 6, r.Seed + 33, r.Pal[3], 0.45f * k);
            }

            HitBurst(p, r, t, 0f, cy, R * 0.42f, 0.9f, 0.20f);
            SparkFan(p, r, t, 0f, cy, -1.9f, 0.8f, 16, 40f, 140f, 240f, 0.55f, 1f);
            Residue(p, r, t, 0f, cy + 4f, R * 0.6f, fade);
        }

        // ======================= 11. Wave 冲击波 =======================

        private static void DrawWave(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float cy = -R * (r.Variant == 5 ? 0.66f : 0.40f);

            PxStick.Shake(t, hit, 0.2f, 2.6f, r.Seed + 21, out float shx, out float shy);
            cy += shy;

            if (r.Variant == 2)
            {
                // 地面波纹扩散
                for (int i = 0; i < 3; i++)
                {
                    float q = PxMath.Wrap(PxMath.Seg(t, 0.04f + i * 0.10f, 0.04f + i * 0.10f + 0.75f), 1f);
                    if (t < 0.04f + i * 0.10f) continue;
                    float rr = R * (0.22f + 0.8f * PxStick.EaseT(PxStick.Ease.Out, q));
                    PxStick.Ring(p, 0f, 0f, rr, rr * 0.34f, 2.4f, i == 0 ? r.Pal[1] : r.Pal[3],
                        (1f - q) * 0.8f * fade, 0.14f, i * 0.8f, 0);
                }
            }
            else if (r.Variant == 3)
            {
                // 热浪层叠上升
                for (int i = 0; i < 3; i++)
                {
                    float q = PxMath.Wrap(PxMath.Seg(t, 0.04f + i * 0.12f, 0.04f + i * 0.12f + 0.8f), 1f);
                    if (t < 0.04f + i * 0.12f) continue;
                    float yy = -R * 0.15f - q * R * 0.9f;
                    float ww = R * (0.9f - 0.4f * q);
                    p.Line(-ww * 0.5f, yy, ww * 0.5f, yy + (float)Math.Sin(t * 8f + i) * 2f, r.Pal[2], (1f - q) * 0.75f * fade);
                    p.Line(-ww * 0.35f, yy - 2f, ww * 0.35f, yy - 2f, r.Pal[4], (1f - q) * 0.6f * fade);
                }
            }
            else
            {
                int waves = r.Variant == 1 ? 3 : r.Variant == 4 ? 2 : 1;
                float sy = r.Variant == 5 ? 1.32f : 1.05f;
                for (int i = 0; i < waves; i++)
                {
                    float d = i * 0.085f;
                    float st = Math.Max(0.03f, hit - 0.22f) + d;
                    float en = hit + 0.06f + d;
                    if (t < st) continue;
                    float q = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, st, en));
                    float post = 1f - PxMath.Seg(t, en, en + 0.30f);
                    if (post <= 0.01f) continue;
                    float cx = -R * 0.65f + q * R * 0.85f + shx;
                    float cyy = cy - i * 3f + shy;
                    float rad = R * (0.78f + 0.12f * q) * (1f - i * 0.08f);
                    PxStick.Crescent(p, cx, cyy, rad, -1.0f, 1.0f, R * (0.20f - i * 0.02f), sy,
                        r.Pal[0], r.Pal[2], r.Pal[5], 0.9f * post * fade, 2, 0.09f, 0.55f);
                }
                if (r.Variant == 4)
                {
                    PxStick.SpeedLines(p, 0f, cy, 1f, 0f, R * 1.0f, R * 0.8f, 9, r.Seed + 33, r.Pal[3], 0.5f * (1f - PxMath.Seg(t, hit, hit + 0.25f)));
                    PxBrushGust.DustRing(p, 0f, 0f, R * 0.8f, R * 0.25f, r.Seed + 71, 0.7f * (1f - PxMath.Seg(t, hit, hit + 0.5f)), new[] { r.Pal[3], r.Pal[4], r.Pal[5] });
                }
            }

            HitBurst(p, r, t, R * 0.15f + shx, cy + shy, R * 0.36f, 0.82f, 0.20f);
            SparkFan(p, r, t, R * 0.15f, cy, -1.2f, 0.9f, 14, 30f, 110f, 260f, 0.55f);
            Residue(p, r, t, R * 0.1f, cy + 4f, R * 0.8f, fade);
        }

        // ======================= 12. Dash 位移/残影 =======================

        private static void DrawDash(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float dir = r.Alt ? -1f : 1f;
            float tilt = r.Tilt * PxStick.Deg;
            float dx = (float)Math.Cos(tilt) * dir, dy = (float)Math.Sin(tilt);
            if (r.Variant == 3) { dx = 0f; dy = 1f; }
            float span = R * 1.15f;
            if (r.Variant == 3) span = Math.Min(span, Math.Max(14f, r.H - r.Oy - 6f));

            // 起手尘环
            float q0 = PxMath.Seg(t, 0f, Math.Min(0.25f, hit));
            PxStick.Ring(p, -dx * span * 0.5f, 0f, R * (0.25f + 0.4f * q0), R * (0.10f + 0.16f * q0), 1.8f, r.Pal[3],
                (1f - q0) * 0.6f * fade, 0.2f, 0f, 0);

            // 发力瞬间 → 到位：残影拉丝（3~4 条，配合 SpeedLines）
            float u = PxStick.EaseT(PxStick.Ease.Snap, PxMath.Seg(t, Math.Max(0.04f, hit - 0.16f), hit));
            float after = 1f - PxMath.Seg(t, hit + 0.04f, hit + 0.32f);
            if (u > 0f && after > 0.01f)
            {
                int streaks = 3 + (r.Count & 1);
                for (int i = 0; i < streaks; i++)
                {
                    float off = (i - (streaks - 1) * 0.5f) * R * 0.16f;
                    float px = -dx * span * 0.55f;
                    float py = -R * 0.42f + dy * off * 0.6f - off * 0.4f;
                    float len = span * (0.55f + 0.45f * u);
                    float ex = px + dx * len, ey = py + dy * len;
                    p.Line(px, py, ex, ey, r.Pal[4], 0.65f * after * fade);
                    p.Line(px, py - 0.7f, ex, ey - 0.7f, r.Pal[2], 0.85f * after * fade);
                    p.Line(px, py + 0.7f, ex, ey + 0.7f, r.Pal[2], 0.85f * after * fade);
                    p.GlowLine(px, py, ex, ey, 2.8f, r.Pal[2], 0.24f * after * fade);
                }
                PxStick.SpeedLines(p, 0f, -R * 0.42f, dx, dy, span * 1.1f, R * 0.9f, 9, r.Seed + 33, r.Pal[3], 0.55f * after * fade);
            }

            // 到位冲击（落点）
            PxStick.Shake(t, hit, 0.18f, 2.0f, r.Seed + 21, out float shx, out float shy);
            HitBurst(p, r, t, dx * span * 0.45f + shx, -R * 0.34f + dy * span * 0.25f + shy, R * 0.32f, 0.82f, 0.20f);
            PxStick.Ring(p, dx * span * 0.45f, 0f, R * 0.45f, R * 0.16f, 2f, r.Pal[2],
                0.65f * (1f - PxMath.Seg(t, hit, hit + 0.34f)) * PxMath.Seg(t, hit, hit + 0.04f), 0f, 0f, 0);
            PxBrushGust.DustRing(p, dx * span * 0.45f, 0f, R * 0.42f, R * 0.14f, r.Seed + 71,
                0.65f * (1f - PxMath.Seg(t, hit, hit + 0.5f)), new[] { r.Pal[3], r.Pal[4], r.Pal[5] });
            SparkFan(p, r, t, dx * span * 0.45f, -R * 0.4f, -2.8f, 0.4f, 8, 20f, 70f, 200f, 0.45f);
            Residue(p, r, t, 0f, -6f, R * 0.7f, fade);
        }

        // ======================= 13. Rain 天降 =======================

        private static void BackRain(PxPainter p, PxSkillRecipe r, float t)
        {
            float hit = HitT(r);
            if (t < hit - 0.1f) return;
            float k = 1f - PxMath.Seg(t, hit + 0.1f, Math.Min(r.Dur, hit + 1.3f));
            if (k <= 0.02f) return;
            PxCharBrush.Patch(p, 0f, 1f, Math.Min(34f, r.Radius * 0.75f), Math.Min(9f, r.Radius * 0.22f), r.Seed + 91,
                r.Pal[5], r.Pal[6], r.Pal[3], k * 0.75f);
        }

        private static void DrawRain(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float top = -r.H * 0.58f;
            int drops = r.Variant == 0 ? 5 : r.Variant == 3 ? 18 : r.Variant == 4 ? 12 : r.Variant == 1 ? 8 : 10;
            float spanX = R * 0.82f;
            float fallDur = Math.Max(0.22f, hit * 0.72f);

            PxStick.Shake(t, hit, 0.24f, 2.6f, r.Seed + 21, out float shx, out float shy);

            if (r.Variant == 2 || r.Variant == 5)
            {
                // 天柱：自高处直落地面
                float q = PxStick.EaseT(PxStick.Ease.Snap, PxMath.Seg(t, Math.Max(0.04f, hit - 0.26f), hit));
                float post = 1f - PxMath.Seg(t, hit + 0.10f, hit + (r.Variant == 5 ? 0.85f : 0.55f));
                if (q > 0f && post > 0.01f)
                {
                    float wd = R * (r.Variant == 5 ? 0.30f : 0.17f) * (0.6f + 0.4f * q);
                    float yy = PxMath.Lerp(top, -R * 0.25f, q);
                    p.GlowLine(0f, top, 0f, yy, wd * 1.4f, r.Pal[2], 0.42f * post);
                    p.Rect(-wd, top, wd * 2f, yy - top, r.Pal[4], 0.8f * post);
                    p.Rect(-wd * 0.55f, top, wd * 1.1f, yy - top, r.Pal[2], 0.85f * post);
                    p.Rect(-wd * 0.22f, top, wd * 0.44f, yy - top, r.Pal[0], 0.9f * post);
                    for (int i = 0; i < 8; i++)
                    {
                        float yy2 = top + (yy - top) * ((i + PxStick.H(r.Seed, i, 3)) / 8f);
                        float ox = PxStick.HS(r.Seed, i, 5) * wd * 1.5f;
                        p.Dot(ox, yy2, r.Pal[1], 0.8f * post);
                    }
                }
                if (r.Variant == 5)
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float qq = PxMath.Seg(t, Math.Max(0.04f, hit - 0.12f), hit + 0.04f);
                        if (qq <= 0f) continue;
                        float xx = s * R * 0.58f;
                        float yy = PxMath.Lerp(top, -4f, qq);
                        p.Line(xx, top, xx, yy, r.Pal[3], 0.75f * fade);
                        p.Line(xx - 0.8f, top, xx - 0.8f, yy, r.Pal[1], 0.85f * fade);
                        p.Line(xx + 0.8f, top, xx + 0.8f, yy, r.Pal[1], 0.85f * fade);
                    }
                }
            }
            else
            {
                for (int i = 0; i < drops; i++)
                {
                    float h1 = PxStick.H(r.Seed, i, 11);
                    float h2 = PxStick.H(r.Seed, i, 12);
                    float x = (h1 - 0.5f) * 2f * spanX;
                    float st = 0.04f + h2 * Math.Max(0.02f, hit - 0.10f - 0.04f);
                    float age = t - st;
                    if (age < 0f) continue;
                    float fd = fallDur * (0.75f + 0.5f * PxStick.H(r.Seed, i, 13));
                    if (age < fd)
                    {
                        float q = age / fd;
                        float yy = PxMath.Lerp(top * (0.85f + 0.15f * PxStick.H(r.Seed, i, 14)), -2f, q * q * 0.55f + q * 0.45f);
                        float len = (r.Variant == 1 || r.Variant == 4) ? 15f : 9f;
                        float slant = r.Variant == 1 ? R * 0.16f : 0f;
                        p.Line(x + slant, yy - len, x, yy, r.Pal[3], 0.8f * fade);
                        p.Line(x + slant, yy - len, x, yy, r.Pal[1], 0.7f * fade);
                        p.Glow(x, yy, r.Variant == 3 ? 2.4f : 4f, r.Pal[2], 0.35f * fade);
                        p.Dot(x, yy, r.Pal[0], 0.95f * fade);
                    }
                    else
                    {
                        float a = age - fd;
                        if (a > 0.42f) continue;
                        float kk = 1f - a / 0.42f;
                        PxStick.Impact(p, x, -2f, t, st + fd, (r.Variant == 1 || r.Variant == 4 ? 13f : 9f) * Math.Min(1.2f, R / 40f),
                            0.48f, r.Pal[0], r.Pal[2], r.Pal[1], r.Seed + i * 7, 7, 0.18f);
                        p.Ellipse(x, 0f, 8f * kk + 3f, 2.2f * kk + 0.8f, r.Pal[3], 0.6f * kk * fade);
                        PxStick.Sparks(p, x, -1f, t, st + fd, 0.35f, 5, -2.5f, -0.6f, 12f, 34f, 160f, r.Seed + i * 13, r.Spark, 0.8f, 1.4f, -1f);
                    }
                }
            }

            HitBurst(p, r, t, 0f + shx, -6f + shy, R * 0.42f, 0.48f, 0.22f);
            PxStick.Ring(p, 0f, 0f, R * 0.86f, R * 0.30f, 2.4f, r.Pal[2],
                0.7f * (1f - PxMath.Seg(t, hit, hit + 0.42f)) * PxMath.Seg(t, hit, hit + 0.05f), 0.10f, 0f, 0);
            Residue(p, r, t, 0f, -4f, R * 0.9f, fade);
        }

        // ======================= 14. Heal 回复 =======================

        private static void DrawHeal(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float appear = PxMath.Smooth(0f, Math.Min(0.3f, r.Dur * 0.2f), t);
            float fade = FadeTail(r, t, Math.Min(0.5f, r.Dur * 0.3f));
            float k = appear * fade;
            float cy = -R * 0.5f;

            p.Ellipse(0f, cy, R * 0.5f, R * 0.75f, r.Pal[4], 0.20f * k);
            p.Glow(0f, cy, R * 0.7f, r.Pal[3], 0.22f * k);

            if (r.Variant == 0 || r.Variant == 3)
            {
                // 聚拢光粒 → 中心绽放
                float q = PxMath.Seg(t, 0.04f, hit);
                for (int i = 0; i < 14; i++)
                {
                    float ang = Tau * PxStick.H(r.Seed, i, 3) + t * 1.2f;
                    float rr = R * (1.05f - 0.85f * q) * (0.55f + 0.45f * PxStick.H(r.Seed, i, 5));
                    float x = (float)Math.Cos(ang) * rr;
                    float y = cy + (float)Math.Sin(ang) * rr * 0.8f;
                    PxEmberBrush.Ember(p, x, y, (1f - 0.4f * q) * k, 1f, r.Spark, 0.2f);
                    p.Line(x, y, x * 0.82f, cy + (y - cy) * 0.82f, r.Pal[3], 0.35f * k);
                }
                float hq = PxMath.Seg(t, hit, hit + 0.45f);
                if (hq > 0f && hq < 1f)
                {
                    PxStick.Ring(p, 0f, 0f, R * (0.3f + 0.7f * hq), R * (0.1f + 0.26f * hq), 2.4f, r.Pal[1], 0.8f * (1f - hq) * k, 0f, 0f, 0);
                    PxStick.Ring(p, 0f, cy, R * (0.2f + 0.55f * hq), R * (0.22f + 0.6f * hq), 2f, r.Pal[2], 0.7f * (1f - hq) * k, 0.2f, 0f, 0);
                }
            }
            else if (r.Variant == 1)
            {
                // 暖光层叠绽放
                for (int i = 0; i < 3; i++)
                {
                    float q = PxMath.Wrap(t / 0.95f + i / 3f, 1f);
                    PxStick.Ring(p, 0f, cy, R * (0.2f + 0.7f * q), R * (0.22f + 0.76f * q), 2.2f, i == 0 ? r.Pal[1] : r.Pal[3],
                        (1f - q) * 0.75f * k, 0.16f, 0f, 0);
                }
                for (int i = 0; i < 10; i++)
                {
                    float cyc = PxMath.Wrap(t / 1.1f + PxStick.H(r.Seed, i, 9), 1f);
                    float kk = (1f - cyc) * k;
                    if (kk <= 0.04f) continue;
                    PxEmberBrush.Ember(p, PxStick.HS(r.Seed, i, 8) * R * 0.55f, -cyc * R * 1.4f, kk, 1f, r.Spark, 0.3f);
                }
            }
            else if (r.Variant == 2)
            {
                // 左右合缝
                float q = PxStick.EaseT(PxStick.Ease.InOut, PxMath.Seg(t, 0.06f, hit));
                float gap = PxMath.Lerp(R * 0.45f, R * 0.05f, q);
                for (int s = -1; s <= 1; s += 2)
                {
                    PxStick.Crescent(p, s * gap, cy, R * 0.72f, s < 0 ? 0.6f : 2.55f, s < 0 ? 2.55f : 4.1f, R * 0.16f, 1.15f,
                        r.Pal[0], r.Pal[2], r.Pal[5], 0.85f * k, 2, 0.1f, 0.55f);
                }
                float hq = PxMath.Seg(t, hit, hit + 0.4f);
                if (hq > 0f && hq < 1f) p.Glow(0f, cy, R * 0.4f, r.Pal[1], 0.55f * (1f - hq) * k);
            }
            else if (r.Variant == 4)
            {
                // 暖柱回春
                float q = PxMath.Seg(t, 0.04f, hit);
                float hh = R * 1.4f * PxStick.EaseT(PxStick.Ease.Out, q);
                p.Rect(-R * 0.2f, cy - hh * 0.5f, R * 0.4f, hh, r.Pal[4], 0.45f * k);
                p.Rect(-R * 0.10f, cy - hh * 0.45f, R * 0.2f, hh * 0.9f, r.Pal[2], 0.6f * k);
                p.GlowLine(0f, cy + hh * 0.5f, 0f, cy - hh * 0.5f, R * 0.3f, r.Pal[1], 0.3f * k);
                for (int i = 0; i < 8; i++)
                {
                    float cyc = PxMath.Wrap(t / 1f + PxStick.H(r.Seed, i, 7), 1f);
                    PxEmberBrush.Ember(p, PxStick.HS(r.Seed, i, 8) * R * 0.3f, -cyc * R * 1.3f, (1f - cyc) * k, 1f, r.Spark, 0.3f);
                }
            }
            else
            {
                // 安神涟漪
                for (int i = 0; i < 4; i++)
                {
                    float q = PxMath.Wrap(t / 1.0f + i / 4f, 1f);
                    PxStick.Ring(p, 0f, 0f, R * (0.18f + 0.72f * q), R * (0.07f + 0.26f * q), 2f, i % 2 == 0 ? r.Pal[1] : r.Pal[3],
                        (1f - q) * 0.7f * k, 0f, 0f, 0);
                }
                for (int i = 0; i < 12; i++)
                {
                    float ang = Tau * (i / 12f) + t * 0.6f;
                    float rr = R * (0.35f + 0.3f * (float)Math.Sin(t * 2.2f + i));
                    PxEmberBrush.Ember(p, (float)Math.Cos(ang) * rr, cy + (float)Math.Sin(ang) * rr * 0.7f, k, 1f, r.Spark, 0.2f);
                }
            }

            PxStick.Impact(p, 0f, cy, t, hit, R * 0.30f, 1.0f, r.Pal[0], r.Pal[2], r.Pal[1], r.Seed + 41, 8, 0.20f);
        }

        // ======================= 15. Mark 标记/诅咒 =======================

        private static void DrawMark(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float cy = -R * 0.48f;
            float appear = PxMath.Smooth(hit - 0.04f, hit + 0.08f, t);
            float pulse = 0.85f + 0.15f * (float)Math.Sin(t * 6.5f + r.Seed);
            float k = appear * fade;

            PxStick.Shake(t, hit, 0.18f, 2.0f, r.Seed + 21, out float shx, out float shy);
            float cx = shx, cyy = cy + shy;
            float rr = R * 0.6f;

            // 起手：目标周围聚拢的暗线
            float ch = PxMath.Smooth(0f, Math.Max(0.08f, hit - 0.06f), t) * (1f - appear);
            if (ch > 0.02f)
            {
                PxStick.Ring(p, cx, yy(cyy), rr * 1.3f, rr * 1.3f * 0.72f, 1.4f, r.Pal[4], 0.45f * ch, 0.2f, t, 0);
                PxStick.Rays(p, cx, cyy, rr * 0.5f, rr * 1.1f, 8, 0f, Tau, r.Seed + 6, r.Pal[3], 0.35f * ch, 1f, 0.35f);
            }

            if (k > 0.02f)
            {
                switch (r.Variant)
                {
                    case 0: // 烙印环
                        PxStick.Ring(p, cx, yy(cyy), rr * pulse, rr * 0.72f * pulse, 2.6f, r.Pal[1], 0.85f * k, 0.12f, t * 0.8f, 0);
                        PxStick.Ring(p, cx, yy(cyy), rr * 0.62f, rr * 0.44f, 1.8f, r.Pal[3], 0.7f * k, 0.2f, -t * 1.1f, 0);
                        p.Glow(cx, cyy, rr * 0.4f, r.Pal[2], 0.3f * k * pulse);
                        break;
                    case 1: // 菱形目印
                        {
                            float d = rr * 0.72f;
                            var pts = new[]
                            {
                                new[] { cx, cyy - d }, new[] { cx + d * 0.7f, cyy }, new[] { cx, cyy + d }, new[] { cx - d * 0.7f, cyy }
                            };
                            // 菱形轮廓用点铺边
                            for (int i = 0; i < 4; i++)
                            {
                                var a = pts[i]; var b = pts[(i + 1) % 4];
                                for (int j = 0; j <= 10; j++)
                                {
                                    float u = j / 10f;
                                    p.Dot(PxMath.Lerp(a[0], b[0], u), PxMath.Lerp(a[1], b[1], u), i % 2 == 0 ? r.Pal[1] : r.Pal[2], 0.85f * k);
                                }
                            }
                            p.Dot(cx, cyy, r.Pal[0], k * pulse);
                            p.Glow(cx, cyy, rr * 0.32f * pulse, r.Pal[2], 0.45f * k);
                            break;
                        }
                    case 2: // 锁标记
                        PxStick.Ring(p, cx, yy(cyy), rr * 0.72f, rr * 0.52f, 2.2f, r.Pal[1], 0.85f * k, 0.16f, 0f, 0);
                        for (int i = 0; i < 4; i++)
                        {
                            float ang = Tau * i / 4f + 0.6f;
                            float lx = cx + (float)Math.Cos(ang) * rr * 0.86f;
                            float ly = yy(cyy) + (float)Math.Sin(ang) * rr * 0.64f;
                            p.Line(lx, ly, lx - (float)Math.Cos(ang) * 6f, ly - (float)Math.Sin(ang) * 6f, r.Pal[2], 0.8f * k);
                        }
                        break;
                    case 3: // 焦痕烙
                        PxCharBrush.Patch(p, cx, yy(cyy), rr * 0.5f, rr * 0.42f, r.Seed + 91, r.Pal[5], r.Pal[6], r.Pal[3], k * 0.9f);
                        PxCharBrush.Cracks(p, cx, yy(cyy), rr * 0.6f, rr * 0.44f, r.Seed + 99, r.Pal[2], 4, k * (0.6f + 0.4f * pulse));
                        break;
                    case 4: // 暗涌
                        for (int i = 0; i < 3; i++)
                        {
                            float q = PxMath.Wrap(t / 0.9f + i / 3f, 1f);
                            PxStick.Ring(p, cx, cyy, rr * (0.2f + 0.7f * q), rr * (0.2f + 0.7f * q) * 0.9f, 2f, i == 0 ? r.Pal[2] : r.Pal[4],
                                (1f - q) * 0.75f * k, 0f, 0f, 0);
                        }
                        for (int i = 0; i < 5; i++)
                            p.Blend(cx + (i - 2) * rr * 0.26f, cyy - 10f * ((t * 0.6f + i * 0.3f) % 1f), r.Pal[5], 0.22f * k);
                        break;
                    default: // 三叉叠印
                        for (int i = 0; i < 3; i++)
                        {
                            float a = (i - 1) * rr * 0.48f;
                            float fl = 0.5f + 0.5f * (float)Math.Sin(t * 7f + i * 1.4f);
                            p.Line(cx + a - 5f, cyy - 5f, cx + a + 5f, cyy + 5f, r.Pal[2], (0.5f + 0.4f * fl) * k);
                            p.Line(cx + a + 5f, cyy - 5f, cx + a - 5f, cyy + 5f, r.Pal[2], (0.5f + 0.4f * fl) * k);
                        }
                        break;
                }
            }

            HitBurst(p, r, t, cx, cyy, R * 0.34f, 0.88f, 0.20f);
            SparkFan(p, r, t, cx, cyy, -2.8f, 0.3f, 10, 24f, 80f, 220f, 0.5f);
            Residue(p, r, t, 0f, cyy + 4f, R * 0.6f, fade);
        }

        private static float yy(float cy) { return cy; }

        // ======================= 16. Roar 咆哮/音波 =======================

        private static void DrawRoar(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float cy = -R * 0.5f;

            PxStick.Shake(t, hit, 0.3f, 3.0f, r.Seed + 21, out float shx, out float shy);
            cy += shy;

            // 蓄势：喉部暖光
            float ch = PxMath.Smooth(0f, Math.Max(0.08f, hit - 0.08f), t) * (1f - PxMath.Seg(t, hit, hit + 0.2f));
            if (ch > 0.02f) p.Glow(-R * 0.25f, cy, 8f + 5f * ch, r.Pal[2], 0.4f * ch);

            for (int w = 0; w < 3; w++)
            {
                float st = hit - 0.04f + w * 0.13f;
                if (t < st) continue;
                float q = PxMath.Seg(t, st, st + 0.62f);
                if (q >= 1f) continue;
                float k = (1f - q) * fade;
                float rr = R * (0.22f + 0.82f * PxStick.EaseT(PxStick.Ease.Out, q));

                if (r.Variant == 0 || r.Variant == 4)
                {
                    // 锥形声浪朝前
                    int arcs = r.Variant == 4 ? 5 : 3;
                    for (int i = 0; i < arcs; i++)
                    {
                        float a = (i - (arcs - 1) * 0.5f) * 0.20f + (r.Tilt * PxStick.Deg);
                        float ox = -R * 0.35f;
                        PxStick.Arc(p, ox, cy, rr, a - 0.28f, a + 0.28f, i == arcs / 2 ? r.Pal[1] : r.Pal[3], 0.8f * k, 1f, 2.2f);
                    }
                    PxStick.Rays(p, -R * 0.20f, cy, rr * 0.35f, rr, 7, -0.7f, 0.7f, r.Seed + 9, r.Pal[2], 0.45f * k, 1f, 0.3f);
                }
                else if (r.Variant == 2)
                {
                    // 冲天啸
                    for (int i = 0; i < 5; i++)
                    {
                        float a = (float)(-Math.PI * 0.5) + (i - 2) * 0.24f;
                        PxStick.Arc(p, 0f, cy, rr, a - 0.12f, a + 0.12f, i == 2 ? r.Pal[1] : r.Pal[3], 0.8f * k, 1.25f, 2f);
                    }
                    PxStick.Rays(p, 0f, cy, rr * 0.3f, rr * 0.98f, 9, (float)(-Math.PI * 0.9), (float)(-Math.PI * 0.1), r.Seed + 11, r.Pal[2], 0.5f * k, 1f, 0.3f);
                }
                else if (r.Variant == 3)
                {
                    // 钟鸣
                    PxStick.Ring(p, 0f, cy, rr, rr * 0.9f, 2.4f, r.Pal[1], 0.8f * k, 0f, 0f, 0);
                    for (int i = 0; i < 8; i++)
                    {
                        float aa = Tau * i / 8f;
                        p.Line((float)Math.Cos(aa) * rr * 0.5f, cy + (float)Math.Sin(aa) * rr * 0.45f,
                            (float)Math.Cos(aa) * rr, cy + (float)Math.Sin(aa) * rr * 0.9f, r.Pal[3], 0.55f * k);
                    }
                }
                else
                {
                    // 环形声浪
                    PxStick.Ring(p, 0f, cy, rr, rr * 0.9f, 2.6f, w == 0 ? r.Pal[1] : r.Pal[2], 0.8f * k, 0.10f, 0f, 0);
                    PxStick.Ring(p, 0f, cy, rr * 0.72f, rr * 0.65f, 1.6f, r.Pal[4], 0.55f * k, 0.16f, 0.4f, 0);
                }
            }

            // 地面震波与尘
            float qg = PxMath.Seg(t, hit, hit + 0.5f);
            if (qg > 0f && qg < 1f)
            {
                PxStick.Ring(p, 0f, 0f, R * (0.3f + 0.9f * qg), R * (0.12f + 0.34f * qg), 2.2f, r.Pal[3], 0.65f * (1f - qg) * fade, 0.12f, 0f, 0);
                PxBrushGust.DustRing(p, 0f, 0f, R * 0.8f * qg + 4f, R * 0.28f * qg + 1.5f, r.Seed + 71, 0.65f * (1f - qg) * fade, new[] { r.Pal[3], r.Pal[4], r.Pal[5] });
            }
            if (r.Variant == 5)
                PxCharBrush.Cracks(p, 0f, 0f, R * 0.95f, R * 0.3f, r.Seed + 99, r.Pal[3], 6, 0.8f * fade);

            HitBurst(p, r, t, 0f, cy, R * 0.44f, 0.95f, 0.22f);
            SparkFan(p, r, t, 0f, cy, 0f, Tau, 18, 30f, 120f, 200f, 0.55f, 1f);
            Residue(p, r, t, 0f, cy + 4f, R * 0.9f, fade);
        }

        // ======================= 17. Vortex 漩涡 =======================

        private static void BackVortex(PxPainter p, PxSkillRecipe r, float t)
        {
            float k = FieldK(r, t);
            if (k <= 0.02f) return;
            float R = r.Radius;
            p.Ellipse(0f, 0.5f, R * 0.72f * k, R * 0.26f * k, r.Pal[6], 0.45f * k);
        }

        private static void DrawVortex(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float appear = PxMath.Smooth(0f, Math.Min(0.25f, r.Dur * 0.18f), t);
            float outK = 1f - PxMath.Seg(t, r.Dur * 0.72f, r.Dur - 0.05f);
            float k = appear * outK * fade;
            float spin = t * 5.2f + r.Seed;

            if (r.Variant == 1)
            {
                // 滚轮：中心从左侧滚到落点
                float q = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, 0.05f, hit));
                float cx = PxMath.Lerp(-R * 0.75f, 0f, q);
                float cy = -R * 0.58f;
                float rr = R * 0.58f;
                PxStick.Ring(p, cx, cy, rr, rr, 2.6f, r.Pal[1], 0.85f * k, 0f, spin, 0);
                PxStick.Ring(p, cx, cy, rr * 0.72f, rr * 0.72f, 1.8f, r.Pal[3], 0.7f * k, 0.16f, -spin * 0.7f, 0);
                for (int i = 0; i < 8; i++)
                {
                    float a = spin + Tau * i / 8f;
                    p.Line(cx + (float)Math.Cos(a) * rr * 0.25f, cy + (float)Math.Sin(a) * rr * 0.25f,
                        cx + (float)Math.Cos(a) * rr * 0.94f, cy + (float)Math.Sin(a) * rr * 0.94f,
                        i % 2 == 0 ? r.Pal[2] : r.Pal[4], 0.75f * k);
                }
                p.Glow(cx, cy, rr * 0.4f, r.Pal[2], 0.32f * k);
                HitBurst(p, r, t, 0f, -R * 0.35f, R * 0.36f, 0.9f, 0.2f);
            }
            else if (r.Variant == 2)
            {
                // 轨道环
                float cy = -R * 0.55f;
                PxStick.Ring(p, 0f, cy, R * 0.72f, R * 0.26f, 2.4f, r.Pal[2], 0.8f * k, 0.12f, spin * 0.6f, 0);
                for (int i = 0; i < 7; i++)
                {
                    float a = spin + Tau * i / 7f;
                    float x = (float)Math.Cos(a) * R * 0.72f;
                    float y = cy + (float)Math.Sin(a) * R * 0.26f;
                    p.Glow(x, y, 4f, r.Pal[1], 0.45f * k);
                    p.Dot(x, y, r.Pal[0], 0.95f * k);
                }
                p.Ellipse(0f, cy, R * 0.3f, R * 0.44f, r.Pal[4], 0.2f * k);
            }
            else if (r.Variant == 3)
            {
                // 地面漩涡
                for (int arm = 0; arm < 6; arm++)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        float q = j / 11f;
                        float a = arm * Tau / 6f + q * 3.4f - t * 2.4f;
                        float rr = R * (0.12f + 0.84f * q);
                        p.Dot((float)Math.Cos(a) * rr, (float)Math.Sin(a) * rr * 0.35f,
                            q > 0.7f ? r.Pal[1] : q > 0.35f ? r.Pal[2] : r.Pal[3], 0.8f * k);
                    }
                }
                PxStick.Ring(p, 0f, 0f, R * 0.9f, R * 0.32f, 2f, r.Pal[3], 0.55f * k, 0.2f, 0f, 0);
            }
            else if (r.Variant == 4)
            {
                // 火轮环
                float cy = -R * 0.45f;
                PxStick.Ring(p, 0f, cy, R * 0.78f, R * 0.78f * 0.68f, 2.8f, r.Pal[1], 0.85f * k, 0f, spin, 0);
                for (int i = 0; i < 8; i++)
                {
                    float a = spin + Tau * i / 8f;
                    float x = (float)Math.Cos(a) * R * 0.78f;
                    float y = cy + (float)Math.Sin(a) * R * 0.78f * 0.68f;
                    PxFlameBrush.Tongue(p, x, y + 1f, (8f + 6f * PxStick.H(r.Seed, i, 17)) * k, 2.0f, 0f, r.Seed + i * 7, t, r.Pal, 0.8f);
                }
                p.Glow(0f, cy, R * 0.34f, r.Pal[2], 0.3f * k);
            }
            else if (r.Variant == 5)
            {
                // 气旋柱
                float cy = -R * 0.45f;
                for (int i = 0; i < 5; i++)
                {
                    float q = i / 4f;
                    float yy = -q * R * 1.5f;
                    float rr = R * (0.30f + 0.52f * q);
                    PxStick.Ring(p, 0f, yy, rr, rr * 0.26f, 2f, i % 2 == 0 ? r.Pal[2] : r.Pal[4], 0.75f * k, 0.14f, spin * (0.6f + q), 0);
                }
                for (int i = 0; i < 16; i++)
                {
                    float q = PxMath.Wrap(i / 16f + t * 0.35f, 1f);
                    float a = i * 1.9f + t * 4f;
                    float rr = R * (0.30f + 0.55f * q);
                    p.Dot((float)Math.Cos(a) * rr, -q * R * 1.5f, q > 0.5f ? r.Pal[1] : r.Pal[3], 0.8f * k);
                }
                p.Glow(0f, cy, R * 0.4f, r.Pal[3], 0.22f * k);
            }
            else
            {
                // 火龙卷
                for (int i = 0; i < 8; i++)
                {
                    float q = i / 7f;
                    float yy = -q * R * 1.45f;
                    float rr = R * (0.28f + 0.50f * q) * (0.9f + 0.1f * (float)Math.Sin(t * 8f + i));
                    PxStick.Ring(p, 0f, yy, rr, rr * 0.25f, 2.2f, i % 2 == 0 ? r.Pal[1] : r.Pal[3], 0.8f * k, 0.12f, spin * (0.5f + q), 0);
                    PxFlameBrush.Tongue(p, (float)Math.Cos(spin + i) * rr * 0.7f, yy, (7f + 5f * q) * k, 1.8f, 0.2f, r.Seed + i * 11, t, r.Pal, 0.7f);
                }
                p.Glow(0f, -R * 0.6f, R * 0.45f, r.Pal[2], 0.24f * k);
            }

            PxStick.Shake(t, hit, 0.2f, 2.4f, r.Seed + 21, out float shx, out float shy);
            HitBurst(p, r, t, shx, -R * 0.4f + shy, R * 0.38f, 0.9f, 0.2f);
            SparkFan(p, r, t, 0f, -R * 0.4f, 0f, Tau, 14, 30f, 110f, 200f, 0.55f, 1f);
            Residue(p, r, t, 0f, -R * 0.2f, R * 0.8f, fade);
        }

    }
}