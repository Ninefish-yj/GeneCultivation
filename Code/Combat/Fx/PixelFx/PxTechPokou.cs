using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 破口·Seep Breach（px-tech-pokou）：纯特效形状层。
    /// 脚下湿痕一滑，人从蚀雾的豁口钻出去，身后留下一片被蚀开的湿地与雾圈；单位姿态由 ActorPosture 驱动。
    /// 150×96、原点 (50,74)、1.4s、30fps、自身锚点。
    /// </summary>
    public sealed class PxTechPokou : IPxEffect
    {
        public const int FrameW = 150;
        public const int FrameH = 96;
        public const int FrameOx = 50;
        public const int FrameOy = 74;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-pokou", "破口·Seep Breach",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#080E1B"), PxColor.Hex("#0F1D36"), PxColor.Hex("#182F55"), PxColor.Hex("#264878"),
            PxColor.Hex("#3A679E"), PxColor.Hex("#5E8DC4"), PxColor.Hex("#A6C8E8"), PxColor.White
        };

        private const float BreachEnd = 0.18f;
        private const float SlideEnd = 0.50f;
        private const float O0X = 0f, O0Y = 0f;
        private const float E0X = -34f, E0Y = 2f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechPokou() : this(null, 67) { }

        public PxTechPokou(uint[] palette = null, int seed = 67)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 31 + 13;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(SlideEnd, Duration, _t);
            if (fade <= 0.02f) return;
            // 身后被蚀开的湿痕：从豁口拖到起点的一道暗蓝水线
            p.Line(O0X, O0Y + 1f, E0X, E0Y + 1f, _c[1], 0.26f * fade);
            p.Line(O0X, O0Y + 1.6f, E0X, E0Y + 1.6f, _c[2], 0.16f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 豁口：身后一团蚀雾先撕开成环，雾圈向外推开
            if (t < SlideEnd)
            {
                float u = PxMath.Smooth(0f, BreachEnd, t);
                float r = 4f + 10f * u;
                PxWaterLib.Ring(p, O0X, O0Y, r, 0.26f, 0.70f * (1f - u * 0.3f), _c,
                    new PxWaterLib.RingOpts { N = 2, Gap = 3f, Hot = true, Seed = _seed + 3 });
                p.Disc(O0X, O0Y, 6f * (1f - u * 0.4f), _c[2], 0.24f * (1f - u * 0.5f));
            }

            // 2) 滑出：身影贴地滑向另一侧，身后拖一道湿痕与速度雾丝
            if (t >= BreachEnd)
            {
                float u = PxMath.Smooth(BreachEnd, SlideEnd, t);
                float x = O0X + (E0X - O0X) * u;
                float y = O0Y + (E0Y - O0Y) * u;

                // 滑行轨迹雾丝
                for (int i = 0; i < 4; i++)
                {
                    float du = u - i * 0.06f;
                    if (du < 0f) continue;
                    float bx = O0X + (E0X - O0X) * du;
                    p.Disc(bx, O0Y + (E0Y - O0Y) * du + PxStick.HS(_seed, i, 41) * 2f,
                        3f - i * 0.4f, _c[3], 0.20f * (1f - i * 0.18f));
                }

                // 滑出时的暗影雾团：贴地一团，随位移走
                float fade = 1f - PxMath.Smooth(SlideEnd, Duration, t);
                p.Disc(x, y, 6f, _c[2], 0.30f * fade);
                p.Glow(x, y, 8f, _c[4], 0.16f * fade);
                p.Dot(x, y, _c[5], 0.70f * fade);

                // 豁口残留雾圈：滑出后留在原地慢慢散
                if (t < 1.0f)
                {
                    float k = 1f - PxMath.Smooth(SlideEnd, 1.0f, t);
                    PxWaterLib.Ring(p, O0X, O0Y, 12f, 0.26f, 0.40f * k, _c,
                        new PxWaterLib.RingOpts { N = 1, Gap = 3f, Hot = false, Seed = _seed + 7 });
                }
            }

            // 3) 余韵：末段在落点留一点湿光
            if (t > Duration - 0.15f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(SlideEnd, Duration, t));
                p.Dot(E0X, E0Y, _c[6], k);
            }
        }
    }
}
