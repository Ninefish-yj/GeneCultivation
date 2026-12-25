using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 倾潮·Downpour（px-tech-pangtuo）：纯特效形状层。
    /// 雨幕倾下连成水层：密雨线从幕顶砸落，落点很快积起一滩翻着白沫的浅水，雨势渐收后只剩一洼湿光。
    /// 168×116、原点 (84,80)、2.4s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechPangtuo : IPxEffect
    {
        public const int FrameW = 168;
        public const int FrameH = 116;
        public const int FrameOx = 84;
        public const int FrameOy = 80;
        public const float Duration = 2.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-pangtuo", "倾潮·Downpour",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float CurtainEnd = 1.55f;
        private const float FoamAt = 1.75f;
        private const float FadeStart = 1.85f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechPangtuo() : this(null, 53) { }

        public PxTechPangtuo(uint[] palette = null, int seed = 53)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#04101C"), PxColor.Hex("#0A2238"), PxColor.Hex("#123A5A"),
                PxColor.Hex("#1C5680"), PxColor.Hex("#2A76A8"), PxColor.Hex("#4C9ECB"),
                PxColor.Hex("#9AD3EC"), PxColor.White
            }, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 23 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, CurtainEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 积起的浅水床：外沿随雨势加宽，泛暗蓝
            p.Disc(0f, 1.4f, 12f + 16f * spread, _c[1], 0.30f * fade);
            p.Ellipse(0f, 0.8f, 12f + 16f * spread, (12f + 16f * spread) * 0.24f, _c[2], 0.16f * fade);
            // 贴地波纹
            PxWaterLib.Ring(p, 0f, 0f, 10f + 14f * spread, 0.24f, 0.45f * fade, _c,
                new PxWaterLib.RingOpts { N = 2, Gap = 3f, Seed = _seed + 4 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[5], 0.45f);
                return;
            }

            // 幕顶：起手先压一团暗雨云
            float gather = PxMath.Smooth(0f, 0.18f, t);
            p.Shade(-22f, -50f, 22f, -38f, (x, y, o) =>
            {
                o.C = _c[1];
                o.A = 0.22f * gather;
            });

            // 雨幕：竖向水丝从幕顶直砸落点，密度随雨势铺开
            float desc = PxMath.Seg(t, 0.12f, CurtainEnd);
            if (t < FoamAt)
            {
                float topY = -46f * (1f - desc);
                float halfW = 14f + 22f * desc;
                for (float x = -halfW; x <= halfW; x += 2.4f)
                {
                    float rough = PxMath.Noise(x * 0.31f - t * 9f, _seed + 1);
                    if (rough < -0.78f) continue;
                    uint col = rough > 0.18f ? _c[5] : _c[3];
                    p.Line(x, topY, x + PxStick.HS(_seed, (int)Math.Abs(x), 33) * 1f, 0f, col,
                        0.75f * (0.45f + 0.55f * desc));
                    if (rough > 0.42f) p.Dot(x, topY + 5f, _c[6], 0.65f * desc);
                }
                p.Glow(0f, topY, 15f, _c[4], 0.20f * desc);
            }

            // 落点白沫：雨砸出的翻泡团，定帧处最密
            if (t > 0.35f && t < FoamAt + 0.30f)
            {
                float k = 1f - PxMath.Smooth(FoamAt - 0.05f, FoamAt + 0.30f, t);
                for (int i = 0; i < 8; i++)
                {
                    float bx = PxStick.HS(_seed, i, 51) * 20f;
                    float by = PxStick.HS(_seed, i, 52) * 2f;
                    float rr = 2.0f + 2.6f * PxStick.H(_seed, i, 53) * k;
                    PxWaterLib.Billow(p, bx, by, rr, _c, 0.80f * k);
                }
            }

            // 溅起的水珠
            PxStick.Sparks(p, 0f, 0f, t, 0.55f, 0.70f, 18,
                -2.9f, -0.25f, 22f, 80f, 130f, _seed + 41, _drop, 0.5f, 1.3f, -1f);

            // 余韵：末段留一洼摊开的湿光
            if (t > FadeStart)
            {
                p.Disc(0f, 0.8f, 10f, _c[4], 0.14f * fade);
                p.Dot(0f, 0f, _c[6], 0.5f * fade);
            }
        }
    }
}
