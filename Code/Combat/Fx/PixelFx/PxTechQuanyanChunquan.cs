using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 泉眼·蓄泉（px-tech-quanyan_chunquan）：纯特效形状层。
    /// 四拍/母题：掏深→蓄水→外扩→浮泡。石缝里泉眼被掏深，脚边蓄起一小汪清水，水纹慢慢外扩，水面浮起细泡。
    /// 160×110、原点 (80,84)、1.80s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechQuanyanChunquan : IPxEffect
    {
        public const int FrameW = 160;
        public const int FrameH = 110;
        public const int FrameOx = 80;
        public const int FrameOy = 84;
        public const float Duration = 1.80f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-quanyan_chunquan", "泉眼·蓄泉·Spring Eye: Hoard Spring",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float SpreadEnd = 1.10f;
        private const float FadeStart = 1.50f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _rings = new PxWaterLib.Ripples();
        private readonly int _seed;
        private float _t;

        public PxTechQuanyanChunquan() : this(null, 204) { }

        public PxTechQuanyanChunquan(uint[] palette = null, int seed = 204)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
            for (int i = 0; i < 3; i++)
            {
                _rings.Add(0f, 0f, 3f, 20f + i * 5f, 1.20f,
                    2, 3.2f, 0.85f, 0.15f, 0.28f, delay: 0.10f + i * 0.28f);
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

            // 泉眼蓄出的清水汪：暗蓝浅水床，随掏深向外加宽
            float bedR = 6f + 16f * spread;
            p.Disc(0f, 1.4f, bedR, _c[1], 0.30f * fade);
            p.Ellipse(0f, 0.8f, bedR, bedR * 0.25f, _c[2], 0.16f * fade);
            _rings.Draw(p, _c, 0);
        }

        public void Draw(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, SpreadEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[6], 0.5f);
                return;
            }

            // 泉心亮眼：蓄水时最亮，蓄满后收成一点反光
            float core = 1f - PxMath.Smooth(0.20f, SpreadEnd, _t);
            p.Glow(0f, 0f, 6f, _c[4], 0.28f * core * fade);
            p.Dot(0f, 0f, _c[7], core * fade);

            // 水面细泡：两三颗缓缓漂开
            for (int i = 0; i < 4; i++)
            {
                float bx = PxStick.HS(_seed, i, 82) * (8f + 9f * spread);
                float by = PxStick.HS(_seed, i, 83) * 2.2f;
                float ph = 0.5f + 0.5f * (float)Math.Sin(_t * 3.0f + i * 1.8f);
                p.Circle(bx, by, 1.0f, _c[6], 0.40f * ph * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.45f * ph * fade);
            }
        }
    }
}
