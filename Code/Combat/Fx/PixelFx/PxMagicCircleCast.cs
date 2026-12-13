using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 法阵施法（上游 src/fx/arcane/magic-circle-cast.js 的移植）：三层同心法阵在地面逐笔绘成，
    /// 符文逐一亮起，光柱拔地而起后碎成飞屑；充能流光、锁环、星芒与出手闪光分层成画。
    /// 200×220、原点 (100, 192)、时长 3.9s 单发。
    /// 法阵与光柱画法改编自 Sprite Fusion 开源圣光（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxMagicCircleCast : IPxEffect
    {
        public const int FrameW = 200;
        public const int FrameH = 220;
        public const int FrameOx = 100;
        public const int FrameOy = 192;
        public const float Duration = 3.9f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("magic-circle-cast", "法阵施法",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float R = 40f;
        private const float R2 = 35f;
        private const float RI = 24f;
        private const float RR = 30f;
        private const float SY = 0.3f;
        private const float TOP = 192f;
        private const float W = 11f;
        private const int NRUNE = 8;

        private static readonly float[] PEN = { 0.04f, 0.42f };
        private static readonly float[] PEN2 = { 0.1f, 0.48f };
        private static readonly float[] INNER = { 0.3f, 0.6f };
        private static readonly float[] STAR = { 0.52f, 0.88f };
        private static readonly float[] RUNES = { 0.9f, 1.3f };
        private const float FLASH = 1.52f;
        private const float BREAK = 2.42f;
        private const float GONE = 3.45f;
        private const int Seed = 6;

        private sealed class Strand
        {
            public float O, W, F;
        }

        private sealed class Edge
        {
            public float P0X, P0Y, P1X, P1Y;
            public float T0, Dur;
        }

        private readonly uint[] _c;
        private readonly uint[] _col;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Strand> _strands = new List<Strand>();
        private readonly List<Edge> _edges = new List<Edge>();
        private readonly bool[] _out = new bool[NRUNE];
        private float _t;
        private bool _flashed, _broke;

        public PxMagicCircleCast() : this(null, Seed) { }

        public PxMagicCircleCast(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
            _r = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.White, _c[6], _c[5], _c[4] };
            _ps = new PxParticles(seed, x => 0f, sparks);
            _col = new[] { PxColor.White, _c[6], _c[5], _c[4], _c[3] };
            for (int i = 0; i < 9; i++)
                _strands.Add(new Strand { O = _r.Range(-0.85f, 0.85f), W = _r.Range(0.04f, 0.1f), F = _r.Range(1f, 3f) });
            // 六芒星：内圈里两个三角形，逐边绘出
            float[][] Tri(float a0)
            {
                var tri = new float[3][];
                for (int k = 0; k < 3; k++)
                {
                    float a = a0 + k * PxMath.TAU / 3f;
                    tri[k] = new[] { (float)Math.Cos(a) * RI, (float)Math.Sin(a) * RI };
                }
                return tri;
            }
            var A = Tri(-(float)Math.PI / 2);
            var Bt = Tri((float)Math.PI / 2);
            foreach (var T in new[] { A, Bt })
            {
                for (int k = 0; k < 3; k++)
                    _edges.Add(new Edge
                    {
                        P0X = T[k][0], P0Y = T[k][1],
                        P1X = T[(k + 1) % 3][0], P1Y = T[(k + 1) % 3][1],
                        T0 = STAR[0] + k * (STAR[1] - STAR[0]) / 3f,
                        Dur = (STAR[1] - STAR[0]) / 3f
                    });
            }
        }

        private static float Wrap(float a) => ((a % PxMath.TAU) + PxMath.TAU) % PxMath.TAU;

        private static float FromFront(float g)
        {
            return Math.Abs((float)Math.Atan2(Math.Sin(g - (float)Math.PI / 2), Math.Cos(g - (float)Math.PI / 2)));
        }

        private static float OuterAt(float g, float[] w)
        {
            return w[0] + (FromFront(g) / (float)Math.PI) * (w[1] - w[0]);
        }

        private static float InnerAt(float g)
        {
            return INNER[0] + (Wrap(g + (float)Math.PI / 2) / PxMath.TAU) * (INNER[1] - INNER[0]);
        }

        private static float RuneAngle(int k)
        {
            return -(float)Math.PI / 2 + ((k + 0.5f) * PxMath.TAU) / NRUNE;
        }

        private static float RuneLit(int k)
        {
            return RUNES[0] + k * (RUNES[1] - RUNES[0]) / (NRUNE - 1);
        }

        private static float RuneOut(int k)
        {
            return BREAK + 0.2f + k * 0.08f;
        }

        private float Level(float t)
        {
            if (t < RUNES[0]) return 0.55f;
            if (t < FLASH) return 0.55f + 0.4f * PxMath.Smooth(RUNES[0], FLASH, t);
            if (t < FLASH + 0.07f) return 1.2f;
            if (t < BREAK) return 0.92f;
            return 0.92f * (1f - PxMath.Smooth(BREAK, GONE, t));
        }

        private uint LineCol(float lvl, float age)
        {
            if (age < 0.05f) return PxColor.White;
            if (age < 0.16f) return _c[6];
            if (lvl > 1f) return PxColor.White;
            if (lvl > 0.8f) return _c[6];
            if (lvl > 0.45f) return _c[5];
            if (lvl > 0.28f) return _c[4];
            return _c[3];
        }

        private float LineA(float lvl) => PxMath.Clamp(lvl / 0.3f);

        private void PlaneLine(PxPainter p, float p0x, float p0y, float p1x, float p1y, float t0, float dur, float lvl, bool far)
        {
            float s = PxMath.Clamp((_t - t0) / dur);
            if (s <= 0f) return;
            float u0 = 0f, u1 = s;
            float v0 = p0y, v1 = p1y;
            if ((v0 < 0f) != (v1 < 0f))
            {
                float uc = v0 / (v0 - v1);
                if ((v0 < 0f) == far) u1 = Math.Min(u1, uc); else u0 = uc;
            }
            else if ((v0 < 0f) != far) return;
            if (u1 <= u0) return;
            float Px(float u) => p0x + (p1x - p0x) * u;
            float Py(float u) => (v0 + (v1 - v0) * u) * SY;
            p.Line(Px(u0), Py(u0), Px(u1), Py(u1),
                q => LineCol(lvl, _t - (t0 + (u0 + (u1 - u0) * q) * dur)),
                LineA(lvl));
        }

        private void Circle(PxPainter p, bool far)
        {
            if (_t >= GONE) return;
            float lvl = Level(_t);
            Func<float, bool> keep = far ? (Func<float, bool>)(g => Math.Sin(g) < 0f) : (Func<float, bool>)(g => Math.Sin(g) >= 0f);
            float a = LineA(lvl);

            void Ring(float r, Func<float, float> when, Func<float, bool> chase)
            {
                PxArcaneLib.FloorRing(p, 0f, 0f, r, SY,
                    g => chase != null && chase(g) ? PxColor.White : LineCol(lvl, _t - when(g)),
                    g => _t < when(g) ? 0f : a, keep);
            }

            float? run = _t > RUNES[0] && _t < BREAK ? (_t - RUNES[0]) * 5f + (_t - RUNES[0]) * (_t - RUNES[0]) * 4f : (float?)null;
            Func<float, bool> chase = null;
            if (run != null)
            {
                float rv = run.Value;
                chase = g =>
                {
                    foreach (float o in new[] { 0f, (float)Math.PI })
                    {
                        if (Math.Abs((float)Math.Atan2(Math.Sin(g - rv - o), Math.Cos(g - rv - o))) < 0.22f) return true;
                    }
                    return false;
                };
            }
            Ring(R, g => OuterAt(g, PEN), chase);
            Ring(R2, g => OuterAt(g, PEN2), null);
            Ring(RI, InnerAt, null);

            // 两道外圈之间的刻度辐条
            for (int j = 0; j < 32; j++)
            {
                float g = ((j + 0.5f) * PxMath.TAU) / 32f;
                if ((Math.Sin(g) < 0f) != far) continue;
                float when = OuterAt(g, PEN2) + 0.03f;
                if (_t < when) continue;
                p.Line((float)Math.Cos(g) * R2, (float)Math.Sin(g) * R2 * SY,
                    (float)Math.Cos(g) * R, (float)Math.Sin(g) * R * SY,
                    LineCol(lvl, _t - when), a * (j % 2 != 0 ? 0.6f : 1f));
            }
            foreach (var e in _edges)
                PlaneLine(p, e.P0X, e.P0Y, e.P1X, e.P1Y, e.T0, e.Dur, lvl, far);
        }

        private void Runes(PxPainter p, bool far)
        {
            for (int k = 0; k < NRUNE; k++)
            {
                float g = RuneAngle(k);
                if ((Math.Sin(g) < 0f) != far) continue;
                float x = (float)Math.Cos(g) * RR;
                float y0 = (float)Math.Sin(g) * RR * SY;
                float lit = _t - RuneLit(k);
                float gone = PxMath.Clamp((_t - RuneOut(k)) / 0.25f);
                if (_t < InnerAt(g) || gone >= 1f) continue;
                if (lit < 0f)
                {
                    PxArcaneLib.Glyph(p, k, x, y0 - 1f, _c[3]);
                    continue;
                }
                float rise = 3f * PxMath.OutBack(PxMath.Clamp(lit / 0.2f), 2.4f);
                float bob = lit > 0.2f ? (float)Math.Sin(_t * 5f + k) * 0.5f : 0f;
                float y = y0 - 1f - rise + bob;
                bool hot = lit < 0.07f || (_t > FLASH && _t < FLASH + 0.07f);
                float lvl = Level(_t);
                PxArcaneLib.Glyph(p, k, x, y, hot || lvl > 0.8f ? PxColor.White : _c[6], 1f - gone, hot ? _c[6] : _c[4]);
                if (lit < 0.1f)
                    PxSim.Sparkle(p, x, y - 2f, 4f * (1f - lit / 0.1f) + 1f, _c[6], _c[5], 0.5f);
                p.Glow(x, y - 2f, 8f, _c[5], (0.3f + 0.3f * lvl) * (1f - gone));
                p.Glow(x, y0, 6f, _c[4], 0.2f * (1f - gone));
            }
        }

        private void Column(PxPainter p)
        {
            if (_t < FLASH - 0.22f || _t > BREAK + 0.6f) return;
            if (_t < FLASH)
            {
                float a = PxMath.Smooth(FLASH - 0.22f, FLASH - 0.04f, _t);
                float earlyTop = -(TOP - 10f) * PxMath.OutCubic(a);
                for (float y = -1f; y >= earlyTop; y--)
                    p.Dot(0f, y, y > earlyTop + 6f ? _c[6] : PxColor.White, a * (0.35f + 0.65f * (1f + y / TOP)));
                p.Glow(0f, earlyTop, 9f, _c[6], 0.5f * a);
                p.Glow(0f, -6f, 24f, _c[5], 0.4f * a);
                return;
            }
            float u = _t - FLASH;
            float brk = PxMath.Clamp((_t - BREAK) / 0.45f);
            float top = -TOP * PxMath.OutExpo(PxMath.Clamp(u / 0.09f));
            float w = _t < BREAK
                ? W * (1f + 0.38f * (float)Math.Exp(-u * 9f))
                : W * (1f - PxMath.OutCubic(brk) * 0.85f);
            float fade = 1f - PxMath.Smooth(BREAK + 0.25f, BREAK + 0.55f, _t);
            bool white = u < 0.067f;
            if (fade <= 0f) return;

            for (float y = 3f; y >= (float)Math.Ceiling(top); y--)
            {
                float h = -y;
                float ww = w * (1f + 0.5f * (float)Math.Exp(-Math.Max(0f, h) / 6f));
                float pulse = PxMath.Fract(h * 0.022f - u * 2.6f) < 0.07f ? 1f : 0f;
                for (float x = (float)Math.Floor(-ww * 1.3f); x <= (float)Math.Ceiling(ww * 1.3f); x++)
                {
                    float q = Math.Abs(x + 0.5f) / ww;
                    if (brk > 0f && PxMath.Noise2(x * 0.32f, h * 0.11f - (_t - BREAK) * 6f, Seed) * 0.5f + 0.5f < brk * 1.25f - 0.1f) continue;
                    int lv = q < 0.2f ? 0 : q < 0.42f ? 1 : q < 0.66f ? 2 : q < 0.88f ? 3 : 4;
                    foreach (var s in _strands)
                    {
                        if (Math.Abs((x + 0.5f) / ww - s.O - 0.05f * (float)Math.Sin(_t * s.F + s.O * 9f)) < s.W)
                            lv = Math.Max(0, lv - 1);
                    }
                    lv = white ? 0 : Math.Max(0, lv - (int)pulse);
                    float a = (q < 0.88f ? 1f : (1.3f - q) / 0.42f) * fade;
                    if (a <= PxArcaneLib.BayerAt(x, y) * (q < 0.66f ? 0.2f : 1f)) continue;
                    p.Px(x, y, _col[lv]);
                }
                if (((int)h & 7) == 0 && h < TOP - ww * 2.4f - 8f)
                    p.Glow(0f, y, ww * 2.4f + 6f, _c[5], 0.3f * fade);
            }
            // 沿柱爬升的光晕
            for (int i = 0; i < 6; i++)
            {
                float k = (_t - (FLASH + 0.08f + i * 0.16f)) / 0.8f;
                if (k < 0f || k > 1f) continue;
                float rx = w * 1.4f * (1f + k * 0.35f);
                float ry = rx * 0.3f;
                float yc = -3f - PxMath.OutQuad(k) * 120f;
                int n = (int)Math.Ceiling(rx * 7f);
                for (int j = 0; j < n; j++)
                {
                    float g = j / (float)n * PxMath.TAU;
                    p.Dot((float)Math.Cos(g) * rx, yc + (float)Math.Sin(g) * ry,
                        k < 0.3f ? PxColor.White : _c[6], (1f - k) * fade * (Math.Sin(g) < 0f ? 0.6f : 1f));
                }
            }
            p.Glow(0f, -4f, 34f, _c[6], 0.45f * fade);
            p.Glow(0f, -60f, 70f, _c[4], 0.25f * fade);
        }

        private void Shock(PxPainter p, bool far)
        {
            var waves = new (float D, float R0, float R1, float Th, float Dur)[]
            {
                (0f, R * 0.6f, R * 2f, 6f, 0.5f),
                (0.08f, R * 0.4f, R * 1.4f, 3f, 0.4f)
            };
            foreach (var wv in waves)
            {
                float k = (_t - FLASH - wv.D) / wv.Dur;
                if (k < 0f || k >= 1f) continue;
                PxSim.Band(p, 0f, 0f, wv.R0 + (wv.R1 - wv.R0) * PxMath.OutCubic(k), SY,
                    Math.Max(1f, wv.Th * (1f - k)), 1.15f - k,
                    new[] { _c[3], _c[5], _c[6], PxColor.White },
                    g => (Math.Sin(g) < 0f) == far, k < 0.2f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            var rng = _r;
            uint[] C = _c;

            // 落笔沿途撒落闪屑
            if (_t > PEN[0] && _t < STAR[1] && rng.Chance(0.5f))
            {
                float x, y;
                if (_t < PEN[1])
                {
                    float g = (float)Math.PI / 2 + rng.Sign() * ((_t - PEN[0]) / (PEN[1] - PEN[0])) * (float)Math.PI;
                    x = (float)Math.Cos(g) * R;
                    y = (float)Math.Sin(g) * R * SY;
                }
                else if (_t < INNER[1])
                {
                    float g = -(float)Math.PI / 2 + ((_t - INNER[0]) / (INNER[1] - INNER[0])) * PxMath.TAU;
                    x = (float)Math.Cos(g) * RI;
                    y = (float)Math.Sin(g) * RI * SY;
                }
                else
                {
                    var active = _edges.Find(e => _t >= e.T0 && _t < e.T0 + e.Dur);
                    var e = active ?? _edges[0];
                    float s = PxMath.Clamp((_t - e.T0) / e.Dur);
                    x = e.P0X + (e.P1X - e.P0X) * s;
                    y = (e.P0Y + (e.P1Y - e.P0Y) * s) * SY;
                }
                _ps.Spawn(PxKind.Ember, x, y - 1f, rng.Range(-12f, 12f), rng.Range(-30f, -8f),
                    rng.Range(0.25f, 0.55f), C[6], 1f);
            }
            // 汇聚：地面流光奔入阵心
            if (_t > RUNES[1] - 0.1f && _t < FLASH - 0.05f && rng.Chance(0.7f))
            {
                float g = rng.Range(0f, PxMath.TAU);
                float D = rng.Range(R * 0.7f, R * 1.1f);
                float T = rng.Range(0.16f, 0.24f);
                float v = (D * 3f) / ((float)Math.Exp(3f * T) - 1f);
                float x = (float)Math.Cos(g) * D;
                float y = (float)Math.Sin(g) * D * SY - 1f;
                float l = (float)Math.Sqrt(x * x + (y + 2f) * (y + 2f));
                if (l <= 0.0001f) l = 1f;
                _ps.Spawn(PxKind.Streak, x, y, (-x / l) * v, ((-2f - y) / l) * v, T, rng.Chance(0.5f) ? C[6] : C[5]);
            }
            if (!_flashed && _t >= FLASH)
            {
                _flashed = true;
                _lights.Add(0f, -56f, 104f, C[5], 0.9f, 0.6f);
                _lights.Add(0f, -5f, 36f, PxColor.White, 0.8f, 0.14f);
                for (int i = 0; i < 36; i++)
                {
                    float s = rng.Sign(), sp = rng.Range(80f, 175f);
                    _ps.Spawn(PxKind.Spark, s * rng.Range(0f, R * 0.5f), -1f, s * sp, -rng.Range(30f, 180f), rng.Range(0.25f, 0.7f));
                }
                for (int i = 0; i < 26; i++)
                    _ps.Spawn(PxKind.Star, rng.Range(-R, R), -rng.Range(1f, 6f), rng.Range(-20f, 20f), -rng.Range(40f, 130f),
                        rng.Range(0.5f, 1.1f), rng.Pick(new[] { PxColor.White, C[6], C[5] }), rng.Range(0.8f, 2.3f));
                for (int i = 0; i < 34; i++)
                {
                    float s = rng.Sign();
                    _ps.Spawn(PxKind.Star, s * rng.Range(0f, 14f), -rng.Range(1f, 4f), s * rng.Range(50f, 140f), -rng.Range(10f, 90f),
                        rng.Range(0.4f, 0.95f), rng.Pick(new[] { PxColor.White, C[6], C[6], C[5] }), rng.Range(0.7f, 2.2f));
                }
            }
            // 燃烧法阵上的零星闪光
            if (_t > RUNES[0] && _t < BREAK + 0.2f && rng.Chance(0.12f))
            {
                float g = rng.Range(0f, PxMath.TAU);
                float r = rng.Pick(new[] { R, R2, RI });
                _ps.Spawn(PxKind.Star, (float)Math.Cos(g) * r, (float)Math.Sin(g) * r * SY - 0.5f, 0f, -rng.Range(2f, 8f),
                    rng.Range(0.25f, 0.45f), rng.Pick(new[] { PxColor.White, C[6] }), rng.Range(0.8f, 2f));
            }
            // 光柱抛洒星屑，内部流光上涌
            if (_t > FLASH && _t < BREAK)
            {
                if (rng.Chance(0.5f))
                    _ps.Spawn(PxKind.Star, rng.Range(-1f, 1f) * W * 1.5f, -rng.Range(0f, 120f), rng.Range(-10f, 10f), -rng.Range(30f, 85f),
                        rng.Range(0.5f, 1.1f), rng.Pick(new[] { PxColor.White, C[6], C[5] }), rng.Range(0.7f, 2f));
                if (rng.Chance(0.35f))
                    _ps.Spawn(PxKind.Mote, rng.Range(-1f, 1f) * W * 0.8f, -rng.Range(0f, 50f), 0f, -rng.Range(160f, 300f),
                        rng.Range(0.2f, 0.35f), rng.Chance(0.5f) ? PxColor.White : C[6], 0.8f);
            }
            // 光柱碎成飞屑，随上升闪烁
            if (!_broke && _t >= BREAK)
            {
                _broke = true;
                for (int i = 0; i < 46; i++)
                    _ps.Spawn(PxKind.Star, rng.Range(-1f, 1f) * W * 0.9f, -rng.Range(2f, TOP * 0.8f), rng.Range(-12f, 12f), -rng.Range(8f, 40f),
                        rng.Range(0.5f, 1.15f), rng.Pick(new[] { PxColor.White, PxColor.White, C[6], C[5] }), rng.Range(0.6f, 2.4f));
            }
            if (_t > BREAK && _t < BREAK + 0.4f && rng.Chance(0.8f))
            {
                _ps.Spawn(PxKind.Star, rng.Range(-1f, 1f) * W * 0.7f, -rng.Range(2f, TOP * 0.78f), rng.Range(-8f, 8f), -rng.Range(10f, 50f),
                    rng.Range(0.4f, 0.9f), rng.Pick(new[] { PxColor.White, C[6], C[5] }), rng.Range(0.6f, 1.8f));
                if (rng.Chance(0.4f))
                    _ps.Spawn(PxKind.Mote, rng.Range(-1f, 1f) * W * 0.5f, -rng.Range(2f, TOP * 0.7f), 0f, -rng.Range(60f, 140f),
                        rng.Range(0.2f, 0.4f), C[6], 0.7f);
            }
            // 符文逐一熄灭，各带一小团飞屑
            for (int k = 0; k < NRUNE; k++)
            {
                if (_out[k] || _t < RuneOut(k)) continue;
                _out[k] = true;
                float g = RuneAngle(k);
                float x = (float)Math.Cos(g) * RR;
                float y = (float)Math.Sin(g) * RR * SY - 5f;
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Star, x + rng.Range(-2f, 2f), y + rng.Range(-2f, 2f), rng.Range(-14f, 14f), -rng.Range(10f, 40f),
                        rng.Range(0.3f, 0.55f), rng.Pick(new[] { PxColor.White, C[6] }), rng.Range(0.6f, 1.6f));
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            uint[] C = _c;
            float lvl = Level(_t);
            if (_t < GONE)
            {
                float k = lvl * PxMath.Smooth(PEN[0], PEN[1] + 0.2f, _t);
                p.Glow(0f, 0f, R * 1.3f, C[4], 0.28f * k);
                foreach (float s in new[] { -1f, 1f })
                    p.Glow(s * R * 0.6f, 1f, R * 0.7f, C[5], 0.12f * k);
            }
            Shock(p, true);
            Circle(p, true);
            Runes(p, true);
            Column(p);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Shock(p, false);
            Circle(p, false);
            Runes(p, false);
            // 落笔白尖：绕环书写
            void Pen(float x, float y)
            {
                PxSim.Sparkle(p, x, y, 2f, _c[6], _c[5], 0.5f);
                p.Glow(x, y, 7f, _c[6], 0.45f);
            }
            if (_t > PEN[0] && _t < PEN[1])
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    float g = (float)Math.PI / 2 + s * ((_t - PEN[0]) / (PEN[1] - PEN[0])) * (float)Math.PI;
                    Pen((float)Math.Cos(g) * R, (float)Math.Sin(g) * R * SY);
                }
            }
            if (_t > INNER[0] && _t < INNER[1])
            {
                float g = -(float)Math.PI / 2 + ((_t - INNER[0]) / (INNER[1] - INNER[0])) * PxMath.TAU;
                Pen((float)Math.Cos(g) * RI, (float)Math.Sin(g) * RI * SY);
            }
            foreach (var e in _edges)
            {
                if (_t <= e.T0 || _t >= e.T0 + e.Dur) continue;
                float s = (_t - e.T0) / e.Dur;
                Pen(e.P0X + (e.P1X - e.P0X) * s, (e.P0Y + (e.P1Y - e.P0Y) * s) * SY);
            }
            // 白闪
            if (_t >= FLASH && _t < FLASH + 0.24f)
            {
                float a = (_t - FLASH) / 0.24f;
                PxSim.Flare(p, 0f, -8f, 34f * (float)Math.Pow(1f - a, 1.5f), 1f - a, _c);
                p.Glow(0f, -26f, 56f, PxColor.White, 0.5f * (1f - a));
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
