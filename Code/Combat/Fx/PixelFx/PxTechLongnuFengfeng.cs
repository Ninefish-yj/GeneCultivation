using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙怒·封锋（tq_longnu_fengfeng）：sprite_121「龙怒」的控制技。
    /// 母题 Cage#4；怒火收拢成一道火墙把敌手圈在当中，封住前后进退，逼得人退无可退，只能硬扛。
    /// 自绘重做（暗红橙 8 阶，228×150 / 2.6s / 30fps / 贴地）。
    /// 分镜：椭圆火墙 16 根高火舌自地面拔起（0.05–0.34s）→ 沿环叠一圈较矮亮焰补出墙体体量 →
    /// 两段收拢：墙圈 rx 64→50→42（0.34–1.55s），墙内几粒火星打转 → 尾段火舌缩矮散焰、余烬收尾。
    /// 全程实心绘制，不用细线椭圆环、不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechLongnuFengfeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longnu_fengfeng", "龙怒·封锋", 228, 150, 114, 124, 2.6f, 30, "ground");

        // 暗红橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#330D04");
        private static readonly uint C2 = PxColor.Hex("#4E1104");
        private static readonly uint C3 = PxColor.Hex("#891E05");
        private static readonly uint C4 = PxColor.Hex("#C12904");
        private static readonly uint C5 = PxColor.Hex("#E82A00");
        private static readonly uint C6 = PxColor.Hex("#F7AD89");
        private static readonly uint C7 = PxColor.Hex("#FCE1D0");
        private static readonly uint[] Spark = { PxColor.Hex("#FCE1D0"), PxColor.Hex("#F48530"), PxColor.Hex("#E82A00"), PxColor.Hex("#CE2E07") };

        private const int Tongues = 16;
        private readonly int _seed = 1019;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Rise { get { return PxMath.Smooth(0.0f, 0.34f, _t); } }
        private float Squeeze { get { return PxMath.Smooth(0.34f, 1.55f, _t); } }
        private float Tail { get { return 1f - PxMath.Smooth(2.00f, 2.63f, _t); } }
        private float Settle { get { return 1f - PxMath.Smooth(2.52f, 2.63f, _t); } }

        private float Rx { get { return 64f - 22f * Squeeze; } }
        private float Ry { get { return 20f - 7f * Squeeze; } }

        // ======================= 背层：墙脚压痕与热光 =======================

        public void DrawBack(PxPainter p)
        {
            float k = Rise * Tail * Settle;
            if (_t < 0.04f || k <= 0.01f) return;
            if (k > 0.18f)
            {
                p.Ellipse(0f, 1f, Rx * 0.92f, 5.0f, C1, 1f);
                p.Ellipse(0f, 1f, Rx * 0.70f, 3.0f, C2, 1f);
            }
            p.Glow(0f, -4f, Rx * 0.72f, C4, 0.20f * k);
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.001f) return;
            float settle = Settle;

            // 起手：f0 先有一粒点火余烬，火舌随即拔起
            if (t < 0.06f) { DrawIgnition(p, t); return; }

            float k = Rise * Tail * settle;
            if (settle > 0.01f)
            {
                DrawWallBody(p, k);
                DrawTongues(p, k, t);
                DrawShortFlames(p, k, t);
                DrawInnerSparks(p, t);
            }
            DrawEmbers(p, k, t);
            DrawTailResidual(p, t);
        }

        /// <summary>起手点火：笼心一小团实心暗焰，随后交拔起的火墙。</summary>
        private void DrawIgnition(PxPainter p, float t)
        {
            float u = PxMath.Seg(t, 0f, 0.06f);
            p.Circle(0f, -6f, 4f + 2f * u, C2, 1f);
            p.Circle(0f, -6f, 2.4f + 1.2f * u, C3, 1f);
            p.Dot(-2f, -8f, C4, 1f);
            p.Dot(2f, -5f, C3, 1f);
        }

        /// <summary>尾段笼心余温：收束后留几粒实心暗红余烬，不随 settle 归零。</summary>
        private void DrawTailResidual(PxPainter p, float t)
        {
            if (t < 2.0f) return;
            float tw = 0.55f + 0.45f * (float)Math.Sin(t * 14f);
            p.Dot(-10f, -4f, tw > 0.6f ? C4 : C3, 1f);
            p.Dot(8f, -2f, C3, 1f);
            p.Dot(0f, -8f, C2, 1f);
        }

        /// <summary>墙体实心体量：暗红外墙 + 内侧亮膛，避免只剩一圈细环。</summary>
        private void DrawWallBody(PxPainter p, float k)
        {
            if (k > 0.14f)
            {
                p.Ellipse(0f, -4f, Rx * 0.90f, Ry * 1.15f, C2, 1f);
                p.Ellipse(0f, -5f, Rx * 0.72f, Ry * 0.86f, C3, 1f);
            }
            // 墙根贴地厚环带
            PxTechFamKit.GroundBand(p, 0f, -2f, Rx, Ry, 0.74f, C2, C4, C5, k);
        }

        /// <summary>外圈 16 根高火舌：根落椭圆、相位错开，高度随收拢略压矮。</summary>
        private void DrawTongues(PxPainter p, float k, float t)
        {
            for (int i = 0; i < Tongues; i++)
            {
                float ang = PxMath.TAU * i / Tongues + 0.12f;
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                float ex = Rx * cs, ey = -4f + Ry * sn;
                float hBase = 38f + 16f * PxStick.H(_seed, i, 3);
                float h = hBase * (1f - 0.22f * Squeeze) * k;
                if (h < 3f) continue;
                float w = 9.5f + 2.5f * PxStick.H(_seed, i, 5);
                float lean = cs * 3.2f + 1.2f * (float)Math.Sin(t * 7f + i * 1.3f);
                PxTechFamKit.SolidFlame(p, ex, ey, h, w, lean, 1.6f, t + i * 0.11f, _seed + 20 + i * 5, C3, C5, C6, k);
            }
        }

        /// <summary>内圈较矮亮焰：补墙的中段体量，焰芯更白。</summary>
        private void DrawShortFlames(PxPainter p, float k, float t)
        {
            for (int i = 0; i < 12; i++)
            {
                float ang = PxMath.TAU * (i + 0.5f) / 12f + 0.12f;
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                float ex = Rx * 0.78f * cs, ey = -4f + Ry * 0.80f * sn;
                float h = (16f + 8f * PxStick.H(_seed, i, 7)) * k;
                if (h < 3f) continue;
                PxTechFamKit.SolidFlame(p, ex, ey, h, 6.5f, cs * 2f, 1.2f, t + i * 0.15f, _seed + 80 + i * 5, C4, C5, C7, k);
            }
        }

        /// <summary>墙内打转的几粒火星。</summary>
        private void DrawInnerSparks(PxPainter p, float t)
        {
            if (Rise < 0.6f || Tail < 0.5f) return;
            for (int i = 0; i < 4; i++)
            {
                float ang = t * 3.2f + i * PxMath.TAU / 4f;
                float rr = Rx * 0.34f;
                float x = rr * (float)Math.Cos(ang);
                float y = -4f + rr * 0.30f * (float)Math.Sin(ang);
                p.Dot(x, y, i % 2 == 0 ? C6 : C5, 1f);
                p.Glow(x, y, 3.4f, C4, 0.22f);
            }
        }

        /// <summary>尾段散出的余烬。</summary>
        private void DrawEmbers(PxPainter p, float k, float t)
        {
            if (k < 0.25f) return;
            for (int i = 0; i < 8; i++)
            {
                float life = 0.9f + 0.5f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.9f / life + PxStick.H(_seed, i, 22));
                float bx = -Rx * 0.8f + Rx * 1.6f * PxStick.H(_seed, i, 23);
                float x = bx + 6f * cyc;
                float y = -6f - 34f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * k, 1.4f + 0.6f * PxStick.H(_seed, i, 26), Spark, 0.4f);
            }
            PxStick.Sparks(p, 0f, -10f, t, 0.42f, 0.50f, 8, -2.8f, -0.3f, 30f, 70f, 60f, _seed + 41, Spark, 1f, 1.4f, 0f);
        }
    }
}
