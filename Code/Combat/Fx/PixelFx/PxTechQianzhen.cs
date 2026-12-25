using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 潜针·Drowning Needle（px-tech-qianzhen）：纯特效形状层。
    /// 一线极细的水刃贴着水面潜射贯入，窄而沉，穿过后留下一道未干的水线与几粒坠滴；单位姿态由 ActorPosture 驱动。
    /// 128×96、原点 (104,30)、1.2s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechQianzhen : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 96;
        public const int FrameOx = 104;
        public const int FrameOy = 30;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-qianzhen", "潜针·Drowning Needle",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float DrawBackAt = 0.12f;
        private const float PierceAt = 0.30f;
        private const float SeepEnd = 0.85f;
        private const float HX = -8f, HY = -8f;
        private const float LX = -50f, LY = -6f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechQianzhen() : this(null, 23) { }

        public PxTechQianzhen(uint[] palette = null, int seed = 23)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 31 + 13;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(SeepEnd, Duration, _t);
            // 未干的水线：贯入后留在地面的一道暗蓝湿痕
            p.Line(HX, HY + 2f, LX, LY + 2f, _c[1], 0.30f * fade);
            p.Line(HX, HY + 2.6f, LX, LY + 2.6f, _c[2], 0.20f * fade);
            PxWaterLib.Ring(p, LX, LY + 1f, 5f, 0.26f, 0.5f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Hot = false, Seed = _seed + 5 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 蓄针：指端一线细水先抿紧，成一枚短针
            if (t < DrawBackAt)
            {
                float k = PxMath.Smooth(0f, DrawBackAt, t);
                p.Line(HX, HY, HX + 5f * k, HY, _c[5], 0.85f);
                p.Dot(HX, HY, _c[6], 0.9f * k);
                p.Glow(HX, HY, 5f, _c[4], 0.25f * k);
            }

            // 2) 贯入：整道水刃一线拉满，白芯透两侧暗蓝边
            float pierce = PxMath.Seg(t, PierceAt - 0.04f, PierceAt + 0.10f);
            if (t >= DrawBackAt && t < PierceAt + 0.30f)
            {
                // 刃身四层：外缘暗蓝 → 中段蓝 → 亮蓝 → 白芯
                p.GlowLine(HX, HY, LX, LY, 3f, _c[3], 0.30f * pierce);
                p.Line(HX, HY + 1.5f, LX, LY + 1.5f, _c[2], 0.75f * pierce);
                p.Line(HX, HY + 1f, LX, LY + 1f, _c[3], 0.85f * pierce);
                p.Line(HX, HY, LX, LY, _c[4], 0.90f * pierce);
                p.Line(HX, HY - 0.6f, LX, LY - 0.6f, _c[7], 0.95f * pierce);
                // 刃身沿途几点残水
                for (int d = 0; d < 5; d++)
                {
                    float u = (d + 1) / 6f;
                    float bx = HX + (LX - HX) * u;
                    float by = HY + (LY - HY) * u + PxStick.HS(_seed, d, 41) * 1.2f;
                    p.Dot(bx, by, _c[5], 0.55f * pierce);
                }
                // 贯入点头珠
                PxWaterLib.Bead(p, LX, LY, -120f, 0f, 3, _c, pierce);
            }

            // 3) 命中定格：窄小的冲击帧，只在落点一处
            PxStick.Impact(p, LX, LY, t, PierceAt, 10f, 0.5f,
                PxColor.White, _c[4], _c[3], _seed + 21, 7, 0.18f);

            // 4) 残刃：贯入后梢头一线残水留到渐隐
            if (t > PierceAt + 0.10f && t < SeepEnd)
            {
                float k = 1f - PxMath.Smooth(PierceAt + 0.10f, SeepEnd, t);
                p.Line(LX - 18f, LY, LX, LY, _c[3], 0.40f * k);
                p.Line(LX - 12f, LY - 0.5f, LX, LY - 0.5f, _c[6], 0.45f * k);
            }

            // 5) 坠滴：贯入后落点几粒水珠往下坠
            PxStick.Sparks(p, LX, LY, t, PierceAt + 0.05f, 0.50f, 10,
                -2.6f, -0.5f, 18f, 55f, 150f, _seed + 31, _drop, 0.5f, 1.3f, -1f);

            // 5) 余韵：末段留一粒未干的水珠（保底到末帧非空）
            if (t > SeepEnd - 0.15f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(SeepEnd, Duration, t));
                p.Dot(LX, LY, _c[6], k);
                p.Dot(LX - 0.3f, LY - 0.3f, PxColor.White, 0.5f * k);
            }
        }
    }
}
