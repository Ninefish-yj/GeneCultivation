using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 泉眼·润骨（px-tech-quanyan_rungu）：纯特效形状层。
    /// 四拍/母题：沁出→涤荡→覆凉→收痕。泉水从伤口边上慢慢沁出来，把热毒与秽物带净，伤处覆上一层薄凉；
    /// 深色浊气只用暗蓝阶，不出现暖色像素。124×96、原点 (56,76)、2.00s、30fps、自身锚点。
    /// </summary>
    public sealed class PxTechQuanyanRungu : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.00f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-quanyan_rungu", "泉眼·润骨·Spring Eye: Bone Soak",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float SeepEnd = 0.55f;
        private const float WashEnd = 1.40f;
        private const float FadeStart = 1.60f;
        private const float CX = 0f, CY = -18f;
        private const int Specks = 9;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechQuanyanRungu() : this(null, 202) { }

        public PxTechQuanyanRungu(uint[] palette = null, int seed = 202)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 脚边一汪沁出的凉水
            p.Ellipse(CX, 1.2f, 11f, 2.6f, _c[1], 0.24f * fade);
            PxWaterLib.Ring(p, CX, 0.6f, 7f + 7f * PxMath.Smooth(0.20f, WashEnd, _t),
                0.24f, 0.35f * fade, _c, new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 3 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float seep = PxMath.Smooth(0.05f, SeepEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 1) 薄凉水膜：沿身周缓缓抬起一圈半透明蓝膜，呼吸轻晃
            float shell = seep * (0.85f + 0.15f * (float)Math.Sin(t * 3.1f));
            PxStick.Ring(p, CX, CY, 11f, 13f, 2.0f, _c[3], 0.30f * shell * fade);
            PxStick.Ring(p, CX, CY, 8.5f, 10.5f, 1.2f, _c[5], 0.30f * shell * fade);

            // 2) 沁出的细流：从身侧向上沁出，一道一道把浊气（暗蓝小点）带离体表
            for (int i = 0; i < Specks; i++)
            {
                float delay = 0.15f + i * 0.09f;
                float age = t - delay;
                if (age < 0f) continue;
                float u = PxMath.Seg(age, 0f, 0.90f);
                float side = i % 2 == 0 ? -1f : 1f;
                float x = CX + side * (6f + 3f * PxStick.HS(_seed, i, 71));
                float y = CY + 4f - u * 10f;
                p.Dot(x, y, _c[1], 0.55f * (1f - u) * fade);
                if (u > 0.3f) p.Dot(x + side * 1.2f, y - 1f, _c[4], 0.35f * (1f - u) * fade);
            }

            // 3) 涤荡轻波：中段一记小漾
            float beat = PxStick.Pulse(t, 1.05f, 0.12f, 0.18f, 0.30f);
            p.Circle(CX, CY, 9f + 1.5f * beat, _c[6], 0.20f * beat * fade);
            p.Dot(CX, CY, _c[7], 0.55f * seep * fade);
        }
    }
}
