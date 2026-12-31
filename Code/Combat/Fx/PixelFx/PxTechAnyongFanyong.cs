using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暗涌·翻涌（px-tech-anyong_fanyong）：纯特效形状层。
    /// 四拍/母题：搅动·上翻·波涌·余涡。整片地面下的暗流被一起搅动，水从缝里一阵阵往上翻，暗蓝水团贴地此起彼伏。
    /// 160×110、原点 (80,84)、2.00s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechAnyongFanyong : IPxEffect
    {
        public const int FrameW = 160;
        public const int FrameH = 110;
        public const int FrameOx = 80;
        public const int FrameOy = 84;
        public const float Duration = 2.00f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-anyong_fanyong", "暗涌·翻涌·Undercurrent: Surge",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float StirEnd = 0.50f;
        private const float FadeStart = 1.60f;
        private const int Blobs = 8;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechAnyongFanyong() : this(null, 216) { }

        public PxTechAnyongFanyong(uint[] palette = null, int seed = 216)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 19 + 7;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float rise = PxMath.Smooth(0.10f, StirEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 整片暗蓝潮床：贴地铺开，随翻涌微微起伏
            p.Disc(0f, 1.4f, 18f * rise, _c[1], 0.28f * fade);
            p.Ellipse(0f, 0.8f, 18f * rise, 4.4f, _c[2], 0.14f * fade);
        }

        public void Draw(PxPainter p)
        {
            float rise = PxMath.Smooth(0.10f, StirEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[6], 0.5f);
                return;
            }

            // 一阵阵上翻的水团：错相位此起彼伏
            for (int i = 0; i < Blobs; i++)
            {
                float bx = PxStick.HS(_seed, i, 71) * 16f * rise;
                float by = PxStick.HS(_seed, i, 72) * 4f;
                float ph = PxMath.Noise(_t * 2.6f + i * 1.3f, _seed + 73);
                if (ph < 0.30f) continue;
                float k = rise * ph;
                p.Disc(bx, by, 3.2f * k, _c[2], 0.30f * k * fade);
                p.Circle(bx, by - 0.6f, 1.6f * k, _c[5], 0.35f * k * fade);
            }

            // 两圈搅动的暗涡
            PxWaterLib.Ring(p, 0f, 0f, 8f, 0.26f, 0.30f * rise * fade, _c,
                new PxWaterLib.RingOpts { N = 2, Gap = 3.4f, Seed = _seed + 4 });
        }
    }
}
