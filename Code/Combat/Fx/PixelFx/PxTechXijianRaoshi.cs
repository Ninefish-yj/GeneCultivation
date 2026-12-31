using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 细涧·绕石（px-tech-xijian_raoshi）：纯特效形状层。
    /// 四拍/母题：游涧→绕拐→扫踝→残痕。一条细涧贴地游出，遇石便拐，从侧后绕过去扫在脚踝上，涧身带微波。
    /// 140×96、原点 (70,58)、1.40s、30fps、落点锚点；单位姿态由 ActorPosture 驱动。
    /// </summary>
    public sealed class PxTechXijianRaoshi : IPxEffect
    {
        public const int FrameW = 140;
        public const int FrameH = 96;
        public const int FrameOx = 70;
        public const int FrameOy = 58;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xijian_raoshi", "细涧·绕石·Thin Runnel: Round Stone",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float SwimEnd = 0.66f;
        private const float Settle = 1.05f;
        private const float SX = -44f, SY = -4f;
        private const float TX = 34f, TY = -4f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechXijianRaoshi() : this(null, 205) { }

        public PxTechXijianRaoshi(uint[] palette = null, int seed = 205)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            // 贴地涧痕：落点一小片湿水印
            if (_t < SwimEnd) return;
            float u = PxMath.Smooth(0f, Settle, _t - SwimEnd);
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            p.Disc(TX, 0.8f, 5f + 4f * u, _c[2], 0.12f * fade);
            PxWaterLib.Ring(p, TX, 0f, 5f + 8f * u, 0.26f, 0.45f * fade, _c,
                new PxWaterLib.RingOpts { N = 1, Gap = 3f, Seed = _seed + 7 });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float u = PxMath.Seg(t, 0.10f, SwimEnd);
            float fade = 1f - PxMath.Smooth(Settle, Duration, t);

            // 1) 游涧：贴地一条 S 形细流，从起点蜿蜒到落点
            float head = SX + (TX - SX) * u;
            for (int i = 0; i <= 8; i++)
            {
                float v = i / 8f;
                float x = SX + (head - SX) * v;
                float wave = (float)Math.Sin(v * 5.0f + t * 6f) * 1.8f * (1f - 0.4f * v);
                float y = SY + (TY - SY) * v + wave;
                p.Dot(x, y, v > 0.7f ? _c[5] : _c[3], 0.9f * fade);
                if (v > 0.2f) p.Dot(x, y + 1f, _c[2], 0.5f * fade);
            }

            // 2) 落点扫踝：溅起两小股侧后水花
            if (u > 0.85f)
            {
                float k = (u - 0.85f) / 0.15f;
                PxStick.Sparks(p, TX, TY, t, SwimEnd, 0.45f, 10,
                    2.6f, 0.5f, 20f, 95f, 110f, _seed + 31,
                    new[] { _c[7], _c[6], _c[4], _c[2] }, 0.45f, 1.1f, 1f);
                p.Dot(TX, TY, _c[6], 0.6f * k * fade);
            }

            // 3) 涧身沿途细泡
            for (int i = 0; i < 3; i++)
            {
                float v = PxStick.HS(_seed, i, 91) * 0.6f + 0.2f;
                float bx = SX + (TX - SX) * v * u;
                p.Dot(bx, SY - 2f - 2f * PxStick.H(_seed, i, 92), _c[6], 0.35f * fade);
            }
        }
    }
}
