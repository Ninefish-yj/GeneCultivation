using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 混乱（上游 status/confused）：头顶一枚发光螺旋不停旋转，问号在四周弹出、上下浮沉后缩没，
    /// 螺旋边缘不断闪出碎光。60×78、原点 (30,70)、时长 2.4s 循环、地面背景。
    /// 注：上游 actor=2，眼珠左右瞟动画在角色眼部像素上；本工程无 actor 剪影，本移植仅画特效层，
    /// 眼珠瞟动层省略，此为已知差异。
    /// 描边问号改编自 Sprite Fusion 的开源治愈（https://www.spritefusion.com/pixel-art-vfx/heal），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxConfused : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("confused", "混乱", 60, 78, 30, 70, 2.4f, 30, "ground");

        private const float D = 2.4f;

        private readonly uint[] _c;
        private readonly uint[] _m;
        private readonly int _seed;
        private readonly Func<float, float, string>[] _qs;

        private float _t;

        public PxConfused(uint[] palette = null, uint[] marks = null, int seed = 6)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1e0f2e"), PxColor.Hex("#4b2070"), PxColor.Hex("#8a3ab0"),
                PxColor.Hex("#c66ae0"), PxColor.Hex("#f0a8ff"), PxColor.Hex("#ffffff")
            }, 6);
            _m = PxColor.Fit(marks ?? new[]
            {
                PxColor.Hex("#2a1608"), PxColor.Hex("#b0701a"), PxColor.Hex("#ffd84a"), PxColor.Hex("#fff4b8")
            }, 4);
            _seed = seed;
            _qs = new[]
            {
                PxStatusLib.Bitmap(new[] { ".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#.." }),
                PxStatusLib.Bitmap(new[] { ".####.", "##..##", "....##", "...##.", "..##..", "..##..", "......", "..##..", "..##.." }),
                PxStatusLib.Bitmap(new[] { ".#####.", "##...##", "##...##", ".....##", "....##.", "...##..", "...##..", ".......", "...##..", "...##.." })
            };
        }

        public void Update(float dt) { _t += dt; }

        // 正面看的螺旋：一条臂自心向外盘出并旋转
        private void Spiral(PxPainter p, float cx, float cy, float t)
        {
            var C = _c;
            float rot = (t / D) * PxMath.TAU * 2f;
            const float turns = 1.8f;
            const int n = 72;
            float breathe = 1f + 0.08f * (float)Math.Sin((t / D) * PxMath.TAU * 4f);

            (float x, float y) At(float u)
            {
                float th = u * turns * PxMath.TAU - rot;
                float r = (0.8f + 6.6f * u) * breathe;
                return (cx + (float)Math.Cos(th) * r, cy + (float)Math.Sin(th) * r * 0.9f);
            }

            // 外臂先压一道深色底，保证压在任何底色上都看得清
            for (int i = 1; i <= n; i++)
            {
                float u = i / (float)n;
                var (x0, y0) = At((i - 1f) / n);
                var (x1, y1) = At(u);
                if (u > 0.45f) p.Line(x0 + 0.5f, y0 + 0.7f, x1 + 0.5f, y1 + 0.7f, C[1]);
            }
            for (int i = 1; i <= n; i++)
            {
                float u = i / (float)n;
                var (x0, y0) = At((i - 1f) / n);
                var (x1, y1) = At(u);
                p.Line(x0, y0, x1, y1, u > 0.88f ? C[5] : u > 0.62f ? C[4] : u > 0.3f ? C[3] : C[2]);
                if (i % 6 == 0) p.Light(x1, y1, C[3], 0.4f * u);
            }
            var (hx, hy) = At(1f);
            PxSim.Sparkle(p, hx, hy, 2f, C[4], C[3], 0.5f);
            p.Glow(cx, cy, 13f, C[3], 0.28f);
        }

        public void DrawBack(PxPainter p)
        {
            p.Glow(0f, -7f, 16f, _c[3], 0.22f);
        }

        public void Draw(PxPainter p)
        {
            var C = _c;
            var M = _m;
            float t = _t % D;

            Spiral(p, 0f, -7f, t);

            // 三枚问号：弹出、浮沉、缩没
            var marks = new (float x, float y, float t0, int big)[]
            {
                (-12f, -5f, 0f, 2), (12f, -8f, 0.8f, 1), (1f, -17f, 1.6f, 2)
            };
            foreach (var m in marks)
            {
                float age = PxMath.Wrap(t - m.t0, D);
                const float life = 1.9f;
                if (age > life) continue;
                float u = age / life;
                float pop = PxMath.OutBack(PxMath.Clamp(age / 0.16f), 3f);
                float outK = PxMath.Clamp((u - 0.82f) / 0.18f);
                int size = Math.Max(0, (int)Math.Round(m.big * pop * (1f - outK) + (pop > 1.1f ? 1f : 0f)));
                float bob = (float)Math.Sin(age * 5f + m.t0 * 3f) * 1.6f;
                float tilt = (float)Math.Sin(age * 3.3f + m.t0) * 0.8f;
                if (pop < 0.3f || (outK > 0f && size == 0 && outK > 0.6f)) continue;
                float x = m.x + tilt;
                float y = m.y + bob - age * 2f;

                // 弹出时一束短芒加一道闪
                if (age < 0.2f)
                {
                    float k = age / 0.2f;
                    for (int j = 0; j < 8; j++)
                    {
                        float an = (j / 8f) * PxMath.TAU + 0.2f;
                        float d0 = 4f + 7f * k, d1 = d0 + 3f * (1f - k);
                        p.Line(x + (float)Math.Cos(an) * d0, y + (float)Math.Sin(an) * d0,
                            x + (float)Math.Cos(an) * d1, y + (float)Math.Sin(an) * d1, j % 2 != 0 ? M[2] : M[3], 1f - k);
                    }
                    p.Glow(x, y, 16f, M[2], 0.45f * (1f - k));
                }
                PxStatusLib.Icon(p, x, y, 7, _qs[Math.Min(2, size)], new[] { M[0], M[1], M[2], M[3] });
                p.Glow(x, y, 10f + size * 2f, M[2], 0.28f * (1f - outK));
            }

            // 螺旋边缘甩落的碎光
            PxStatusLib.Cycle(t, D, 10, _seed + 2, 0.35f, 0.6f, (age, life, r, i) =>
            {
                float th = r.Range(0f, PxMath.TAU);
                float u = age / life;
                float d = 6f + age * r.Range(12f, 22f);
                float x = (float)Math.Cos(th) * d;
                float y = -7f + (float)Math.Sin(th) * d * 0.8f;
                if ((float)Math.Sin(Math.PI * u) > 0.6f && r.Next() < 0.5f)
                    PxSim.Sparkle(p, x, y, 1f, C[4], C[3], 0.3f);
                else p.Dot(x, y, u < 0.5f ? C[5] : C[4], 1.2f - u);
            });
        }
    }
}
