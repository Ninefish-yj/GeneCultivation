using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蚀流·Corrosive Seep（px-tech-shenshi）：纯特效形状层。
    /// 一缕寒意水汽贴着地波从目标处推散，泡软的气泡在雾里浮起、化开，雾团边缘半透；单位姿态由 ActorPosture 驱动。
    /// 140×96、原点 (70,70)、1.6s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechShenshi : IPxEffect
    {
        public const int FrameW = 140;
        public const int FrameH = 96;
        public const int FrameOx = 70;
        public const int FrameOy = 70;
        public const float Duration = 1.60f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-shenshi", "蚀流·Corrosive Seep",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float PushEnd = 0.95f;
        private const float FadeStart = 1.30f;
        private const float TX = 0f, TY = -14f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Mist _mist = new PxWaterLib.Mist();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechShenshi() : this(null, 19) { }

        public PxTechShenshi(uint[] palette = null, int seed = 19)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _r = new PxMath.Rng(seed * 11 + 7);
            _seed = seed * 17 + 9;

            // 水汽团：从目标处向外、向上缓推，大小渐次铺开
            for (int i = 0; i < 14; i++)
            {
                float ang = _r.Range(0f, (float)Math.PI * 2f);
                float vx = (float)Math.Cos(ang) * _r.Range(12f, 30f);
                float vy = (float)Math.Sin(ang) * _r.Range(4f, 16f) - 8f;
                _mist.Add(TX, TY, vx, vy, 3f, _r.Range(8f, 14f),
                    _r.Range(0.8f, 1.25f), _r.Next() < 0.5f ? _c[3] : _c[4],
                    0.30f + 0.08f * _r.Next(), delay: 0.10f + i * 0.05f);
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
            // 目标处一片浸软的湿斑
            p.Disc(TX, TY + 2f, 8f, _c[1], 0.28f * fade);
            PxWaterLib.Ring(p, TX, TY + 1f, 6f + 10f * PxMath.Smooth(0.1f, PushEnd, _t),
                0.28f, 0.6f * fade, _c, new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + 3 });
        }

        public void Draw(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(TX, TY, _c[5], 0.45f);
                return;
            }

            _mist.Draw(p, _c[5]);

            // 泡软的气泡：在雾里浮起，越到外围越淡
            for (int i = 0; i < 7; i++)
            {
                float age = _t - (0.20f + i * 0.12f);
                if (age < 0f || age > 0.9f) continue;
                float k = 1f - age / 0.9f;
                float bx = TX + PxStick.HS(_seed, i, 91) * 16f;
                float by = TY - 2f - 10f * age + PxStick.HS(_seed, i, 92) * 3f;
                float r = 1.2f + 1.6f * age;
                p.Circle(bx, by, r, _c[5], 0.55f * k * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.55f * k * fade);
            }

            // 起手凝雾：目标处一团先亮起来的潮气
            float bulb = 1f - PxMath.Smooth(0.15f, PushEnd, _t);
            if (bulb > 0.02f)
            {
                p.Disc(TX, TY, 7f, _c[3], 0.30f * bulb * fade);
                p.Glow(TX, TY, 9f, _c[4], 0.30f * bulb * fade);
                p.Dot(TX, TY, _c[6], bulb * fade);
            }
        }
    }
}
