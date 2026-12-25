using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 涌浪·Surging Wave（px-tech-yonglang）：纯特效形状层。
    /// 一道浪头凭空立起，贴着地面向前推，浪峰翻着白沫一路压到落点；被拍中的人脚下打滑；单位姿态由 ActorPosture 驱动。
    /// 168×112、原点 (84,74)、1.50s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechYonglang : IPxEffect
    {
        public const int FrameW = 168;
        public const int FrameH = 112;
        public const int FrameOx = 84;
        public const int FrameOy = 74;
        public const float Duration = 1.50f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yonglang", "涌浪·Surging Wave",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#041019"), PxColor.Hex("#082436"), PxColor.Hex("#0E3C58"), PxColor.Hex("#18587E"),
            PxColor.Hex("#297FA8"), PxColor.Hex("#4FAACD"), PxColor.Hex("#9ED9EC"), PxColor.White
        };

        private const float GatherEnd = 0.25f;
        private const float ReachAt = 0.55f;
        private const float FoamEnd = 1.05f;
        private const float FadeStart = 1.15f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechYonglang() : this(null, 67) { }

        public PxTechYonglang(uint[] palette = null, int seed = 67)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 23 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 推过的湿痕：一道贴地暗蓝水线，随浪头向前延伸
            float ease = PxMath.OutQuad(PxMath.Seg(_t, GatherEnd, ReachAt));
            float frontX = -62f * (1f - ease);
            p.Line(-62f, 1.0f, frontX, 1.0f, _c[1], 0.30f * fade);
            p.Line(-58f, 1.6f, frontX - 2f, 1.6f, _c[2], 0.18f * fade);

            // 落点波纹：浪头拍到后一圈摊开
            if (_t > ReachAt - 0.05f)
            {
                PxWaterLib.Ring(p, 0f, 0f, 6f + 12f * PxMath.Smooth(ReachAt, FoamEnd, _t),
                    0.24f, 0.55f * fade, _c, new PxWaterLib.RingOpts { N = 2, Gap = 3f, Hot = true, Seed = _seed + 4 });
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);

            PxStick.Shake(t, ReachAt, 0.16f, 1.8f, _seed + 21, out float shx, out float shy);

            // 1) 拢浪：左侧先鼓起一道水脊
            if (t < GatherEnd)
            {
                float k = PxMath.Smooth(0f, GatherEnd, t);
                p.Ellipse(-52f, -3f, 6f * k, 8f * k, _c[3], 0.40f * k);
                p.Glow(-52f, -6f, 8f * k, _c[4], 0.25f * k);
                // 起手一点先亮起的水头，保证首帧非空
                p.Px(-52f, -3f, _c[4]);
            }

            // 2) 推浪：浪墙贴着地面压向落点，四层水色叠出墙身
            if (t >= GatherEnd && t < ReachAt + 0.25f)
            {
                float ease = PxMath.OutQuad(PxMath.Seg(t, GatherEnd, ReachAt));
                float frontX = -62f * (1f - ease);
                float wallK = 1f - PxMath.Smooth(ReachAt + 0.05f, ReachAt + 0.25f, t);
                float halfH = 15f * (0.55f + 0.45f * ease);

                // 墙身：暗蓝底 → 中段蓝 → 亮蓝，浪峰压白边
                p.Ellipse(frontX, -2f, 7.5f, halfH * 0.62f, _c[2], 0.30f * wallK);
                p.Shade(frontX - 7f, -halfH, frontX + 7f, 0f, (x, y, o) =>
                {
                    float dy = (-y) / halfH;
                    o.C = dy > 0.66f ? _c[5] : dy > 0.33f ? _c[4] : _c[3];
                    o.A = 0.75f * wallK * (0.55f + 0.45f * dy);
                });
                // 浪峰白沫：墙顶一排翻涌泡团
                for (int i = 0; i < 4; i++)
                {
                    float bx = frontX - 5f + i * 3.2f + PxStick.HS(_seed, i, 31) * 1.2f;
                    float by = -halfH + PxStick.HS(_seed, i, 32) * 1.4f;
                    PxWaterLib.Billow(p, bx, by, 1.6f + 0.7f * PxStick.H(_seed, i, 33), _c, 0.80f * wallK);
                }
                // 墙前压低的水头
                p.Dot(frontX, -2f, _c[6], 0.70f * wallK);
            }

            // 3) 拍中定格：白闪冲击帧 + 上扇形溅起的水珠
            PxStick.Impact(p, shx, -2f + shy, t, ReachAt, 17f, 0.55f,
                PxColor.White, _c[4], _c[3], _seed + 41, 9, 0.22f);
            PxStick.Sparks(p, 0f, -2f, t, ReachAt + 0.03f, 0.60f, 22,
                -2.9f, -0.25f, 30f, 105f, 150f, _seed + 51, _drop, 0.55f, 1.3f, -1f);

            // 4) 落地碎沫：浪头过后摊开的泡沫团
            if (t > ReachAt - 0.05f && t < FoamEnd)
            {
                float k = 1f - PxMath.Smooth(ReachAt + 0.20f, FoamEnd, t);
                for (int i = 0; i < 6; i++)
                {
                    float bx = PxStick.HS(_seed, i, 61) * 20f;
                    float by = PxStick.HS(_seed, i, 62) * 2f;
                    float rr = 2.0f + 2.4f * PxStick.H(_seed, i, 63) * k;
                    PxWaterLib.Billow(p, bx, by, rr, _c, 0.80f * k);
                }
            }

            // 5) 余韵：落点几粒悬而未落的水珠，收尾渐隐
            if (t > FoamEnd - 0.1f)
            {
                float k = Math.Max(0.30f, 1f - PxMath.Smooth(FadeStart, Duration, t));
                for (int i = 0; i < 3; i++)
                {
                    float bx = PxStick.HS(_seed, i, 71) * 8f;
                    float by = -3f - 5f * PxStick.H(_seed, i, 72)
                               + 5f * PxMath.Noise(t * 3f + i * 1.7f, _seed + 73);
                    p.Dot(bx, by, _c[6], 0.55f * k);
                }
                p.Dot(0f, -1f, PxColor.White, 0.60f * k);
            }
        }
    }
}
