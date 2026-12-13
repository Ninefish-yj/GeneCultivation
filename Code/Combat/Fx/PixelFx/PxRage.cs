using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暴怒（上游 status/rage）：心脏每跳一下身体一颤，太阳穴怒气纹搏动，头顶喷出蒸汽，应力线随怒闪炸开，
    /// 跺脚时余烬自地面裂纹溅起，红光随心跳涌起。80×80、原点 (40,70)、时长 1.2s 循环、地面背景。
    /// 注：上游 actor=2，身体涨红、燃眼与眉压在角色像素上；本工程无 actor 剪影，本移植仅画特效层——
    /// 身体染色与眼部省略，怒气纹/裂纹/蒸汽锚点按头部与双脚固定位置放置，此为已知差异。
    /// 描边怒气纹与余烬改编自 Sprite Fusion 的开源治愈与火（https://www.spritefusion.com/pixel-art-vfx/heal），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxRage : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("rage", "暴怒", 80, 80, 40, 70, 1.2f, 30, "ground");

        private const float D = 1.2f;
        private const float LUB = 0.05f;
        private const float DUB = 0.29f;
        private const float G = 760f;
        // 无 actor 固定体型：头顶 y=-26，身宽 24
        private const float HEAD_Y = -26f;
        private const float BODY_W = 24f;

        private readonly uint[] _c;
        private readonly uint[] _hh;
        private readonly uint _steam;
        private readonly int _seed;
        private readonly Func<float, float, string>[] _mark;
        private readonly List<float[][]> _cracks;

        private float _t;

        public PxRage(uint[] palette = null, uint[] heat = null, string steam = "#f2e8ee", int seed = 6)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1a0208"), PxColor.Hex("#4a0612"), PxColor.Hex("#8a0c1c"), PxColor.Hex("#c81828"),
                PxColor.Hex("#ff3040"), PxColor.Hex("#ff7a7a"), PxColor.Hex("#ffc8c8"), PxColor.Hex("#ffffff")
            }, 8);
            _hh = PxColor.Fit(heat ?? new[]
            {
                PxColor.Hex("#5a0a0a"), PxColor.Hex("#c8281a"), PxColor.Hex("#ff7a2a"), PxColor.Hex("#ffd27a")
            }, 4);
            _steam = PxColor.Hex(steam);
            _seed = seed;
            _mark = new[]
            {
                PxStatusLib.Bitmap(new[] { "..#.#..", "..#.#..", "##...##", ".......", "##...##", "..#.#..", "..#.#.." }),
                PxStatusLib.Bitmap(new[] { "...#.#...", "...#.#...", "..##.##..", "###...###", ".........", "###...###", "..##.##..", "...#.#...", "...#.#..." })
            };
            _cracks = BuildCracks(seed);
        }

        public void Update(float dt) { _t += dt; }

        // 跺脚前在脚下布出的锯齿裂纹（确定性随机生成一次）
        private static List<float[][]> BuildCracks(int seed)
        {
            var rng = new PxMath.Rng(seed * 31 + 7);
            var outp = new List<float[][]>();
            foreach (var (x0, dir) in new[] { (-8f, -1f), (8f, 1f), (0f, -1f), (1f, 1f) })
            {
                float x = x0, y = 0.5f;
                var pts = new List<float[]> { new[] { x, y } };
                int n = rng.Int(5, 9);
                for (int i = 0; i < n; i++)
                {
                    x += dir * rng.Range(1.2f, 2.4f);
                    y = PxMath.Clamp(y + rng.Range(-0.9f, 0.9f), 0f, 2.5f);
                    pts.Add(new[] { x, y });
                    if (i > 1 && rng.Chance(0.3f))
                    {
                        float bx = x, by = y;
                        var br = new List<float[]> { new[] { bx, by } };
                        br.Add(new[] { bx + dir * rng.Range(1f, 2f),
                            PxMath.Clamp(by + rng.Sign() * rng.Range(0.6f, 1.4f), 0f, 3f) });
                        outp.Add(br.ToArray());
                    }
                }
                outp.Add(pts.ToArray());
            }
            return outp;
        }

        private static float Pulse(float t, float at, float w = 0.06f)
        {
            float s = PxMath.Wrap(t - at, D) - D / 2f;
            return (float)Math.Exp(-(s * s) / (w * w));
        }

        private float Beat(float t) => Pulse(t, LUB) + 0.65f * Pulse(t, DUB);
        private static float Since(float t, float at) => PxMath.Wrap(t - at, D);

        public void DrawBack(PxPainter p)
        {
            var C = _c;
            var Hh = _hh;
            float b = Beat(_t);
            float stamp = (float)Math.Exp(-Since(_t, LUB) / 0.18f);

            // 身体四周升腾的暗红热浪
            PxStatusLib.Cycle(_t, D, 9, _seed + 2, 0.7f, 1.1f, (age, life, r, i) =>
            {
                float u = age / life;
                float x0 = r.Range(-16f, 16f);
                float y = -r.Range(10f, 40f) - age * r.Range(14f, 22f);
                float len = r.Range(6f, 11f);
                float ph = r.Range(0f, PxMath.TAU);
                float k = (float)Math.Sin(PxMath.TAU / 2f * u) * 0.55f;
                for (int d = 0; d < len; d++)
                {
                    float off = (float)Math.Round(Math.Sin(d * 0.9f + ph + age * 12f) * 0.8f);
                    p.Dot(x0 - len / 2f + d, y + off, d % 3 != 0 ? C[2] : C[1],
                        k * (1f - Math.Abs(d / len - 0.5f) * 1.4f));
                }
            });

            // 脚下 pooling 的红光，跺脚时裂纹烧得发烫
            p.Shade(-30f, -4f, 30f, 8f, (x, y, o) =>
            {
                float d = (float)Math.Sqrt((x / 28f) * (x / 28f) + ((y - 0.5f) / 4.5f) * ((y - 0.5f) / 4.5f));
                if (d < 1f) { o.L = C[3]; o.K = (0.2f + 0.3f * b) * (1f - d) * (1f - d); }
            });

            float heat = 0.25f + 0.75f * stamp;
            foreach (var pts in _cracks)
            {
                for (int i = 1; i < pts.Length; i++)
                {
                    float x0 = pts[i - 1][0], y0 = pts[i - 1][1];
                    float x1 = pts[i][0], y1 = pts[i][1];
                    float far = i / (float)pts.Length;
                    uint col = heat * (1f - far * 0.6f) > 0.6f ? Hh[3]
                        : heat * (1f - far * 0.5f) > 0.35f ? Hh[2] : Hh[1];
                    p.Line(x0, y0, x1, y1, col);
                    if (i % 2 != 0) p.Glow(x1, y1, 4f, Hh[2], 0.25f * heat * (1f - far * 0.5f));
                }
            }
        }

        public void Draw(PxPainter p)
        {
            var C = _c;
            var Hh = _hh;
            float b = Beat(_t);

            // 太阳穴怒气纹：lub 时大、dub 时小，随心跳搏动
            bool big = Pulse(_t, LUB + 0.02f, 0.05f) > 0.35f || Pulse(_t, DUB + 0.02f, 0.04f) > 0.6f;
            float mx = BODY_W * 0.86f, my = HEAD_Y + 3f;
            PxStatusLib.Icon(p, mx, my, 5, _mark[big ? 1 : 0], new[] { C[0], C[3], C[4], C[5] });
            p.Px(mx - (big ? 3 : 2), my - (big ? 3 : 2), C[6]);
            p.Glow(mx, my, 8f, C[4], 0.25f + 0.4f * b);

            // 每次心跳后自头顶短喷蒸汽
            foreach (var (at, n, power) in new[] { (LUB + 0.04f, 7, 1f), (DUB + 0.04f, 4, 0.75f) })
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    for (int i = 0; i < n; i++)
                    {
                        float age = Since(_t, at + i * 0.016f);
                        float life = 0.22f + 0.12f * PxMath.Rand(i, (int)(side * 10), 3);
                        if (age >= life) continue;
                        float u = age / life;
                        float ang = -PxMath.TAU / 4f + side * (0.5f + 0.2f * PxMath.Rand(i, (int)(side * 10), 5));
                        float sp = (90f + 40f * PxMath.Rand(i, (int)(side * 10), 7)) * power;
                        float x = side * BODY_W * 0.36f + (float)Math.Cos(ang) * PxStatusLib.Travel(sp, 0f, 7f, age);
                        float y = HEAD_Y + 3f + (float)Math.Sin(ang) * PxStatusLib.Travel(sp, 0f, 7f, age) - 8f * age;
                        float rad = (1f + 3.2f * (float)Math.Sqrt(u)) * (0.8f + 0.4f * PxMath.Rand(i, (int)(side * 10), 9));
                        float k = Math.Min(1f, u * 12f) * (float)Math.Pow(1f - u, 2);
                        p.Disc(x, y, rad, _steam, 0.7f * k);
                        p.Disc(x - rad * 0.2f, y - rad * 0.25f, rad * 0.6f, PxColor.White, 0.6f * k);
                        if (u < 0.3f) p.Dot(x, y, PxColor.White, 1f - u / 0.3f);
                    }
                }
            }

            // 心跳时头部四周炸开锯齿应力线
            foreach (var (at, n, len) in new[] { (LUB, 8, 7f), (DUB, 6, 5f) })
            {
                float age = Since(_t, at);
                if (age > 0.2f) continue;
                float k = age / 0.2f;
                for (int i = 0; i < n; i++)
                {
                    float ang = -PxMath.TAU / 4f + ((i + 0.5f) / n - 0.5f) * 4.4f;
                    float r0 = 15f + 6f * k;
                    float ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang);
                    const float cx = 0f, cy = HEAD_Y + 12f;
                    var pts = new List<float[]>();
                    for (int j = 0; j <= 3; j++)
                    {
                        float r = r0 + (j / 3f) * len;
                        float off = j % 2 != 0 ? 1.3f : -0.4f;
                        pts.Add(new[] { cx + ca * r - sa * off, cy + sa * r + ca * off });
                    }
                    PxStatusLib.Polyline(p, pts.ToArray(), u => u > 0.66f ? C[7] : u > 0.33f ? C[5] : C[4], 1.2f - k);
                    p.GlowLine(pts[0][0], pts[0][1], pts[3][0], pts[3][1], 3f, C[4], 0.3f * (1f - k));
                }
            }

            // 跺脚：裂纹里溅起余烬，砂砾蹦跳
            float st = Since(_t, LUB);
            for (int i = 0; i < 10; i++)
            {
                float life = 0.5f + 0.5f * PxMath.Rand(i, 11);
                float age = st - 0.02f * PxMath.Rand(i, 12);
                if (age < 0f || age > life) continue;
                float x = (PxMath.Rand(i, 13) - 0.5f) * 30f + (float)Math.Sin(age * 9f + i) * 1.5f * age;
                float y = -1f + PxStatusLib.Travel(-(40f + 50f * PxMath.Rand(i, 14)), -20f, 1.6f, age);
                PxStatusLib.Ember(p, x, y, age / life, new[] { Hh[3], Hh[2], Hh[1] }, age + i);
            }
            for (int i = 0; i < 12; i++)
            {
                float vx = (PxMath.Rand(i, 21) - 0.5f) * 90f;
                float vy = -(40f + 70f * PxMath.Rand(i, 22));
                float x = (PxMath.Rand(i, 23) - 0.5f) * 18f + vx * st;
                float y = -1f + vy * st + 0.5f * G * st * st;
                if (st > 0.6f || y > 0f) continue;
                p.Px(x, y, i % 3 != 0 ? C[2] : PxColor.Hex("#6a5e72"));
            }

            // 心跳红光自头部涌到脚下
            p.Glow(0f, HEAD_Y + 10f, 26f, C[4], 0.12f + 0.4f * b);
            p.Glow(0f, HEAD_Y + 22f, 34f, C[3], 0.08f + 0.18f * b);
        }
    }
}
