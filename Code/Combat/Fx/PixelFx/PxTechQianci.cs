using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 潜刺·Diving Stab（px-tech-qianci）：纯特效形状层。
    /// 一枚水针沉在脚下暗水里，趁目标踏过时自下而上刺出，湿冷从脚心窜到膝盖，两缕水丝缠住脚步；单位姿态由 ActorPosture 驱动。
    /// 132×104、原点 (66,70)、1.8s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechQianci : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 104;
        public const int FrameOx = 66;
        public const int FrameOy = 70;
        public const float Duration = 1.80f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-qianci", "潜刺·Diving Stab",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#051226"), PxColor.Hex("#0A2548"), PxColor.Hex("#123F70"), PxColor.Hex("#1E5F9C"),
            PxColor.Hex("#3484C4"), PxColor.Hex("#63ACE0"), PxColor.Hex("#B0DCF5"), PxColor.White
        };

        private const float RiseAt = 0.45f;
        private const float HoldEnd = 1.50f;
        private const float JX = 0f, JY = 0f;
        private const float TopY = -16f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechQianci() : this(null, 89) { }

        public PxTechQianci(uint[] palette = null, int seed = 89)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 29 + 13;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(HoldEnd, Duration, _t);
            if (fade <= 0.02f) return;
            // 脚下鼓起的暗水洼：一团贴地湿痕
            p.Ellipse(JX, JY, 7f, 2.6f, _c[1], 0.30f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 潜伏：脚下水面微微一鼓，泥影暗水攒成一团
            if (t < RiseAt)
            {
                float k = PxMath.Smooth(0f, RiseAt, t);
                p.Ellipse(JX, JY, 5f + 3f * k, 2f + 1.2f * k, _c[1], 0.36f * k);
                p.Disc(JX, JY - 0.5f, 3.5f * k, _c[2], 0.20f * k);
                // 水面几点细碎暗流
                for (int i = 0; i < 3; i++)
                {
                    float bx = JX + PxStick.HS(_seed, i, 31) * 5f;
                    p.Dot(bx, JY + PxStick.HS(_seed, i, 32) * 1.5f, _c[4], 0.30f * k);
                }
            }

            // 2) 上刺：暗水里一枚细针自下而上蹿出，直贯脚边
            float stab = PxMath.Seg(t, RiseAt - 0.03f, RiseAt + 0.10f);
            if (t >= RiseAt - 0.03f && t < RiseAt + 0.30f)
            {
                float top = JY + (TopY - JY) * PxMath.Smooth(RiseAt - 0.03f, RiseAt + 0.10f, t);
                p.GlowLine(JX, JY, JX, top, 2f, _c[3], 0.22f * stab);
                p.Line(JX + 1f, JY, JX + 1f, top, _c[2], 0.72f * stab);
                p.Line(JX, JY, JX, top, _c[4], 0.85f * stab);
                p.Line(JX - 0.5f, JY, JX - 0.5f, top, _c[7], 0.90f * stab);
                // 针尖一点亮头
                p.Dot(JX, top, _c[6], 0.90f * stab);
            }

            // 3) 命中定格：脚边一记向上的窄小冲击帧
            PxStick.Impact(p, JX, TopY + 4f, t, RiseAt + 0.05f, 8f, 0.55f,
                PxColor.White, _c[4], _c[3], _seed + 21, 6, 0.16f);
            PxStick.Sparks(p, JX, TopY + 4f, t, RiseAt + 0.06f, 0.50f, 10,
                -1.2f, 1.2f, 18f, 60f, 110f, _seed + 31,
                new[] { _c[7], _c[6], _c[4], _c[2] }, 0.55f, 1.3f, -1f);

            // 4) 缠步：两缕水丝在脚踝边绕住，缓缓打转，直到余韵淡出
            if (t > RiseAt + 0.15f && t < HoldEnd)
            {
                float fade = 1f - PxMath.Smooth(HoldEnd, Duration, t);
                for (int s = 0; s < 2; s++)
                {
                    float side = s == 0 ? -1f : 1f;
                    float wob = 2.2f * PxMath.Noise(t * 2.6f + s * 1.9f, _seed + 41);
                    p.Line(JX + side * 2f, JY, JX + side * 2f + wob, JY - 6f, _c[5], 0.40f * fade);
                    p.Dot(JX + side * 2f + wob, JY - 6f, _c[6], 0.40f * fade);
                }
                // 针身残光：上刺后留一线竖着的细水痕
                p.Line(JX, JY, JX, TopY + 3f, _c[3], 0.30f * fade);
            }

            // 5) 余韵：末段在水洼里留一点暗蓝光
            if (t > HoldEnd - 0.15f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(HoldEnd, Duration, t));
                p.Ellipse(JX, JY, 6f, 2.2f, _c[2], 0.20f * k);
                p.Dot(JX, JY, _c[6], k);
            }
        }
    }
}
