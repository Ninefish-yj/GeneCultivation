using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 失去红心（上游 src/fx/ui/heart-lost.js 的移植）：HUD 心形先白闪一震，裂纹从中槽劈到尖，
    /// 两半翻滚散出，留下渐隐的空槽。96×88、原点 (48,34)、时长 1.5s、暗底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHeartLost : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("heart-lost", "失去红心",
            96, 88, 48, 34, 1.5f, 30, "dark");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#1a0508"), PxColor.Hex("#4a0b12"), PxColor.Hex("#8c1420"), PxColor.Hex("#d42a2e"),
            PxColor.Hex("#ff5a4a"), PxColor.Hex("#ff9a86"), PxColor.Hex("#ffd8cc"), PxColor.Hex("#ffffff")
        };

        private const float Hit = 0.14f, Crack = 0.24f, Split = 0.5f;
        private const int Mw = 19, Mh = 16;
        private const float Ox = -9.5f, Oy = -8f;

        private static readonly string[] Mask =
        {
            "....xxxx...xxxx....",
            "..xxxxxxx.xxxxxxx..",
            ".xxxxxxxxxxxxxxxxx.",
            "xxxxxxxxxxxxxxxxxxx",
            "xxxxxxxxxxxxxxxxxxx",
            "xxxxxxxxxxxxxxxxxxx",
            "xxxxxxxxxxxxxxxxxxx",
            ".xxxxxxxxxxxxxxxxx.",
            "..xxxxxxxxxxxxxxx..",
            "...xxxxxxxxxxxxx...",
            "....xxxxxxxxxxx....",
            ".....xxxxxxxxx.....",
            "......xxxxxxx......",
            ".......xxxxx.......",
            "........xxx........",
            ".........x........."
        };

        private static readonly int[] CrackX =
        {
            9, 9, 10, 9, 8, 8, 9, 10, 10, 9, 8, 9, 9, 10, 9, 9
        };

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly uint[] _socket;
        private readonly List<Half> _halves = new List<Half>();

        private float _t;
        private bool _hit, _split, _gone;

        private sealed class Half
        {
            public int S;
            public float X, Y, VX, VY, A, VA;
        }

        private static bool InMask(int i, int j)
        {
            return i >= 0 && j >= 0 && i < Mw && j < Mh && Mask[j][i] == 'x';
        }

        private uint ShadeAt(int i, int j)
        {
            float u = (i - 9) / 9.5f, v = (j - 7) / 8f;
            if ((i == 3 || i == 4) && (j == 2 || j == 3) && !(i == 4 && j == 3)) return PxColor.White;
            if (i >= 2 && i <= 5 && j >= 2 && j <= 5 && u + v < -0.75f) return _c[5];
            float l = -(u * 0.55f + v * 0.65f);
            return l > 0.25f ? _c[4] : l > -0.3f ? _c[3] : l > -0.6f ? _c[2] : _c[1];
        }

        public PxHeartLost(uint[] palette = null, int seed = 5)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _c[7], _c[6], _c[5], _c[3] });
            _bits = new PxBits();
            _lights = new PxLights();
            _socket = new[]
            {
                PxColor.Hex("#0d0a14"), PxColor.Hex("#2a2338"), PxColor.Hex("#3c3350")
            };
            foreach (var s in new[] { -1, 1 })
                _halves.Add(new Half
                {
                    S = s,
                    X = s * 4.5f,
                    VX = s * _r.Range(55f, 70f),
                    VY = -_r.Range(60f, 80f),
                    VA = s * _r.Range(2.2f, 3.2f)
                });
        }

        public void Update(float dt)
        {
            _t += dt;
            float end = Meta.Duration - 0.05f;
            if (!_hit && _t >= Hit)
            {
                _hit = true;
                _lights.Add(0f, 0f, 40f, _c[5], 0.6f, 0.3f);
                for (int i = 0; i < 8; i++)
                {
                    float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(80f, 170f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(an) * 9f, (float)Math.Sin(an) * 7f,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp - 30f, _r.Range(0.1f, 0.22f));
                }
            }
            if (!_split && _t >= Split)
            {
                _split = true;
                _lights.Add(0f, 0f, 44f, PxColor.White, 0.6f, 0.12f);
                _lights.Add(0f, 0f, 50f, _c[5], 0.5f, 0.4f);
                for (int i = 0; i < 12; i++)
                {
                    int j = _r.Int(1, 14);
                    float an = -(float)Math.PI / 2f + _r.Range(-1.4f, 1.4f), sp = _r.Range(40f, 100f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard,
                        X = CrackX[j] + Ox, Y = j + Oy,
                        VX = (float)Math.Cos(an) * sp, VY = (float)Math.Sin(an) * sp,
                        G = 0.5f, Drag = 1f, Life = _r.Range(0.35f, 0.55f),
                        A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-20f, 20f),
                        S = _r.Range(1.5f, 3f), Col = _r.Pick(new[] { _c[6], _c[5], _c[4], _c[3] })
                    });
                }
                for (int i = 0; i < 5; i++)
                    _ps.Spawn(PxKind.Dust, _r.Range(-2f, 2f), _r.Range(-6f, 6f), _r.Range(-25f, 25f),
                        _r.Range(-20f, 5f), _r.Range(0.35f, 0.6f), _c[2], _r.Range(2f, 3.5f));
                for (int i = 0; i < 6; i++)
                {
                    float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(30f, 70f);
                    _ps.Spawn(PxKind.Star, (float)Math.Cos(an) * 4f, (float)Math.Sin(an) * 4f,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp, _r.Range(0.25f, 0.45f),
                        _r.Pick(new[] { _c[7], _c[6] }), i % 2 != 0 ? 0.6f : 1.4f);
                }
            }
            if (_split && !_gone && _t >= 0.95f)
            {
                _gone = true;
                foreach (var h in _halves)
                    for (int i = 0; i < 5; i++)
                    {
                        float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(20f, 50f);
                        _ps.Spawn(PxKind.Star, h.X + (float)Math.Cos(an) * 4f, h.Y + (float)Math.Sin(an) * 4f,
                            (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp - 10f,
                            Math.Min(_r.Range(0.2f, 0.35f), end - _t),
                            _r.Pick(new[] { _c[7], _c[6], _c[5] }), i != 0 ? 0.6f : 1.3f);
                    }
            }
            if (_split)
                foreach (var h in _halves)
                {
                    h.VY += 520f * dt;
                    h.VX -= h.VX * 0.6f * dt;
                    h.X += h.VX * dt;
                    h.Y += h.VY * dt;
                    h.A += h.VA * dt;
                    if (_t < 0.92f && _r.Chance(0.05f))
                        _ps.Spawn(PxKind.Ember, h.X, h.Y, _r.Range(-10f, 10f), _r.Range(-10f, 5f),
                            Math.Min(_r.Range(0.3f, 0.5f), end - _t), _c[4], 1f);
                }
            _bits.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        private void DrawPart(PxPainter p, int side, float x, float y, float a, bool white, float crackK, float alpha)
        {
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            float px0 = side < 0 ? -4.5f : side > 0 ? 4.5f : 0f;
            bool Own(int i, int j) => InMask(i, j) && (side == 0 || (side < 0 ? i < CrackX[j] : i >= CrackX[j]));
            p.Shade(x - 13f, y - 13f, x + 13f, y + 13f, (sx, sy, o) =>
            {
                float dx = sx - x, dy = sy - y;
                float lx = dx * ca + dy * sa + px0, ly = -dx * sa + dy * ca;
                int i = (int)Math.Floor(lx - Ox), j = (int)Math.Floor(ly - Oy);
                if (!Own(i, j)) return;
                o.A = alpha;
                bool edge = !Own(i - 1, j) || !Own(i + 1, j) || !Own(i, j - 1) || !Own(i, j + 1);
                if (white) { o.C = edge ? _c[6] : PxColor.White; return; }
                if (edge) { o.C = _c[0]; return; }
                if (side == 0 && j / (float)Mh < crackK)
                {
                    if (i == CrackX[j]) { o.C = _c[0]; return; }
                    if (i == CrackX[j] - 1) { o.C = _c[6]; return; }
                }
                o.C = ShadeAt(i, j);
            });
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            var (jx, jy) = PxUiLib.Shake(_t, 3f, Hit, 0.25f, 5);
            float tremble = _t > Crack && _t < Split ? (float)Math.Round((float)Math.Sin(_t * 90f)) : 0f;
            float sk = PxMath.Seg(_t, Split - 0.05f, Split + 0.1f) * (1f - PxMath.Seg(_t, 1.15f, 1.4f));
            if (sk > 0f)
                p.Shade(-12f, -10f, 12f, 10f, (sx, sy, o) =>
                {
                    int i = (int)Math.Floor(sx - Ox), j = (int)Math.Floor(sy - Oy);
                    if (!InMask(i, j)) return;
                    o.A = sk;
                    bool edge = !InMask(i - 1, j) || !InMask(i + 1, j) || !InMask(i, j - 1) || !InMask(i, j + 1);
                    o.C = edge ? _socket[2] : j < 3 ? _socket[1] : _socket[0];
                });

            if (_t < Split)
            {
                float beat = _t < Hit ? 1f + 0.08f * Math.Max(0f, (float)Math.Sin(_t * 22f)) : 1f;
                bool white = _t >= Hit && _t < Hit + 0.07f;
                DrawPart(p, 0, jx + tremble, jy, 0f, white, PxMath.Seg(_t, Crack, Split - 0.06f), 1f);
                p.Glow(0f, 0f, 18f * beat, _c[4], 0.3f + (white ? 0.5f : 0f));
                if (_t < Hit) PxSim.Sparkle(p, -6f, -5f, 2.5f * Math.Max(0f, (float)Math.Sin(_t * 22f)), _c[7], _c[6], 0.3f);
            }
            else
            {
                float fade = 1f - PxMath.Seg(_t, 0.9f, 1.0f);
                bool white = _t < Split + 0.05f;
                if (fade > 0f) foreach (var h in _halves) DrawPart(p, h.S, h.X, h.Y, h.A, white, 0f, fade);
                float rk = (_t - Split) / 0.3f;
                if (rk < 1f)
                    PxArt.Ring(p, 0f, 0f, 8f + 16f * PxMath.OutCubic(rk), Math.Max(1f, 2f * (1f - rk)),
                        rk < 0.3f ? PxColor.White : _c[5], 1.2f - rk);
            }
            _bits.Draw(p);
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
