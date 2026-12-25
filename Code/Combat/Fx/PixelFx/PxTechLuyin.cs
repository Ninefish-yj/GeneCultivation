using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 露隐·Dew Veil（px-tech-luyin）：纯特效形状层。
    /// 脚下湿痕一散，身形借一层浮起的水雾挪开半步；雾里只留下一道未干的水印，等对方看清时人已站在雾外。
    /// 124×96、原点 (62,72)、1.4s、30fps、自身锚点。
    /// </summary>
    public sealed class PxTechLuyin : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 62;
        public const int FrameOy = 72;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-luyin", "露隐·Dew Veil",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float SpreadEnd = 0.80f;
        private const float FadeStart = 1.00f;
        private const float CY = -16f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Mist _mist = new PxWaterLib.Mist();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechLuyin() : this(null, 61) { }

        public PxTechLuyin(uint[] palette = null, int seed = 61)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#081426"), PxColor.Hex("#0F2642"), PxColor.Hex("#1B3E6B"), PxColor.Hex("#2C5F96"),
                PxColor.Hex("#4A86BF"), PxColor.Hex("#7FB8E0"), PxColor.Hex("#C2E6FA"), PxColor.White
            }, 8);
            _r = new PxMath.Rng(seed * 11 + 7);
            _seed = seed * 17 + 9;

            // 雾团：贴着脚边向外、向上漫开，整体偏向位移方向（-x）
            for (int i = 0; i < 12; i++)
            {
                float ang = _r.Range(0f, (float)Math.PI * 2f);
                float vx = (float)Math.Cos(ang) * _r.Range(10f, 26f) - 12f;
                float vy = (float)Math.Sin(ang) * _r.Range(3f, 12f) - 6f;
                _mist.Add(0f, CY + 6f, vx, vy, 3f, _r.Range(7f, 12f),
                    _r.Range(0.7f, 1.15f), _r.Next() < 0.5f ? _c[3] : _c[4],
                    0.28f + 0.08f * _r.Next(), delay: 0.10f + i * 0.045f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            _mist.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 原地留下的未干水印：扁椭圆一摊，外缘浅纹
            p.Ellipse(0f, 1.2f, 11f, 2.8f, _c[1], 0.30f * fade);
            PxWaterLib.Ring(p, 0f, 0.6f, 7f, 0.26f, 0.40f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + 3 });
        }

        public void Draw(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[5], 0.45f);
                return;
            }

            _mist.Draw(p, _c[5]);

            // 雾里几颗悬着的露珠，随雾一起散开
            for (int i = 0; i < 6; i++)
            {
                float age = _t - (0.18f + i * 0.10f);
                if (age < 0f || age > 0.85f) continue;
                float k = 1f - age / 0.85f;
                float bx = -10f * age + PxStick.HS(_seed, i, 91) * 8f;
                float by = CY + 4f - 8f * age + PxStick.HS(_seed, i, 92) * 2.5f;
                p.Circle(bx, by, 1.1f, _c[5], 0.5f * k * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.5f * k * fade);
            }

            // 起手拢雾：脚边先亮起一团潮气
            float bulb = 1f - PxMath.Smooth(0.12f, SpreadEnd, _t);
            if (bulb > 0.02f)
            {
                p.Disc(0f, CY + 6f, 6f, _c[3], 0.28f * bulb * fade);
                p.Glow(0f, CY + 6f, 8f, _c[4], 0.28f * bulb * fade);
            }
        }
    }
}
