using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蚀软·Softening Touch（px-tech-shiruan）：纯特效形状层。
    /// 指尖一指点在肩臂上，触点泛起一圈灰蓝水印，湿意顺筋络渗进去，几缕松脱的水珠子往下垂落；单位姿态由 ActorPosture 驱动。
    /// 132×96、原点 (66,58)、1.2s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechShiruan : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 96;
        public const int FrameOx = 66;
        public const int FrameOy = 58;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-shiruan", "蚀软·Softening Touch",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#080E1B"), PxColor.Hex("#0F1D36"), PxColor.Hex("#182F55"), PxColor.Hex("#264878"),
            PxColor.Hex("#3A679E"), PxColor.Hex("#5E8DC4"), PxColor.Hex("#A6C8E8"), PxColor.White
        };

        private const float ReachEnd = 0.15f;
        private const float StampEnd = 0.55f;
        private const float Settle = 0.85f;
        private const float SX = -10f, SY = -2f;
        private const float JX = 0f, JY = -10f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechShiruan() : this(null, 47) { }

        public PxTechShiruan(uint[] palette = null, int seed = 47)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 23 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(StampEnd, Duration, _t);
            if (fade <= 0.02f) return;
            // 触点留下的水印：一团半透暗蓝湿痕
            p.Disc(JX, JY + 1f, 6f, _c[1], 0.24f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 点触：指尖一线从身侧递到触点
            if (t < ReachEnd)
            {
                float k = PxMath.Smooth(0f, ReachEnd, t);
                float ex = SX + (JX - SX) * k;
                float ey = SY + (JY - SY) * k;
                p.Line(SX, SY, ex, ey, _c[3], 0.70f);
                p.Dot(ex, ey, _c[5], 0.9f * k);
                p.Glow(ex, ey, 4f, _c[4], 0.25f * k);
            }

            // 2) 定格：水印在触点一圈圈洇开，湿意往里渗
            if (t >= ReachEnd)
            {
                float u = PxMath.Smooth(ReachEnd, StampEnd, t);
                float fade = 1f - PxMath.Smooth(StampEnd, Duration, t);
                float r = 4f + 9f * u;
                PxWaterLib.Ring(p, JX, JY, r, 0.55f, 0.75f * fade, _c,
                    new PxWaterLib.RingOpts { N = 2, Gap = 3f, Hot = true, Seed = _seed + 3 });
                p.Disc(JX, JY, 5f + 2f * u, _c[2], 0.28f * fade);
                p.Dot(JX, JY, _c[6], 0.8f * fade);

                // 3) 松脱垂滴：几粒水珠被重力带着往下坠，越坠越淡
                PxStick.Sparks(p, JX, JY + 2f, t, ReachEnd + 0.05f, 0.55f, 8,
                    1.55f, 1.55f, 12f, 40f, 120f, _seed + 13, _drop, 0.9f, 1.4f, -1f);

                // 触点湿光残留
                if (t < 0.85f)
                {
                    float k = 1f - PxMath.Smooth(StampEnd, 0.85f, t);
                    p.Dot(JX, JY, PxColor.White, 0.55f * k * fade);
                }
            }

            // 余韵：末段触点留一点未干的湿光，保底到末帧非空
            if (t > Settle - 0.12f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(Settle, Duration, t));
                p.Dot(JX, JY, _c[6], k);
                p.Dot(JX - 0.3f, JY - 0.3f, PxColor.White, 0.5f * k);
            }
        }
    }
}
