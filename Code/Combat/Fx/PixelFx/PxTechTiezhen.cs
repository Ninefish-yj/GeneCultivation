using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 贴针·Close Needle（px-tech-tiezhen）：纯特效形状层。
    /// 侧身贴近，把一枚水针从甲缝里送进去，抽手时带出一缕凉气，命中处只溅出一星水花；单位姿态由 ActorPosture 驱动。
    /// 128×96、原点 (64,46)、1.2s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechTiezhen : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 96;
        public const int FrameOx = 64;
        public const int FrameOy = 46;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-tiezhen", "贴针·Close Needle",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#051226"), PxColor.Hex("#0A2548"), PxColor.Hex("#123F70"), PxColor.Hex("#1E5F9C"),
            PxColor.Hex("#3484C4"), PxColor.Hex("#63ACE0"), PxColor.Hex("#B0DCF5"), PxColor.White
        };

        private const float StabAt = 0.20f;
        private const float Settle = 0.85f;
        private const float SX = -10f, SY = 0f;
        private const float JX = 0f, JY = -2f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechTiezhen() : this(null, 73) { }

        public PxTechTiezhen(uint[] palette = null, int seed = 73)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 31 + 13;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            if (fade <= 0.02f) return;
            // 甲缝处的一点湿痕
            p.Disc(JX, JY + 1f, 4f, _c[1], 0.22f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 贴近：短针藏在身侧，随即递到甲缝前
            if (t < StabAt)
            {
                float k = PxMath.Smooth(0f, StabAt, t);
                float ex = SX + (JX - SX) * k;
                float ey = SY + (JY - SY) * k;
                p.Line(SX, SY, ex, ey, _c[4], 0.70f);
                p.Dot(ex, ey, _c[6], 0.85f * k);
                p.Glow(ex, ey, 3.5f, _c[4], 0.22f * k);
            }

            // 2) 送入：针身一线没入甲缝，白芯贴两侧暗蓝边
            float stab = PxMath.Seg(t, StabAt - 0.03f, StabAt + 0.08f);
            if (t >= StabAt - 0.03f && t < StabAt + 0.30f)
            {
                p.GlowLine(SX, SY, JX, JY, 2f, _c[3], 0.22f * stab);
                p.Line(SX, SY + 1f, JX, JY + 1f, _c[2], 0.72f * stab);
                p.Line(SX, SY, JX, JY, _c[4], 0.85f * stab);
                p.Line(SX, SY - 0.5f, JX, JY - 0.5f, _c[7], 0.90f * stab);
            }

            // 3) 命中定格：一星水花，窄而紧
            PxStick.Impact(p, JX, JY, t, StabAt, 7f, 0.55f,
                PxColor.White, _c[4], _c[3], _seed + 21, 5, 0.15f);
            PxStick.Sparks(p, JX, JY, t, StabAt + 0.02f, 0.45f, 8,
                -2.4f, -0.6f, 16f, 55f, 110f, _seed + 31, _drop, 0.5f, 1.3f, -1f);

            // 4) 抽手余凉：一缕短凉气往身侧收回，末段留一点湿光
            if (t > StabAt + 0.10f && t < Settle)
            {
                float k = 1f - PxMath.Smooth(StabAt + 0.10f, Settle, t);
                p.Line(JX, JY, JX - 8f * k, JY, _c[3], 0.30f * k);
                p.Dot(JX, JY, _c[6], 0.50f * k);
            }

            if (t > Duration - 0.15f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(Settle, Duration, t));
                p.Dot(JX, JY, PxColor.White, 0.55f * k);
            }
        }
    }
}
