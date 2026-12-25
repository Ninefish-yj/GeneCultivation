using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 归墟·Tide Returns（px-tech-guichao）：纯特效形状层。
    /// 四水向心收拢裹住其中的人：四周水纹一圈圈朝中心靠拢，中间空地越缩越小，最后收成一汪深潭。
    /// 176×120、原点 (88,88)、2.4s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechGuichao : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 120;
        public const int FrameOx = 88;
        public const int FrameOy = 88;
        public const float Duration = 2.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-guichao", "归墟·Tide Returns",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float ConvergeEnd = 1.60f;
        private const float FadeStart = 1.95f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechGuichao() : this(null, 89) { }

        public PxTechGuichao(uint[] palette = null, int seed = 89)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0A1020"), PxColor.Hex("#142446"), PxColor.Hex("#20406E"),
                PxColor.Hex("#2F5F9C"), PxColor.Hex("#4A84BE"), PxColor.Hex("#7AB3DC"),
                PxColor.Hex("#BEE2F6"), PxColor.White
            }, 8);
            _seed = seed * 29 + 13;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float converge = PxMath.Smooth(0.15f, ConvergeEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 收拢中的水床：外沿一圈圈往中心退
            float bedR = 26f - 12f * converge;
            p.Disc(0f, 1.4f, bedR, _c[1], 0.30f * fade);
            p.Ellipse(0f, 0.8f, bedR, bedR * 0.24f, _c[2], 0.16f * fade);
            // 向心缩拢的波纹
            for (int j = 0; j < 2; j++)
            {
                float rr = 24f - 14f * converge + j * 3f;
                if (rr < 3f) continue;
                PxWaterLib.Ring(p, 0f, 0f, rr, 0.24f, 0.45f * fade, _c,
                    new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + j });
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float converge = PxMath.Smooth(0.20f, ConvergeEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[5], 0.45f);
                return;
            }

            // 向心汇流：径向水脉一圈圈卷向渊心
            if (t < ConvergeEnd + 0.15f)
            {
                float u = PxMath.Seg(t, 0.20f, ConvergeEnd);
                for (int i = 0; i < 16; i++)
                {
                    float a = i * PxMath.TAU / 16f + 0.18f * t;
                    float rrOuter = 14f + 16f * PxStick.H(_seed, i, 71);
                    float rrInner = 5f + 4f * (1f - u);
                    float len = (rrOuter - rrInner) * (0.55f + 0.45f * u);
                    float x0 = (float)Math.Cos(a) * rrOuter;
                    float y0 = (float)Math.Sin(a) * rrOuter * 0.26f;
                    float x1 = (float)Math.Cos(a) * (rrOuter - len);
                    float y1 = (float)Math.Sin(a) * (rrOuter - len) * 0.26f;
                    float ph = PxMath.Noise(t * 3.2f + i * 1.1f, _seed + 72);
                    p.Line(x0, y0, x1, y1, ph > 0.2f ? _c[5] : _c[3], 0.55f * u * fade);
                }
            }

            // 被卷向中心的水泡：外围几颗一步步挨近渊心
            for (int i = 0; i < 8; i++)
            {
                float age = t - (0.30f + i * 0.09f);
                if (age < 0f || age > 1.10f) continue;
                float k = 1f - age / 1.10f;
                float a = i * PxMath.TAU / 8f + 0.4f;
                float rr = 20f * (1f - age) + 4f;
                p.Circle((float)Math.Cos(a) * rr, (float)Math.Sin(a) * rr * 0.26f,
                    1.1f, _c[5], 0.50f * k * fade);
            }

            // 渊心：收拢成的深潭，越到后越沉
            p.Disc(0f, 0f, 6f + 2f * converge, _c[0], 0.80f * fade);
            p.Circle(0f, 0f, 5f, _c[1], 0.55f * fade);

            // 余韵：潭心一点未散的回水光
            if (t > ConvergeEnd)
            {
                p.Glow(0f, 0f, 7f, _c[4], 0.18f * fade);
                p.Dot(0f, 0f, _c[6], 0.45f * fade);
            }
        }
    }
}
