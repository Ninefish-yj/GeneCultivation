using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 深潭·压桥（px-tech-shentan_yaqiao）：纯特效形状层。
    /// 四拍/母题：聚潭→按压→沉压→余沉。掌底聚出一团沉甸甸的潭水按在对方胸口，水团越压越沉、外缘压出暗蓝水痕；单位姿态由 ActorPosture 驱动。
    /// 132×100、原点 (66,64)、1.50s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechShentanYaqiao : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 100;
        public const int FrameOx = 66;
        public const int FrameOy = 64;
        public const float Duration = 1.50f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-shentan_yaqiao", "深潭·压桥·Deep Pool: Press",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float GatherEnd = 0.25f;
        private const float PressEnd = 0.80f;
        private const float FadeStart = 1.15f;
        private const float TX = 0f, TY = -12f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechShentanYaqiao() : this(null, 209) { }

        public PxTechShentanYaqiao(uint[] palette = null, int seed = 209)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 压在胸口下沿的一汪沉水
            p.Ellipse(TX, TY + 6f, 10f, 3.0f, _c[1], 0.30f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float gather = PxMath.Smooth(0.05f, GatherEnd, t);
            float press = PxMath.Seg(t, GatherEnd, PressEnd);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(TX, TY, _c[5], 0.45f);
                return;
            }

            // 1) 聚潭：掌底先聚出一团暗蓝深水，越聚越沉
            float r = 6f + 4f * gather - 1.5f * press;
            p.Glow(TX, TY, r + 3f, _c[2], 0.26f * fade);
            p.Disc(TX, TY, r, _c[1], 0.34f * fade);
            p.Circle(TX, TY, r * 0.82f, _c[3], 0.55f * gather * fade);

            // 2) 按压：水团被压得扁平摊开，顶心压出一洼深暗
            p.Ellipse(TX, TY + 1f, r + 3f * press, r * 0.42f, _c[2], 0.30f * fade);
            p.Dot(TX, TY, _c[0], 0.55f * press * fade);

            // 3) 压到极处的一记沉下水晕
            float beat = PxStick.Pulse(t, 0.55f, 0.10f, 0.16f, 0.25f);
            PxWaterLib.Ring(p, TX, TY, 6f + 5f * beat, 0.40f, 0.40f * beat * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 3 });

            // 水团边缘几点被挤落的深水
            for (int i = 0; i < 3; i++)
            {
                float k = PxStick.HS(_seed, i, 81) * r;
                p.Dot(TX + k, TY + r * 0.5f, _c[4], 0.35f * fade);
            }
        }
    }
}
