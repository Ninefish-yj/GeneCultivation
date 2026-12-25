using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 回澜·Push the Wave（px-tech-tuilan）：纯特效形状层。
    /// 水澜推开借力滑出：脚下水纹向两侧荡开，身影顺着水势滑出，原处水面还留一道轻晃的尾澜。
    /// 148×96、原点 (74,76)、1.4s、30fps、施法者自身锚点。
    /// </summary>
    public sealed class PxTechTuilan : IPxEffect
    {
        public const int FrameW = 148;
        public const int FrameH = 96;
        public const int FrameOx = 74;
        public const int FrameOy = 76;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-tuilan", "回澜·Push the Wave",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float PushEnd = 0.70f;
        private const float FadeStart = 0.95f;
        private const float CX = 0f, CY = -12f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _wake = new PxWaterLib.Ripples();
        private readonly int _seed;
        private float _t;

        public PxTechTuilan() : this(null, 79) { }

        public PxTechTuilan(uint[] palette = null, int seed = 79)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#061420"), PxColor.Hex("#0C2A3C"), PxColor.Hex("#14455C"),
                PxColor.Hex("#206380"), PxColor.Hex("#3387AA"), PxColor.Hex("#5DB0CF"),
                PxColor.Hex("#A8DDEC"), PxColor.White
            }, 8);
            _seed = seed * 23 + 11;

            // 身后两道尾澜：左右先后脚荡开
            _wake.Add(-6f, 0f, 3f, 20f, 0.85f, 1, 3.4f, 0.85f, 0.18f, 0.30f, delay: 0.18f);
            _wake.Add(6f, 0f, 3f, 20f, 0.85f, 1, 3.4f, 0.85f, 0.18f, 0.30f, delay: 0.30f);
        }

        public void Update(float dt)
        {
            _t += dt;
            _wake.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(CX, 1.2f, 16f, 3.2f, _c[1], 0.26f * fade);
            _wake.Draw(p, _c, 0);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float push = PxMath.Smooth(0.15f, PushEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 左右两推浪：从脚边向两侧分开的半弧，浪峰朝外
            float r = 12f + 9f * push;
            for (int side = -1; side <= 1; side += 2)
            {
                float a0 = side < 0 ? (float)Math.PI * 1.05f : (float)Math.PI * 0.95f;
                float a1 = side < 0 ? (float)Math.PI * 1.85f : (float)Math.PI * 0.15f;
                PxStick.Arc(p, CX, CY, r, a0, a1, _c[4], 0.80f * push * fade, 0.8f, 2f);
                PxStick.Arc(p, CX, CY, r - 1.6f, a0, a1, _c[6], 0.65f * push * fade, 0.8f, 1f);
                // 浪脚白沫
                for (int i = 0; i < 3; i++)
                {
                    float bx = CX + side * (8f + 6f * push) + PxStick.HS(_seed, i, 51 + side) * 2f;
                    float by = 2f - 2f * PxStick.H(_seed, i, 52 + side);
                    PxWaterLib.Billow(p, bx, by, 1.6f + 1.4f * push, _c, 0.70f * push * fade);
                }
            }

            // 滑步尾迹：贴地几道朝后拖的水线
            for (int i = 0; i < 6; i++)
            {
                float u = (i + 1) / 7f;
                float yy = CY + 6f * u;
                float halfW = 4f + 10f * push * u;
                p.Line(CX - halfW, yy, CX + halfW, yy, _c[3], 0.35f * (1f - 0.5f * u) * fade);
            }

            // 推浪定帧：脚下一亮，两侧水花轻溅
            PxStick.Sparks(p, CX, CY + 4f, t, 0.30f, 0.50f, 12,
                -2.6f, -0.5f, 18f, 60f, 110f, _seed + 61,
                new[] { _c[7], _c[6], _c[4], _c[2] }, 0.45f, 1.3f, -1f);

            // 余韵：尾澜留一圈缓晃的水光
            if (t > FadeStart)
            {
                p.Dot(CX, 0f, _c[6], 0.50f * fade);
            }
        }
    }
}
