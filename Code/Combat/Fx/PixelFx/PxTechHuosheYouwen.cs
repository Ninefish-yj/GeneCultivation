using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火蛇·游纹（tq_huoshe_youwen）：Ranged 特征技。
    /// 小臂上那道红纹缓缓游动，贴着地面窜出几线火痕，遇敌便绕着对方脚踝打转撕咬。
    /// 自绘重做（亮橙 8 阶，204×136 / 2.5s / 30fps / 贴地）。
    /// 分镜：小臂红纹蓄亮 → 三条细火蛇 S 形贴地窜向目标 → 绕脚踝打圈追逐（相位错开）
    /// → 两记抬头小咬（一口小火星）→ 窜散收尾。全程实心落色，不用细线椭圆环、网点填充。
    /// </summary>
    public sealed class PxTechHuosheYouwen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoshe_youwen", "火蛇·游纹", 204, 136, 102, 112, 2.5f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351709");
        private static readonly uint C2 = PxColor.Hex("#53230D");
        private static readonly uint C3 = PxColor.Hex("#923E16");
        private static readonly uint C4 = PxColor.Hex("#D05E20");
        private static readonly uint C5 = PxColor.Hex("#FF7A2A");
        private static readonly uint C6 = PxColor.Hex("#FFBE8A");
        private static readonly uint C7 = PxColor.Hex("#FFE0C5");
        private static readonly uint[] Spark = {
            PxColor.Hex("#FFE0C5"), PxColor.Hex("#FFAD45"), PxColor.Hex("#FF7A2A"), PxColor.Hex("#DA561C") };

        private static readonly PxTechFamKit.Ramp Body = new PxTechFamKit.Ramp(C0, C2, C3, C5, C7);

        private const float Tx = 24f, Ty = -6f;
        private const float TApp0 = 0.35f, TApp1 = 1.10f;
        private const float TOrbit0 = 1.10f, TOrbit1 = 1.90f;
        private readonly int _seed = 6427;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Scatter { get { return PxMath.Smooth(TOrbit1, 2.42f, _t); } }
        private float Bite1 { get { return PxStick.Pulse(_t, 1.34f, 0.06f, 0.10f, 0.16f); } }
        private float Bite2 { get { return PxStick.Pulse(_t, 1.64f, 0.06f, 0.10f, 0.16f); } }

        private void SnakePath(int i, float s, out float x, out float y)
        {
            float phase = i * (float)Math.PI * 2f / 3f;
            if (_t < TOrbit0)
            {
                x = -74f + 98f * s;
                y = -16f + 10f * s + 7f * (float)Math.Sin(s * 6.283f + phase);
                return;
            }
            float ang = phase + (_t - TOrbit0) * 2.6f - s * 0.9f;
            float r = 15f;
            x = Tx + r * (float)Math.Cos(ang);
            y = Ty + r * 0.45f * (float)Math.Sin(ang);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = 1f - 0.6f * Scatter;
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(Tx, 1f, 22f, 4.6f, C1, 1f); }
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(Tx, 0.6f, 14f, 2.8f, C2, 1f); }
            p.Glow(Tx, Ty, 20f, C4, 0.14f * k);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = 1f - 0.78f * Scatter;
            if (k <= 0.04f) return;

            // 起手：小臂位置一小簇红纹亮起
            if (t < TApp1)
            {
                float lit = PxMath.Smooth(0.04f, TApp0, t);
                p.Glow(-64f, -40f, 12f, C5, 0.30f * lit);
                for (int i = 0; i < 4; i++)
                {
                    float rx = -68f + i * 3.2f;
                    float ry = -40f + 3f * (float)Math.Sin(i * 1.4f);
                    p.Circle(rx, ry, 1.8f, C2, 1f * lit);
                    p.Dot(rx, ry - 0.6f, C5, 1f * lit);
                    if (i % 2 == 0) p.Dot(rx + 0.8f, ry - 1f, C7, 1f * lit);
                }
                PxTechFamKit.SolidFlame(p, -62f, -40f, 12f * lit, 6f, -2f, 1f, t, _seed + 1, C3, C5, C7, 1f);
            }

            // 三条细火蛇
            float headS;
            if (t < TApp0) headS = 0f;
            else if (t < TApp1) headS = PxMath.OutCubic(PxMath.Seg(t, TApp0, TApp1));
            else headS = 1f;

            for (int i = 0; i < 3; i++)
            {
                int si = _seed + 10 + i * 7;
                PxTechFamKit.Serpent(p, (float s, out float x, out float y) => SnakePath(i, s, out x, out y),
                    0f, headS, 2.3f, 3.0f, Body, k, 1.4f, 8f, i * 1.7f, 8);

                // 蛇头小亮点
                if (headS > 0.2f)
                {
                    float hx, hy; SnakePath(i, headS, out hx, out hy);
                    p.Dot(hx, hy - 1f, C7, 1f * k);
                    p.Dot(hx - 1f, hy - 1.6f, C6, 1f * k);
                }
            }

            // 两记抬头小咬：一口小火星
            float bite = Math.Max(Bite1, Bite2);
            if (bite > 0.02f)
            {
                p.Circle(Tx, Ty - 2f, 5.5f * bite, C4, 1f);
                p.Circle(Tx, Ty - 2f, 3.2f * bite, C6, 1f);
                p.Dot(Tx, Ty - 2f, C7, 1f);
                p.Glow(Tx, Ty - 2f, 12f, C5, 0.30f * bite);
            }
            PxStick.Sparks(p, Tx, Ty - 2f, t, 1.34f, 0.40f, 7, -2.6f, 0.6f, 26f, 70f, 110f, _seed + 40, Spark, 1f, 1.5f, 0f);
            PxStick.Sparks(p, Tx, Ty - 2f, t, 1.64f, 0.40f, 7, -2.6f, 0.6f, 26f, 70f, 110f, _seed + 41, Spark, 1f, 1.5f, 0f);

            // 窜散：余烬向两侧撇出
            if (Scatter > 0.05f)
            {
                for (int i = 0; i < 7; i++)
                {
                    float cyc = PxMath.Fract(t * 1.0f + i * 0.19f);
                    float ex = Tx + (i - 3f) * 10f + 6f * cyc;
                    float ey = Ty - 4f - 30f * cyc;
                    PxEmberBrush.Ember(p, ex, ey, (1f - cyc) * k, 1.3f, Spark, 0.2f);
                }
            }
        }
    }
}
