using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 符纸·飞符（tq_fuzhi_fei）：D 阶「符纸」技巧 · 专属意象特效。
    /// 意象：一张画了朱砂火纹的黄纸符，先悬空飘动，随后一折卷成一条发亮的短火线飞出，
    /// 命中处炸出朱砂金环「符爆」，纸灰片旋转飘落，地面落一枚焦印符阵。
    /// 分镜：黄纸符飘动蓄灵 → 折卷成火线飞出（残影拖尾）→ 符爆命中 → 纸灰飘落/余烟。
    /// 不使用通用星爆；命中形态是符爆（朱砂环 + 放射爻纹 + 暖芯圆闪）。
    /// </summary>
    public sealed class PxTechFuzhiFei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fuzhi_fei", "符纸·飞符", 180, 124, 90, 102, 1.5f, 30, "ground");

        private float _t;

        // 三层色：黄纸高光 / 朱砂红 / 焦褐暗部
        private static readonly uint C_Hi = PxColor.Hex("#FFF4C0");
        private static readonly uint C_Paper = PxColor.Hex("#F6D866");
        private static readonly uint C_PaperD = PxColor.Hex("#D8A63A");
        private static readonly uint C_Gold = PxColor.Hex("#FFC24A");
        private static readonly uint C_Cinn = PxColor.Hex("#E23A1E");
        private static readonly uint C_CinnD = PxColor.Hex("#9A1E12");
        private static readonly uint C_DarkRed = PxColor.Hex("#7A2612");
        private static readonly uint C_Char = PxColor.Hex("#3C1A0E");
        private static readonly uint C_Ash = PxColor.Hex("#8E7A66");
        private static readonly uint C_Smoke = PxColor.Hex("#9A8066");

        private const float PaperX = -52f, PaperY = -30f;     // 符纸中心
        private const float HitX = 38f, HitY = -28f;
        private const float TLaunch = 0.36f, TFly = 0.34f;
        private const float THit = TLaunch + TFly;             // 0.70s

        public void Update(float dt) { _t += dt; }

        private static float FlyX(float u) { return PxMath.Lerp(PaperX + 10f, HitX, u); }
        private static float FlyY(float u) { return PxMath.Lerp(PaperY, HitY, u) - 10f * (float)Math.Sin(Math.PI * u); }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float fade = PxArtBrush.FadeTail(t, 1.5f, 0.24f);
            PxArtBrush.GroundShadow(p, 34f, 8.5f, C_Char, 0.50f * fade);
            // 符纸悬空时地面的一点黄光
            float pk = PxMath.Smooth(0f, 0.14f, t) * (1f - PxMath.Smooth(TLaunch, TLaunch + 0.12f, t));
            if (pk > 0.02f)
            {
                p.Ellipse(PaperX, 0.5f, 16f, 4f, C_PaperD, 0.20f * pk * fade);
                p.Glow(PaperX, -32f, 24f, C_Gold, 0.22f * pk * fade);
            }
            // 命中后地面的焦印符阵（焦圈 + 朱砂刻度）
            float age = t - THit;
            if (age > 0f)
            {
                float k = PxMath.Seg(age, 0f, 0.14f) * fade;
                p.Ellipse(HitX, 1f, 15f, 4.4f, C_Char, 0.46f * k);
                PxArtBrush.GroundArray(p, HitX, 0.4f, 13.5f, 4.0f, 8, age * 1.6f, C_CinnD, C_Cinn, 1.2f, 0.85f * k * (1f - PxMath.Seg(age, 0.75f, 1.05f)));
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float fade = PxArtBrush.FadeTail(t, 1.5f, 0.24f);
            DrawPaper(p, t, fade);
            DrawFireLine(p, t, fade);
            DrawRuneBurst(p, t, fade);
            DrawAsh(p, t, fade);
        }

        // ---------- 1. 悬空黄纸符（蓄势：飘动、符纹逐笔亮起） ----------
        private void DrawPaper(PxPainter p, float t, float fade)
        {
            float k = PxMath.Smooth(0f, 0.10f, t) * (1f - PxMath.Smooth(TLaunch - 0.04f, TLaunch + 0.02f, t));
            if (k <= 0.02f) return;
            float bob = (float)Math.Sin(t * 6.2f) * 2.0f;
            float sway = (float)Math.Sin(t * 4.4f + 0.7f) * 2.2f;
            float cx = PaperX + sway, cy = PaperY + bob;
            float tilt = 0.16f * (float)Math.Sin(t * 4.4f);
            float lit = PxMath.Smooth(0.04f, 0.30f, t);          // 符纹逐笔点亮
            float w = 7f, h = 15f;                                // 半宽/半高
            PxStick.Fade(p, k * fade, () =>
            {
                // 纸身：带倾斜的四边形（顶边/底边左右错开，像纸在飘）
                float sk = tilt * h;
                float[] topL = { cx - w + sk, cy - h }, topR = { cx + w + sk, cy - h };
                float[] botR = { cx + w - sk * 0.8f + 1.4f, cy + h }, botL = { cx - w - sk * 0.8f - 1.4f, cy + h };
                p.Poly(new[] { topL, topR, botR, botL }, C_Char, 0.85f);
                p.Poly(new[]
                {
                    new[] { topL[0] + 1f, topL[1] + 1f }, new[] { topR[0] - 1f, topR[1] + 1f },
                    new[] { botR[0] - 1f, botR[1] - 1f }, new[] { botL[0] + 1f, botL[1] - 1f },
                }, C_Paper, 0.95f);
                // 左侧高光 / 右侧暗面折痕
                p.Poly(new[]
                {
                    new[] { topL[0] + 1.4f, topL[1] + 1f }, new[] { topL[0] + 3.2f, topL[1] + 1f },
                    new[] { botL[0] + 3.2f, botL[1] - 1f }, new[] { botL[0] + 1.4f, botL[1] - 1f },
                }, C_Hi, 0.85f);
                p.Line(cx + w * 0.35f + sk * 0.4f, cy - h + 2f, cx + w * 0.35f - sk * 0.2f, cy + h - 2f, C_PaperD, 0.75f);
                // 金边描线
                p.Line(topL[0], topL[1], topR[0], topR[1], C_Gold, 0.85f);
                p.Line(botL[0], botL[1], botR[0], botR[1], C_Gold, 0.8f);
                // 顶部符头（三横一竖的「敕」字骨架 + 朱砂点）
                p.Line(cx - 3.6f, cy - 10.5f, cx + 3.6f, cy - 10.5f, C_Cinn, 0.95f * lit);
                p.Line(cx - 4.4f, cy - 8.4f, cx + 4.4f, cy - 8.4f, C_Cinn, 0.95f * lit);
                p.Line(cx - 2.4f, cy - 6.2f, cx + 2.4f, cy - 6.2f, C_CinnD, 0.9f * lit);
                p.Line(cx, cy - 12.2f, cx, cy - 5.2f, C_CinnD, 0.9f * lit);
                // 腹部火纹：一条蜿蜒的朱砂曲线 + 三点火星
                for (int i = 0; i < 8; i++)
                {
                    float u = i / 7f;
                    if (u > lit) break;
                    float rx = cx + (float)Math.Sin(u * 9f) * 3.0f;
                    float ry = cy - 3.6f + u * 13f;
                    p.Circle(rx, ry, 1.15f, C_Cinn, 0.95f);
                    p.Dot(rx - 0.3f, ry - 0.3f, C_Hi, 0.75f);
                }
                p.Dot(cx, cy + 12f, C_Cinn, 0.9f * lit);
                // 纸角小火苗（符纸边缘受热卷起）
                PxArtBrush.Flame(p, cx - 5.5f, cy + 12.5f, 7f + 2f * (float)Math.Sin(t * 14f), 3.4f, 1.6f, 0.8f, t, 41, C_Cinn, C_Gold, C_Hi, 0.75f * lit);
                p.Glow(cx, cy, 22f, C_Gold, 0.20f * lit);
            });
        }

        // ---------- 2. 折卷成火线飞行（白芯橙焰 + 残影拖尾） ----------
        private void DrawFireLine(PxPainter p, float t, float fade)
        {
            float u = (t - TLaunch) / TFly;
            if (u < 0f)
            {
                // 临射前：纸身向内一折，朱砂线先抽亮
                float ch = PxMath.Seg(t, TLaunch - 0.09f, TLaunch);
                if (ch > 0.02f)
                {
                    float cx = PaperX + (float)Math.Sin(t * 4.4f + 0.7f) * 2.2f;
                    float cy = PaperY + (float)Math.Sin(t * 6.2f) * 2.0f;
                    p.Line(cx - 8f * (1f - ch), cy, cx + 8f * (1f - ch * 0.4f), cy, C_Gold, 0.8f * ch * fade);
                    p.Line(cx - 5f * ch, cy, cx + 5f * ch, cy, C_Hi, 0.9f * ch * fade);
                    p.Glow(cx, cy, 16f, C_Gold, 0.35f * ch * fade);
                }
                return;
            }
            if (u > 1.12f) return;
            float uu = Math.Min(u, 1f);
            float hx = FlyX(uu), hy = FlyY(uu);
            // 方向
            float ex = FlyX(Math.Min(1f, uu + 0.04f)) - FlyX(Math.Max(0f, uu - 0.04f));
            float ey = FlyY(Math.Min(1f, uu + 0.04f)) - FlyY(Math.Max(0f, uu - 0.04f));
            float el = (float)Math.Sqrt(ex * ex + ey * ey);
            if (el < 1e-3f) { ex = 1f; ey = 0f; el = 1f; }
            ex /= el; ey /= el;
            float endK = 1f - PxMath.Smooth(0.94f, 1.10f, u);

            // 残影火线（3 层错位渐淡 + 卷曲）
            PxStick.Smear(p, uu, 0.10f, 3, 0.55f, (pu) =>
            {
                if (pu < 0f) return;
                float px = FlyX(pu), py = FlyY(pu);
                float gx = FlyX(Math.Min(1f, pu + 0.04f)) - FlyX(Math.Max(0f, pu - 0.04f));
                float gy = FlyY(Math.Min(1f, pu + 0.04f)) - FlyY(Math.Max(0f, pu - 0.04f));
                float gl = (float)Math.Sqrt(gx * gx + gy * gy);
                if (gl < 1e-3f) { gx = 1f; gy = 0f; gl = 1f; }
                gx /= gl; gy /= gl;
                float tl = 18f;
                p.Line(px - gx * tl, py - gy * tl, px, py, C_DarkRed, 0.85f * endK * fade);
                p.Line(px - gx * tl * 0.6f, py - gy * tl * 0.6f, px, py, C_Cinn, 0.9f * endK * fade);
            });

            PxStick.Fade(p, endK * fade, () =>
            {
                float tl = 22f;
                // 外层橙红焰尾
                p.Line(hx - ex * tl, hy - ey * tl, hx, hy, C_CinnD, 0.9f);
                p.Line(hx - ex * tl * 0.72f, hy - ey * tl * 0.72f, hx, hy, C_Cinn, 0.95f);
                p.Line(hx - ex * tl * 0.45f, hy - ey * tl * 0.45f, hx, hy, C_Gold, 1f);
                // 白芯短火线
                p.Line(hx - ex * 10f, hy - ey * 10f, hx, hy, C_Hi, 1f);
                p.Line(hx - ex * 10f, hy - ey * 10f - 1f, hx - 1f, hy - 1.2f, C_Hi, 0.7f);
                // 线头折角（像纸卷的尖）
                p.Line(hx, hy, hx + ex * 4f - ey * 1.5f, hy + ey * 4f + ex * 1.5f, C_Paper, 0.95f);
                p.Glow(hx, hy, 14f, C_Gold, 0.42f);
                p.Glow(hx - ex * 8f, hy - ey * 8f, 10f, C_Cinn, 0.28f);
                // 火线上剥落的纸灰碎屑
                float step = PxStick.StepRand(t, 18f, 7);
                for (int i = 0; i < 5; i++)
                {
                    float s = 0.25f + 0.5f * PxStick.H(31, i, (int)step);
                    float ox = (PxStick.H(31, i, 21) - 0.5f) * 8f, oy = (PxStick.H(31, i, 22) - 0.5f) * 8f;
                    float fx = hx - ex * s * tl + ox, fy = hy - ey * s * tl + oy;
                    p.Dot(fx, fy, i % 2 == 0 ? C_Ash : C_Gold, 0.85f);
                }
            });
        }

        // ---------- 3. 符爆命中（朱砂金环 + 放射爻纹 + 暖芯圆闪） ----------
        private void DrawRuneBurst(PxPainter p, float t, float fade)
        {
            float age = t - THit;
            if (age < 0f) return;
            float k = fade;

            // 暖芯圆闪（圆融开花，非星爆）
            if (age < 0.20f)
            {
                float q = age / 0.20f;
                PxArtBrush.Bloom(p, HitX, HitY, 13f * (1f - q) + 3.2f, C_CinnD, C_Cinn, C_Hi, (1f - q) * 0.95f * k);
            }
            // 朱砂金环：两圈相反方向旋转的符阵环
            if (age < 0.42f)
            {
                float q = age / 0.42f;
                float rx = 6f + 24f * PxStick.EaseT(PxStick.Ease.Out, q);
                float ry = rx * 0.86f;
                float rk = (1f - q) * k;
                PxStick.Ring(p, HitX, HitY, rx, ry, 2.6f - 1.2f * q, q < 0.3f ? C_Hi : C_Gold, 0.9f * rk, 0f, 0f, 0);
                PxStick.Ring(p, HitX, HitY, rx * 0.74f, ry * 0.74f, 1.8f, C_Cinn, 0.85f * rk, 0.9f, age * 7f, 0);
                // 环上八枚朱砂符点
                for (int i = 0; i < 8; i++)
                {
                    float a = age * 3.2f + PxMath.TAU * i / 8f;
                    p.Circle(HitX + (float)Math.Cos(a) * rx, HitY + (float)Math.Sin(a) * ry, 1.5f, i % 2 == 0 ? C_Cinn : C_Gold, 0.95f * rk);
                }
            }
            // 放射爻纹：8 道短粗符条（每道两截带断口，像卦爻），径向飞出后停在半空闪两下
            float rk2 = PxMath.Seg(age, 0f, 0.07f) * (1f - PxMath.Seg(age, 0.34f, 0.62f)) * k;
            if (rk2 > 0.02f)
            {
                for (int i = 0; i < 8; i++)
                {
                    float a = -0.55f + PxMath.TAU * i / 8f + 0.12f * (float)Math.Sin(i * 2.7f);
                    float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a) * 0.92f;
                    float r0 = 13f + 9f * PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(age, 0f, 0.16f));
                    float r1 = r0 + 9f + (i % 3) * 2.2f;
                    uint col = i % 3 == 0 ? C_Hi : i % 3 == 1 ? C_Gold : C_Cinn;
                    PxStick.Seg(p, HitX + ca * r0, HitY + sa * r0, HitX + ca * (r0 + 4.5f), HitY + sa * (r0 + 4.5f), 2, col, 0.95f * rk2);
                    PxStick.Seg(p, HitX + ca * (r0 + 6.2f), HitY + sa * (r0 + 6.2f), HitX + ca * r1, HitY + sa * r1, 2, col, 0.9f * rk2);
                }
            }
            // 细金冲击圈
            if (age < 0.30f)
            {
                float q = age / 0.30f;
                float rx = 16f + 26f * PxStick.EaseT(PxStick.Ease.Snap, q);
                PxStick.Ring(p, HitX, HitY, rx, rx * 0.92f, 1.4f, C_Paper, 0.7f * (1f - q) * k);
            }
            // 爆点火星
            PxStick.Sparks(p, HitX, HitY, t, THit + 0.01f, 0.42f, 14, -2.9f, 0.3f, 30f, 86f, 120f, 71,
                new[] { C_Hi, C_Gold, C_Cinn }, 1f, 1.4f);
        }

        // ---------- 4. 纸灰片旋转飘落 + 余烟 ----------
        private void DrawAsh(PxPainter p, float t, float fade)
        {
            float age = t - THit;
            if (age <= 0f) return;
            for (int i = 0; i < 10; i++)
            {
                float a0 = 0.02f + 0.035f * i;
                float ag = age - a0;
                if (ag <= 0f) continue;
                float life = 0.62f + 0.2f * PxStick.H(61, i, 1);
                if (ag > life) continue;
                float u = ag / life;
                float ang = -2.75f + 2.35f * PxStick.H(61, i, 2);
                float sp = 16f + 30f * PxStick.H(61, i, 3);
                float x = HitX + (float)Math.Cos(ang) * sp * ag + 5f * (float)Math.Sin(ag * 7f + i * 1.3f);
                float y = HitY + (float)Math.Sin(ang) * sp * ag + 34f * ag * ag + 8f * ag;
                float lk = (1f - PxMath.Smooth(0.62f, 1f, u)) * fade;
                if (lk <= 0.03f) continue;
                uint col = u < 0.22f ? C_Cinn : u < 0.5f ? C_Gold : u < 0.75f ? C_Ash : C_Smoke;
                // 旋转的纸灰片：随相位翻面，宽窄变化
                float flip = (float)Math.Sin(ag * 16f + i * 1.9f);
                float w = 1.2f + 1.8f * Math.Abs(flip);
                p.Ellipse(x, y, w, 0.9f + 0.7f * Math.Abs(flip), col, 0.9f * lk);
                if (flip > 0.2f) p.Dot(x - 0.4f, y - 0.4f, C_Hi, 0.65f * lk);
                if (u < 0.4f) p.Glow(x, y, 3.4f, C_Gold, 0.18f * lk);
            }
            // 余烟三缕
            for (int i = 0; i < 3; i++)
            {
                float a0 = 0.10f + i * 0.16f;
                float u = (age - a0) / 0.72f;
                if (u <= 0f || u >= 1f) continue;
                PxArtBrush.Smoke(p, HitX - 5f + i * 5f, -2f, u, 0.85f * fade, 81 + i, C_Smoke, 15f + i * 2f);
            }
        }
    }
}