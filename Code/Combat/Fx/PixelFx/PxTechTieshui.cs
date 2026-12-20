using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 铁水·Molten Iron（px-tech-tieshui）：甩手泼熔滴摊面特效。
    /// 母题：一串熔滴沿短弧抛向落点；落地一圈小珠向上溅射，熔液在地面摊成一片发亮熔滩，
    /// 滩面冒泡明灭，边沿慢慢冷却固化变暗，余温散尽。
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画熔滴、滞后熔丝、溅射小珠、熔滩液面、冒泡、落点火星等纯特效形状。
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
        private readonly uint _soot;
        private readonly int _seed;
        private float _t;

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
            float t = _t;
            float alpha = PxStick.Key(t / Dur, PxStick.Ease.InOut, AlphaKeys);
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

            // 5) 落点火星
            PxStick.Sparks(p, X1, 0.5f, t, FlyEnd, 0.45f, 16, -0.80f, 0.80f, 40f, 130f, 300f,
                _seed + 41, _spark, 1f, 1.3f, -1f);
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
