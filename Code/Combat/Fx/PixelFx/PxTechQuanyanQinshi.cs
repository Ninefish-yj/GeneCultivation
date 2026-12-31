using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 泉眼·沁石（px-tech-quanyan_qinshi）：纯特效形状层。
    /// 四拍/母题：聚气→珠弹→洇痕→余韵。石缝里沁出一线细泉，凝成一枚水珠弹向目标，落在衣角只洇开一小片凉痕。
    /// 136×96、原点 (66,56)、1.40s、30fps、落点锚点；单位姿态由 ActorPosture 驱动，本层不画自绘剪影。
    /// </summary>
    public sealed class PxTechQuanyanQinshi : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 96;
        public const int FrameOx = 66;
        public const int FrameOy = 56;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-quanyan_qinshi", "泉眼·沁石·Spring Eye: Stone Seep",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float Condense = 0.20f;
        private const float LandAt = 0.62f;
        private const float Settle = 1.05f;
        private const float HX = -10f, HY = -10f;
        private const float LX = 40f, LY = -6f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechQuanyanQinshi() : this(null, 201) { }

        public PxTechQuanyanQinshi(uint[] palette = null, int seed = 201)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 29 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            // 落点贴地凉痕：一小片湿水印 + 缓开的细波纹
            if (_t < LandAt) return;
            float u = PxMath.Smooth(0f, Settle, _t - LandAt);
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            p.Disc(LX, 0.6f, 4f + 5f * u, _c[2], 0.12f * fade);
            PxWaterLib.Ring(p, LX, 0f, 5f + 9f * u, 0.26f, 0.70f * fade, _c, new PxWaterLib.RingOpts
            {
                N = 1, Gap = 3f, Hot = true, Seed = _seed + 7
            });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 凝泉：指端一缕细水先聚成珠子，鼓胀透亮
            if (t < Condense)
            {
                float k = PxMath.Smooth(0f, Condense, t);
                p.Dot(HX, HY, _c[5], 0.90f);
                p.Glow(HX, HY, 5f + 4f * k, _c[4], 0.30f * k);
                p.Circle(HX, HY, 1.1f + 1.5f * k, _c[6], 0.9f * k);
                p.Dot(HX - 0.3f, HY - 0.3f, PxColor.White, k);
            }

            // 2) 珠弹：水珠脱手成一线细水针，沿 +x 方向贯穿到落点
            if (t >= Condense && t < LandAt + 0.05f)
            {
                float u = PxMath.Clamp((t - Condense) / (LandAt - Condense));
                float ease = PxMath.OutQuad(u);
                float x = HX + (LX - HX) * ease;
                float y = HY + (LY - HY) * ease;
                PxStick.SpeedLines(p, x - 6f, y + 1f, 1f, 0f, 16f, 5f, 5,
                    _seed + 31, _c[4], 0.50f * (1f - u));
                p.Line(x - 12f, y, x, y, _c[3], 0.80f);
                p.Line(x - 7f, y - 1f, x, y, _c[5], 0.88f);
                PxWaterLib.Bead(p, x, y, 160f, 0f, 3, _c, 1f);
            }

            // 3) 命中定格：细泉轻溅 + 几点悬而未落的水珠
            PxStick.Impact(p, LX, LY, t, LandAt, 11f, 0.55f,
                PxColor.White, _c[4], _c[3], _seed + 41, 7, 0.18f);
            PxStick.Sparks(p, LX, LY, t, LandAt + 0.03f, 0.50f, 12,
                0.3f, 2.9f, 24f, 95f, 120f, _seed + 51, _drop, 0.50f, 1.2f, 1f);

            // 4) 余韵：落点留一点凉光
            if (t > Settle - 0.1f)
            {
                float k = 1f - PxMath.Smooth(Settle, Duration, t);
                p.Dot(LX, LY, _c[6], 0.6f * k);
                p.Dot(LX, LY, PxColor.White, 0.5f * k);
            }
        }
    }
}
