using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 解离（上游 src/fx/scifi/warp-out.js 的移植）：轮廓闪入、白帧爆闪、身体从头往下碎成光，
    /// 一束光柱把碎光抬离地面并收束。128×168、原点 (64,128)、时长 2.6s 一次性、30fps、地面底。
    /// 角色掩膜按前序（PxFreeze）内联近似：HERO2 24×38 ASCII 位图 + DUMMY_PAL。
    /// 光柱/地面池/粒子为可独立部分，身体碎光部分用内联掩膜兜底。
    /// 轮廓闪烁与碎光配方改编自 Sprite Fusion 开源 blink（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxWarpOut : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 168;
        public const int FrameOx = 64;
        public const int FrameOy = 128;
        public const float Duration = 2.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("warp-out", "解离",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float FLASH = 0.42f, BREAK0 = 0.5f, BREAK1 = 1.1f, LIFT = 1.3f, GONE = 1.62f;
        private const float TOP = -FrameOy;

        private static readonly string[] Hero2 =
        {
            "...........kkk..........",
            "..........kAABk.........",
            ".........kAAABJk........",
            ".........kABBJJk........",
            ".........kBBBJCDk.......",
            ".........kBCJDDDk.......",
            ".........kkJJJDk........",
            ".......kkkkABBJCkk......",
            "......kAABCJBCCCkDk.....",
            "......kABBCJCCCmDkDk....",
            "......kBBCDDJCDDDkDk....",
            "......kABCDJDDDDDkk.....",
            ".....kAABDkDDDDJkk......",
            ".....kABCDkDDJJGkk......",
            ".....kABCkJJJGGGkk......",
            "....kJJCDkFFFGGGk.......",
            "....kAJJDkJJJGGGk.......",
            "....kJCJJkABBJGGk.......",
            ".....kJCCkBBCDJJJk......",
            ".....kCCCJBBCDJJDk......",
            ".....kCCCDJCCDkJDDk.....",
            "......kCDDJBCDkDDDk.....",
            ".......kDJJJCDkDDDkk....",
            ".......kJBCJCDkDDDkk....",
            ".......kBDJBCDkCDDkk....",
            "........kJJBCDkCDDk.....",
            "........kBBBCDkCCDDk....",
            "........kBBBCDkCCDDk....",
            ".........kBBCDkJDDDk....",
            "........kBJJJJkCJJJk....",
            "........kBBCCDkCCDDk....",
            "........kBBCDDkCDDk.....",
            "........kBBCDkCCDDk.....",
            "........kBCCDkCCDDk.....",
            "........kBCDDkCDDDk.....",
            ".......kJBCJkkkDJkkkk...",
            ".......kAJJAAAAkCCCCCk..",
            "........kkkkkkkkkkkkk...",
        };

        private static uint Pal(char ch)
        {
            switch (ch)
            {
                case 'k': return PxColor.Hex("#0e0c14");
                case 'A': return PxColor.Hex("#e4e6ec");
                case 'B': return PxColor.Hex("#b6b9c3");
                case 'C': return PxColor.Hex("#868995");
                case 'D': return PxColor.Hex("#5c5e6a");
                case 'E': return PxColor.Hex("#6e707c");
                case 'F': return PxColor.Hex("#4b4d58");
                case 'G': return PxColor.Hex("#34353f");
                case 'J': return PxColor.Hex("#2a2b33");
                case 'm': return PxColor.Hex("#f53cd1");
                default: return 0u;
            }
        }

        private sealed class Bit
        {
            public float X, Y, X0, Y0, VX, VY, Tr, J;
            public uint C;
            public bool Free, Rim;
        }

        private readonly uint[] _C;
        private readonly int _Wm, _H, _Ax, _Ay;
        private readonly bool[,] _mask;
        private readonly List<Bit> _bits;
        private readonly List<(float X, float Y)> _edge;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;
        private bool _flashed, _lifted;

        public PxWarpOut() : this(null, 4) { }

        public PxWarpOut(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#0b1030"), PxColor.Hex("#152a63"), PxColor.Hex("#1d4f9e"), PxColor.Hex("#2582d2"),
                PxColor.Hex("#36b9ee"), PxColor.Hex("#8ae8ff"), PxColor.Hex("#d4fbff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _seed = seed;
            _r = new PxMath.Rng(seed);

            _H = Hero2.Length;
            _Wm = Hero2[0].Length;
            _Ax = -_Wm / 2;
            _Ay = -_H;
            _mask = new bool[_H, _Wm];
            for (int y = 0; y < _H; y++)
                for (int x = 0; x < _Wm; x++)
                    _mask[y, x] = (x < Hero2[y].Length && Hero2[y][x] != '.');

            bool On(int x, int y) => x >= 0 && y >= 0 && x < _Wm && y < _H && _mask[y, x];
            _bits = new List<Bit>();
            _edge = new List<(float, float)>();
            for (int my = -1; my <= _H; my++)
                for (int mx = -1; mx <= _Wm; mx++)
                {
                    if (On(mx, my))
                    {
                        float x = _Ax + mx, y = _Ay + my;
                        float tr = BREAK0 + (my / (float)_H) * (BREAK1 - BREAK0 - 0.12f) + _r.Range(0f, 0.12f);
                        bool rim = !On(mx - 1, my) || !On(mx + 1, my) || !On(mx, my - 1) || !On(mx, my + 1);
                        uint c = Pal(Hero2[my][mx]) != 0u ? Pal(Hero2[my][mx]) : _C[3];
                        _bits.Add(new Bit { X = x, Y = y, X0 = x, Y0 = y, Tr = tr, C = c, Rim = rim, J = _r.Next(), Free = false });
                    }
                    else if (On(mx - 1, my) || On(mx + 1, my) || On(mx, my - 1) || On(mx, my + 1))
                        _edge.Add((_Ax + mx, _Ay + my));
                }

            _ps = new PxParticles(seed, _ => 0f, new[] { PxColor.White, _C[6], _C[5], _C[4] });
            _lights = new PxLights();
        }

        private float Width()
        {
            float t = _t;
            if (t < BREAK0) return 0f;
            if (t < LIFT) return 2f + 7f * PxMath.OutCubic(PxMath.Clamp((t - BREAK0) / 0.35f));
            return PxMath.Lerp(9f, 0.6f, PxMath.InCubic(PxMath.Clamp((t - LIFT) / (GONE - LIFT))));
        }

        private float Foot() => _t < LIFT ? 0f
            : PxMath.Lerp(0f, TOP, PxMath.InQuad(PxMath.Clamp((_t - LIFT) / (GONE - LIFT))));

        public void Update(float dt)
        {
            float t = _t += dt;

            if (t < FLASH - 0.05f && _r.Chance(0.7f))
            {
                float a = _r.Range(0f, PxMath.TAU), Dd = _r.Range(26f, 48f), T = _r.Range(0.16f, 0.26f);
                float v = (Dd * 3f) / ((float)Math.Exp(3f * T) - 1f);
                const float cy = -19f;
                _ps.Spawn(PxKind.Streak, (float)Math.Cos(a) * Dd, cy + (float)Math.Sin(a) * Dd * 0.8f,
                    -(float)Math.Cos(a) * v, -(float)Math.Sin(a) * v * 0.8f, T, _r.Chance(0.5f) ? _C[6] : _C[5]);
            }

            if (t >= FLASH && !_flashed)
            {
                _flashed = true;
                _lights.Add(0f, -20f, 80f, _C[4], 0.9f, 0.5f);
                _lights.Add(0f, -20f, 30f, PxColor.White, 0.8f, 0.12f);
                for (int i = 0; i < 14; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-14f, 14f), -_r.Range(2f, 40f), _r.Range(-20f, 20f), -_r.Range(10f, 40f),
                        _r.Range(0.3f, 0.6f), _r.Chance(0.5f) ? PxColor.White : _C[6], _r.Range(0.8f, 1.8f));
            }

            for (int i = _bits.Count - 1; i >= 0; i--)
            {
                var b = _bits[i];
                if (t < b.Tr) continue;
                if (!b.Free)
                {
                    b.Free = true;
                    float ox = b.X + 0.5f, oy = b.Y + 19f;
                    b.VX = ox * _r.Range(1.5f, 4f) + _r.Range(-10f, 10f);
                    b.VY = oy * _r.Range(0.5f, 1.5f) - _r.Range(10f, 40f);
                }
                b.VY -= 560f * dt;
                b.VX += (-(b.X + 0.5f) * 14f - b.VX * 3f) * dt;
                b.X += b.VX * dt;
                b.Y += b.VY * dt;
                if (b.Y < TOP + 2f) _bits.RemoveAt(i);
            }

            if (t >= LIFT && !_lifted)
            {
                _lifted = true;
                _lights.Add(0f, -2f, 40f, _C[4], 0.7f, 0.3f);
                for (int i = 0; i < 22; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.4f, 1.4f), sp = _r.Range(80f, 220f);
                    _ps.Spawn(PxKind.Spark, _r.Range(-3f, 3f), -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.2f, 0.55f));
                }
                for (int i = 0; i < 16; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-10f, 10f), -_r.Range(4f, 70f), _r.Range(-6f, 6f), -_r.Range(10f, 30f),
                        _r.Range(0.5f, 0.95f), _r.Chance(0.4f) ? PxColor.White : _C[6], _r.Range(0.6f, 1.6f), _r.Range(0f, 0.3f));
            }

            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float k = PxMath.Clamp(t / FLASH);
            float fade = 1f - PxMath.Smooth(LIFT, LIFT + 0.6f, t);
            if (fade > 0f)
                PxSim.Band(p, 0f, 0f, PxMath.Lerp(30f, 14f, PxMath.OutCubic(k)), 0.16f, 1.5f, (0.4f + 0.6f * k) * fade,
                    new uint[] { _C[3], _C[4], _C[5], _C[6] }, g => Math.Sin(g) < 0);

            float w = Width(), f = Foot();
            if (w > 0.3f && t < GONE)
            {
                for (int y = (int)Math.Floor(TOP); y < f; y++)
                {
                    if (y >= f && t >= LIFT) break;
                    for (int x = (int)Math.Floor(-w) - 1; x <= (int)Math.Ceiling(w); x++)
                    {
                        float q = Math.Abs(x + 0.5f) / w;
                        if (q > 1f + 1f / w) continue;
                        if (w < 2.2f) p.Px(x, y, q < 0.7f ? PxColor.White : _C[6]);
                        else if (q > 1f) p.Dot(x, y, _C[4], 0.5f);
                        else if (q > 1f - 1.2f / w) p.Px(x, y, _C[6]);
                        else p.Blend(x + 0.5f, y + 0.5f, _C[5], 0.12f + 0.25f * q * q);
                    }
                    if ((y & 7) == 0) p.Glow(0f, y, Math.Min(w * 2.5f + 6f, y - TOP + 2f), _C[4], 0.28f);
                }
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float k = PxMath.Clamp(t / FLASH);
            float fade = 1f - PxMath.Smooth(LIFT, LIFT + 0.6f, t);
            if (fade > 0f)
                PxSim.Band(p, 0f, 0f, PxMath.Lerp(30f, 14f, PxMath.OutCubic(k)), 0.16f, 1.5f, (0.4f + 0.6f * k) * fade,
                    new uint[] { _C[3], _C[5], _C[6], PxColor.White }, g => Math.Sin(g) >= 0);

            if (t < FLASH)
            {
                int fr = (int)Math.Floor(t * 24f);
                foreach (var (x, y) in _edge)
                    if (PxMath.Rand((int)x, (int)y, fr) < 0.25f + 0.7f * k)
                        p.Px(x, y, k > 0.7f && PxMath.Rand((int)x, (int)y, fr, 1) < 0.5f ? PxColor.White : _C[5]);
                p.Glow(0f, -20f, 26f, _C[4], 0.4f * k);
            }

            foreach (var b in _bits)
            {
                if (b.Free || t < FLASH) continue;
                float a = t - FLASH;
                bool scan = (((b.Y + (int)Math.Floor(t * 40f)) % 4) + 4) % 4 == 0;
                uint c = a < 0.07f ? PxColor.White : a < 0.16f ? _C[6] : b.Rim ? _C[6]
                    : PxColor.Mix(b.C, scan ? _C[6] : _C[5], scan ? 0.6f : 0.45f);
                p.Px(b.X, b.Y, b.Tr - t < 0.06f ? PxColor.White : c);
            }

            foreach (var b in _bits)
            {
                if (!b.Free) continue;
                float sp = Math.Abs(b.VY);
                float L = Math.Min(8f, sp * 0.02f);
                float u = PxMath.Clamp((b.Y - TOP) / (b.Y0 - TOP));
                uint head = u > 0.75f ? PxColor.White : u > 0.4f ? _C[6] : _C[5];
                if (L >= 1f && b.J < 0.33f)
                    p.Line(b.X, b.Y, b.X - b.VX * 0.01f, b.Y + L, s => s < 0.25f ? head : s < 0.6f ? _C[5] : _C[3]);
                else if (b.J < 0.75f || u > 0.6f)
                    p.Px(b.X, b.Y, b.J > 0.9f ? PxColor.White : head);
            }

            if (t >= FLASH && t < FLASH + 0.12f)
                PxSim.Sparkle(p, 0f, -20f, 10f * (1f - (t - FLASH) / 0.12f), _C[6], _C[5], 0.6f);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
