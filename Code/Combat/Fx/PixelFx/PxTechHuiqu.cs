using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 汇渠·Gather Channel（px-tech-huiqu）：纯特效形状层。
    /// 几缕细流从四方汇成一道窄渠，贴着地皮顺着指尖所指直直冲去；几道细流在指前并成一股，撞上处水花四溅。
    /// 136×96、原点 (112,30)、1.2s、30fps、目标锚点。
    /// </summary>
    public sealed class PxTechHuiqu : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 96;
        public const int FrameOx = 112;
        public const int FrameOy = 30;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-huiqu", "汇渠·Gather Channel",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float GatherEnd = 0.20f;
        private const float ChannelEnd = 0.55f;
        private const float Settle = 0.90f;
        private const float HX = -6f, HY = -6f;
        private const float LX = -54f, LY = -4f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechHuiqu() : this(null, 83) { }

        public PxTechHuiqu(uint[] palette = null, int seed = 83)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#05131E"), PxColor.Hex("#0A2638"), PxColor.Hex("#123F5A"), PxColor.Hex("#1F5C82"),
                PxColor.Hex("#3683AC"), PxColor.Hex("#63ADD0"), PxColor.Hex("#A9DCEF"), PxColor.White
            }, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 23 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            if (_t < ChannelEnd) return;
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            // 冲过之后贴地的一道窄湿痕
            p.Line(HX, HY + 2.2f, LX, LY + 2.2f, _c[1], 0.26f * fade);
            p.Line(HX, HY + 2.8f, LX, LY + 2.8f, _c[2], 0.16f * fade);
            PxWaterLib.Ring(p, LX, LY + 1f, 5f, 0.26f, 0.42f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + 5 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 汇流：几道细流从外围绕向指前抿成一股
            if (t < GatherEnd)
            {
                float k = PxMath.Smooth(0f, GatherEnd, t);
                for (int i = 0; i < 4; i++)
                {
                    float a = (float)Math.PI * (0.15f + 0.22f * i);
                    float ox = (float)Math.Cos(a) * 12f, oy = (float)Math.Sin(a) * 8f;
                    p.Line(HX + ox, HY + oy, HX, HY, i % 2 == 0 ? _c[4] : _c[3], 0.60f * k);
                }
                p.Glow(HX, HY, 5f, _c[4], 0.28f * k);
                p.Dot(HX, HY, _c[6], 0.85f * k);
            }

            // 2) 成渠：一股窄水笔直冲到落点，四层叠色
            if (t >= GatherEnd && t < ChannelEnd + 0.05f)
            {
                float u = PxMath.Clamp((t - GatherEnd) / (ChannelEnd - GatherEnd));
                float ease = PxMath.OutQuad(u);
                float x = HX + (LX - HX) * ease;
                p.GlowLine(HX, HY, x, HY, 3f, _c[3], 0.30f * ease);
                p.Line(HX, HY + 1.4f, x, HY + 1.4f, _c[2], 0.70f * ease);
                p.Line(HX, HY + 0.8f, x, HY + 0.8f, _c[3], 0.80f * ease);
                p.Line(HX, HY, x, HY, _c[4], 0.88f * ease);
                p.Line(HX, HY - 0.5f, x, HY - 0.5f, _c[7], 0.90f * ease);
                PxWaterLib.Bead(p, x, HY, LX - HX, 0f, 3, _c, 1f);
            }

            // 3) 命中定格：撞上处白闪 + 水花四溅
            PxStick.Impact(p, LX, LY, t, ChannelEnd, 11f, 0.55f,
                PxColor.White, _c[4], _c[3], _seed + 31, 8, 0.20f);
            PxStick.Sparks(p, LX, LY, t, ChannelEnd + 0.03f, 0.50f, 12,
                -2.9f, -0.3f, 20f, 75f, 130f, _seed + 41, _drop, 0.55f, 1.3f, -1f);

            // 4) 余韵：落点几点残水，收尾渐隐
            if (t > Settle - 0.12f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(Settle, Duration, t));
                for (int i = 0; i < 3; i++)
                {
                    float bx = LX + PxStick.HS(_seed, i, 61) * 7f;
                    float by = LY - 2f - 4f * PxStick.H(_seed, i, 62);
                    p.Dot(bx, by, _c[6], 0.55f * k);
                }
                p.Dot(LX, LY, PxColor.White, 0.55f * k);
            }
        }
    }
}
