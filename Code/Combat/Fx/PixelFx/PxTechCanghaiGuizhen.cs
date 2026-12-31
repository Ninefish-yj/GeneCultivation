using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 沧海·归真（px-tech-canghai_guizhen）：纯特效形状层。
    /// 四拍/母题：万流归海·涤浊·沉静·完整。万流归海之后，海水把身上浊气与伤一并洗去，只留沉静完整；清流绕身一周后缓缓敛入。
    /// 124×96、原点 (56,76)、2.20s、30fps、自身锚点。
    /// </summary>
    public sealed class PxTechCanghaiGuizhen : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-canghai_guizhen", "沧海·归真·Boundless Sea: Return",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float WashEnd = 1.40f;
        private const float FadeStart = 1.80f;
        private const float CX = 0f, CY = -18f;
        private const int Streams = 8;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechCanghaiGuizhen() : this(null, 224) { }

        public PxTechCanghaiGuizhen(uint[] palette = null, int seed = 224)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(CX, 1.2f, 12f, 2.6f, _c[1], 0.24f * fade);
            PxWaterLib.Ring(p, CX, 0.6f, 8f, 0.24f, 0.35f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 3 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 1) 清流绕身：一道浅水环沿周身缓缓洗过
            float ring = PxMath.Smooth(0.10f, 0.40f, t);
            PxStick.Ring(p, CX, CY, 11f * ring, 13f, 1.8f, _c[3], 0.28f * ring * fade);
            PxStick.Ring(p, CX, CY, 9f * ring, 11f, 1.0f, _c[6], 0.22f * ring * fade);

            // 2) 被洗去的浊气：几道暗蓝丝缕被水流带离体表，向脚下沉落散掉
            for (int i = 0; i < Streams; i++)
            {
                float delay = 0.20f + i * 0.10f;
                float age = t - delay;
                if (age < 0f) continue;
                float u = PxMath.Seg(age, 0f, 0.80f);
                float side = i % 2 == 0 ? -1f : 1f;
                float x = CX + side * (6f + 2f * PxStick.HS(_seed, i, 71));
                float y = CY + 4f - u * 9f;
                p.Dot(x, y, _c[1], 0.50f * (1f - u) * fade);
                if (u > 0.3f) p.Dot(x + side * 1.2f, y - 1f, _c[4], 0.30f * (1f - u) * fade);
            }

            // 3) 沉静完整：洗毕体表一层温润水光，缓缓敛成一点
            float calm = 1f - PxMath.Smooth(1.20f, WashEnd, t);
            p.Glow(CX, CY, 5f, _c[4], 0.18f * calm * fade);
            p.Dot(CX, CY, _c[7], 0.45f * calm * fade);
        }
    }
}
