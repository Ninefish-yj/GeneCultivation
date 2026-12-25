using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 沉渊·Sunken Abyss（px-tech-chenyuan）：纯特效形状层。
    /// 体内聚起一渊深水压在肩头，周身浮起暗蓝水膜护壳，渊眼在下沉着，一圈圈压力环向下压场；单位姿态由 ActorPosture 驱动。
    /// 112×96、原点 (56,76)、2.4s、30fps、施法者自身锚点。
    /// </summary>
    public sealed class PxTechChenyuan : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-chenyuan", "沉渊·Sunken Abyss",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float RiseEnd = 0.30f;
        private const float PulseAt = 1.60f;
        private const float FadeStart = 2.00f;
        private const float CX = 0f, CY = -18f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechChenyuan() : this(null, 31) { }

        public PxTechChenyuan(uint[] palette = null, int seed = 31)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float rise = PxMath.Smooth(0f, RiseEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);

            // 脚下沉影：渊压把影子往地底压深
            p.Ellipse(CX, 1.2f, 12f, 2.6f, _c[0], 0.40f * rise * fade);

            // 向下压的压力环：一圈圈贴着地面往外推
            for (int i = 0; i < 3; i++)
            {
                float age = _t - 0.40f - i * 0.35f;
                if (age < 0f || age > 1.0f) continue;
                float k = 1f - age / 1.0f;
                float r = 6f + 10f * age;
                PxWaterLib.Ring(p, CX, 0.6f, r, 0.24f, 0.55f * k * rise * fade, _c,
                    new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + i });
            }
        }

        public void Draw(PxPainter p)
        {
            float rise = PxMath.Smooth(0f, RiseEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (rise <= 0.02f) return;

            // 壳层呼吸：第二拍一次小胀
            float beat = PxStick.Pulse(_t, PulseAt, 0.12f, 0.18f, 0.30f);
            float breath = 0.4f + 0.6f * (float)Math.Sin(_t * 2.1f);
            float extra = 1.2f * beat + 0.5f * breath * (1f - PxMath.Seg(_t, 1.30f, FadeStart));

            float rx = 13f + extra;
            float ry = 21f + extra * 0.85f;

            // 水膜壳：内层半透深蓝 → 外侧冷蓝亮边，内沿留一道暗缝
            PxStick.Ring(p, CX, CY, Math.Max(6f, rx - 1.6f), Math.Max(9f, ry - 1.4f), 1.6f,
                _c[2], 0.34f * rise * fade, 0.16f, _t * 0.5f, 0);
            PxStick.Ring(p, CX, CY, rx, ry, 2.2f, _c[5], 0.85f * rise * fade, 0.10f, _t * 0.8f, 0);
            PxStick.Ring(p, CX, CY, rx - 0.8f, ry - 0.7f, 1f, _c[4], 0.50f * rise * fade, 0f, 0f, 0);

            // 渊眼：中心一团深不见底的暗渊，越往下越沉
            float depth = PxMath.Smooth(0.20f, 1.40f, _t);
            p.Disc(CX, CY, 5.5f + 1.5f * depth, _c[0], 0.85f * rise * fade);
            p.Circle(CX, CY, 4.2f, _c[1], 0.60f * rise * fade);
            p.Dot(CX, CY - 1f, _c[3], 0.55f * rise * fade);

            // 渊眼周围旋下去的几点水色
            for (int i = 0; i < 6; i++)
            {
                float a = _t * 1.4f + i * (float)Math.PI / 3f;
                float rr = 7f - 2f * depth;
                float bx = CX + (float)Math.Cos(a) * rr;
                float by = CY + (float)Math.Sin(a) * rr * 0.7f;
                p.Dot(bx, by, _c[4], 0.45f * rise * fade);
            }

            // 收尾：渊心留一点压着的暗蓝光
            if (fade <= 0.05f)
            {
                p.Dot(CX, CY, _c[3], 0.5f);
            }
        }
    }
}
