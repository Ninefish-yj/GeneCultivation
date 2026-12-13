using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 电磁爆裂（上游 src/fx/scifi/emp-blast.js 移植）：
    /// 一圈冲击波环推开，蓝白电离空气成泡壳，表面裂纹滋滋作响，外围甩出电弧与电芒，中心冷白爆闪。
    /// 尺寸 152×116、原点 (76, 84)、时长 3.2s、30fps、地面底、一次性。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxEmpBlast : IPxEffect
    {
        public const int FrameW = 152;
        public const int FrameH = 116;
        public const int FrameOx = 76;
        public const int FrameOy = 84;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("emp-blast", "电磁爆裂",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private readonly PxGhosts _ghosts;
        private readonly uint[] _c;
        private float _t;

        public PxEmpBlast()
        {
            _c = new[]
            {
                PxColor.Hex("#8ef4ff"), PxColor.Hex("#3ec8f0"), PxColor.Hex("#1e7cc8"),
                PxColor.Hex("#7d92ff"), PxColor.Hex("#22305c"), PxColor.Hex("#d8f6ff"),
                PxColor.White
            };
            _ghosts = new PxGhosts(Duration, ground: x => 1e4f,
                box: (x, y) => x > -80f && x < 80f && y > -120f && y < 30f);
            Spawn();
        }

        private void Spawn()
        {
            // 快速游走的电离电芒
            for (int i = 0; i < 42; i++)
            {
                float a = PxMath.Rand(i, 7) * PxMath.TAU;
                float sp = 90f + PxMath.Rand(i, 9) * 170f;
                float r = 8f + PxMath.Rand(i, 11) * 20f;
                _ghosts.Add(PxMath.Rand(i, 17) * 0.8f, PxKind.Mote,
                    (float)Math.Cos(a) * r, (float)Math.Sin(a) * r,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    0.4f + PxMath.Rand(i, 13) * 0.5f, _c[1],
                    0.7f + PxMath.Rand(i, 15) * 0.9f, PxFlag.None);
            }
            // 爆开的火花
            for (int i = 0; i < 26; i++)
            {
                float a = PxMath.Rand(i, 19) * PxMath.TAU;
                float sp = 140f + PxMath.Rand(i, 21) * 230f;
                _ghosts.Add(PxMath.Rand(i, 25) * 0.5f, PxKind.Spark,
                    (float)Math.Cos(a) * 6f, (float)Math.Sin(a) * 6f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    0.3f + PxMath.Rand(i, 23) * 0.45f, _c[5], 1f, PxFlag.None);
            }
            // 被气浪掀向侧面的暗色烟霭
            for (int i = 0; i < 16; i++)
            {
                float a = PxMath.Rand(i, 27) * PxMath.TAU;
                float sp = 30f + PxMath.Rand(i, 29) * 70f;
                _ghosts.Add(PxMath.Rand(i, 35) * 1f, PxKind.Vapour,
                    (float)Math.Cos(a) * 10f, (float)Math.Sin(a) * 10f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 12f,
                    1.1f + PxMath.Rand(i, 31) * 0.9f,
                    PxColor.Mix(_c[4], PxColor.White, 0.1f),
                    2.6f + PxMath.Rand(i, 33) * 2.4f, PxFlag.Back);
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float g = PxMath.OutExpo(_t / Duration);
            float R = 7f + 16f * g;

            // 三层冲击波环
            for (int k = 0; k < 3; k++)
            {
                float p0 = k * 0.22f + 0.05f;
                float q = PxMath.Seg(_t, p0, p0 + 0.42f);
                if (q <= 0f) continue;
                float rr = R * (0.4f + 0.6f * q);
                float a = (1f - q) * 0.8f * (k == 0 ? 1f : 0.5f);
                PxScifiLib.Ring(p, 0f, 0f, rr, 1.2f + k * 0.5f,
                    v => PxColor.Mix(PxColor.White, _c[2], 0.3f), null, a);
            }

            // 电离空气泡壳：裂纹处更亮，整体随时间闪烁
            p.Shade(-R, -R, R, R, (x, y, o) =>
            {
                float d = (float)Math.Sqrt(x * x + y * y);
                float shell = Math.Abs(d - R);
                if (shell > 2.2f) return;
                float n = PxScifiLib.TileFbm(x * 0.12f, y * 0.12f, 0, 4, 21, 2);
                bool crack = n > 0.35f;
                float k = 1f - shell / 2.2f;
                o.C = crack ? PxColor.White : PxColor.Mix(_c[5], _c[3], 0.3f + 0.4f * k + n * 0.2f);
                o.A = (crack ? 0.95f : 0.55f) * k * (0.65f + 0.35f * (float)Math.Sin(_t * 18f + n * 4f));
                o.L = _c[1];
                o.K = 0.35f * k;
            });

            // 左上高光椭圆
            p.Ellipse(-R * 0.34f, -R * 0.4f, R * 0.26f, R * 0.12f, _c[5], 0.4f);

            // 外围零散电晕电弧
            for (int i = 0; i < 6; i++)
            {
                float a = PxMath.Rand(i, 41) * PxMath.TAU;
                float r0 = R * 0.5f, r1 = R * (0.85f + PxMath.Rand(i, 43) * 0.4f);
                var pts = PxArc.Bolt(PxScifiLib.RngOf(120, i),
                    (float)Math.Cos(a) * r0, (float)Math.Sin(a) * r0,
                    (float)Math.Cos(a) * r1, (float)Math.Sin(a) * r1, 0.3f, 3);
                PxScifiLib.StrokeArc(p, pts,
                    PxColor.Mix(_c[1], PxColor.White, 0.3f), _c[2], _c[1],
                    (0.4f + 0.6f * PxMath.Rand(i, 45)) * (1f - g), 0.9f);
            }

            _ghosts.At(_t).Draw(p);

            // 中心辉光与冷白爆闪
            p.Glow(0f, 0f, R * 1.4f, _c[2], 0.5f * g);
            p.Glow(0f, 0f, R * 0.7f, _c[1], 0.7f);
            PxScifiLib.Flash(p, _t, 0f, 0f, 0f, R * 0.9f, PxColor.White, 0.9f, 0.22f);
        }
    }
}
