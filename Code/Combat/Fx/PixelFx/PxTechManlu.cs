using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 漫露·Dew Bloom（px-tech-manlu）：纯特效形状层。
    /// 一片露水从地面渗出来，贴着地皮向外漫；地皮上沁出一层细密露珠，连成一大片亮晶晶的湿痕，走进这片湿地的人越走越沉。
    /// 160×110、原点 (80,84)、1.6s、30fps、落点地面锚点。
    /// </summary>
    public sealed class PxTechManlu : IPxEffect
    {
        public const int FrameW = 160;
        public const int FrameH = 110;
        public const int FrameOx = 80;
        public const int FrameOy = 84;
        public const float Duration = 1.60f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-manlu", "漫露·Dew Bloom",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float SpreadEnd = 1.10f;
        private const float FadeStart = 1.20f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Mist _mist = new PxWaterLib.Mist();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechManlu() : this(null, 79) { }

        public PxTechManlu(uint[] palette = null, int seed = 79)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#081426"), PxColor.Hex("#0F2642"), PxColor.Hex("#1B3E6B"), PxColor.Hex("#2C5F96"),
                PxColor.Hex("#4A86BF"), PxColor.Hex("#7FB8E0"), PxColor.Hex("#C2E6FA"), PxColor.White
            }, 8);
            _r = new PxMath.Rng(seed * 11 + 7);
            _seed = seed * 17 + 9;

            // 贴地薄雾：从中心向外缓推，薄而散
            for (int i = 0; i < 10; i++)
            {
                float ang = _r.Range(0f, (float)Math.PI * 2f);
                _mist.Add(0f, 1f, (float)Math.Cos(ang) * _r.Range(8f, 20f),
                    (float)Math.Sin(ang) * _r.Range(2f, 6f),
                    3f, _r.Range(7f, 11f), _r.Range(0.8f, 1.15f),
                    _c[3], 0.18f, delay: 0.12f + i * 0.06f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            _mist.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, SpreadEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);

            // 渗出的浅水床：暗蓝一摊，随漫开向外加宽
            float bedR = 7f + 19f * spread;
            p.Disc(0f, 1.2f, bedR, _c[1], 0.30f * fade);
            p.Ellipse(0f, 0.6f, bedR, bedR * 0.26f, _c[2], 0.16f * fade);

            // 两贴地波纹轻轻外推
            for (int i = 0; i < 2; i++)
            {
                float age = _t - (0.25f + i * 0.35f);
                if (age < 0f || age > 1.0f) continue;
                float k = 1f - age / 1.0f;
                PxWaterLib.Ring(p, 0f, 0.6f, 6f + 14f * age, 0.24f, 0.40f * k * fade, _c,
                    new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + i });
            }
        }

        public void Draw(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, SpreadEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[5], 0.45f);
                return;
            }

            _mist.Draw(p, _c[4]);

            // 细密露珠：散布在湿床上，逐颗明暗闪烁
            for (int i = 0; i < 26; i++)
            {
                float ang = PxStick.HS(_seed, i, 101) * (float)Math.PI;
                float rr = (5f + 18f * PxStick.H(_seed, i, 102)) * spread;
                float bx = (float)Math.Cos(ang) * rr;
                float by = (float)Math.Sin(ang) * rr * 0.26f;
                float ph = 0.5f + 0.5f * (float)Math.Sin(_t * 3.4f + i * 1.3f);
                p.Circle(bx, by, 0.9f + 0.5f * ph, _c[6], 0.45f * ph * fade);
                if (ph > 0.6f) p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.5f * fade);
            }

            // 起手：中心先沁出一汪亮水
            float bulb = 1f - PxMath.Smooth(0.10f, 0.50f, _t);
            if (bulb > 0.02f)
            {
                p.Glow(0f, 0f, 7f, _c[4], 0.22f * bulb * fade);
                p.Dot(0f, 0f, _c[6], 0.6f * bulb * fade);
            }
        }
    }
}
