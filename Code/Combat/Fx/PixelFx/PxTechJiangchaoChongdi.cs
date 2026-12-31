using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 江潮·冲堤（px-tech-jiangchao_chongdi）：纯特效形状层。
    /// 四拍/母题：收势·决口·冲退·余浪。整条江的势收在掌前一下推出，像决口的堤把人连甲冲退；一道宽厚水浪直线贯出。
    /// 148×100、原点 (74,62)、1.60s、30fps、落点锚点；单位姿态由 ActorPosture 驱动。
    /// </summary>
    public sealed class PxTechJiangchaoChongdi : IPxEffect
    {
        public const int FrameW = 148;
        public const int FrameH = 100;
        public const int FrameOx = 74;
        public const int FrameOy = 62;
        public const float Duration = 1.60f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-jiangchao_chongdi", "江潮·冲堤·River Tide: Dike Break",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float GatherEnd = 0.25f;
        private const float PushEnd = 0.60f;
        private const float Settle = 1.10f;
        private const float HX = -14f, HY = -10f;
        private const float LX = 40f, LY = -8f;

        private readonly uint[] _c;
        private readonly uint[] _foam;
        private readonly int _seed;
        private float _t;

        public PxTechJiangchaoChongdi() : this(null, 220) { }

        public PxTechJiangchaoChongdi(uint[] palette = null, int seed = 220)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _foam = new[] { _c[7], _c[6], _c[5], _c[3] };
            _seed = seed * 23 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            if (_t < PushEnd) return;
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            p.Ellipse(LX, 1.2f, 12f, 3.0f, _c[1], 0.24f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 收势：掌前一团蓄起的江势，水压渐沉
            if (t < GatherEnd)
            {
                float k = PxMath.Smooth(0f, GatherEnd, t);
                p.Dot(HX, HY, _c[5], 0.90f);
                p.Glow(HX, HY, 7f, _c[3], 0.28f * k);
                p.Circle(HX, HY, 3f * k, _c[5], 0.70f * k);
                if (k > 0.15f) p.Dot(HX, HY, _c[7], k);
            }

            // 2) 决口：宽厚水浪直线贯出，浪头翻着白沫
            if (t >= GatherEnd && t < PushEnd + 0.05f)
            {
                float u = PxMath.Clamp((t - GatherEnd) / (PushEnd - GatherEnd));
                float ease = PxMath.OutQuad(u);
                float x = HX + (LX - HX) * ease;
                p.Line(HX, HY + 2f, x, HY + 2f, _c[2], 0.60f);
                p.Line(HX, HY - 1f, x, HY - 1f, _c[4], 0.80f);
                p.Line(HX, HY - 3f, x, HY - 3f, _c[6], 0.55f);
                PxStick.SpeedLines(p, x + 6f, HY, 1f, 0f, 20f, 6f, 6,
                    _seed + 31, _c[4], 0.50f * (1f - u));
                PxWaterLib.Bead(p, x, HY, 180f, 0f, 3, _c, 1f);
            }

            // 3) 冲退：落点被浪头推得溅起大片水花
            PxStick.Impact(p, LX, LY, t, PushEnd, 15f, 0.55f,
                PxColor.White, _c[5], _c[3], _seed + 41, 10, 0.20f);
            PxStick.Sparks(p, LX, LY, t, PushEnd + 0.03f, 0.55f, 18,
                0.6f, -0.3f, 32f, 95f, 135f, _seed + 51, _foam, 0.50f, 1.3f, 1f);

            // 余浪：落点前方两道缓推的浅波
            if (t > Settle - 0.15f)
            {
                float k = 1f - PxMath.Smooth(Settle, Duration, t);
                PxWaterLib.Ring(p, LX, 0f, 6f + 5f * k, 0.26f, 0.35f * k, _c,
                    new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 5 });
            }
        }
    }
}
