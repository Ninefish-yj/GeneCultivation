using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火衣·浮膜（tq_huoyi_mo）：C 阶「火衣」普攻起手 · 专属意象特效。
    /// 意象：颈侧浮起一层极淡的暗红热膜，像一件贴身的薄纱火衣自颈向下铺开，下摆如火焰波浪起伏，
    /// 膜内火纹流动、边缘一线亮橙描边，脚下亮起守护阵纹；最后整件膜自下而上收回颈侧一点火星散尽。
    /// 分镜：颈侧聚热 → 热膜展衣（领口/肩弧/波浪下摆）→ 脉动护体 → 收衣散星。
    /// 不使用通用星爆；命中/受击拍是热膜鼓胀脉动 + 地面热浪环（无刺）。
    /// </summary>
    public sealed class PxTechHuoyiMo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoyi_mo", "火衣·浮膜", 204, 136, 102, 112, 2.0f, 30, "ground");

        private float _t;

        private static readonly uint C_Hi = PxColor.Hex("#FFE2A8");
        private static readonly uint C_Bright = PxColor.Hex("#FF9A3A");
        private static readonly uint C_Orange = PxColor.Hex("#F0581E");
        private static readonly uint C_Film = PxColor.Hex("#A82818");
        private static readonly uint C_FilmD = PxColor.Hex("#6E1810");
        private static readonly uint C_Char = PxColor.Hex("#3A140C");
        private static readonly uint C_Smoke = PxColor.Hex("#8A6A58");

        private const float NeckY = -80f, HemiY = -8f;
        private const float H = 70f;                         // 膜全长（颈→下摆）
        private const float TStart = 0.26f, TFull = 0.78f;    // 展膜
        private const float TCollapse0 = 1.52f, TCollapse1 = 1.88f;

        public void Update(float dt) { _t += dt; }

        // 膜在 v（0 颈口 → 1 下摆）处的半宽
        private static float HalfW(float v)
        {
            return 13f + 20f * PxMath.Smooth(0.02f, 0.42f, v) + 4.5f * v;
        }
        // 下摆波浪线（按 x 起伏）
        private static float HemY(float x, float t)
        {
            return HemiY + 3.6f * (float)Math.Sin(x * 0.30f - t * 2.8f) + 1.8f * (float)Math.Sin(x * 0.14f + t * 1.9f);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float fade = PxArtBrush.FadeTail(t, 2.0f, 0.26f);
            PxArtBrush.GroundShadow(p, 32f, 8f, C_Char, 0.46f * fade);
            // 脚下守护阵纹：展膜时亮起，收衣时熄灭
            float arrK = PxMath.Smooth(TStart, TFull, t) * (1f - PxMath.Smooth(TCollapse0, TCollapse1, t)) * fade;
            if (arrK > 0.02f)
            {
                float pulse = 1f + 0.10f * PxStick.Pulse(t, 0.86f, 0.10f, 0.22f, 0.30f);
                PxArtBrush.GroundArray(p, 0f, 0.5f, 38f * pulse, 9f * pulse, 12, t * 0.45f, C_Orange, C_Bright, 1.3f, 0.66f * arrK);
                PxStick.Ring(p, 0f, 0.5f, 30f, 7.2f, 1.1f, C_Film, 0.55f * arrK, 1.2f, -t * 0.8f, 0);
            }
            // 收衣瞬间：地面热浪环（圆环，无刺）
            float ca = t - TCollapse1 + 0.10f;
            if (ca > 0f && ca < 0.34f)
            {
                float q = ca / 0.34f;
                float rx = 14f + 34f * PxStick.EaseT(PxStick.Ease.Out, q);
                PxStick.Ring(p, 0f, 0.5f, rx, rx * 0.24f, 1.8f, q < 0.4f ? C_Hi : C_Orange, 0.8f * (1f - q) * fade);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float fade = PxArtBrush.FadeTail(t, 2.0f, 0.26f);
            DrawGather(p, t, fade);
            DrawMembrane(p, t, fade);
            DrawFilaments(p, t, fade);
            DrawEmbers(p, t, fade);
        }

        // ---------- 1. 颈侧聚热（蓄势） ----------
        private void DrawGather(PxPainter p, float t, float fade)
        {
            float gk = PxMath.Smooth(0.02f, 0.20f, t) * (1f - PxMath.Smooth(TStart, TStart + 0.16f, t));
            if (gk <= 0.02f) return;
            for (int side = -1; side <= 1; side += 2)
            {
                float cx = side * (14f + 10f * (1f - PxMath.Smooth(0f, 0.24f, t)));
                float cy = NeckY + 1f;
                p.Glow(cx, cy, 14f, C_Orange, 0.34f * gk * fade);
                for (int i = 0; i < 5; i++)
                {
                    float u = PxMath.Fract(t * 2.6f + i * 0.23f + (side > 0 ? 0.4f : 0f));
                    float ang = -1.2f + 2.4f * PxStick.H(11, i, side + 2);
                    float r = 22f * (1f - u);
                    float px = cx + (float)Math.Cos(ang) * r * side;
                    float py = cy + (float)Math.Sin(ang) * r * 0.8f;
                    p.Dot(px, py, u < 0.5f ? C_Hi : C_Bright, 0.9f * gk * fade * (1f - u * 0.5f));
                }
            }
        }

        // ---------- 2. 热膜本体（展衣 / 脉动 / 收衣） ----------
        private void DrawMembrane(PxPainter p, float t, float fade)
        {
            float rev;
            if (t < TFull) rev = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, TStart, TFull));
            else if (t < TCollapse0) rev = 1f;
            else if (t < TCollapse1) rev = 1f - PxStick.EaseT(PxStick.Ease.In, PxMath.Seg(t, TCollapse0, TCollapse1));
            else return;
            if (rev <= 0.015f) return;

            float pulse = PxStick.Pulse(t, 0.84f, 0.10f, 0.24f, 0.30f);
            float breathe = (float)Math.Sin(t * 3.4f) * 0.035f;
            float flare = 0.82f + 0.28f * pulse + breathe;      // 整体亮度
            float bodyK = fade * PxMath.Smooth(0f, 0.06f, rev);
            float sway = 1.6f * (float)Math.Sin(t * 2.6f);       // 衣摆整体轻摆
            float yFloor = NeckY + rev * H;                      // 当前显形到的最下沿附近

            // 2a. 半透明暗红膜体 + 内部竖向火纹流线（逐像素 Shade，低 alpha 抖动成纱感）
            float sx0 = -40f, sx1 = 40f;
            float sy0 = NeckY - 4f;
            float sy1 = Math.Max(yFloor, HemY(0f, t) - 5f);
            p.Shade(sx0, sy0, sx1, sy1, (x, y, o) =>
            {
                float v = (y - NeckY) / H;
                if (v < 0.02f || v > rev) return;
                float xx = x - sway * v * v;
                float hw = HalfW(v) + (1.6f + 1.4f * pulse) * v;
                if (Math.Abs(xx) > hw) return;
                float hem = HemY(xx, t);
                if (y > hem) return;
                // 膜内流线：竖向上升的火纹（按 x 错相位），越靠下摆越亮
                float lane = (float)Math.Sin(xx * 0.52f + y * 0.07f + t * 4.2f);
                float lane2 = (float)Math.Sin(xx * 0.21f - y * 0.10f - t * 2.6f + 1.3f);
                float flow = lane * 0.6f + lane2 * 0.4f;
                // 边缘聚亮（膜边像被火舔亮），中部保留薄纱透感
                float edge = PxMath.Clamp((Math.Abs(xx) / hw - 0.62f) / 0.38f);
                float hemBand = PxMath.Clamp((y - (hem - 9f)) / 9f);
                float a = 0.20f + 0.11f * v + 0.17f * edge + 0.15f * hemBand;
                if (flow > 0.42f) { o.C = flow > 0.78f ? C_Orange : C_Film; a += 0.16f; }
                else if (flow < -0.30f) { o.C = C_FilmD; a -= 0.06f; }
                else o.C = C_Film;
                if (flow > 0.90f) o.C = C_Bright;
                o.A = PxMath.Clamp(a, 0.05f, 0.72f) * bodyK * (0.9f + 0.35f * pulse);
            });

            // 2b. 领口环（颈下一圈亮橙领线）
            p.Ellipse(0f, NeckY + 1f, 14f + 1.8f * pulse, 3.2f, C_Orange, 0.9f * bodyK * PxMath.Smooth(0f, 0.14f, rev));
            p.Ellipse(0f, NeckY + 0.4f, 11.5f + 1.6f * pulse, 2.2f, C_Film, 0.85f * bodyK * PxMath.Smooth(0f, 0.14f, rev));
            p.Ellipse(0f, NeckY, 9.5f, 1.4f, C_Bright, 0.85f * bodyK * flare * PxMath.Smooth(0f, 0.14f, rev));

            // 2c. 左右肩线 + 侧边描线（发光橙边，逐段到 rev）
            int steps = 26;
            for (int side = -1; side <= 1; side += 2)
            {
                float px0 = 0f, py0 = 0f;
                for (int i = 0; i <= steps; i++)
                {
                    float v = rev * i / steps;
                    if (v < 0.01f) continue;
                    float hw = HalfW(v) + (1.6f + 1.4f * pulse) * v;
                    float x = side * hw + sway * v * v;
                    float y = NeckY + H * v;
                    if (v > 0.92f) y = Math.Min(y, HemY(x, t));
                    if (i > 0)
                    {
                        float ek = (0.72f + 0.30f * v + 0.25f * pulse) * bodyK;
                        p.GlowLine(px0, py0, x, y, 3.2f, C_Orange, 0.22f * ek);
                        p.Line(px0, py0, x, y, C_Bright, PxMath.Clamp(0.82f * ek, 0f, 1f));
                        p.Line(px0, py0 - 0.8f, x, y - 0.8f, C_Hi, PxMath.Clamp(0.42f * ek, 0f, 1f));
                    }
                    px0 = x; py0 = y;
                }
            }

            // 2d. 下摆波浪描边（只在下摆已展开时出现：rev 接近 1）
            float hemK = PxMath.Smooth(0.86f, 1f, rev) * bodyK;
            if (hemK > 0.02f)
            {
                float prevX = 0f, prevY = 0f; bool has = false;
                for (int i = 0; i <= 64; i++)
                {
                    float x = -36f + 72f * i / 64f;
                    float v = 1f;
                    float xx = x;       // 下摆处随摆动偏移
                    float hw = HalfW(1f) + (1.6f + 1.4f * pulse) * 1f;
                    if (Math.Abs(xx) > hw) { has = false; continue; }
                    float y = HemY(xx, t);
                    if (has)
                    {
                        float flap = 0.72f + 0.28f * (float)Math.Sin(xx * 0.30f - t * 2.8f + 1.1f);
                        float ek = hemK * flap * (0.85f + 0.35f * pulse);
                        p.GlowLine(prevX, prevY, xx, y, 4.4f, C_Orange, 0.24f * ek);
                        p.Line(prevX, prevY, xx, y, C_Bright, PxMath.Clamp(0.9f * ek, 0f, 1f));
                        p.Line(prevX, prevY - 1f, xx, y - 1f, C_Hi, PxMath.Clamp(0.5f * ek, 0f, 1f));
                    }
                    prevX = xx; prevY = y; has = true;
                }
            }

            // 2e. 受击/脉动拍：一圈贴膜向外鼓出的热环
            if (pulse > 0.03f)
            {
                float pr = 28f + 14f * pulse;
                PxStick.Ring(p, 0f, -40f, pr, pr * 1.15f, 1.6f, C_Bright, 0.40f * pulse * fade, 1.4f, t * 1.6f, 0);
            }
        }

        // ---------- 3. 膜缘火丝（薄纱边缘被热流舔出的细火舌） ----------
        private void DrawFilaments(PxPainter p, float t, float fade)
        {
            float k = PxMath.Smooth(TFull - 0.08f, TFull + 0.05f, t) * (1f - PxMath.Smooth(TCollapse0 - 0.12f, TCollapse0 + 0.06f, t)) * fade;
            if (k <= 0.02f) return;
            float pulse = PxStick.Pulse(t, 0.84f, 0.10f, 0.24f, 0.30f);
            for (int i = 0; i < 8; i++)
            {
                float x = -28f + 56f * i / 7f;
                float y = HemY(x, t) + 0.5f;
                float h = 7f + 4f * PxStick.H(27, i, 1) + 5f * pulse + 2.2f * (float)Math.Sin(t * 9f + i * 1.3f);
                float w = 3.0f + 1.2f * PxStick.H(27, i, 2);
                PxArtBrush.Flame(p, x, y, h, w, 1.2f * (float)Math.Sin(i * 1.7f), 1.2f, t, 27 + i, C_Orange, C_Bright, C_Hi, 0.62f * k);
            }
            // 肩侧上舔的小火舌
            for (int side = -1; side <= 1; side += 2)
            {
                PxArtBrush.Flame(p, side * 27f, -64f + 2f * (float)Math.Sin(t * 7f), 9f + 4f * pulse, 4.2f, side * 2f, 1.0f, t, 37 + side, C_Orange, C_Bright, C_Hi, 0.55f * k);
            }
        }

        // ---------- 4. 上升余烬 + 收衣散星 + 颈口余烟 ----------
        private void DrawEmbers(PxPainter p, float t, float fade)
        {
            float live = PxMath.Smooth(TStart + 0.12f, TFull, t) * (1f - PxMath.Smooth(TCollapse1 - 0.06f, TCollapse1 + 0.06f, t)) * fade;
            if (live > 0.02f)
            {
                for (int i = 0; i < 16; i++)
                {
                    float per = 0.70f + 0.35f * PxStick.H(41, i, 1);
                    float ph = PxMath.Fract(t / per + PxStick.H(41, i, 2));
                    if (ph < 0.08f) continue;
                    float u = (ph - 0.08f) / 0.92f;
                    float x0 = -32f + 64f * PxStick.H(41, i, 3);
                    float x = x0 + 4f * (float)Math.Sin(u * 6f + i * 1.1f) + u * (PxStick.H(41, i, 4) - 0.5f) * 10f;
                    float y = -14f - 78f * u;
                    float ek = (1f - u) * (1f - u * 0.4f) * live;
                    uint col = u < 0.35f ? C_Hi : u < 0.7f ? C_Bright : C_Orange;
                    p.Dot(x, y, col, PxMath.Clamp(ek * 1.2f, 0f, 1f));
                    if (u < 0.5f) p.Glow(x, y, 3.0f, C_Orange, 0.20f * ek);
                }
            }
            // 收衣瞬间：颈侧一点爆散火星
            float ca = t - (TCollapse1 - 0.06f);
            if (ca > 0f && ca < 0.42f)
            {
                float u = ca / 0.42f;
                float cxk = 0f, cyk = NeckY + 2f;
                p.Glow(cxk, cyk, 20f, C_Orange, 0.45f * (1f - u) * fade);
                for (int i = 0; i < 12; i++)
                {
                    float a = PxMath.TAU * i / 12f + 0.3f * PxStick.H(51, i, 1);
                    float sp = 22f + 26f * PxStick.H(51, i, 2);
                    float px = cxk + (float)Math.Cos(a) * sp * ca;
                    float py = cyk + (float)Math.Sin(a) * sp * ca * 0.8f - 10f * ca * ca;
                    float ek = 1f - PxMath.Smooth(0.35f, 1f, u);
                    p.Dot(px, py, u < 0.4f ? C_Hi : C_Bright, ek * fade);
                    p.Line(px - (float)Math.Cos(a) * 3f, py - (float)Math.Sin(a) * 2.4f, px, py, C_Orange, 0.7f * ek * fade);
                }
                // 颈口余烟
                PxArtBrush.Smoke(p, 0f, NeckY, u, 0.8f * (1f - u * 0.4f), 57, C_Smoke, 18f);
            }
        }
    }
}