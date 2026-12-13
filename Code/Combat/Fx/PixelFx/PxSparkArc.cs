using System;

namespace Code.Combat.Fx.PixelFx
{
    // 电弧的重张鞠躬造型、晕-体-芯着墨、闪动与落点跟随 Sprite Fusion 开源闪电
    // (https://www.spritefusion.com/pixel-art-vfx/lightning)，MIT License, Copyright (c) 2026 Hugo Duprez。

    /// <summary>
    /// 爬升电弧（上游 lightning/spark-arc）：两根电极间一道电弧在窄脚处白击，随热浪拉伸弓起爬升，
    /// 顶端噼啪迸散后断开，随即又击。2s 循环，124×120，原点 (62,108)。纯特效本体，无角色依赖。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSparkArc : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "spark-arc", "爬升电弧", 124, 120, 62, 108, 2f, 30, "ground");

        private const int FPS = 30;
        private const int N = 60;
        private const float P = 2f;
        private const float SNAP = 1.42f;
        private const float H = 58f;

        private static readonly uint[] Steel =
        {
            PxColor.Hex("#151823"), PxColor.Hex("#262c3b"), PxColor.Hex("#3d4558"),
            PxColor.Hex("#5f6a82"), PxColor.Hex("#8f9bb2"), PxColor.Hex("#d2daea")
        };
        private static readonly uint[] Ceramic =
        {
            PxColor.Hex("#4b4458"), PxColor.Hex("#857d96"), PxColor.Hex("#c9c1d6"), PxColor.Hex("#efe9f6")
        };
        private static readonly uint Ash = PxColor.Hex("#6a6478");

        private readonly uint[] _c;
        private readonly uint[] _s;
        private readonly int _seed;
        private float _t;

        public PxSparkArc() : this(null, null, 2) { }

        public PxSparkArc(uint[] palette = null, uint[] sparks = null, int seed = 2)
        {
            _c = PxColor.Fit(palette ?? PxLightningLib.Volt, 8);
            _s = sparks ?? PxLightningLib.Plasma;
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>电极上高度 h 处的横移（V 形支架）。</summary>
        private float[] RodAt(int s, float h)
        {
            return new[] { s * (4.5f + (h / 60f) * 19.5f), -9f - h };
        }

        private float Height(float t)
        {
            float u = PxMath.Clamp(t / SNAP);
            return 1.5f + H * (float)Math.Pow(u, 1.35);
        }

        private void Burst(PxPainter p, float t0, int n, int salt, Func<PxMath.Rng, int, float[]> from)
        {
            float age = PxMath.Wrap(_t - t0, P);
            for (int j = 0; j < n; j++)
            {
                var q = PxLightningLib.RngOf(_seed, salt, j);
                float life = q.Range(0.25f, 0.6f);
                if (age >= life) continue;
                var f = from(q, j);
                float ang = f[2] + q.Range(-f[3], f[3]);
                float sp = q.Range(f[4], f[5]);
                var pos = PxLightningLib.Flight(f[0], f[1], (float)Math.Cos(ang) * sp, (float)Math.Sin(ang) * sp, age, floor: 0f);
                PxLightningLib.Spark(p, pos[0], pos[1], pos[2], pos[3], 1f - age / life, _s);
            }
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int f = (int)Math.Floor(t * FPS + 1e-6f) % N;
            var r = PxLightningLib.RngOf(_seed, 1, f);
            bool climbing = t < SNAP;
            float h = Height(t);
            float u = PxMath.Clamp(t / SNAP);
            float a = t - SNAP;

            // 地面与支架：燃烧时一池冷光、金属底板、两道棱纹绝缘子
            p.Glow(0, -14, 50f, _c[3], climbing ? 0.2f + 0.15f * (1f - u) : 0.06f);
            p.Rect(-18, -3, 36, 3, Steel[1]);
            p.Line(-18, -3, 17, -3, Steel[3]);
            for (int s = -1; s <= 1; s += 2)
            {
                for (int y = -9; y < -3; y++)
                {
                    bool rib = (y & 1) == 0;
                    for (int x = 2; x <= 6; x++)
                    {
                        uint c = rib
                            ? Ceramic[x < 4 ? 3 : x < 6 ? 2 : 1]
                            : Ceramic[x < 5 ? 1 : 0];
                        p.Px(s * x - (s < 0 ? 1 : 0), y, c);
                    }
                }
            }

            // 电极杆：钢色、亮边，电弧走过处发光、身后渐冷
            for (int s = -1; s <= 1; s += 2)
            {
                for (float hh = 0; hh <= 60; hh += 0.5f)
                {
                    var rod = RodAt(s, hh);
                    float x = rod[0], y = rod[1];
                    float tp = SNAP * (float)Math.Pow(PxMath.Clamp((hh - 1.5f) / H), 1f / 1.35f);
                    float age = t >= tp ? t - tp : t - tp + P;
                    float hot = hh > H + 2 ? 0f : (float)Math.Exp(-age / 0.26f);
                    uint c = PxLightningLib.Heat(hot * 1.05f - 0.12f);
                    p.Px(x, y, c != 0u ? c : (s < 0 ? Steel[4] : Steel[3]));
                    uint edge = c != 0u && hot > 0.35f
                        ? (PxLightningLib.Heat(hot * 0.6f) != 0u ? PxLightningLib.Heat(hot * 0.6f) : Steel[2])
                        : (s < 0 ? Steel[2] : Steel[1]);
                    p.Px(x + s, y, edge);
                    if (hot > 0.3f && ((int)Math.Round(hh * 2) & 3) == 0)
                        p.Glow(x, y, 5f, c != 0u ? c : _c[4], 0.25f * hot);
                }
                var tip = RodAt(s, 60);
                p.Circle(tip[0] + s * 0.5f, tip[1], 1.6f, Steel[4]);
                p.Px(tip[0] + s * 0.5f - 0.5f, tip[1] - 1, Steel[5]);
            }

            // 电弧：脚口白击，爬升拉伸中闪动，顶端迸散
            if (climbing)
            {
                var l = RodAt(-1, h);
                var rr = RodAt(1, h);
                float k0 = t < 1f / FPS ? 1f : 1f - 0.22f * u;
                float sput = u > 0.88f && r.Next() < 0.25f ? 0.4f : 1f;
                float k = k0 * sput * (0.82f + 0.18f * r.Next());
                float bow = -(1.5f + 13f * u * u) * (0.8f + 0.4f * r.Next());
                var bolt = PxLightningLib.Bowed(r, l[0], l[1], rr[0], rr[1], bow, 0.18f + 0.12f * u, 0.12f + 0.25f * u);
                PxLightningLib.Stroke(p, bolt, k, _c, t < 1f / FPS ? 0.95f : 0.8f,
                    new PxStrokeOpts { Hero = t < 1f / FPS, Light = 0.7f });
                p.GlowLine(l[0], l[1] + bow * 0.5f, rr[0], rr[1] + bow * 0.5f, 12f, _c[4], 0.22f * k);
                foreach (var pt in new[] { l, rr })
                {
                    p.Circle(pt[0], pt[1], 1.8f + 0.6f * k, _c[5]);
                    p.Px(pt[0], pt[1], PxColor.White);
                    p.Glow(pt[0], pt[1], 12f, _c[5], 0.55f * k);
                }
                if (t < 0.1f) p.Glow(0, -11, 26f, _c[6], 0.45f * (1f - t / 0.1f));
            }
            else if (a < 2f / FPS)
            {
                // 断开：杆上各挂一小截残弧，断口一闪光
                var l = RodAt(-1, H + 1.5f);
                var rr = RodAt(1, H + 1.5f);
                foreach (var st in new[] { new[] { l[0], l[1], 1f }, new[] { rr[0], rr[1], -1f } })
                {
                    float x0 = st[0], y0 = st[1], ss = st[2];
                    var stub = PxLightningLib.Zigzag(r, x0, y0,
                        x0 + ss * r.Range(5f, 9f), y0 - r.Range(2f, 6f), 0.4f, 0.3f);
                    PxLightningLib.Crackle(p, stub, 0.7f, _c, 0.4f);
                }
                p.Glow(0, l[1] - 8, 30f, _c[4], 0.5f);
            }
            else if (t > P - 0.16f)
            {
                // 再击前：窄缝间先跳小火花
                if (r.Next() < 0.7f)
                {
                    var pre = PxLightningLib.Zigzag(r, -4.5f, -10.5f - r.Range(0f, 2f),
                        4.5f, -10.5f - r.Range(0f, 2f), 0.5f, 0f);
                    PxLightningLib.Crackle(p, pre, 0.4f + 0.3f * r.Next(), _c, 0.35f);
                }
            }

            // 爬升中的臭氧烟，以及断开处的烟
            for (int j = 0; j < 3; j++)
            {
                float born = ((j + 1) / 3.2f) * SNAP;
                float age = PxMath.Wrap(t - born, P);
                if (age >= 1f) continue;
                float y0 = -9f - Height(born) - 6f;
                PxLightningLib.Puff(p, (j % 2 == 1 ? 3f : -3f) + (float)Math.Sin(age * 3f + j) * 2f,
                    y0 - age * 20f, 1.8f + j * 0.3f, age, PxColor.Mix(Ash, _c[5], 0.3f));
            }

            // 根部击出的火花、顶端迸散的火花、杆上滴落的熔珠
            Burst(p, 0, 12, 11, (q, j) =>
            {
                var rod = RodAt(j % 2 == 1 ? 1 : -1, 1.5f);
                return new[] { rod[0], rod[1], -PxMath.PI / 2f + (j % 2 == 1 ? 0.6f : -0.6f), 1f, 60f, 170f };
            });
            Burst(p, SNAP, 14, 12, (q, j) =>
            {
                var rod = RodAt(1, H);
                return new[] { rod[0] * q.Range(-0.8f, 0.8f), -9f - H - 6f, -PxMath.PI / 2f, 1.3f, 50f, 160f };
            });
            for (int k = 0; k < 3; k++)
            {
                float tt = 0.45f + k * 0.35f;
                Burst(p, tt, 2, 20 + k, (q, j) =>
                {
                    var rod = RodAt(j % 2 == 1 ? 1 : -1, Height(tt));
                    return new[] { rod[0], rod[1], PxMath.PI / 2f, 0.5f, 5f, 30f };
                });
            }

            if (climbing || a < 0.25f)
                p.Glow(0, -9f - h - 3, 26f, _c[4], climbing ? 0.25f : 0.4f * (1f - a / 0.25f));
        }
    }
}
