using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃烧（上游 status/burning）：四处热点舔出小火舌，甩出火星与薄烟；每 0.6s 猛地一腾，
    /// 衣料上燎出焦斑，火舌随腾起拉长。72×80、原点 (36,70)、时长 1.2s 循环、地面背景。
    /// 注：上游 actor=2，热点按轮廓定位、焦斑铺在身体衣料像素上、腾起时整身闪白再闪橙；
    /// 本工程无 actor 剪影，本移植仅画特效层——热点改为固定锚点，焦斑以锚点处的焦盘替代，身体闪白/闪橙层省略，
    /// 此为已知差异。
    /// 火舌、余烬与薄烟改编自 Sprite Fusion 的开源火（https://www.spritefusion.com/pixel-art-vfx/fire），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBurning : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("burning", "燃烧", 72, 80, 36, 70, 1.2f, 30, "ground");

        private const float D = 1.2f;
        private const float TICK = 0.6f;
        private const float WIND = -14f;

        private sealed class Tongue
        {
            public float Dx, H;
            public int N;
        }

        private sealed class Spot
        {
            public float X, Y;
            public Tongue[] Tongues;
        }

        private readonly uint[] _f;
        private readonly uint[] _ch;
        private readonly uint _smokeC;
        private readonly Spot[] _spots;
        private readonly int _seed;

        private float _t;

        public PxBurning(uint[] palette = null, uint[] charPalette = null, string smoke = "#5b5566", int seed = 3)
        {
            _f = PxColor.HotFirst(PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"),
                PxColor.Hex("#ffffff")
            }, 9));
            _ch = PxColor.Fit(charPalette ?? new[]
            {
                PxColor.Hex("#120c0a"), PxColor.Hex("#2a1a14"), PxColor.Hex("#4a2c1c")
            }, 3);
            _seed = seed;
            _smokeC = PxColor.Mix(PxColor.Hex(smoke), _f[6], 0.2f);

            var R = new PxStatusLib.StatusRng(seed * 13 + 5);
            // 无 actor 固定锚点：发梢、肩、背、袖（对应上游四处热点的大致位置）
            var anchors = new (float x, float y, int n, float h)[]
            {
                (-5f, -36f, 3, 4.5f), (8f, -18f, 2, 4f), (-11f, -27f, 2, 3.5f), (10f, -27f, 2, 3.5f)
            };
            _spots = new Spot[anchors.Length];
            for (int i = 0; i < anchors.Length; i++)
            {
                var (x, y, n, h) = anchors[i];
                var tg = new Tongue[n];
                for (int j = 0; j < n; j++)
                {
                    tg[j] = new Tongue
                    {
                        Dx = (j - (n - 1) / 2f) * 1.6f + R.Range(-0.4f, 0.4f),
                        H = h * R.Range(0.8f, 1.2f),
                        N = i * 17 + j * 5 + seed
                    };
                }
                _spots[i] = new Spot { X = x, Y = y, Tongues = tg };
            }
        }

        public void Update(float dt) { _t += dt; }

        private static float Since(float t) { return PxMath.Wrap(t, TICK); }
        private static float Flare(float t) { return (float)Math.Exp(-Since(t) / 0.12f); }

        public void DrawBack(PxPainter p)
        {
            var F = _f;
            float t = _t % D;
            float fl = Flare(t);
            float flick = 0.8f + 0.2f * PxStatusLib.Tnoise(t, D, 7.5f, 3);

            // 地面上的暖色火光闪烁
            p.Shade(-30f, -3f, 30f, 7f, (x, y, o) =>
            {
                float d = (float)Math.Sqrt((x / 26f) * (x / 26f) + ((y - 0.5f) / 4.5f) * ((y - 0.5f) / 4.5f));
                if (d < 1f)
                {
                    o.L = PxColor.Mix(F[3], F[4], 0.5f);
                    o.K = (0.16f + 0.22f * fl) * flick * (1f - d) * (1f - d);
                }
            });

            // 自各处热点升起、被风带偏的薄烟
            PxStatusLib.Cycle(t, D, 16, _seed + 4, 0.8f, 1.2f, (age, life, r, i) =>
            {
                var sp = _spots[i % _spots.Length];
                float x = sp.X + PxStatusLib.Travel(WIND * 0.6f, WIND * 0.5f, 0.8f, age) + (float)Math.Sin(age * 4f + i) * 1.2f;
                float y = sp.Y - 3f - PxStatusLib.Travel(18f, 6f, 1f, age);
                PxStatusLib.Smoke(p, x, y, r.Range(1.1f, 1.9f), age / life, _smokeC, 0.9f);
            });
        }

        public void Draw(PxPainter p)
        {
            var F = _f;
            var CH = _ch;
            float t = _t % D;
            float ph = Since(t);
            int tick = (int)Math.Floor(t / TICK) % 2;
            float fl = Flare(t);

            // 焦斑（无 actor 版本：铺在热点附近的焦盘，随腾起长大、随后褪掉）
            for (int k = 0; k < 2; k++)
            {
                var sp = _spots[(tick * 2 + k + 1) % _spots.Length];
                float grow = PxMath.Clamp(ph / 0.14f);
                float fade = 1f - PxMath.Clamp((ph - 0.25f) / 0.33f);
                if (fade <= 0f) continue;
                float r = (3.2f + 1.2f * PxMath.Rand(_seed, k, 3)) * (0.4f + 0.6f * grow);
                float ox = sp.X + (k * 3f - 3f), oy = sp.Y + (k * 2f - 2f);
                p.Circle(ox, oy, r, CH[1], fade * 1.1f);
                p.Circle(ox, oy, r * 0.55f, CH[0], fade * 1.1f);
                p.Glow(ox, oy, 6f, F[4], 0.3f * fade);
            }

            // 热点：小火舌舔起，腾起时拉长
            foreach (var sp in _spots)
            {
                foreach (var tg in sp.Tongues)
                {
                    float h = tg.H * (0.85f + 0.25f * PxStatusLib.Tnoise(t, D, 5f, tg.N)) * (1f + 1.6f * fl);
                    float sx = WIND * 0.08f * h / 4f + PxStatusLib.Tnoise(t, D, 3f, tg.N + 9) * 0.8f;
                    PxStatusLib.Tongue(p, sp.X + tg.Dx, sp.Y, h, 1.1f + 0.3f * fl, sx, F, t, D, tg.N);
                }
                p.Glow(sp.X, sp.Y - 2f, 9f + 6f * fl, F[4], 0.22f + 0.35f * fl);
            }

            // 火星随风升起飘走
            PxStatusLib.Cycle(t, D, 20, _seed + 6, 0.5f, 0.9f, (age, life, r, i) =>
            {
                var sp = _spots[i % _spots.Length];
                float x = sp.X + r.Range(-1.5f, 1.5f) + PxStatusLib.Travel(WIND + r.Range(-10f, 6f), WIND * 0.6f, 1.2f, age)
                    + (float)Math.Sin(age * 9f + i) * 1.2f * age;
                float y = sp.Y - 2f + PxStatusLib.Travel(-r.Range(25f, 55f), -18f, 1.4f, age);
                PxStatusLib.Ember(p, x, y, age / life, new[] { F[1], F[3], F[5] }, age + i);
            });

            // 腾起瞬间从每个热点甩出一簇火星
            if (ph < 0.3f)
                for (int k = 0; k < _spots.Length; k++)
                {
                    var sp = _spots[k];
                    for (int j = 0; j < 4; j++)
                    {
                        float an = -(float)Math.PI / 2f + (PxMath.Rand(k, j, tick) - 0.5f) * 2.2f;
                        float v = 50f + 50f * PxMath.Rand(k, j, 2);
                        float x = sp.X + (float)Math.Cos(an) * PxStatusLib.Travel(v, 0f, 3f, ph);
                        float y = sp.Y - 2f + (float)Math.Sin(an) * PxStatusLib.Travel(v, 0f, 3f, ph) + 60f * ph * ph;
                        p.Px(x, y, ph < 0.12f ? F[1] : F[3]);
                        p.Light(x, y, F[3], 0.4f * (1f - ph / 0.3f));
                    }
                }
        }
    }
}
