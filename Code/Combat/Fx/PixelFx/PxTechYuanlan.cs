using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 渊澜·Abyssal Surge（px-tech-yuanlan）：纯特效形状层。
    /// 深渊里涌起一道暗蓝浪头，无声地卷过来，贴着地皮压过，留下一道深深的水痕；拍中时整个人像被水压住一般；单位姿态由 ActorPosture 驱动。
    /// 168×112、原点 (84,74)、1.50s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechYuanlan : IPxEffect
    {
        public const int FrameW = 168;
        public const int FrameH = 112;
        public const int FrameOx = 84;
        public const int FrameOy = 74;
        public const float Duration = 1.50f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yuanlan", "渊澜·Abyssal Surge",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#050A14"), PxColor.Hex("#0A1528"), PxColor.Hex("#102340"), PxColor.Hex("#18365E"),
            PxColor.Hex("#244E84"), PxColor.Hex("#3B72AC"), PxColor.Hex("#86B4DA"), PxColor.White
        };

        private const float GatherEnd = 0.28f;
        private const float ReachAt = 0.58f;
        private const float FoamEnd = 1.10f;
        private const float FadeStart = 1.20f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechYuanlan() : this(null, 101) { }

        public PxTechYuanlan(uint[] palette = null, int seed = 101)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 23 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 压过的深痕：一道贴地暗蓝水线，比涌浪更沉更宽
            float ease = PxMath.OutQuad(PxMath.Seg(_t, GatherEnd, ReachAt));
            float frontX = -64f * (1f - ease);
            p.Line(-64f, 1.0f, frontX, 1.0f, _c[0], 0.34f * fade);
            p.Line(-60f, 1.7f, frontX - 2f, 1.7f, _c[1], 0.22f * fade);

            if (_t > ReachAt - 0.05f)
            {
                PxWaterLib.Ring(p, 0f, 0f, 6f + 12f * PxMath.Smooth(ReachAt, FoamEnd, _t),
                    0.22f, 0.50f * fade, _c, new PxWaterLib.RingOpts { N = 2, Gap = 3f, Hot = false, Seed = _seed + 4 });
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);

            PxStick.Shake(t, ReachAt, 0.16f, 1.6f, _seed + 21, out float shx, out float shy);

            // 1) 聚澜：左侧先压起一道发黑的水脊
            if (t < GatherEnd)
            {
                float k = PxMath.Smooth(0f, GatherEnd, t);
                p.Ellipse(-54f, -2f, 6f * k, 6.5f * k, _c[2], 0.45f * k);
                p.Glow(-54f, -4f, 8f * k, _c[2], 0.22f * k);
                // 起手一点先亮起的澜心，保证首帧非空
                p.Px(-54f, -2f, _c[4]);
            }

            // 2) 压澜：暗蓝浪墙低低贴着地皮卷向落点，墙身沉、浪峰压得扁
            if (t >= GatherEnd && t < ReachAt + 0.25f)
            {
                float ease = PxMath.OutQuad(PxMath.Seg(t, GatherEnd, ReachAt));
                float frontX = -64f * (1f - ease);
                float wallK = 1f - PxMath.Smooth(ReachAt + 0.05f, ReachAt + 0.25f, t);
                float halfH = 11f * (0.55f + 0.45f * ease);

                p.Ellipse(frontX, -2f, 8f, halfH * 0.62f, _c[1], 0.32f * wallK);
                p.Shade(frontX - 7.5f, -halfH, frontX + 7.5f, 0f, (x, y, o) =>
                {
                    float dy = (-y) / halfH;
                    o.C = dy > 0.62f ? _c[4] : dy > 0.30f ? _c[3] : _c[2];
                    o.A = 0.78f * wallK * (0.55f + 0.45f * dy);
                });
                // 浪峰压着一线暗光白沫，不翻高
                for (int i = 0; i < 4; i++)
                {
                    float bx = frontX - 5.5f + i * 3.4f + PxStick.HS(_seed, i, 31) * 1.2f;
                    float by = -halfH + PxStick.HS(_seed, i, 32) * 1.2f;
                    p.Circle(bx, by, 1.3f, _c[5], 0.55f * wallK);
                }
                p.Dot(frontX, -2f, _c[5], 0.60f * wallK);
            }

            // 3) 卷中定格：闷压的冲击帧，水花低伏
            PxStick.Impact(p, shx, -1f + shy, t, ReachAt, 16f, 0.45f,
                PxColor.White, _c[4], _c[2], _seed + 41, 8, 0.22f);
            PxStick.Sparks(p, 0f, -1f, t, ReachAt + 0.03f, 0.55f, 18,
                -2.9f, -0.30f, 26f, 90f, 150f, _seed + 51, _drop, 0.50f, 1.3f, -1f);

            // 4) 残澜：浪过后摊开的暗沫，贴地留一层
            if (t > ReachAt - 0.05f && t < FoamEnd)
            {
                float k = 1f - PxMath.Smooth(ReachAt + 0.20f, FoamEnd, t);
                for (int i = 0; i < 6; i++)
                {
                    float bx = PxStick.HS(_seed, i, 61) * 20f;
                    float by = PxStick.HS(_seed, i, 62) * 1.8f;
                    float rr = 1.8f + 2.0f * PxStick.H(_seed, i, 63) * k;
                    p.Circle(bx, by, rr, _c[3], 0.55f * k);
                    p.Circle(bx, by, rr * 0.7f, _c[4], 0.40f * k);
                }
            }

            // 5) 余韵：落点几粒沉珠，收尾渐隐
            if (t > FoamEnd - 0.1f)
            {
                float k = Math.Max(0.30f, 1f - PxMath.Smooth(FadeStart, Duration, t));
                for (int i = 0; i < 3; i++)
                {
                    float bx = PxStick.HS(_seed, i, 71) * 8f;
                    float by = -2f - 4f * PxStick.H(_seed, i, 72)
                               + 5f * PxMath.Noise(t * 2.8f + i * 1.7f, _seed + 73);
                    p.Dot(bx, by, _c[5], 0.50f * k);
                }
                p.Dot(0f, -1f, _c[6], 0.50f * k);
            }
        }
    }
}
