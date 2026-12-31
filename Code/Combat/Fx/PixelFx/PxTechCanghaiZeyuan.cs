using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 沧海·泽原（px-tech-canghai_zeyuan）：纯特效形状层。
    /// 四拍/母题：漫野·化泽·浪推·余波。海水漫过原野，把一整片地界化成泽国，水线一浪接一浪地推，远处浪层叠到天边。
    /// 176×120、原点 (88,88)、2.40s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechCanghaiZeyuan : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 120;
        public const int FrameOx = 88;
        public const int FrameOy = 88;
        public const float Duration = 2.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-canghai_zeyuan", "沧海·泽原·Boundless Sea: Flood Plain",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float SpreadEnd = 1.50f;
        private const float FadeStart = 2.00f;
        private const int Waves = 4;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _rings = new PxWaterLib.Ripples();
        private readonly int _seed;
        private float _t;

        public PxTechCanghaiZeyuan() : this(null, 223) { }

        public PxTechCanghaiZeyuan(uint[] palette = null, int seed = 223)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
            for (int i = 0; i < Waves; i++)
            {
                _rings.Add(0f, 0f, 5f, 28f + i * 7f, 1.60f,
                    2, 3.6f, 0.75f, 0.15f, 0.30f, delay: 0.20f + i * 0.34f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            _rings.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, SpreadEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);

            // 泽国水床：大范围暗蓝水面，随漫野加宽
            float bedR = 10f + 22f * spread;
            p.Disc(0f, 1.4f, bedR, _c[1], 0.28f * fade);
            p.Ellipse(0f, 0.8f, bedR, bedR * 0.22f, _c[2], 0.14f * fade);
            _rings.Draw(p, _c, 0);
        }

        public void Draw(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, SpreadEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[6], 0.5f);
                return;
            }

            // 一浪接一浪的层浪：横向短亮线错相位推远
            for (int i = 0; i < 10; i++)
            {
                float rr = 6f + 18f * PxStick.H(_seed, i, 72) * spread;
                float a = PxStick.HS(_seed, i, 71) * (float)Math.PI;
                float ph = PxMath.Noise(_t * 2.0f + i * 1.1f, _seed + 73);
                if (ph < 0.30f) continue;
                float x0 = (float)Math.Cos(a) * rr;
                float y0 = (float)Math.Sin(a) * rr * 0.22f;
                p.Line(x0, y0, x0 + (float)Math.Cos(a) * 7f, y0 + (float)Math.Sin(a) * 1.8f,
                    _c[5], 0.34f * fade * ph);
            }

            // 远层浪影：两道贴地暗蓝长弧
            PxStick.Arc(p, 0f, 0f, 16f * spread, 0.15f, 2.99f, _c[3], 0.18f * fade, 0.85f, 1.6f);
            p.Dot(0f, 0f, _c[7], 0.30f * (1f - spread) * fade);
        }
    }
}
