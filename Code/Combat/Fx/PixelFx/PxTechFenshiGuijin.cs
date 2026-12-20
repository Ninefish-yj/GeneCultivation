using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚世·一世归烬（tq_fenshi_guijin）：SSS 阶「焚世」终局大招 · 专属意象特效。
    /// 意象：一轮「火世」先在身后压成一圈暗环（日蚀暗环 + 同心环），环心一亮，巨炽轮炸开：
    /// 白金芯 / 琥珀 / 橙 / 暗红四层火轮带湍流焰边与旋转火旋臂，天顶倒垂火帘，多层弧形火浪向四周铺开，地裂成熔池；
    /// 随后漫天火星被吸回、火焰急缩成暗红，一大圈暖灰烬如雪落下，地面落成一圈烬环（灰堆 + 暗红余烬点）与残烟。
    /// 分镜：暗环蓄势/火星内聚 → 环心一亮 → 焚天火轮/火浪/火帘 → 收束归烬（灰烬飘落/烬环）→ 余韵。
    /// 不使用通用星爆；核心命中形态是圆融炽轮（分层圆盘）+ 椭圆火浪环。
    /// </summary>
    public sealed class PxTechFenshiGuijin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenshi_guijin", "焚世·一世归烬", 252, 166, 126, 138, 3.2f, 30, "ground");

        private float _t;

        private static readonly uint C_Hi = PxColor.Hex("#FFF6DC");
        private static readonly uint C_Gold = PxColor.Hex("#FFD060");
        private static readonly uint C_Amber = PxColor.Hex("#FFA832");
        private static readonly uint C_Bright = PxColor.Hex("#FF7622");
        private static readonly uint C_Body = PxColor.Hex("#E43E16");
        private static readonly uint C_Crim = PxColor.Hex("#B02210");
        private static readonly uint C_DarkR = PxColor.Hex("#76160C");
        private static readonly uint C_Char = PxColor.Hex("#2E120C");
        private static readonly uint C_AshW = PxColor.Hex("#D8B48C");
        private static readonly uint C_Ash = PxColor.Hex("#A88868");
        private static readonly uint C_AshD = PxColor.Hex("#6E5850");
        private static readonly uint C_Smoke = PxColor.Hex("#8A6A58");

        private const float CX = 0f, CY = -70f;        // 火世之轮中心
        private const float TDawn = 0.72f;              // 环心一亮
        private const float TBlaze = 0.95f;             // 焚天起
        private const float TConv = 1.88f, TConvE = 2.55f;   // 收束归烬
        private const float TAsh = 2.52f;               // 余韵

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float fade = PxArtBrush.FadeTail(t, 3.2f, 0.42f);
            PxArtBrush.GroundShadow(p, 42f, 10f, C_Char, 0.36f * fade);

            // 蓄势：地面大焦环 + 收拢阵纹
            float chg = PxMath.Smooth(0.02f, 0.20f, t) * fade;
            if (chg > 0.02f)
            {
                float burn = PxMath.Smooth(TDawn, TBlaze + 0.25f, t);
                float cool = 1f - 0.55f * PxMath.Smooth(TConv, TConvE + 0.3f, t);
                p.Ellipse(0f, -1f, 44f + 5f * burn, 10f + 1.6f * burn, C_Char, 0.38f * chg);
                p.Ellipse(0f, -1.4f, 37f + 5f * burn, 8.4f + 1.2f * burn, PxColor.Mix(C_DarkR, C_Body, 0.45f * burn), 0.30f * chg * burn * cool);
            }
            // 蓄势阵纹：向心收紧，归烬时熄灭
            float arrK = PxMath.Smooth(0.04f, 0.22f, t) * (1f - PxMath.Smooth(TConv + 0.1f, TConvE, t)) * fade;
            if (arrK > 0.02f)
            {
                float tight = PxStick.EaseT(PxStick.Ease.In, PxMath.Seg(t, 0.05f, TDawn + 0.12f));
                float rx = 62f - 24f * tight, ry = 15f - 6f * tight;
                PxArtBrush.GroundArray(p, 0f, -2f, rx, ry, 16, t * (1.2f + 2.4f * tight), C_DarkR, C_Body, 1.4f, 0.52f * arrK);
                PxStick.Ring(p, 0f, -2f, rx * 0.62f, ry * 0.62f, 1.2f, C_Amber, 0.50f * arrK * tight, 1.0f, -t * 2.2f, 0);
            }
            // 焚天期：地面熔池（裂开的熔红池 + 3 条短裂）
            float pool = PxMath.Seg(t, TBlaze + 0.05f, TBlaze + 0.35f) * (1f - PxMath.Smooth(TConvE - 0.05f, TConvE + 0.35f, t)) * fade;
            if (pool > 0.02f)
            {
                float flick = 0.82f + 0.18f * (float)Math.Sin(t * 9f);
                p.Ellipse(0f, -1.5f, 38f, 9.5f, C_DarkR, 0.80f * pool);
                p.Ellipse(0f, -1.8f, 28f, 6.7f, PxColor.Mix(C_Crim, C_Body, 0.5f + 0.5f * flick), 0.78f * pool);
                p.Ellipse(0f, -2.1f, 16f, 3.8f, PxColor.Mix(C_Body, C_Amber, flick), 0.72f * pool * flick);
                for (int i = 0; i < 5; i++)
                {
                    float a = 0.4f + i * 1.25f;
                    float ex = (float)Math.Cos(a) * 52f, ey = -1.5f + (float)Math.Sin(a) * 52f * 0.22f;
                    p.Line((float)Math.Cos(a) * 30f, -1.8f + (float)Math.Sin(a) * 30f * 0.22f, ex, ey, C_Body, 0.85f * pool);
                    p.Line((float)Math.Cos(a) * 32f, -3.6f + (float)Math.Sin(a) * 32f * 0.22f, ex, ey - 1.5f, C_Char, 0.85f * pool);
                }
            }
            // 归烬后：地面烬环（灰堆环 + 暗红余烬点），一直留到余韵
            float ringK = PxMath.Smooth(TConvE - 0.22f, TConvE + 0.10f, t) * fade;
            if (ringK > 0.02f)
            {
                float rk = ringK * (1f - 0.35f * PxMath.Smooth(TAsh + 0.1f, 3.2f, t));
                PxStick.Ring(p, 0f, -2f, 46f, 11.5f, 4.2f, C_AshD, 0.72f * rk, 0f, 0f, 0);
                PxStick.Ring(p, 0f, -2.4f, 44f, 10.6f, 1.8f, C_Ash, 0.70f * rk, 0f, 0f, 0);
                // 环上灰堆与未熄的余烬点
                for (int i = 0; i < 14; i++)
                {
                    float a = PxMath.TAU * i / 14f + 0.3f;
                    float x = (float)Math.Cos(a) * 45.5f, y = -2.4f + (float)Math.Sin(a) * 11f;
                    float hr = 2.6f + 1.6f * PxStick.H(211, i, 1);
                    p.Ellipse(x, y, hr, hr * 0.6f, i % 3 == 0 ? C_Ash : C_AshW, 0.78f * rk);
                    if (i % 2 == 0)
                    {
                        float ek = 0.55f + 0.45f * (float)Math.Sin(t * 4.5f + i * 1.9f);
                        p.Dot(x + 1.5f, y - 1.2f, C_Body, 0.85f * rk * ek);
                        if (ek > 0.7f) p.Glow(x + 1.5f, y - 1.2f, 3.4f, C_DarkR, 0.22f * rk * ek);
                    }
                }
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float fade = PxArtBrush.FadeTail(t, 3.2f, 0.42f);
            DrawCharge(p, t, fade);
            DrawFireWheel(p, t, fade);
            DrawWaves(p, t, fade);
            DrawCurtain(p, t, fade);
            DrawConvergeFx(p, t, fade);
            DrawAsh(p, t, fade, false);
        }

        // ---------- 1. 蓄势：日蚀暗环 + 同心环 + 向内聚的火星 ----------
        private void DrawCharge(PxPainter p, float t, float fade)
        {
            float g = PxMath.Smooth(0.02f, 0.16f, t) * (1f - PxMath.Smooth(TDawn + 0.04f, TBlaze + 0.06f, t));
            if (g <= 0.02f) return;
            float grow = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, 0.02f, 0.50f));   // 暗环从无到有
            float R = 30f * grow + 1.2f * (float)Math.Sin(t * 12f);

            // 日蚀暗环：外缘暗红描边 + 环体炭黑 + 内缘一线暗红
            if (R > 3f)
            {
                p.Circle(CX, CY, R + 2.2f, C_Crim, 0.85f * g * fade);
                p.Circle(CX, CY, R, C_DarkR, 0.94f * g * fade);
                p.Circle(CX, CY, R - 3.2f, C_Char, 0.96f * g * fade);
                p.Circle(CX, CY, Math.Max(1f, R - 8.5f), C_DarkR, 0.90f * g * fade);
                p.Circle(CX, CY, Math.Max(1f, R - 12.5f), C_Char, 0.94f * g * fade);
            }
            // 同心细环（两圈闪动）
            PxStick.Ring(p, CX, CY, 40f + 3f * (float)Math.Sin(t * 6f), 40f + 3f * (float)Math.Sin(t * 6f), 1.1f, C_Crim, 0.55f * g * fade, 1.3f, t * 1.8f, 0);
            PxStick.Ring(p, CX, CY, 47f, 47f, 1.0f, C_DarkR, 0.45f * g * fade, 0.9f, -t * 1.4f, 0);
            // 环心一粒极亮的小核（越近一亮越亮）
            float coreK = PxMath.Seg(t, 0.30f, TDawn);
            if (coreK > 0.02f)
            {
                PxArtBrush.Bloom(p, CX, CY, 2.2f + 4.2f * coreK + 0.5f * (float)Math.Sin(t * 26f), C_Body, C_Gold, C_Hi, 0.80f * coreK * g * fade);
            }
            // 四周被吸向环心的火星（外→内）
            for (int i = 0; i < 16; i++)
            {
                float a = PxStick.H(221, i, 1) * PxMath.TAU + t * 0.8f;
                float u = PxMath.Fract(t * 1.35f + PxStick.H(221, i, 2));
                float r = 68f * (1f - u);
                float x = CX + (float)Math.Cos(a) * r, y = CY + (float)Math.Sin(a) * r * 0.80f;
                float ek = (0.25f + 0.75f * u) * g * fade;
                p.Dot(x, y, u > 0.7f ? C_Hi : u > 0.4f ? C_Gold : C_Bright, PxMath.Clamp(ek, 0f, 1f));
                float a2 = a + 0.16f;
                p.Line(CX + (float)Math.Cos(a2) * (r + 5f), CY + (float)Math.Sin(a2) * (r + 5f) * 0.80f, x, y, C_Body, 0.60f * ek);
            }
        }

        // ---------- 2. 火世之轮：四层炽轮 + 湍流焰边 + 旋转火旋臂 + 日珥弧 ----------
        private void DrawFireWheel(PxPainter p, float t, float fade)
        {
            if (t < TDawn - 0.01f) return;
            float grow = PxStick.EaseT(PxStick.Ease.OutBack, PxMath.Seg(t, TDawn, TBlaze + 0.16f));
            float billow = PxMath.Smooth(TBlaze - 0.05f, TBlaze + 0.42f, t);
            float conv = PxStick.EaseT(PxStick.Ease.In, PxMath.Seg(t, TConv, TConvE));   // 0→1 收束
            float K = fade * PxMath.Smooth(TDawn - 0.01f, TDawn + 0.05f, t);
            if (K <= 0.02f) return;

            float R0 = (24f + 6f * billow) * grow * (1f - 0.72f * conv);
            if (R0 < 2f) return;
            float breathe = 1f + 0.035f * (float)Math.Sin(t * 7f) + 0.05f * PxStick.Pulse(t, TDawn, 0.04f, 0.06f, 0.20f);
            float R = R0 * breathe;
            float dim = 1f - 0.62f * conv;
            uint cDark = PxColor.Mix(C_DarkR, C_Char, 0.55f * conv);
            uint cBody = PxColor.Mix(C_Body, C_DarkR, 0.55f * conv);
            uint cBrt = PxColor.Mix(C_Bright, C_Crim, 0.55f * conv);
            uint cAmb = PxColor.Mix(C_Amber, C_Body, 0.60f * conv);
            uint cGld = PxColor.Mix(C_Gold, C_Crim, 0.45f * conv);
            uint cHi = PxColor.Mix(C_Hi, C_Amber, 0.45f * conv);

            // 2a. 湍流外焰边：半径随角度起伏的暗红外缘（逐像素 Shade，一次成型）
            int seed = 231;
            float rmax = R + 7.5f;
            p.Shade(CX - rmax, CY - rmax, CX + rmax, CY + rmax, (x, y, o) =>
            {
                float dx = x - CX, dy = y - CY;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > rmax) return;
                float ang = (float)Math.Atan2(dy, dx);
                float edge = R + 2.4f * (float)Math.Sin(ang * 5f + t * 6.5f) + 1.8f * (float)Math.Sin(ang * 9f - t * 8.5f + 1.3f)
                             + 1.3f * (float)Math.Sin(ang * 14f + t * 11f + 0.6f);
                if (d > edge) return;
                float u = d / Math.Max(1f, R);
                if (u > 0.90f) { o.C = cDark; o.A = 0.96f; return; }
                if (u > 0.74f) { o.C = cBody; o.A = 0.97f; return; }
                if (u > 0.52f) { o.C = cBrt; o.A = 0.98f; return; }
                if (u > 0.34f) { o.C = cAmb; o.A = 0.98f; return; }
                if (u > 0.18f) { o.C = cGld; o.A = 0.98f; return; }
                o.C = cHi; o.A = 1f;
            });
            float gk = 0.26f * dim * K;
            p.Glow(CX, CY, R * 1.55f, cBody, gk * (1f + 0.5f * billow));

            // 2b. 旋转火旋臂（4 条从芯旋出的亮臂，方向随 t 转）
            if (R > 8f)
            {
                int arms = 4;
                for (int a = 0; a < arms; a++)
                {
                    float a0 = PxMath.TAU * a / arms + t * 1.6f;
                    float span = 1.25f + 0.22f * (float)Math.Sin(t * 3.1f + a);
                    float px = 0f, py = 0f; bool has = false;
                    int steps = 12;
                    for (int s = 0; s <= steps; s++)
                    {
                        float u = s / (float)steps;
                        float ang = a0 + span * u;
                        float rr = R * (0.16f + 0.82f * u) * (1f - 0.10f * u * (float)Math.Sin(t * 8f + a));
                        float x = CX + (float)Math.Cos(ang) * rr, y = CY + (float)Math.Sin(ang) * rr * (0.94f + 0.06f * billow);
                        if (has)
                        {
                            uint col = u < 0.30f ? cHi : u < 0.58f ? cGld : u < 0.82f ? cAmb : cBrt;
                            PxStick.Seg(p, px, py, x, y, u < 0.55f ? 2 : 1, col, (0.92f - 0.30f * u) * K);
                        }
                        px = x; py = y; has = true;
                    }
                }
            }
            // 2c. 环缘日珥弧（3 道拱起的亮焰弧，贴在轮缘上跳动）
            if (R > 7f)
            {
                for (int i = 0; i < 3; i++)
                {
                    float a0 = t * 0.9f + PxMath.TAU * i / 3f + 0.4f;
                    float r = R + 2.6f + 1.2f * (float)Math.Sin(t * 9f + i * 2f);
                    PxStick.Arc(p, CX, CY, r, a0, a0 + 0.62f + 0.10f * (float)Math.Sin(t * 6f + i), C_Amber, 0.82f * dim * K, 1f, 2.2f);
                    PxStick.Arc(p, CX, CY, r + 1.4f, a0 + 0.10f, a0 + 0.46f, C_Gold, 0.72f * dim * K, 1f, 1.2f);
                }
            }
        }

        // ---------- 3. 火浪：多层弧形火浪向四周铺开（椭圆环 + 顶弧） ----------
        private void DrawWaves(PxPainter p, float t, float fade)
        {
            if (t < TBlaze) return;
            for (int i = 0; i < 3; i++)
            {
                float t0 = TBlaze + i * 0.14f;
                float q = PxMath.Seg(t, t0, t0 + 0.66f);
                if (q <= 0f || q >= 1f) continue;
                float e = PxStick.EaseT(PxStick.Ease.Out, q);
                float rx = 26f + 76f * e, ry = 17f + 44f * e;
                float a = (1f - q) * (1f - q) * 0.86f * fade;
                uint col = i == 0 ? (q < 0.30f ? C_Gold : C_Amber) : i == 1 ? C_Bright : C_Body;
                PxStick.Ring(p, CX, CY, rx, ry, 3.0f - 1.3f * q, col, a, 0f, 0f, 0);
                if (i == 0) PxStick.Ring(p, CX, CY, rx * 0.94f, ry * 0.94f, 1.2f, C_Hi, 0.55f * a, 0f, 0f, 0);
            }
            // 顶弧火浪：两道自轮顶向左右铺开的宽弧
            float wq = PxMath.Seg(t, TBlaze + 0.02f, TBlaze + 0.60f);
            if (wq > 0f && wq < 1f)
            {
                float e = PxStick.EaseT(PxStick.Ease.Out, wq);
                float wk = (1f - wq) * fade;
                PxStick.Arc(p, CX, CY + 22f, 34f + 54f * e, -2.62f, -0.52f, C_Amber, 0.72f * wk, 0.86f, 2.8f);
                PxStick.Arc(p, CX, CY + 30f, 26f + 44f * e, -2.45f, -0.70f, C_Body, 0.62f * wk, 0.86f, 2.2f);
                PxStick.Arc(p, CX, CY + 18f, 30f + 48f * e, -2.45f, -0.70f, C_Hi, 0.46f * wk, 0.86f, 1.1f);
            }
        }

        // ---------- 4. 天顶倒垂火帘（焚天：多条火柱自顶垂下） ----------
        private void DrawCurtain(PxPainter p, float t, float fade)
        {
            float ck = PxMath.Smooth(TBlaze, TBlaze + 0.22f, t) * (1f - PxMath.Smooth(TConv - 0.05f, TConvE - 0.12f, t));
            if (ck <= 0.02f) return;
            int n = 6;
            for (int i = 0; i < n; i++)
            {
                float x0 = -90f + i * 36f + 5f * (float)Math.Sin(i * 1.7f);
                float reach = (40f + 20f * PxStick.H(241, i, 1)) * (0.75f + 0.25f * (float)Math.Sin(t * 5f + i * 1.3f));
                int len = (int)reach;
                for (int j = 0; j < len; j++)
                {
                    float u = j / (float)len;
                    float y = -134f + j;
                    float prof = (float)Math.Sin(Math.PI * Math.Pow(1f - u * 0.95f, 0.65f));   // 上粗下尖
                    float hw = (5.0f + 2.2f * PxStick.H(241, i, 2)) * prof;
                    if (hw < 0.4f) continue;
                    float wob = 2.6f * u * (float)Math.Sin(t * 8f + i * 1.9f + u * 5f);
                    float xx = x0 + wob;
                    uint col = u < 0.25f ? C_Body : u < 0.55f ? C_Bright : u < 0.82f ? C_Amber : C_Gold;
                    if (j % 5 == 0) col = C_Crim;
                    p.Line(xx - hw, y, xx + hw, y, col, (0.60f + 0.32f * (1f - u)) * ck * fade);
                }
                // 帘尖一粒亮滴
                p.Dot(x0 + 2.6f * (float)Math.Sin(t * 8f + i * 1.9f + 5f), -134f + reach, C_Hi, 0.9f * ck * fade);
            }
        }

        // ---------- 5. 一亮拍（环心炽白爆开）+ 收束拍（内吸火星 + 烬爆） ----------
        private void DrawConvergeFx(PxPainter p, float t, float fade)
        {
            // 环心一亮：白金核短促涨大 + 光晕
            float fa = t - TDawn;
            if (fa > 0f && fa < 0.34f)
            {
                float q = fa / 0.34f;
                float r = 8f + 14f * PxStick.EaseT(PxStick.Ease.Out, q);
                p.Glow(CX, CY, 40f + 20f * q, C_Gold, 0.42f * (1f - q) * fade);
                p.Circle(CX, CY, r * (1f - 0.35f * q) + 1f, C_Hi, (1f - q) * 0.92f * fade);
                p.Circle(CX, CY, r * 0.62f * (1f - 0.3f * q) + 0.6f, PxColor.Hex("#FFFFFF"), (1f - q) * 0.90f * fade);
                // 一亮拍外扩的椭圆薄环
                PxStick.Ring(p, CX, CY, 18f + 56f * PxStick.EaseT(PxStick.Ease.Out, q), 14f + 42f * PxStick.EaseT(PxStick.Ease.Out, q), 2.2f, q < 0.4f ? C_Hi : C_Gold, 0.72f * (1f - q) * fade);
            }
            // 收束拍：螺旋内吸的火星流（从外圈被吸回中心）
            float ca = t - TConv;
            if (ca > 0f && ca < TConvE - TConv + 0.18f)
            {
                float cq = PxMath.Clamp(ca / (TConvE - TConv + 0.18f));
                float k = (1f - PxMath.Smooth(0.72f, 1f, cq)) * fade;
                for (int i = 0; i < 26; i++)
                {
                    float a0 = PxStick.H(251, i, 1) * PxMath.TAU;
                    float u = PxMath.Fract(cq * 1.15f + PxStick.H(251, i, 2));
                    float r = (84f - 70f * u) * (0.55f + 0.45f * PxStick.H(251, i, 3));
                    float ang = a0 + 2.4f * u;
                    float x = CX + (float)Math.Cos(ang) * r, y = CY + (float)Math.Sin(ang) * r * 0.82f;
                    float ek = (0.30f + 0.70f * u) * (1f - u * 0.25f) * k;
                    p.Dot(x, y, u > 0.72f ? C_Hi : u > 0.45f ? C_Gold : C_Bright, PxMath.Clamp(ek, 0f, 1f));
                    float ang2 = ang - 0.13f;
                    p.Line(CX + (float)Math.Cos(ang2) * (r + 5f), CY + (float)Math.Sin(ang2) * (r + 5f) * 0.82f, x, y, C_Body, 0.62f * ek);
                }
                // 收束尽头的余烬圆闪（圆融无刺）
                float burst = PxMath.Seg(cq, 0.80f, 0.92f) * (1f - PxMath.Smooth(0.92f, 1f, cq));
                if (burst > 0.02f)
                {
                    PxArtBrush.Bloom(p, CX, CY, 5f + 9f * burst, C_DarkR, C_Crim, C_Amber, 0.78f * burst * fade);
                }
            }
        }

        // ---------- 6. 焚天期满屏火星/燃灰 + 归烬后漫天暖灰如雪 ----------
        private void DrawAsh(PxPainter p, float t, float fade, bool frontPass)
        {
            // 焚天期：向上飞升的火星与燃灰（小而密，水平铺满）
            float blazeK = PxMath.Smooth(TBlaze, TBlaze + 0.18f, t) * (1f - PxMath.Smooth(TConv - 0.05f, TConvE - 0.10f, t));
            if (blazeK > 0.02f)
            {
                for (int i = 0; i < 30; i++)
                {
                    float per = 0.55f + 0.45f * PxStick.H(261, i, 1);
                    float ph = PxMath.Fract(t / per + PxStick.H(261, i, 2));
                    if (ph < 0.05f) continue;
                    float u = (ph - 0.05f) / 0.95f;
                    float x0 = -108f + 216f * PxStick.H(261, i, 3);
                    float x = x0 + 8f * (float)Math.Sin(u * 5f + i * 1.3f);
                    float y = -6f - 112f * u;
                    float ek = (1f - u) * (1f - 0.25f * u) * blazeK * fade;
                    uint col = u < 0.35f ? C_Gold : u < 0.65f ? C_Bright : C_Body;
                    p.Dot(x, y, col, PxMath.Clamp(ek * 1.25f, 0f, 1f));
                    if (i % 5 == 0) { p.Dot(x + 1.2f, y - 1f, C_Hi, 0.8f * ek); p.Line(x, y, x + 1.5f * (float)Math.Sin(i + t * 9f), y + 3f, C_Body, 0.55f * ek); }
                }
            }
            // 归烬后：漫天暖灰烬如雪飘落（从余烬收束后持续到结束）
            float ashK = PxMath.Smooth(TConvE - 0.26f, TConvE + 0.14f, t) * fade;
            if (ashK > 0.02f)
            {
                for (int i = 0; i < 38; i++)
                {
                    float per = 1.15f + 0.65f * PxStick.H(271, i, 1);
                    float start = PxStick.H(271, i, 2) * 1.5f;          // 错峰起落
                    float ph = PxMath.Fract((t - TConv + 0.26f) / per + PxStick.H(271, i, 3));
                    float life = PxMath.Clamp((t - TConv + 0.26f - start * 0.25f) / 0.35f);
                    if (life <= 0.02f) continue;
                    float x0 = -102f + 204f * PxStick.H(271, i, 3 + 1);
                    float fall = 132f * ph;
                    float y = -131f + fall;
                    float x = x0 + 8f * (float)Math.Sin(ph * 6.2f + i * 1.7f) + 3f * (float)Math.Sin(t * 1.9f + i);
                    float ek = ashK * life * (1f - PxMath.Smooth(0.86f, 1f, ph)) * (0.62f + 0.38f * PxStick.H(271, i, 7));
                    if (ek <= 0.03f) continue;
                    float sz = 0.9f + 1.5f * PxStick.H(271, i, 8);
                    uint col = i % 4 == 0 ? C_AshW : i % 4 == 1 ? C_Ash : i % 4 == 2 ? C_AshD : PxColor.Hex("#E8A070");
                    float flip = (float)Math.Sin(t * 4f + i * 1.9f);
                    p.Ellipse(x, y, sz * (0.8f + 0.4f * Math.Abs(flip)), sz * 0.62f, col, Math.Min(1f, ek * 1.1f));
                    if (i % 6 == 0) p.Dot(x - 0.4f, y - 0.4f, C_Hi, 0.55f * ek);
                    // 少量还带火星的燃灰
                    if (i % 7 == 0 && ph < 0.55f)
                    {
                        p.Dot(x + 1.4f, y - 0.8f, C_Bright, 0.85f * ek * (1f - ph * 1.6f));
                        p.Glow(x + 1.4f, y - 0.8f, 3.0f, C_Body, 0.18f * ek);
                    }
                }
                // 余韵：地面升起的几缕残烟
                for (int i = 0; i < 4; i++)
                {
                    float ph = PxMath.Fract((t - TAsh) / 1.25f + i * 0.27f);
                    if (t < TAsh || ph < 0.05f || ph > 0.94f) continue;
                    float x = -34f + i * 22f + 4f * (float)Math.Sin(i * 1.7f);
                    PxArtBrush.Smoke(p, x, -4f, (ph - 0.05f) / 0.89f, 0.78f * ashK, 281 + i, C_Smoke, 16f + 3f * (i % 2));
                }
            }
        }
    }
}