using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 泥影·Silt Shade（px-tech-niying）：纯特效形状层。
    /// 脚下水色一浑，整个人像沉进水底泥沙里，借一道暗色水影贴着地面滑到另一侧，身后留下一摊浑水；单位姿态由 ActorPosture 驱动。
    /// 150×96、原点 (50,74)、1.4s、30fps、自身锚点。
    /// </summary>
    public sealed class PxTechNiying : IPxEffect
    {
        public const int FrameW = 150;
        public const int FrameH = 96;
        public const int FrameOx = 50;
        public const int FrameOy = 74;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-niying", "泥影·Silt Shade",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#051226"), PxColor.Hex("#0A2548"), PxColor.Hex("#123F70"), PxColor.Hex("#1E5F9C"),
            PxColor.Hex("#3484C4"), PxColor.Hex("#63ACE0"), PxColor.Hex("#B0DCF5"), PxColor.White
        };

        private const float MurkEnd = 0.16f;
        private const float SlideEnd = 0.55f;
        private const float O0X = 0f, O0Y = 0f;
        private const float E0X = 36f, E0Y = 2f;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechNiying() : this(null, 83) { }

        public PxTechNiying(uint[] palette = null, int seed = 83)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _r = new PxMath.Rng(seed * 7 + 3);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(SlideEnd, Duration, _t);
            if (fade <= 0.02f) return;
            // 滑过的浑水摊：从起点到落点一片暗蓝湿椭圆
            p.Disc((O0X + E0X) * 0.5f, 1.2f, 14f, _c[1], 0.22f * fade);
            p.Ellipse((O0X + E0X) * 0.5f, 0.8f, 16f, 4f, _c[2], 0.14f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 浑水起沫：脚下水面先一鼓、翻起浑黑的泥影
            if (t < MurkEnd)
            {
                float k = PxMath.Smooth(0f, MurkEnd, t);
                p.Ellipse(O0X, O0Y, 8f * k, 3f * k, _c[1], 0.40f * k);
                p.Disc(O0X, O0Y - 1f, 5f * k, _c[2], 0.26f * k);
            }

            // 2) 沉影滑行：暗色泥影贴地滑向另一侧，拖着浑水尾巴
            if (t >= MurkEnd)
            {
                float u = PxMath.Smooth(MurkEnd, SlideEnd, t);
                float x = O0X + (E0X - O0X) * u;
                float y = O0Y + (E0Y - O0Y) * u;
                float fade = 1f - PxMath.Smooth(SlideEnd, Duration, t);

                // 尾巴浑水团：沿路甩出几团暗蓝泥泡
                for (int i = 0; i < 4; i++)
                {
                    float du = u - i * 0.06f;
                    if (du < 0f) continue;
                    float bx = O0X + (E0X - O0X) * du;
                    p.Disc(bx, O0Y + (E0Y - O0Y) * du + PxStick.HS(_seed, i, 41) * 2f,
                        3.4f - i * 0.5f, _c[2], 0.24f * fade * (1f - i * 0.18f));
                }

                // 主泥影：贴地一团深暗椭圆，上沿压一道亮边
                p.Ellipse(x, y, 8f, 3.2f, _c[1], 0.42f * fade);
                p.Ellipse(x, y - 0.6f, 6f, 2.4f, _c[2], 0.26f * fade);
                p.Glow(x, y - 1f, 6f, _c[3], 0.14f * fade);

                // 泥里翻上来的细泡
                for (int i = 0; i < 4; i++)
                {
                    float bx = x + PxStick.HS(_seed, i, 51) * 6f;
                    float by = y - 1f - 2f * PxStick.H(_seed, i, 52);
                    p.Dot(bx, by, _c[5], 0.40f * fade);
                }
            }

            // 3) 余韵：落点一摊浑水慢慢澄清，末段留一点暗色
            if (t > SlideEnd - 0.1f)
            {
                float k = 1f - PxMath.Smooth(SlideEnd, Duration, t);
                p.Ellipse(E0X, E0Y, 7f, 2.6f, _c[2], 0.20f * k);
                p.Dot(E0X, E0Y - 1f, _c[5], 0.40f * k);
            }
        }
    }
}
