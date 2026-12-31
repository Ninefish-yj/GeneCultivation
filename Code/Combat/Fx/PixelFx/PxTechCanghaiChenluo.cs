using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 沧海·沉落（px-tech-canghai_chenluo）：纯特效形状层。
    /// 四拍/母题：凝海·坠压·落海·余沉。一片海水的重量凝在一点落下，落地才知是整片海压了下来；深水团先凝实再沉坠，落点压出深坑。
    /// 136×100、原点 (68,62)、1.50s、30fps、落点锚点；单位姿态由 ActorPosture 驱动。
    /// </summary>
    public sealed class PxTechCanghaiChenluo : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 100;
        public const int FrameOx = 68;
        public const int FrameOy = 62;
        public const float Duration = 1.50f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-canghai_chenluo", "沧海·沉落·Boundless Sea: Sink",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float Condense = 0.30f;
        private const float LandAt = 0.62f;
        private const float Settle = 1.10f;
        private const float TX = 0f, TY = 0f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechCanghaiChenluo() : this(null, 222) { }

        public PxTechCanghaiChenluo(uint[] palette = null, int seed = 222)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            if (_t < LandAt) return;
            float u = PxMath.Smooth(0f, Settle, _t - LandAt);
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            // 整片海压出的深坑：一圈暗蓝沉水向外缓摊
            p.Disc(TX, 1.4f, 6f + 7f * u, _c[0], 0.32f * fade);
            p.Ellipse(TX, 0.8f, 9f + 5f * u, 3.0f, _c[1], 0.20f * fade);
            PxWaterLib.Ring(p, TX, 0f, 7f + 8f * u, 0.26f, 0.40f * fade, _c,
                new PxWaterLib.RingOpts { N = 2, Gap = 3.4f, Seed = _seed + 5 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 凝海：一点上方先凝出一团沉甸甸的深海
            if (t < Condense)
            {
                float k = PxMath.Smooth(0f, Condense, t);
                p.Dot(TX, -18f, _c[5], 0.90f);
                p.Glow(TX, -18f, 6f * k, _c[2], 0.26f * k);
                p.Disc(TX, -18f, 4f * k, _c[1], 0.34f * k);
                p.Circle(TX, -18f, 2.4f * k, _c[4], 0.60f * k);
            }

            // 2) 坠压：水团垂直沉坠到落点
            if (t >= Condense && t < LandAt + 0.05f)
            {
                float u = PxMath.Clamp((t - Condense) / (LandAt - Condense));
                float ease = PxMath.OutQuad(u);
                float y = -18f + (TY + 18f) * ease;
                p.Line(TX, -18f, TX, y, _c[2], 0.55f);
                p.Disc(TX, y, 3.4f, _c[3], 0.40f);
                p.Dot(TX, y, _c[6], 0.85f);
            }

            // 3) 落海重压：落点一圈沉水压向内收拢，溅起少量深水
            if (t >= LandAt)
            {
                PxStick.Impact(p, TX, TY, t, LandAt, 13f, 0.55f,
                    PxColor.White, _c[4], _c[2], _seed + 41, 8, 0.18f);
                float fade = 1f - PxMath.Smooth(Settle, Duration, t);
                p.Dot(TX, TY, _c[0], 0.50f * fade);
            }
        }
    }
}
