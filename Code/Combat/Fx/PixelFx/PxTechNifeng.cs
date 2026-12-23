using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 逆风·Against the Wind（px-tech-nifeng）：蹬地滑退扬尘特效。
    /// 现象母题：蹬地发力向后滑退，身后拖出平行速度线；滑退定格一记轻冲击帧 + 小震屏 + 原地扬尘环，
    /// 收尾扬尘落回、弧痕尘圈留淡痕。
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画速度线、风压弧痕、扬尘环、尘粒、冲击帧、贴地淡痕等纯特效形状。
    /// 150×92、原点 (40,76)、1.0s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechNifeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-nifeng", "逆风·Against the Wind", 150, 92, 40, 76, 1.0f, 30, "ground");

        private const float Load = 0.12f;
        private const float SlideEnd = 0.38f;
        private const float PeakEnd = 0.52f;
        private const float Gone = 1.00f;
        private const float Step = 26f;   // 滑退距离

        private readonly uint[] _hot;
        private readonly uint[] _dust;
        private readonly uint _soot;
        private readonly int _seed;
        private float _t;

        public PxTechNifeng(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFEBC8"), PxColor.Hex("#FFC078"),
                PxColor.Hex("#FF8A38"), PxColor.Hex("#C24E16"), PxColor.Hex("#7A2C0E"),
                PxColor.Hex("#2E1209")
            };
            _hot = PxColor.Fit(pal, 7);
            _dust = PxBrushGust.DustRamp();
            _soot = PxColor.Hex("#4A3B33");
            _seed = seed * 31 + 17;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>当前滑退位置。</summary>
        private float SlideX()
        {
            if (_t <= Load) return 0f;
            float u = PxMath.Clamp((_t - Load) / (SlideEnd - Load));
            return Step * PxMath.OutSine(u);
        }

        public void DrawBack(PxPainter p)
        {
            float cx = SlideX();

            // 脚下影子随滑退位置移动（实心，略放大）
            p.Ellipse(cx, 0.6f, 9f, 2.4f, _soot, 1f);
            p.Ellipse(cx, 0.2f, 6.5f, 1.8f, _dust[1], 1f);

            // 贴地滑退尘带：从起脚点拖到当前位置
            if (cx > 1.5f)
            {
                for (float x = 0f; x <= cx; x += 1.1f)
                {
                    float wob = 1.4f + 1.1f * PxStick.H(_seed, (int)Math.Round(x * 2f), 91);
                    p.Dot(x, 0.8f, _dust[2], 1f);
                    p.Dot(x, 0.8f + wob, _dust[1], 1f);
                    p.Dot(x, 0.8f - wob * 0.5f, _dust[2], 1f);
                    if (PxStick.H(_seed, (int)Math.Round(x * 2f), 92) > 0.55f)
                        p.Dot(x + 0.5f, 0.4f + wob, _dust[2], 1f);
                }
            }

            // 身后风压弧痕：沉身起压出，大半圈弧（三行实心点）
            if (_t > Load)
            {
                float env = _t < PeakEnd ? 1f : 1f - PxMath.Smooth(PeakEnd, Gone, _t);
                if (env > 0.10f)
                {
                    const int seg = 26;
                    for (int i = 0; i <= seg; i++)
                    {
                        float u = i / (float)seg;
                        float ang = (float)Math.PI * (0.55f + 0.98f * u);
                        float x = -3f + (float)Math.Cos(ang) * 10f;
                        float y = 0.6f + (float)Math.Sin(ang) * 2.4f;
                        p.Dot(x, y - 0.8f, _hot[2], 1f);
                        p.Dot(x, y, _hot[3], 1f);
                        p.Dot(x, y + 0.8f, _hot[4], 1f);
                    }
                }
            }

            // 余韵：原地留一圈尘痕，末段仍可见
            if (_t > PeakEnd)
            {
                for (int i = 0; i < 15; i++)
                {
                    float ang = PxStick.H(_seed, i, 81) * PxStick.Tau;
                    float x = (float)Math.Cos(ang) * 10.5f;
                    float y = 0.5f + (float)Math.Sin(ang) * 2.8f;
                    p.Dot(x, y, _dust[2], 1f);
                    if (i < 8) p.Dot(x + 0.8f, y + 0.6f, _dust[2], 1f);
                }
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, SlideEnd, 0.16f, 1.8f, _seed + 21, out float shx, out float shy);

            // 1) 身后平行速度线（沿 -x 方向）
            if (t > Load && t < SlideEnd + 0.05f)
            {
                float k = 1f - PxMath.Seg(t, SlideEnd - 0.05f, SlideEnd + 0.12f);
                PxStick.SpeedLines(p, SlideX() - 8f, -10f, -1f, 0f, 30f, 14f, 10,
                    _seed + 31, _hot[3], 1f);
            }

            // 2) 落定轻冲击帧（新位置，暖灰不做硬白爆）
            PxStick.Impact(p, SlideX() + shx, -12f + shy, t, SlideEnd, 10f, 0.92f,
                _hot[1], _hot[3], _hot[4], _seed + 41, 8, 0.18f);

            // 3) 原地扬尘环：滑退定住时从起脚点腾起一圈
            if (t >= SlideEnd && t < PeakEnd + 0.10f)
            {
                float age = t - SlideEnd;
                float k = PxMath.Clamp(1f - Math.Max(0f, t - PeakEnd) / 0.10f);
                PxStick.Ring(p, 0f, -1.2f, 6f + 4f * age, 2.6f, 1.6f, _dust[1], k > 0.10f ? 1f : 0f, 0.18f, 0f, 0);
                for (int i = 0; i < 14; i++)
                {
                    float ang = PxStick.H(_seed, i, 51) * PxStick.Tau;
                    float rad = 8.5f + 2f * age;
                    float x = (float)Math.Cos(ang) * rad;
                    float y = -1.2f + (float)Math.Sin(ang) * 2.6f;
                    PxBrushGust.DustMote(p, x, y, k > 0.10f ? 1f : 0f, 1.6f, _dust);
                }
            }

            // 4) 扬尘尘粒：短抛上升再落回
            for (int i = 0; i < 9; i++)
            {
                float t0 = SlideEnd + 0.06f * PxStick.H(_seed, i, 61);
                float life = 0.30f + 0.12f * PxStick.H(_seed, i, 62);
                float pa = t - t0;
                if (pa < 0f || pa > life) continue;
                float pk = 1f - pa / life;
                float px = PxStick.HS(_seed, i, 63) * 3f + (PxStick.H(_seed, i, 64) - 0.5f) * 16f * pa;
                float py = -1f - PxStick.H(_seed, i, 65) * 16f * pa + 20f * pa * pa;
                PxBrushGust.DustMote(p, px, py, pk > 0.10f ? 1f : 0f, 1.7f, _dust);
            }

            // 5) 余韵：两脚落点各留一粒暗尘
            if (t > PeakEnd)
            {
                float v = PxMath.Clamp((t - PeakEnd) / (Gone - PeakEnd));
                p.Dot(SlideX() - 2f, 0.4f, _dust[2], 1f);
                p.Dot(SlideX() + 3f, 0.4f, _dust[2], 1f);
                for (int i = 0; i < 10; i++)
                {
                    float ex = SlideX() - 8f + 16f * PxStick.H(_seed, i, 71);
                    float ey = 0.4f + 1.8f * (PxStick.H(_seed, i, 72) - 0.5f);
                    p.Dot(ex, ey, i % 2 == 0 ? _dust[2] : _dust[2], 1f);
                    if (v < 0.6f && i < 4) p.Dot(ex + 0.7f, ey + 0.5f, _hot[4], 1f);
                }
            }
        }
    }
}
