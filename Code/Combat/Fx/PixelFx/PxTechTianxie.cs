using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 倾潮·Sky Pour（px-tech-tianxie）：纯特效形状层。
    /// 头顶开隙大水直泻：一道亮白水线从半空直落下来，砸在落点炸开一圈水雾与上喷飞沫。
    /// 140×110、原点 (70,84)、1.3s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechTianxie : IPxEffect
    {
        public const int FrameW = 140;
        public const int FrameH = 110;
        public const int FrameOx = 70;
        public const int FrameOy = 84;
        public const float Duration = 1.30f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-tianxie", "倾潮·Sky Pour",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float GapAt = 0.15f;
        private const float SlamAt = 0.70f;
        private const float FadeStart = 0.90f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechTianxie() : this(null, 61) { }

        public PxTechTianxie(uint[] palette = null, int seed = 61)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#04101C"), PxColor.Hex("#0A2238"), PxColor.Hex("#123A5A"),
                PxColor.Hex("#1C5680"), PxColor.Hex("#2A76A8"), PxColor.Hex("#4C9ECB"),
                PxColor.Hex("#9AD3EC"), PxColor.White
            }, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 29 + 13;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Disc(0f, 1.2f, 9f, _c[1], 0.28f * fade);
            PxWaterLib.Ring(p, 0f, 0f, 8f + 8f * PxMath.Smooth(SlamAt, FadeStart, _t),
                0.24f, 0.45f * fade, _c, new PxWaterLib.RingOpts { N = 1, Hot = true, Seed = _seed + 4 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[6], 0.45f);
                return;
            }

            // 起手：头顶开隙，一团亮缝压在幕顶
            float gap = PxMath.Smooth(0f, GapAt, t);
            p.Glow(0f, -46f, 10f, _c[5], 0.35f * gap);
            p.Dot(0f, -46f, _c[7], 0.80f * gap);

            // 主体：亮白水柱自天顶直泻落点
            if (t < SlamAt + 0.08f)
            {
                float pour = PxMath.Seg(t, GapAt, SlamAt);
                const float topY = -48f;
                const float shaftH = 48f;
                float halfW = 2.4f + 1.6f * pour;
                p.Rect(-halfW - 1.5f, topY, (halfW + 1.5f) * 2f, shaftH, _c[3], 0.30f * pour);
                p.Rect(-halfW, topY, halfW * 2f, shaftH, _c[4], 0.85f * pour);
                p.Rect(-1.2f, topY, 2.4f, shaftH, _c[5], 0.95f * pour);
                p.Rect(-0.6f, topY, 1.2f, shaftH, _c[7], 0.95f * pour);
                // 柱身沿途几点溅亮
                for (int i = 0; i < 4; i++)
                {
                    float y = topY + (0f - topY) * (i + 1) / 5f;
                    p.Dot(PxStick.HS(_seed, i, 31) * 1.2f, y, _c[5], 0.55f * pour);
                }
            }

            // 命中定帧：落点白闪 + 上扇形水雾
            PxStick.Impact(p, 0f, 0f, t, SlamAt, 14f, 0.50f,
                PxColor.White, _c[4], _c[3], _seed + 41, 8, 0.20f);
            PxStick.Sparks(p, 0f, 0f, t, SlamAt + 0.03f, 0.55f, 18,
                -2.9f, -0.25f, 20f, 85f, 140f, _seed + 51, _drop, 0.55f, 1.3f, -1f);

            // 余韵：散开的水雾团缓缓上浮
            if (t > SlamAt)
            {
                float k = 1f - PxMath.Smooth(SlamAt, FadeStart, t);
                for (int i = 0; i < 5; i++)
                {
                    float bx = PxStick.HS(_seed, i, 61) * 9f;
                    float by = -4f - 6f * PxStick.H(_seed, i, 62);
                    p.Circle(bx, by, 1.2f + 1.4f * k, _c[5], 0.40f * k * fade);
                }
                p.Dot(0f, 0f, _c[7], 0.60f * fade);
            }
        }
    }
}
