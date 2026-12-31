using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暗涌·破口（px-tech-anyong_pokou）：纯特效形状层。
    /// 四拍/母题：绕缝·回冲·裂口·余水。暗流在甲缝里转一圈再回头一冲，把接缝冲开一道口子，缝口亮起水线；单位姿态由 ActorPosture 驱动。
    /// 132×96、原点 (66,58)、1.50s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechAnyongPokou : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 96;
        public const int FrameOx = 66;
        public const int FrameOy = 58;
        public const float Duration = 1.50f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-anyong_pokou", "暗涌·破口·Undercurrent: Breach",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float LoopEnd = 0.55f;
        private const float BreakAt = 0.75f;
        private const float FadeStart = 1.15f;
        private const float TX = 0f, TY = -10f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechAnyongPokou() : this(null, 215) { }

        public PxTechAnyongPokou(uint[] palette = null, int seed = 215)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(TX, 2f, 8f, 2.4f, _c[1], 0.22f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(TX, TY, _c[5], 0.45f);
                return;
            }

            // 1) 绕缝：一道暗水沿目标身周转一圈
            if (t < LoopEnd)
            {
                float ang = t / LoopEnd * PxMath.TAU;
                float x = TX + (float)Math.Cos(ang) * 10f;
                float y = TY + (float)Math.Sin(ang) * 11f;
                p.Circle(x, y, 1.4f, _c[4], 0.85f * fade);
                p.Dot(x - 1f, y, _c[2], 0.50f * fade);
                PxStick.Arc(p, TX, TY, 10f, ang - 0.5f, ang, _c[3], 0.35f * fade, 0.85f, 1.2f);
            }

            // 2) 回头一冲：缝口被冲开，一道亮水线扎进接缝
            if (t >= BreakAt)
            {
                float k = PxMath.Smooth(BreakAt, BreakAt + 0.15f, t);
                p.Line(TX - 8f, TY, TX + 8f, TY, _c[6], 0.80f * k * fade);
                p.Line(TX - 6f, TY - 1f, TX + 6f, TY - 1f, _c[3], 0.50f * k * fade);
                PxStick.Impact(p, TX, TY, t, BreakAt, 10f, 0.55f,
                    PxColor.White, _c[4], _c[3], _seed + 41, 7, 0.16f);
            }

            // 3) 裂口边缘几缕余水渗出
            for (int i = 0; i < 3; i++)
            {
                float age = t - BreakAt - i * 0.10f;
                if (age < 0f) continue;
                float u = PxMath.Seg(age, 0f, 0.50f);
                p.Dot(TX - 6f + i * 6f, TY + 2f * u, _c[5], 0.40f * (1f - u) * fade);
            }
        }
    }
}
