using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 翻潮·Tide Turn（px-tech-fanchao）：纯特效形状层。
    /// 脚下潮水猛地翻了个向，一道卷浪托着人跃开，原处只留下一片还没合拢的白沫；单位姿态由 ActorPosture 驱动。
    /// 132×104、原点 (66,72)、1.40s、30fps、施法者自身锚点。
    /// </summary>
    public sealed class PxTechFanchao : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 104;
        public const int FrameOx = 66;
        public const int FrameOy = 72;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fanchao", "翻潮·Tide Turn",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#041019"), PxColor.Hex("#082436"), PxColor.Hex("#0E3C58"), PxColor.Hex("#18587E"),
            PxColor.Hex("#297FA8"), PxColor.Hex("#4FAACD"), PxColor.Hex("#9ED9EC"), PxColor.White
        };

        private const float CurlEnd = 0.35f;
        private const float ThrowAt = 0.62f;
        private const float FadeStart = 1.00f;
        private const float CX = 0f, CY = -16f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechFanchao() : this(null, 79) { }

        public PxTechFanchao(uint[] palette = null, int seed = 79)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 脚下一圈湿影，翻潮后往原地收
            p.Ellipse(CX, 1.2f, 12f, 2.8f, _c[1], 0.30f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float build = PxMath.Smooth(0.08f, CurlEnd, t);
            float throwU = PxMath.Seg(t, CurlEnd, ThrowAt);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 1) 卷浪：一道水弧从脚下两侧兜上来，贴着身侧翻卷
            float r = 10f + 4f * build;
            float spread = 0.15f * throwU;
            float a0 = (float)Math.PI * (1.15f - spread);
            float a1 = (float)Math.PI * (1.85f + spread);
            float arcK = build * (1f - 0.35f * throwU);
            PxStick.Arc(p, CX, CY, r, a0, a1, _c[3], 0.55f * arcK * fade, 0.85f, 2.2f);
            PxStick.Arc(p, CX, CY, r - 1.4f, a0 + 0.10f, a1 - 0.10f, _c[6], 0.75f * arcK * fade, 0.85f, 1.2f);

            // 弧心一汪翻起的深水
            p.Disc(CX, CY, 6f * build, _c[2], 0.30f * arcK * fade);
            p.Dot(CX, CY - 1f, _c[5], 0.50f * arcK * fade);

            // 2) 抛出：浪势掀身而起，几颗水珠被卷着甩向两侧
            for (int i = 0; i < 5; i++)
            {
                float age = t - (0.28f + i * 0.07f);
                if (age < 0f || age > 0.7f) continue;
                float k = 1f - age / 0.7f;
                float side = i % 2 == 0 ? -1f : 1f;
                float bx = CX + side * (8f + 7f * age) + PxStick.HS(_seed, i, 31) * 1.5f;
                float by = CY - 2f - 9f * age + PxStick.HS(_seed, i, 32) * 1.5f;
                p.Dot(bx, by, _c[6], 0.55f * k * fade);
            }

            // 3) 余韵：原地留下一片没合拢的白沫，慢慢化开
            if (t > ThrowAt - 0.05f)
            {
                float k = 1f - PxMath.Smooth(ThrowAt + 0.15f, FadeStart, t);
                PxWaterLib.Lace(p, CX, 0.4f, 8f, 2.6f, 0.70f * k * fade, _c, t, _seed + 41);
                for (int i = 0; i < 3; i++)
                {
                    float bx = CX + PxStick.HS(_seed, i, 51) * 8f;
                    float by = 0.4f + PxStick.HS(_seed, i, 52) * 1.2f;
                    p.Circle(bx, by, 1.0f, _c[6], 0.50f * k * fade);
                }
            }
        }
    }
}
