using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 泉眼·引溪（px-tech-quanyan_yinxi）：纯特效形状层。
    /// 四拍/母题：引线→滑移→落脚→余纹。脚下湿痕一引，一道细泉顺地势滑开，人踏着水线横移半步，落地只剩一圈水纹。
    /// 132×104、原点 (66,72)、1.30s、30fps、自身锚点；单位姿态由 ActorPosture 驱动。
    /// </summary>
    public sealed class PxTechQuanyanYinxi : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 104;
        public const int FrameOx = 66;
        public const int FrameOy = 72;
        public const float Duration = 1.30f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-quanyan_yinxi", "泉眼·引溪·Spring Eye: Beckon Brook",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float DashEnd = 0.45f;
        private const float FadeStart = 0.90f;
        private const float CX = 0f, CY = -12f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechQuanyanYinxi() : this(null, 203) { }

        public PxTechQuanyanYinxi(uint[] palette = null, int seed = 203)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 落脚处一圈打转的细水纹，湿痕随横移方向拉长
            float u = PxMath.Smooth(0.15f, DashEnd, _t);
            p.Ellipse(CX, 1.2f, 10f + 4f * u, 2.6f, _c[1], 0.26f * fade);
            PxWaterLib.Ring(p, CX + 14f * u, 0.6f, 5f + 6f * u, 0.24f, 0.50f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 4 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float dash = PxMath.Seg(t, 0.08f, DashEnd);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.45f);
                return;
            }

            // 1) 引线：脚下一点湿痕先聚亮
            float gather = PxMath.Smooth(0f, 0.15f, t);
            p.Glow(CX, CY, 5f * gather, _c[4], 0.30f * gather * fade);

            // 2) 滑移：一道细泉贴地向 +x 滑开，水线拖尾由粗转细
            float x = CX + 26f * dash;
            p.Line(CX - 4f, CY, x, CY, _c[2], 0.55f * fade);
            p.Line(CX, CY - 1f, x, CY - 1f, _c[5], 0.80f * (1f - 0.3f * dash) * fade);
            PxWaterLib.Bead(p, x, CY, 150f, 0f, 2, _c, 0.9f * fade);

            // 3) 身后几点被水线带起的小水珠
            for (int i = 0; i < 3; i++)
            {
                float du = dash - i * 0.08f;
                if (du < 0f) continue;
                float bx = CX + 26f * du;
                p.Dot(bx, CY - 2f - 2f * PxStick.HS(_seed, i, 81), _c[6], 0.45f * (1f - i * 0.22f) * fade);
            }
        }
    }
}
