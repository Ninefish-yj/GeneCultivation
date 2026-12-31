using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 深潭·沉脚（px-tech-shentan_chenjiao）：纯特效形状层。
    /// 四拍/母题：地陷·漫潭·缠足·余溺。脚下地面微陷，一层不见底的潭水漫出，像被水草缠住脚踝，暗蓝水膜沿脚边合拢。
    /// 150×104、原点 (75,78)、1.80s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechShentanChenjiao : IPxEffect
    {
        public const int FrameW = 150;
        public const int FrameH = 104;
        public const int FrameOx = 75;
        public const int FrameOy = 78;
        public const float Duration = 1.80f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-shentan_chenjiao", "深潭·沉脚·Deep Pool: Sunken Feet",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float RiseEnd = 0.60f;
        private const float FadeStart = 1.40f;
        private const float CX = 0f, CY = 0f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechShentanChenjiao() : this(null, 210) { }

        public PxTechShentanChenjiao(uint[] palette = null, int seed = 210)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 19 + 7;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float rise = PxMath.Smooth(0.10f, RiseEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);

            // 漫出的潭水：一圈幽暗深水，沿脚边合围
            p.Disc(CX, CY, 9f + 9f * rise, _c[0], 0.34f * fade);
            p.Ellipse(CX, CY, 11f + 8f * rise, 3.2f, _c[1], 0.28f * fade);

            // 缠足水草状暗蓝条：从两侧绕上脚踝
            for (int i = 0; i < 4; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float v = i / 4f;
                float x = CX + side * (3f + 6f * v * rise);
                p.Line(x, CY + 1.5f, x - side * 1.5f * rise, CY - 3f * rise * (1f - v),
                    _c[2], 0.50f * fade);
            }
        }

        public void Draw(PxPainter p)
        {
            float rise = PxMath.Smooth(0.10f, RiseEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 潭面暗涡：一圈缓转的浅水纹
            PxWaterLib.Ring(p, CX, CY, 6f + 4f * rise, 0.30f, 0.40f * fade, _c,
                new PxWaterLib.RingOpts { N = 2, Gap = 3f, Seed = _seed + 4 });

            // 水中上浮的深暗气泡
            for (int i = 0; i < 4; i++)
            {
                float age = (_t + i * 0.35f) % 1.0f;
                float bx = CX + PxStick.HS(_seed, i, 83) * 7f;
                float by = CY - age * 4f;
                p.Circle(bx, by, 0.9f, _c[3], 0.30f * (1f - age) * fade);
            }

            p.Glow(CX, CY, 6f, _c[2], 0.16f * rise * fade);
        }
    }
}
