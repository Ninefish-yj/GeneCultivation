using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 细涧·贴根（px-tech-xijian_tiegen）：纯特效形状层。
    /// 四拍/母题：贴根→浸润→滑湿→余潮。细流贴着墙根石根渗过去，把目标脚下一片地面泡得又湿又滑，水膜沿根须铺开。
    /// 132×96、原点 (66,60)、1.60s、30fps、落点锚点；单位姿态由 ActorPosture 驱动。
    /// </summary>
    public sealed class PxTechXijianTiegen : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 96;
        public const int FrameOx = 66;
        public const int FrameOy = 60;
        public const float Duration = 1.60f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xijian_tiegen", "细涧·贴根·Thin Runnel: Root Hug",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float SeepEnd = 0.50f;
        private const float WetEnd = 1.10f;
        private const float FadeStart = 1.30f;
        private const float CX = 0f, CY = -8f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechXijianTiegen() : this(null, 206) { }

        public PxTechXijianTiegen(uint[] palette = null, int seed = 206)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 19 + 7;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, WetEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);

            // 泡湿的地面：贴脚一圈暗蓝湿膜，左右沿根须方向渗开
            float rx = 7f + 9f * spread;
            p.Ellipse(CX, 1.2f, rx, 3.0f, _c[1], 0.28f * fade);
            p.Ellipse(CX, 0.6f, rx * 0.85f, 2.2f, _c[2], 0.14f * fade);

            // 根须状细流：左右两侧短枝向外渗
            for (int i = 0; i < 5; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float v = i / 5f;
                float x0 = CX + side * (3f + 6f * v * spread);
                p.Line(CX, 0.8f, x0, 1.4f + v * 1.6f, _c[3], 0.50f * fade);
            }
        }

        public void Draw(PxPainter p)
        {
            float seep = PxMath.Smooth(0.05f, SeepEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 贴根细流：从目标脚踝两侧向下渗成几缕
            for (int i = 0; i < 4; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float delay = 0.10f + i * 0.08f;
                float age = _t - delay;
                if (age < 0f) continue;
                float u = PxMath.Seg(age, 0f, 0.60f);
                float x = CX + side * (3f + 2f * PxStick.HS(_seed, i, 71));
                p.Line(x, CY, x + side * 1.5f * u, CY + 5f * u, _c[4], 0.55f * (1f - u) * fade);
            }

            // 湿膜上一层薄凉反光
            p.Glow(CX, CY, 5f * seep, _c[4], 0.22f * seep * fade);
            p.Dot(CX, CY, _c[6], 0.40f * seep * fade);
        }
    }
}
