using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 引渠·Draw the Channel（px-tech-yinqu）：纯特效形状层。
    /// 指处一带的地气被引成一道水路，浅浅水渠凭空划出，末端缠上目标脚踝；走得越急，被拖得越沉。
    /// 132×100、原点 (96,72)、1.8s、30fps、目标锚点。
    /// </summary>
    public sealed class PxTechYinqu : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 100;
        public const int FrameOx = 96;
        public const int FrameOy = 72;
        public const float Duration = 1.80f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yinqu", "引渠·Draw the Channel",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float DrawEnd = 0.60f;
        private const float FadeStart = 1.50f;
        private const float SX = 10f, SY = -2f;
        private const float TX = -14f, TY = -4f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechYinqu() : this(null, 89) { }

        public PxTechYinqu(uint[] palette = null, int seed = 89)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#05131E"), PxColor.Hex("#0A2638"), PxColor.Hex("#123F5A"), PxColor.Hex("#1F5C82"),
                PxColor.Hex("#3683AC"), PxColor.Hex("#63ADD0"), PxColor.Hex("#A9DCEF"), PxColor.White
            }, 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        // 蜿蜒水渠路径：横向从自身脚边到目标脚踝，纵向走一道浅 S 弯
        private void Path(float u, out float x, out float y)
        {
            x = SX + (TX - SX) * u;
            y = SY + (TY - SY) * u + (float)Math.Sin(u * (float)Math.PI * 2f) * 2.4f * (1f - u);
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f) return;
            // 留在地面的水渠浅痕
            for (int d = 0; d <= 8; d++)
            {
                Path(d / 9f, out float x0, out float y0);
                Path((d + 1) / 9f, out float x1, out float y1);
                p.Line(x0, y0 + 1.6f, x1, y1 + 1.6f, _c[1], 0.24f * fade);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float draw = PxMath.Smooth(0.10f, DrawEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);

            // 1) 划渠：水路一段段蜿蜒划到目标脚边
            int segs = 9;
            for (int d = 0; d < segs; d++)
            {
                float u0 = d / (float)segs;
                float u1 = (d + 1) / (float)segs;
                if (u1 > draw) break;
                Path(u0, out float x0, out float y0);
                Path(u1, out float x1, out float y1);
                p.Line(x0, y0, x1, y1, _c[3], 0.70f * fade);
                p.Line(x0, y0 - 0.5f, x1, y1 - 0.5f, _c[5], 0.55f * fade);
            }

            // 2) 缠足：水线在目标脚踝绕一小圈，脉动收紧
            if (draw > 0.7f)
            {
                float k = (draw - 0.7f) / 0.3f;
                float pulse = 0.6f + 0.4f * (float)Math.Sin(t * 3.0f);
                float rx = 7f - 1.2f * (1f - k);
                PxStick.Ring(p, TX, TY, rx, 2.6f, 1.6f, _c[4], 0.55f * k * pulse * fade, 0f, 0f, 0);
                PxStick.Ring(p, TX, TY, rx - 0.8f, 2.2f, 1f, _c[6], 0.40f * k * pulse * fade, 0f, 0f, 0);
                p.Dot(TX, TY, PxColor.White, 0.5f * k * fade);
            }

            // 渠里几点流走的碎光
            for (int i = 0; i < 5; i++)
            {
                float u = PxMath.Seg(t, 0.20f, DrawEnd) * PxStick.H(_seed, i, 91);
                Path(u, out float bx, out float by);
                p.Dot(bx, by, _c[6], 0.35f * fade);
            }

            // 收尾：脚踝留一点湿光
            if (fade <= 0.05f) p.Dot(TX, TY, _c[5], 0.5f);
        }
    }
}
