using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 时间停止（上游 src/fx/arcane/time-stop.js 的移植）：表盘弹开，指针越走越慢，
    /// 抽干颜色后开裂，最终碎成下坠的碎片与碎块、光屑与冷雾。
    /// 196×136、原点 (98,118)、时长 3.6s 单发。
    /// 裂纹行走与碎裂飞溅改编自 Sprite Fusion 开源冰碎（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTimeStop : IPxEffect
    {
        public const int FrameW = 196;
        public const int FrameH = 136;
        public const int FrameOx = 98;
        public const int FrameOy = 118;
        public const float Duration = 3.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("time-stop", "时间停止",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float CY = -42f;
        private const float RC = 26f;
        private const float OPEN = 0.3f;
        private const float FREEZE = 1.75f;
        private const float CRACK = 2.2f;
        private const float SHATTER = 2.42f;
        private const int Seed = 14;

        private static readonly float[] TICKS =
            { 0.36f, 0.46f, 0.57f, 0.7f, 0.85f, 1.03f, 1.24f, 1.49f };

        private sealed class Mote
        {
            public float A, R, W, Tilt;
            public uint Col;
        }

        private readonly uint[] _c;
        private readonly uint[] _g;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _bits = new PxBits();
        private readonly PxLights _lights = new PxLights();
        private readonly List<Mote> _motes = new List<Mote>();
        private readonly List<List<float[]>> _cracks = new List<List<float[]>>();
        private float _t, _tc;
        private int _ticked;
        private bool _shattered, _frozen;

        public PxTimeStop() : this(null, Seed) { }

        public PxTimeStop(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
            _g = new uint[_c.Length];
            for (int i = 0; i < _c.Length; i++)
            {
                float l = PxColor.Luma(_c[i]) * 255f;
                _g[i] = PxColor.Rgb((int)(l * 0.92f), (int)(l * 0.96f), (int)Math.Min(255f, l * 1.06f));
            }
            _r = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.White, _c[6], _c[5], _c[4] };
            _ps = new PxParticles(seed, x => 0f, sparks);

            for (int i = 0; i < 14; i++)
                _motes.Add(new Mote
                {
                    A = _r.Range(0f, PxMath.TAU),
                    R = RC + _r.Range(5f, 14f),
                    W = _r.Range(1.4f, 2.6f) * (i % 2 != 0 ? 1f : -1f),
                    Tilt = _r.Range(-0.5f, 0.5f),
                    Col = _r.Pick(new[] { PxColor.White, _c[6], _c[5] })
                });

            float ix = _r.Range(-6f, 6f), iy = _r.Range(-6f, 6f);
            for (int i = 0; i < 7; i++)
                Walk(ix, iy, (i / 7f) * PxMath.TAU + _r.Range(-0.3f, 0.3f), 16, 0);
        }

        private void Walk(float x, float y, float a, float len, int depth)
        {
            var pts = new List<float[]> { new[] { x, y } };
            for (int s = 0; s < len; s++)
            {
                a += _r.Range(-0.55f, 0.55f);
                x += (float)Math.Cos(a) * _r.Range(1.6f, 2.6f);
                y += (float)Math.Sin(a) * _r.Range(1.6f, 2.6f);
                if ((float)Math.Sqrt(x * x + y * y) > RC - 0.5f) break;
                pts.Add(new[] { x, y });
                if (depth < 1 && pts.Count > 3 && _r.Chance(0.14f))
                    Walk(x, y, a + _r.Sign() * _r.Range(0.6f, 1.1f), len / 2f, depth + 1);
            }
            _cracks.Add(pts);
        }

        private float Hand(float t)
        {
            float a = 0f;
            foreach (float tk in TICKS)
                if (t > tk) a += PxMath.OutBack(PxMath.Clamp((t - tk) / 0.07f), 3f);
            return -(float)Math.PI / 2f + a * (PxMath.TAU / 12f);
        }

        private float Flow(float t)
        {
            if (t < OPEN) return 1f;
            return (float)Math.Pow(Math.Max(0f, 1f - (t - OPEN) / (FREEZE - OPEN)), 1.6);
        }

        private float ClockTime(float t)
        {
            float s = 0f;
            for (float u = 0f; u < Math.Min(t, FREEZE); u += 1f / 120f) s += Flow(u) / 120f;
            return s;
        }

        private void Face(PxPainter p, uint[] K, float s, float cracked)
        {
            float cy = CY;
            float r = RC * s;
            if (r < 1f) return;
            p.Disc(0f, cy, r, K[1], d => 0.3f + 0.35f * d * d);
            PxArcaneLib.Ring(p, 0f, cy, r + 0.5f, 1f, K[6]);
            PxArcaneLib.Ring(p, 0f, cy, r - 1.5f, 1f, K[4]);
            PxArcaneLib.Ring(p, 0f, cy, r + 2f, 1f, K[3], 0.6f);
            for (int i = 0; i < 60; i++)
            {
                float a = i / 60f * PxMath.TAU;
                if (i % 5 != 0)
                    p.Dot((float)Math.Cos(a) * (r - 3.5f), cy + (float)Math.Sin(a) * (r - 3.5f), K[4], 0.8f);
                else
                {
                    bool q = i % 15 == 0;
                    float r0 = r - (q ? 8f : 6.5f);
                    p.Line((float)Math.Cos(a) * r0, cy + (float)Math.Sin(a) * r0,
                        (float)Math.Cos(a) * (r - 3f), cy + (float)Math.Sin(a) * (r - 3f),
                        q ? K[7] : K[6]);
                }
            }
            PxArcaneLib.Ring(p, 0f, cy, r * 0.3f, 1f, K[4], 0.8f);

            float ha = -(float)Math.PI / 2f + (Hand(_t) + (float)Math.PI / 2f) / 12f + 0.9f;
            float sa = Hand(_t) + (_frozen ? (float)Math.Sin(_t * 70f) * 0.012f : 0f);
            p.Line(0f, cy, (float)Math.Cos(ha) * r * 0.48f, cy + (float)Math.Sin(ha) * r * 0.48f,
                u => (u < 0.5f) ? K[6] : K[4]);
            p.Line(-(float)Math.Cos(sa) * 5f, cy - (float)Math.Sin(sa) * 5f,
                (float)Math.Cos(sa) * (r - 4f), cy + (float)Math.Sin(sa) * (r - 4f),
                u => u > 0.75f ? K[7] : K[6]);
            p.Line(-(float)Math.Cos(sa) * 5f + 0.5f, cy - (float)Math.Sin(sa) * 5f,
                -(float)Math.Cos(sa) * 2f, cy - (float)Math.Sin(sa) * 2f, K[5]);
            p.Circle(0f, cy, 2.2f, K[5]);
            p.Circle(0f, cy, 1.2f, K[7]);

            if (cracked > 0f)
                foreach (var pts in _cracks)
                {
                    int n = (int)Math.Floor(pts.Count * cracked);
                    for (int i = 0; i < n; i++)
                    {
                        float x = pts[i][0], y = pts[i][1];
                        bool fresh = i > n - 3 && cracked < 1f;
                        p.Px(x, cy + y, fresh ? PxColor.White : K[7]);
                        if (!fresh) p.Px(x, cy + y - 1f, K[2]);
                    }
                }
        }

        private void DrawMote(PxPainter p, Mote m, bool back)
        {
            uint[] C = _c;
            uint[] G = _g;
            float a = m.A + m.W * _tc;
            float z = (float)Math.Sin(a);
            if ((z < 0f) != back) return;
            float x = (float)Math.Cos(a) * m.R;
            float y = CY + (float)Math.Cos(a) * m.R * m.Tilt + z * m.R * 0.3f;
            bool cold = _t >= FREEZE;
            float v = Flow(_t) * m.W;
            uint c = cold ? G[6] : m.Col;
            p.Dot(x, y, c, back ? 0.6f : 1f);
            if (Math.Abs(v) > 0.2f)
                for (int k = 1; k <= 3; k++)
                {
                    float b = a - Math.Sign(m.W) * k * 0.05f * Math.Min(1f, Math.Abs(v));
                    p.Dot((float)Math.Cos(b) * m.R, CY + (float)Math.Cos(b) * m.R * m.Tilt + (float)Math.Sin(b) * m.R * 0.3f,
                        k < 2 ? C[5] : C[4], (back ? 0.5f : 0.9f) * (1f - k / 4f));
                }
            if (!back) p.Glow(x, y, 5f, cold ? G[6] : C[6], 0.3f);
        }

        public void Update(float dt)
        {
            _t += dt;
            _tc = ClockTime(_t);
            var R = _r;
            uint[] C = _c;

            while (_ticked < TICKS.Length && _t >= TICKS[_ticked])
            {
                _ticked++;
                float a = Hand(_t + 0.1f);
                _lights.Add((float)Math.Cos(a) * (RC - 4f), CY + (float)Math.Sin(a) * (RC - 4f), 22f, C[6], 0.6f, 0.12f);
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Star, (float)Math.Cos(a) * (RC + 1f), CY + (float)Math.Sin(a) * (RC + 1f),
                        (float)Math.Cos(a) * 30f + R.Range(-15f, 15f), (float)Math.Sin(a) * 30f + R.Range(-15f, 15f),
                        R.Range(0.2f, 0.4f), R.Pick(new[] { PxColor.White, C[6] }), R.Range(0.7f, 1.3f));
            }

            if (!_frozen && _t >= FREEZE)
            {
                _frozen = true;
                _lights.Add(0f, CY, 70f, PxColor.White, 0.7f, 0.2f);
            }

            if (!_shattered && _t >= SHATTER)
            {
                _shattered = true;
                _lights.Add(0f, CY, 80f, PxColor.White, 0.8f, 0.16f);
                _lights.Add(0f, CY, 100f, C[5], 0.6f, 0.6f);

                for (int i = 0; i < 64; i++)
                {
                    float a = R.Range(0f, PxMath.TAU), d = R.Range(0f, RC);
                    float x = (float)Math.Cos(a) * d, y = CY + (float)Math.Sin(a) * d;
                    float sp = R.Range(40f, 140f);
                    float dx = x - 0f, dy = y - CY - 0f;
                    float l = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (l <= 0.0001f) l = 1f;
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = x, Y = y,
                        VX = dx / l * sp + R.Range(-25f, 25f),
                        VY = dy / l * sp * 0.7f - R.Range(40f, 120f),
                        G = 0.9f, Drag = 0.5f, Bounce = 0.25f,
                        Life = R.Range(0.8f, 1.15f), A = R.Range(0f, PxMath.TAU), VA = R.Range(-22f, 22f),
                        S = R.Range(1.5f, 3.6f),
                        Col = R.Pick(new[] { _g[7], _g[6], _g[6], _g[5] })
                    });
                }
                for (int i = 0; i < 10; i++)
                {
                    float a = R.Range(0f, PxMath.TAU), sp = R.Range(40f, 110f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk, X = (float)Math.Cos(a) * RC * 0.6f, Y = CY + (float)Math.Sin(a) * RC * 0.6f,
                        VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp * 0.6f - R.Range(60f, 130f),
                        G = 1f, Drag = 0.4f, Bounce = 0.3f,
                        Life = R.Range(0.9f, 1.15f), A = R.Range(0f, PxMath.TAU), VA = R.Range(-14f, 14f),
                        S = R.Range(1.6f, 3f),
                        Ramp = new[] { _g[1], _g[3], _g[4], _g[6], _g[7] }
                    });
                }
                for (int i = 0; i < 26; i++)
                {
                    float a = R.Range(0f, PxMath.TAU), sp = R.Range(30f, 110f);
                    _ps.Spawn(i % 2 != 0 ? PxKind.Star : PxKind.Mote, 0f, CY,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, R.Range(0.4f, 0.8f),
                        R.Pick(new[] { PxColor.White, C[6], C[5] }), R.Range(0.8f, 1.8f));
                }
                for (int i = 0; i < 18; i++)
                {
                    float a = R.Range(0f, PxMath.TAU), sp = R.Range(90f, 200f);
                    _ps.Spawn(PxKind.Spark, 0f, CY, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, R.Range(0.2f, 0.45f));
                }
                for (int i = 0; i < 12; i++)
                {
                    float a = R.Range(0f, PxMath.TAU), d = R.Range(0f, RC * 0.8f);
                    _ps.Spawn(PxKind.Vapour, (float)Math.Cos(a) * d, CY + (float)Math.Sin(a) * d,
                        (float)Math.Cos(a) * R.Range(10f, 40f), (float)Math.Sin(a) * R.Range(10f, 30f) - R.Range(5f, 20f),
                        R.Range(0.6f, 1f), R.Chance(0.5f) ? _g[5] : C[4], R.Range(3f, 6f));
                }
            }

            _bits.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            uint[] C = _c;
            uint[] G = _g;
            float k = PxMath.Smooth(0f, OPEN, _t) * (1f - PxMath.Smooth(SHATTER, SHATTER + 0.5f, _t));
            bool cold = _t >= FREEZE;
            if (k > 0f) p.Glow(0f, -1f, 40f, cold ? G[5] : C[4], 0.25f * k);
            if (_t < SHATTER) foreach (var m in _motes) DrawMote(p, m, true);
        }

        public void Draw(PxPainter p)
        {
            uint[] C = _c;
            uint[] G = _g;
            bool cold = _t >= FREEZE;
            float s = _t < OPEN ? PxMath.OutBack(_t / OPEN, 2.6f) : 1f;

            if (_t < SHATTER)
            {
                bool white = (_t >= FREEZE && _t < FREEZE + 0.06f) || _t >= SHATTER - 0.05f;
                uint[] K = white ? G : cold ? G : C;
                Face(p, K, s, PxMath.Clamp((_t - CRACK) / 0.18f));
                p.Glow(0f, CY, RC * 1.9f, cold ? G[5] : C[4], 0.32f * s);
                p.GlowRing(0f, CY, RC, 7f, cold ? G[6] : C[5], 0.28f * s);
                foreach (var m in _motes) DrawMote(p, m, false);
            }

            if (_t < 0.35f)
            {
                float q = _t / 0.35f;
                PxArcaneLib.Ring(p, 0f, CY, RC * (0.4f + 1.2f * PxMath.OutCubic(q)), Math.Max(1f, 3f * (1f - q)),
                    q < 0.3f ? PxColor.White : C[6], 1.2f - q);
                if (q < 0.5f) PxSim.Flare(p, 0f, CY, 26f * (1f - q * 2f) + 2f, 1f - q * 2f, C);
            }

            if (_t < SHATTER)
                foreach (float tk in TICKS)
                {
                    if (_t < tk) continue;
                    float q = (_tc - ClockTime(tk)) / 0.32f;
                    if (q >= 1f) continue;
                    PxArcaneLib.Ring(p, 0f, CY, RC + 3f + 24f * PxMath.OutCubic(q), 1f,
                        cold ? G[5] : C[5], (cold ? 0.6f : 0.8f) * (float)Math.Pow(1f - q, 1.6));
                }

            if (_t >= SHATTER && _t < SHATTER + 0.2f)
            {
                float q = (_t - SHATTER) / 0.2f;
                PxSim.Flare(p, 0f, CY, 34f * (1f - q) + 2f, 1f - q, C);
                PxArcaneLib.Ring(p, 0f, CY, RC + 30f * PxMath.OutCubic(q), Math.Max(1f, 3f * (1f - q)),
                    PxColor.White, 1.2f - q);
            }

            _bits.Draw(p);
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
