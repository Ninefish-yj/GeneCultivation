using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎蟒·卷身（tq_yanmang_juanshen）：Ranged 特征技。
    /// 火蟒整段盘上来，把人卷进一片热里，蟒身压着肩背，石头撞不碎它，人却挣不开这圈烫。
    /// 自绘重做（炎橙 8 阶，204×136 / 3.0s / 30fps / 贴地）。
    /// 分镜：粗蟒身自下方贴地盘一下，再螺旋向上缠两圈半（节环 + 脊亮，前后错位表达深度）
    /// → 蟒头在最上方向下俯 → 两下收紧脉冲（半径缩、身变亮）→ 缝里冒上升余烬与热雾团，收尾松开。
    /// 全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechYanmangJuanshen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmang_juanshen", "炎蟒·卷身", 204, 136, 102, 112, 3f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351207");
        private static readonly uint C2 = PxColor.Hex("#531B09");
        private static readonly uint C3 = PxColor.Hex("#92300E");
        private static readonly uint C4 = PxColor.Hex("#D04814");
        private static readonly uint C5 = PxColor.Hex("#FF5818");
        private static readonly uint C6 = PxColor.Hex("#FFB083");
        private static readonly uint C7 = PxColor.Hex("#FFDAC2");
        private static readonly uint[] Spark = {
            PxColor.Hex("#FFDAC2"), PxColor.Hex("#FF9C3C"), PxColor.Hex("#FF5818"), PxColor.Hex("#DA4513") };

        private static readonly PxTechFamKit.Ramp Body = new PxTechFamKit.Ramp(C0, C2, C3, C5, C7);

        private const float Cx = 4f, Cy = -45f;
        private const float TWind0 = 0.50f, TWind1 = 1.30f;
        private const float TGone0 = 2.45f, TGone1 = 2.92f;
        private readonly int _seed = 6684;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Loose { get { return PxMath.Smooth(TGone0, TGone1, _t); } }
        private float Pulse1 { get { return PxStick.Pulse(_t, 1.50f, 0.12f, 0.18f, 0.22f); } }
        private float Pulse2 { get { return PxStick.Pulse(_t, 2.00f, 0.12f, 0.18f, 0.22f); } }
        private float Tighten { get { return 1f - 0.14f * (Pulse1 + Pulse2); } }

        private void Path(float u, out float x, out float y, float coilR, float loose)
        {
            float th = u * 5f * (float)Math.PI;
            float r = coilR * (1f - 0.45f * u) * (1f + loose);
            x = Cx + r * (float)Math.Cos(th);
            y = Cy + 46f * (1f - u) + r * 0.30f * (float)Math.Sin(th);   // 底缘留白：收尾松卷（loose↑）时也不触画布下沿
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = 1f - 0.6f * Loose;
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(Cx, 1f, 28f, 5.2f, C1, 1f); }
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(Cx, 0.6f, 18f, 3.0f, C2, 1f); }
            p.Glow(Cx, Cy, 30f, C4, 0.15f * k);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float loose = Loose;
            float k = 1f - 0.72f * loose;
            if (k <= 0.04f) return;

            float headS;
            if (t < TWind0) headS = 0.18f * PxMath.OutCubic(PxMath.Seg(t, 0f, TWind0));
            else if (t < TWind1) headS = 0.18f + 0.82f * PxMath.OutCubic(PxMath.Seg(t, TWind0, TWind1));
            else headS = 1f;

            float coilR = 20f * Tighten;
            PxTechFamKit.Serpent(p, (float u, out float x, out float y) => Path(u, out x, out y, coilR, loose),
                0f, headS, 6.5f, 8.0f, Body, k, 0f, 8f, 0f, 12);

            // 蟒头：最上方向下俯
            if (headS > 0.2f)
            {
                float hx, hy; Path(headS, out hx, out hy, coilR, loose);
                p.Circle(hx, hy, 7.0f, C0, 1f);
                p.Circle(hx, hy, 5.8f, C4, 1f);
                // 向下俯的吻部
                p.Poly(new[]
                {
                    new[] { hx - 4.5f, hy + 1f }, new[] { hx + 4.5f, hy + 1f },
                    new[] { hx, hy + 10f },
                }, C3, 1f);
                p.Dot(hx - 2.2f, hy - 1.5f, C7, 1f);
                p.Dot(hx + 2.2f, hy - 1.5f, C7, 1f);
                PxTechFamKit.SolidFlame(p, hx, hy - 4f, 14f * k, 7f, 0f, 1.2f, t, _seed + 1, C3, C5, C7, 1f);
                p.Glow(hx, hy, 16f, C5, 0.24f * k);
            }

            // 缠缝里冒上升余烬
            for (int i = 0; i < 8; i++)
            {
                float cyc = PxMath.Fract(t * 0.95f + i * 0.16f);
                float ex = Cx - 18f + 36f * PxStick.H(_seed, i, 3);
                float ey = Cy + 44f - 50f * cyc;
                PxEmberBrush.Ember(p, ex, ey, (1f - cyc) * k, 1.5f, Spark, 0.2f);
            }

            // 热雾团：几个不规则粗烟团叠在缠身两侧（实心小圆叠成）
            for (int i = 0; i < 4; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float mx = Cx + side * (18f + 4f * PxStick.H(_seed, i, 5));
                float my = Cy + 26f - i * 12f;
                float mr = 5f + 2f * PxStick.H(_seed, i, 7);
                if (k <= 0.15f) continue;
                p.Circle(mx, my, mr, C1, 1f);
                p.Circle(mx - 1.5f, my - 1.5f, mr * 0.62f, C2, 1f);
            }

            // 收紧脉冲挤火星
            PxStick.Sparks(p, Cx, Cy, t, 1.50f, 0.50f, 9, -2.6f, 0.6f, 28f, 78f, 60f, _seed + 40, Spark, 1f, 1.5f, 0f);
            PxStick.Sparks(p, Cx, Cy, t, 2.00f, 0.50f, 9, -2.6f, 0.6f, 28f, 78f, 60f, _seed + 41, Spark, 1f, 1.5f, 0f);
        }
    }
}
