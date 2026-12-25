using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 浸蚀·Soaking Rot（px-tech-jinshi）：纯特效形状层。
    /// 一片湿气贴着地面浸开，灰白水汽在浅水床上漫成圈，脚踝边缠出几缕湿冷的水丝；单位姿态由 ActorPosture 驱动。
    /// 176×120、原点 (88,88)、2.4s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechJinshi : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 120;
        public const int FrameOx = 88;
        public const int FrameOy = 88;
        public const float Duration = 2.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-jinshi", "浸蚀·Soaking Rot",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#080E1B"), PxColor.Hex("#0F1D36"), PxColor.Hex("#182F55"), PxColor.Hex("#264878"),
            PxColor.Hex("#3A679E"), PxColor.Hex("#5E8DC4"), PxColor.Hex("#A6C8E8"), PxColor.White
        };

        private const float SpreadEnd = 1.55f;
        private const float FadeStart = 1.95f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _waves = new PxWaterLib.Ripples();
        private readonly PxWaterLib.Mist _mist = new PxWaterLib.Mist();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechJinshi() : this(null, 43) { }

        public PxTechJinshi(uint[] palette = null, int seed = 43)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _r = new PxMath.Rng(seed * 7 + 3);
            _seed = seed * 13 + 5;

            // 三叠水汽：先后脚漫开，一叠比一叠宽
            for (int i = 0; i < 3; i++)
            {
                _waves.Add(0f, 0f, 4f, 26f + i * 7f, 1.50f,
                    2, 3.8f, 0.85f, 0.16f, 0.30f, delay: 0.08f + i * 0.30f);
            }

            // 贴地浮起的灰白水雾团，缓慢向外飘
            for (int i = 0; i < 12; i++)
            {
                float ang = _r.Range(0f, (float)Math.PI * 2f);
                float vx = (float)Math.Cos(ang) * _r.Range(6f, 18f);
                float vy = (float)Math.Sin(ang) * _r.Range(2f, 7f) - 4f;
                _mist.Add(0f, 0f, vx, vy, 3f, _r.Range(7f, 12f),
                    _r.Range(0.9f, 1.3f), _r.Next() < 0.5f ? _c[3] : _c[4],
                    0.22f + 0.06f * _r.Next(), delay: 0.12f + i * 0.09f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            _waves.Update(dt);
            _mist.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, SpreadEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);

            // 浸开的湿床：暗蓝浅水椭圆，随湿气铺开向外加宽
            float bedR = 9f + 26f * spread;
            p.Disc(0f, 1.4f, bedR, _c[1], 0.26f * fade);
            p.Ellipse(0f, 0.8f, bedR, bedR * 0.24f, _c[2], 0.16f * fade);

            _waves.Draw(p, _c, 0);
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

            // 脚踝缠丝：沿湿床内缘向上挑出几缕短曲水丝
            for (int i = 0; i < 8; i++)
            {
                float ang = PxStick.HS(_seed, i, 61) * (float)Math.PI;
                float rr = (8f + 22f * PxStick.H(_seed, i, 62)) * PxMath.Smooth(0.2f, SpreadEnd, _t);
                float x0 = (float)Math.Cos(ang) * rr;
                float y0 = (float)Math.Sin(ang) * rr * 0.24f;
                float hgt = 5f + 4f * PxStick.H(_seed, i, 63);
                float wob = 2f * PxMath.Noise(_t * 2.4f + i * 1.3f, _seed + 64);
                p.Line(x0, y0, x0 + wob, y0 - hgt, _c[5], 0.40f * fade);
                p.Dot(x0 + wob, y0 - hgt, _c[6], 0.40f * fade);
            }

            // 床面浮泡：零散几颗随湿气漂向外围
            for (int i = 0; i < 7; i++)
            {
                float age = _t - (0.25f + i * 0.12f);
                if (age < 0f || age > 1.0f) continue;
                float k = 1f - age / 1.0f;
                float bx = PxStick.HS(_seed, i, 71) * (13f + 20f * age);
                float by = PxStick.HS(_seed, i, 72) * 2.4f;
                p.Circle(bx, by, 1.0f + 0.6f * age, _c[5], 0.50f * k * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.50f * k * fade);
            }
        }
    }
}
