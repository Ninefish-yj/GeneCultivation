using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 漫潮·Spreading Tide（px-tech-manchao）：纯特效形状层。
    /// 三叠潮线一波跟着一波向外漫开，浪峰带着白沫叠过地皮，潮间浅水泛着冷光；单位姿态由 ActorPosture 驱动。
    /// 176×120、原点 (88,88)、2.2s、30fps、落点地面锚点。
    /// </summary>
    public sealed class PxTechManchao : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 120;
        public const int FrameOx = 88;
        public const int FrameOy = 88;
        public const float Duration = 2.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-manchao", "漫潮·Spreading Tide",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float SpreadEnd = 1.55f;
        private const float FadeStart = 1.85f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _waves = new PxWaterLib.Ripples();
        private readonly int _seed;
        private float _t;

        public PxTechManchao() : this(null, 29) { }

        public PxTechManchao(uint[] palette = null, int seed = 29)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 19 + 7;

            // 三叠潮：先后脚推出去，一叠比一叠宽，浪峰白泡
            for (int i = 0; i < 3; i++)
            {
                _waves.Add(0f, 0f, 4f, 28f + i * 6f, 1.40f,
                    2, 3.8f, 0.95f, 0.18f, 0.34f, delay: 0.06f + i * 0.28f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            _waves.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, SpreadEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);

            // 漫过的浅水床：外沿随潮势加宽，泛暗蓝
            p.Disc(0f, 1.4f, 10f + 22f * spread, _c[1], 0.22f * fade);
            p.Ellipse(0f, 0.8f, 10f + 22f * spread, (10f + 22f * spread) * 0.24f,
                _c[2], 0.12f * fade);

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

            // 浪峰白沫：三道前沿各缀一圈白泡，随潮线走
            for (int i = 0; i < 3; i++)
            {
                float start = 0.06f + i * 0.28f;
                float age = _t - start;
                if (age < 0f || age > 1.4f) continue;
                float u = age / 1.4f;
                float r = 4f + (28f + i * 6f) * (1f - (float)Math.Pow(1f - u, 2.6));
                float k = (1f - u) * fade;
                PxWaterLib.Ring(p, 0f, 0f, r, 0.24f, k, _c, new PxWaterLib.RingOpts
                {
                    N = 1, Gap = 3f, Hot = true, Seed = _seed + i, Wob = 0.6f
                });
            }

            // 潮间浮泡：零散几颗随浪推向外围
            for (int i = 0; i < 8; i++)
            {
                float age = _t - (0.25f + i * 0.11f);
                if (age < 0f || age > 1.0f) continue;
                float k = 1f - age / 1.0f;
                float bx = PxStick.HS(_seed, i, 101) * (14f + 22f * age);
                float by = PxStick.HS(_seed, i, 102) * 2.6f;
                p.Circle(bx, by, 1.0f + 0.6f * age, _c[5], 0.5f * k * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.5f * k * fade);
            }
        }
    }
}
