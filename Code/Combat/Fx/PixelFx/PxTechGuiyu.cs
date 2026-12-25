using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 归墟·Return to the Deep（px-tech-guiyu）：纯特效形状层。
    /// 四周水流齐齐汇向渊心，径向水脉被卷入深潭；随后渊心一汪回整的水光浮起，涟漪重新向外铺开。单位姿态由 ActorPosture 驱动。
    /// 176×120、原点 (88,88)、2.6s、30fps、落点地面锚点。
    /// </summary>
    public sealed class PxTechGuiyu : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 120;
        public const int FrameOx = 88;
        public const int FrameOy = 88;
        public const float Duration = 2.60f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-guiyu", "归墟·Return to the Deep",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float ConvergeEnd = 1.40f;
        private const float RestoreEnd = 2.00f;
        private const float FadeStart = 2.20f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _rings = new PxWaterLib.Ripples();
        private readonly int _seed;
        private float _t;

        public PxTechGuiyu() : this(null, 47) { }

        public PxTechGuiyu(uint[] palette = null, int seed = 47)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 29 + 13;
            // 回整段向外铺开的两圈涟漪
            _rings.Add(0f, 0f, 4f, 26f, 1.10f, 2, 3.4f, 0.85f, 0.18f, 0.30f, delay: 1.45f);
            _rings.Add(0f, 0f, 4f, 32f, 1.20f, 2, 3.8f, 0.80f, 0.16f, 0.28f, delay: 1.75f);
        }

        public void Update(float dt)
        {
            _t += dt;
            _rings.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Disc(0f, 1.4f, 22f, _c[1], 0.28f * fade);
            p.Ellipse(0f, 0.8f, 24f, 6f, _c[2], 0.16f * fade);
            _rings.Draw(p, _c, 0);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);

            // 渊心：先沉成一团深潭，回整时潭心透出亮水光
            float depth = PxMath.Smooth(0.15f, ConvergeEnd, t);
            p.Disc(0f, 0f, 7f + 3f * depth, _c[0], 0.80f * fade);
            p.Circle(0f, 0f, 5.5f, _c[1], 0.55f * fade);

            // 1) 汇流：径向水脉一圈圈卷向渊心
            if (t < ConvergeEnd + 0.15f)
            {
                float u = PxMath.Seg(t, 0.20f, ConvergeEnd);
                for (int i = 0; i < 14; i++)
                {
                    float a = i * (float)Math.PI * 2f / 14f + 0.2f * t;
                    float rrOuter = 12f + 16f * PxStick.H(_seed, i, 71);
                    float rrInner = 5f + 4f * (1f - u);
                    float len = (rrOuter - rrInner) * (0.55f + 0.45f * u);
                    float x0 = (float)Math.Cos(a) * rrOuter;
                    float y0 = (float)Math.Sin(a) * rrOuter * 0.26f;
                    float x1 = (float)Math.Cos(a) * (rrOuter - len);
                    float y1 = (float)Math.Sin(a) * (rrOuter - len) * 0.26f;
                    float ph = PxMath.Noise(t * 3.2f + i * 1.1f, _seed + 72);
                    p.Line(x0, y0, x1, y1, ph > 0.2f ? _c[5] : _c[3], 0.55f * u * fade);
                }
            }

            // 2) 卷入的水泡：外围几颗被扫进渊心
            for (int i = 0; i < 8; i++)
            {
                float age = t - (0.30f + i * 0.09f);
                if (age < 0f || age > 1.0f) continue;
                float k = 1f - age / 1.0f;
                float a = i * (float)Math.PI * 2f / 8f + 0.4f;
                float rr = 18f * (1f - age) + 4f;
                float bx = (float)Math.Cos(a) * rr;
                float by = (float)Math.Sin(a) * rr * 0.26f;
                p.Circle(bx, by, 1.1f, _c[5], 0.5f * k * fade);
            }

            // 3) 回整：潭心浮起一汪亮水光，涟漪向外
            float restore = PxMath.Seg(t, ConvergeEnd, RestoreEnd);
            if (restore > 0.02f)
            {
                p.Glow(0f, 0f, 10f + 8f * restore, _c[5], 0.30f * restore * fade);
                p.Dot(0f, 0f, PxColor.White, 0.85f * restore * fade);
                for (int i = 0; i < 6; i++)
                {
                    float a = i * (float)Math.PI * 2f / 6f;
                    float bx = (float)Math.Cos(a) * 6f * restore;
                    float by = (float)Math.Sin(a) * 1.8f * restore;
                    p.Dot(bx, by, _c[6], 0.6f * restore * fade);
                }
            }

            // 4) 收尾：渊心留一点未散的水光
            if (t > FadeStart)
            {
                p.Dot(0f, 0f, _c[5], 0.5f * fade);
            }
        }
    }
}
