using System;
using System.Collections.Generic;
using System.Linq;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 飞行骷髅（上游 critters/flying-skull）：一颗裂骨骷髅在空中上下浮动，下颌打颤开合，
    /// 眼眶燃着余烬，头顶咆哮着一簇火，抖出火焰团、断舌与向上飘走的余烬，地面投下暖光。
    /// 96×132、原点 (48,120)、时长 2.4s 循环、地面背景。
    /// 火焰（嵌套火焰舌、跃动、舔舐、冷却成烟的火团、游走余烬、分层暖光）改编自 Sprite Fusion
    /// 开源火焰（https://www.spritefusion.com/pixel-art-vfx/fire），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFlyingSkull : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("flying-skull", "飞行骷髅", 96, 132, 48, 120, 2.4f, 30, "ground");

        private const float D = 2.4f;
        private static readonly uint Socket = PxColor.Hex("#120a0c");

        private sealed class TongueSpec
        {
            public float X, Y, H, W, N;
            public bool Front;
        }

        private readonly uint[] _f;
        private readonly uint[] _b;
        private readonly uint[] _heat;
        private readonly float _hover;
        private readonly bool _floor;
        private readonly int _seed;
        private readonly PxCritterLib.CritterGrid _g = new PxCritterLib.CritterGrid(-14f, -20f, 28, 40);
        private readonly PxCritterLib.Swarm _sw;
        private float _t;

        public PxFlyingSkull(uint[] palette = null, uint[] bone = null, float hover = 40f, bool floor = true, int seed = 1)
        {
            _f = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"),
                PxColor.Hex("#ffffff")
            }, 9);
            _b = PxColor.Fit(bone ?? new[]
            {
                PxColor.Hex("#1a1114"), PxColor.Hex("#3e2b2a"), PxColor.Hex("#6b5144"), PxColor.Hex("#9e8467"),
                PxColor.Hex("#cdb892"), PxColor.Hex("#efe2bf"), PxColor.Hex("#fffaea")
            }, 7);
            _heat = _f.Reverse().ToArray();
            _hover = hover;
            _floor = floor;
            _seed = seed;
            _sw = new PxCritterLib.Swarm(new[] { _f[7], _f[6], _f[4], _f[2] });
        }

        public void Update(float dt) { _t += dt; }

        private struct SkullPos { public float X, Y, Vx, Vy; }

        private SkullPos At(float tt)
        {
            float a = (tt / D) * PxMath.TAU;
            return new SkullPos
            {
                X = 3f * (float)Math.Sin(a),
                Y = -_hover + 3f * (float)Math.Sin(2f * a + 0.5f),
                Vx = (3f * PxMath.TAU * (float)Math.Cos(a)) / D,
                Vy = (6f * PxMath.TAU * (float)Math.Cos(2f * a + 0.5f)) / D
            };
        }

        private static float Burst(float tt, float a, float b)
        {
            if (tt <= a || tt >= b) return 0f;
            return (float)Math.Sqrt(Math.Max(0f, Math.Sin(Math.PI * ((tt - a) / (b - a)))));
        }

        /// <summary>下颌：一圈里两阵打颤，第二阵末尾大张一下。</summary>
        private float Jaw(float tt)
        {
            float ch = Math.Max(0f, (float)Math.Sin((tt / D) * PxMath.TAU * 22f));
            float b1 = Burst(tt, 0.15f, 0.75f), b2 = Burst(tt, 1.3f, 1.95f);
            float gape = Burst(tt, 1.95f, 2.3f);
            return (float)Math.Round(Math.Max(ch * 2.4f * Math.Max(b1, b2), gape * 3.4f));
        }

        private static float Flick(float tt)
        {
            return 0.74f + 0.16f * PxCritterLib.Lnoise(tt, D, 18, 0f, 1)
                + 0.1f * PxCritterLib.Lnoise(tt, D, 46, 0f, 2);
        }

        private bool InCranium(float x, float y) => (x / 11f) * (x / 11f) + ((y + 6f) / 10.5f) * ((y + 6f) / 10.5f) <= 1f;
        private bool InFace(float x, float y) => y >= -3f && y <= 6.5f && Math.Abs(x) <= PxMath.Lerp(10.2f, 7.2f, (y + 3f) / 9.5f);
        private bool InSkull(float x, float y) => InCranium(x, y) || InFace(x, y);
        private float BrowY(float x) => -6.6f + (8.5f - Math.Abs(x)) * 0.3f;
        private bool InSocket(float x, float y) =>
            ((Math.Abs(x) - 5.1f) / 3.3f) * ((Math.Abs(x) - 5.1f) / 3.3f) + ((y + 2.9f) / 3.3f) * ((y + 2.9f) / 3.3f) <= 1f
            && y > BrowY(x);
        private static float TopY(float x) => -6f - 10.5f * (float)Math.Sqrt(Math.Max(0f, 1f - (x / 11f) * (x / 11f)));
        private static bool InJaw(float x, float y, float jy)
        {
            float v = y - jy, hw = 7.4f - v * 0.45f - (v > 4f ? (v - 4f) * 1.2f : 0f);
            return v >= 0f && v <= 5.5f && Math.Abs(x) <= hw;
        }

        private static readonly float[][] Nose =
        {
            new[] { -1f, 1f }, new[] { 0f, 1f }, new[] { -2f, 2f }, new[] { -1f, 2f },
            new[] { 0f, 2f }, new[] { 1f, 2f }, new[] { -2f, 3f }, new[] { 1f, 3f }
        };
        private static readonly float[][] Crack =
        {
            new[] { 4f, -16f }, new[] { 4f, -15f }, new[] { 5f, -14f }, new[] { 5f, -13f },
            new[] { 4f, -12f }, new[] { 5f, -11f }, new[] { 6f, -10f }, new[] { 6f, -9f }
        };

        private void Skull(PxCritterLib.CritterGrid g, float open)
        {
            uint warm = PxColor.Mix(_b[6], _f[6], 0.45f);
            uint rim = PxColor.Mix(_b[5], _f[5], 0.3f);
            const float lx = -4f, ly = -15f;
            bool Lit(float x, float y, float k) => InSkull(lx + (x - lx) / k, ly + (y - ly) / k);

            g.Clear();
            g.Shade(-12f, -17f, 12f, 8f, (x, y, o) =>
            {
                if (!InSkull(x, y)) return 0u;
                uint c = Lit(x, y, 0.45f) ? _b[5] : Lit(x, y, 0.74f) ? _b[4] : _b[3];
                if (Math.Abs(x) > 8.2f && y > -7f && y < -1f) c = x < 0 ? _b[3] : _b[2];
                if (!InSkull(x + 2f, y + 2.2f) || (x > 0 && !InSkull(x + 2.6f, y))) c = _b[2];
                if (!InSkull(x + 1f, y + 1.2f) && y > 2f) c = _b[1];
                if (!InSkull(x, y - 1.5f)) c = Math.Abs(x) < 7f ? warm : rim;
                else if (!InSkull(x, y - 2.5f) && Math.Abs(x) < 6f) c = rim;
                if (y > BrowY(x) - 1.2f && y < BrowY(x) + 0.4f && Math.Abs(x) > 1.6f && Math.Abs(x) < 8.6f)
                    c = x < 0 ? _b[4] : _b[3];
                if (Math.Abs(x) > 6.2f && Math.Abs(x) < 9.2f && y > 0f && y < 2f) c = x < 0 ? _b[5] : _b[3];
                if (y > 6f)
                {
                    if (Math.Abs(x) > 6.4f) return 0u;
                    int cx = (int)Math.Floor(x);
                    bool gap = cx == -6 || cx == -3 || cx == 2 || cx == 5;
                    c = gap ? _b[1] : y < 7 ? (x < 0 ? _b[5] : _b[4]) : cx == -1 || cx == 0 ? _b[3] : _b[4];
                }
                return c;
            });
            // 眼眶：暗窝，下沿接住余烬的光
            g.Shade(-9f, -7f, 9f, 1f, (x, y, o) =>
            {
                if (!InSocket(x, y)) return 0u;
                if (!InSocket(x, y + 1.3f)) return PxColor.Mix(_b[2], _f[4], 0.55f);
                return Socket;
            });
            foreach (var n in Nose) g.Set(n[0], n[1], n[1] == 3f ? _b[1] : Socket);
            g.Set(-1f, 3f, _b[2]); g.Set(0f, 3f, _b[2]);
            foreach (var cr in Crack) { g.Set(cr[0], cr[1], _b[1]); g.Set(cr[0] - 1, cr[1], _b[5]); }
            g.Set(7f, -7f, _b[1]); g.Set(8f, -6f, _b[1]);
            // 下颌：两侧支骨、一排牙、下巴
            float jy = 8f + open;
            g.Shade(-8f, 4f, 8f, jy + 6f, (x, y, o) =>
            {
                float ax = Math.Abs(x);
                if (ax > 6.6f && ax < 8.1f && y > 4f && y < jy + 2f) return x < 0 ? _b[3] : _b[2];
                if (y < jy || y > jy + 5.5f) return 0u;
                float v = y - jy, hw = 7.4f - v * 0.45f - (v > 4f ? (v - 4f) * 1.2f : 0f);
                if (ax > hw) return 0u;
                if (v < 1.5f)
                {
                    if (ax > 6f) return x < 0 ? _b[4] : _b[3];
                    int cx = (int)Math.Floor(x);
                    bool gap = cx == -5 || cx == -2 || cx == 1 || cx == 4;
                    return gap ? _b[1] : v < 1f ? _b[5] : _b[4];
                }
                return !InJaw(x + 1.6f, y + 1.6f, jy) ? _b[1] : v < 2.5f ? (x < 0 ? _b[4] : _b[3]) : _b[3];
            });
            if (open > 0)
                for (int y = 8; y < jy; y++)
                    for (int x = -6; x <= 5; x++)
                        g.Set(x, y, y == jy - 1 ? PxColor.Mix(Socket, _f[3], 0.5f) : Socket);
            g.Outline((x, y, nx, ny) => ny < 0 ? PxColor.Mix(_b[0], _f[1], 0.75f) : _b[0]);
        }

        private List<TongueSpec> Crown()
        {
            var outp = new List<TongueSpec>();
            for (int x = -10; x <= 10; x += 2)
                outp.Add(new TongueSpec
                {
                    X = x, H = 13f + 13f * (1f - (x / 11f) * (x / 11f)),
                    W = 2.3f + PxMath.Rand(x + 20, _seed, 3) * 0.8f,
                    N = 37 + x * 3 + _seed * 11, Front = false
                });
            foreach (float s in new[] { -1f, 1f })
                outp.Add(new TongueSpec
                {
                    X = s * 11f, Y = -5f, H = 10f, W = 1.8f, N = 61 + (int)(s * 13) + _seed * 5, Front = false
                });
            for (float x = -5; x <= 5; x += 2.5f)
                outp.Add(new TongueSpec
                {
                    X = x, H = 5f + 3f * PxMath.Rand((int)(x * 4 + 20), _seed, 5), W = 1.6f,
                    N = 91 + (int)(x * 5) + _seed * 7, Front = true
                });
            return outp;
        }

        private static float Height(TongueSpec f, float tt, float k)
        {
            float leap = Math.Max(0f, PxCritterLib.Lnoise(tt, D, 6, f.N * 3.1f, 70) - 0.55f) * 1.6f;
            return (f.H + 0.25f * f.H * PxCritterLib.Lnoise(tt, D, 8, f.N * 1.7f, 5) + f.H * leap) * (0.9f + 0.1f * k);
        }

        private void Particles(PxPainter p, float tt, uint[] heat, bool back)
        {
            _sw.Begin(tt);
            if (back)
            {
                // 舌端升起的烟，在骷髅原先所在处出生
                PxPickupLib.Cycle(tt, D, 15, _seed * 7 + 1, r => r.Range(1.7f, 2.5f), (age, L, r, i) =>
                {
                    var S0 = At(PxMath.Wrap(tt - age, D));
                    float x0 = S0.X + r.Range(-6f, 6f), y0 = S0.Y - 22f - r.Range(0f, 8f);
                    var f = PxPickupLib.Fly(x0, y0, r.Range(-5f, 5f), -r.Range(16f, 26f), age, -12f, 1.2f);
                    _sw.Add(PxKind.Smoke, f[0] + (float)Math.Sin(age * 1.3f + r.Next() * 6f) * 3f * age, f[1],
                        0f, 0f, age, L, PxColor.Mix(PxColor.Hex("#5b5566"), _f[2], 0.3f), r.Range(2.8f, 4.4f), PxFlag.Big);
                });
                _sw.Draw(p);
                return;
            }
            // 火焰团：亮、快，上升时沿色阶冷却
            PxPickupLib.Cycle(tt, D, 40, _seed * 7 + 2, r => r.Range(0.18f, 0.36f), (age, L, r, i) =>
            {
                var S0 = At(PxMath.Wrap(tt - age, D));
                bool side = r.Chance(0.3f);
                float a = side ? r.Sign() * r.Range(0.9f, 1.45f) : r.Range(-0.8f, 0.8f);
                float x0 = S0.X + (float)Math.Sin(a) * 10.5f;
                float y0 = S0.Y - 6f - (float)Math.Cos(a) * 10f - (side ? 0f : r.Range(2f, 10f));
                var f = PxPickupLib.Fly(x0, y0, r.Range(-6f, 6f) + (float)Math.Sin(a) * 6f, -r.Range(18f, 34f), age, -95f, 3.2f);
                PxCritterLib.FirePuff(p, f[0] + (float)Math.Sin(age * 17f + r.Next() * 6f) * 0.8f, f[1],
                    1f - age / L, r.Range(1f, 2.2f), r.Next() * 100f, heat);
            });
            // 断舌：从火尖剥落的小团火
            PxPickupLib.Cycle(tt, D, 18, _seed * 7 + 3, 0.26f, (age, L, r, i) =>
            {
                var S0 = At(PxMath.Wrap(tt - age, D));
                float fx = r.Range(-10f, 10f);
                float x0 = S0.X + fx, y0 = S0.Y + TopY(fx) - r.Range(4f, 16f) * (1f - Math.Abs(fx) / 14f);
                float kk = 1f - age / L;
                float x = x0 + r.Range(-3f, 3f) * age, y = y0 - r.Range(12f, 20f) * age;
                float rr = r.Range(0.9f, 1.7f) * (0.4f + 0.6f * kk);
                p.Circle(x, y, rr + 0.6f, kk > 0.5f ? heat[5] : heat[6]);
                if (kk > 0.35f) p.Circle(x, y - 0.3f, rr * 0.6f, kk > 0.7f ? heat[2] : heat[4]);
            });
            // 余烬向上游走冷却
            PxPickupLib.Cycle(tt, D, 24, _seed * 7 + 4, r => r.Range(1f, 2.4f), (age, L, r, i) =>
            {
                var S0 = At(PxMath.Wrap(tt - age, D));
                float x0 = S0.X + r.Range(-11f, 11f), y0 = S0.Y - r.Range(6f, 24f);
                float s = r.Next() * 100f;
                var f = PxPickupLib.Fly(x0, y0, r.Range(-22f, 22f), -r.Range(25f, 70f), age, -20f, 1.6f);
                _sw.Add(PxKind.Ember, f[0] + (float)Math.Sin(age * 2.3f + s) * 4f * Math.Min(1f, age), f[1],
                    0f, 0f, age, L, _f[4], r.Chance(0.3f) ? 2f : 1f, PxFlag.None, s);
            });
            // 火星爆出后落下，在地面弹跳几下
            if (_floor)
                PxPickupLib.Cycle(tt, D, 5, _seed * 7 + 5, r => r.Range(0.9f, 1.4f), (age, L, r, i) =>
                {
                    var S0 = At(PxMath.Wrap(tt - age, D));
                    var b = PxCritterLib.Bounce(S0.X + r.Range(-6f, 6f), S0.Y - r.Range(10f, 18f),
                        r.Range(-28f, 28f), -r.Range(50f, 110f), age, 430f, -0.5f, 0.42f);
                    _sw.Add(PxKind.Spark, b.X, b.Y, b.Rest ? 0.1f : b.Vx, b.Rest ? 0f : b.Vy, age, L,
                        PxColor.None, 1f, PxFlag.None, r.Next() * 100f);
                });
            _sw.Draw(p);
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterLib.Shift(_t, D, _seed);
            var S = At(t);
            float k = Flick(t);
            float lean = PxMath.Clamp(-S.Vx / 60f, -0.8f, 0.8f);
            float stretch = PxMath.Clamp(S.Vy / 90f, -0.3f, 0.45f);
            var tongues = Crown().OrderByDescending(f => Math.Abs(f.X)).ToList();
            int X = (int)Math.Round(S.X), Y = (int)Math.Round(S.Y);
            float Lick(TongueSpec f) => PxCritterLib.Lnoise(t, D, 5, f.N, 40) * 2f
                + lean * Height(f, t, k) * 0.9f - PxMath.Clamp(f.X * 0.25f, -2f, 2f);

            // 脑后的高火焰舌
            for (int li = 0; li < 4; li++)
                foreach (var f in tongues)
                    if (!f.Front)
                        PxCritterLib.Tongue(p, X + f.X, Y + (f.Y != 0f ? f.Y : TopY(f.X) + 3f),
                            Height(f, t, k) * (1f + stretch), f.W * (1f - 0.25f * Math.Abs(lean)), Lick(f), t, D, (int)f.N, _heat, li);

            Particles(p, t, _heat, true);

            Skull(_g, Jaw(t));
            _g.Draw(p, 1f, X, Y);

            // 燃着的眼眶
            foreach (float s in new[] { -1f, 1f })
            {
                float ex = X + s * 5.1f - 0.5f, ey = Y - 2.4f;
                float fl = 0.75f + 0.25f * PxCritterLib.Lnoise(t, D, 30, s * 9f, 12);
                p.Px(ex, ey, _heat[0]); p.Px(ex + 1, ey, _heat[1]);
                p.Px(ex, ey + 1, _heat[2]); p.Px(ex + 1, ey + 1, _heat[3]);
                if (fl > 0.8f) { p.Px(ex, ey - 1, _heat[3]); p.Px(ex + 1, ey - 1, _heat[5]); }
                p.Glow(ex + 1, ey + 1, 6f, _f[5], 0.45f * fl);
                p.Glow(ex + 1, ey + 0.5f, 3f, _f[7], 0.5f * fl);
            }

            float open = Jaw(t);
            if (open > 0) p.Glow(X, Y + 8f + open * 0.5f, 4f + open * 2f, _f[5], 0.25f * open);

            // 喷出的一口火
            for (int i = 0; i < 9; i++)
            {
                var r = PxArt.RngOf(_seed, i, 21);
                float born = 1.98f + i * 0.03f, age = PxMath.Wrap(t - born, D);
                float L = r.Range(0.25f, 0.45f);
                if (age >= L) continue;
                var S0 = At(born);
                var f = PxPickupLib.Fly(S0.X + r.Range(-3f, 3f), S0.Y + 11f, r.Range(-22f, 22f), r.Range(40f, 75f), age, -70f, 3.5f);
                PxCritterLib.FirePuff(p, f[0], f[1], 1f - age / L, r.Range(1.1f, 2f), r.Next() * 100f, _heat);
            }

            // 压在头顶的前火焰舌
            for (int li = 0; li < 4; li++)
                foreach (var f in tongues)
                    if (f.Front)
                        PxCritterLib.Tongue(p, X + f.X, Y + TopY(f.X) + 1.5f,
                            Height(f, t, k) * (1f + stretch), f.W, Lick(f) * 0.6f, t, D, (int)f.N, _heat, li);

            Particles(p, t, _heat, false);

            // 光：一大团暖光、头顶热核、白热点
            float br = 0.92f + 0.08f * (float)Math.Sin((t / D) * PxMath.TAU * 2f);
            p.Glow(X + lean * 4f, Y - 20f, 74f * br * (0.9f + 0.1f * k), PxColor.Mix(_f[4], _f[5], 0.5f), 0.48f * k);
            p.Glow(X, Y - 21f, 24f, _f[6], 0.3f * k);
            p.Glow(X, Y - 15f, 9f, _f[8], 0.16f * k);
        }

        public void DrawBack(PxPainter p)
        {
            if (!_floor) return;
            float t = PxCritterLib.Shift(_t, D, _seed);
            var S = At(t);
            float k = Flick(t);
            PxCritterLib.Shadow(p, S.X, 0f, 9f, 1.6f, PxColor.Hex("#0d0a12"), 0.6f);
            for (int x = -30; x <= 30; x += 6)
                p.Glow(S.X + x, -1f, 20f, PxColor.Mix(_f[4], _f[5], 0.5f), 0.15f * k * (1f - Math.Abs(x) / 40f));
        }
    }
}
