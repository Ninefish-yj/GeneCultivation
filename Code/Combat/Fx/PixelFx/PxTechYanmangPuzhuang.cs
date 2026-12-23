using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎蟒·扑撞（tq_yanmang_puzhuang）：Ranged 普攻起手。
    /// 身后风忽然一沉，粗如大腿的火蟒贴着地扑出，一头撞向对方，热浪先压得人喘不过气。
    /// 自绘重做（炎橙 8 阶，204×136 / 2.0s / 30fps / 贴地）。
    /// 分镜：左侧一截粗蟒身蓄势盘起 → 粗蟒贴地直线扑向右侧目标（扭动、蟒口大张）
    /// → 撞上拍：实心爆焰团（三层实心圆 + 八根短焰芒 + 一圈冲击环）+ 扬尘 + 崩飞火星
    /// → 尾段蟒身回缩散焰。全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechYanmangPuzhuang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmang_puzhuang", "炎蟒·扑撞", 204, 136, 102, 112, 2f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351106");
        private static readonly uint C2 = PxColor.Hex("#531807");
        private static readonly uint C3 = PxColor.Hex("#922B0A");
        private static readonly uint C4 = PxColor.Hex("#D03E0C");
        private static readonly uint C5 = PxColor.Hex("#FF4A0C");
        private static readonly uint C6 = PxColor.Hex("#FFAA7E");
        private static readonly uint C7 = PxColor.Hex("#FFD7BF");
        private static readonly uint[] Spark = {
            PxColor.Hex("#FFD7BF"), PxColor.Hex("#FF9536"), PxColor.Hex("#FF4A0C"), PxColor.Hex("#DA3E0D") };

        private static readonly PxTechFamKit.Ramp Body = new PxTechFamKit.Ramp(C0, C2, C3, C5, C7);

        private const float TPre0 = 0f, TPre1 = 0.25f;
        private const float TLunge0 = 0.25f, THit = 0.62f, TBack0 = 0.62f, TBack1 = 1.20f;
        private const float Hx = 44f, Hy = -12f;
        private readonly int _seed = 6704;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private void Path(float s, out float x, out float y)
        {
            if (_t < TPre1)
            {
                float th = s * 2f * (float)Math.PI;
                x = -58f + 12f * (float)Math.Cos(th);
                y = -10f + 5f * (float)Math.Sin(th);
                return;
            }
            x = -70f + 114f * s;
            y = Hy + 3f * (float)Math.Sin(s * (float)Math.PI + _t * 3f);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = 1f - PxMath.Smooth(TBack1, 1.85f, t);
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(0f, 1f, 52f, 5.2f, C1, 1f); }
            p.Glow(Hx, Hy, 22f, C4, 0.15f * k);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = 1f - 0.7f * PxMath.Smooth(TBack1, 1.85f, t);

            float headS;
            if (t < TLunge0) headS = 1f;
            else if (t < THit) headS = PxMath.OutCubic(PxMath.Seg(t, TLunge0, THit));
            else if (t < TBack1) headS = 1f - PxMath.InQuad(PxMath.Seg(t, TBack0, TBack1));
            else headS = 0f;
            if (headS <= 0.03f) { DrawAfter(p, t); return; }

            PxTechFamKit.Serpent(p, (float s, out float x, out float y) => Path(s, out x, out y),
                0f, headS, 8.0f, 9.0f, Body, k, 2.6f, 7f, 0f, 11);

            // 蟒头：撞上前张口（上下颚亮边 + 焰齿）
            if (headS > 0.3f)
            {
                float hx, hy; Path(headS, out hx, out hy);
                float open = t < THit ? PxMath.Seg(t, TLunge0, THit) : 0.5f;
                p.Circle(hx, hy, 6.5f, C0, 1f);
                p.Circle(hx, hy, 5.4f, C4, 1f);
                float jaw = 3.5f * open;
                p.Poly(new[]
                {
                    new[] { hx - 3f, hy - 1f }, new[] { hx + 8f, hy - jaw }, new[] { hx - 2f, hy - 3f },
                }, C3, 1f);
                p.Poly(new[]
                {
                    new[] { hx - 3f, hy + 1f }, new[] { hx + 8f, hy + jaw }, new[] { hx - 2f, hy + 3f },
                }, C2, 1f);
                p.Dot(hx + 5f, hy - jaw + 1f, C7, 1f);
                p.Dot(hx + 5f, hy + jaw - 1f, C7, 1f);
                // 焰齿
                for (int z = -1; z <= 1; z += 2)
                {
                    p.Line(hx + 4f, hy + z * jaw, hx + 7f, hy + z * (jaw + 2.6f), C7, 1f);
                }
            }

            // 撞上拍：实心爆焰团 + 短焰芒 + 冲击环 + 扬尘 + 崩飞火星
            float age = t - THit;
            if (age >= 0f && age < 0.40f)
            {
                float bk = 1f - age / 0.40f;
                p.Circle(Hx, Hy, 9.0f * bk, C4, 1f);
                p.Circle(Hx, Hy, 5.4f * bk, C6, 1f);
                p.Circle(Hx, Hy, 2.6f * bk, C7, 1f);
                p.Glow(Hx, Hy, 15f * bk, C5, 0.34f * bk);

                if (age < 0.16f)
                {
                    float q = age / 0.16f;
                    for (int i = 0; i < 8; i++)
                    {
                        float an = i * (float)Math.PI / 4f;
                        float r0 = 6f, r1 = 13f + 8f * q;
                        float cs = (float)Math.Cos(an), sn = (float)Math.Sin(an);
                        PxStick.Seg(p, Hx + cs * r0, Hy + sn * r0, Hx + cs * r1, Hy + sn * r1, 2, C4, 1f);
                        p.Line(Hx + cs * r0, Hy + sn * r0, Hx + cs * (r0 + (r1 - r0) * 0.6f),
                            Hy + sn * (r0 + (r1 - r0) * 0.6f), C6, 1f);
                    }
                }
                if (age < 0.28f)
                {
                    float q = age / 0.28f;
                    PxStick.Ring(p, Hx, Hy, 9f + 22f * PxMath.OutCubic(q), 7f + 16f * PxMath.OutCubic(q),
                        1.4f, q < 0.4f ? C6 : C4, 1f);
                }
                // 扬尘：底部几个实心暗团
                for (int i = 0; i < 3; i++)
                {
                    float dx = -8f + i * 8f;
                    { float _ea = bk; if (_ea > 0.18f) p.Circle(Hx + dx, 1f, 4.5f - i * 0.6f, C1, 1f); }
                }
            }
            PxStick.Sparks(p, Hx, Hy, t, THit, 0.55f, 12, -1.8f, 0.9f, 30f, 88f, 90f, _seed + 40, Spark, 1f, 1.5f, 0f);
        }

        private void DrawAfter(PxPainter p, float t)
        {
            for (int i = 0; i < 6; i++)
            {
                float cyc = PxMath.Fract(t * 0.9f + i * 0.21f);
                float ex = -30f + 70f * PxStick.H(_seed, i, 9);
                float ey = -4f - 26f * cyc;
                PxEmberBrush.Ember(p, ex, ey, (1f - cyc) * 0.8f, 1.4f, Spark, 0.2f);
            }
        }
    }
}
