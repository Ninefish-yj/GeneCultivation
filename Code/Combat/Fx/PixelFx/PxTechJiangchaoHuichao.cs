using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 江潮·回潮（px-tech-jiangchao_huichao）：纯特效形状层。
    /// 四拍/母题：借潮·退跃·留沫·余涡。借潮头退势一跃，人随潮线退开，原地只剩一圈打转的泡沫；潮线拖尾向身后收。
    /// 132×104、原点 (66,72)、1.40s、30fps、自身锚点；单位姿态由 ActorPosture 驱动。
    /// </summary>
    public sealed class PxTechJiangchaoHuichao : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 104;
        public const int FrameOx = 66;
        public const int FrameOy = 72;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-jiangchao_huichao", "江潮·回潮·River Tide: Ebb Return",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float EbbEnd = 0.40f;
        private const float FadeStart = 1.00f;
        private const float CX = 0f, CY = -14f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechJiangchaoHuichao() : this(null, 219) { }

        public PxTechJiangchaoHuichao(uint[] palette = null, int seed = 219)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 原地一圈打转的泡沫水纹
            p.Ellipse(CX, 1.2f, 11f, 2.8f, _c[1], 0.28f * fade);
            PxWaterLib.Ring(p, CX, 0.6f, 7f, 0.24f, 0.45f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 4 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float ebb = PxMath.Seg(t, 0.08f, EbbEnd);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 1) 退跃：一道潮线托着身形向 -x 退开，浪弧从身后兜起
            float x = CX - 24f * ebb;
            PxStick.Arc(p, CX, CY, 9f + 2f * ebb, 0.2f, 1.4f, _c[3], 0.40f * (1f - ebb) * fade, 0.85f, 2.0f);
            p.Line(CX + 4f, CY, x, CY, _c[5], 0.70f * (1f - 0.4f * ebb) * fade);
            PxWaterLib.Bead(p, x, CY, -150f, 0f, 2, _c, 0.85f * fade);

            // 2) 原地打转的泡沫：几颗白沫随余涡旋开
            for (int i = 0; i < 4; i++)
            {
                float ang = i * PxMath.TAU / 4f + t * 2.0f;
                float bx = CX + (float)Math.Cos(ang) * 7f * ebb;
                float by = CY + 4f + (float)Math.Sin(ang) * 1.6f;
                p.Circle(bx, by, 1.0f, _c[6], 0.40f * fade);
            }

            p.Dot(CX, CY, _c[7], 0.50f * (1f - ebb) * fade);
        }
    }
}
