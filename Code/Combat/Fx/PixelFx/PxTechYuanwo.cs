using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 渊涡·Abyssal Maelstrom（px-tech-yuanwo）：纯特效形状层。
    /// 地面慢慢旋起一圈深色水涡，越转越急，周围的水汽都被吸进去；站在涡边的人像被往下拽，怎么挣都挣不开；单位姿态由 ActorPosture 驱动。
    /// 176×120、原点 (88,88)、2.40s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechYuanwo : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 120;
        public const int FrameOx = 88;
        public const int FrameOy = 88;
        public const float Duration = 2.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yuanwo", "渊涡·Abyssal Maelstrom",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#050A14"), PxColor.Hex("#0A1528"), PxColor.Hex("#102340"), PxColor.Hex("#18365E"),
            PxColor.Hex("#244E84"), PxColor.Hex("#3B72AC"), PxColor.Hex("#86B4DA"), PxColor.White
        };

        private const float OpenEnd = 0.35f;
        private const float SpinEnd = 1.70f;
        private const float FadeStart = 1.90f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechYuanwo() : this(null, 97) { }

        public PxTechYuanwo(uint[] palette = null, int seed = 97)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 29 + 13;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float open = PxMath.Smooth(0.10f, OpenEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);

            // 涡心暗潭：外圈一片深不见底的湿床
            float bedR = 9f + 17f * open;
            p.Disc(0f, 1.4f, bedR, _c[0], 0.34f * fade);
            p.Ellipse(0f, 0.8f, bedR, bedR * 0.24f, _c[1], 0.18f * fade);

            // 外沿两圈低压水环，随涡势转
            for (int i = 0; i < 2; i++)
            {
                float age = _t - 0.20f - i * 0.40f;
                if (age < 0f || age > 1.1f) continue;
                float k = 1f - age / 1.1f;
                float r = 8f + 14f * age;
                PxWaterLib.Ring(p, 0f, 0f, r, 0.24f, 0.40f * k * open * fade, _c,
                    new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + i, Wob = 0.7f });
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float open = PxMath.Smooth(0.10f, OpenEnd, t);
            float spinU = PxMath.Seg(t, OpenEnd, SpinEnd);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[4], 0.45f);
                return;
            }

            // 涡心：一团沉下去的暗渊，越转越深
            p.Disc(0f, 0f, 5.5f, _c[0], 0.85f * open * fade);
            p.Circle(0f, 0f, 4.2f, _c[1], 0.60f * open * fade);
            p.Dot(0f, -1f, _c[3], 0.50f * open * fade);

            // 三条旋臂：由外向内卷进涡心，转速随涡势加快
            float rot = t * (1.1f + 1.7f * spinU);
            float armR = 24f * open;
            for (int i = 0; i < 3; i++)
            {
                for (int s = 0; s < 6; s++)
                {
                    float rr = armR - s * (armR / 6f);
                    if (rr < 2.5f) continue;
                    float a = rot + i * (float)Math.PI * 2f / 3f + (1f - rr / Math.Max(1f, armR)) * 1.6f;
                    float x = (float)Math.Cos(a) * rr;
                    float y = (float)Math.Sin(a) * rr * 0.24f;
                    float lit = 1f - rr / Math.Max(1f, armR);
                    uint col = lit > 0.6f ? _c[5] : lit > 0.3f ? _c[4] : _c[3];
                    p.Dot(x, y, col, (0.40f + 0.45f * lit) * open * fade);
                    if (s < 2) p.Light(x, y, _c[4], 0.25f * lit * open * fade);
                }
            }

            // 被吸进去的水泡：外围几颗沿螺旋扫向涡心
            for (int i = 0; i < 8; i++)
            {
                float age = t - (0.25f + i * 0.10f);
                if (age < 0f || age > 1.1f) continue;
                float k = 1f - age / 1.1f;
                float a = i * (float)Math.PI * 2f / 8f + rot * 0.7f;
                float rr = 18f * (1f - age * 0.7f) + 3f;
                float bx = (float)Math.Cos(a) * rr;
                float by = (float)Math.Sin(a) * rr * 0.24f;
                p.Circle(bx, by, 1.0f, _c[4], 0.50f * k * fade);
            }

            // 收尾：涡心留一点压着的暗蓝光
            if (fade <= 0.08f)
            {
                p.Dot(0f, 0f, _c[4], 0.5f * fade);
            }
        }
    }
}
