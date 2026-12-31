using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 细涧·穿缝（px-tech-xijian_chuanfeng）：纯特效形状层。
    /// 四拍/母题：分股→连渗→入缝→余沁。细涧分成几股沿甲缝连渗进去，一股接一股，缝口亮起细蓝水线；单位姿态由 ActorPosture 驱动。
    /// 132×96、原点 (66,58)、1.50s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechXijianChuanfeng : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 96;
        public const int FrameOx = 66;
        public const int FrameOy = 58;
        public const float Duration = 1.50f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xijian_chuanfeng", "细涧·穿缝·Thin Runnel: Seam Seep",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float FadeStart = 1.15f;
        private const float TX = 0f, TY = -10f;
        private const int Streams = 5;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechXijianChuanfeng() : this(null, 207) { }

        public PxTechXijianChuanfeng(uint[] palette = null, int seed = 207)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(TX, 2f, 8f, 2.4f, _c[1], 0.20f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(TX, TY, _c[5], 0.45f);
                return;
            }

            // 1) 分股：几股细水线依次从身侧下方渗出，逐股没入甲缝
            for (int i = 0; i < Streams; i++)
            {
                float delay = 0.08f + i * 0.12f;
                float age = t - delay;
                if (age < 0f) continue;
                float u = PxMath.Seg(age, 0f, 0.55f);
                float side = i % 2 == 0 ? -1f : 1f;
                float y = TY - 6f + i * 3f;
                float x0 = TX + side * 12f;
                float x1 = TX + side * (3f + 2f * PxStick.H(_seed, i, 73));
                p.Line(x0, y, x0 + (x1 - x0) * u, y, _c[3], 0.55f * fade);
                // 缝口被渗亮的一小段水线
                if (u > 0.6f) p.Line(x1 - side * 1.5f, y, x1, y, _c[6], 0.70f * (1f - u) * fade);
            }

            // 2) 入缝后缝边泛起的细蓝反光点
            for (int i = 0; i < 3; i++)
            {
                float delay = 0.30f + i * 0.18f;
                float age = t - delay;
                if (age < 0f) continue;
                float k = 1f - PxMath.Smooth(0.30f, 0.55f, age);
                p.Dot(TX + PxStick.HS(_seed, i, 75) * 8f, TY - 4f + i * 4f, _c[5], 0.45f * k * fade);
            }

            p.Glow(TX, TY, 5f, _c[4], 0.18f * fade);
        }
    }
}
