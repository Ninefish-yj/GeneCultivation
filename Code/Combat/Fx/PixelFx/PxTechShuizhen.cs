using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水针·Water Needle（px-tech-shuizhen）：纯特效形状层。
    /// 指尖一捻一弹，凝出一枚细如牛毛的水针贴着空气直去，命中处只留一个几乎看不见的小湿点；单位姿态由 ActorPosture 驱动。
    /// 132×96、原点 (66,46)、1.2s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechShuizhen : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 96;
        public const int FrameOx = 66;
        public const int FrameOy = 46;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-shuizhen", "水针·Water Needle",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#051226"), PxColor.Hex("#0A2548"), PxColor.Hex("#123F70"), PxColor.Hex("#1E5F9C"),
            PxColor.Hex("#3484C4"), PxColor.Hex("#63ACE0"), PxColor.Hex("#B0DCF5"), PxColor.White
        };

        private const float Condense = 0.16f;
        private const float LandAt = 0.52f;
        private const float Settle = 0.90f;
        private const float SX = -8f, SY = -4f;
        private const float LX = -42f, LY = -4f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechShuizhen() : this(null, 71) { }

        public PxTechShuizhen(uint[] palette = null, int seed = 71)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 27 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            if (_t < LandAt) return;
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            PxWaterLib.Ring(p, LX, LY, 4f, 0.26f, 0.50f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Hot = true, Seed = _seed + 7 });
            p.Disc(LX, LY + 0.6f, 3.5f, _c[2], 0.14f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 捻针：指端一粒凉露抿成短针，鼓胀透亮
            if (t < Condense)
            {
                float k = PxMath.Smooth(0f, Condense, t);
                p.Glow(SX, SY, 5f + 4f * k, _c[4], 0.30f * k);
                p.Circle(SX, SY, 1.1f + 1.4f * k, _c[6], 0.9f * k);
                p.Dot(SX - 0.3f, SY - 0.3f, PxColor.White, k);
            }

            // 2) 弹针：脱手成一线细水针，沿 -x 方向贯到落点
            if (t >= Condense && t < LandAt + 0.05f)
            {
                float u = PxMath.Clamp((t - Condense) / (LandAt - Condense));
                float ease = PxMath.OutQuad(u);
                float x = SX + (LX - SX) * ease;
                float y = SY + (LY - SY) * ease;

                PxStick.SpeedLines(p, x + 5f, y + 1f, -1f, 0f, 14f, 4f, 4,
                    _seed + 31, _c[4], 0.50f * (1f - u));

                p.Line(x + 10f, y, x, y, _c[3], 0.80f);
                p.Line(x + 6f, y - 1f, x, y, _c[5], 0.88f);
                PxWaterLib.Bead(p, x, y, -160f, 0f, 3, _c, 1f);
            }

            // 3) 命中定格：窄小白闪 + 一两粒溅起的水珠
            PxStick.Impact(p, LX, LY, t, LandAt, 9f, 0.5f,
                PxColor.White, _c[4], _c[3], _seed + 41, 6, 0.16f);
            PxStick.Sparks(p, LX, LY, t, LandAt + 0.03f, 0.50f, 10,
                -2.8f, -0.4f, 20f, 70f, 120f, _seed + 51, _drop, 0.55f, 1.3f, -1f);

            // 4) 余韵：落点一两颗悬而未落的水珠，收尾渐隐
            if (t > Settle - 0.1f)
            {
                float k = 1f - PxMath.Smooth(Settle, Duration, t);
                for (int i = 0; i < 3; i++)
                {
                    float bx = LX + PxStick.HS(_seed, i, 61) * 7f;
                    float by = LY - 3f - 4f * PxStick.H(_seed, i, 62)
                               + 5f * PxMath.Noise(t * 3f + i * 1.7f, _seed + 63);
                    p.Dot(bx, by, _c[6], 0.55f * k);
                }
                p.Dot(LX, LY, PxColor.White, 0.65f * k);
            }
        }
    }
}
