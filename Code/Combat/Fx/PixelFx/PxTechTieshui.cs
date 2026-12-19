using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 铁水·Molten Iron（px-tech-tieshui）：WorldBox 单位逐帧动作重做。
    /// 动作母题：甩手泼熔滴摊面——WorldBox 单位侧身回腕、掌心压着一团白热熔滴蓄势，随即猛甩手臂泼出，
    /// 一串熔滴沿短弧抛向落点；落地一圈小珠向上溅射，熔液在地面摊成一片发亮熔滩，
    /// 滩面冒泡明灭，边沿慢慢冷却固化变暗，余温散尽。
    /// 关键姿态链：中立立身 → 回腕压滴蓄势 → 甩臂泼出（stretch + 错位残影 + 滞后滴尾）
    /// → 随势收腕定格（落点白闪）→ 回弹立身 → 熔滩冷却余韵淡出。
    /// 180×88、原点 (24,72)、1.4s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechTieshui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tieshui", "铁水·Molten Iron", 180, 88, 24, 72, 1.4f, 30, "ground");

        private const float Dur = 1.40f;
        private const float Launch = 0.16f;    // 甩手泼出
        private const float FlyEnd = 0.52f;    // 熔滴落地
        private const float SplatEnd = 0.70f;  // 溅射小珠散尽
        private const float Gone = 1.40f;

        private const float X0 = 4f;
        private const float X1 = 108f;
        private const float PeakH = 30f;

        // 滞后尾滴
        private const int TrailN = 4;
        private readonly float[] _trailLag = new float[TrailN];
        private readonly float[] _trailOff = new float[TrailN];
        private readonly float[] _beadVx = new float[10];
        private readonly float[] _beadVy = new float[10];
        private readonly float[] _beadB0 = new float[10];

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -16f,  0f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f, // 中立立身
            0.140f, -2f, -16f, -8f, -24f, -6f, -50f,-20f, -16f,  6f, 16f, -6f, 0.95f, // 回腕压滴蓄势
            0.300f,  6f, -15f, 10f, -30f, -8f,  58f, 10f, -22f,  8f, 22f, -8f, 1.08f, // 甩臂泼出
            0.440f,  4f, -16f,  6f, -26f, -6f,  42f, 22f, -18f,  6f, 18f, -6f, 1.00f, // 随势收腕
            0.700f,  0f, -16f,  2f, -22f,  0f,  24f,  8f, -15f,  5f, 15f, -5f, 0.98f, // 回弹立身
            1.000f,  0f, -16f,  0f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f,
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.140f, 0.30f, 0.300f, 1.00f, 0.440f, 0.70f,
            0.700f, 0.20f, 1.000f, 0.08f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.45f, 0.120f, 0.80f, 0.300f, 1.00f, 0.620f, 0.85f,
            0.900f, 0.40f, 1.000f, 0.05f
        };

        public PxTechTieshui(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#FFC66A"),
                PxColor.Hex("#FF8E2A"), PxColor.Hex("#D24A0E"), PxColor.Hex("#8A2A08"),
                PxColor.Hex("#2B0C05")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFBD6"), PxColor.Hex("#FFDE8E"),
                PxColor.Hex("#FF9E3C"), PxColor.Hex("#C9480E")
            };
            _soot = PxColor.Hex("#3A1E12");
            _char = PxColor.Hex("#2B0C05");
            _ember = PxColor.Hex("#8A2A08");
            _seed = seed * 17 + 3;

            for (int i = 0; i < TrailN; i++)
            {
                _trailLag[i] = 0.018f + 0.016f * i;
                _trailOff[i] = PxStick.HS(_seed, i, 1) * 1.4f;
            }
            for (int i = 0; i < _beadVx.Length; i++)
            {
                float a = -0.15f + (i / 9f) * (float)Math.PI;
                float sp = 20f + 20f * PxStick.H(_seed, i, 3);
                _beadVx[i] = (float)Math.Cos(a) * sp;
                _beadVy[i] = -(float)Math.Sin(a) * sp * 0.85f;
                _beadB0[i] = FlyEnd + 0.015f * (i % 2);
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>熔滴头部位置：短弧抛体。</summary>
        private void HeadAt(float t, out float x, out float y)
        {
            if (t <= Launch) { x = X0; y = -4f; return; }
            float u = PxMath.Clamp((t - Launch) / (FlyEnd - Launch));
            float e = PxMath.OutQuad(u) * 0.55f + u * 0.45f;
            x = X0 + (X1 - X0) * e;
            y = -4f - 4f * PeakH * (e - e * e);
        }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：飞行影随、落地熔滩 =======================

        public void DrawBack(PxPainter p)
        {
            // 飞行中脚下淡影随头前移
            if (_t > Launch && _t < FlyEnd)
            {
                HeadAt(_t, out float x, out float y);
                float k = PxMath.Clamp(1f - (-y) / (PeakH + 6f));
                p.Ellipse(x, 1f, 4.5f, 1.5f, _soot, 0.32f * k);
            }

            // 落地熔滩：贴地暗橙渍 + 熔液液面
            if (_t >= FlyEnd)
            {
                float age = _t - FlyEnd;
                float grow = PxMath.OutQuad(PxMath.Clamp(age / 0.22f));
                float rx = 12f + 6f * grow;
                float ry = 3.4f + 3.0f * grow;
                float heat = PxMath.Clamp(1f - age / 1.35f);
                float bandK = PxMath.Clamp(1f - age / 1.00f);
                p.Ellipse(X1, 1f, rx * 1.12f, ry * 1.45f, _hot[5], 0.34f * heat);
                PxBrushSlag.Pool(p, X1, 0.5f, rx, ry, _seed + 13, _hot, heat, bandK);
            }
            else
            {
                // 收尾前的脚边淡痕，保证末帧不空白
                p.Ellipse(0f, 0.6f, 8f, 1.4f, _soot, 0.14f);
            }
        }

        // ======================= 前层：泼滴、溅射、冒泡 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);
            if (alpha <= 0.01f) return;

            HeadAt(t, out float x, out float y);

            // 1) 起手：掌心熔滴压成分层圆点
            if (t <= Launch + 0.04f)
            {
                float k = 0.35f + 0.65f * PxMath.Clamp(t / Launch);
                p.Glow(X0, y, 5.5f, _hot[2], 0.34f * k);
                p.Circle(X0, y, 3.2f, _hot[3], 0.9f * k);
                p.Circle(X0, y, 2.0f, _hot[2], 0.9f * k);
                p.Dot(X0, y, _hot[0], 0.97f * k);
            }

            // 2) 飞行：分层白热熔滴 + 滞后熔丝 + 尾迹小滴
            if (t > Launch && t < FlyEnd)
            {
                float u2 = PxMath.Clamp((t - Launch) / (FlyEnd - Launch));
                float k = 1f - 0.15f * u2;

                HeadAt(t - 0.05f, out float px, out float py);
                p.Line(px, py, x, y, _hot[3], 0.5f * k);
                p.Line(px + (x - px) * 0.5f, py + (y - py) * 0.5f, x, y, _hot[2], 0.7f * k);

                for (int i = 0; i < TrailN; i++)
                {
                    float tt = t - _trailLag[i];
                    if (tt <= Launch) continue;
                    HeadAt(tt, out float tx, out float ty);
                    float life = 1f - i / (float)TrailN * 0.85f;
                    PxEmberBrush.Ember(p, tx + _trailOff[i] * 0.5f, ty + _trailOff[i],
                        life * k, 1.8f - 0.15f * i, _spark, 0f);
                }

                p.Glow(x, y, 5.5f, _hot[2], 0.40f * k);
                p.Circle(x, y, 3.2f, _hot[3], 0.90f * k);
                p.Circle(x, y, 2.0f, _hot[2], 0.90f * k);
                p.Dot(x, y, _hot[0], 0.97f);
                p.Dot(x + 0.7f, y + 0.5f, _hot[1], 0.75f * k);
            }

            // 3) 落点溅射小珠 + 白闪
            if (t >= FlyEnd - 0.02f && t < SplatEnd + 0.10f)
            {
                float age = t - FlyEnd;
                for (int i = 0; i < _beadVx.Length; i++)
                {
                    float a = age - (_beadB0[i] - FlyEnd);
                    if (a < 0f) continue;
                    PxEmberBrush.Fly(X1, 0.5f, _beadVx[i], _beadVy[i], a, 0f, 24f, out float lx, out float ly);
                    float bk = PxMath.Clamp(1f - a / 0.42f);
                    PxEmberBrush.Ember(p, lx, ly, bk, 1.6f, _spark, 0f);
                }
                if (age < 0.12f)
                {
                    float k = PxMath.Clamp(1f - age / 0.12f);
                    p.Dot(X1, 0.5f, _hot[0], k);
                    p.Glow(X1, 0.5f, 6f, _hot[1], 0.35f * k);
                }
            }

            // 4) 熔滩冒泡：滩面几点明灭的小泡
            DrawBubbles(p, t, alpha);

            // 5) 甩臂残影：发力前后 2 个错位淡骨架
            float sm = PxMath.Seg(u, 0.220f, 0.270f) * (1f - PxMath.Seg(u, 0.340f, 0.460f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 2, 0.50f, uu => DrawFigureLayer(p, uu, 0.80f * sm * alpha, heat * 0.85f + 0.12f, 0f, 0f));

            // 6) 主体骨架
            DrawFigureLayer(p, u, alpha, heat, 0f, 0f);

            // 7) 落点火星
            PxStick.Sparks(p, X1, 0.5f, t, FlyEnd, 0.45f, 16, -0.80f, 0.80f, 40f, 130f, 300f,
                _seed + 41, _spark, 1f, 1.3f, -1f);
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
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>熔滩冒泡：5 颗小泡在滩面错拍鼓起又破掉，收尾渐隐。</summary>
        private void DrawBubbles(PxPainter p, float t, float alpha)
        {
            if (t < FlyEnd + 0.08f) return;
            float fade = 1f - PxMath.Seg(t, SplatEnd + 0.20f, Gone);
            if (fade <= 0.02f) return;
            const int N = 5;
            for (int i = 0; i < N; i++)
            {
                float bx = X1 - 9f + i * 4.5f + PxStick.HS(_seed, i, 7) * 1.5f;
                float by = 0.2f + PxStick.H(_seed, i, 8) * 1.6f;
                float cyc = (t * 1.1f + PxStick.H(_seed, i, 9)) % 1f;
                float bk = (float)Math.Sin(PxMath.Clamp(cyc) * Math.PI);
                if (bk < 0.12f) continue;
                uint c = bk > 0.6f ? _hot[1] : _hot[3];
                p.Dot(bx, by, c, bk * 0.55f * fade * alpha);
                if (bk > 0.75f) p.Glow(bx, by, 2.2f, _hot[2], 0.20f * fade * alpha);
            }
        }
    }
}
