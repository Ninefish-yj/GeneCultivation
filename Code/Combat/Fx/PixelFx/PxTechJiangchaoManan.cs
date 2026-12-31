using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 江潮·漫岸（px-tech-jiangchao_manan）：纯特效形状层。
    /// 四拍/母题：漫堤·铺浊·掏空·余水。江潮漫过堤岸铺成一片浊水，泥把落脚处一点点掏空；水面一层层往外漫，暗蓝水色偏浑。
    /// 160×110、原点 (80,84)、2.00s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechJiangchaoManan : IPxEffect
    {
        public const int FrameW = 160;
        public const int FrameH = 110;
        public const int FrameOx = 80;
        public const int FrameOy = 84;
        public const float Duration = 2.00f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-jiangchao_manan", "江潮·漫岸·River Tide: Overbank",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float SpreadEnd = 1.20f;
        private const float FadeStart = 1.60f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _rings = new PxWaterLib.Ripples();
        private readonly int _seed;
        private float _t;

        public PxTechJiangchaoManan() : this(null, 218) { }

        public PxTechJiangchaoManan(uint[] palette = null, int seed = 218)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
            for (int i = 0; i < 3; i++)
            {
                _rings.Add(0f, 0f, 5f, 24f + i * 6f, 1.40f,
                    2, 3.6f, 0.70f, 0.15f, 0.28f, delay: 0.15f + i * 0.32f);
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

            // 漫岸浊水：暗蓝浑水床，随潮势一圈圈往外铺
            float bedR = 8f + 18f * spread;
            p.Disc(0f, 1.4f, bedR, _c[0], 0.30f * fade);
            p.Ellipse(0f, 0.8f, bedR, bedR * 0.24f, _c[1], 0.18f * fade);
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

            // 被掏空的落脚处：中心一洼略深的浑水
            p.Disc(0f, 0.6f, 6f, _c[0], 0.30f * fade);

            // 水面浑色斑块：错相位缓缓漂移
            for (int i = 0; i < 6; i++)
            {
                float bx = PxStick.HS(_seed, i, 71) * 14f * spread;
                float by = PxStick.HS(_seed, i, 72) * 2.6f;
                float ph = PxMath.Noise(_t * 1.6f + i * 0.8f, _seed + 73);
                p.Dot(bx, by, ph > 0.5f ? _c[3] : _c[2], 0.30f * fade);
            }

            p.Glow(0f, 0f, 5f, _c[3], 0.14f * fade);
        }
    }
}
