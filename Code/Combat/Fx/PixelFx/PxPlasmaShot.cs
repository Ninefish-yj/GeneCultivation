using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 等离子弹（上游 projectiles/plasma-shot）：一颗发光等离子球——核心翻涌着热结，外皮上 corona 噼啪跳弧，
    /// 尾部收细成珠、扯下冷却的液滴在身后熄灭。144×60、原点 (108,30)、时长 0.8s 循环、夜空背景。
    /// 分层球核、边缘射线与尾光配方改编自 Sprite Fusion 的开源能量弹与法球
    /// （https://www.spritefusion.com/pixel-art-vfx/energy），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxPlasmaShot : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("plasma-shot", "等离子弹", 144, 60, 108, 30, 0.8f, 30, "sky");

        private const float Size = 6f;
        private const float Speed = 200f;
        private const int Seed = 3;

        private sealed class Ball
        {
            public float X, Y, R, H, Core, K;
        }

        private readonly uint[] _c;
        private float _t;

        public PxPlasmaShot()
        {
            _c = PxColor.Fit(new[]
            {
                PxColor.Hex("#061a1c"), PxColor.Hex("#0b3b34"), PxColor.Hex("#0f6a4a"), PxColor.Hex("#18a05a"),
                PxColor.Hex("#3fd46a"), PxColor.Hex("#8cf57e"), PxColor.Hex("#d6ffc4"), PxColor.White
            }, 8);
        }

        // 上游 core/particles.js 的 cycle：粒子 i 在自己的相位出生，活 life 秒，循环无缝。
        private static void Cycle(float t, float period, int count, int seed, Func<PxMath.Rng, float> life,
            Action<float, float, PxMath.Rng> fn)
        {
            for (int i = 0; i < count; i++)
            {
                var g = PxArt.RngOf(seed, i, 911);
                float born = g.Next() * period;
                float L = life(g);
                float age = PxMath.Wrap(t - born, period);
                for (; age < L; age += period) fn(age, L, PxArt.RngOf(seed, i));
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            const float R = Size, V = Speed, D = 0.8f;
            float t = _t % D;
            float w = (PxMath.TAU * t) / D;
            int fr = (int)Math.Floor(t * 30f + 1e-6f);
            float left = -Meta.Ox + 2;

            // 身后留下的离子迹：波动着分级冷却
            float T0 = -R * 3.2f;
            for (float x = T0; x > T0 - 44f; x -= 1f)
            {
                float u = (T0 - x) / 44f;
                float y = (float)Math.Sin(x * 0.2f + w * 2f) * (0.3f + ((T0 - x) / 44f) * 1.8f);
                p.Dot(x, y, u < 0.2f ? _c[6] : u < 0.45f ? _c[5] : _c[4], u < 0.55f ? 1f : (1f - u) / 0.45f);
                if (u < 0.3f) p.Px(x, y + 1f, u < 0.15f ? _c[5] : _c[4]);
            }

            // 球化成一片球域：主体、三颗各自绕转的热结、摇摆的尾段，以及黏在尾尖被空气扯下的液滴
            var balls = new List<Ball>
            {
                new Ball { X = 0f, Y = 0f, R = R, H = 1f, Core = 0.8f }
            };
            int[] knotSpeed = { 2, -3, 5 };
            for (int i = 0; i < 3; i++)
            {
                float a = w * knotSpeed[i] + i * PxMath.TAU / 3f;
                float d = R * (0.5f + 0.1f * (float)Math.Sin(w * 3f + i * 2f));
                balls.Add(new Ball
                {
                    X = (float)Math.Cos(a) * d - 0.4f, Y = (float)Math.Sin(a) * d * 0.8f,
                    R = R * 0.32f, H = 1f, Core = 1f
                });
            }
            for (int i = 1; i <= 6; i++)
            {
                float x = -R * (0.5f + i * 0.42f);
                float wag = (float)Math.Sin(w * 2f - i * 0.9f) * (0.3f + i * 0.28f);
                float r = R * (0.62f - i * 0.08f);
                balls.Add(new Ball
                {
                    X = x, Y = wag, R = r, H = 0.96f - i * 0.05f,
                    Core = (float)Math.Sqrt((5.2f - i * 0.65f) * 0.3f) / r
                });
            }

            var drops = new List<Ball>();
            Cycle(t, D, 11, Seed, r => r.Range(0.34f, 0.5f), (age, life, r) =>
            {
                float k = age / life;
                float pull = r.Range(450f, 800f);
                float x = -R * 2.9f - 0.5f * pull * age * age - r.Range(0f, 16f) * age;
                float y = (float)Math.Sin(w * 2f - 5.4f + age * 12f) * 2f + r.Range(-30f, 30f) * age * (0.4f + age);
                float rad = R * r.Range(0.3f, 0.48f) * (1f - k * 0.6f);
                drops.Add(new Ball
                {
                    X = x, Y = y, R = rad, H = 0.97f * (1f - k * 0.75f),
                    Core = (float)Math.Sqrt(Math.Max(0f, 1f - k * 1.3f) * 7f * 0.3f) / rad, K = k
                });
            });
            var all = balls;
            all.AddRange(drops);

            // 外皮来自紧凑球域（尾段收细、液滴分离时收颈干净）；内部热带只取主体与翻涌热结：
            // 深缘、球身、亮内层、淡核，热结最白
            p.Shade(-R * 2.6f - 60f, -R * 2f - 8f, R * 1.6f, R * 2f + 8f, (x, y, o) =>
            {
                float f = 0f, heat = 0f, hh = 0f;
                foreach (var b in all)
                {
                    float dx = x - b.X, dy = y - b.Y, d2 = dx * dx + dy * dy;
                    float q = d2 / (4f * b.R * b.R);
                    if (q < 1f)
                    {
                        float c = ((1f - q) * (1f - q)) / 0.5625f;
                        f += c;
                        heat += c * b.H;
                    }
                    if (b.Core > 0f) hh += (b.Core * b.Core * b.R * b.R) / (d2 + 0.3f);
                }
                if (f < 1f) return;
                int lvl = hh > 10f ? 7 : hh > 4.6f ? 6 : hh > 2.2f ? 5 : f > 1.4f ? 4 : 3;
                int cap = (int)Math.Round(2f + (heat / f) * 5.4f);
                int idx = Math.Max(2, Math.Min(x > R * 0.3f && lvl < 5 ? lvl + 1 : lvl, cap));
                o.C = _c[idx];
                o.A = 1f;
            });

            // corona：跳上外皮又缩回的锯齿弧，边缘闪烁的射线，每帧新出
            for (int j = 0; j < 3; j++)
            {
                var g = PxArt.RngOf(fr, j, Seed);
                float a0 = g.Range(-2.3f, 2.3f);
                float span = g.Range(0.45f, 0.9f) * g.Sign();
                const int n = 6;
                float hgt = g.Range(1.5f, 3.5f);
                var pts = new List<float[]>();
                for (int i = 0; i <= n; i++)
                {
                    float a = a0 + span * i / n;
                    float rr = R + 0.6f + hgt * (float)Math.Sin(Math.PI * i / n) + (i % n != 0 ? g.Range(-0.5f, 0.5f) : 0f);
                    pts.Add(new[] { (float)Math.Cos(a) * rr - 0.4f, (float)Math.Sin(a) * rr * 0.92f });
                }
                for (int i = 1; i < pts.Count; i++)
                    p.Line(pts[i - 1][0], pts[i - 1][1], pts[i][0], pts[i][1], j != 0 ? _c[5] : _c[6]);
                p.Px(pts[3][0], pts[3][1], PxColor.White);
                p.Glow(pts[3][0], pts[3][1], 6f, _c[5], 0.4f);
            }
            for (int j = 0; j < 4; j++)
            {
                var g = PxArt.RngOf(fr, j + 9, Seed);
                float a = g.Range(-2.2f, 2.2f), l = g.Range(1.5f, 4f), r0 = R + 1f;
                float x0 = (float)Math.Cos(a) * r0 - 0.4f, y0 = (float)Math.Sin(a) * r0 * 0.92f;
                p.Line(x0, y0, x0 + (float)Math.Cos(a) * l, y0 + (float)Math.Sin(a) * l, j % 2 != 0 ? _c[4] : _c[5]);
            }

            // corona 甩出的魔素，拖尾回射
            uint[] sp = { PxColor.White, _c[6], _c[5], _c[3] };
            PxProjectileLib.Beat(t, D, 14, Seed + 5, r => r.Range(0.12f, 0.3f), (age, life, r, idx) =>
            {
                float a = r.Range(-2.4f, 2.4f), spd = r.Range(60f, 130f);
                var w = PxProjectileLib.Wake((float)Math.Cos(a) * (R + 1), (float)Math.Sin(a) * (R + 1),
                    (float)Math.Cos(a) * spd, (float)Math.Sin(a) * spd, age, V * 0.7f, 4f, 0f);
                if (w[0] > left + 4f && Math.Abs(w[1]) < 26f)
                    PxProjectileLib.Spark(p, w[0], w[1], w[2], w[3], 1f - age / life, sp, 0.4f, 0.015f, 6f);
            });

            // 光：一大团柔光、随翻涌搏动的热核、每颗液滴一点光
            float pulse = 0.85f + 0.15f * (float)Math.Sin(w * 4f);
            p.Glow(-2f, 0f, 34f, _c[3], 0.8f * pulse);
            p.Glow(0f, 0f, 16f, _c[4], 0.35f * pulse);
            p.Glow(1f, 0f, 7f, _c[6], 0.3f * pulse);
            p.GlowLine(-R, 0f, -R * 4.6f, 0f, 7f, _c[3], 0.3f);
            foreach (var d in drops)
            {
                if (d.X < left + 4f) continue;
                if (d.K < 0.6f && d.X < -R * 3.5f) p.Px(d.X, d.Y, d.K < 0.3f ? _c[7] : _c[6]);
                p.Glow(d.X, d.Y, 3f + d.R * 2f, _c[2], 0.6f * (1f - d.K));
            }
        }
    }
}
