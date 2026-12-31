using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 江潮·拍岸（px-tech-jiangchao_paiang）：纯特效形状层。
    /// 四拍/母题：立潮→拍岸→溅沫→软痕。一条江的潮头立起来拍在岸上，落点被推退，地面拍得又软又滑；浪峰翻白沫。
    /// 150×104、原点 (75,64)、1.60s、30fps、落点锚点；单位姿态由 ActorPosture 驱动。
    /// </summary>
    public sealed class PxTechJiangchaoPaiang : IPxEffect
    {
        public const int FrameW = 150;
        public const int FrameH = 104;
        public const int FrameOx = 75;
        public const int FrameOy = 64;
        public const float Duration = 1.60f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-jiangchao_paiang", "江潮·拍岸·River Tide: Breach Wave",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float RiseEnd = 0.35f;
        private const float CrashAt = 0.55f;
        private const float Settle = 1.10f;
        private const float TX = 0f, TY = -10f;

        private readonly uint[] _c;
        private readonly uint[] _foam;
        private readonly int _seed;
        private float _t;

        public PxTechJiangchaoPaiang() : this(null, 217) { }

        public PxTechJiangchaoPaiang(uint[] palette = null, int seed = 217)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _foam = new[] { _c[7], _c[6], _c[5], _c[4] };
            _seed = seed * 23 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            if (_t < CrashAt) return;
            float u = PxMath.Smooth(0f, Settle, _t - CrashAt);
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            // 拍软的地面：一汪漫开的浅水
            p.Ellipse(TX, 1.2f, 12f + 6f * u, 3.0f, _c[1], 0.26f * fade);
            PxWaterLib.Ring(p, TX, 0f, 7f + 9f * u, 0.26f, 0.40f * fade, _c,
                new PxWaterLib.RingOpts { N = 2, Gap = 3.4f, Seed = _seed + 5 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 立潮：一道潮头从落点右侧立起，水峰翻卷
            if (t < CrashAt)
            {
                float k = PxMath.Smooth(0.05f, RiseEnd, t);
                p.Dot(TX + 6f, TY, _c[5], 0.90f);
                float peak = 10f * k;
                p.Line(TX + 6f, TY + 4f, TX + 6f, TY - peak, _c[3], 0.80f);
                p.Line(TX + 3f, TY + 4f, TX + 3f, TY - peak * 0.8f, _c[5], 0.70f);
                p.Circle(TX + 6f, TY - peak, 2.0f, _c[6], 0.70f * k);
                p.Dot(TX + 6f, TY - peak - 1f, PxColor.White, 0.60f * k);
            }

            // 2) 拍岸：潮头砸落，溅起扇形白沫
            PxStick.Impact(p, TX, TY, t, CrashAt, 14f, 0.55f,
                PxColor.White, _c[5], _c[3], _seed + 41, 9, 0.20f);
            PxStick.Sparks(p, TX, TY, t, CrashAt + 0.03f, 0.55f, 16,
                2.6f, -0.4f, 30f, 95f, 130f, _seed + 51, _foam, 0.50f, 1.3f, 1f);

            // 3) 拍岸后水面余沫：几颗打转的白泡
            if (t > Settle - 0.15f)
            {
                float k = 1f - PxMath.Smooth(Settle, Duration, t);
                for (int i = 0; i < 4; i++)
                {
                    float bx = TX + PxStick.HS(_seed, i, 82) * 9f;
                    p.Circle(bx, TY + 2f, 1.1f, _c[6], 0.45f * k);
                }
            }
        }
    }
}
