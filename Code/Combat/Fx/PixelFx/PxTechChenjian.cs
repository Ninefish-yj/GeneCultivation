using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 沉肩·Sunken Guard（px-tech-chenjian）：纯特效形状层。
    /// 肩头往下一沉，一渊重水在身前凝成厚障，膜面沉甸甸地压低，袭来的冲击一并吞进水里；单位姿态由 ActorPosture 驱动。
    /// 132×104、原点 (66,74)、2.20s、30fps、施法者自身锚点。
    /// </summary>
    public sealed class PxTechChenjian : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 104;
        public const int FrameOx = 66;
        public const int FrameOy = 74;
        public const float Duration = 2.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-chenjian", "沉肩·Sunken Guard",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#050A14"), PxColor.Hex("#0A1528"), PxColor.Hex("#102340"), PxColor.Hex("#18365E"),
            PxColor.Hex("#244E84"), PxColor.Hex("#3B72AC"), PxColor.Hex("#86B4DA"), PxColor.White
        };

        private const float RaiseEnd = 0.25f;
        private const float HoldEnd = 1.70f;
        private const float FadeStart = 1.80f;
        private const float CX = 0f, CY = -16f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechChenjian() : this(null, 107) { }

        public PxTechChenjian(uint[] palette = null, int seed = 107)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float raise = PxMath.Smooth(0f, RaiseEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 重水压出的贴地影：比寻常护壳更沉、更贴地
            p.Ellipse(CX, 1.2f, 13f, 3.0f, _c[0], 0.36f * raise * fade);

            // 向下压的压力环：一圈圈贴着地面推开
            for (int i = 0; i < 2; i++)
            {
                float age = _t - 0.40f - i * 0.40f;
                if (age < 0f || age > 1.0f) continue;
                float k = 1f - age / 1.0f;
                float r = 6f + 10f * age;
                PxWaterLib.Ring(p, CX, 0.6f, r, 0.24f, 0.45f * k * raise * fade, _c,
                    new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + i });
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float raise = PxMath.Smooth(0f, RaiseEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (raise <= 0.02f) return;

            // 膜面呼吸：长段里一次小沉，重水障跟着往下坠一线
            float beat = PxStick.Pulse(t, 1.50f, 0.12f, 0.18f, 0.30f);
            float breath = 0.4f + 0.6f * (float)Math.Sin(t * 1.9f);
            float sag = 1.6f * beat + 0.6f * breath * (1f - PxMath.Seg(t, 1.20f, FadeStart));

            float rx = 13f + 1.0f * breath;
            float ry = 20f + 1.0f * breath * 0.85f;

            // 厚障壳：内层半透深蓝 → 外侧冷蓝亮边，内沿留一道暗缝
            PxStick.Ring(p, CX, CY + sag * 0.4f, Math.Max(6f, rx - 1.6f), Math.Max(9f, ry - 1.4f), 1.8f,
                _c[2], 0.36f * raise * fade, 0.16f, t * 0.5f, 0);
            PxStick.Ring(p, CX, CY + sag * 0.4f, rx, ry, 2.4f, _c[5], 0.80f * raise * fade, 0.10f, t * 0.8f, 0);
            PxStick.Ring(p, CX, CY + sag * 0.4f, rx - 0.8f, ry - 0.7f, 1f, _c[4], 0.50f * raise * fade, 0f, 0f, 0);

            // 障内一团吞着冲击的深水，越往下越沉
            p.Disc(CX, CY + sag * 0.5f, 6.5f, _c[1], 0.55f * raise * fade);
            p.Circle(CX, CY + sag * 0.5f, 5.0f, _c[2], 0.40f * raise * fade);
            p.Dot(CX, CY - 1f + sag * 0.5f, _c[3], 0.50f * raise * fade);

            // 障内往下沉的几滴水色
            for (int i = 0; i < 6; i++)
            {
                float a = t * 1.2f + i * (float)Math.PI / 3f;
                float rr = 8f;
                float bx = CX + (float)Math.Cos(a) * rr;
                float by = CY + sag * 0.5f + (float)Math.Sin(a) * rr * 0.7f;
                p.Dot(bx, by, _c[4], 0.40f * raise * fade);
            }

            // 收尾：障心留一点压着的暗蓝光
            if (fade <= 0.06f)
            {
                p.Dot(CX, CY, _c[4], 0.5f);
            }
        }
    }
}
