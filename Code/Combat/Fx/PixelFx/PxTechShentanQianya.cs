using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 深潭·潜压（px-tech-shentan_qianya）：纯特效形状层。
    /// 四拍/母题：贯压→无声→凹印→余痕。一线极深水压从指尖贯出，无声无花，压在甲上只留一道暗蓝凹印；单位姿态由 ActorPosture 驱动。
    /// 136×96、原点 (66,56)、1.30s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechShentanQianya : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 96;
        public const int FrameOx = 66;
        public const int FrameOy = 56;
        public const float Duration = 1.30f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-shentan_qianya", "深潭·潜压·Deep Pool: Under Pressure",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float PierceEnd = 0.45f;
        private const float Settle = 0.95f;
        private const float HX = -12f, HY = -10f;
        private const float LX = 38f, LY = -8f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechShentanQianya() : this(null, 211) { }

        public PxTechShentanQianya(uint[] palette = null, int seed = 211)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 29 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            // 落点甲上的凹印：一汪暗蓝浅痕，不溅水花
            if (_t < PierceEnd) return;
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            p.Ellipse(LX, LY + 2f, 5f, 2.2f, _c[1], 0.30f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 贯压：指尖一线极深水压平直贯出，尾迹细而沉
            if (t < PierceEnd)
            {
                float u = PxMath.Clamp(t / PierceEnd);
                float ease = PxMath.OutQuad(u);
                float x = HX + (LX - HX) * ease;
                float y = HY + (LY - HY) * ease;
                p.Line(x - 14f, y, x, y, _c[1], 0.70f);
                p.Line(x - 8f, y, x, y, _c[3], 0.85f);
                p.Dot(x, y, _c[5], 0.9f);
            }

            // 2) 压印定格：落点一圈沉水压向内收拢，不溅明花
            if (t >= PierceEnd)
            {
                float u = PxMath.Smooth(0f, Settle, t - PierceEnd);
                float fade = 1f - PxMath.Smooth(Settle, Duration, t);
                PxWaterLib.Ring(p, LX, LY, 7f - 3f * u, 0.40f, 0.45f * fade, _c,
                    new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 5 });
                p.Dot(LX, LY, _c[0], 0.50f * fade);
                p.Dot(LX, LY - 0.5f, _c[6], 0.30f * fade);
            }
        }
    }
}
