using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 坠渊·Drop into the Deep（px-tech-zhuiyuan）：纯特效形状层。
    /// 落点上方先聚起一团深蓝水影，天色一暗，随即沉沉砸落，水花压得很低；被砸中的人像脚下一空直往下坠；单位姿态由 ActorPosture 驱动。
    /// 148×112、原点 (74,76)、1.30s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechZhuiyuan : IPxEffect
    {
        public const int FrameW = 148;
        public const int FrameH = 112;
        public const int FrameOx = 74;
        public const int FrameOy = 76;
        public const float Duration = 1.30f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-zhuiyuan", "坠渊·Drop into the Deep",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#050A14"), PxColor.Hex("#0A1528"), PxColor.Hex("#102340"), PxColor.Hex("#18365E"),
            PxColor.Hex("#244E84"), PxColor.Hex("#3B72AC"), PxColor.Hex("#86B4DA"), PxColor.White
        };

        private const float GatherEnd = 0.30f;
        private const float SlamAt = 0.50f;
        private const float SettleEnd = 1.00f;
        private const float FadeStart = 1.10f;
        private const float GATHER_Y = -30f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechZhuiyuan() : this(null, 89) { }

        public PxTechZhuiyuan(uint[] palette = null, int seed = 89)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 23 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 砸落点一片湿床，水花压得低低地摊开
            p.Disc(0f, 1.2f, 13f, _c[1], 0.30f * fade);
            p.Ellipse(0f, 0.6f, 16f, 3.8f, _c[2], 0.16f * fade);
            if (_t > SlamAt - 0.05f)
            {
                PxWaterLib.Ring(p, 0f, 0f, 6f + 11f * PxMath.Smooth(SlamAt, SettleEnd, _t),
                    0.22f, 0.50f * fade, _c, new PxWaterLib.RingOpts { N = 2, Gap = 3f, Hot = false, Seed = _seed + 3 });
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);

            PxStick.Shake(t, SlamAt, 0.15f, 1.8f, _seed + 21, out float shx, out float shy);

            // 1) 聚影：头顶先压起一团深水，越聚越暗
            if (t < GatherEnd)
            {
                float k = PxMath.Smooth(0f, GatherEnd, t);
                p.Glow(0f, GATHER_Y, 11f, _c[2], 0.25f * k);
                p.Shade(-7f, GATHER_Y - 6f, 7f, GATHER_Y + 6f, (x, y, o) =>
                {
                    float dx = x / 7f, dy = (y - GATHER_Y) / 6f;
                    o.C = dx * dx + dy * dy > 0.6f ? _c[1] : _c[0];
                    o.A = 0.85f * k;
                });
                p.Dot(0f, GATHER_Y - 1f, _c[3], 0.55f * k);
            }

            // 2) 砸落：水影拉成一道短柱沉沉压向落点
            if (t >= GatherEnd && t < SlamAt + 0.10f)
            {
                float desc = PxMath.Seg(t, GatherEnd, SlamAt);
                float massY = GATHER_Y + (2f - GATHER_Y) * desc;
                float topY = GATHER_Y - 12f * (1f - desc);
                // 柱身四层水色
                p.Shade(-5f, topY, 5f, massY + 4f, (x, y, o) =>
                {
                    o.C = Math.Abs(x) > 3f ? _c[2] : _c[3];
                    o.A = 0.55f;
                });
                p.Ellipse(0f, massY, 6f + 2f * desc, 5f, _c[1], 0.50f);
                p.Dot(0f, massY - 1f, _c[4], 0.60f);
            }

            // 3) 砸中定格：低伏的冲击帧，水花贴着地皮溅
            PxStick.Impact(p, shx, -1f + shy, t, SlamAt, 15f, 0.45f,
                PxColor.White, _c[4], _c[3], _seed + 31, 8, 0.20f);
            PxStick.Sparks(p, 0f, -1f, t, SlamAt + 0.03f, 0.50f, 16,
                -0.5f, (float)Math.PI + 0.5f, 24f, 80f, 150f, _seed + 41, _drop, 0.50f, 1.3f, -1f);

            // 4) 余韵：落点一洼未散的深水，几粒残珠缓缓下坠
            if (t > SlamAt + 0.10f && t < SettleEnd)
            {
                float k = 1f - PxMath.Smooth(SlamAt + 0.20f, SettleEnd, t);
                p.Disc(0f, 0.8f, 8f, _c[1], 0.22f * k * fade);
                for (int i = 0; i < 4; i++)
                {
                    float bx = PxStick.HS(_seed, i, 61) * 9f;
                    float by = -2f - 4f * PxStick.H(_seed, i, 62)
                               + 5f * PxMath.Noise(t * 2.6f + i * 1.5f, _seed + 63);
                    p.Dot(bx, by, _c[5], 0.50f * k * fade);
                }
            }

            if (t > SettleEnd)
            {
                p.Dot(0f, 0f, _c[4], 0.50f * fade);
            }
        }
    }
}
