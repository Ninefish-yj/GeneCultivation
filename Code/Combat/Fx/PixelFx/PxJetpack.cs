using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 喷气背包（上游 src/fx/scifi/jetpack.js 的移植）：双罐推进器直向下喷，白热火心内嵌激波钻石，
    /// 火舌冷却成烟团在下方翻滚，被火光照亮。96×116、原点 (48,30)、时长 2s 循环、30fps、暗底。
    /// 喷焰/烟尘配方改编自 Sprite Fusion 开源火焰（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 无 actor 口径：只画推进器与喷焰本体，角色本体不画。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxJetpack : IPxEffect
    {
        public const int FrameW = 96;
        public const int FrameH = 116;
        public const int FrameOx = 48;
        public const int FrameOy = 30;
        public const float Duration = 2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("jetpack", "喷气背包",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;
        private const float GAP = 8f;
        private const float L = 26f;

        private readonly uint[] _F, _H;
        private readonly PxGhosts _ghosts;
        private readonly int _seed;
        private float _t;

        public PxJetpack() : this(null, 30) { }

        public PxJetpack(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#2a0e12"), PxColor.Hex("#5c1818"), PxColor.Hex("#a02818"), PxColor.Hex("#e0501a"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            };
            _F = PxColor.Fit(pal, 8);
            _H = PxColor.Fit(new[]
            {
                PxColor.Hex("#0e0d14"), PxColor.Hex("#1e1c27"), PxColor.Hex("#312e3e"), PxColor.Hex("#4b4759"),
                PxColor.Hex("#6f6a82"), PxColor.Hex("#9d98b0")
            }, 6);
            _seed = seed;

            _ghosts = new PxGhosts(D, null, (x, y) => x >= -46f && x <= 46f && y >= -28f && y <= 84f,
                new[] { PxColor.White, _F[6], _F[5], _F[4] });

            var rn = PxScifiLib.RngOf(seed);
            for (int s = -1; s <= 1; s += 2)
            {
                // 舌尖脱落的火焰，沿冷却坡道化成烟团向下翻滚
                for (int i = 0; i < 26; i++)
                    _ghosts.Add(rn.Range(0f, D), PxKind.Fire, s * GAP + rn.Range(-1.5f, 1.5f),
                        L * rn.Range(0.55f, 0.85f), rn.Range(-10f, 10f), rn.Range(70f, 130f),
                        rn.Range(0.22f, 0.4f), 0u, rn.Range(2.2f, 3.4f),
                        PxFlag.Smokes | (rn.Chance(0.5f) ? PxFlag.Big : PxFlag.None));
                for (int i = 0; i < 10; i++)
                    _ghosts.Add(rn.Range(0f, D), PxKind.Smoke, s * GAP + rn.Range(-3f, 3f),
                        L + rn.Range(2f, 8f), s * rn.Range(0f, 14f), rn.Range(40f, 80f),
                        rn.Range(1.1f, 1.6f), 0u, rn.Range(3f, 5f), PxFlag.Big);
                // 喷出的火星，向外飘散的余烬
                for (int i = 0; i < 10; i++)
                    _ghosts.Add(rn.Range(0f, D), PxKind.Spark, s * GAP + rn.Range(-1f, 1f),
                        L * rn.Range(0.3f, 0.7f), s * rn.Range(-40f, 60f), rn.Range(80f, 200f),
                        rn.Range(0.2f, 0.45f));
                for (int i = 0; i < 5; i++)
                    _ghosts.Add(rn.Range(0f, D), PxKind.Ember, s * GAP + rn.Range(-2f, 2f),
                        L * rn.Range(0.6f, 1f), s * rn.Range(10f, 40f), rn.Range(20f, 60f),
                        rn.Range(0.6f, 1.1f), _F[4], rn.Range(0.8f, 1.6f));
            }
        }

        private void Pack(PxPainter p, float dy)
        {
            uint[] H = _H, F = _F;
            for (int s = -1; s <= 1; s += 2)
            {
                float cx = s * GAP;
                p.Shade(cx - 5f, -24f + dy, cx + 5f, -3f + dy, (x, y, o) =>
                {
                    float u = (x - cx) / 4.5f, top = -19f + dy, v = y < top ? (y - top) / 4.5f : 0f;
                    if (u * u + v * v > 1f) return;
                    float l = -u * 0.8f - v * 0.6f;
                    o.C = u * u + v * v > 0.78f ? H[0]
                        : Math.Abs(y - (-12f + dy)) < 0.6f ? H[1]
                        : l > 0.55f ? H[5] : l > 0.15f ? H[4] : l > -0.35f ? H[3] : H[2];
                });
                for (int y = -3; y <= 0; y++)
                {
                    float w = 2f + (y + 3) * 0.7f;
                    for (int x = (int)Math.Floor(cx - w); x <= (int)Math.Ceiling(cx + w); x++)
                    {
                        bool inner = Math.Abs(x + 0.5f - cx) < w - 1.2f && y >= -1;
                        p.Px(x, y + dy, inner ? (y == 0 ? F[6] : F[4])
                            : Math.Abs(x + 0.5f - cx) > w - 0.6f ? H[0] : x < cx ? H[3] : H[1]);
                    }
                }
            }
            for (int y = -20; y <= -6; y++)
            {
                p.Px(-1, y + dy, H[1]);
                p.Px(0, y + dy, H[2]);
                p.Px(1, y + dy, H[0]);
            }
            p.Px(0, -16f + dy, F[5]);
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            _ghosts.At(_t).Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float ph = _t / D;
            float dy = (float)Math.Round((float)Math.Sin(PxMath.TAU * 12f * ph) * 0.6f);
            uint[] F = _F;
            int S = _seed;

            _ghosts.At(_t).Draw(p, "front");

            for (int s = -1; s <= 1; s += 2)
            {
                float cx = s * GAP + (PxMath.Rand(S, (int)Math.Floor(_t * 30f), s) < 0.15f ? s * 0.5f : 0f);
                float Lv = L * (0.92f + 0.08f * (float)Math.Sin(PxMath.TAU * 7f * ph + s)
                    + 0.06f * (PxMath.Rand(S, (int)Math.Floor(_t * 30f), s, 1) - 0.5f));

                p.Shade(cx - 7f, dy, cx + 7f, dy + Lv + 4f, (x, y, o) =>
                {
                    float v = (y - dy) / Lv;
                    float w = PxMath.Lerp(3.4f, 0.6f, v) + 1.4f * (float)Math.Sin(v * Math.PI) * (v < 1f ? 1f : 0f);
                    float n = PxScifiLib.TileFbm((x - cx) / 3f + s * 5f, (y - dy) / 4f - ph * 20f, 0, 10,
                        S + (s > 0 ? 9 : 0), 2);
                    float q = Math.Abs(x - cx) / w + n * 0.45f;
                    if (v > 1.15f || q > 1.2f) return;
                    float heat = (1f - v) * 1.15f - q * 0.9f + n * 0.25f;
                    if (q > 0.95f)
                    {
                        o.C = heat > 0.2f ? F[3] : F[2];
                        if (heat < -0.3f) o.A = 0.5f;
                        return;
                    }
                    o.C = heat > 0.82f ? PxColor.White : heat > 0.62f ? F[6] : heat > 0.42f ? F[5]
                        : heat > 0.22f ? F[4] : heat > 0.02f ? F[3] : F[2];
                });

                // 激波钻石：沿火心串起的亮结，呼吸缩放
                for (int i = 0; i < 3; i++)
                {
                    float y = (float)Math.Round(dy + 5f + i * 6.5f + (float)Math.Sin(PxMath.TAU * 4f * ph + i) * 0.5f);
                    float r = (float)Math.Round(2.2f - i * 0.45f + 0.4f * (float)Math.Sin(PxMath.TAU * 8f * ph + i * 2));
                    if (y > dy + Lv * 0.75f || r < 1f) break;
                    for (int yy = -(int)r; yy <= (int)r; yy++)
                        for (int xx = -(int)r; xx <= (int)r; xx++)
                        {
                            int d = Math.Abs(xx) + Math.Abs(yy);
                            if (d <= r) p.Px(cx + xx, y + yy, d < r ? PxColor.White : i == 0 ? F[6] : F[5]);
                        }
                    p.Glow(cx, y, 6f, F[6], 0.35f);
                }

                p.Glow(cx, dy + 2f, 9f, PxColor.White, 0.45f);
                p.Glow(cx, dy + Lv * 0.45f, Lv * 0.8f, F[4], 0.35f);
            }

            Pack(p, dy);

            p.Glow(0f, L + 14f, 34f, F[4], 0.16f);
            p.Glow(0f, L * 0.4f, 30f, F[5], 0.18f);
        }
    }
}
