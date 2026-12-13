using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 刀痕擦除（上游 src/fx/transitions/slash-wipe.js 移植）：白热刀刃斜切屏幕，刃前有光、刃后喷火花；
    /// 第二道横切闪过，遮罩沿缝裂开两半并飞散翻转。320×180、原点 (0,0)、时长 1.7s、30fps、夜空底。
    /// 刃口锥形拖尾、点痕、尖端闪光、末端火花与刨花改编自 Sprite Fusion 开源 slash（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSlashWipe : IPxEffect
    {
        public const int FrameW = PxTransitionsLib.W;
        public const int FrameH = PxTransitionsLib.H;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 1.7f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("slash-wipe", "刀痕擦除",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float SL = 0.55f;
        private static readonly float CS = 1f / (float)Math.Sqrt(1 + SL * SL);
        private const float HALO = 18f;
        private const float T0 = 0.06f, SWEEP = 0.62f;
        private const float E0 = -(FrameH / 2f) * SL - 4f, E1 = FrameW + (FrameH / 2f) * SL + 24f;
        private const float CUT = 0.84f, CSW = 0.07f, CHOLD = 0.05f, CTRAIL = 0.12f;
        private const float SLIP = CUT + 0.12f, SPLIT = CUT + CSW + CHOLD + CTRAIL;

        private sealed class Half
        {
            public float S;
            public List<float[]> Pts;
            public float Mx, My, Spin;
        }

        private readonly uint[] _C;
        private readonly uint _ink;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly float _ux, _uy, _nx, _ny, _cx, _cy;
        private readonly float[] _A = new float[2], _B = new float[2];
        private readonly float _lc;
        private readonly List<Half> _halves;
        private float _t, _acc;
        private bool _entered, _tipped, _split;

        public PxSlashWipe() : this(null, 2) { }

        public PxSlashWipe(uint[] palette = null, int seed = 2)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#b8c9e8"), PxColor.Hex("#e8f1ff"), PxColor.White
            };
            _C = PxColor.Fit(pal, 8);
            _ink = PxColor.Hex("#0b0a10");
            _r = new PxMath.Rng(seed);
            var sparks = new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            };
            _ps = new PxParticles(seed, sparks: sparks);
            _lights = new PxLights();

            float th = _r.Range(0.42f, 0.56f);
            _ux = (float)Math.Cos(th); _uy = (float)Math.Sin(th);
            _nx = _uy; _ny = -_ux;
            _cx = FrameW / 2f + _r.Range(-24, 24);
            _cy = FrameH / 2f + _r.Range(-10, 10);

            var area = new List<float[]>
            {
                new[] { -24f, -24f }, new[] { FrameW + 24f, -24f },
                new[] { FrameW + 24f, FrameH + 24f }, new[] { -24f, FrameH + 24f }
            };
            for (int s = -1; s <= 1; s += 2)
            {
                float lo = 0, hi = 400;
                for (int k = 0; k < 30; k++)
                {
                    float m = (lo + hi) / 2f;
                    float x = _cx + s * _ux * m, y = _cy + s * _uy * m;
                    if (x >= 0 && x <= FrameW && y >= 0 && y <= FrameH) lo = m; else hi = m;
                }
                if (s < 0) { _A[0] = _cx + s * _ux * lo; _A[1] = _cy + s * _uy * lo; }
                else { _B[0] = _cx + s * _ux * lo; _B[1] = _cy + s * _uy * lo; }
            }
            _lc = (float)Math.Sqrt((_B[0] - _A[0]) * (_B[0] - _A[0]) + (_B[1] - _A[1]) * (_B[1] - _A[1]));

            _halves = new List<Half>();
            for (int s = 1; s >= -1; s -= 2)
            {
                var pts = PxTransitionsLib.HalfPlane(area, _cx, _cy, s * _nx, s * _ny);
                float mx = 0, my = 0;
                foreach (var q in pts) { mx += q[0] / pts.Count; my += q[1] / pts.Count; }
                _halves.Add(new Half { S = s, Pts = pts, Mx = mx, My = my, Spin = s * _r.Range(0.5f, 0.9f) });
            }
        }

        private float EdgeAt(float t) => E0 + (E1 - E0) * PxMath.OutCubic(PxMath.Clamp((t - T0) / SWEEP));
        private float SpeedAt(float t) => t < T0 || t > T0 + SWEEP ? 0f
            : ((E1 - E0) * 3f * (float)Math.Pow(1f - (t - T0) / SWEEP, 2)) / SWEEP;
        private float XAt(float e, float y) => e + (FrameH / 2f - y) * SL;

        private struct Place { public float Dx, Dy, Rot, Sep; }

        private Place PlaceOf(Half hf)
        {
            float slip = 5f * PxMath.OutCubic(PxMath.Clamp((_t - SLIP) / 0.12f)) * (hf.S > 0 ? 1f : -0.4f);
            float u = Math.Max(0f, _t - SPLIT);
            float sep = 30f * u + 0.5f * 1500f * u * u;
            float rot = hf.Spin * u * u;
            return new Place
            {
                Dx = _ux * slip + hf.S * _nx * sep,
                Dy = _uy * slip + hf.S * _ny * sep,
                Rot = rot,
                Sep = sep
            };
        }

        private float[] Moved(Half hf, Place pl, float x, float y)
        {
            float c = (float)Math.Cos(pl.Rot), s = (float)Math.Sin(pl.Rot);
            float lx = x - hf.Mx, ly = y - hf.My;
            return new[]
            {
                hf.Mx + lx * c - ly * s + pl.Dx,
                hf.My + lx * s + ly * c + pl.Dy
            };
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            float sp = SpeedAt(t), e = EdgeAt(t);
            float end = Duration - 0.05f;

            if (!_entered && t >= T0)
            {
                _entered = true;
                _lights.Add(4, 4, 60, _C[5], 0.6f, 0.25f);
            }

            _acc += sp * dt * 0.035f;
            while (_acc > 1)
            {
                _acc--;
                float y = _r.Range(4, FrameH - 4), x = XAt(e, y) - 1;
                float a0 = (float)Math.PI + _r.Range(-0.1f, 0.6f);
                int n = _r.Int(5, 10);
                if (x < 0 || x >= FrameW) continue;
                for (int i = 0; i < n; i++)
                {
                    float a = a0 + _r.Range(-0.75f, 0.75f);
                    float v = _r.Range(0.2f, 1f) * (140f + 0.22f * sp);
                    _ps.Spawn(PxKind.Spark, x, y + _r.Range(-2, 2), (float)Math.Cos(a) * v, (float)Math.Sin(a) * v, _r.Range(0.15f, 0.4f));
                    if (_r.Chance(0.4f))
                        _ps.Spawn(PxKind.Mote, x, y, (float)Math.Cos(a) * v * 0.45f, (float)Math.Sin(a) * v * 0.45f - 20f,
                            _r.Range(0.2f, 0.5f), _r.Chance(0.5f) ? _C[6] : _C[5], 0.7f);
                }
                _lights.Add(x, y, _r.Range(30, 46), _C[5], 0.35f, 0.14f);
            }

            if (!_tipped && t >= CUT + CSW)
            {
                _tipped = true;
                for (int i = 0; i < 12; i++)
                {
                    float a = (float)Math.Atan2(_uy, _ux) + _r.Range(-0.5f, 0.5f), v = _r.Range(150, 400);
                    _ps.Spawn(PxKind.Spark, _B[0] - _ux * 2, _B[1] - _uy * 2,
                        (float)Math.Cos(a) * v, (float)Math.Sin(a) * v, _r.Range(0.12f, 0.35f));
                }
                for (int i = 0; i < 18; i++)
                {
                    float k = _r.Range(0.1f, 1f);
                    float x = _A[0] + (_B[0] - _A[0]) * k, y = _A[1] + (_B[1] - _A[1]) * k;
                    float s = _r.Sign(), v = _r.Range(30, 100);
                    _ps.Spawn(PxKind.Mote, x, y, s * _nx * v + _ux * 20f, s * _ny * v - 10f,
                        _r.Range(0.25f, 0.55f), _r.Chance(0.5f) ? _C[5] : _C[4], 0.6f);
                }
                for (int i = 0; i < 5; i++)
                    _lights.Add(_A[0] + (_B[0] - _A[0]) * (i + 0.5f) / 5f,
                        _A[1] + (_B[1] - _A[1]) * (i + 0.5f) / 5f, 46, _C[5], 0.45f, 0.3f);
            }

            if (!_split && t >= SPLIT)
            {
                _split = true;
                for (int i = 0; i < 46; i++)
                {
                    float k = _r.Range(0, 1f);
                    float x = _A[0] + (_B[0] - _A[0]) * k, y = _A[1] + (_B[1] - _A[1]) * k;
                    float s = _r.Sign(), v = _r.Range(80, 320);
                    float a = (float)Math.Atan2(s * _ny, s * _nx) + _r.Range(-0.7f, 0.7f);
                    _ps.Spawn(PxKind.Spark, x, y, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v,
                        Math.Min(_r.Range(0.15f, 0.45f), end - t));
                }
                for (int i = 0; i < 6; i++)
                    _lights.Add(_A[0] + (_B[0] - _A[0]) * (i + 0.5f) / 6f,
                        _A[1] + (_B[1] - _A[1]) * (i + 0.5f) / 6f, 56, _C[5], 0.5f, 0.35f);
            }

            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;

            if (t < CUT + CSW + CHOLD + 0.02f || t < SLIP)
            {
                float e = EdgeAt(t), sp = SpeedAt(t);
                float Ls = PxMath.Clamp(sp * 0.0065f, 1.5f, 8f);
                float echo = PxMath.Clamp(sp / 900f) * 0.6f;
                for (int y = 0; y < FrameH; y++)
                {
                    float xe = XAt(e, y + 0.5f);
                    int ia = PxMath.ClampInt((int)Math.Floor(xe - (Ls + 10f) / CS), 0, FrameW);
                    int ib = PxMath.ClampInt((int)Math.Ceiling(xe + HALO / CS), 0, FrameW);
                    if (ia > 0) p.Rect(0, y, ia, 1, _ink);
                    for (int x = ia; x < ib; x++)
                    {
                        float d = (xe - (x + 0.5f)) * CS;
                        if (d < 0f)
                        {
                            float uu = 1f + d / HALO;
                            p.Light(x, y, _C[5], 0.32f * uu * uu);
                            if (d > -4f) p.Light(x, y, PxColor.White, 0.3f * (float)Math.Pow(1f + d / 4f, 2));
                            continue;
                        }
                        if (d < 1f) p.Px(x, y, PxColor.White);
                        else if (d < 2f) p.Px(x, y, _C[6]);
                        else
                        {
                            float q = (d - 2f) / Ls;
                            p.Px(x, y, q < 0.3f ? _C[5] : q < 0.55f ? _C[4] : q < 0.8f ? _C[3] : q < 1f ? _C[2] : _ink);
                            if (echo > 0f && Math.Abs(d - Ls - 7f) < 0.5f && (x + y) % 3 == 0)
                                p.Dot(x, y, _C[4], echo);
                        }
                        if (d < Ls + 2f) p.Light(x, y, _C[5], 0.3f * (1f - d / (Ls + 2f)));
                    }
                }
            }

            if (t >= SLIP)
            {
                float heat = 1f - PxMath.Clamp((t - CUT - 0.05f) / 0.5f);
                foreach (var hf in _halves)
                {
                    var pl = PlaceOf(hf);
                    var pts = new List<float[]>();
                    foreach (var q in hf.Pts) pts.Add(Moved(hf, pl, q[0], q[1]));
                    var a = Moved(hf, pl, _A[0], _A[1]);
                    var b = Moved(hf, pl, _B[0], _B[1]);
                    float c = (float)Math.Cos(pl.Rot), sn = (float)Math.Sin(pl.Rot);
                    float mx = hf.S * (_nx * c - _ny * sn), my = hf.S * (_nx * sn + _ny * c);
                    var rim = new uint[]
                    {
                        heat > 0.55f ? PxColor.White : heat > 0.25f ? _C[6] : _C[5],
                        heat > 0.4f ? _C[6] : _C[4],
                        heat > 0.3f ? _C[5] : _C[3],
                        heat > 0.3f ? _C[4] : _ink
                    };
                    float deep = PxMath.Clamp(1f + pl.Sep * 0.5f, 1f, 4f);
                    PxTransitionsLib.FillConvex(p, pts, (x, y) =>
                    {
                        float d = (x - a[0]) * mx + (y - a[1]) * my;
                        if (d < deep) return rim[Math.Max(0, (int)Math.Floor(d))];
                        return _ink;
                    }, 1f);
                    if (heat > 0f)
                        for (int i = 0; i < 8; i++)
                        {
                            float k = (i + 0.5f) / 8f;
                            p.Glow(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, 12f + pl.Sep * 0.15f, _C[5], 0.3f * heat);
                        }
                }
            }

            float u = t - CUT;
            if (u >= 0f && u < CSW + CHOLD + CTRAIL + 0.25f)
            {
                float head = _lc * PxMath.OutExpo(PxMath.Clamp(u / CSW));
                float tail = _lc * PxMath.Smooth(CSW + CHOLD, CSW + CHOLD + CTRAIL, u);
                float age = PxMath.Clamp(u / (CSW + CHOLD + CTRAIL));
                float Wc = 3.6f * (1f - (tail / _lc) * 0.55f);
                float span = head - tail;
                float sn = Math.Abs(_nx);
                if (span > 1f && tail < _lc - 1f && t < SPLIT)
                {
                    for (int y = 0; y < FrameH; y++)
                    {
                        float x0 = _A[0] + ((y + 0.5f - _A[1]) * _ux) / _uy;
                        float hw = (Wc + 1f) / sn;
                        for (int x = Math.Max(0, (int)Math.Floor(x0 - hw)); x < Math.Min(FrameW, (int)Math.Ceiling(x0 + hw)); x++)
                        {
                            float px = x + 0.5f - _A[0], py = y + 0.5f - _A[1];
                            float s = px * _ux + py * _uy;
                            float v = (s - tail) / span;
                            if (v < 0f || v > 1f) continue;
                            float w = Wc * (float)Math.Pow(Math.Sin(Math.PI * (float)Math.Pow(v, 2.2)), 0.6);
                            if (w < 0.35f) continue;
                            float q = Math.Abs(px * _nx + py * _ny) / w;
                            if (q > 1f) continue;
                            int n = _C.Length;
                            int ci = q < 0.34f && age < 0.5f ? 0
                                : (int)Math.Round(q * (n - 1) * 0.75f + age * 2.4f - v * 0.8f + 0.4f);
                            p.Dot(x, y, _C[n - 1 - PxMath.ClampInt(ci, 0, n - 1)], Math.Min(1f, v / 0.4f));
                            if (q < 0.5f) p.Light(x, y, _C[5], 0.4f * (1f - age));
                        }
                    }
                }
                if (tail > 2f && t < SPLIT)
                    for (float s = 0; s < tail; s += 1.6f)
                        p.Dot(_A[0] + _ux * s, _A[1] + _uy * s, _C[5], 0.7f * (0.4f + 0.6f * s / _lc));
                if (u < 0.3f)
                {
                    float hx = _A[0] + _ux * head, hy = _A[1] + _uy * head;
                    p.Glow(hx, hy, 46, _C[4], 0.55f * (1f - u / 0.3f));
                }
                float g = u - CSW * 0.6f;
                if (g > 0f && g < 0.24f)
                    PxSim.Sparkle(p, _B[0] - _ux * 3, _B[1] - _uy * 3,
                        11f * PxMath.OutBack(Math.Min(1f, g / 0.05f)) * (1f - g / 0.24f), _C[6], _C[4], 0.7f);
            }

            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
