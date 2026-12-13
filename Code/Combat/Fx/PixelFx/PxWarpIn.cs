using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 降临（上游 src/fx/scifi/warp-in.js 的移植）：光柱砸下、环沿光锥下行、扫描线从头到脚把身体逐像素点亮，
    /// 白热点冷却成自身配色，最后光柱收束成火花。192×168、原点 (96,128)、时长 3s 一次性、30fps、地面底。
    /// 角色掩膜按前序（PxFreeze）内联近似：HERO2 24×38 ASCII 位图 + DUMMY_PAL。
    /// 光柱/环/地面池/粒子为可独立部分，身体建体部分用内联掩膜兜底。
    /// 光柱与环的配方改编自 Sprite Fusion 开源圣光（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxWarpIn : IPxEffect
    {
        public const int FrameW = 192;
        public const int FrameH = 168;
        public const int FrameOx = 96;
        public const int FrameOy = 128;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("warp-in", "降临",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float W = 15f;
        private const float SLAM = 0.34f, OPEN = 0.52f, SCAN0 = 0.62f, SCAN1 = 1.4f;
        private const float COOL = 0.42f, DONE = SCAN1 + COOL, CLOSE = 1.9f, SNAP = 2.16f;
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

        private sealed class BodyPx
        {
            public float X, Y;
            public uint C;
            public bool Edge;
            public float Ts, J;
        }

        private readonly uint[] _C;
        private readonly int _Wm, _H, _Ax, _Ay;
        private readonly bool[,] _mask;
        private readonly List<BodyPx> _body;
        private readonly Dictionary<int, float[]> _rows;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMath.Rng _r;
        private readonly List<float> _rings;
        private readonly int _seed;
        private float _t;
        private bool _slammed, _snapped;
        private float _nextRing = SLAM + 0.08f;
        private int _lastRow;

        public PxWarpIn() : this(null, 3) { }

        public PxWarpIn(uint[] palette, int seed)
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
            _body = new List<BodyPx>();
            _rows = new Dictionary<int, float[]>();
            for (int my = 0; my < _H; my++)
                for (int mx = 0; mx < _Wm; mx++)
                {
                    if (!_mask[my, mx]) continue;
                    int i = my * _Wm + mx;
                    bool edge = !On(mx - 1, my) || !On(mx + 1, my) || !On(mx, my - 1) || !On(mx, my + 1);
                    float x = _Ax + mx, y = _Ay + my;
                    uint c = Pal(Hero2[my][mx]) != 0u ? Pal(Hero2[my][mx]) : _C[2];
                    _body.Add(new BodyPx { X = x, Y = y, C = c, Edge = edge, Ts = ScanT(y, _Ay), J = PxMath.Rand(seed, mx, my) });
                    if (!_rows.TryGetValue((int)y, out var r)) r = new[] { x, x };
                    _rows[(int)y] = new[] { Math.Min(r[0], x), Math.Max(r[1], x) };
                }

            _ps = new PxParticles(seed, _ => 0f, new[] { PxColor.White, _C[6], _C[5], _C[3] }, _C[5]);
            _lights = new PxLights();
            _rings = new List<float>();
            _lastRow = _Ay - 3;
        }

        private static float InOutSine(float t) => -(float)(Math.Cos(Math.PI * t) - 1.0) / 2f;

        private float ScanY(float t, float y0) => PxMath.Lerp(y0 - 2f, 1f,
            InOutSine(PxMath.Clamp((t - SCAN0) / (SCAN1 - SCAN0))));

        private float ScanT(float y, float y0)
        {
            float v = PxMath.Clamp((y + 0.5f - (y0 - 2f)) / (3f - y0), 0f, 1f);
            return SCAN0 + ((SCAN1 - SCAN0) * (float)Math.Acos(1f - 2f * v)) / (float)Math.PI;
        }

        private float WidthAt(float t)
        {
            if (t < SLAM) return 0f;
            if (t < CLOSE) return W * (1f + 0.45f * (float)Math.Exp(-(t - SLAM) * 14f) + 0.03f * (float)Math.Sin(t * 31f));
            return PxMath.Lerp(W, 0.7f, PxMath.OutCubic(PxMath.Clamp((t - CLOSE) / (SNAP - CLOSE))));
        }

        public void Update(float dt)
        {
            float t = _t += dt;
            if (t < SLAM - 0.04f)
            {
                if (_r.Chance(0.8f))
                {
                    float a = _r.Range(-(float)Math.PI * 0.95f, -(float)Math.PI * 0.05f);
                    float Dd = _r.Range(30f, 64f), T = _r.Range(0.18f, 0.28f);
                    float v = (Dd * 3f) / ((float)Math.Exp(3f * T) - 1f);
                    float x = (float)Math.Cos(a) * Dd, y = (float)Math.Sin(a) * Dd * 0.8f - 2f;
                    float l = (float)Math.Sqrt(x * x + (y + 2f) * (y + 2f)) == 0f ? 1f : (float)Math.Sqrt(x * x + (y + 2f) * (y + 2f));
                    _ps.Spawn(PxKind.Streak, x, y, (-x / l) * v, (-(y + 2f) / l) * v, T,
                        _r.Chance(0.5f) ? _C[6] : _C[5]);
                }
                if (_r.Chance(0.12f))
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Vapour, s * _r.Range(30f, 56f), -_r.Range(0f, 2f), -s * _r.Range(40f, 70f), -_r.Range(0f, 4f),
                        _r.Range(0.3f, 0.45f), _C[5], _r.Range(2f, 3f));
                }
            }

            if (t >= SLAM && !_slammed)
            {
                _slammed = true;
                _lights.Add(0f, -40f, 120f, _C[4], 1f, 0.55f);
                _lights.Add(0f, -10f, 44f, PxColor.White, 0.9f, 0.14f);
                for (int i = 0; i < 34; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Sign() * _r.Range(0.35f, 1.45f);
                    float sp = _r.Range(110f, 270f);
                    _ps.Spawn(PxKind.Spark, _r.Range(-W, W) * 0.6f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.25f, 0.75f));
                }
                for (int i = 0; i < 18; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Vapour, s * _r.Range(4f, 18f), -_r.Range(0f, 4f), s * _r.Range(40f, 150f), -_r.Range(2f, 18f),
                        _r.Range(0.5f, 0.95f), _r.Chance(0.6f) ? _C[6] : _C[5], _r.Range(3f, 6f));
                }
                for (int i = 0; i < 10; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-W, W) * 1.3f, -_r.Range(2f, 40f), _r.Range(-20f, 20f), -_r.Range(10f, 40f),
                        _r.Range(0.4f, 0.8f), _r.Chance(0.5f) ? PxColor.White : _C[6], _r.Range(1f, 2.2f));
            }

            if (_slammed && t < CLOSE)
            {
                if (t >= _nextRing) { _rings.Add(_nextRing); _nextRing += 0.17f; }
                float w = WidthAt(t);
                if (_r.Chance(0.5f))
                    _ps.Spawn(PxKind.Streak, _r.Range(-0.8f, 0.8f) * w, TOP + _r.Range(9f, 36f), 0f, _r.Range(60f, 110f),
                        _r.Range(0.3f, 0.45f), _r.Chance(0.5f) ? PxColor.White : _C[6]);
                if (_r.Chance(0.18f))
                    _ps.Spawn(PxKind.Star, _r.Sign() * w * _r.Range(0.8f, 1.3f), -_r.Range(4f, 70f), 0f, -_r.Range(5f, 20f),
                        _r.Range(0.3f, 0.6f), _C[6], _r.Range(0.6f, 1.8f));
                if (_r.Chance(0.1f))
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Vapour, s * _r.Range(8f, 16f), -_r.Range(0f, 3f), s * _r.Range(20f, 50f), -_r.Range(2f, 8f),
                        _r.Range(0.5f, 0.8f), _C[5], _r.Range(2.5f, 4f));
                }
            }

            if (t > SCAN0 && t < SCAN1)
            {
                int y = (int)Math.Floor(ScanY(t, _Ay));
                if (y != _lastRow)
                {
                    _lastRow = y;
                    if (_rows.TryGetValue(y, out var r) && _r.Chance(0.7f))
                    {
                        float[,] ends = { { r[0], -1f }, { r[1] + 1f, 1f } };
                        for (int e = 0; e < 2; e++)
                            if (_r.Chance(0.6f))
                                _ps.Spawn(PxKind.Mote, ends[e, 0], y, ends[e, 1] * _r.Range(40f, 90f), _r.Range(-20f, 10f),
                                    _r.Range(0.15f, 0.3f), _r.Chance(0.5f) ? PxColor.White : _C[6], 0.6f);
                    }
                }
            }

            if (t >= DONE && t - dt < DONE)
            {
                for (int i = 0; i < 6; i++)
                {
                    var b = _body[(int)Math.Floor(_r.Next() * _body.Count)];
                    _ps.Spawn(PxKind.Star, b.X + 0.5f, b.Y + 0.5f, _r.Range(-6f, 6f), -_r.Range(6f, 20f),
                        _r.Range(0.4f, 0.8f), _r.Chance(0.5f) ? PxColor.White : _C[6], _r.Range(1f, 2f));
                }
            }

            if (t >= SNAP && !_snapped)
            {
                _snapped = true;
                _lights.Add(0f, -1f, 32f, _C[4], 0.5f, 0.25f);
                _lights.Add(0f, -1f, 10f, PxColor.White, 0.5f, 0.08f);
                for (int i = 0; i < 22; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.4f, 1.4f), sp = _r.Range(90f, 260f);
                    _ps.Spawn(PxKind.Spark, _r.Range(-2f, 2f), -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.2f, 0.6f));
                }
                for (int i = 0; i < 12; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-16f, 16f), -_r.Range(0f, 46f), _r.Range(-10f, 10f), -_r.Range(8f, 26f),
                        _r.Range(0.5f, 0.9f), _r.Chance(0.5f) ? PxColor.White : _C[6], _r.Range(0.6f, 1.8f));
                for (int i = 0; i < 18; i++)
                    _ps.Spawn(_r.Chance(0.6f) ? PxKind.Star : PxKind.Mote, _r.Range(-6f, 6f), -_r.Range(10f, 100f),
                        _r.Range(-6f, 6f), -_r.Range(14f, 40f), _r.Range(0.5f, 0.75f),
                        _r.Chance(0.4f) ? PxColor.White : _r.Chance(0.5f) ? _C[6] : _C[5], _r.Range(0.5f, 1.4f), _r.Range(0f, 0.25f));
            }

            _ps.Update(dt);
            _lights.Update(dt);
        }

        private void Column(PxPainter p)
        {
            float t = _t, w = WidthAt(t);
            if (w <= 0.05f || t > SNAP + 0.14f) return;
            float bottom;
            if (t - SLAM < 0.06f) bottom = PxMath.Lerp(TOP, 0f, PxMath.InCubic(PxMath.Clamp((t - SLAM) / 0.06f) * 0.5f + 0.5f));
            else if (t > SNAP) bottom = PxMath.Lerp(0f, TOP, PxMath.OutExpo((t - SNAP) / 0.14f));
            else bottom = 0f;

            bool hero = t - SLAM < 0.07f;
            float hollow = 0.78f * PxMath.Smooth(OPEN - 0.16f, OPEN, t);
            float thin = 1f - PxMath.Clamp((w - 1.5f) / (W - 1.5f));
            for (int y = (int)Math.Floor(TOP); y < bottom; y++)
            {
                float pulse = ((((y - TOP) * 0.028f - t * 2.6f) % 1f) + 1f) % 1f < 0.09f ? 1f : 0f;
                for (int x = (int)Math.Floor(-w * 1.35f); x <= (int)Math.Ceiling(w * 1.35f); x++)
                {
                    float q = Math.Abs(x + 0.5f) / w;
                    if (q > 1.35f) continue;
                    if (hero)
                    {
                        p.Dot(x, y, q < 0.55f ? PxColor.White : q < 0.8f ? _C[6] : q < 1f ? _C[5] : _C[4],
                            q < 1f ? 1f : (1.35f - q) / 0.35f);
                        continue;
                    }
                    if (w < 2.4f)
                    {
                        p.Dot(x, y, q < 0.7f ? PxColor.White : _C[6], q < 1f ? 1f : (1.35f - q) / 0.35f);
                        continue;
                    }
                    float strand = 0f;
                    for (int s = 0; s < 5; s++)
                        if (Math.Abs((x + 0.5f) / w - (PxMath.Rand(_seed, s) - 0.5f) * 1.3f - 0.06f * (float)Math.Sin(t * (1.5f + s) + s * 2f)) < 0.05f) strand = 1f;
                    if (q < hollow) p.Blend(x + 0.5f, y + 0.5f, strand > 0f || pulse > 0f ? _C[6] : _C[5],
                        PxMath.Clamp(0.12f + 0.3f * q * q + 0.3f * strand + 0.25f * pulse + 0.7f * thin));
                    else if (q < 0.78f)
                    {
                        int lvl = Math.Max(0, (q < 0.22f ? 0 : q < 0.45f ? 1 : 2) - (int)pulse - (int)strand);
                        p.Px(x, y, lvl == 0 ? PxColor.White : _C[7 - lvl]);
                    }
                    else if (q < 0.96f) p.Px(x, y, q > 0.86f && q < 0.93f ? PxColor.White : _C[6]);
                    else p.Dot(x, y, q < 1.1f ? _C[5] : _C[4], (1.35f - q) / 0.39f);
                }
                if ((y & 7) == 0)
                {
                    float r = Math.Min(w + 8f, y - TOP + 2f);
                    if (hollow < 0.4f) p.Glow(0f, y, Math.Min(w * 2.6f + 6f, y - TOP + 2f), _C[4], hero ? 0.55f : 0.32f);
                    else foreach (var s in new[] { -1f, 1f }) p.Glow(s * (w + 3f), y, r, _C[4], 0.24f);
                }
            }
        }

        private void Ring(PxPainter p, bool near)
        {
            float t = _t, w = WidthAt(t);
            foreach (var r in _rings)
            {
                float k = (t - r) / 0.5f;
                if (k < 0f || k >= 1f) continue;
                float y = PxMath.Lerp(TOP + 6f, -1f, PxMath.InQuad(k));
                float rx = w * 1.18f + 1f;
                uint c = k < 0.25f ? PxColor.White : _C[6];
                PxSim.Band(p, 0f, y, rx, 2.6f / rx, 1.5f, 1f, new uint[] { _C[3], _C[5], c, PxColor.White },
                    g => Math.Sin(g) >= 0 == near);
                if (near) p.Glow(0f, y, rx + 6f, _C[5], 0.25f);
            }
        }

        private void Floor(PxPainter p, bool near)
        {
            float t = _t;
            float on = t < SLAM ? PxMath.Smooth(0f, SLAM, t) * 0.5f : 1f - PxMath.Smooth(SNAP, SNAP + 0.5f, t);
            if (!near && on > 0.01f)
            {
                float rx = W * 1.9f + (t < SLAM ? 0f : 2f * (float)Math.Sin(t * 6f)), ry = 4f;
                for (int y = -4; y <= 4; y++)
                    for (int x = (int)Math.Floor(-rx); x <= (int)Math.Ceiling(rx); x++)
                    {
                        float d = (float)Math.Sqrt(((x + 0.5f) / rx) * ((x + 0.5f) / rx) + ((y + 0.5f) / ry) * ((y + 0.5f) / ry));
                        if (d > 1f) continue;
                        p.Dot(x, y, d < 0.35f ? _C[7] : d < 0.6f ? _C[6] : d < 0.85f ? _C[5] : _C[4],
                            on * PxMath.Clamp((1.05f - d) * 2.4f));
                    }
                foreach (var x in new[] { -rx * 0.6f, 0f, rx * 0.6f }) p.Glow(x, -1f, rx * 1.3f, _C[4], 0.3f * on);
            }
            bool Keep(float g) => Math.Sin(g) >= 0 == near;
            foreach (var r in _rings)
            {
                float k = (t - r - 0.5f) / 0.35f;
                if (k >= 0f && k < 1f) PxSim.Band(p, 0f, 0f, W * (1.2f + 1.3f * PxMath.OutCubic(k)), 0.16f, 1.5f, 1f - k,
                    new[] { _C[3], _C[4], _C[5], _C[6] }, Keep);
            }
            foreach (var dd in new[] { (0f, 1f), (0.08f, 0.65f) })
            {
                float k = (t - SLAM - dd.Item1) / 0.55f;
                if (k >= 0f && k < 1f) PxSim.Band(p, 0f, 0.5f, 92f * dd.Item2 * PxMath.OutCubic(k), 0.16f,
                    Math.Max(1f, 5f * (1f - k)), 1.15f - k, new[] { _C[3], _C[5], _C[6], PxColor.White }, Keep, k < 0.25f);
            }
            float kk = (t - SNAP) / 0.45f;
            if (kk >= 0f && kk < 1f) PxSim.Band(p, 0f, 0f, 10f + 26f * PxMath.OutCubic(kk), 0.16f, 2f * (1f - kk) + 0.5f,
                1.1f - kk, new[] { _C[4], _C[5], _C[6], PxColor.White }, Keep, kk < 0.3f);
        }

        private void Hero(PxPainter p)
        {
            float t = _t;
            if (t >= DONE || t < SCAN0 - 0.2f) return;
            int blink = (int)Math.Floor(t * 24f);
            foreach (var b in _body)
            {
                float a = t - b.Ts;
                if (a < 0f)
                {
                    if (b.Edge && PxMath.Rand((int)b.X, (int)b.Y, blink) < 0.6f)
                        p.Dot(b.X, b.Y, _C[1], 0.8f * PxMath.Smooth(SCAN0 - 0.25f, SCAN0 - 0.05f, t));
                    continue;
                }
                float k = a / COOL;
                float dx = a < 0.06f && b.J < 0.3f ? (b.J < 0.15f ? -1f : 1f) : 0f;
                p.Px(b.X + dx, b.Y, k < 0.18f ? PxColor.White : k < 0.45f ? PxColor.Mix(b.C, _C[6], 0.72f)
                    : k < 0.75f ? PxColor.Mix(b.C, _C[5], 0.38f) : b.C);
                if (k < 0.5f) p.Light(b.X + dx, b.Y, _C[5], 0.22f * (1f - k / 0.5f));
            }
        }

        private void Scanline(PxPainter p)
        {
            float t = _t;
            if (t < SCAN0 || t > SCAN1) return;
            int y = (int)Math.Floor(ScanY(t, _Ay));
            float w = WidthAt(t) * 1.5f;
            _rows.TryGetValue(y, out var r);
            for (int x = (int)Math.Floor(-w); x <= (int)Math.Ceiling(w); x++)
            {
                bool inside = r != null && x >= r[0] && x <= r[1];
                p.Dot(x, y, inside ? PxColor.White : _C[6], inside ? 1f : 1f - Math.Abs(x + 0.5f) / (w + 1f));
            }
            p.GlowLine(-w, y, w, y, 5f, _C[5], 0.5f);
            if (r != null) foreach (var x in r) PxSim.Sparkle(p, x + 0.5f, y, 2f, _C[6], _C[5], 0.3f);
        }

        public void DrawBack(PxPainter p)
        {
            Floor(p, false);
            Ring(p, false);
            Column(p);
            float t = _t;
            if (t < SLAM)
            {
                float a = PxMath.Smooth(0f, SLAM * 0.8f, t) * 0.8f;
                float head = PxMath.Lerp(TOP, 0f, PxMath.OutCubic(PxMath.Clamp(t / (SLAM * 0.6f))));
                for (int y = (int)TOP; y < head; y++)
                    p.Dot(0f, y, (y & 1) == 0 ? _C[6] : _C[5], a * (0.35f + 0.65f * ((y - TOP) / -TOP)));
                p.Glow(0f, head, 10f, _C[5], 0.5f * a);
                float rx = PxMath.Lerp(34f, 12f, PxMath.OutCubic(t / SLAM)), k = PxMath.Smooth(0f, 0.15f, t);
                for (int i = 0; i < 48; i++)
                {
                    float g = (i / 48f) * PxMath.TAU + t * 3f;
                    if ((int)Math.Floor(i / 4f) % 2 != 0) continue;
                    p.Dot((float)Math.Cos(g) * rx, (float)Math.Sin(g) * rx * 0.16f, i % 4 == 0 ? PxColor.White : _C[5], k);
                }
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Hero(p);
            Scanline(p);
            Ring(p, true);
            Floor(p, true);
            float t = _t;
            if (t >= DONE && t < DONE + 0.3f)
            {
                float oa = 1f - (t - DONE) / 0.3f;
                foreach (var b in _body) if (b.Edge) p.Dot(b.X, b.Y, _C[6], oa);
            }
            if (t > SLAM && t < SLAM + 0.16f) PxSim.Sparkle(p, 0f, -2f, 12f * (1f - (t - SLAM) / 0.16f), _C[6], _C[5], 0.6f);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
