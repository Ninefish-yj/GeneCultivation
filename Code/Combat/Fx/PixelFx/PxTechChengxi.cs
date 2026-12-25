using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 澄溪·Clear Brook（px-tech-chengxi）：纯特效形状层。
    /// 一圈澄澈的溪流绕身而过，把身上的浊气与伤口一同带走；清水自脚边绕起，流过伤处时泛出细碎银光。
    /// 124×96、原点 (56,76)、2.0s、30fps、自身锚点。
    /// </summary>
    public sealed class PxTechChengxi : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.00f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-chengxi", "澄溪·Clear Brook",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float RingEnd = 0.30f;
        private const float FlowEnd = 1.50f;
        private const float FadeStart = 1.50f;
        private const float CX = 0f, CY = -18f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechChengxi() : this(null, 101) { }

        public PxTechChengxi(uint[] palette = null, int seed = 101)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#05131E"), PxColor.Hex("#0A2638"), PxColor.Hex("#123F5A"), PxColor.Hex("#1F5C82"),
                PxColor.Hex("#3683AC"), PxColor.Hex("#63ADD0"), PxColor.Hex("#A9DCEF"), PxColor.White
            }, 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(CX, 1.2f, 11f, 2.8f, _c[1], 0.26f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float ring = PxMath.Smooth(0f, RingEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (ring <= 0.02f) return;

            // 第二拍一次小漾
            float beat = PxStick.Pulse(t, 1.10f, 0.12f, 0.18f, 0.30f);
            float rx = 12f + 1.4f * beat;
            float ry = 19f + 1.2f * beat;

            // 两道溪流贴体螺旋绕身：一前一后，沿椭圈流转
            for (int s = 0; s < 2; s++)
            {
                float off = s * (float)Math.PI;
                for (int i = 0; i < 14; i++)
                {
                    float u = i / 14f;
                    float a = u * (float)Math.PI * 2f + t * 1.6f + off;
                    float bx = CX + (float)Math.Cos(a) * rx;
                    float by = CY + (float)Math.Sin(a) * ry;
                    float ph = 0.55f + 0.45f * (float)Math.Sin(t * 3f + i * 1.2f + s);
                    p.Dot(bx, by, _c[4], 0.55f * ring * fade);
                    if (ph > 0.62f) p.Dot(bx - 0.3f, by - 0.3f, _c[6], 0.55f * ring * fade);
                }
            }

            // 脚边一圈起手溪线
            PxStick.Ring(p, CX, CY, rx, ry, 1.4f, _c[3], 0.30f * ring * fade, 0.16f, t * 0.5f, 0);

            // 洗过伤处的细碎银光：几点亮珠缓缓上浮
            for (int i = 0; i < 7; i++)
            {
                float age = t - (0.30f + i * 0.14f);
                if (age < 0f || age > 1.1f) continue;
                float k = 1f - age / 1.1f;
                float bx = CX + PxStick.HS(_seed, i, 91) * 9f;
                float by = CY + 6f - 12f * age + PxStick.HS(_seed, i, 92) * 2f;
                p.Circle(bx, by, 1.0f, _c[6], 0.50f * k * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.55f * k * fade);
            }

            // 身心一点澄澈水光
            p.Glow(CX, CY, 6f, _c[4], 0.16f * ring * fade);
            p.Dot(CX, CY, _c[6], 0.5f * ring * fade);

            // 收尾：溪心留一点冷光
            if (fade <= 0.05f) p.Dot(CX, CY, _c[5], 0.5f);
        }
    }
}
