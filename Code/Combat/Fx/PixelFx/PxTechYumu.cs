using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 倾潮·Rain Curtain（px-tech-yumu）：纯特效形状层。
    /// 雨帘垂落缠住目标脚步：目标四周垂下密密雨丝，织成一圈走不出去的帘子，帘脚水纹轻晃。
    /// 124×96、原点 (56,76)、1.8s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechYumu : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 1.80f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yumu", "倾潮·Rain Curtain",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float GrowEnd = 1.30f;
        private const float FadeStart = 1.35f;
        private const float Rx = 18f;
        private const float Ry = 5f;
        private const int Strands = 16;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechYumu() : this(null, 59) { }

        public PxTechYumu(uint[] palette = null, int seed = 59)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#04101C"), PxColor.Hex("#0A2238"), PxColor.Hex("#123A5A"),
                PxColor.Hex("#1C5680"), PxColor.Hex("#2A76A8"), PxColor.Hex("#4C9ECB"),
                PxColor.Hex("#9AD3EC"), PxColor.White
            }, 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 帘脚一圈湿痕与缓推波纹
            p.Ellipse(0f, 1.0f, Rx + 3f, Ry + 1.5f, _c[1], 0.28f * fade);
            PxWaterLib.Ring(p, 0f, 0f, Rx, 0.26f, 0.50f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 3 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float grow = PxMath.Smooth(0.18f, GrowEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[5], 0.45f);
                return;
            }

            // 帘幕半透面：围出一圈淡蓝水膜
            p.Ellipse(0f, -12f, Rx, 12f, _c[2], 0.14f * grow * fade);

            // 垂丝帘：一圈竖向雨丝沿椭圆排布，随水势轻摆
            float topY = -26f * grow;
            for (int i = 0; i < Strands; i++)
            {
                float a = i * PxMath.TAU / Strands + 0.12f * t;
                float ex = (float)Math.Cos(a) * Rx;
                float sway = PxMath.Noise(t * 3.1f + i * 1.3f, _seed + 5) * 1.4f;
                float rough = PxMath.Noise(i * 0.9f - t * 7f, _seed + 6);
                if (rough < -0.72f) continue;
                uint col = rough > 0.2f ? _c[5] : _c[3];
                p.Line(ex, topY, ex + sway, 0f, col, 0.70f * grow * fade);
                if (rough > 0.45f) p.Dot(ex + sway, topY + 4f, _c[6], 0.60f * grow * fade);
            }

            // 帘心一点潮气
            p.Glow(0f, -10f, 8f, _c[4], 0.22f * grow * fade);

            // 余韵：帘脚几粒悬而未落的水珠
            if (t > FadeStart - 0.15f)
            {
                for (int i = 0; i < 4; i++)
                {
                    float bx = PxStick.HS(_seed, i, 61) * (Rx - 2f);
                    float by = -3f - 3f * PxStick.H(_seed, i, 62);
                    p.Dot(bx, by, _c[6], 0.50f * fade);
                }
                p.Dot(0f, 0f, _c[7], 0.55f * fade);
            }
        }
    }
}
