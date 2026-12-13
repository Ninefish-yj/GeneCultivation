using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 金币掉落（上游 fx/spawn/coin-drop.js 的移植）：一团软烟爆开，金币旋出、落地弹跳闪光、
    /// 落定后闪烁，逐个淡出。
    /// 160×88、原点 (80,78)、时长 3s 单发。
    /// 烟团/闪光/金币画法改编自 Sprite Fusion 开源 pickup（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCoinDrop : IPxEffect
    {
        public const int FrameW = 160;
        public const int FrameH = 88;
        public const int FrameOx = 80;
        public const int FrameOy = 78;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("coin-drop", "金币掉落",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float CY = -16f;
        private const int Coins = 7;
        private const int Seed = 23;

        private sealed class Ball
        {
            public float X, Y, Vx, Vy, R, Life, Max;
        }

        private sealed class Coin
        {
            public float X, Y, Vx, Vy, Ph, W, Glint, Out, Born, RestAt;
            public int Hits;
            public bool Rest, Gone;
        }

        private readonly uint[] _c;
        private readonly uint[] _sm;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Ball> _balls = new List<Ball>();
        private readonly List<Coin> _coins = new List<Coin>();
        private float _t;

        private static readonly string[] CoinArt =
        {
            "..oooo..", ".ohhlmo.", "ohlmmmdo", "ohmdhmdo",
            "olmdhmdo", "olmmmmdo", ".oddddo.", "..oooo..",
        };
        private static readonly string[] FlatArt = { ".lhhhl.", "olmmmdo", ".odddo." };

        public PxCoinDrop() : this(null, Seed) { }

        public PxCoinDrop(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxSpawnPalette;
            _c = PxColor.Fit(pal, 8);
            var smoke = SmokePalette;
            _sm = PxColor.Fit(smoke, 4);
            _r = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.White, _c[6], _c[5], _c[3] };
            _ps = new PxParticles(seed, x => 0f, sparks);

            for (int i = 0; i < 10; i++)
            {
                float a = (i / 10f) * PxMath.TAU + _r.Range(-0.25f, 0.25f);
                float sp = _r.Range(60f, 100f);
                float life = _r.Range(0.55f, 0.85f);
                _balls.Add(new Ball
                {
                    X = (float)Math.Cos(a) * 2f,
                    Y = CY + (float)Math.Sin(a) * 2f,
                    Vx = (float)Math.Cos(a) * sp,
                    Vy = (float)Math.Sin(a) * sp * 0.7f - 10f,
                    R = _r.Range(4f, 6f),
                    Life = life, Max = life
                });
            }
            for (int i = 0; i < Coins; i++)
            {
                float u = Coins > 1 ? i / (Coins - 1f) - 0.5f : 0f;
                float a = -(float)Math.PI / 2f + u * 1.6f + _r.Range(-0.1f, 0.1f);
                float sp = _r.Range(230f, 300f);
                _coins.Add(new Coin
                {
                    X = _r.Range(-3f, 3f),
                    Y = CY,
                    Vx = (float)Math.Cos(a) * sp * 0.4f,
                    Vy = (float)Math.Sin(a) * sp,
                    Ph = _r.Range(0f, PxMath.TAU),
                    W = _r.Range(9f, 15f) * _r.Sign(),
                    Glint = _r.Range(1.2f, 1.9f),
                    Out = 2.15f + i * 0.07f + _r.Range(0f, 0.1f),
                    Born = _r.Range(0.04f, 0.12f),
                    Rest = false, Gone = false, Hits = 0
                });
            }
            for (int i = 0; i < 8; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(50f, 120f);
                _ps.Spawn(PxKind.Star, 0f, CY, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 20f,
                    _r.Range(0.3f, 0.6f), _r.Pick(new[] { PxColor.White, _c[6], _c[5] }), _r.Range(0.8f, 1.8f));
            }
            _lights.Add(0f, CY, 44f, _c[4], 0.7f, 0.4f);
            _lights.Add(0f, CY, 20f, PxColor.White, 0.7f, 0.1f);
        }

        private static uint Pal(char ch, uint[] c, uint[] sm)
        {
            switch (ch)
            {
                case 'o': return c[1];
                case 'h': return c[6];
                case 'l': return c[5];
                case 'm': return c[4];
                case 'd': return c[3];
                default: return 0u;
            }
        }

        private void DrawCoin(PxPainter p, Coin c)
        {
            float cs = (float)Math.Cos(c.Ph);
            float sx = Math.Abs(cs);
            if (sx < 0.28f)
            {
                for (int dy = -3; dy <= 3; dy++)
                    p.Px(c.X, c.Y + dy, Math.Abs(dy) == 3 ? _c[1] : dy < 0 ? _c[6] : _c[5]);
                if (sx > 0.12f)
                    for (int dy = -2; dy <= 2; dy++)
                        p.Px(c.X + (cs > 0 ? 1 : -1), c.Y + dy, _c[3]);
                return;
            }
            float half = 4f * sx;
            for (int px = (int)Math.Floor(c.X - half); px <= (int)Math.Ceiling(c.X + half); px++)
            {
                int col = (int)Math.Floor((px + 0.5f - c.X) / sx + 4f);
                if (col < 0 || col > 7) continue;
                if (cs < 0) col = 7 - col;
                for (int row = 0; row < 8; row++)
                {
                    char ch = CoinArt[row][col];
                    if (ch != '.') p.Px(px, (int)Math.Round(c.Y - 4f + row), Pal(ch, _c, _sm));
                }
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            foreach (var b in _balls)
            {
                if ((b.Life -= dt) <= 0) continue;
                b.Vx -= b.Vx * 7f * dt;
                b.Vy -= b.Vy * 7f * dt + 26f * dt;
                b.X += b.Vx * dt;
                b.Y += b.Vy * dt;
            }
            foreach (var c in _coins)
            {
                if (!c.Gone && _t >= c.Out)
                {
                    c.Gone = true;
                    for (int j = 0; j < 5; j++)
                    {
                        float a = R.Range(-(float)Math.PI, 0f), sp = R.Range(25f, 60f);
                        _ps.Spawn(PxKind.Star, c.X, -3f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                            R.Range(0.3f, 0.55f), R.Pick(new[] { PxColor.White, _c[6], _c[5] }), R.Range(0.7f, 1.4f));
                    }
                    _lights.Add(c.X, -3f, 14f, _c[5], 0.6f, 0.2f);
                }
                if (_t < c.Born || _t > c.Out || c.Rest) continue;
                c.Vy += 820f * dt;
                c.Vx -= c.Vx * 0.4f * dt;
                c.X += c.Vx * dt;
                c.Y += c.Vy * dt;
                c.Ph += c.W * dt;
                if (c.Y >= -1.5f && c.Vy > 0f)
                {
                    c.Y = -1.5f;
                    c.Hits++;
                    _ps.Spawn(PxKind.Star, c.X, -3f, 0f, -8f, 0.25f, PxColor.White, c.Hits == 1 ? 2.2f : 1.4f);
                    for (int j = 0; j < 2; j++)
                        _ps.Spawn(PxKind.Dust, c.X + R.Range(-1f, 1f), -0.5f, R.Sign() * R.Range(8f, 24f),
                            -R.Range(2f, 8f), R.Range(0.25f, 0.45f), _sm[1], R.Range(1f, 1.8f));
                    _lights.Add(c.X, -3f, 12f, _c[5], 0.5f, 0.15f);
                    if (c.Vy > 110f)
                    {
                        c.Vy *= -0.45f;
                        c.Vx *= 0.7f;
                        c.W = c.W * 0.8f + R.Range(-2f, 2f);
                    }
                    else { c.Rest = true; c.Vx = c.Vy = 0f; c.RestAt = _t; }
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            foreach (var c in _coins)
                if (c.Rest && _t < c.Out) p.Glow(c.X, -1f, 7f, _c[4], 0.18f);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            foreach (var layer in new[] { 0, 1, 2 })
                foreach (var b in _balls)
                {
                    float age = b.Max - b.Life, k = b.Life / b.Max;
                    float r = b.R * (0.6f + 0.6f * PxMath.OutCubic(PxMath.Clamp(age / 0.2f))) * (k < 0.35f ? k / 0.35f : 1f);
                    if (r < 0.6f) continue;
                    if (layer == 0) p.Disc(b.X + r * 0.15f, b.Y + r * 0.2f, r, _sm[1], 0.8f);
                    else if (layer == 1) p.Disc(b.X - r * 0.06f, b.Y - r * 0.08f, r * 0.86f,
                        b.Y > CY + 2 ? _sm[1] : _sm[2], 0.85f);
                    else if (b.Y < CY + 2) p.Disc(b.X - r * 0.28f, b.Y - r * 0.34f, r * 0.4f, _sm[3], 0.85f);
                }

            if (_t < 0.07f)
            {
                float k = _t / 0.07f;
                p.Circle(0f, CY, 8f + 2f * k, _c[6]);
                p.Circle(0f, CY, 6f + 2f * k, PxColor.White);
                PxSim.Flare(p, 0f, CY, 16f * (1f - k * 0.5f), 1f - k, _c);
            }

            foreach (var c in _coins)
            {
                if (_t < c.Born || _t > c.Out + 0.12f) continue;
                if (_t > c.Out)
                {
                    float k = (_t - c.Out) / 0.12f;
                    PxSim.Sparkle(p, c.X, -2f, (float)Math.Round(5f * (1f - k)), PxColor.White, _c[5], 0.5f);
                    PxArcaneLib.Ring(p, c.X, -3f, 2f + 5f * PxMath.OutCubic(k), 1f, _c[6], 1.1f - k);
                    continue;
                }
                if (c.Rest)
                {
                    int bx = (int)Math.Round(c.X) - 3;
                    for (int row = 0; row < 3; row++)
                        for (int col = 0; col < 6; col++)
                        {
                            char ch = FlatArt[row][col];
                            if (ch != '.') p.Px(bx + col, -3 + row, Pal(ch, _c, _sm));
                        }
                    p.Glow(c.X, -2f, 6f, _c[5], 0.25f);
                    float g = ((_t - c.RestAt + c.Glint) % 0.95f) / 0.95f;
                    if (g < 0.2f) PxSim.Sparkle(p, c.X - 1f, -3f,
                        (float)Math.Round(3f * (float)Math.Sin(g / 0.2f * (float)Math.PI)), PxColor.White, _c[5], 0.4f);
                }
                else
                {
                    DrawCoin(p, c);
                    p.Glow(c.X, c.Y, 8f, _c[4], 0.3f);
                    if (Math.Abs((float)Math.Cos(c.Ph)) > 0.96f) p.Px(c.X - 1f, c.Y - 2f, PxColor.White);
                }
            }

            _ps.Draw(p, "front");
            _lights.Draw(p);
        }

        private static readonly uint[] PxSpawnPalette =
            {
                PxColor.Hex("#2a1606"), PxColor.Hex("#5c3208"), PxColor.Hex("#9a5a0c"), PxColor.Hex("#d48c14"),
                PxColor.Hex("#f5b82a"), PxColor.Hex("#ffe066"), PxColor.Hex("#fff6c4"), PxColor.Hex("#ffffff"),
            };
        private static readonly uint[] SmokePalette =
            {
                PxColor.Hex("#3a3450"), PxColor.Hex("#6c6688"), PxColor.Hex("#a8a2c0"), PxColor.Hex("#dcd8ea"),
            };
    }
}
