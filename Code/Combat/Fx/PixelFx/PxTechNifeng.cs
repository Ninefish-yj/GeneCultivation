using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 逆风·Against the Wind（px-tech-nifeng）：WorldBox 单位逐帧动作重做。
    /// 现象母题：蹬地滑退残影——前蹬跃起后滑退，身后拖出一串残影。
    /// 关键姿态链：站立（预备）→ 沉身后坐、双臂后摆蓄力（squash）→ 蹬地发力：身形向后滑出、
    /// 躯干后仰（stretch + 3 道姿态错位残影 + 身后平行速度线）→ 滑退定格（hold + 轻冲击帧 +
    /// 小震屏 + 原地扬尘环）→ 收势回稳，扬尘落回、弧痕尘圈留淡痕（余韵）。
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

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -14f,  0f, -12f,  0f,  12f,  0f, -10f,  0f, 10f,  0f, 0.90f, // 站立
            0.100f,  0f, -10f,  8f, -50f, 10f,  50f,-10f, -20f, 22f, 20f,-22f, 0.84f, // 沉身蓄力
            0.220f, 12f, -13f,-12f, -70f,-30f,  50f, 30f, -18f, 10f, 20f, -8f, 1.02f, // 蹬地滑出
            0.340f, 24f, -13f,-14f, -80f,-20f,  60f, 20f, -16f,  8f, 22f, -6f, 1.00f, // 滑退定格
            0.460f, 26f, -14f, -4f, -20f,  0f,  20f,  0f, -12f,  0f, 12f,  0f, 0.94f, // 收势
            0.700f, 26f, -14f,  0f, -12f,  0f,  12f,  0f, -10f,  0f, 10f,  0f, 0.90f, // 站稳
            1.000f, 26f, -13f,  0f, -10f,  0f,  10f,  0f, -10f,  0f, 10f,  0f, 0.88f,
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.100f, 0.20f, 0.220f, 0.70f, 0.340f, 0.85f,
            0.460f, 0.40f, 0.700f, 0.15f, 1.000f, 0.05f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.60f, 0.100f, 0.80f, 0.340f, 1.00f,
            0.700f, 0.70f, 0.900f, 0.30f, 1.000f, 0.05f
        };

        private readonly uint[] _hot;
        private readonly uint[] _dust;
        private readonly uint _char, _soot;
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
            _char = PxColor.Hex("#2E1209");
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

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        public void DrawBack(PxPainter p)
        {
            float cx = SlideX();

            // 脚下影子随人滑退
            p.Ellipse(cx, 0.6f, 6.5f, 1.6f, _soot, 0.35f);

            // 身后风压弧痕：沉身起压出，大半圈弧
            if (_t > Load)
            {
                float env = _t < PeakEnd ? 0.60f : 0.22f * (1f - PxMath.Clamp((_t - PeakEnd) / (Gone - PeakEnd)));
                if (env > 0.02f)
                {
                    const int seg = 22;
                    for (int i = 0; i <= seg; i++)
                    {
                        float u = i / (float)seg;
                        float ang = (float)Math.PI * (0.55f + 0.98f * u);
                        float x = -3f + (float)Math.Cos(ang) * 10f;
                        float y = 0.6f + (float)Math.Sin(ang) * 2.4f;
                        p.Dot(x, y, _hot[2], 0.55f * env);
                        p.Dot(x, y + 1f, _hot[3], 0.40f * env);
                    }
                }
            }

            // 余韵：原地留一圈淡尘痕
            if (_t > PeakEnd)
            {
                float v = PxMath.Clamp((_t - PeakEnd) / (Gone - PeakEnd));
                float k = 0.40f * (1f - v);
                if (k > 0.03f)
                {
                    for (int i = 0; i < 11; i++)
                    {
                        float ang = PxStick.H(_seed, i, 81) * PxStick.Tau;
                        float x = (float)Math.Cos(ang) * 9.5f;
                        float y = 0.5f + (float)Math.Sin(ang) * 2.4f;
                        p.Dot(x, y, _dust[2], k);
                    }
                }
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Gone;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, SlideEnd, 0.16f, 1.8f, _seed + 21, out float shx, out float shy);

            // 1) 滑退途中的姿态错位残影（Smear 拖影 + 两道固定前移错位鬼影，拖在身后左侧）
            float sm = PxMath.Seg(u, 0.150f, 0.220f) * (1f - PxMath.Seg(u, 0.360f, 0.480f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.100f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.85f * sm, heat * 0.85f + 0.12f, shx, shy));
            if (t > Load && t < SlideEnd + 0.05f)
            {
                float gk = 1f - PxMath.Seg(t, Load, SlideEnd);
                DrawGhostAt(p, u, 10f, 0.42f * gk, heat, shx, shy);
                DrawGhostAt(p, u, 19f, 0.24f * gk, heat, shx, shy);
            }

            // 2) 身后平行速度线（沿 -x 方向）
            if (t > Load && t < SlideEnd + 0.05f)
            {
                float k = 1f - PxMath.Seg(t, SlideEnd - 0.05f, SlideEnd + 0.12f);
                PxStick.SpeedLines(p, SlideX() - 8f, -10f, -1f, 0f, 30f, 14f, 8,
                    _seed + 31, _hot[3], 0.65f * k);
            }

            // 3) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 4) 落定轻冲击帧（新位置，暖灰不做硬白爆）
            PxStick.Impact(p, SlideX() + shx, -12f + shy, t, SlideEnd, 10f, 0.92f,
                _hot[1], _hot[3], _hot[4], _seed + 41, 8, 0.18f);

            // 5) 原地扬尘环：滑退定住时从起脚点腾起一圈
            if (t >= SlideEnd && t < PeakEnd + 0.10f)
            {
                float age = t - SlideEnd;
                float k = PxMath.Clamp(1f - Math.Max(0f, t - PeakEnd) / 0.10f);
                PxStick.Ring(p, 0f, -1.2f, 6f + 4f * age, 2.6f, 1.4f, _dust[1], 0.60f * k, 0.18f, 0f, 0);
                for (int i = 0; i < 11; i++)
                {
                    float ang = PxStick.H(_seed, i, 51) * PxStick.Tau;
                    float rad = 8.5f + 2f * age;
                    float x = (float)Math.Cos(ang) * rad;
                    float y = -1.2f + (float)Math.Sin(ang) * 2.6f;
                    PxBrushGust.DustMote(p, x, y, k, 1.2f, _dust);
                }
            }

            // 6) 扬尘尘粒：短抛上升再落回
            for (int i = 0; i < 9; i++)
            {
                float t0 = SlideEnd + 0.06f * PxStick.H(_seed, i, 61);
                float life = 0.30f + 0.12f * PxStick.H(_seed, i, 62);
                float pa = t - t0;
                if (pa < 0f || pa > life) continue;
                float pk = 1f - pa / life;
                float px = PxStick.HS(_seed, i, 63) * 3f + (PxStick.H(_seed, i, 64) - 0.5f) * 16f * pa;
                float py = -1f - PxStick.H(_seed, i, 65) * 16f * pa + 20f * pa * pa;
                PxBrushGust.DustMote(p, px, py, pk, 1.3f, _dust);
            }

            // 7) 余韵：两脚落点各留一粒暗尘
            if (t > PeakEnd)
            {
                float v = PxMath.Clamp((t - PeakEnd) / (Gone - PeakEnd));
                p.Dot(SlideX() - 2f, 0.4f, _dust[2], 0.5f * (1f - v));
                p.Dot(SlideX() + 3f, 0.4f, _dust[2], 0.4f * (1f - v));
            }
        }

        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 8f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>一道前移错位鬼影：骨架同上一帧姿态，水平后移 off 像素、淡层绘制。</summary>
        private void DrawGhostAt(PxPainter p, float u, float off, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx - off;
            pose.Hy += shy;
            PxStick.DrawFigure(p, pose, HeatColor(_hot, heat), 0u, alpha, 2);
        }
    }
}
