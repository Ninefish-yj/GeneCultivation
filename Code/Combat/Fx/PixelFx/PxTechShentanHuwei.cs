using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 深潭·护围（px-tech-shentan_huwei）：纯特效形状层。
    /// 四拍/母题：围水·深壁·吞势·静护。身周浮起一圈看不见的深水，来势撞上来像砸进深潭被吞掉大半；护壁暗蓝缓呼吸。
    /// 124×96、原点 (56,76)、2.20s、30fps、自身锚点。
    /// </summary>
    public sealed class PxTechShentanHuwei : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-shentan_huwei", "深潭·护围·Deep Pool: Basin Ward",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float RaiseEnd = 0.35f;
        private const float FadeStart = 1.80f;
        private const float CX = 0f, CY = -18f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _skin = new PxWaterLib.Ripples();
        private readonly int _seed;
        private float _t;

        public PxTechShentanHuwei() : this(null, 212) { }

        public PxTechShentanHuwei(uint[] palette = null, int seed = 212)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
            _skin.Add(CX, CY, 6f, 16f, 1.60f, 1, 3.2f, 0.50f, 0.12f, 0.22f, delay: 0.50f);
            _skin.Add(CX, CY, 6f, 17f, 1.70f, 1, 3.2f, 0.40f, 0.10f, 0.20f, delay: 1.10f);
        }

        public void Update(float dt)
        {
            _t += dt;
            _skin.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float rise = PxMath.Smooth(0.08f, RaiseEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(CX, 1.2f, 13f, 2.8f, _c[0], 0.18f * fade);
            p.Ellipse(CX, 1.2f, 13f, 2.8f, _c[0], 0.30f * rise * fade);
            _skin.Draw(p, _c, 0);
        }

        public void Draw(PxPainter p)
        {
            float rise = PxMath.Smooth(0.08f, RaiseEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (rise <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.80f * fade);
                return;
            }

            // 深潭护壁：内外两圈暗蓝水壁，随呼吸微微起伏
            float breathe = 0.85f + 0.15f * (float)Math.Sin(_t * 2.4f);
            PxStick.Ring(p, CX, CY, 12f * breathe, 14f, 2.2f, _c[2], 0.32f * rise * fade);
            PxStick.Ring(p, CX, CY, 9.5f * breathe, 11f, 1.2f, _c[4], 0.26f * rise * fade);

            // 壁面几段下沉的暗流，像吞入的力道往潭底沉
            for (int i = 0; i < 5; i++)
            {
                float a = i * PxMath.TAU / 5f + 0.2f;
                float x = CX + (float)Math.Cos(a) * 11f;
                float y = CY + (float)Math.Sin(a) * 12f;
                p.Dot(x, y, _c[3], 0.35f * rise * fade);
            }

            p.Glow(CX, CY, 6f, _c[2], 0.16f * rise * fade);
            p.Dot(CX, CY, _c[6], 0.40f * rise * fade);
        }
    }
}
