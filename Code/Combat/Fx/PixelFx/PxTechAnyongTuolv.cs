using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暗涌·拖履（px-tech-anyong_tuolv）：纯特效形状层。
    /// 四拍/母题：钻隙·下拖·缠履·余拽。水从鞋底衣摆缝隙钻进去暗暗往下拖，像踩着不肯放的暗流；拖痕沿脚边往斜下拉扯。
    /// 132×96、原点 (66,60)、1.70s、30fps、落点锚点；单位姿态由 ActorPosture 驱动。
    /// </summary>
    public sealed class PxTechAnyongTuolv : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 96;
        public const int FrameOx = 66;
        public const int FrameOy = 60;
        public const float Duration = 1.70f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-anyong_tuolv", "暗涌·拖履·Undercurrent: Cast Drag",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float SeepEnd = 0.40f;
        private const float FadeStart = 1.30f;
        private const float TX = 0f, TY = -8f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechAnyongTuolv() : this(null, 213) { }

        public PxTechAnyongTuolv(uint[] palette = null, int seed = 213)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 脚下被暗流拽住的湿痕：往斜下方拉长的一汪
            p.Ellipse(TX, 2f, 8f, 2.6f, _c[1], 0.26f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float seep = PxMath.Smooth(0.05f, SeepEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(TX, TY, _c[5], 0.45f);
                return;
            }

            // 1) 钻隙：几缕暗水从衣摆/鞋底边缘向下渗
            for (int i = 0; i < 4; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float delay = 0.10f + i * 0.09f;
                float age = t - delay;
                if (age < 0f) continue;
                float u = PxMath.Seg(age, 0f, 0.70f);
                float x = TX + side * (3f + 2f * PxStick.HS(_seed, i, 71));
                p.Line(x, TY, x + side * 1.2f * u, TY + 6f * u, _c[3], 0.55f * (1f - 0.3f * u) * fade);
            }

            // 2) 下拖：脚边两束暗流往斜下拉扯，缠成半圈
            float drag = seep;
            PxStick.Arc(p, TX, TY + 2f, 9f, 2.6f, 3.6f, _c[2], 0.30f * drag * fade, 0.85f, 2.0f);
            PxStick.Arc(p, TX, TY + 2f, 7f, 2.7f, 3.5f, _c[4], 0.22f * drag * fade, 0.85f, 1.2f);

            // 3) 拖履时的几个下沉小水泡
            for (int i = 0; i < 3; i++)
            {
                float age = (t + i * 0.4f) % 1.1f;
                p.Dot(TX + PxStick.HS(_seed, i, 77) * 7f, TY + 4f - age * 5f, _c[5], 0.30f * (1f - age) * fade);
            }
        }
    }
}
