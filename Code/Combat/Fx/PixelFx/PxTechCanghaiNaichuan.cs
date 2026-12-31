using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 沧海·纳川（px-tech-canghai_naichuan）：纯特效形状层。
    /// 四拍/母题：四向收拢·沉膜·纳海·静敛。四方水气一同往身上收拢，在体表积成一层深海般的沉重水膜；水膜由外向内汇流。
    /// 124×96、原点 (56,76)、2.20s、30fps、自身锚点。
    /// </summary>
    public sealed class PxTechCanghaiNaichuan : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-canghai_naichuan", "沧海·纳川·Boundless Sea: Receive Streams",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float DrawInEnd = 1.30f;
        private const float FadeStart = 1.80f;
        private const float CX = 0f, CY = -18f;
        private const int Streams = 10;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechCanghaiNaichuan() : this(null, 221) { }

        public PxTechCanghaiNaichuan(uint[] palette = null, int seed = 221)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 19 + 7;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(CX, 1.2f, 13f, 2.8f, _c[1], 0.26f * fade);
            PxWaterLib.Ring(p, CX, 0.6f, 8f + 7f * PxMath.Smooth(0.20f, DrawInEnd, _t),
                0.24f, 0.35f * fade, _c, new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 3 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 1) 四向水气收拢：十道细流从身周旋向体表
            for (int i = 0; i < Streams; i++)
            {
                float delay = 0.10f + i * 0.05f;
                float age = t - delay;
                if (age < 0f) continue;
                float u = PxMath.Seg(age, 0f, 1.00f);
                float a = i * PxMath.TAU / Streams + 0.3f;
                float r0 = 17f + 3f * PxStick.H(_seed, i, 71);
                float rr = r0 * (1f - u) + 3f;
                float swirl = a + 0.5f * (1f - u);
                float x = CX + (float)Math.Cos(swirl) * rr;
                float y = CY + (float)Math.Sin(swirl) * rr * 0.85f;
                p.Line(x, y, CX + (float)Math.Cos(swirl) * (rr - 4f), CY + (float)Math.Sin(swirl) * (rr - 4f) * 0.85f,
                    _c[4], 0.50f * (1f - u * 0.4f) * fade);
            }

            // 2) 体表深海沉膜：一圈暗蓝厚膜缓呼吸
            float shell = PxMath.Smooth(0.30f, DrawInEnd, t);
            PxStick.Ring(p, CX, CY, 11f, 13f, 2.2f, _c[2], 0.30f * shell * fade);
            PxStick.Ring(p, CX, CY, 8.5f, 10.5f, 1.2f, _c[4], 0.22f * shell * fade);
            p.Dot(CX, CY, _c[7], 0.40f * shell * fade);
        }
    }
}
