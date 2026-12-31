using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 细涧·汇河（px-tech-xijian_huihe）：纯特效形状层。
    /// 四拍/母题：引涧→合流→推浪→薄漾。几条细涧被引到一处，合成一片流动浅水，水线一圈圈向外推，水面浮着细流丝。
    /// 160×110、原点 (80,84)、1.90s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechXijianHuihe : IPxEffect
    {
        public const int FrameW = 160;
        public const int FrameH = 110;
        public const int FrameOx = 80;
        public const int FrameOy = 84;
        public const float Duration = 1.90f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xijian_huihe", "细涧·汇河·Thin Runnel: Join River",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float JoinEnd = 0.70f;
        private const float SpreadEnd = 1.20f;
        private const float FadeStart = 1.60f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _rings = new PxWaterLib.Ripples();
        private readonly int _seed;
        private float _t;

        public PxTechXijianHuihe() : this(null, 208) { }

        public PxTechXijianHuihe(uint[] palette = null, int seed = 208)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
            for (int i = 0; i < 3; i++)
            {
                _rings.Add(0f, 0f, 4f, 22f + i * 6f, 1.30f,
                    2, 3.4f, 0.80f, 0.15f, 0.30f, delay: 0.15f + i * 0.30f);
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

            // 合流浅水：暗蓝水床随汇流加宽
            float bedR = 6f + 18f * spread;
            p.Disc(0f, 1.4f, bedR, _c[1], 0.30f * fade);
            p.Ellipse(0f, 0.8f, bedR, bedR * 0.24f, _c[2], 0.15f * fade);
            _rings.Draw(p, _c, 0);

            // 几条汇入的细涧：从四角流向中心，随合流进度缩短
            for (int i = 0; i < 4; i++)
            {
                float a = i * PxMath.TAU / 4f + 0.4f;
                float r0 = 20f * spread;
                float x0 = (float)Math.Cos(a) * r0;
                float y0 = (float)Math.Sin(a) * r0 * 0.30f;
                p.Line(x0, y0, (float)Math.Cos(a) * 5f, (float)Math.Sin(a) * 1.4f,
                    _c[3], 0.40f * fade);
            }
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

            // 水面流丝：从中心向外的短亮线，随时间游走
            for (int i = 0; i < 9; i++)
            {
                float a = PxStick.HS(_seed, i, 71) * (float)Math.PI;
                float rr = 5f + 16f * PxStick.H(_seed, i, 72) * spread;
                float ph = PxMath.Noise(_t * 2.2f + i * 0.9f, _seed + 73);
                if (ph < 0.35f) continue;
                float x0 = (float)Math.Cos(a) * rr;
                float y0 = (float)Math.Sin(a) * rr * 0.26f;
                p.Line(x0, y0, x0 + (float)Math.Cos(a) * 6f, y0 + (float)Math.Sin(a) * 1.6f,
                    _c[5], 0.38f * fade * ph);
            }

            float core = 1f - PxMath.Smooth(0.20f, JoinEnd, _t);
            p.Dot(0f, 0f, _c[7], core * fade);
        }
    }
}
