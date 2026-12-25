using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 点露·Dew Point（px-tech-yinlu）：纯特效形状层。
    /// 指端凝露成珠、脱手成细针射向落点，落点溅开浅水痕与一圈贴地波纹；单位姿态由 ActorPosture 驱动，本层不画自绘剪影。
    /// 136×64、原点 (112,30)、1.2s、30fps、贴地单发（落点锚点）。
    /// </summary>
    public sealed class PxTechYinlu : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 96;
        public const int FrameOx = 112;
        public const int FrameOy = 30;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yinlu", "点露·Dew Point",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Condense = 0.18f;
        private const float LandAt = 0.58f;
        private const float Settle = 0.90f;
        private const float HX = -8f, HY = -9f;
        private const float LX = -52f, LY = -6f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechYinlu() : this(null, 5) { }

        public PxTechYinlu(uint[] palette = null, int seed = 5)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 29 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            // 落点贴地余波：落地后一圈浅波纹慢慢摊开，收尾留一道湿痕
            if (_t < LandAt) return;
            float u = PxMath.Smooth(0f, Settle, _t - LandAt);
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            float r = 4f + 14f * u;
            PxWaterLib.Ring(p, LX, 0f, r, 0.26f, 0.85f * fade, _c, new PxWaterLib.RingOpts
            {
                N = 2, Gap = 3f, Hot = true, Seed = _seed + 7
            });
            p.Disc(LX, 0.6f, 5f + 4f * u, _c[2], 0.10f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, LandAt, 0.16f, 1.8f, _seed + 21, out float shx, out float shy);

            // 1) 凝露：指端一粒凉露先聚起来，鼓胀透亮
            if (t < Condense)
            {
                float k = PxMath.Smooth(0f, Condense, t);
                p.Glow(HX, HY, 5f + 5f * k, _c[4], 0.35f * k);
                p.Circle(HX, HY, 1.2f + 1.6f * k, _c[6], 0.9f * k);
                p.Dot(HX - 0.3f, HY - 0.3f, PxColor.White, k);
            }

            // 2) 射针：露珠脱手成一线细水针，沿 -x 方向贯穿到落点
            if (t >= Condense && t < LandAt + 0.05f)
            {
                float u = PxMath.Clamp((t - Condense) / (LandAt - Condense));
                float ease = PxMath.OutQuad(u);
                float x = HX + (LX - HX) * ease;
                float y = HY + (LY - HY) * ease;

                // 身后速度细线
                PxStick.SpeedLines(p, x + 6f, y + 1f, -1f, 0f, 18f, 5f, 5,
                    _seed + 31, _c[4], 0.55f * (1f - u));

                // 针身：尾迹水线 + 头部圆珠
                p.Line(x + 12f, y, x, y, _c[3], 0.85f);
                p.Line(x + 7f, y - 1f, x, y, _c[5], 0.9f);
                PxWaterLib.Bead(p, x, y, -160f, 0f, 3, _c, 1f);
            }

            // 3) 落点命中定格：白闪锯齿 + 上扇形溅起的水珠
            PxStick.Impact(p, LX + shx, LY + shy, t, LandAt, 13f, 0.55f,
                PxColor.White, _c[4], _c[3], _seed + 41, 8, 0.20f);
            PxStick.Sparks(p, LX, LY, t, LandAt + 0.03f, 0.55f, 16,
                -2.9f, -0.35f, 28f, 95f, 130f, _seed + 51, _drop, 0.55f, 1.3f, -1f);

            // 4) 余韵：落点一两颗悬而未落的水珠，收尾渐隐
            if (t > Settle - 0.1f)
            {
                float k = 1f - PxMath.Smooth(Settle, Duration, t);
                for (int i = 0; i < 3; i++)
                {
                    float bx = LX + (PxStick.HS(_seed, i, 61) * 9f);
                    float by = LY - 3f - 5f * PxStick.H(_seed, i, 62)
                               + 6f * PxMath.Noise(t * 3f + i * 1.7f, _seed + 63);
                    p.Dot(bx, by, _c[6], 0.6f * k);
                }
                p.Dot(LX, LY, PxColor.White, 0.7f * k);
            }
        }
    }
}
