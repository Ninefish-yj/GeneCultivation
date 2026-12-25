using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 倾潮·Skyfall Tide（px-tech-qingtian）：纯特效形状层。
    /// 头顶一片潮幕先聚起，随即直直砸落，落地翻成一片碎浪与飞沫，被淋到的步履踉跄；单位姿态由 ActorPosture 驱动。
    /// 168×116、原点 (84,80)、2.2s、30fps、落点地面锚点。
    /// </summary>
    public sealed class PxTechQingtian : IPxEffect
    {
        public const int FrameW = 168;
        public const int FrameH = 116;
        public const int FrameOx = 84;
        public const int FrameOy = 80;
        public const float Duration = 2.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-qingtian", "倾潮·Skyfall Tide",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float GatherEnd = 0.25f;
        private const float SlamAt = 0.80f;
        private const float FoamEnd = 1.70f;
        private const float FadeStart = 1.70f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechQingtian() : this(null, 37) { }

        public PxTechQingtian(uint[] palette = null, int seed = 37)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 23 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 砸落处一片湿床与摊开的碎浪
            p.Disc(0f, 1.2f, 18f, _c[1], 0.32f * fade);
            p.Ellipse(0f, 0.6f, 22f, 5.6f, _c[2], 0.18f * fade);
            PxWaterLib.Ring(p, 0f, 0f, 12f + 12f * PxMath.Smooth(SlamAt, FoamEnd, _t),
                0.24f, 0.55f * fade, _c, new PxWaterLib.RingOpts { N = 2, Gap = 3f, Seed = _seed + 4 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, SlamAt, 0.22f, 2.0f, _seed + 21, out float shx, out float shy);

            // 0) 拢幕：头顶先聚起一束水丝
            if (t < GatherEnd)
            {
                float k = PxMath.Smooth(0f, GatherEnd, t);
                for (float x = -6f; x <= 6f; x += 2f)
                    p.Line(x, -30f - 6f * k, x, -10f, _c[4], 0.60f * k);
                p.Glow(0f, -22f, 10f, _c[4], 0.30f * k);
            }

            // 1) 落幕：半透幕面 + 竖向水丝，从头顶直直砸向落点
            if (t < SlamAt)
            {
                float desc = PxMath.Seg(t, GatherEnd, SlamAt);
                float topY = -44f * (1f - desc);
                float halfW = 12f + 16f * desc;
                p.Shade(-halfW, topY, halfW, 0f, (x, y, o) =>
                {
                    o.C = _c[2];
                    o.A = 0.18f * desc;
                });
                for (float x = -halfW; x <= halfW; x += 2.5f)
                {
                    float rough = PxMath.Noise(x * 0.31f - t * 8f, _seed + 1);
                    if (rough < -0.75f) continue;
                    uint col = rough > 0.15f ? _c[5] : _c[3];
                    p.Line(x, topY, x + PxStick.HS(_seed, (int)Math.Abs(x), 33) * 1f, 0f, col,
                        0.80f * (0.45f + 0.55f * desc));
                    if (rough > 0.40f) p.Dot(x, topY + 5f, _c[6], 0.70f * desc);
                }
                // 幕顶压光
                p.Glow(0f, topY, 14f, _c[4], 0.22f * desc);
            }

            // 2) 砸落定格：地面白闪冲击帧 + 上喷飞沫
            PxStick.Impact(p, shx, 0f + shy, t, SlamAt, 22f, 0.45f,
                PxColor.White, _c[4], _c[3], _seed + 31, 9, 0.24f);
            PxStick.Sparks(p, 0f, 0f, t, SlamAt + 0.04f, 0.70f, 24,
                -2.9f, -0.25f, 30f, 110f, 170f, _seed + 41, _drop, 0.5f, 1.3f, -1f);

            // 3) 落地碎浪：摊开的泡沫团
            if (t > SlamAt - 0.05f && t < FoamEnd)
            {
                float k = 1f - PxMath.Smooth(SlamAt + 0.20f, FoamEnd, t);
                for (int i = 0; i < 7; i++)
                {
                    float bx = PxStick.HS(_seed, i, 51) * 22f;
                    float by = PxStick.HS(_seed, i, 52) * 2f;
                    float rr = 2.2f + 2.6f * PxStick.H(_seed, i, 53) * k;
                    PxWaterLib.Billow(p, bx, by, rr, _c, 0.85f * k);
                }
            }

            // 4) 余韵：末段留一点摊开的水光（保底到末帧非空）
            if (t > FoamEnd)
            {
                float fade = Math.Max(0.30f, 1f - PxMath.Smooth(FadeStart, Duration, t));
                p.Disc(0f, 0.8f, 10f, _c[4], 0.16f * fade);
                p.Dot(0f, 0f, _c[6], 0.5f * fade);
            }
        }
    }
}
