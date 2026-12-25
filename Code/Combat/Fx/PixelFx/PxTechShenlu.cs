using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 渗漉·Seep Through（px-tech-shenlu）：纯特效形状层。
    /// 一缕细得几乎看不见的湿线渗过缝隙贯到目标，穿过后身上才慢慢洇开一片暗色；单位姿态由 ActorPosture 驱动。
    /// 136×96、原点 (68,54)、1.3s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechShenlu : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 96;
        public const int FrameOx = 68;
        public const int FrameOy = 54;
        public const float Duration = 1.30f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-shenlu", "渗漉·Seep Through",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#080E1B"), PxColor.Hex("#0F1D36"), PxColor.Hex("#182F55"), PxColor.Hex("#264878"),
            PxColor.Hex("#3A679E"), PxColor.Hex("#5E8DC4"), PxColor.Hex("#A6C8E8"), PxColor.White
        };

        private const float StringIn = 0.18f;
        private const float PierceAt = 0.30f;
        private const float SeepEnd = 0.85f;
        private const float SX = -10f, SY = -2f;
        private const float TX = -26f, TY = -4f;
        private const float LX = -50f, LY = -4f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechShenlu() : this(null, 59) { }

        public PxTechShenlu(uint[] palette = null, int seed = 59)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 29 + 13;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(SeepEnd, Duration, _t);
            if (fade <= 0.02f) return;
            // 洇开的暗痕：落点一片慢慢晕大的湿斑
            float u = PxMath.Smooth(PierceAt, SeepEnd, _t);
            p.Disc(TX, TY + 1f, 5f + 7f * u, _c[1], 0.30f * fade);
            p.Disc(TX, TY, 3f + 4f * u, _c[2], 0.18f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 抿线：指端一缕细水先收紧成线
            if (t < StringIn)
            {
                float k = PxMath.Smooth(0f, StringIn, t);
                p.Line(SX, SY, SX - 4f * k, SY, _c[5], 0.80f);
                p.Dot(SX, SY, _c[6], 0.9f * k);
                p.Glow(SX, SY, 4f, _c[4], 0.22f * k);
            }

            // 2) 贯线：湿线一线拉满，四层由暗到白，细而沉
            if (t >= StringIn && t < PierceAt + 0.25f)
            {
                float pierce = PxMath.Seg(t, PierceAt - 0.04f, PierceAt + 0.10f);
                p.GlowLine(SX, SY, LX, LY, 2.5f, _c[3], 0.22f * pierce);
                p.Line(SX, SY + 1.2f, LX, LY + 1.2f, _c[2], 0.70f * pierce);
                p.Line(SX, SY, LX, LY, _c[3], 0.82f * pierce);
                p.Line(SX, SY - 0.5f, LX, LY - 0.5f, _c[5], 0.88f * pierce);
                // 线身沿途几点残水
                for (int d = 0; d < 4; d++)
                {
                    float u = (d + 1) / 5f;
                    p.Dot(SX + (LX - SX) * u, SY + (LY - SY) * u + PxStick.HS(_seed, d, 41) * 1f,
                        _c[4], 0.45f * pierce);
                }
            }

            // 3) 命中定格：落点一记窄小冲击帧
            PxStick.Impact(p, TX, TY, t, PierceAt, 8f, 0.5f,
                PxColor.White, _c[4], _c[3], _seed + 21, 6, 0.16f);

            // 4) 残线：贯入后梢头留一线残水到渐隐
            if (t > PierceAt + 0.10f && t < SeepEnd)
            {
                float k = 1f - PxMath.Smooth(PierceAt + 0.10f, SeepEnd, t);
                p.Line(TX - 14f, TY, TX, TY, _c[3], 0.35f * k);
                p.Line(TX - 9f, TY - 0.5f, TX, TY - 0.5f, _c[6], 0.40f * k);
            }

            // 5) 余韵：末段留一点未干的湿点
            if (t > SeepEnd - 0.15f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(SeepEnd, Duration, t));
                p.Dot(TX, TY, _c[6], k);
                p.Dot(TX - 0.3f, TY - 0.3f, PxColor.White, 0.5f * k);
            }
        }
    }
}
