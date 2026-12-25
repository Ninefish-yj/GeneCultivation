using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 回澜·Turned Wave（px-tech-huilang）：纯特效形状层。
    /// 浪头拍出又回卷：一道水浪贴着身侧倒卷回来，沿路甩出一串弧形水珠，回卷收势时擦过贴身之人。
    /// 128×96、原点 (64,72)、1.2s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechHuilang : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 96;
        public const int FrameOx = 64;
        public const int FrameOy = 72;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-huilang", "回澜·Turned Wave",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float OutAt = 0.15f;
        private const float RollBack = 0.55f;
        private const float FadeStart = 0.80f;
        private const float CX = 0f, CY = -10f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechHuilang() : this(null, 71) { }

        public PxTechHuilang(uint[] palette = null, int seed = 71)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#061420"), PxColor.Hex("#0C2A3C"), PxColor.Hex("#14455C"),
                PxColor.Hex("#206380"), PxColor.Hex("#3387AA"), PxColor.Hex("#5DB0CF"),
                PxColor.Hex("#A8DDEC"), PxColor.White
            }, 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(CX, 1.2f, 13f, 2.8f, _c[1], 0.30f * fade);
            PxWaterLib.Ring(p, CX, 0.6f, 10f, 0.24f, 0.45f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 3 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 拍出 → 回卷：半径先张开再贴身收，弧面先展后合
            float outU = PxMath.Seg(t, OutAt, RollBack);
            float back = PxMath.Seg(t, RollBack, FadeStart);
            float r = 20f - 8f * back;
            float wrap = 0.55f + 0.45f * outU;

            // 两侧回卷浪弧
            PxStick.Arc(p, CX, CY, r, (float)Math.PI * (1.05f - 0.20f * wrap),
                (float)Math.PI * (1.95f + 0.20f * wrap), _c[5], 0.85f * fade, 0.8f, 2f);
            PxStick.Arc(p, CX, CY, r, (float)Math.PI * (0.05f - 0.20f * wrap),
                (float)Math.PI * (0.95f + 0.20f * wrap), _c[5], 0.85f * fade, 0.8f, 2f);
            // 弧缘白浪峰
            PxStick.Arc(p, CX, CY, r - 1.6f, (float)Math.PI * (1.12f - 0.16f * wrap),
                (float)Math.PI * (1.88f + 0.16f * wrap), _c[7], 0.62f * fade, 0.8f, 1f);
            PxStick.Arc(p, CX, CY, r - 1.6f, (float)Math.PI * (0.12f - 0.16f * wrap),
                (float)Math.PI * (0.88f + 0.16f * wrap), _c[7], 0.62f * fade, 0.8f, 1f);

            // 回卷途中甩出的弧形水珠
            for (int i = 0; i < 7; i++)
            {
                float age = t - (0.22f + i * 0.07f);
                if (age < 0f || age > 0.7f) continue;
                float k = 1f - age / 0.7f;
                float side = i % 2 == 0 ? -1f : 1f;
                float bx = CX + side * (15f - 7f * back) + PxStick.HS(_seed, i, 61) * 2f;
                float by = CY - 4f - 7f * age + PxStick.HS(_seed, i, 62) * 2f;
                p.Dot(bx, by, _c[6], 0.55f * k * fade);
            }

            // 回卷定帧：贴身一处小冲击水花
            PxStick.Impact(p, CX, CY, t, RollBack, 10f, 0.55f,
                PxColor.White, _c[4], _c[3], _seed + 41, 7, 0.16f);

            // 余韵：弧边留一点冷光
            if (fade <= 0.05f)
            {
                p.Dot(CX, CY, _c[5], 0.50f);
            }
        }
    }
}
