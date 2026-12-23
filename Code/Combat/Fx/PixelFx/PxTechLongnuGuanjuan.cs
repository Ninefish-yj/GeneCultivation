using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙怒·贯卷（px-tech-longnu_guanjuan）：怒意冲顶压出一圈炽冠，周身红浪层层卷过，
    /// 扫得开一圈人，鳞落之后余怒也便散了。自绘重做（红橙 8 阶，228×150 / 3.0s / 30fps / 贴地）。
    /// 分镜：① 怒意上冲在头顶聚成火焰炽冠：一圈厚亮环 + 环上七根向上高焰尖（中间最高，0–0.45s）；
    /// ② 0.55s 炽冠炸开一记实心闪核，三圈厚红浪环带依次自中心向外卷过，环沿沿途短火舌外倾；
    /// ③ 尾段五六片小鳞悠悠飘落 + 余怒余烬拖到末帧。全程实心笔触（a=1 整阶跳变），
    /// 不用细线椭圆环、不用棋盘网点、不用白色星爆。
    /// </summary>
    public sealed class PxTechLongnuGuanjuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longnu_guanjuan", "龙怒·贯卷", 228, 150, 114, 124, 3f, 30, "ground");

        // 红橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351106");
        private static readonly uint C2 = PxColor.Hex("#531807");
        private static readonly uint C3 = PxColor.Hex("#922B0B");
        private static readonly uint C4 = PxColor.Hex("#D03E0F");
        private static readonly uint C5 = PxColor.Hex("#FF4A10");
        private static readonly uint C6 = PxColor.Hex("#FFB88F");
        private static readonly uint C7 = PxColor.Hex("#FFE5D2");
        private static readonly uint[] Spark =
        {
            PxColor.Hex("#FFE5D2"), PxColor.Hex("#FF9538"), PxColor.Hex("#FF4A10"), PxColor.Hex("#DA3E0F")
        };

        private const float CrownY = -42f;
        private const float TBurst = 0.55f;
        private readonly int _seed = 8968;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Charge { get { return PxMath.Smooth(0.02f, 0.45f, _t); } }
        /// <summary>主体包络：2.35s 起回落，末段留一点余怒不淡空。</summary>
        private float Tail { get { return 1f - 0.86f * PxMath.Smooth(2.35f, 2.85f, _t); } }

        // ======================= 背层：脚下压影 =======================

        public void DrawBack(PxPainter p)
        {
            if (_t < 0.03f) return;
            p.Ellipse(0f, 2f, 34f, 5.0f, C1, 1f);
            p.Ellipse(0f, 1f, 20f, 3.0f, C2, 1f);
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = Charge * Tail;

            DrawRise(p, k, t);
            if (k > 0.04f)
            {
                DrawCrown(p, k, t);
                DrawWaves(p, t);
            }
            DrawBurst(p, t);
            DrawFallingScales(p, k, t);
            DrawEmbers(p, t);
        }

        /// <summary>怒意上冲：胸口一团随冲顶渐亮的暗火团（起手可见）。</summary>
        private void DrawRise(PxPainter p, float k, float t)
        {
            float g = 0.4f + 0.6f * Charge;
            p.Circle(0f, -26f, 6.0f * g, C3, 1f);
            p.Circle(0f, -26f, 3.6f * g, C4, 1f);
            if (Charge < 0.6f)
            {
                // 上冲的两缕火舌
                for (int i = 0; i < 2; i++)
                {
                    float h = (9f + 5f * i) * g * (1f - Charge);
                    if (h < 2.5f) continue;
                    PxTechFamKit.SolidFlame(p, (i - 0.5f) * 5f, -24f, h, 5f, (i - 0.5f) * 1.6f,
                        0.9f, t + i * 0.12f, _seed + 10 + i * 5, C3, C5, C6, 1f);
                }
            }
        }

        /// <summary>炽冠：厚亮环 + 环上七根向上高焰尖，中间最高。</summary>
        private void DrawCrown(PxPainter p, float k, float t)
        {
            PxTechFamKit.GroundBand(p, 0f, CrownY, 26f, 9.5f, 0.62f, C2, C4, C6, 1f);
            for (int i = 0; i < 7; i++)
            {
                float u = i / 6f;
                float ang = 0.18f * PxMath.TAU + (0.64f * PxMath.TAU) * u;
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                float ex = 26f * cs, ey = CrownY + 9.5f * sn;
                float center = 1f - Math.Abs(u - 0.5f) * 2f;
                float h = (16f + 15f * center) * k;
                if (h < 3f) continue;
                float lean = cs * 2.4f;
                PxTechFamKit.SolidFlame(p, ex, ey, h, 7.0f, lean, 1.2f, t + i * 0.12f,
                    _seed + 20 + i * 5, C3, C5, C6, 1f);
            }
            // 冠心一团聚热
            p.Circle(0f, CrownY, 5.5f * k, C4, 1f);
            p.Circle(0f, CrownY, 3.0f * k, C6, 1f);
        }

        /// <summary>三道红浪环带自中心向外卷过：厚实心环 + 环沿短火舌外倾。</summary>
        private void DrawWaves(PxPainter p, float t)
        {
            float age0 = t - TBurst;
            if (age0 < 0f) return;
            for (int j = 0; j < 3; j++)
            {
                float age = age0 - j * 0.18f;
                if (age <= 0f) continue;
                float q = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.55f));
                if (q <= 0.02f) continue;
                float rx = 24f + 54f * q;
                float ry = 8f + 14f * q;
                uint mid = q < 0.5f ? C4 : C3;
                uint hot = q < 0.5f ? C6 : C4;
                PxTechFamKit.GroundBand(p, 0f, -4f, rx, ry, 0.70f, C2, mid, hot, 1f);
                // 环沿 10 根短火舌，尖端朝外倾
                for (int i = 0; i < 10; i++)
                {
                    float ang = PxMath.TAU * i / 10f + j * 0.30f;
                    float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                    float fx = rx * cs, fy = -4f + ry * sn;
                    float h = (7f + 5f * PxStick.H(_seed, i, 11)) * (1f - 0.4f * q) * Tail;
                    if (h < 2.5f) continue;
                    float lean = cs * 3.0f;
                    PxTechFamKit.SolidFlame(p, fx, fy, h, 5.0f, lean, 1.0f, t + i * 0.09f,
                        _seed + 60 + i * 5 + j * 20, C3, C5, C6, 1f);
                }
            }
        }

        /// <summary>炸开记：短促实心闪核（不炸星爆）。</summary>
        private void DrawBurst(PxPainter p, float t)
        {
            float age = t - TBurst;
            if (age < 0f || age > 0.22f) return;
            float k = 1f - age / 0.22f;
            p.Circle(0f, CrownY, 9f * k + 2f, C5, 1f);
            p.Circle(0f, CrownY, 5.5f * k, C6, 1f);
            p.Circle(0f, CrownY, 2.6f * k, C7, 1f);
            p.Glow(0f, CrownY, 20f, C5, 0.34f * k);
        }

        /// <summary>尾段飘落的五六片小鳞。</summary>
        private void DrawFallingScales(PxPainter p, float k, float t)
        {
            if (t < 1.85f) return;
            for (int i = 0; i < 6; i++)
            {
                float stagger = PxStick.H(_seed, i, 3) * 0.4f;
                float d = PxMath.Seg(PxMath.Seg(t - 1.85f, stagger, stagger + 0.5f), 0f, 1f);
                float x = -26f + 52f * PxStick.H(_seed, i, 5) + 8f * d * (i % 2 == 0 ? 1f : -1f);
                float y = -40f + 38f * d;
                float rot = PxStick.H(_seed, i, 7) * PxMath.TAU + 10f * d * (i % 2 == 0 ? 1f : -1f);
                float aa = k * (1f - 0.5f * d);
                PxTechFamKit.Scale(p, x, y, 5.2f, rot, ScaleRamp, aa);
                if (aa > 0.4f) p.Dot(x, y - 1f, C6, 1f);
            }
        }

        /// <summary>余烬与爆发火星。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            if (t < 0.30f) return;
            for (int i = 0; i < 8; i++)
            {
                float life = 0.9f + 0.5f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.9f / life + PxStick.H(_seed, i, 22));
                float bx = -30f + 60f * PxStick.H(_seed, i, 23);
                float x = bx + 7f * cyc;
                float y = -8f - 46f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc), 1.4f + 0.6f * PxStick.H(_seed, i, 26), Spark, 0.4f);
            }
            PxStick.Sparks(p, 0f, CrownY, t, TBurst, 0.55f, 12, -2.9f, -0.2f, 34f, 84f, 50f,
                _seed + 41, Spark, 1f, 1.4f, 0f);
        }

        private static readonly PxTechFamKit.Ramp ScaleRamp = new PxTechFamKit.Ramp(
            PxColor.Hex("#351106"), PxColor.Hex("#531807"), PxColor.Hex("#922B0B"),
            PxColor.Hex("#D03E0F"), PxColor.Hex("#FFB88F"));
    }
}
