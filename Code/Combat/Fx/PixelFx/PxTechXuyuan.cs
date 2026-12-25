using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 归墟·Void Abyss（px-tech-xuyuan）：纯特效形状层。
    /// 渊心抽走力气，水线四散：地面浮起一圈发白的深渊，边缘水线向四面八方溃散，渊心湿冷沉沉。
    /// 150×104、原点 (75,76)、2.0s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechXuyuan : IPxEffect
    {
        public const int FrameW = 150;
        public const int FrameH = 104;
        public const int FrameOx = 75;
        public const int FrameOy = 76;
        public const float Duration = 2.00f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xuyuan", "归墟·Void Abyss",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float OpenEnd = 1.30f;
        private const float FadeStart = 1.55f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechXuyuan() : this(null, 97) { }

        public PxTechXuyuan(uint[] palette = null, int seed = 97)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0A1020"), PxColor.Hex("#142446"), PxColor.Hex("#20406E"),
                PxColor.Hex("#2F5F9C"), PxColor.Hex("#4A84BE"), PxColor.Hex("#7AB3DC"),
                PxColor.Hex("#BEE2F6"), PxColor.White
            }, 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float open = PxMath.Smooth(0.25f, OpenEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 渊底一片浸暗的湿斑
            p.Disc(0f, 1.2f, 8f + 8f * open, _c[0], 0.34f * fade);
            PxWaterLib.Ring(p, 0f, 0f, 6f + 10f * open, 0.24f, 0.40f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 3 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float open = PxMath.Smooth(0.25f, OpenEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[5], 0.45f);
                return;
            }

            // 渊口：中心一团深不见底的暗渊，外圈一道发白的边
            p.Disc(0f, 0f, 6f + 3f * open, _c[0], 0.85f * fade);
            p.Circle(0f, 0f, 5.5f + 1.5f * open, _c[1], 0.60f * fade);
            PxStick.Ring(p, 0f, 0f, 8f + 4f * open, (8f + 4f * open) * 0.30f, 1.6f,
                _c[6], 0.55f * open * fade, 0.10f, t * 0.4f, 0);

            // 边缘水线向四面八方溃散：短亮线从渊边往外飘
            for (int i = 0; i < 12; i++)
            {
                float age = t - (0.30f + i * 0.07f);
                if (age < 0f || age > 1.0f) continue;
                float k = 1f - age / 1.0f;
                float a = i * PxMath.TAU / 12f + 0.25f;
                float rr0 = 8f + 3f * open;
                float rr1 = rr0 + 9f * age;
                float x0 = (float)Math.Cos(a) * rr0;
                float y0 = (float)Math.Sin(a) * rr0 * 0.30f;
                float x1 = (float)Math.Cos(a) * rr1;
                float y1 = (float)Math.Sin(a) * rr1 * 0.30f;
                p.Line(x0, y0, x1, y1, _c[4], 0.45f * k * fade);
                p.Dot(x1, y1, _c[6], 0.40f * k * fade);
            }

            // 溃散的散泡：边缘几颗越漂越远
            for (int i = 0; i < 6; i++)
            {
                float age = t - (0.40f + i * 0.11f);
                if (age < 0f || age > 1.0f) continue;
                float k = 1f - age / 1.0f;
                float a = i * PxMath.TAU / 6f + 0.6f;
                float rr = 10f + 12f * age;
                p.Circle((float)Math.Cos(a) * rr, (float)Math.Sin(a) * rr * 0.28f,
                    1.0f, _c[5], 0.40f * k * fade);
            }

            // 余韵：渊心留一点压着的暗蓝光
            if (t > FadeStart)
            {
                p.Dot(0f, 0f, _c[3], 0.50f * fade);
            }
        }
    }
}
