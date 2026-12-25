using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凝露·Condense Dew（px-tech-ninglu）：纯特效形状层。
    /// 指掌先把空气里的湿气抿成一层薄水，贴身按出；掌心一贴，薄水炸开几粒细珠，被按中的肩头一沉。
    /// 128×96、原点 (96,34)、1.2s、30fps、目标锚点。
    /// </summary>
    public sealed class PxTechNinglu : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 96;
        public const int FrameOx = 96;
        public const int FrameOy = 34;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-ninglu", "凝露·Condense Dew",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float Condense = 0.22f;
        private const float PressEnd = 0.50f;
        private const float Settle = 0.92f;
        private const float HX = -4f, HY = -14f;
        private const float TX = -18f, TY = -16f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechNinglu() : this(null, 51) { }

        public PxTechNinglu(uint[] palette = null, int seed = 51)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#081426"), PxColor.Hex("#0F2642"), PxColor.Hex("#1B3E6B"), PxColor.Hex("#2C5F96"),
                PxColor.Hex("#4A86BF"), PxColor.Hex("#7FB8E0"), PxColor.Hex("#C2E6FA"), PxColor.White
            }, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 29 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            if (_t < PressEnd) return;
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            // 贴在目标胸口的湿冷掌印：暗蓝一摊，外缘一圈浅纹
            p.Ellipse(TX, TY + 2f, 8f, 4.4f, _c[1], 0.30f * fade);
            PxWaterLib.Ring(p, TX, TY + 1f, 6f, 0.30f, 0.45f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + 5 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 凝露：指掌前一层薄水先鼓起来，透亮
            if (t < Condense)
            {
                float k = PxMath.Smooth(0f, Condense, t);
                p.Glow(HX, HY, 5f + 4f * k, _c[4], 0.30f * k);
                p.Disc(HX, HY, 2.4f + 1.8f * k, _c[3], 0.45f * k);
                p.Circle(HX, HY, 1.6f + 1.2f * k, _c[6], 0.85f * k);
                p.Dot(HX - 0.4f, HY - 0.4f, PxColor.White, 0.9f * k);
            }

            // 2) 贴身按出：掌面薄水贴到目标胸口，身后拖一道短水线
            if (t >= Condense && t < PressEnd + 0.05f)
            {
                float u = PxMath.Clamp((t - Condense) / (PressEnd - Condense));
                float ease = PxMath.OutQuad(u);
                float x = HX + (TX - HX) * ease;
                float y = HY + (TY - HY) * ease;
                PxStick.SpeedLines(p, x + 5f, y, -1f, 0f, 14f, 4f, 4,
                    _seed + 21, _c[4], 0.45f * (1f - u));
                p.Line(x + 8f, y, x, y, _c[3], 0.70f * (1f - 0.4f * u));
                p.Disc(x, y, 3.4f, _c[4], 0.55f);
                p.Circle(x, y, 1.8f, _c[6], 0.9f);
            }

            // 3) 命中定格：掌心一贴，白闪小爆 + 几粒细珠向两侧溅起
            PxStick.Impact(p, TX, TY, t, PressEnd, 11f, 0.75f,
                PxColor.White, _c[4], _c[3], _seed + 31, 8, 0.20f);
            PxStick.Sparks(p, TX, TY, t, PressEnd + 0.03f, 0.50f, 10,
                -2.9f, -0.25f, 20f, 70f, 120f, _seed + 41, _drop, 0.75f, 1.2f, -1f);

            // 4) 余韵：掌印上一两颗悬而未落的细珠，收尾渐隐
            if (t > Settle - 0.12f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(Settle, Duration, t));
                for (int i = 0; i < 3; i++)
                {
                    float bx = TX + PxStick.HS(_seed, i, 61) * 7f;
                    float by = TY - 2f - 4f * PxStick.H(_seed, i, 62)
                               + 5f * PxMath.Noise(t * 3f + i * 1.7f, _seed + 63);
                    p.Dot(bx, by, _c[6], 0.6f * k);
                }
                p.Dot(TX, TY, PxColor.White, 0.6f * k);
            }
        }
    }
}
