using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 回澜·Still Water（px-tech-chenglan）：纯特效形状层。
    /// 水势静下凝成薄韧护壁：周围翻卷的波纹忽然静住，贴身处浮起一圈透明而沉的水壁，缓缓呼吸。
    /// 124×96、原点 (56,76)、2.2s、30fps、施法者自身锚点。
    /// </summary>
    public sealed class PxTechChenglan : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-chenglan", "回澜·Still Water",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "self");

        private const float RaiseEnd = 0.30f;
        private const float FadeStart = 1.80f;
        private const float CX = 0f, CY = -18f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Ripples _skin = new PxWaterLib.Ripples();
        private readonly int _seed;
        private float _t;

        public PxTechChenglan() : this(null, 83) { }

        public PxTechChenglan(uint[] palette = null, int seed = 83)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#061420"), PxColor.Hex("#0C2A3C"), PxColor.Hex("#14455C"),
                PxColor.Hex("#206380"), PxColor.Hex("#3387AA"), PxColor.Hex("#5DB0CF"),
                PxColor.Hex("#A8DDEC"), PxColor.White
            }, 8);
            _seed = seed * 13 + 5;

            // 护壁面上缓推的两圈静水纹
            _skin.Add(CX, CY, 6f, 16f, 1.60f, 1, 3.2f, 0.55f, 0.12f, 0.24f, delay: 0.50f);
            _skin.Add(CX, CY, 6f, 17f, 1.70f, 1, 3.2f, 0.45f, 0.10f, 0.22f, delay: 1.10f);
        }

        public void Update(float dt)
        {
            _t += dt;
            _skin.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float rise = PxMath.Smooth(0.08f, RaiseEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(CX, 1.2f, 13f, 2.8f, _c[0], 0.30f * rise * fade);
            _skin.Draw(p, _c, 0);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float rise = PxMath.Smooth(0.08f, RaiseEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (rise <= 0.02f)
            {
                p.Dot(CX, CY, _c[5], 0.40f);
                return;
            }

            // 静壁呼吸：起伏很轻，水壁薄而韧
            float breath = 0.35f + 0.65f * (float)Math.Sin(t * 1.6f);
            float rx = 13f + 0.9f * breath * rise;
            float ry = 20f + 0.8f * breath * rise;

            // 水壁：内层半透深蓝 → 外侧冷蓝沉边，内沿留一道暗缝
            PxStick.Ring(p, CX, CY, Math.Max(6f, rx - 1.6f), Math.Max(9f, ry - 1.4f), 1.6f,
                _c[2], 0.32f * rise * fade, 0.16f, t * 0.4f, 0);
            PxStick.Ring(p, CX, CY, rx, ry, 2.2f, _c[5], 0.80f * rise * fade, 0.10f, t * 0.6f, 0);
            PxStick.Ring(p, CX, CY, rx - 0.8f, ry - 0.7f, 1f, _c[4], 0.45f * rise * fade, 0f, 0f, 0);

            // 壁面静水高光：一道贴边的冷亮弧
            PxStick.Arc(p, CX, CY, rx - 2.6f, (float)Math.PI * 1.15f, (float)Math.PI * 1.75f,
                _c[6], 0.40f * rise * fade, 0.8f, 1f);

            // 起手翻卷平息：几缕被压下去的浪丝
            if (t < RaiseEnd + 0.30f)
            {
                float k = 1f - PxMath.Seg(t, RaiseEnd, RaiseEnd + 0.30f);
                for (int i = 0; i < 5; i++)
                {
                    float a = i * PxMath.TAU / 5f + 0.4f;
                    float bx = CX + (float)Math.Cos(a) * rx;
                    float by = CY + (float)Math.Sin(a) * ry;
                    p.Dot(bx, by, _c[3], 0.40f * k * rise * fade);
                }
            }

            // 余韵：壁面留一层未散的静水光
            if (fade <= 0.05f)
            {
                p.Dot(CX, CY, _c[5], 0.50f);
            }
        }
    }
}
