using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 沾蚀·Lingering Damp（px-tech-zhanshi）：纯特效形状层。
    /// 一团灰蓝湿雾贴面飞来，沾上目标后黏在身上散不掉，雾里泛起细小白泡；单位姿态由 ActorPosture 驱动。
    /// 132×96、原点 (66,58)、1.2s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechZhanshi : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 96;
        public const int FrameOx = 66;
        public const int FrameOy = 58;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-zhanshi", "沾蚀·Lingering Damp",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#080E1B"), PxColor.Hex("#0F1D36"), PxColor.Hex("#182F55"), PxColor.Hex("#264878"),
            PxColor.Hex("#3A679E"), PxColor.Hex("#5E8DC4"), PxColor.Hex("#A6C8E8"), PxColor.White
        };

        private const float FlyEnd = 0.22f;
        private const float ClingEnd = 0.95f;
        private const float SX = -44f, SY = -2f;
        private const float TX = 8f, TY = -8f;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechZhanshi() : this(null, 41) { }

        public PxTechZhanshi(uint[] palette = null, int seed = 41)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _r = new PxMath.Rng(seed * 11 + 7);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(ClingEnd, Duration, _t);
            if (fade <= 0.02f) return;
            // 沾上后的湿斑：一团贴住目标的暗蓝水印
            p.Disc(TX, TY + 2f, 9f, _c[1], 0.26f * fade);
            PxWaterLib.Ring(p, TX, TY + 1f, 7f, 0.30f, 0.30f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + 3 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 贴面飞来：雾团从起点推到落点，尾迹拖着几点残雾
            if (t < FlyEnd)
            {
                float u = PxMath.Smooth(0f, FlyEnd, t);
                float x = SX + (TX - SX) * u;
                float y = SY + (TY - SY) * u;
                for (int i = 0; i < 4; i++)
                {
                    float du = u - i * 0.07f;
                    if (du < 0f) continue;
                    float bx = SX + (TX - SX) * du;
                    p.Disc(bx, SY + (TY - SY) * du + PxStick.HS(_seed, i, 31) * 2f,
                        3.2f - i * 0.5f, _c[3], 0.22f * (1f - i * 0.18f));
                }
                p.Glow(x, y, 6f, _c[4], 0.30f);
                p.Disc(x, y, 5.5f, _c[3], 0.55f);
                p.Dot(x, y, _c[5], 0.85f);
                return;
            }

            float fade = 1f - PxMath.Smooth(ClingEnd, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(TX, TY, _c[5], 0.45f);
                return;
            }

            // 2) 黏住不散：雾团在落点微微鼓胀，边缘半透
            float swell = 1f + 0.25f * PxMath.Smooth(FlyEnd, 0.7f, t);
            p.Disc(TX, TY, 7.5f * swell, _c[2], 0.30f * fade);
            p.Disc(TX, TY - 1.5f, 5f * swell, _c[4], 0.30f * fade);
            p.Glow(TX, TY, 9f, _c[4], 0.20f * fade);

            // 3) 白泡：在雾里慢慢浮起，越到外围越淡
            for (int i = 0; i < 6; i++)
            {
                float age = t - (FlyEnd + 0.10f + i * 0.11f);
                if (age < 0f || age > 0.75f) continue;
                float k = 1f - age / 0.75f;
                float bx = TX + PxStick.HS(_seed, i, 41) * 8f;
                float by = TY - 2f - 9f * age + PxStick.HS(_seed, i, 42) * 2.5f;
                float r = 1.1f + 1.4f * age;
                p.Circle(bx, by, r, _c[5], 0.55f * k * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.55f * k * fade);
            }

            // 4) 起手残留：落点一点未干的湿光
            if (t < 0.55f)
            {
                float k = 1f - PxMath.Smooth(FlyEnd, 0.55f, t);
                p.Dot(TX, TY, _c[6], k * fade);
            }
        }
    }
}
