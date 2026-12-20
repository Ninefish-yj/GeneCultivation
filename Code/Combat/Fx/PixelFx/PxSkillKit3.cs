using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>其余 126 条超能 · 技巧像素特效母题库（第三册：召唤法阵/焰墙/炽冠）。</summary>
    internal static partial class PxSkillKit
    {
        // ======================= 18. Summon 召唤/法阵 =======================

        private static void BackSummon(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float k = FieldK(r, t);
            if (k <= 0.02f) return;
            float cy = -R * 0.04f;
            // 法阵：双环 + 刻度 + 内圈旋转
            float rr = R * 0.82f * k;
            p.Ellipse(0f, 0f, rr, rr * 0.36f, r.Pal[6], 0.42f * k);
            PxStick.Ring(p, 0f, cy, rr, rr * 0.36f, 2.6f, r.Pal[2], 0.85f * k, 0.08f, t * 0.5f, 0);
            PxStick.Ring(p, 0f, cy, rr * 0.68f, rr * 0.24f, 1.8f, r.Pal[3], 0.75f * k, 0.16f, -t * 0.8f, 0);
            for (int i = 0; i < 8; i++)
            {
                float a = Tau * i / 8f + t * 0.4f;
                float x0 = (float)Math.Cos(a) * rr * 0.78f, y0 = cy + (float)Math.Sin(a) * rr * 0.28f;
                float x1 = (float)Math.Cos(a) * rr * 0.96f, y1 = cy + (float)Math.Sin(a) * rr * 0.345f;
                p.Line(x0, y0, x1, y1, r.Pal[1], 0.8f * k);
            }
            // 内圈旋转符点
            for (int i = 0; i < 10; i++)
            {
                float a = Tau * i / 10f - t * 1.2f;
                p.Dot((float)Math.Cos(a) * rr * 0.5f, cy + (float)Math.Sin(a) * rr * 0.18f, r.Pal[1], 0.75f * (0.6f + 0.4f * k));
            }
        }

        private static void DrawSummon(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float sprite = 1f - PxMath.Seg(t, r.Dur * 0.68f, r.Dur - 0.05f);
            float fade = FadeTail(r, t);
            float k = sprite * fade;
            float rise = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, 0.06f, hit));
            float ch = PxMath.Smooth(0f, Math.Max(0.08f, hit - 0.06f), t) * (1f - PxMath.Seg(t, hit - 0.02f, hit + 0.12f));

            // 法阵中心光柱（全程暖光，防空帧）
            float colH = R * 1.15f * rise;
            p.Rect(-R * 0.10f, -colH, R * 0.20f, colH, r.Pal[4], 0.42f * k);
            p.Rect(-R * 0.04f, -colH, R * 0.08f, colH, r.Pal[2], 0.55f * k);
            p.Glow(0f, -R * 0.35f, R * 0.45f, r.Pal[3], 0.22f * k);

            switch (r.Variant)
            {
                case 1: // 爪击
                    if (t >= hit - 0.14f && t < hit + 0.36f)
                    {
                        float q = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, hit - 0.14f, hit));
                        float tail = 1f - PxMath.Seg(t, hit + 0.04f, hit + 0.34f);
                        for (int i = 0; i < 3; i++)
                        {
                            float ox = (i - 1) * R * 0.20f;
                            float a0 = -2.15f, a1 = -0.55f;
                            float head = PxMath.Lerp(a0, a1, q);
                            PxStick.Crescent(p, ox, -R * 0.85f, R * 0.62f, a0, head, R * 0.13f, 1.1f,
                                r.Pal[0], r.Pal[2], r.Pal[5], 0.9f * tail * k, 2, 0.1f, 0.55f);
                        }
                    }
                    break;
                case 2: // 蛇形盘旋升起
                    for (int s = 0; s < 2; s++)
                    {
                        for (int i = 0; i < 24; i++)
                        {
                            float q = i / 23f;
                            if (q > rise) break;
                            float xx = (s == 0 ? -1f : 1f) * (float)Math.Sin(q * 8f + t * 2f) * R * 0.36f * (1f - 0.3f * q);
                            float yy = -q * R * 1.35f;
                            p.Dot(xx, yy, q > 0.7f ? r.Pal[0] : r.Pal[2], 0.85f * k);
                            p.Dot(xx + 1f, yy, r.Pal[4], 0.7f * k);
                        }
                        float tipY = -rise * R * 1.35f;
                        float tipX = (s == 0 ? -1f : 1f) * (float)Math.Sin(rise * 8f + t * 2f) * R * 0.36f * (1f - 0.3f * rise);
                        p.Glow(tipX, tipY, 5f, r.Pal[1], 0.45f * k);
                    }
                    break;
                case 3: // 凤翼展开
                    {
                        float spread = PxMath.Lerp(0.35f, 1.0f, rise);
                        PxStick.Crescent(p, 0f, -R * 0.62f, R * 0.95f * (0.7f + 0.3f * spread), 2.25f - spread * 0.55f, 3.55f + spread * 0.5f, R * 0.22f, 1.12f,
                            r.Pal[0], r.Pal[2], r.Pal[5], 0.9f * k, 2, 0.11f, 0.55f);
                        PxStick.Crescent(p, 0f, -R * 0.62f, R * 0.95f * (0.7f + 0.3f * spread), -0.25f + spread * 0.55f, 1.05f - spread * 0.5f, R * 0.22f, 1.12f,
                            r.Pal[0], r.Pal[2], r.Pal[5], 0.9f * k, 2, 0.11f, 0.55f);
                        p.Glow(0f, -R * 0.85f, R * 0.3f, r.Pal[1], 0.42f * k);
                        break;
                    }
                case 4: // 龙口
                    {
                        float gap = PxMath.Lerp(0.9f, 0.16f, rise);
                        PxStick.Crescent(p, 0f, -R * 1.02f, R * 0.66f, 0.55f, (float)Math.PI - 0.55f, R * 0.20f, 0.8f,
                            r.Pal[0], r.Pal[2], r.Pal[5], 0.9f * k, 2, 0.1f, 0.5f);
                        PxStick.Crescent(p, 0f, -R * 0.48f, R * 0.62f, (float)Math.PI + gap * 0.3f + 0.35f, Tau - gap * 0.3f - 0.35f, R * 0.20f, 0.8f,
                            r.Pal[0], r.Pal[2], r.Pal[5], 0.9f * k, 2, 0.1f, 0.5f);
                        for (int s = -1; s <= 1; s += 2)
                        {
                            p.Glow(s * R * 0.26f, -R * 0.92f, 4f, r.Pal[1], 0.6f * k);
                            p.Dot(s * R * 0.26f, -R * 0.92f, r.Pal[0], 0.95f * k);
                        }
                        break;
                    }
                case 5: // 炉形
                    {
                        float w = R * 0.44f, h = R * 0.95f * rise;
                        // 炉框（四边线） + 炉口火舌
                        p.Line(-w, 0f, -w, -h, r.Pal[2], 0.85f * k);
                        p.Line(w, 0f, w, -h, r.Pal[2], 0.85f * k);
                        p.Line(-w, -h, w, -h, r.Pal[1], 0.85f * k);
                        p.Line(-w * 1.2f, 0f, w * 1.2f, 0f, r.Pal[3], 0.85f * k);
                        p.Line(-w, -h * 0.5f, w, -h * 0.5f, r.Pal[4], 0.65f * k);
                        PxStick.Rays(p, 0f, -h * 0.5f, 3f, w * 0.7f, 7, 0f, Tau, r.Seed + 9, r.Pal[1], 0.55f * k, 1f, 0.3f);
                        for (int i = -1; i <= 1; i += 2)
                            PxFlameBrush.Tongue(p, i * w * 0.35f, -h, (10f + 5f * PxStick.H(r.Seed, i + 2, 4)) * rise, 2.2f, 0f, r.Seed + 31 + i, t, r.Pal, 0.8f);
                        p.Glow(0f, -h * 0.55f, w * 0.6f, r.Pal[2], 0.3f * k);
                        break;
                    }
                default: // 法阵 + 余烬柱
                    for (int i = 0; i < 12; i++)
                    {
                        float cyc = PxMath.Wrap(t / (0.7f + 0.4f * PxStick.H(r.Seed, i, 5)) + PxStick.H(r.Seed, i, 6), 1f);
                        float kk = (1f - cyc) * k;
                        if (kk <= 0.04f) continue;
                        float xx = PxStick.HS(r.Seed, i, 7) * R * 0.42f;
                        PxEmberBrush.Ember(p, xx, -cyc * R * 1.25f, kk, 1f, r.Spark, 0.3f);
                    }
                    break;
            }

            // 召唤落定：中心闪
            float st = ch;
            if (st > 0.02f)
                PxStick.Rays(p, 0f, -R * 0.4f, 4f, R * 0.5f + 8f * st, 8, 0f, Tau, r.Seed + 6, r.Pal[2], 0.45f * st, 1f, 0.3f);

            PxStick.Shake(t, hit, 0.2f, 2.4f, r.Seed + 21, out float shx, out float shy);
            HitBurst(p, r, t, shx, -R * 0.5f + shy, R * 0.38f, 0.95f, 0.2f);
            SparkFan(p, r, t, 0f, -R * 0.45f, 0f, Tau, 16, 30f, 110f, 220f, 0.55f, 1f);
            Residue(p, r, t, 0f, -R * 0.2f, R * 0.8f, fade);
        }

        // ======================= 19. Wall 焰墙/焰幕 =======================

        private static void DrawWall(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float rise = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, 0.04f, hit));
            float fade = FadeTail(r, t, Math.Min(0.5f, r.Dur * 0.3f));
            float k = rise * fade;
            float h = R * 1.15f * rise;
            float pulse = 0.86f + 0.14f * (float)Math.Sin(t * 5.6f + r.Seed);

            PxStick.Shake(t, hit, 0.2f, 2.4f, r.Seed + 21, out float shx, out float shy);

            if (r.Variant == 1)
            {
                // 炉壁：矩形热板 + 裂纹
                float w = R * 0.42f;
                p.Rect(-w, -h, w * 2f, h, r.Pal[5], 0.72f * k);
                p.Rect(-w * 0.82f, -h * 0.92f, w * 1.64f, h * 0.82f, r.Pal[4], 0.7f * k);
                for (int i = 0; i < 5; i++)
                {
                    float yy = -h * (0.12f + 0.18f * i);
                    float wob = (float)Math.Sin(t * 6f + i * 1.4f) * 2f;
                    p.Line(-w * 0.74f, yy, w * 0.74f, yy + wob, i % 2 == 0 ? r.Pal[1] : r.Pal[2], 0.75f * k);
                }
                p.GlowLine(0f, 0f, 0f, -h, w * 0.8f, r.Pal[2], 0.25f * k * pulse);
                p.Rect(-w, -h, w * 2f, 1.6f, r.Pal[1], 0.85f * k);
            }
            else if (r.Variant == 2)
            {
                // 烟幕：滚动的浓烟团
                for (int i = 0; i < 9; i++)
                {
                    float xx = (i - 4) * R * 0.22f;
                    float yy = -h * (0.25f + 0.55f * PxStick.H(r.Seed, i, 9)) - (float)Math.Sin(t * 1.8f + i) * 3f;
                    float rr = R * (0.22f + 0.12f * PxStick.H(r.Seed, i, 10)) * rise;
                    if (rr < 2f) continue;
                    p.Ellipse(xx, yy, rr, rr * 0.72f, i % 2 == 0 ? r.Pal[5] : r.Pal[4], 0.55f * k * pulse);
                    p.Ellipse(xx - 1.5f, yy - 1.5f, rr * 0.6f, rr * 0.42f, r.Pal[3], 0.28f * k);
                }
                p.Line(-R * 1.0f, 0f, R * 1.0f, 0f, r.Pal[4], 0.55f * k);
            }
            else if (r.Variant == 3)
            {
                // 热屏障：竖纹 shimmer + 顶线
                float w = R * 0.9f;
                for (int i = 0; i < 9; i++)
                {
                    float xx = -w + 2f * w * i / 8f;
                    float wob = (float)Math.Sin(t * 7f + i * 0.9f) * 2.4f;
                    p.Line(xx + wob, 0f, xx - wob, -h * (0.8f + 0.2f * PxStick.H(r.Seed, i, 5)), i % 3 == 0 ? r.Pal[1] : r.Pal[3], 0.55f * k);
                }
                p.Line(-w, -h, w, -h, r.Pal[2], 0.80f * k);
            }
            else if (r.Variant == 4)
            {
                // 环墙：椭圆火墙
                float rr = R * 0.86f;
                PxStick.Ring(p, 0f, 0f, rr, rr * 0.34f, 2.8f, r.Pal[2], 0.8f * k, 0f, 0f, 0);
                for (int i = 0; i < 12; i++)
                {
                    float a = Tau * i / 12f;
                    float x = (float)Math.Cos(a) * rr;
                    float y = (float)Math.Sin(a) * rr * 0.34f;
                    float hh = h * (0.55f + 0.35f * Math.Abs((float)Math.Sin(a))) * (0.7f + 0.4f * PxMath.Noise(t * 5f + i, r.Seed));
                    PxFlameBrush.Tongue(p, x, y + 1f, hh, 2.4f, PxStick.HS(r.Seed, i, 7) * 0.3f, r.Seed + i * 17, t, r.Pal, 0.9f);
                }
            }
            else if (r.Variant == 5)
            {
                // 栏栅
                float w = R * 0.85f;
                for (int i = 0; i <= 6; i++)
                {
                    float xx = -w + 2f * w * i / 6f;
                    p.Line(xx, 0f, xx + (float)Math.Sin(t * 4f + i) * 1.4f, -h, i % 2 == 0 ? r.Pal[1] : r.Pal[3], 0.85f * k);
                    p.Glow(xx, -h, 3.4f, r.Pal[2], 0.4f * k);
                }
                for (int i = 1; i <= 2; i++)
                {
                    float yy = -h * i / 3f;
                    p.Line(-w, yy, w, yy, r.Pal[2], 0.75f * k);
                    p.Line(-w, yy - 1f, w, yy - 1f, r.Pal[4], 0.6f * k);
                }
            }
            else
            {
                // 火幕：一排火舌 + 底线
                float w = R * 0.9f;
                p.Line(-w, 0f, w, 0f, r.Pal[2], 0.85f * k);
                p.Line(-w, 1f, w, 1f, r.Pal[4], 0.7f * k);
                p.Ellipse(0f, -2f, w * 0.9f, 4f, r.Pal[5], 0.4f * k);
                int n = 9 + (r.Count & 3);
                for (int i = 0; i < n; i++)
                {
                    float xx = -w * 0.92f + 2f * w * 0.92f * i / (n - 1);
                    float hh = h * (0.62f + 0.42f * PxStick.H(r.Seed, i, 17)) * (0.82f + 0.3f * PxMath.Noise(t * 6f + i * 1.3f, r.Seed));
                    PxFlameBrush.Tongue(p, xx, 1f, hh, 2.4f + 1.0f * rise, PxStick.HS(r.Seed, i, 18) * 0.35f, r.Seed + i * 23, t, r.Pal, 1f);
                }
            }

            HitBurst(p, r, t, shx, -h * 0.55f + shy, R * 0.38f, 0.95f, 0.2f);
            SparkFan(p, r, t, 0f, -h * 0.45f, -2.9f, -0.2f, 14, 30f, 110f, 220f, 0.55f, 1f);
            Residue(p, r, t, 0f, -6f, R * 0.9f, fade);
        }

        // ======================= 20. Corona 炽冠/光环 =======================

        private static void DrawCorona(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float appear = PxMath.Smooth(0f, Math.Min(0.3f, r.Dur * 0.2f), t);
            float k = appear * fade;
            float cy = -R * 1.02f;
            float pulse = 0.86f + 0.14f * (float)Math.Sin(t * 5f + r.Seed);
            float spin = t * 1.6f + r.Seed;

            PxStick.Shake(t, hit, 0.22f, 2.6f, r.Seed + 21, out float shx, out float shy);
            cy += shy;

            if (r.Variant == 3)
            {
                // 天顶白闪：命中时大范围放光后收束
                float q = PxMath.Seg(t, hit - 0.04f, hit + 0.5f);
                if (t >= hit - 0.06f && q < 1f)
                {
                    float qq = PxStick.EaseT(PxStick.Ease.Out, q);
                    float rr = R * (0.35f + 0.85f * qq);
                    p.Glow(0f, cy, rr * 0.6f, r.Pal[1], 0.55f * (1f - q) * k);
                    PxStick.Ring(p, 0f, cy, rr, rr, 3f, r.Pal[0], 0.85f * (1f - q) * k, 0f, 0f, 0);
                    float reach = Math.Min(rr * 1.4f, Math.Max(16f, r.Oy + cy - 6f));
                    PxStick.Rays(p, 0f, cy, Math.Min(rr * 0.35f, reach * 0.4f), reach, 16, 0f, Tau, r.Seed + 9, r.Pal[2], 0.6f * (1f - q) * k, 1f, 0.35f);
                }
                p.Ellipse(0f, cy, R * 0.55f, R * 0.55f, r.Pal[3], 0.28f * k * pulse);
            }
            else if (r.Variant == 5)
            {
                // 蚀环：暗心亮边 + 放射光针
                p.Disc(0f, cy, R * 0.52f, r.Pal[7], 0.9f * k);
                PxStick.Ring(p, 0f, cy, R * 0.56f, R * 0.56f, 3f, r.Pal[0], 0.9f * k * pulse, 0f, 0f, 0);
                float reach5 = Math.Min(R * 1.15f, Math.Max(18f, r.Oy + cy - 6f));
                PxStick.Rays(p, 0f, cy, Math.Min(R * 0.58f, reach5 * 0.55f), reach5, 14, 0f, Tau, r.Seed + 9, r.Pal[2], 0.55f * k * pulse, 1f, 0.35f);
                p.Glow(0f, cy, R * 0.34f, r.Pal[3], 0.3f * k);
            }
            else if (r.Variant == 1)
            {
                // 冠环
                PxStick.Ring(p, 0f, cy, R * 0.55f, R * 0.16f, 2.8f, r.Pal[1], 0.9f * k * pulse, 0.16f, spin, 0);
                for (int i = 0; i < 5; i++)
                {
                    float a = (float)(-Math.PI * 0.5) + (i - 2) * 0.5f;
                    float x = (float)Math.Cos(a) * R * 0.48f;
                    float y = cy + (float)Math.Sin(a) * R * 0.14f;
                    p.Line(x, y, x, y - R * (0.16f + 0.10f * PxStick.H(r.Seed, i, 3)), r.Pal[1], 0.8f * k);
                    p.Glow(x, y - R * 0.2f, 3.4f, r.Pal[2], 0.4f * k);
                }
                PxStick.Rays(p, 0f, cy, R * 0.6f, R * 1.05f, 12, 0f, Tau, r.Seed + 9, r.Pal[3], 0.45f * k * pulse, 1f, 0.3f);
            }
            else if (r.Variant == 2)
            {
                // 浮环 + 环绕珠
                PxStick.Ring(p, 0f, cy, R * 0.62f, R * 0.22f, 2.6f, r.Pal[1], 0.9f * k, 0.12f, spin, 0);
                PxStick.Ring(p, 0f, cy, R * 0.46f, R * 0.16f, 1.8f, r.Pal[3], 0.7f * k, 0.2f, -spin * 0.8f, 0);
                for (int i = 0; i < 6; i++)
                {
                    float a = spine(spin, i);
                    p.Dot((float)Math.Cos(a) * R * 0.62f, cy + (float)Math.Sin(a) * R * 0.22f, r.Pal[0], 0.95f * k);
                    p.Glow((float)Math.Cos(a) * R * 0.62f, cy + (float)Math.Sin(a) * R * 0.22f, 3f, r.Pal[2], 0.4f * k);
                }
                p.Glow(0f, cy, R * 0.3f, r.Pal[3], 0.3f * k);
            }
            else if (r.Variant == 4)
            {
                // 三重晕
                for (int i = 0; i < 3; i++)
                {
                    float rr = R * (0.52f + i * 0.22f) * pulse;
                    PxStick.Ring(p, 0f, cy, rr, rr * (0.72f + 0.08f * i), 2.2f - i * 0.4f, i == 0 ? r.Pal[0] : i == 1 ? r.Pal[2] : r.Pal[4],
                        (0.8f - i * 0.16f) * k, 0.14f, spin * (i % 2 == 0 ? 1f : -1f), 0);
                }
                PxStick.Rays(p, 0f, cy, R * 0.6f, R * 1.1f, 10, 0f, Tau, r.Seed + 9, r.Pal[3], 0.45f * k, 1f, 0.35f);
            }
            else
            {
                // 烈日盘 + 旋转光针
                p.Disc(0f, cy, R * 0.5f * pulse, r.Pal[2], 0.85f * k);
                p.Disc(0f, cy, R * 0.34f * pulse, r.Pal[1], 0.9f * k);
                p.Disc(0f, cy, R * 0.16f * pulse, r.Pal[0], 0.95f * k);
                p.Glow(0f, cy, R * 0.6f, r.Pal[2], 0.35f * k);
                PxStick.Rays(p, 0f, cy, R * 0.52f, R * 1.18f * pulse, 16, spin, Tau + spin, r.Seed + 9, r.Pal[2], 0.58f * k, 1f, 0.3f);
            }

            // 环绕光尘
            for (int i = 0; i < 10; i++)
            {
                float cyc = PxMath.Wrap(t / (0.8f + 0.4f * PxStick.H(r.Seed, i, 5)) + PxStick.H(r.Seed, i, 6), 1f);
                float kk = (1f - cyc) * k;
                if (kk <= 0.04f) continue;
                float ang = Tau * PxStick.H(r.Seed, i, 7) + t * 0.8f;
                PxEmberBrush.Ember(p, (float)Math.Cos(ang) * R * 0.7f, cy + (float)Math.Sin(ang) * R * 0.42f - cyc * R * 0.5f,
                    kk, 1f, r.Spark, 0.3f);
            }

            HitBurst(p, r, t, 0f, cy, R * 0.42f, 1f, 0.22f);
            SparkFan(p, r, t, 0f, cy, 0f, Tau, 18, 30f, 120f, 160f, 0.55f, 1f);
            Residue(p, r, t, 0f, cy + R * 0.5f, R * 0.8f, fade);
        }

        private static float spine(float spin, int i) { return spin + Tau * i / 6f; }
    }
}