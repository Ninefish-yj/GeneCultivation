using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 聚流·Gathering Stream（px-tech-huiliu）：纯特效形状层。
    /// 脚下一点先汇成细渠，浅流沿地皮铺开成一片，波纹一圈圈向外推，水面浮着流丝与细泡；单位姿态由 ActorPosture 驱动。
    /// 160×110、原点 (80,84)、1.8s、30fps、贴地铺场（落点地面锚点）。
    /// </summary>
    public sealed class PxTechHuiliu : IPxEffect
    {
        public const int FrameW = 160;
        public const int FrameH = 110;
        public const int FrameOx = 80;
        public const int FrameOy = 84;
        public const float Duration = 1.80f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-huiliu", "聚流·Gathering Stream",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float SpreadEnd = 1.10f;
        private const float FadeStart = 1.50f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _rings = new PxWaterLib.Ripples();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechHuiliu() : this(null, 11) { }

        public PxTechHuiliu(uint[] palette = null, int seed = 11)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _r = new PxMath.Rng(seed * 7 + 3);
            _seed = seed * 13 + 5;

            // 三叠波纹：先后脚推出去，半径随流势渐宽
            for (int i = 0; i < 3; i++)
            {
                _rings.Add(0f, 0f, 3f, 24f + i * 6f, 1.25f,
                    2, 3.4f, 0.9f, 0.15f, 0.30f, delay: 0.08f + i * 0.30f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            _rings.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, SpreadEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);

            // 湿床：中心一片暗蓝浅水，随铺开向外加宽
            float bedR = 7f + 19f * spread;
            p.Disc(0f, 1.2f, bedR, _c[1], 0.32f * fade);
            p.Ellipse(0f, 0.6f, bedR, bedR * 0.26f, _c[2], 0.20f * fade);

            _rings.Draw(p, _c, 0);

            // 水面流丝：从中心向外的短亮线，随时间游走
            for (int i = 0; i < 10; i++)
            {
                float a = PxStick.HS(_seed, i, 71) * (float)Math.PI;
                float rr = 5f + 18f * PxStick.H(_seed, i, 72) * spread;
                float ph = PxMath.Noise(_t * 2.2f + i * 0.9f, _seed + 73);
                if (ph < 0.35f) continue;
                float x0 = (float)Math.Cos(a) * rr;
                float y0 = (float)Math.Sin(a) * rr * 0.26f;
                p.Line(x0, y0, x0 + (float)Math.Cos(a) * 6f, y0 + (float)Math.Sin(a) * 1.6f,
                    _c[5], 0.40f * fade * ph);
            }
        }

        public void Draw(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, SpreadEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                // 收尾留一点中心水光，保证末段帧非空
                p.Dot(0f, 0f, _c[6], 0.5f);
                return;
            }

            // 蕾丝泡沫：中心一小片白网，铺开后变薄
            PxWaterLib.Lace(p, 0f, 0.4f, 6f + 8f * spread, 2.4f + 3.2f * spread,
                0.75f * spread * fade, _c, _t, _seed + 81);

            // 细泡：两三颗浮在水面上，缓缓漂开
            for (int i = 0; i < 5; i++)
            {
                float bx = PxStick.HS(_seed, i, 82) * (10f + 12f * spread);
                float by = PxStick.HS(_seed, i, 83) * 2.4f;
                float ph = 0.5f + 0.5f * (float)Math.Sin(_t * 3.1f + i * 1.9f);
                p.Circle(bx, by, 1.1f, _c[6], 0.45f * ph * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.5f * ph * fade);
            }

            // 中心起手的亮核：聚流时最亮，铺开后收成一点反光
            float core = 1f - PxMath.Smooth(0.20f, SpreadEnd, _t);
            if (core > 0.02f)
            {
                p.Glow(0f, 0f, 7f, _c[4], 0.30f * core * fade);
                p.Dot(0f, 0f, _c[7], core * fade);
            }
        }
    }
}
