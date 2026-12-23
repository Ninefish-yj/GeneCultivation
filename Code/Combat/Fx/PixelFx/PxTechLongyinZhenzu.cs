using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙吟·镇足（tq_longyin_zhenzu）：sprite_120「龙吟」·「一声沉啸压落，四面如笼顶合围，脚步钉在原地抬不起，只觉胸口那口气越压越沉」。
    /// 自绘重做（暗红橙 8 阶，228×150 / 2.4s / 30fps / 贴地，压落拍 f10=0.333s）。
    /// 分镜：沉啸自上压下——三道粗弧声浪一浪压一浪地向下坠（0–0.33s）→ 压落拍：脚下一圈镇足火环钉实 + 四枚镇足楔
    /// 从上方砸入并钉在原地、贴地热浪环外扩 → 四面合围：六根往内弯的火焰笼柱 + 顶部一圈厚重的火环「笼顶」盖下来
    /// → 持续施压：笼柱内收、笼顶再压沉，笼内两道压缩弧一下一下往下压（胸口那口气越压越沉）→ 收束：笼柱矮下去、
    /// 环退暗、余烬收尾。全程实心绘制，不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechLongyinZhenzu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longyin_zhenzu", "龙吟·镇足", 228, 150, 114, 124, 2.4f, 30, "ground");

        private const float TPress = 10f / 30f;                // 0.333s 压落拍
        private const float TGone0 = 1.86f, TGone1 = 2.38f;    // 收束

        // 暗红橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#330F05");
        private static readonly uint C2 = PxColor.Hex("#4E1505");
        private static readonly uint C3 = PxColor.Hex("#892607");
        private static readonly uint C4 = PxColor.Hex("#C13708");
        private static readonly uint C5 = PxColor.Hex("#E83E06");
        private static readonly uint C6 = PxColor.Hex("#F5A57B");
        private static readonly uint C7 = PxColor.Hex("#FAD4BE");
        private static readonly uint[] Spark = { PxColor.Hex("#FAD4BE"), PxColor.Hex("#F48F33"), PxColor.Hex("#E83E06"), PxColor.Hex("#CE380A") };

        private const float RingRx = 40f, RingRy = 13f;
        private const int Pillars = 6;
        private readonly int _seed = 8822;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Settle { get { return 1f - PxMath.Smooth(TGone0, TGone1, _t); } }
        /// <summary>笼顶高度（负 y）：压落拍时从高处一下砸到 -48，之后持续慢慢再压沉 6px。</summary>
        private float LidY
        {
            get
            {
                float a = _t - TPress;
                if (a < 0f) return -100f;
                float drop = PxMath.OutCubic(PxMath.Seg(a, 0f, 0.16f));
                float crush = PxMath.Smooth(0.5f, 1.75f, _t);
                return -74f + 26f * drop + 6f * crush;
            }
        }
        private float Squeeze { get { return PxMath.Smooth(0.45f, 1.7f, _t); } }

        // ======================= 背层：地面压影 + 镇足环 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float settle = Settle;
            if (t < 0.05f || settle <= 0.01f) return;
            float a = t - TPress;
            // 脚下压影（笼底暗影）：压下后才铺开
            if (a > 0f)
            {
                float k = PxMath.OutCubic(PxMath.Seg(a, 0f, 0.24f)) * settle;
                PxCharBrush.Patch(p, 0f, 0f, 44f, 13.5f, _seed + 3, C1, C0, C3, 0.26f * k);
            }
            // 压落前的落影：一圈淡淡的低影（提示压下来的范围）
            if (a < 0f)
            {
                float q = PxMath.Seg(t, 0.05f, TPress);
                { float _ea = q; if (_ea > 0.18f) p.Ellipse(0f, 1f, 32f * q + 6f, 10f * q + 2f, C1, 1f); }
                { float _ea = q; if (_ea > 0.18f) p.Ellipse(0f, 1f, (32f * q + 6f) * 0.7f, (10f * q + 2f) * 0.7f, C2, 1f); }
            }
            if (a > 0f)
            {
                // 镇足火环：踩实在地面上的粗环（颜色随节拍换阶）
                float pulse = 0.5f + 0.5f * (float)Math.Sin(t * 8.6f);
                uint mid = settle > 0.55f ? C4 : C3;
                uint hot = settle > 0.55f ? C6 : C4;
                float shrink = 1f - 0.10f * Squeeze;
                PxTechFamKit.GroundBand(p, 0f, 0f, RingRx * shrink, RingRy * shrink, 0.76f, C2, mid, hot, 1f);
                // 环上烧红的火点
                for (int i = 0; i < 14; i++)
                {
                    float an = PxMath.TAU * i / 14f + 0.12f;
                    float tw = (float)Math.Sin(t * 9f + i * 1.7f) * 0.5f + 0.5f;
                    if (tw < 0.3f) continue;
                    p.Dot((float)Math.Cos(an) * RingRx * shrink, (float)Math.Sin(an) * RingRy * shrink, tw > 0.62f ? C6 : C5, 1f);
                }
                p.Glow(0f, 0f, 44f, C4, (0.16f + 0.10f * pulse) * settle);
            }
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float settle = Settle;
            if (settle <= 0.01f) return;

            if (t < TPress)
            {
                DrawDescend(p, t);
                return;
            }

            float a = t - TPress;
            DrawShock(p, a, t);
            DrawCage(p, a, t, settle);
            DrawPegs(p, a, t, settle);
            DrawCrush(p, a, t, settle);
            DrawEmbers(p, a, t, settle);
        }

        /// <summary>沉啸压落前半：三道粗弧声浪自上逐道下坠，弧下垂着几滴火涎。</summary>
        private void DrawDescend(PxPainter p, float t)
        {
            float q = PxMath.Seg(t, 0f, TPress);
            float e = PxMath.InQuad(q);
            for (int j = 0; j < 3; j++)
            {
                float yj = -104f + 68f * e + j * 13f;
                float r = 34f + j * 7f;
                float th = 3.2f - 0.4f * j;
                uint col = j == 0 ? C6 : j == 1 ? C5 : C4;
                PxStick.Arc(p, 0f, yj, r, 0.14f * (float)Math.PI, 0.86f * (float)Math.PI, col, 1f, 0.34f, th);
                PxStick.Arc(p, 0f, yj - 2.5f, r, 0.20f * (float)Math.PI, 0.80f * (float)Math.PI, C3, 1f, 0.34f, th + 1.2f);
                // 弧下缘挂的三滴小火涎
                for (int k = -1; k <= 1; k++)
                {
                    if (j == 2 && k != 0) continue;
                    float dx = k * 10f, dy = yj + r * 0.34f * (1f - 0.08f * Math.Abs(k));
                    float h = 7f + 3f * (float)Math.Sin(t * 22f + k + j);
                    PxTechFamKit.SolidFlame(p, dx, dy, h, 5.0f, k * 1.5f, 0.8f, t + k, _seed + 30 + j * 7 + k, C3, C5, C6, 1f);
                }
            }
            // 下落风声：三对竖直短风线
            for (int i = 0; i < 3; i++)
            {
                float x = -22f + i * 22f;
                float y0 = -66f + 26f * e + i * 5f;
                p.Line(x, y0, x, y0 + 14f, i == 1 ? C5 : C4, 1f);
                p.Dot(x, y0 + 15f, C6, 1f);
            }
        }

        /// <summary>压落拍：贴地热浪环外扩 + 地裂。</summary>
        private void DrawShock(PxPainter p, float a, float t)
        {
            for (int j = 0; j < 2; j++)
            {
                float q = PxMath.Seg(a, 0.0f + 0.05f * j, 0.34f + 0.07f * j);
                if (q <= 0f || q >= 1f) continue;
                float rr = 16f + 58f * PxMath.OutCubic(q);
                uint mid = q < 0.45f ? C5 : q < 0.75f ? C4 : C3;
                uint hot = q < 0.45f ? C7 : q < 0.75f ? C6 : C4;
                PxTechFamKit.GroundBand(p, 0f, 0f, rr, rr * 0.33f, 0.84f, C2, mid, hot, 1f);
            }
            float grow = PxStick.EaseT(PxStick.Ease.Snap, PxMath.Seg(a, 0f, 0.12f));
            float cool = 1f - PxMath.Seg(a, 0.5f, 1.5f);
            if (grow > 0.02f && cool > 0.02f)
            {
                uint hotC = cool > 0.55f ? C5 : cool > 0.25f ? C4 : C3;
                uint coreC = cool > 0.5f ? C6 : C4;
                for (int c = 0; c < 6; c++)
                {
                    float an = PxMath.TAU * c / 6f + 0.52f;
                    PxTechFamKit.Crack(p, 0f, 0f, an, 30f + 12f * PxStick.H(_seed + c, 2, 1), _seed + 31 * c, C1, hotC, coreC, 1f, grow);
                }
            }
        }

        /// <summary>笼顶火环（厚重的环带，实心）+ 六根向内弯的火焰笼柱。</summary>
        private void DrawCage(PxPainter p, float a, float t, float settle)
        {
            float lidY = LidY;
            float sq = Squeeze;
            // 笼顶：先在顶部铺一圈实心厚火环（盖下来的「笼盖」），再在环上立一圈火舌
            float lidRx = 46f - 5f * sq, lidRy = 12.5f - 1.5f * sq;
            uint mid = settle > 0.5f ? C4 : C3;
            uint hot = settle > 0.5f ? C6 : C4;
            // 笼柱先画（在笼顶之下）
            for (int k = 0; k < Pillars; k++)
            {
                float an = PxMath.TAU * (k + 0.5f) / Pillars;
                float cs = (float)Math.Cos(an), sn = (float)Math.Sin(an);
                float bx = cs * 46f * (1f - 0.08f * sq), by = sn * 14.5f * (1f - 0.08f * sq);
                float ty = lidY + sn * lidRy;
                float h = (by - ty) * settle;
                if (h < 4f) continue;
                float w = 12.5f - 1.5f * sq;
                // 柱身向内弯：lean = -cos * 7，越往收束越内收
                float lean = -cs * (7f + 3f * sq) + 1.2f * (float)Math.Sin(t * 7f + k * 1.3f);
                PxTechFamKit.SolidFlame(p, bx, by, h, w, lean, 1.4f, t + k * 0.13f, _seed + 80 + k * 5, C3, C5, C6, 1f);
                PxTechFamKit.SolidFlame(p, bx * 0.98f, by, h * 0.74f, w * 0.54f, lean * 0.9f, 1.1f, t + k * 0.17f, _seed + 120 + k * 5, C4, C5, C7, 1f);
                // 柱身中段两道节环（龙吟声压的节）
                for (int b = 1; b <= 2; b++)
                {
                    float yy = by - h * b / 3f;
                    float xx = bx + lean * b / 3f;
                    p.Line(xx - 3.5f, yy, xx + 3.5f, yy + 0.6f, C4, 1f);
                    p.Dot(xx, yy - 1f, C7, 1f);
                }
            }
            // 笼顶厚火环
            PxTechFamKit.GroundBand(p, 0f, lidY, lidRx, lidRy, 0.68f, C2, mid, hot, 1f);
            // 环上一圈垂垂的火舌（沿环向下/向内卷）
            PxTechFamKit.FlameRing(p, 0f, lidY, lidRx * 0.92f, lidRy * 0.86f, 12, 13f * settle, 6.6f, -3.5f, t, _seed + 200,
                C3, C5, C6, 1f, 0f, PxMath.TAU, 0.26f);
            // 环内缘亮边
            PxStick.Ring(p, 0f, lidY, lidRx * 0.68f, lidRy * 0.66f, 1.6f, settle > 0.5f ? C6 : C5, 1f, 0.3f, 0f, 0);
        }

        /// <summary>镇足楔：四枚发亮的楔子自上方砸落、钉在脚边四个斜角上（钉住脚步）。</summary>
        private void DrawPegs(PxPainter p, float a, float t, float settle)
        {
            for (int i = 0; i < 4; i++)
            {
                float an = PxMath.TAU * i / 4f + 0.70f;
                float px0 = (float)Math.Cos(an) * RingRx * 0.86f;
                float py0 = (float)Math.Sin(an) * RingRy * 0.86f;
                float drop = PxMath.OutCubic(PxMath.Seg(a, 0f, 0.11f));
                float yy = py0 - 24f * (1f - drop);
                float k = settle;
                float s = 1f;
                // 楔体：上宽下尖的实心三角 + 亮芯 + 旁侧落线
                var peg = new[]
                {
                    new[] { px0 - 4.2f * s, yy - 9f * k },
                    new[] { px0 + 4.2f * s, yy - 9f * k },
                    new[] { px0, yy + 3f * k }
                };
                p.Poly(peg, C4, 1f);
                var pegIn = new[]
                {
                    new[] { px0 - 2.2f * s, yy - 7.5f * k },
                    new[] { px0 + 2.2f * s, yy - 7.5f * k },
                    new[] { px0, yy + 0.5f * k }
                };
                p.Poly(pegIn, C6, 1f);
                p.Dot(px0, yy - 6f * k, C7, 1f);
                if (drop < 1f)
                {
                    p.Line(px0, yy - 22f, px0, yy - 11f, C4, 1f);
                    p.Dot(px0, yy - 24f, C5, 1f);
                }
                else
                {
                    p.Dot(px0 - 2f, yy + 3f * k, C5, 1f);
                    p.Dot(px0 + 2f, yy + 3f * k, C5, 1f);
                }
                p.Glow(px0, yy - 2f, 8f, C5, 0.34f * k);
            }
        }

        /// <summary>持续施压：笼内两道压缩弧一浪一浪向下压（胸口那口气越压越沉）+ 压落拍闪核。</summary>
        private void DrawCrush(PxPainter p, float a, float t, float settle)
        {
            // 压落拍实心闪核
            if (a < 0.12f)
            {
                float k = 1f - a / 0.12f;
                float r = 6f + 12f * k;
                p.Circle(0f, -7f, r, C4, 1f);
                p.Circle(0f, -7f, r * 0.64f, C5, 1f);
                p.Circle(0f, -7f, r * 0.34f, C7, 1f);
                p.Glow(0f, -7f, r * 2.2f, C5, 0.46f * k);
            }
            // 压缩弧：周期 0.42s，两道错相，从笼顶下沿往地面压
            if (a > 0.10f && Settle > 0.05f)
            {
                float lidY = LidY;
                for (int j = 0; j < 2; j++)
                {
                    float cyc = PxMath.Fract((a - 0.10f) * 2.38f + j * 0.5f);
                    if (cyc < 0.04f || cyc > 0.92f) continue;
                    float yy = lidY + 10f + (2f - lidY + 4f) * cyc * 0.86f;
                    float r = 27f - 8f * cyc;
                    uint col = cyc < 0.35f ? C6 : cyc < 0.68f ? C5 : C4;
                    PxStick.Arc(p, 0f, yy, r, 0.12f * (float)Math.PI, 0.88f * (float)Math.PI, col, 1f, 0.30f, 2.4f * (1f - 0.35f * cyc) * settle);
                    PxStick.Arc(p, 0f, yy - 2f, r, 0.20f * (float)Math.PI, 0.80f * (float)Math.PI, C3, 1f, 0.30f, 2.0f * settle);
                }
            }
        }

        /// <summary>笼内被压出来的火星与沿笼柱上爬的余烬。</summary>
        private void DrawEmbers(PxPainter p, float a, float t, float settle)
        {
            PxStick.Sparks(p, 0f, -6f, t, TPress, 0.7f, 16, 0f, PxMath.TAU, 40f, 120f, 0f, _seed + 9, Spark, 0.42f, 1.5f, 0f);
            for (int i = 0; i < 8; i++)
            {
                float life = 0.8f + 0.6f * PxStick.H(_seed, i, 51);
                float cyc = PxMath.Fract(a * 0.95f / life + PxStick.H(_seed, i, 52));
                float an = PxMath.TAU * i / 8f + 0.3f;
                float rr = 38f * (0.6f + 0.4f * cyc);
                float x = (float)Math.Cos(an) * rr;
                float y = (float)Math.Sin(an) * rr * 0.3f - 26f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * settle, 1.5f, Spark, 0.5f);
            }
        }
    }
}
