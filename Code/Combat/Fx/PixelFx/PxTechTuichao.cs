using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 退潮·Ebbing Tide（px-tech-tuichao）：纯特效形状层。
    /// 地面的水线齐齐朝一处退去，退水像拽住脚踝一样把脚步往外拖，被卷到的人步履踉跄；单位姿态由 ActorPosture 驱动。
    /// 152×104、原点 (76,66)、1.80s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechTuichao : IPxEffect
    {
        public const int FrameW = 152;
        public const int FrameH = 104;
        public const int FrameOx = 76;
        public const int FrameOy = 66;
        public const float Duration = 1.80f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-tuichao", "退潮·Ebbing Tide",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#041019"), PxColor.Hex("#082436"), PxColor.Hex("#0E3C58"), PxColor.Hex("#18587E"),
            PxColor.Hex("#297FA8"), PxColor.Hex("#4FAACD"), PxColor.Hex("#9ED9EC"), PxColor.White
        };

        private const float PoolEnd = 0.20f;
        private const float EbbEnd = 1.30f;
        private const float FadeStart = 1.40f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechTuichao() : this(null, 73) { }

        public PxTechTuichao(uint[] palette = null, int seed = 73)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 31 + 13;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float u = PxMath.Seg(_t, PoolEnd, EbbEnd);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 湿床随退水往回缩，左边拖出一道浅痕
            float bedR = 16f - 7f * u;
            p.Disc(0f, 1.2f, bedR, _c[1], 0.28f * fade);
            p.Ellipse(0f, 0.6f, bedR, bedR * 0.24f, _c[2], 0.14f * fade);
            p.Line(-bedR, 1.0f, -bedR - 12f * u, 1.0f, _c[1], 0.20f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[5], 0.45f);
                return;
            }

            float u = PxMath.Seg(t, PoolEnd, EbbEnd);
            float k = 1f - PxMath.Smooth(EbbEnd, FadeStart, t);

            // 1) 退水线：径向水脉被齐齐拽向左侧，一线线拉长拖走
            for (int i = 0; i < 12; i++)
            {
                float a = i * (float)Math.PI * 2f / 12f + 0.25f;
                float rr0 = 7f + 11f * PxStick.H(_seed, i, 41);
                float x0 = (float)Math.Cos(a) * rr0;
                float y0 = (float)Math.Sin(a) * rr0 * 0.26f;
                float x1 = x0 - 15f * u;
                float y1 = y0 * (1f - 0.5f * u);
                float ph = PxMath.Noise(t * 3.0f + i * 1.1f, _seed + 42);
                p.Line(x0, y0, x1, y1, ph > 0.15f ? _c[5] : _c[3], 0.50f * u * k * fade);
            }

            // 2) 被卷走的水珠：贴着水面向左拖曳，越远越淡
            for (int i = 0; i < 8; i++)
            {
                float age = t - (0.22f + i * 0.10f);
                if (age < 0f || age > 1.0f) continue;
                float bk = 1f - age / 1.0f;
                float a = i * (float)Math.PI * 2f / 8f + 0.5f;
                float bx = (float)Math.Cos(a) * (12f * (1f - u) + 3f) - 16f * u;
                float by = (float)Math.Sin(a) * 3f * (1f - 0.5f * u);
                p.Circle(bx, by, 1.1f, _c[5], 0.50f * bk * k * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.50f * bk * k * fade);
            }

            // 3) 中心蕾丝泡沫：水退去后越缩越薄，留在原地一片白沫
            PxWaterLib.Lace(p, 0f, 0.4f, 7f * (1f - 0.45f * u), 2.4f * (1f - 0.45f * u),
                0.65f * k * fade, _c, t, _seed + 51);

            // 4) 余韵：滩心留一点未退的水光
            if (t > FadeStart - 0.15f)
            {
                p.Dot(0f, 0f, _c[6], 0.50f * fade);
            }
        }
    }
}
