using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 连珠·Bead Volley（px-tech-lianzhu）：纯特效形状层。
    /// 指端连弹，几颗水珠排成一线接连打出；前一颗溅开的水痕还未落，后一颗已跟着到了，沿途溅开一串渐渐变淡的水点。
    /// 136×96、原点 (110,30)、1.4s、30fps、目标锚点。
    /// </summary>
    public sealed class PxTechLianzhu : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 96;
        public const int FrameOx = 110;
        public const int FrameOy = 30;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-lianzhu", "连珠·Bead Volley",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float Launch0 = 0.18f;
        private const float Gap = 0.11f;
        private const float Travel = 0.28f;
        private const float Settle = 1.00f;
        private const float HX = -6f, HY = -8f;
        private const float LX = -52f, LY = -6f;
        private const int Beads = 4;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechLianzhu() : this(null, 73) { }

        public PxTechLianzhu(uint[] palette = null, int seed = 73)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#081426"), PxColor.Hex("#0F2642"), PxColor.Hex("#1B3E6B"), PxColor.Hex("#2C5F96"),
                PxColor.Hex("#4A86BF"), PxColor.Hex("#7FB8E0"), PxColor.Hex("#C2E6FA"), PxColor.White
            }, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 19 + 7;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            // 贯穿后留在地面的一道淡湿痕
            p.Line(HX, HY + 2.4f, LX, LY + 2.4f, _c[1], 0.22f * fade);
            PxWaterLib.Ring(p, LX, LY + 1f, 5f, 0.26f, 0.40f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + 5 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 沿途残留的水点：先到先留，越靠后越淡
            for (int i = 0; i < Beads; i++)
            {
                float at = Launch0 + i * Gap;
                float age = t - at;
                if (age < Travel || age > Settle) continue;
                float k = 1f - PxMath.Smooth(Travel, Settle, age);
                for (int d = 1; d <= 3; d++)
                {
                    float u = d / 4f;
                    float bx = HX + (LX - HX) * u;
                    float by = HY + (LY - HY) * u + PxStick.HS(_seed, i * 3 + d, 41) * 1.2f;
                    p.Dot(bx, by, _c[5], 0.40f * k);
                }
            }

            // 连珠：一颗颗沿一线弹射，身后拖尾迹
            for (int i = 0; i < Beads; i++)
            {
                float at = Launch0 + i * Gap;
                float age = t - at;
                if (age < 0f || age > Travel) continue;
                float u = PxMath.OutQuad(age / Travel);
                float x = HX + (LX - HX) * u;
                float y = HY + (LY - HY) * u;

                // 尾迹水线
                p.Line(x + 9f, y + 0.6f, x, y, _c[3], 0.55f * (1f - 0.5f * u));
                p.Line(x + 5f, y, x, y, _c[5], 0.60f * (1f - 0.4f * u));
                PxWaterLib.Bead(p, x, y, LX - HX, LY - HY, 3, _c, 1f);
            }

            // 命中定格：最后一颗到点时白闪小爆 + 上溅水珠
            float lastAt = Launch0 + (Beads - 1) * Gap + Travel;
            PxStick.Impact(p, LX, LY, t, lastAt, 10f, 0.6f,
                PxColor.White, _c[4], _c[3], _seed + 31, 8, 0.20f);
            PxStick.Sparks(p, LX, LY, t, lastAt + 0.03f, 0.50f, 10,
                -2.9f, -0.3f, 18f, 60f, 120f, _seed + 41, _drop, 0.55f, 1.2f, -1f);

            // 起手抿珠：指端一粒先亮
            if (t < Launch0)
            {
                float k = PxMath.Smooth(0f, Launch0, t);
                p.Dot(HX, HY, _c[6], 0.8f * k);
                p.Glow(HX, HY, 4f, _c[4], 0.25f * k);
            }

            // 收尾保底：落点留一点未干水珠，末帧非空
            if (t > Settle)
            {
                float k = Math.Max(0.40f, 1f - PxMath.Smooth(Settle, Duration, t));
                p.Dot(LX, LY, _c[6], k);
                p.Dot(LX - 0.3f, LY - 0.3f, PxColor.White, 0.50f * k);
            }
        }
    }
}
