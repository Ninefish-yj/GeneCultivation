using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 归墟·Return to Source（px-tech-guiyuan）：纯特效形状层。
    /// 散出的水力回流补回损耗：身周散开的水光像被什么吸着，一道一道回到体内，最后一道回流补满周身。
    /// 124×96、原点 (56,76)、2.0s、30fps、施法者自身锚点。
    /// </summary>
    public sealed class PxTechGuiyuan : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.00f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-guiyuan", "归墟·Return to Source",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float DrawInEnd = 1.40f;
        private const float FadeStart = 1.60f;
        private const float CX = 0f, CY = -18f;
        private const int Streams = 10;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechGuiyuan() : this(null, 101) { }

        public PxTechGuiyuan(uint[] palette = null, int seed = 101)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0A1020"), PxColor.Hex("#142446"), PxColor.Hex("#20406E"),
                PxColor.Hex("#2F5F9C"), PxColor.Hex("#4A84BE"), PxColor.Hex("#7AB3DC"),
                PxColor.Hex("#BEE2F6"), PxColor.White
            }, 8);
            _seed = seed * 19 + 7;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(CX, 1.2f, 12f, 2.6f, _c[1], 0.26f * fade);
            PxWaterLib.Ring(p, CX, 0.6f, 7f + 8f * PxMath.Smooth(0.20f, DrawInEnd, _t),
                0.24f, 0.40f * fade, _c, new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 3 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 回流：身周散开的水光一道一道被吸回体内
            for (int i = 0; i < Streams; i++)
            {
                float delay = 0.10f + i * 0.05f;
                float age = t - delay;
                if (age < 0f) continue;
                float u = PxMath.Seg(age, 0f, 1.00f);
                float a = i * PxMath.TAU / Streams + 0.3f;
                float r0 = 16f + 3f * PxStick.H(_seed, i, 71);
                float rr = r0 * (1f - u) + 3f;
                float swirl = a + 0.5f * (1f - u);
                float x0 = (float)Math.Cos(swirl) * r0;
                float y0 = CY + (float)Math.Sin(swirl) * r0 * 0.72f;
                float x1 = (float)Math.Cos(swirl) * rr;
                float y1 = CY + (float)Math.Sin(swirl) * rr * 0.72f;
                p.Line(x0, y0, x1, y1, _c[3], 0.40f * (1f - 0.4f * u) * fade);
                p.Dot(x1, y1, _c[6], 0.60f * (1f - 0.3f * u) * fade);
                if (u > 0.55f) p.Glow(x1, y1, 2.5f, _c[5], 0.20f * fade);
            }

            // 归核：回流汇到周身，冷亮一团渐渐鼓起
            float gather = PxMath.Smooth(0.30f, DrawInEnd, t);
            p.Glow(CX, CY, 8f + 5f * gather, _c[4], 0.28f * gather * fade);
            p.Dot(CX, CY, _c[7], 0.75f * gather * fade);

            // 未及收回的余芒：外围几点缓缓往回飘
            for (int i = 0; i < 5; i++)
            {
                float age = t - (0.30f + i * 0.14f);
                if (age < 0f || age > 1.10f) continue;
                float k = 1f - age / 1.10f;
                float a = i * PxMath.TAU / 5f + 0.5f;
                float rr = 14f * (1f - age) + 3f;
                p.Dot(CX + (float)Math.Cos(a) * rr, CY + (float)Math.Sin(a) * rr * 0.72f,
                    _c[5], 0.45f * k * fade);
            }

            // 余韵：壳心留一层未散的回水光
            if (fade <= 0.05f)
            {
                p.Dot(CX, CY, _c[5], 0.50f);
            }
        }
    }
}
