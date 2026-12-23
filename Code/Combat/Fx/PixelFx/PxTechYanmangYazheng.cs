using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎蟒·压挣（tq_yanmang_yazheng）：Hex 变化技。
    /// 蟒身重重压住腿腰，对方越挣扎缠得越紧，被锁在原地动弹不得，只余胸口一阵阵发烫。
    /// 自绘重做（暗红炎 8 阶，204×136 / 2.6s / 30fps / 贴地）。
    /// 分镜：两圈粗蟒身横压叠在一起（前圈 + 后圈，节环 + 脊亮 + 头尾），一道蟒身压梁自上方斜压下来
    /// → 两次收紧脉冲（圈变小变亮、挤火星、被压处地面崩小裂纹）→ 尾段松开一线余烬。
    /// 全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechYanmangYazheng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmang_yazheng", "炎蟒·压挣", 204, 136, 102, 112, 2.6f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#330F05");
        private static readonly uint C2 = PxColor.Hex("#4E1505");
        private static readonly uint C3 = PxColor.Hex("#892607");
        private static readonly uint C4 = PxColor.Hex("#C13708");
        private static readonly uint C5 = PxColor.Hex("#E83E06");
        private static readonly uint C6 = PxColor.Hex("#F5A57B");
        private static readonly uint C7 = PxColor.Hex("#FAD4BE");
        private static readonly uint[] Spark = {
            PxColor.Hex("#FAD4BE"), PxColor.Hex("#F48F33"), PxColor.Hex("#E83E06"), PxColor.Hex("#CE380A") };

        private static readonly PxTechFamKit.Ramp Body = new PxTechFamKit.Ramp(C0, C2, C3, C5, C7);

        private const float Cx = 0f, Cy = -10f;
        private const float TWrap0 = 0.10f, TWrap1 = 0.50f;
        private const float TGone0 = 2.10f, TGone1 = 2.52f;
        private readonly int _seed = 6717;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Loose { get { return PxMath.Smooth(TGone0, TGone1, _t); } }
        private float Pulse1 { get { return PxStick.Pulse(_t, 0.90f, 0.12f, 0.18f, 0.22f); } }
        private float Pulse2 { get { return PxStick.Pulse(_t, 1.60f, 0.12f, 0.18f, 0.22f); } }
        private float Tighten { get { return 1f - 0.16f * (Pulse1 + Pulse2); } }

        private void CoilPath(float s, out float x, out float y, float rx, float ry, float ox, float oy, float k)
        {
            float th = s * 2f * (float)Math.PI;
            x = ox + rx * k * (float)Math.Cos(th);
            y = oy + ry * k * (float)Math.Sin(th);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = 1f - 0.6f * Loose;
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(Cx, 1f, 30f, 5.4f, C1, 1f); }
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(Cx, 0.6f, 19f, 3.2f, C2, 1f); }
            PxTechFamKit.GroundBand(p, Cx, Cy + 1f, 26f * Tighten, 9f * Tighten, 0.72f, C1, C3, C4, 1f);
            p.Glow(Cx, Cy, 26f, C4, 0.16f * k);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float loose = Loose;
            float k = 1f - 0.72f * loose;
            if (k <= 0.04f) return;

            float wrap = PxMath.OutCubic(PxMath.Seg(t, TWrap0, TWrap1));
            float tight = Tighten;

            // 后圈（压在下面，略暗）
            PxTechFamKit.Serpent(p, (float s, out float x, out float y) =>
                CoilPath(s, out x, out y, 26f, 13f, Cx, Cy, tight),
                0f, wrap, 6.0f, 6.6f, Body, k * 0.85f, 0f, 8f, 0f, 11);

            // 压梁：自上方斜压下来的蟒身
            PxTechFamKit.Serpent(p, (float s, out float x, out float y) =>
            {
                x = -30f + 36f * s;
                y = -44f + 32f * s - 4f * (float)Math.Sin(s * (float)Math.PI);
            }, 0f, wrap, 6.6f, 5.6f, Body, k, 0f, 7f, 0.6f, 10);

            // 前圈（叠在上面，更亮）
            PxTechFamKit.Serpent(p, (float s, out float x, out float y) =>
                CoilPath(s, out x, out y, 21f, 10f, Cx + 2f, Cy - 2f, tight),
                0f, wrap, 7.0f, 7.6f, Body, k, 0f, 8f, 1.4f, 11);

            // 前圈蛇头：亮眼
            if (wrap > 0.3f)
            {
                float hx, hy;
                CoilPath(1f, out hx, out hy, 21f, 10f, Cx + 2f, Cy - 2f, tight);
                p.Circle(hx, hy, 5.6f, C0, 1f);
                p.Circle(hx, hy, 4.6f, C4, 1f);
                p.Dot(hx, hy - 1f, C7, 1f);
            }

            // 收紧脉冲：被压处地面崩小裂纹
            float pulse = Math.Max(Pulse1, Pulse2);
            if (pulse > 0.05f)
            {
                for (int c = 0; c < 4; c++)
                {
                    float an = c * (float)Math.PI / 2f + 0.4f;
                    PxTechFamKit.Crack(p, Cx, 0f, an, 16f + 6f * pulse, _seed + 30 + c, C1, C4, C6, 1f, pulse);
                }
            }
            PxStick.Sparks(p, Cx, Cy - 2f, t, 0.90f, 0.50f, 9, -2.6f, 0.6f, 28f, 76f, 100f, _seed + 50, Spark, 1f, 1.5f, 0f);
            PxStick.Sparks(p, Cx, Cy - 2f, t, 1.60f, 0.50f, 9, -2.6f, 0.6f, 28f, 76f, 100f, _seed + 51, Spark, 1f, 1.5f, 0f);

            // 尾段松开一线余烬
            if (loose > 0.05f)
            {
                for (int i = 0; i < 7; i++)
                {
                    float cyc = PxMath.Fract(t * 0.9f + i * 0.19f);
                    float ex = Cx - 20f + 40f * PxStick.H(_seed, i, 6);
                    float ey = Cy - 6f - 34f * cyc;
                    PxEmberBrush.Ember(p, ex, ey, (1f - cyc) * k, 1.4f, Spark, 0.2f);
                }
            }
        }
    }
}
