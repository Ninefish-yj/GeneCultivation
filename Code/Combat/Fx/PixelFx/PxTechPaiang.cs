using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 拍岸·Shore Break（px-tech-paiang）：纯特效形状层。
    /// 潮水在身侧陡然炸开，像浪头拍在礁石上，白沫四散溅开；近身的人被冲得倒退半步；单位姿态由 ActorPosture 驱动。
    /// 140×104、原点 (70,66)、1.20s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechPaiang : IPxEffect
    {
        public const int FrameW = 140;
        public const int FrameH = 104;
        public const int FrameOx = 70;
        public const int FrameOy = 66;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-paiang", "拍岸·Shore Break",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#041019"), PxColor.Hex("#082436"), PxColor.Hex("#0E3C58"), PxColor.Hex("#18587E"),
            PxColor.Hex("#297FA8"), PxColor.Hex("#4FAACD"), PxColor.Hex("#9ED9EC"), PxColor.White
        };

        private const float BlastAt = 0.18f;
        private const float FoamEnd = 0.80f;
        private const float FadeStart = 0.90f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechPaiang() : this(null, 71) { }

        public PxTechPaiang(uint[] palette = null, int seed = 71)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 29 + 13;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 炸点一片湿斑，浪拍过后慢慢摊开
            p.Disc(0f, 1.2f, 12f, _c[1], 0.30f * fade);
            p.Ellipse(0f, 0.6f, 15f, 3.6f, _c[2], 0.16f * fade);

            if (_t > BlastAt - 0.05f)
            {
                PxWaterLib.Ring(p, 0f, 0f, 7f + 11f * PxMath.Smooth(BlastAt, FoamEnd, _t),
                    0.24f, 0.55f * fade, _c, new PxWaterLib.RingOpts { N = 2, Gap = 3f, Hot = true, Seed = _seed + 3 });
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);

            PxStick.Shake(t, BlastAt, 0.14f, 2.0f, _seed + 21, out float shx, out float shy);

            // 1) 贴身炸开：白闪锯齿冲击帧，浪拍礁石的一震
            PxStick.Impact(p, shx, -1f + shy, t, BlastAt, 18f, 0.60f,
                PxColor.White, _c[4], _c[3], _seed + 31, 9, 0.20f);

            // 2) 四散水花：上扇形为主，两侧补几缕横溅
            PxStick.Sparks(p, 0f, -1f, t, BlastAt + 0.03f, 0.55f, 20,
                -3.05f, -0.15f, 28f, 98f, 140f, _seed + 41, _drop, 0.55f, 1.3f, -1f);
            PxStick.Sparks(p, 0f, -1f, t, BlastAt + 0.05f, 0.45f, 8,
                0.10f, (float)Math.PI - 0.10f, 22f, 70f, 120f, _seed + 51, _drop, 0.45f, 1.3f, -1f);

            // 3) 拍碎的白沫：炸点四周一团团翻涌泡沫
            if (t > BlastAt - 0.03f && t < FoamEnd)
            {
                float k = 1f - PxMath.Smooth(BlastAt + 0.18f, FoamEnd, t);
                for (int i = 0; i < 7; i++)
                {
                    float ang = i * (float)Math.PI * 2f / 7f + 0.3f;
                    float rr = 4f + 10f * PxStick.H(_seed, i, 61) * k;
                    float bx = (float)Math.Cos(ang) * rr;
                    float by = (float)Math.Sin(ang) * rr * 0.5f;
                    PxWaterLib.Billow(p, bx, by, 1.8f + 2.2f * PxStick.H(_seed, i, 62), _c, 0.80f * k);
                }
            }

            // 4) 余韵：炸点留一圈未散的白沫与一点水光
            if (t > FoamEnd - 0.1f)
            {
                float k = Math.Max(0.30f, 1f - PxMath.Smooth(FadeStart, Duration, t));
                PxWaterLib.Lace(p, 0f, 0.4f, 6f, 2.2f, 0.60f * k, _c, t, _seed + 71);
                p.Dot(0f, 0f, PxColor.White, 0.60f * k);
            }
        }
    }
}
