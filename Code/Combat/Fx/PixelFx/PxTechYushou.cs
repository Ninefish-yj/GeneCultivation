using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 倾潮·Rain Ceases（px-tech-yushou）：纯特效形状层。
    /// 雨声一歇湿壳裹身愈合：密雨倏然停住，最后一圈水纹在脚边缓缓散开，薄水壳贴着周身轻缓呼吸。
    /// 124×96、原点 (56,76)、2.0s、30fps、施法者自身锚点。
    /// </summary>
    public sealed class PxTechYushou : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.00f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yushou", "倾潮·Rain Ceases",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float ShellEnd = 1.30f;
        private const float FadeStart = 1.55f;
        private const float CX = 0f, CY = -18f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechYushou() : this(null, 67) { }

        public PxTechYushou(uint[] palette = null, int seed = 67)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#04101C"), PxColor.Hex("#0A2238"), PxColor.Hex("#123A5A"),
                PxColor.Hex("#1C5680"), PxColor.Hex("#2A76A8"), PxColor.Hex("#4C9ECB"),
                PxColor.Hex("#9AD3EC"), PxColor.White
            }, 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 脚边最后一圈缓散的水纹
            PxWaterLib.Ring(p, CX, 0.6f, 8f + 10f * PxMath.Smooth(0.20f, ShellEnd, _t),
                0.24f, 0.50f * fade, _c, new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 3 });
            p.Ellipse(CX, 1.2f, 12f, 2.6f, _c[1], 0.26f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float rise = PxMath.Smooth(0.10f, ShellEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (rise <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.40f);
                return;
            }

            // 呼吸起伏
            float breath = 0.4f + 0.6f * (float)Math.Sin(t * 2.0f);
            float rx = 12f + 1.0f * breath * rise;
            float ry = 19f + 0.9f * breath * rise;

            // 薄湿壳：内层半透深蓝 → 外侧冷蓝亮边
            PxStick.Ring(p, CX, CY, Math.Max(6f, rx - 1.6f), Math.Max(9f, ry - 1.4f), 1.6f,
                _c[2], 0.30f * rise * fade, 0.16f, t * 0.5f, 0);
            PxStick.Ring(p, CX, CY, rx, ry, 2.0f, _c[5], 0.75f * rise * fade, 0.10f, t * 0.8f, 0);

            // 愈合柔光：壳心一团回暖般的冷亮（纯冷色，不透暖）
            p.Glow(CX, CY, 9f + 3f * rise, _c[4], 0.26f * rise * fade);
            p.Dot(CX, CY - 1f, _c[7], 0.70f * rise * fade);

            // 上浮的细水珠：随湿壳一起往回收
            for (int i = 0; i < 5; i++)
            {
                float age = t - (0.30f + i * 0.14f);
                if (age < 0f || age > 0.9f) continue;
                float k = 1f - age / 0.9f;
                float bx = CX + PxStick.HS(_seed, i, 71) * 9f;
                float by = CY + 4f - 8f * age;
                p.Dot(bx, by, _c[6], 0.50f * k * rise * fade);
            }

            // 余韵：壳面留一层未散的湿光
            if (fade <= 0.05f)
            {
                p.Dot(CX, CY, _c[5], 0.50f);
            }
        }
    }
}
