using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暗涌·卷沙（px-tech-anyong_juansha）：纯特效形状层。
    /// 四拍/母题：推流·贴地·卷偏·余涡。贴地推出一股表面看不出动静的暗流，沙石与脚步一并被卷偏；水流贴地横走，表层只起细涡。
    /// 140×96、原点 (70,60)、1.50s、30fps、落点锚点；单位姿态由 ActorPosture 驱动。
    /// </summary>
    public sealed class PxTechAnyongJuansha : IPxEffect
    {
        public const int FrameW = 140;
        public const int FrameH = 96;
        public const int FrameOx = 70;
        public const int FrameOy = 60;
        public const float Duration = 1.50f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-anyong_juansha", "暗涌·卷沙·Undercurrent: Drag Sand",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float PushEnd = 0.55f;
        private const float Settle = 1.05f;
        private const float SX = -46f, SY = 0f;
        private const float TX = 36f, TY = 0f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechAnyongJuansha() : this(null, 214) { }

        public PxTechAnyongJuansha(uint[] palette = null, int seed = 214)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            if (_t < PushEnd) return;
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            p.Ellipse(TX, 1f, 10f, 2.6f, _c[1], 0.24f * fade);
            PxWaterLib.Ring(p, TX, 0f, 6f + 5f * PxMath.Smooth(0f, Settle, _t - PushEnd), 0.26f, 0.35f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 5 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float u = PxMath.Seg(t, 0.08f, PushEnd);
            float fade = 1f - PxMath.Smooth(Settle, Duration, t);

            // 1) 贴地暗流：一道贴地横走的深水带，表面平静、底下翻卷
            float head = SX + (TX - SX) * u;
            for (int i = 0; i <= 10; i++)
            {
                float v = i / 10f;
                float x = SX + (head - SX) * v;
                float wave = (float)Math.Sin(v * 6.0f - t * 5f) * 1.5f;
                p.Dot(x, SY + wave, v > 0.7f ? _c[4] : _c[2], 0.85f * fade);
                p.Dot(x, SY + 1.5f, _c[1], 0.50f * fade);
            }

            // 2) 卷偏：落点被暗流带起的沙石状小水点，斜向卷开
            if (u > 0.8f)
            {
                float k = (u - 0.8f) / 0.2f;
                PxStick.Sparks(p, TX, TY, t, PushEnd, 0.45f, 12,
                    0.4f, -0.5f, 18f, 95f, 115f, _seed + 31,
                    new[] { _c[7], _c[6], _c[4], _c[2] }, 0.40f, 1.1f, 1f);
                p.Dot(TX, TY, _c[5], 0.50f * k * fade);
            }

            // 3) 沿途表层细涡
            for (int i = 0; i < 3; i++)
            {
                float v = 0.25f + i * 0.25f;
                float bx = SX + (TX - SX) * v * u;
                p.Circle(bx, SY, 1.1f, _c[3], 0.30f * fade);
            }
        }
    }
}
