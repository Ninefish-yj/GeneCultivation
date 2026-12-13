using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烧尽（上游 src/fx/transitions/burn-away.js 移植）：画面从边缘沿参差余烬线烧入，舔火、火星、烟尘扬起；
    /// 黑处先在中部阴燃开裂，再从中间烧开。320×180、原点 (0,0)、时长 3.0s、30fps、夜空底。
    /// 分层火舌与舔边、余烬、烟尘改编自 Sprite Fusion 开源火焰（MIT，Copyright 2026 Hugo Duprez）。
    /// 取舍：烟雾按粒子系统既有 Smoke  puff 绘制，未逐像素按火场距离二次提亮（残差见 report）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBurnAway : IPxEffect
    {
        public const int FrameW = PxTransitionsLib.W;
        public const int FrameH = PxTransitionsLib.H;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 3.0f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("burn-away", "烧尽",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float CLOSE = 1.18f, COVER = 1.35f, SMOULDER = 1.5f, POP = 1.8f, OPEN = 2.62f;
        private const float SC = 90f, HALO = 24f, POOL = 48f;
        private const int N = FrameW * FrameH;

        private static readonly float[][] LAYERS =
        {
            new[] { 1f, 1f, 2f }, new[] { 0.76f, 0.86f, 4f },
            new[] { 0.54f, 0.68f, 6f }, new[] { 0.3f, 0.42f, 8f }
        };

        private readonly uint[] _F;
        private readonly uint _ink, _char, _scorch, _warm, _smoke;
        private readonly int _seed;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps, _ash;
        private readonly PxLights _lights;
        private readonly PxTransitionsLib.LevelField _A, _B;
        private readonly float[] _heat, _fleck, _jit, _vein;
        private readonly int[] _ph;
        private readonly List<int> _line = new List<int>();
        private readonly float[] _fl = new float[64], _hv = new float[64];
        private readonly bool[] _tw = new bool[64];
        private float _t, _pin, _pout;
        private bool _closed, _popped;

        public PxBurnAway() : this(null, 3) { }

        public PxBurnAway(uint[] palette = null, int seed = 3)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"),
                PxColor.White
            };
            _F = PxColor.Fit(pal, 9);
            _ink = PxColor.Hex("#0b0a10");
            _char = PxColor.Mix(_ink, _F[0], 0.45f);
            _scorch = PxColor.Mix(_ink, PxColor.Hex("#3a2216"), 0.6f);
            _warm = PxColor.Mix(_F[4], _F[5], 0.4f);
            _smoke = PxColor.Mix(PxColor.Hex("#8a7276"), _F[2], 0.2f);
            _seed = seed;
            _r = new PxMath.Rng(seed);

            int sd = seed * 13;
            _A = new PxTransitionsLib.LevelField((x, y) =>
            {
                float ux = (x - FrameW / 2f) / (FrameW / 2f), uy = (y - FrameH / 2f) / (FrameH / 2f);
                float m = (float)Math.Pow(ux * ux * ux * ux + uy * uy * uy * uy, 0.25);
                return (1f - m) * SC + 14f * PxMath.Fbm(x / 44f, y / 44f, sd, 3)
                    + 2.4f * PxMath.Fbm(x / 7f, y / 7f, sd + 9, 2) + 7f * (0.5f - y / FrameH);
            });

            var Br = new PxMath.Rng(seed * 31 + 5);
            float ox = FrameW / 2f + Br.Range(-26, 26), oy = FrameH / 2f + Br.Range(-14, 6);
            var sats = new List<float[]>();
            for (int s = -1; s <= 1; s += 2)
                sats.Add(new[] { ox + s * Br.Range(70, 110), oy + Br.Range(-40, 40), Br.Range(30, 44) });
            _B = new PxTransitionsLib.LevelField((x, y) =>
            {
                float v = (float)Math.Sqrt((x - ox) / (FrameW / 2f) * ((x - ox) / (FrameW / 2f))
                    + (y - oy) / (FrameH / 2f) * ((y - oy) / (FrameH / 2f))) * SC;
                foreach (var sat in sats)
                    v = Math.Min(v, sat[2] + (float)Math.Sqrt((x - sat[0]) / (FrameW / 2f) * ((x - sat[0]) / (FrameW / 2f))
                        + (y - sat[1]) / (FrameH / 2f) * ((y - sat[1]) / (FrameH / 2f))) * SC * 1.15f);
                return v + 13f * PxMath.Fbm(x / 40f, y / 40f, seed + 21, 3)
                    + 2.4f * PxMath.Fbm(x / 7f, y / 7f, seed + 33, 2);
            });

            _heat = new float[N]; _fleck = new float[N]; _jit = new float[N]; _vein = new float[N];
            _ph = new int[N];
            for (int i = 0; i < N; i++)
            {
                int x = i % FrameW, y = i / FrameW;
                _heat[i] = 0.5f + 0.5f * PxMath.Noise2(x / 13f, y / 13f, seed + 41);
                _ph[i] = Math.Min(63, (int)Math.Floor((0.5f + 0.5f * PxMath.Noise2(x / 23f, y / 23f, seed + 43)) * 64));
                _fleck[i] = PxMath.Rand(x, y, seed + 45) < 0.04f ? 9f + 22f * PxMath.Rand(x, y, seed + 47) : 0f;
                _jit[i] = (PxMath.Rand(x, y, seed + 49) - 0.5f) * 1.5f;
                float rx = x * 0.8f + y * 0.6f, ry = y * 0.8f - x * 0.6f;
                _vein[i] = Math.Min(Math.Abs(PxMath.Noise2(rx / 11f, ry / 9f, seed + 61)),
                    Math.Abs(PxMath.Noise2(ry / 5.5f, rx / 5f, seed + 63)) * 1.5f);
            }

            var ashRamp = new[]
            {
                PxColor.Hex("#a39cab"), PxColor.Hex("#7b7484"), PxColor.Hex("#5c5664"), PxColor.Hex("#433e4b")
            };
            _ps = new PxParticles(seed, sparks: new[] { _F[7], _F[6], _F[4], _F[2] });
            _ash = new PxParticles(seed + 1, sparks: ashRamp);
            _lights = new PxLights();
        }

        private float KIn(float t) => _A.Lo - 8f + (_A.Hi - _A.Lo + 8f) * (float)Math.Pow(Math.Max(0f, t) / CLOSE, 1.25);

        private float KOut(float t)
        {
            if (t < POP) return _B.Lo - 24f + 24f * PxMath.InQuad(PxMath.Clamp((t - SMOULDER) / (POP - SMOULDER)));
            return _B.Lo + (_B.Hi - _B.Lo + 16f) * PxMath.OutQuad(PxMath.Clamp((t - POP) / (OPEN - POP)));
        }

        private void Shed(int i, bool inA)
        {
            int x = i % FrameW, y = i / FrameW;
            float end = inA ? POP + 0.1f : Duration - 0.05f;
            float[] rate = inA
                ? new[] { 0.006f, 0.0014f, 0.0006f, 0.0024f, 0.0012f, 0.0004f }
                : new[] { 0.006f, 0.0005f, 0.0004f, 0.0012f, 0.0004f, 0.0004f };
            float r = _r.Next();
            if ((r -= rate[0]) < 0f)
            {
                float life = PxTransitionsLib.LifeLeft(_r.Range(0.18f, 0.4f), _t, end);
                if (life > 0.08f)
                    _ps.Spawn(PxKind.Fire, x + 0.5f, y - 2.5f, _r.Range(-8, 8), -_r.Range(25, 50), life, 0u, _r.Range(0.8f, 1.7f));
            }
            else if ((r -= rate[1]) < 0f)
            {
                float life = PxTransitionsLib.LifeLeft(inA ? _r.Range(0.6f, 1.3f) : _r.Range(0.5f, 1f), _t, end);
                if (life > 0.2f)
                    _ps.Spawn(PxKind.Ember, x + 0.5f, y - 1.5f, _r.Range(-30, 30), -_r.Range(40, 100), life, 0u, _r.Chance(0.25f) ? 2f : 1f);
            }
            else if ((r -= rate[2] + rate[3] * _heat[i] * _heat[i]) < 0f)
            {
                var fd = inA ? _A : _B;
                bool up = fd.Ny[i] < -0.25f;
                int n = _r.Int(4, 6);
                float vx = _r.Range(-6, 6);
                for (int j = 0; j < n; j++)
                {
                    float life = PxTransitionsLib.LifeLeft(up ? _r.Range(0.8f, 1.3f) : _r.Range(0.35f, 0.65f), _t + j * 0.05f, end);
                    if (life > 0.4f)
                        _ps.Spawn(PxKind.Smoke, x + 0.5f + _r.Range(-3.5f, 3.5f), y - 4f - j * 1.2f,
                            vx + _r.Range(-3, 3), -_r.Range(18, 34), life, _smoke, _r.Range(2.8f, 4.8f), j * 0.05f);
                }
            }
            else if ((r -= rate[4]) < 0f)
            {
                float life = PxTransitionsLib.LifeLeft(_r.Range(0.9f, 1.6f), _t, end);
                if (life > 0.3f)
                    _ash.Spawn(PxKind.Ember, x + 0.5f, y - 1.5f, _r.Range(-18, 18), -_r.Range(25, 60), life);
            }
            else if ((r -= rate[5]) < 0f)
            {
                _lights.Add(x + 0.5f, y - 3.5f, _r.Range(20, 32), _warm, _r.Range(0.14f, 0.26f), _r.Range(0.18f, 0.4f));
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;

            if (t < COVER)
            {
                float k = KIn(t);
                while (_pin < _A.Order.Length && _A.F[_A.Order[(int)_pin]] <= k)
                    Shed(_A.Order[(int)_pin++], true);
                if (!_closed && t >= CLOSE)
                {
                    _closed = true;
                    int i = _A.Order[_A.Order.Length - 1];
                    int x = i % FrameW, y = i / FrameW;
                    _lights.Add(x, y, 64, _warm, 0.5f, 0.4f);
                    for (int j = 0; j < 12; j++)
                        _ps.Spawn(PxKind.Ember, x + _r.Range(-6, 6), y + _r.Range(-3, 3),
                            _r.Range(-50, 50), -_r.Range(40, 120), _r.Range(0.5f, 0.75f), 0u, _r.Chance(0.3f) ? 2f : 1f);
                    for (int j = 0; j < 5; j++)
                        _ps.Spawn(PxKind.Smoke, x + _r.Range(-8, 8), y + _r.Range(-4, 2),
                            _r.Range(-10, 10), -_r.Range(12, 28), _r.Range(1.1f, 1.6f), _smoke, _r.Range(3.5f, 5.5f), _r.Range(0, 0.15f));
                }
            }

            if (t >= SMOULDER && t < POP && _r.Chance(0.1f))
            {
                int i = _B.Order[_r.Int(0, 400)];
                float x = (i % FrameW) + 0.5f, y = (i / FrameW) + 0.5f;
                if (_r.Chance(0.6f))
                    _ps.Spawn(PxKind.Smoke, x, y, _r.Range(-4, 4), -_r.Range(8, 16),
                        PxTransitionsLib.LifeLeft(_r.Range(0.9f, 1.4f), t, Duration - 0.05f), _smoke, _r.Range(2, 3.5f));
                else
                    _ps.Spawn(PxKind.Ember, x, y, _r.Range(-12, 12), -_r.Range(15, 40), _r.Range(0.4f, 0.8f));
            }

            if (!_popped && t >= POP)
            {
                _popped = true;
                _lights.Add(FrameW / 2f, FrameH / 2f, 90, _warm, 0.6f, 0.45f);
                _lights.Add(FrameW / 2f, FrameH / 2f, 34, _F[7], 0.7f, 0.12f);
                for (int j = 0; j < 12; j++)
                {
                    float a = _r.Range(0, PxMath.TAU), sp = _r.Range(50, 150);
                    _ps.Spawn(PxKind.Ember, FrameW / 2f + (float)Math.Cos(a) * 3, FrameH / 2f + (float)Math.Sin(a) * 2,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.7f - 40, _r.Range(0.4f, 0.9f), 0u, _r.Chance(0.3f) ? 2f : 1f);
                }
                for (int j = 0; j < 10; j++)
                {
                    float a = _r.Range(0, PxMath.TAU), sp = _r.Range(120, 260);
                    _ps.Spawn(PxKind.Spark, FrameW / 2f, FrameH / 2f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 50,
                        _r.Range(0.15f, 0.35f));
                }
            }

            if (t >= POP && t < OPEN + 0.2f)
            {
                float k = KOut(t);
                while (_pout < _B.Order.Length && _B.F[_B.Order[(int)_pout]] <= k)
                    Shed(_B.Order[(int)_pout++], false);
            }

            _ps.Update(dt);
            _ash.Update(dt);
            _lights.Update(dt);
        }

        private void Tongue(PxPainter p, float x, float y, float h, float w, float sway, float t, int n)
        {
            foreach (var L in LAYERS)
            {
                float lw = L[0], lh = L[1], ri = L[2];
                float Ht = h * lh;
                uint col = _F[(int)ri];
                for (int r = 0; r <= (int)Ht; r++)
                {
                    float u = r / Math.Max(1f, Ht);
                    float half = w * lw * (float)Math.Pow(1f - u, 0.85f) * Math.Min(1f, (r + 1.5f) / 3.5f)
                        + PxMath.Noise(t * 9f + r * 0.45f, n) * 0.5f;
                    if (half < 0.3f) continue;
                    float cx = x + sway * u * u * lh + PxMath.Noise(t * 4f + r * 0.2f, n + 7) * u * 1.1f;
                    for (int px = (int)Math.Round(cx - half); px <= (int)Math.Round(cx + half); px++)
                        p.Px(px, (int)Math.Round(y - r), col);
                }
            }
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            _line.Clear();

            if (t >= COVER && t < SMOULDER)
            {
                p.Rect(0, 0, FrameW, FrameH, _ink);
                return;
            }
            if (t >= OPEN + 0.25f) return;

            bool inPhase = t < COVER;
            float k = inPhase ? KIn(t) : KOut(t);
            var fd = inPhase ? _A : _B;
            float[] f = fd.F, g = fd.G;
            float fade = inPhase ? 1f - PxMath.Smooth(COVER - 0.15f, COVER, t) : 1f;

            for (int j = 0; j < 64; j++)
            {
                float q = j / 63f;
                _fl[j] = 0.75f + 0.25f * (float)Math.Sin(t * 7f + q * 9f);
                _hv[j] = 0.3f * (float)Math.Sin(t * 5.5f + q * 11f);
                _tw[j] = Math.Sin(t * 13f + q * 40f) > -0.5f;
            }

            var px = new PxTransitionsLib.PixelWriter(p);
            var ord = fd.Order;
            int Nn = ord.Length;
            float su = PxMath.Clamp((t - SMOULDER) / (POP - SMOULDER));
            float SR = 5f + 17f * su;
            float sk = inPhase || t < SMOULDER ? 0f : t < POP ? 0.3f + 0.7f * su : 1f - (t - POP) / 0.3f;

            void ShadeAt(int i)
            {
                float e = inPhase ? k - f[i] : f[i] - k;
                float s = e * g[i];
                px.At(i);
                if (e < 0f)
                {
                    if (inPhase && s > -2.5f) px.Blend(_scorch, 0.5f * (1f + s / 2.5f));
                    float u0 = Math.Max(0f, 1f + e / HALO), v0 = 1f + e / POOL;
                    px.Add(_warm, (0.3f * u0 * u0 + 0.12f * v0 * v0) * _fl[_ph[i]]);
                    return;
                }
                float hv = PxMath.Clamp(_heat[i] + _hv[_ph[i]]);
                float th = 0.6f + 0.6f * hv;
                float u = s / th;
                if (u < 6.4f)
                {
                    if (u < 0.9f) _line.Add(i);
                    px.Put(u < 0.9f ? (hv > 0.6f ? _F[8] : _F[7]) : u < 1.7f ? _F[6] : u < 2.4f ? _F[5] : u < 3.1f ? _F[4] : u < 3.8f ? _F[3] : u < 4.6f ? _F[2] : u < 5.5f ? _F[1] : _F[0]);
                    if (u < 4.6f) px.Add(_warm, 0.45f * (1f - u / 4.6f) * (0.7f + 0.3f * hv));
                    return;
                }
                if (sk > 0f && f[i] < _B.Lo + SR)
                {
                    float hm = (1f - (f[i] - _B.Lo) / SR) * sk * (0.7f + 0.6f * hv);
                    if (_vein[i] < 0.04f + 0.08f * hm)
                    {
                        px.Put(hm > 0.95f ? _F[6] : hm > 0.75f ? _F[5] : hm > 0.55f ? _F[4] : hm > 0.38f ? _F[3] : hm > 0.22f ? _F[2] : _F[1]);
                        px.Add(_warm, 0.4f * hm);
                        return;
                    }
                    px.Add(_warm, 0.2f * hm * hm);
                }
                float L = _fleck[i] * (0.8f + 0.4f * hv);
                if (L > 0f && s < L)
                {
                    float v = (s - 6.4f * th) / Math.Max(1f, L - 6.4f * th);
                    if (v < 1f && _tw[(_ph[i] * 5) & 63] && !(fade < 1f && fade <= _jit[i] / 1.5f + 0.5f))
                    {
                        px.Put(v < 0.3f ? _F[4] : v < 0.55f ? _F[3] : v < 0.8f ? _F[2] : _F[1]);
                        px.Add(_warm, 0.3f * (1f - v));
                        return;
                    }
                }
                if (e < 22f) px.Add(_warm, 0.2f * (1f - e / 22f) * (1f - e / 22f));
                px.Put(u - 6.4f < 1.6f * th + _jit[i] ? _char : _ink);
            }

            int lo = fd.Below(k - (inPhase ? 33f : POOL));
            int hi = fd.Below(Math.Max(k + (inPhase ? POOL : 33f), sk > 0f ? _B.Lo + SR : -1e9f));
            int c0, c1, a0, a1;
            if (inPhase) { c0 = 0; c1 = lo; a0 = lo; a1 = hi; }
            else { c0 = hi; c1 = Nn; a0 = lo; a1 = hi; }

            for (int j = c0; j < c1; j++)
            {
                int i = ord[j];
                if (_fleck[i] > 0f) ShadeAt(i);
                else { px.At(i); px.Put(_ink); }
            }
            for (int j = a0; j < a1; j++) ShadeAt(ord[j]);

            foreach (int i in _line)
            {
                int x = i % FrameW, y = i / FrameW;
                float dn = inPhase ? -fd.Ny[i] : fd.Ny[i];
                float h0 = PxMath.Rand(x, y >> 3, _seed + 51);
                if (h0 > 0.12f + 0.6f * Math.Max(0f, dn)) continue;
                int n = (x * 7 + (y >> 4) * 131) % 977;
                float hv = _heat[i];
                float leap = 1f + Math.Max(0f, PxMath.Noise(t * 2.6f + n * 3.1f, n + 70) - 0.5f) * 1.8f;
                float h = (5f + 7f * PxMath.Rand(x, 1, _seed + 53))
                    * (0.6f + 0.4f * PxMath.Noise(t * 3.3f + n * 1.7f, n))
                    * (0.6f + 0.6f * hv) * leap * fade * (dn > 0f ? 0.65f + 0.5f * dn : 0.5f);
                if (h >= 1.5f)
                    Tongue(p, x + 0.5f, y + 1f, h, (1.1f + 0.7f * hv) * (0.8f + h / 16f),
                        PxMath.Noise(t * 2.2f + n, n + 40) * 1.5f, t, n);
            }

            _ash.Draw(p, "front");
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
