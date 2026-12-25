using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 坠流·Plunging Stream（px-tech-zhuiliu）：纯特效形状层。
    /// 一条水流自高处坠下，人顺着水势一齐落向别处；落地时水已先一步铺开，脚下一圈水纹荡开。
    /// 124×100、原点 (62,72)、1.4s、30fps、自身锚点。
    /// </summary>
    public sealed class PxTechZhuiliu : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 100;
        public const int FrameOx = 62;
        public const int FrameOy = 72;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-zhuiliu", "坠流·Plunging Stream",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float DropEnd = 0.25f;
        private const float LandAt = 0.60f;
        private const float Settle = 1.05f;
        private const float CY = -14f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly PxWaterLib.Ripples _rings = new PxWaterLib.Ripples();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechZhuiliu() : this(null, 103) { }

        public PxTechZhuiliu(uint[] palette = null, int seed = 103)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#05131E"), PxColor.Hex("#0A2638"), PxColor.Hex("#123F5A"), PxColor.Hex("#1F5C82"),
                PxColor.Hex("#3683AC"), PxColor.Hex("#63ADD0"), PxColor.Hex("#A9DCEF"), PxColor.White
            }, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _r = new PxMath.Rng(seed * 11 + 7);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt)
        {
            _t += dt;
            _rings.Update(dt);

            // 落地瞬间荡开两圈水纹
            if (_t >= LandAt && _t - dt < LandAt)
            {
                _rings.Add(0f, 0f, 0.6f, 4f, 0.36f, n: 1, k: 0.7f, hot: 0.05f);
                _rings.Add(0f, 0f, 0.6f, 7f, 0.42f, n: 1, k: 0.55f, hot: 0.04f, delay: 0.08f);
            }
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            // 落地铺开的浅水痕
            p.Ellipse(0f, 1f, 10f, 3f, _c[1], 0.28f * fade);
            _rings.Draw(p, _c, 0);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 垂流：一线水流自上方垂下，接到身侧
            if (t < LandAt)
            {
                float u = PxMath.Seg(t, DropEnd, LandAt);
                float topY = -42f * (1f - u);
                float sway = 2f * PxMath.Noise(t * 5f, _seed + 1);
                p.GlowLine(0f, topY, sway, CY, 3f, _c[3], 0.28f * u);
                p.Line(0f, topY, sway, CY, _c[2], 0.70f * u);
                p.Line(0f, topY, sway, CY, _c[4], 0.75f * u);
                p.Line(0.4f, topY, sway + 0.4f, CY, _c[7], 0.55f * u);

                // 流里往下坠的碎珠
                for (int i = 0; i < 4; i++)
                {
                    float age = t - (0.10f + i * 0.10f);
                    if (age < 0f || age > 0.45f) continue;
                    float k = 1f - age / 0.45f;
                    float bx = sway + PxStick.HS(_seed, i, 41) * 1.4f;
                    float by = topY + (CY - topY) * (age / 0.45f);
                    p.Dot(bx, by, _c[6], 0.55f * k * u);
                }
            }

            // 2) 落地定格：脚下一圈水纹 + 上溅水花
            PxStick.Impact(p, 0f, 0f, t, LandAt, 10f, 0.5f,
                PxColor.White, _c[4], _c[3], _seed + 31, 8, 0.20f);
            PxStick.Sparks(p, 0f, 0f, t, LandAt + 0.03f, 0.50f, 10,
                -2.9f, -0.2f, 18f, 55f, 120f, _seed + 41, _drop, 0.5f, 1.2f, -1f);

            // 3) 余韵：落地水纹里几点残水，收尾渐隐
            if (t > Settle - 0.12f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(Settle, Duration, t));
                p.Dot(0f, 0f, _c[6], 0.55f * k);
                p.Dot(-0.3f, -0.3f, PxColor.White, 0.5f * k);
            }
        }
    }
}
