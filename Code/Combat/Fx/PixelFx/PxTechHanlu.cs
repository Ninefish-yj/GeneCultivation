using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 含露·Dew Sheath（px-tech-hanlu）：纯特效形状层。
    /// 周身浮起一圈细小露珠，连成一层透亮的含露薄膜；湿意贴着皮肉不散，替人挡下接下来的一阵冲击。
    /// 124×96、原点 (56,76)、2.2s、30fps、自身锚点。
    /// </summary>
    public sealed class PxTechHanlu : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-hanlu", "含露·Dew Sheath",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float RiseEnd = 0.35f;
        private const float PulseAt = 1.20f;
        private const float FadeStart = 1.60f;
        private const float CX = 0f, CY = -18f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechHanlu() : this(null, 67) { }

        public PxTechHanlu(uint[] palette = null, int seed = 67)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#081426"), PxColor.Hex("#0F2642"), PxColor.Hex("#1B3E6B"), PxColor.Hex("#2C5F96"),
                PxColor.Hex("#4A86BF"), PxColor.Hex("#7FB8E0"), PxColor.Hex("#C2E6FA"), PxColor.White
            }, 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(CX, 1.2f, 12f, 2.6f, _c[0], 0.30f * fade);
        }

        public void Draw(PxPainter p)
        {
            float rise = PxMath.Smooth(0f, RiseEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (rise <= 0.02f) return;

            // 壳层呼吸：第二拍一次小胀，平时随时间轻晃
            float beat = PxStick.Pulse(_t, PulseAt, 0.12f, 0.18f, 0.30f);
            float breath = 0.4f + 0.6f * (float)Math.Sin(_t * 2.1f);
            float extra = 1.2f * beat + 0.5f * breath * (1f - PxMath.Seg(_t, 1.30f, FadeStart));

            float rx = 13f + extra;
            float ry = 21f + extra * 0.85f;

            // 水膜壳：内层半透深蓝 → 外侧冷蓝亮边
            PxStick.Ring(p, CX, CY, Math.Max(6f, rx - 1.6f), Math.Max(9f, ry - 1.4f), 1.6f,
                _c[2], 0.32f * rise * fade, 0.16f, _t * 0.5f, 0);
            PxStick.Ring(p, CX, CY, rx, ry, 2.2f, _c[5], 0.80f * rise * fade, 0.10f, _t * 0.8f, 0);
            PxStick.Ring(p, CX, CY, rx - 0.8f, ry - 0.7f, 1f, _c[4], 0.46f * rise * fade, 0f, 0f, 0);

            // 壳缘一圈细小露珠，随呼吸微微明暗
            for (int i = 0; i < 10; i++)
            {
                float a = i * (float)Math.PI * 2f / 10f + 0.3f * _t;
                float bx = CX + (float)Math.Cos(a) * rx;
                float by = CY + (float)Math.Sin(a) * ry;
                float ph = 0.55f + 0.45f * (float)Math.Sin(_t * 3f + i * 1.3f);
                p.Circle(bx, by, 1.2f, _c[6], 0.6f * ph * rise * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.55f * ph * rise * fade);
            }

            // 膜内一点温润水光
            p.Glow(CX, CY, 6f, _c[4], 0.18f * rise * fade);
            p.Dot(CX, CY, _c[6], 0.5f * rise * fade);

            // 收尾：壳心留一点冷光
            if (fade <= 0.05f) p.Dot(CX, CY, _c[5], 0.5f);
        }
    }
}
