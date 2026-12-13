using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 巨兽破土（上游 src/fx/spawn/summon-rise.js 移植）：符文法阵在地面烧出，地面爆裂，
    /// 一头角兽自尘土与碎石中拱身升起，自下而上打光，直至双眼燃起。
    /// 176×116、原点 (88,94)、4.6s、30fps、地面底。
    /// 碎石/尘烟/余烬/火星配方改编自 Sprite Fusion 开源 explosion（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 兽体表在构造期一次性烘焙成 part/amb/down/rim/crease 数组，不每帧重算。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSummonRise : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 116;
        public const int FrameOx = 88;
        public const int FrameOy = 94;
        public const float Duration = 4.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("summon-rise", "巨兽破土",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float IGN = 0.5f, RUNES = 0.78f, BREAK = 1.05f, EYES = 2.3f, FADE = 3.4f;
        private const float SY = 0.3f, R0 = 36f, R1 = 27f;
        private const int W = 46, H = 46, N = W * H;

        private sealed class Rune { public float A; public List<List<float[]>> G; }
        private sealed class Rock { public int Dusted; }

        private readonly uint[] _C;
        private readonly uint[] _SH, _HR, _ST, _RUB;
        private readonly uint _dust, _soot;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _rocks;
        private readonly PxLights _lights;

        private readonly byte[] _part;
        private readonly float[] _amb, _down, _rim;
        private readonly byte[] _crease;
        private readonly List<int[]> _outline = new List<int[]>();
        private readonly List<int[]> _eyes = new List<int[]>();
        private readonly List<int[]> _tusks = new List<int[]>();
        private readonly List<float[]> _glints = new List<float[]>();
        private readonly List<Rune> _runes = new List<Rune>();
        private readonly List<List<float[]>> _cracks = new List<List<float[]>>();

        private readonly HashSet<int> _done = new HashSet<int>();
        private readonly HashSet<PxBit> _dusted = new HashSet<PxBit>();
        private float _t;

        public PxSummonRise() : this(null, 9) { }

        public PxSummonRise(uint[] palette = null, int seed = 9)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1a0608"), PxColor.Hex("#3d0c0c"), PxColor.Hex("#7a1a10"), PxColor.Hex("#c0381a"),
                PxColor.Hex("#f06a1e"), PxColor.Hex("#ffae3a"), PxColor.Hex("#ffe08a"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _SH = PxColor.Fit(new[] { PxColor.Hex("#060409"), PxColor.Hex("#0e0913"), PxColor.Hex("#170f1e"), PxColor.Hex("#211628"), PxColor.Hex("#2d2036") }, 5);
            _HR = PxColor.Fit(new[] { PxColor.Hex("#0c080c"), PxColor.Hex("#201820"), PxColor.Hex("#352a32"), PxColor.Hex("#4e3f48"), PxColor.Hex("#6e5c64") }, 5);
            _ST = PxColor.Fit(new[] { PxColor.Hex("#1a1424"), PxColor.Hex("#2b2639"), PxColor.Hex("#4a4263"), PxColor.Hex("#6c6488"), PxColor.Hex("#9a91b4") }, 5);
            _dust = PxColor.Mix(_ST[2], PxColor.Hex("#7a6c78"), 0.45f);
            _soot = PxColor.Hex("#2a1e2a");
            _RUB = new[] { _ST[0], _ST[1], PxColor.Mix(_ST[2], _C[2], 0.3f), PxColor.Mix(_ST[3], _C[4], 0.3f), PxColor.Mix(_ST[4], _C[5], 0.35f) };

            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _C[6], _C[5], _C[4], _C[3] });
            _rocks = new PxBits(x => 0f);
            _lights = new PxLights();

            _part = new byte[N];
            _amb = new float[N];
            _down = new float[N];
            _rim = new float[N];
            _crease = new byte[N];

            BuildBeast();
            BuildRunesAndCracks();
        }

        // ---------- 兽体烘焙（构造期一次性完成） ----------

        private void BuildBeast()
        {
            var parts = new byte[8][];
            for (int k = 0; k < 8; k++) parts[k] = new byte[N];
            int cur = 0;

            void Put(int x, int y)
            {
                if (x >= 0 && y >= 0 && x < W && y < H) parts[cur][y * W + x] = 1;
            }
            void Ell(float cx, float cy, float rx, float ry)
            {
                for (int y = (int)Math.Floor(cy - ry); y <= (int)Math.Ceiling(cy + ry); y++)
                    for (int x = (int)Math.Floor(cx - rx); x <= (int)Math.Ceiling(cx + rx); x++)
                    {
                        float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                        if (dx * dx + dy * dy <= 1) Put(x, y);
                    }
            }
            void Stroke(float[][] pts, float r0, float r1)
            {
                var L = new float[pts.Length];
                float total = 0;
                for (int i = 1; i < pts.Length; i++)
                {
                    L[i - 1] = (float)Math.Sqrt((pts[i][0] - pts[i - 1][0]) * (pts[i][0] - pts[i - 1][0]) + (pts[i][1] - pts[i - 1][1]) * (pts[i][1] - pts[i - 1][1]));
                    total += L[i - 1];
                }
                for (int i = 1, acc = 0; i < pts.Length; acc += (int)L[i - 1], i++)
                {
                    int n = (int)Math.Ceiling(L[i - 1] * 3) + 1;
                    for (int j = 0; j <= n; j++)
                    {
                        float u = j / (float)n, r = r0 + (r1 - r0) * ((acc + L[i - 1] * u) / total);
                        float px = pts[i - 1][0] + (pts[i][0] - pts[i - 1][0]) * u;
                        float py = pts[i - 1][1] + (pts[i][1] - pts[i - 1][1]) * u;
                        Ell(px, py, r, r);
                    }
                }
            }

            for (int s = -1; s <= 1; s += 2)
            {
                float X(float d) => W / 2f + s * d;
                cur = 1;
                Stroke(new[] { new[] { X(4), 11 }, new[] { X(8), 8 }, new[] { X(12), 6.5f }, new[] { X(15), 4 }, new[] { X(16), 1.5f }, new[] { X(15.2f), 0 } }, 2.3f, 0.45f);
                cur = 3;
                Ell(X(10), 16, 7, 5);
                Ell(X(8.5f), 19.5f, 5.5f, 4.2f);
                cur = 2;
                Stroke(new[] { new[] { X(14.5f), 16.5f }, new[] { X(17.5f), 22 }, new[] { X(18.5f), 28 } }, 4, 3.2f);
                Stroke(new[] { new[] { X(18.5f), 28 }, new[] { X(19), 33 }, new[] { X(19.2f), 36.5f } }, 3.4f, 2.8f);
                Ell(X(19.2f), 37.8f, 3, 2.3f);
                Stroke(new[] { new[] { X(17.2f), 39 }, new[] { X(16.6f), 41.8f } }, 0.9f, 0.4f);
                Stroke(new[] { new[] { X(19.2f), 39.5f }, new[] { X(19.3f), 42.6f } }, 0.9f, 0.4f);
                Stroke(new[] { new[] { X(21.2f), 38.8f }, new[] { X(22), 41.4f } }, 0.9f, 0.4f);
                cur = 6;
                Stroke(new[] { new[] { X(5.5f), 31 }, new[] { X(8), 37 }, new[] { X(7.5f), 42 } }, 4, 3);
                Ell(X(8.5f), 44.3f, 4.2f, 1.7f);
            }
            cur = 7;
            Stroke(new[] { new[] { W / 2f, 30 }, new[] { W / 2f + 0.5f, 36 }, new[] { W / 2f + 2.5f, 41.5f }, new[] { W / 2f + 7, 44.6f }, new[] { W / 2f + 12.5f, 44.2f }, new[] { W / 2f + 14.5f, 42.5f } }, 2.3f, 0.6f);
            cur = 4;
            Ell(W / 2f, 22.5f, 8.2f, 7.5f);
            cur = 5;
            Ell(W / 2f, 29.5f, 6.2f, 4.5f);
            cur = 0;
            Ell(W / 2f, 12.5f, 5.2f, 4.6f);
            Ell(W / 2f, 16, 4.2f, 2.8f);

            for (int i = 0; i < N; i++)
                for (int k = 0; k < 8; k++)
                    if (parts[k][i] != 0) { _part[i] = (byte)(k + 1); break; }

            bool On(int x, int y) => x >= 0 && y >= 0 && x < W && y < H && _part[y * W + x] > 0;

            float[] Blur(byte[] src)
            {
                var a = new float[N];
                for (int i = 0; i < N; i++) a[i] = src[i];
                var b = new float[N];
                for (int pass = 0; pass < 2; pass++)
                {
                    for (int y = 0; y < H; y++)
                        for (int x = 0; x < W; x++)
                        {
                            float s = 0;
                            for (int d = -2; d <= 2; d++) s += x + d >= 0 && x + d < W ? a[y * W + x + d] : 0;
                            b[y * W + x] = s / 5;
                        }
                    for (int y = 0; y < H; y++)
                        for (int x = 0; x < W; x++)
                        {
                            float s = 0;
                            for (int d = -2; d <= 2; d++) s += y + d >= 0 && y + d < H ? b[(y + d) * W + x] : 0;
                            a[y * W + x] = s / 5;
                        }
                }
                return a;
            }

            for (int k = 0; k < 8; k++)
            {
                var B = Blur(parts[k]);
                float At(int x, int y) => (x >= 0 && y >= 0 && x < W && y < H) ? B[y * W + x] : 0;
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int i = y * W + x;
                        if (_part[i] != k + 1) continue;
                        float gx = At(x + 1, y) - At(x - 1, y), gy = At(x, y + 1) - At(x, y - 1);
                        float g = (float)Math.Sqrt(gx * gx + gy * gy);
                        if (g < 1e-6f) g = 1e-6f;
                        float ox = -gx / g, oy = -gy / g, e = PxMath.Clamp(g / 0.28f);
                        _amb[i] = 0.42f + e * (0.4f * Math.Max(0, -oy) + 0.14f * Math.Max(0, -ox) - 0.3f * Math.Max(0, oy) - 0.08f * Math.Max(0, ox));
                        _down[i] = e * Math.Max(0, oy) * (Math.Abs(x + 0.5f - W / 2f) < 7 && y > 27 ? 0.3f : 1f);
                        int[,] off = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
                        for (int j = 0; j < 4; j++)
                        {
                            int nx = x + off[j, 0], ny = y + off[j, 1];
                            int j2 = ny * W + nx;
                            if (On(nx, ny) && _part[j2] > k + 1) _crease[i] = 1;
                        }
                    }
            }

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    if (!On(x, y)) continue;
                    float kk = !On(x, y + 1) ? 1 : !On(x, y + 2) ? 0.5f : 0;
                    _rim[y * W + x] = Math.Abs(x + 0.5f - W / 2f) < 7 && y > 27 ? kk * 0.3f : kk;
                }

            for (int y = -1; y <= H; y++)
                for (int x = -1; x <= W; x++)
                    if (!On(x, y) && (On(x - 1, y) || On(x + 1, y) || On(x, y - 1) || On(x, y + 1)))
                        _outline.Add(new[] { x, y });

            for (int s = -1; s <= 1; s += 2)
            {
                _eyes.Add(new[] { (int)Math.Round(W / 2f + s * 2.2f - 0.5f), 12 });
                _eyes.Add(new[] { (int)Math.Round(W / 2f + s * 3.2f - 0.5f), 12 });
                _tusks.Add(new[] { (int)Math.Round(W / 2f + s * 3.4f - 0.5f), 16 });
                _tusks.Add(new[] { (int)Math.Round(W / 2f + s * 3.6f - 0.5f), 15 });
            }
            _glints.Add(new[] { (float)((int)Math.Round(W / 2f - 2.7f - 0.5f) - W / 2), 12 - H });
            _glints.Add(new[] { (float)((int)Math.Round(W / 2f + 2.7f - 0.5f) - W / 2), 12 - H });
        }

        private void BuildRunesAndCracks()
        {
            var glyphs = new List<List<List<float[]>>>
            {
                new List<List<float[]>>
                {
                    new List<float[]> { new[] { 0f, -2f }, new[] { 0f, 2f } },
                    new List<float[]> { new[] { -1.5f, -1f }, new[] { 1.5f, 1f } },
                },
                new List<List<float[]>>
                {
                    new List<float[]> { new[] { -1.5f, 2f }, new[] { 0f, -2f }, new[] { 1.5f, 2f } },
                    new List<float[]> { new[] { -0.8f, 0.4f }, new[] { 0.8f, 0.4f } },
                },
                new List<List<float[]>>
                {
                    new List<float[]> { new[] { -1.5f, -2f }, new[] { -1.5f, 2f }, new[] { 1.5f, 2f } },
                    new List<float[]> { new[] { 0f, -2f }, new[] { 1.5f, -0.5f } },
                },
                new List<List<float[]>>
                {
                    new List<float[]> { new[] { 0f, -2f }, new[] { 0f, 2f } },
                    new List<float[]> { new[] { 0f, -2f }, new[] { 1.6f, -0.6f }, new[] { 0f, 0.6f } },
                },
                new List<List<float[]>>
                {
                    new List<float[]> { new[] { -1.5f, -2f }, new[] { 1.5f, 2f } },
                    new List<float[]> { new[] { 1.5f, -2f }, new[] { -1.5f, 2f } },
                    new List<float[]> { new[] { -1.5f, 0f }, new[] { 1.5f, 0f } },
                },
                new List<List<float[]>>
                {
                    new List<float[]> { new[] { -1.4f, -2f }, new[] { 1.4f, -2f }, new[] { -1.4f, 2f }, new[] { 1.4f, 2f } },
                },
            };
            for (int i = 0; i < 12; i++)
                _runes.Add(new Rune { A = (i / 12f) * PxMath.TAU + 0.13f, G = glyphs[(i * 5 + 2) % glyphs.Count] });

            for (int i = 0; i < 7; i++)
            {
                float a = (i / 7f) * PxMath.TAU + _r.Range(-0.25f, 0.25f), r = 3;
                var pts = new List<float[]> { new[] { 0f, 0f } };
                float len = _r.Range(R1 * 0.6f, R1 * 1.05f);
                while (r < len)
                {
                    r += _r.Range(2, 4);
                    a += _r.Range(-0.3f, 0.3f);
                    pts.Add(new[] { (float)Math.Cos(a) * r, (float)Math.Sin(a) * r * SY });
                }
                _cracks.Add(pts);
            }
        }

        private float Rise(float t)
        {
            if (t < BREAK) return 0f;
            float a = PxMath.OutCubic(PxMath.Clamp((t - BREAK) / 0.4f)) * 0.56f;
            float sag = 0.04f * (float)Math.Sin(PxMath.PI * PxMath.Clamp((t - BREAK - 0.42f) / 0.3f));
            float b = PxMath.OutBack(PxMath.Clamp((t - BREAK - 0.62f) / 0.45f), 1.4f) * 0.44f;
            return a - sag + b;
        }

        private float Heat(float t)
        {
            return PxMath.Smooth(0, IGN, t)
                * (1f - PxMath.Smooth(FADE, FADE + 0.8f, t))
                * (1f - 0.25f * PxMath.Smooth(EYES + 0.2f, EYES + 0.9f, t))
                * (0.85f + 0.15f * PxMath.Noise(t * 9, 3) + 0.5f * (float)Math.Exp(-((t - BREAK) * (t - BREAK)) / 0.02f) + 0.3f * (float)Math.Exp(-((t - EYES) * (t - EYES)) / 0.01f));
        }

        private bool Once(int k, float at)
        {
            if (_done.Contains(k) || _t < at) return false;
            _done.Add(k);
            return true;
        }

        private float Left(float a, float b) => Math.Max(0.05f, Math.Min(_r.Range(a, b), Duration - 0.1f - _t));

        public void Update(float dt)
        {
            _t += dt;
            float h = Heat(_t);

            if (_t < IGN)
            {
                float ph = (_t / IGN) * PxMath.PI;
                for (int s = -1; s <= 1; s += 2)
                {
                    float a = PxMath.PI / 2 + s * ph;
                    float y = (float)Math.Sin(a) * R0 * SY;
                    if (_r.Chance(0.5f))
                    {
                        if (y < -0.5f) _ps.Spawn(PxKind.Spark, (float)Math.Cos(a) * R0, y, _r.Range(-40, 40), -_r.Range(40, 130), _r.Range(0.2f, 0.45f));
                        else _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * R0, y, _r.Range(-20, 20), -_r.Range(30, 70), _r.Range(0.3f, 0.6f), _C[6], 1.4f);
                    }
                }
            }
            if (_t > 0.2f && _t < FADE + 0.6f && _r.Chance(0.2f * h))
            {
                float a = _r.Range(0, PxMath.TAU), r = _r.Pick(new[] { R0, R1, R0 });
                _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * r, (float)Math.Sin(a) * r * SY, _r.Range(-10, 10), -_r.Range(20, 50), Left(0.8f, 1.6f), _C[5], _r.Range(1, 1.8f));
            }
            if (_t > 0.15f && _r.Chance(0.4f * Math.Min(1, h)))
            {
                float a = _r.Range(0, PxMath.TAU), r = _r.Chance(0.7f) ? R0 : R1;
                bool front = _t < IGN ? Math.Abs(((a - PxMath.PI / 2 + PxMath.PI * 3) % PxMath.TAU) - PxMath.PI) < (_t / IGN) * PxMath.PI : true;
                if (front) _ps.Spawn(PxKind.Fire, (float)Math.Cos(a) * r, (float)Math.Sin(a) * r * SY - 0.5f, _r.Range(-4, 4), -_r.Range(6, 16), _r.Range(0.18f, 0.4f), 0u, _r.Range(0.8f, 1.6f) * Math.Min(1, h), 0f, _r.Chance(0.25f) ? PxFlag.Smokes : PxFlag.None);
            }
            if (_t > 0.3f && _t < FADE + 0.4f && _r.Chance(0.05f * h))
            {
                float a = _r.Range(0, PxMath.TAU);
                _ps.Spawn(PxKind.Smoke, (float)Math.Cos(a) * R0 * 0.9f, (float)Math.Sin(a) * R0 * SY - 1, _r.Range(-4, 4), -_r.Range(12, 24), Left(1.4f, 2.2f), 0u, _r.Range(2.2f, 3.4f));
            }

            if (Once(0, IGN)) _lights.Add(0, -4, 60, _C[4], 0.55f, 0.5f);
            if (Once(1, RUNES)) _lights.Add(0, -4, 50, _C[5], 0.5f, 0.35f);

            if (_t > RUNES && _t < BREAK && _r.Chance(0.35f))
                _ps.Spawn(PxKind.Grit, _r.Range(-R1, R1), -0.5f, _r.Range(-20, 20), -_r.Range(40, 120), _r.Range(0.5f, 0.9f), _r.Pick(new[] { _ST[2], _ST[3], _ST[4] }), 1f);
            if (_t > RUNES && _t < BREAK && _r.Chance(0.1f))
                _ps.Spawn(PxKind.Dust, _r.Range(-R1, R1), -1, _r.Range(-12, 12), -_r.Range(4, 12), _r.Range(0.4f, 0.7f), _dust, _r.Range(1.5f, 2.5f));

            if (Once(2, BREAK))
            {
                _lights.Add(0, -18, 64, _C[4], 0.9f, 0.6f);
                _lights.Add(0, -8, 26, _C[6], 0.8f, 0.14f);
                for (int i = 0; i < 18; i++)
                    _rocks.Add(new PxBit { Kind = PxBitKind.Chunk, X = _r.Range(-14, 14), Y = -2, VX = _r.Range(-75, 75), VY = -_r.Range(170, 320), G = 1f, Drag = 0.7f, Bounce = 0.32f, Life = _r.Range(1.6f, 2.4f), A = _r.Range(0, PxMath.TAU), VA = _r.Range(-14, 14), S = _r.Range(1.3f, 3), Ramp = _RUB });
                for (int i = 0; i < 60; i++)
                {
                    float u = _r.Range(-1, 1), a = -PxMath.PI / 2 + u * 0.7f, sp = _r.Range(80, 230) * (1 - 0.4f * Math.Abs(u));
                    _ps.Spawn(PxKind.Grit, u * 10, -1, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(1, 1.8f), _r.Pick(new[] { _ST[2], _ST[3], _ST[3], _ST[4] }), _r.Chance(0.4f) ? 2 : 1);
                }
                for (int i = 0; i < 12; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Smoke, s * _r.Range(2, 14), -_r.Range(1, 5), s * _r.Range(35, 100), -_r.Range(4, 24), _r.Range(1.2f, 2), _dust, _r.Range(3.5f, 6), _r.Range(0, 0.1f), PxFlag.Big);
                }
                for (int i = 0; i < 4; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Smoke, s * _r.Range(10, 18), -_r.Range(2, 8), s * _r.Range(10, 30), -_r.Range(40, 90), _r.Range(1.4f, 2.2f), _dust, _r.Range(4, 6.5f), _r.Range(0, 0.12f), PxFlag.Big);
                }
                for (int i = 0; i < 24; i++)
                {
                    float a = -PxMath.PI / 2 + _r.Range(-1.1f, 1.1f), sp = _r.Range(150, 360);
                    _ps.Spawn(PxKind.Spark, _r.Range(-6, 6), -2, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.25f, 0.65f));
                }
            }

            float rv = Rise(_t) - Rise(_t - dt);
            if (_t > BREAK && _t < BREAK + 1.2f && rv > 0)
            {
                if (_r.Chance(Math.Min(0.9f, rv * 140f)))
                {
                    var e = TopEdge();
                    if (e.Count > 0)
                    {
                        var pt = e[_r.Int(0, e.Count - 1)];
                        _ps.Spawn(PxKind.Grit, pt[0], pt[1], _r.Range(-25, 25), -_r.Range(10, 60), _r.Range(0.8f, 1.4f), _r.Pick(new[] { _ST[2], _ST[3], _ST[4] }), _r.Chance(0.3f) ? 2 : 1);
                    }
                }
                if (_r.Chance(Math.Min(0.8f, rv * 70f)))
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Smoke, s * _r.Range(10, 22), -_r.Range(1, 4), s * _r.Range(30, 80), -_r.Range(2, 12), _r.Range(1, 1.8f), _dust, _r.Range(3, 5.5f), 0f, PxFlag.Big);
                }
            }
            if (Once(3, BREAK + 0.64f))
            {
                _lights.Add(0, -10, 56, _C[4], 0.6f, 0.4f);
                for (int i = 0; i < 8; i++)
                    _rocks.Add(new PxBit { Kind = PxBitKind.Chunk, X = _r.Sign() * _r.Range(10, 22), Y = -2, VX = _r.Sign() * _r.Range(25, 70), VY = -_r.Range(90, 180), G = 1f, Drag = 0.7f, Bounce = 0.3f, Life = _r.Range(1.2f, 1.8f), A = _r.Range(0, PxMath.TAU), VA = _r.Range(-12, 12), S = _r.Range(1.2f, 2.4f), Ramp = _RUB });
            }

            if (Once(4, EYES))
            {
                foreach (var g in _glints)
                {
                    _lights.Add(g[0], g[1], 14, _C[6], 0.7f, 0.3f);
                    for (int i = 0; i < 5; i++) _ps.Spawn(PxKind.Spark, g[0], g[1], _r.Range(-90, 90), _r.Range(-90, 20), _r.Range(0.15f, 0.35f));
                }
                for (int i = 0; i < 10; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Dust, s * _r.Range(8, 20), -1, s * _r.Range(30, 80), -_r.Range(3, 10), _r.Range(0.4f, 0.8f), _dust, _r.Range(1.5f, 3));
                }
            }

            if (_t > FADE + 0.05f && _t < FADE + 0.75f && _r.Chance(0.45f))
            {
                int x = _r.Int(4, W - 5), y = _r.Int(2, H - 4);
                if (_part[y * W + x] != 0)
                {
                    float lx = x - W / 2f, ly = y - H;
                    _ps.Spawn(PxKind.Smoke, lx, ly, _r.Range(-6, 6), -_r.Range(10, 26), Left(0.9f, 1.5f), _soot, _r.Range(2, 3.4f));
                    if (_r.Chance(0.3f)) _ps.Spawn(PxKind.Ember, lx, ly, _r.Range(-10, 10), -_r.Range(15, 40), Left(0.6f, 1.2f), _C[4], 1f);
                }
            }

            _rocks.Update(dt);
            foreach (var b in _rocks.List)
                if (b.Rest && _dusted.Add(b))
                    for (int i = 0; i < 2; i++)
                        _ps.Spawn(PxKind.Dust, b.X + _r.Range(-1.5f, 1.5f), -0.5f, _r.Sign() * _r.Range(6, 30), -_r.Range(2, 12), _r.Range(0.3f, 0.6f), _dust, _r.Range(1.2f, 2.4f));
            _ps.Update(dt);
            _lights.Update(dt);
        }

        private List<float[]> TopEdge()
        {
            float off = H * (1 - Rise(_t));
            var pts = new List<float[]>();
            for (int x = 0; x < W; x++)
                for (int y = 0; y < H; y++)
                    if (_part[y * W + x] != 0)
                    {
                        float ly = y - H + off;
                        if (ly < 0) pts.Add(new[] { x - W / 2f, ly });
                        break;
                    }
            return pts;
        }

        public void DrawBack(PxPainter p)
        {
            float h = Heat(_t);
            if (h <= 0.01f) return;
            p.Glow(0, -2, 52, _C[4], 0.28f * h);
            p.Glow(0, -22, 72, _C[4], 0.1f * h);
            p.Glow(0, -1, 22, _C[5], 0.2f * h);

            float ck = PxMath.Smooth(RUNES, BREAK, _t) * (1f - PxMath.Smooth(FADE, FADE + 0.7f, _t));
            if (ck > 0f)
                foreach (var pts in _cracks)
                    for (int i = 1; i < pts.Count; i++)
                    {
                        float u = i / (float)pts.Count;
                        if (u > ck * 1.1f) break;
                        float cool = PxMath.Smooth(BREAK + 0.1f, BREAK + 1.1f, _t);
                        int ci = (int)Math.Round(6 - u * 2 - cool * 2.6f);
                        p.Line(pts[i - 1][0], pts[i - 1][1], pts[i][0], pts[i][1], _C[(int)PxMath.Clamp(ci, 2, 6)], 1f);
                    }

            int n = 220;
            float prog = PxMath.Clamp(_t / IGN) * PxMath.PI;
            for (int j = 0; j < n; j++)
            {
                float a = (j / (float)n) * PxMath.TAU;
                float d = Math.Abs(((a - PxMath.PI / 2 + PxMath.PI * 3) % PxMath.TAU) - PxMath.PI);
                if (d > prog) continue;
                bool fresh = prog - d < 0.25f && _t < IGN + 0.1f;
                float f = PxMath.Noise(a * 6 + _t * 5, 4) * 0.5f + 0.5f;
                float k = h * (0.7f + 0.5f * f);
                float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                p.Dot(ca * R0, sa * R0 * SY, fresh ? PxColor.White : k > 0.95f ? _C[6] : k > 0.6f ? _C[5] : k > 0.35f ? _C[4] : _C[3]);
                p.Dot(ca * (R0 + 2.2f), sa * (R0 + 2.2f) * SY, k > 0.8f ? _C[4] : _C[3], 0.9f);
                if (_t > RUNES - 0.15f) p.Dot(ca * R1, sa * R1 * SY, k > 0.9f ? _C[5] : k > 0.5f ? _C[4] : _C[3], PxMath.Smooth(RUNES - 0.15f, RUNES + 0.05f, _t));
                if (j % 11 == 0) p.Glow(ca * R0, sa * R0 * SY, 9, _C[4], 0.22f * k);
            }

            float rk = PxMath.Smooth(RUNES - 0.1f, RUNES + 0.15f, _t);
            if (rk > 0f)
                foreach (var r in _runes)
                {
                    float k = h * rk * (0.75f + 0.35f * PxMath.Noise(_t * 4 + r.A * 5, 8));
                    float mid = (R0 + R1) / 2f + 0.5f;
                    float taX = -(float)Math.Sin(r.A), taY = (float)Math.Cos(r.A);
                    float naX = (float)Math.Cos(r.A), naY = (float)Math.Sin(r.A);
                    foreach (var stroke in r.G)
                        for (int i = 1; i < stroke.Count; i++)
                        {
                            float[] p0 = stroke[i - 1], p1 = stroke[i];
                            float x0 = naX * mid + taX * p0[0] * 1.1f + naX * p0[1];
                            float y0 = (naY * mid + taY * p0[0] * 1.1f + naY * p0[1]) * SY;
                            float x1 = naX * mid + taX * p1[0] * 1.1f + naX * p1[1];
                            float y1 = (naY * mid + taY * p1[0] * 1.1f + naY * p1[1]) * SY;
                            p.Line(x0, y0, x1, y1, k > 0.9f ? _C[6] : k > 0.55f ? _C[5] : _C[4], Math.Min(1f, k * 1.5f));
                        }
                }

            float hole = PxMath.Smooth(BREAK - 0.05f, BREAK + 0.15f, _t) * (1f - PxMath.Smooth(BREAK + 0.95f, BREAK + 1.5f, _t));
            if (hole > 0f)
            {
                float hw = 15 * hole;
                p.Shade(-hw - 1, -1, hw + 1, 4, (x, y, o) =>
                {
                    float dd = (float)Math.Sqrt((x / hw) * (x / hw) + ((y - 0.5f) / 3.2f) * ((y - 0.5f) / 3.2f));
                    if (dd > 1f) return;
                    o.C = dd > 0.86f ? _C[4] : dd > 0.62f ? _C[1] : _C[0];
                });
                p.Glow(0, 0, 24, _C[5], 0.3f * hole * h);
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float r = Rise(_t);
            float off = H * (1 - r);
            float h = Heat(_t);
            float fade = PxMath.Smooth(FADE + 0.1f, FADE + 0.8f, _t);
            if (r > 0f)
            {
                int bx0 = -W / 2, oy = (int)off - H;
                float k = Math.Min(1f, h);
                bool Gone(int x, int y) => fade > 0f && fade > 0.06f + 0.86f * (0.55f * (1 - y / (float)H) + 0.45f * PxMath.Rand(x, y, 3));

                foreach (var pt in _outline)
                    if (pt[1] + oy < 0 && !Gone(pt[0], Math.Min(H - 1, Math.Max(0, pt[1])))) p.Px(bx0 + pt[0], pt[1] + oy, _SH[0]);

                for (int y = 0; y < H; y++)
                {
                    float ly = y + oy;
                    if (ly >= 0) break;
                    float upRim = (float)Math.Exp(ly / 17f) * k;
                    float upPlane = (float)Math.Exp(ly / 19f) * k;
                    for (int x = 0; x < W; x++)
                    {
                        int i = y * W + x, pt = _part[i];
                        if (pt == 0 || Gone(x, y)) continue;
                        var ramp = pt == 2 ? _HR : _SH;
                        float a = _amb[i];
                        int si = _crease[i] != 0 ? 0 : a > 0.74f ? 4 : a > 0.56f ? 3 : a > 0.36f ? 2 : 1;
                        if (pt == 2 && si > 0) si = Math.Min(4, si + (y < 3 ? 2 : 1));
                        float Lr = _rim[i] * upRim, Lp = _down[i] * upPlane * 0.6f;
                        uint c = ramp[si];
                        if (Lr > 0.7f) c = _C[5];
                        else if (Lr > 0.48f) c = _C[4];
                        else if (Lr > 0.3f || Lp > 0.42f) c = _C[3];
                        else if (Lr > 0.17f || Lp > 0.26f) c = PxColor.Mix(_C[2], ramp[si], 0.3f);
                        else if (Lr > 0.08f || Lp > 0.12f) c = PxColor.Mix(ramp[si], _C[1], 0.6f);
                        p.Px(bx0 + x, ly, c);
                    }
                }

                foreach (var pt in _tusks)
                    if (pt[1] + oy < 0 && !Gone(pt[0], pt[1])) p.Px(bx0 + pt[0], pt[1] + oy, PxColor.Mix(_HR[4], _C[4], 0.35f * k));
                foreach (var pt in _eyes)
                    if (pt[1] + oy < 0 && !Gone(pt[0], pt[1]))
                        p.Px(bx0 + pt[0], pt[1] + oy, _t > EYES - 0.05f ? (_t < EYES + 0.1f ? PxColor.White : _C[6]) : _t > BREAK + 0.5f ? _C[2] : _SH[0]);

                if (_t > EYES - 0.05f)
                {
                    float ek = (1f - PxMath.Smooth(FADE + 0.6f, FADE + 1.0f, _t)) * (0.85f + 0.15f * (float)Math.Sin(_t * 13));
                    foreach (var g in _glints)
                    {
                        float ey = g[1] + off;
                        if (ey >= 0) continue;
                        p.Glow(g[0] + 0.5f, ey, 6, _C[5], 0.5f * ek);
                        float gg = (_t - EYES) / 0.3f;
                        if (gg > 0 && gg < 1)
                        {
                            float L = 9f * (float)Math.Pow(1 - gg, 1.5f);
                            p.Line(g[0] - L, ey, g[0] + L, ey, u => Math.Abs(u - 0.5f) < 0.18f ? PxColor.White : Math.Abs(u - 0.5f) < 0.35f ? _C[6] : _C[5]);
                            if (gg < 0.4f) p.Line(g[0], ey - 2 * (1 - gg), g[0], ey + 2 * (1 - gg), _C[6]);
                        }
                        else if (fade > 0.6f && ek > 0.05f) p.Px(g[0], ey, _C[6]);
                    }
                }
                p.Glow(0, -6, 30, _C[4], 0.25f * h * r);
            }
            _rocks.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
