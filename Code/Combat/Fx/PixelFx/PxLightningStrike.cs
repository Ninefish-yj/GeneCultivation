using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    // 阶梯先导、主击闪动、冷却通道与焦痕改编自 Sprite Fusion 开源闪电
    // (https://www.spritefusion.com/pixel-art-vfx/lightning)，MIT License, Copyright (c) 2026 Hugo Duprez。

    /// <summary>地面裂隙的一条枝：点带深度 d。</summary>
    internal sealed class StrikeBranch
    {
        public List<float[]> Pts = new List<float[]>();
        public float W = 1f;
    }

    /// <summary>
    /// 落雷（上游 lightning-strike）：地面符文蓄能、场景变暗，粗雷劈中符文，电弧沿裂开的地纹窜出，
    /// 通道随后崩解成焦痕。3s 单次，240×264，原点 (120,228)。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxLightningStrike : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "lightning-strike", "落雷", 240, 264, 120, 228, 3f, 30, "ground");

        private const float W = 120f;
        private const float Top = -224f;
        private const float Rx = 28f;
        private const float Sy = 0.22f;
        private const float Reach = 52f;
        private const float Lead0 = 0.48f;
        private const int Steps = 9;
        private const float Meet = -30f;

        private static readonly float[][] Strokes =
        {
            new[] { 0.76f, 1f }, new[] { 1.04f, 0.8f }, new[] { 1.26f, 0.55f }
        };
        private static readonly float[] Flick = { 1f, 0.72f, 0.3f, 0.95f, 0.5f, 0.8f, 0.22f };
        private static readonly float S1 = Strokes[0][0];

        private static readonly uint Night = PxColor.Hex("#04030a");
        private static readonly uint Dust = PxColor.Hex("#6e6382");
        private static readonly uint[] Stone =
        {
            PxColor.Hex("#655b7a"), PxColor.Hex("#4a4263"), PxColor.Hex("#342d45")
        };

        private readonly uint[] _c;
        private readonly uint[] _s;
        private readonly int _seed;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxParticles _hot;
        private readonly PxLights _lights = new PxLights();
        private readonly List<PxBolt> _bolts = new List<PxBolt>();
        private readonly List<StrikeBranch> _tree = new List<StrikeBranch>();
        private readonly List<float> _gone = new List<float>();
        private readonly float _x0;
        private int _struck = -1;
        private float _t;

        private static float Level(float a)
        {
            if (a < 0f) return 0f;
            int i = (int)Math.Floor(a * 30 + 1e-4);
            return i >= 0 && i < Flick.Length ? Flick[i] : 0f;
        }

        private sealed class Cur { public int I; public float A, K; }

        public PxLightningStrike(uint[] palette = null, uint[] sparks = null, int seed = 5)
        {
            _c = PxColor.Fit(palette ?? PxLightningLib.Volt, 8);
            _s = sparks ?? PxLightningLib.Plasma;
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, _s);
            _hot = new PxParticles(seed + 1, x => 0f);

            _x0 = _r.Range(8f, 18f) * (_r.Chance(0.5f) ? 1f : -1f);
            var main = Keep(PxLightningLib.Zigzag(_r, _x0, Top, 0f, -1f, 0.17f, 0.5f));
            var trunk = main.Paths[0].Pts;
            _bolts.Add(main);
            _bolts.Add(PxLightningLib.Bend(NewTrunk(trunk), (x, y) =>
                new[] { x + 1.5f * (float)Math.Sin(Math.PI * y / Top), y }));
            _bolts.Add(PxLightningLib.Bend(NewTrunk(trunk), (x, y) =>
                new[] { x + 3f * (float)Math.Sin(Math.PI * y / Top), y }));

            var end = _bolts[Strokes.Length - 1].Paths[0].Pts;
            var last = Strokes[Strokes.Length - 1];
            foreach (var pt in end)
            {
                _gone.Add(last[0] + 0.25f + 0.75f * (0.55f * PxMath.Rand(_seed, end.IndexOf(pt), 5)
                    + 0.45f * (1f - pt[1] / Top)));
            }
            GrowTree();
        }

        private static PxBolt NewTrunk(List<float[]> pts)
        {
            return new PxBolt { Paths = new List<PxBoltPath> { new PxBoltPath { Pts = pts, W = 1f } } };
        }

        private static PxBolt Keep(PxBolt b)
        {
            var paths = new List<PxBoltPath>();
            foreach (var q in b.Paths)
            {
                var pts = new List<float[]>();
                foreach (var pt in q.Pts)
                {
                    if (Math.Abs(pt[0]) > W - 5f || pt[1] > -3f || pt[1] < Top + 6f) break;
                    pts.Add(pt);
                }
                if (q.W >= 1f || pts.Count > 3)
                    paths.Add(new PxBoltPath { W = q.W, Pts = q.W >= 1f ? q.Pts : pts });
            }
            return new PxBolt { Paths = paths };
        }

        private void GrowTree()
        {
            void Grow(float x, float y, float a, float len, float w, float d, int depth)
            {
                var pts = new List<float[]> { new[] { x, y, d } };
                for (float s = 0; s < len; s += 1.5f)
                {
                    a += _r.Range(-0.32f, 0.32f);
                    x += (float)Math.Cos(a) * 1.5f;
                    y = PxMath.Clamp(y + (float)Math.Sin(a) * 0.45f, 0f, 5f);
                    d += 1.5f;
                    pts.Add(new[] { x, y, d });
                    if (depth < 2 && s > 3 && _r.Chance(0.09f))
                        Grow(x, y, a + _r.Sign() * _r.Range(0.5f, 1.2f),
                            (len - s) * _r.Range(0.3f, 0.6f), w * 0.6f, d, depth + 1);
                }
                _tree.Add(new StrikeBranch { Pts = pts, W = w });
            }
            for (int i = 0; i < 6; i++)
                Grow(_r.Range(-1f, 1f), _r.Range(0f, 1f),
                    i % 2 == 1 ? _r.Range(-0.5f, 0.7f) : (float)Math.PI + _r.Range(-0.7f, 0.5f),
                    Reach * _r.Range(0.55f, 1f), 1f, 0f, 0);
        }

        private Cur Now()
        {
            for (int i = Strokes.Length - 1; i >= 0; i--)
                if (_t >= Strokes[i][0])
                    return new Cur { I = i, A = _t - Strokes[i][0], K = Level(_t - Strokes[i][0]) * Strokes[i][1] };
            return null;
        }

        private float Charge() { return (float)Math.Pow(PxMath.Clamp(_t / S1), 1.5); }

        private float HeatAt()
        {
            if (_struck < 0) return 0f;
            float m = 0f;
            for (int i = 0; i <= _struck; i++)
                m = Math.Max(m, Strokes[i][1] * (float)Math.Pow(PxMath.Clamp(1f - (_t - Strokes[i][0]) / 1.6f), 1.4));
            return m;
        }

        public void Update(float dt)
        {
            _t += dt;
            for (int i = 0; i < Strokes.Length; i++)
            {
                if (_struck >= i || _t < Strokes[i][0]) continue;
                _struck = i;
                float k = Strokes[i][1];
                _lights.Add(0f, -50f, 120f, _c[4], 0.55f * k, 0.4f);
                _lights.Add(0f, -3f, 24f, PxColor.White, 0.5f * k, 0.1f);
                for (int j = 0; j < Math.Round(44 * k); j++)
                {
                    float a = -(float)Math.PI / 2 + _r.Range(-1.3f, 1.3f);
                    float sp = _r.Range(110f, 320f) * (0.65f + 0.35f * k);
                    _ps.Spawn(PxKind.Spark, _r.Range(-1.5f, 1.5f), -2f, (float)Math.Cos(a) * sp,
                        (float)Math.Sin(a) * sp, _r.Range(0.2f, 0.55f));
                }
                for (int j = 0; j < Math.Round(12 * k); j++)
                {
                    float a = -(float)Math.PI / 2 + _r.Range(-1.2f, 1.2f);
                    float sp = _r.Range(70f, 220f);
                    _hot.Spawn(PxKind.Spark, _r.Range(-2f, 2f), -1f, (float)Math.Cos(a) * sp,
                        (float)Math.Sin(a) * sp, _r.Range(0.5f, 1f));
                }
                for (int j = 0; j < Math.Round(5 * k); j++)
                    _hot.Spawn(PxKind.Ember, _r.Range(-4f, 4f), -2f, _r.Range(-25f, 25f),
                        -_r.Range(30f, 80f), _r.Range(0.8f, 1.5f));
                for (int j = 0; j < Math.Round(18 * k); j++)
                {
                    float a = -(float)Math.PI / 2 + _r.Range(-1.1f, 1.1f);
                    float sp = _r.Range(50f, 190f);
                    _ps.Spawn(PxKind.Grit, _r.Range(-3f, 3f), -1f, (float)Math.Cos(a) * sp,
                        (float)Math.Sin(a) * sp, _r.Range(1f, 1.5f), _r.Pick(Stone),
                        _r.Chance(0.35f) ? 2f : 1f);
                }
                for (int j = 0; j < 8; j++)
                    _ps.Spawn(PxKind.Dust, _r.Range(-3f, 3f), -1f, _r.Sign() * _r.Range(30f, 110f),
                        -_r.Range(4f, 24f), _r.Range(0.4f, 0.8f), Dust, _r.Range(1.5f, 3f));
                for (int j = 0; j < Math.Round(4 * k); j++)
                    _ps.Spawn(PxKind.Smoke, _r.Range(-8f, 8f), -4f, _r.Range(-10f, 10f),
                        -_r.Range(10f, 25f), _r.Range(1.1f, 1.6f),
                        PxColor.Mix(PxLightningLib.Ash, _c[2], 0.3f), _r.Range(3f, 6f), _r.Range(0.05f, 0.25f));
            }

            if (_struck >= 0 && _t < 1.7f && _r.Chance(6f * dt))
                _ps.Spawn(PxKind.Smoke, _r.Range(-8f, 8f), -2f, _r.Range(-4f, 4f), -_r.Range(9f, 17f),
                    _r.Range(1f, 1.3f), 0u, _r.Range(2f, 3.5f));

            var end = _bolts[Strokes.Length - 1].Paths[0].Pts;
            for (int i = 0; i < end.Count - 1; i++)
                if (_gone[i] <= _t && _gone[i] > _t - dt && PxMath.Rand(_seed, i, 6) < 0.5f)
                    _ps.Spawn(PxKind.Mote, end[i][0], end[i][1], _r.Range(-8f, 8f), _r.Range(6f, 22f),
                        _r.Range(0.4f, 0.8f), _r.Chance(0.5f) ? _c[5] : _c[4], _r.Range(0.5f, 0.9f));

            _ps.Update(dt);
            _hot.Update(dt);
            _lights.Update(dt);
        }

        /// <summary>地面符文：外圈虚线缓转、十字刻度、内圈与核心；near 取前/后半圈。</summary>
        private void Sigil(PxPainter p, float t, float k, bool near)
        {
            float reveal = PxMath.Clamp(t / 0.22f);
            float spin = t * 0.8f;
            float burnt = t > S1 ? t - S1 : -1f;
            if (burnt > 0.45f) return;
            float a0 = burnt < 0f ? 1f : burnt < 0.07f ? 1f : 1f - (burnt - 0.07f) / 0.38f;
            bool hot = burnt >= 0f && burnt < 0.07f;

            bool On(float a) => (float)Math.Sin(a) >= 0f == near;
            float From(float a) =>
                (float)Math.Abs((((a - (float)Math.PI / 2f) % PxMath.TAU) + PxMath.TAU + (float)Math.PI) % PxMath.TAU - (float)Math.PI) / (float)Math.PI;

            for (int i = 0; i < 22; i++)
            {
                float a = (i / 22f) * PxMath.TAU + spin;
                if (!On(a) || From(a) > reveal) continue;
                foreach (var da in new[] { 0f, 0.06f, 0.12f })
                {
                    float x = (float)Math.Cos(a + da) * Rx;
                    float y = (float)Math.Sin(a + da) * Rx * Sy;
                    uint col = hot ? PxColor.White : near ? (k > 0.7f ? _c[6] : _c[5]) : k > 0.7f ? _c[4] : _c[3];
                    p.Dot(x, y, col, a0);
                    if (near) p.Dot(x, y + 1f, hot ? _c[6] : _c[2], a0);
                }
                if (i % 3 == 0) p.Glow((float)Math.Cos(a) * Rx, (float)Math.Sin(a) * Rx * Sy, 5f, _c[4], 0.3f * k * a0);
            }
            for (int j = 0; j < 4; j++)
            {
                float a = spin * -0.5f + (j * PxMath.TAU) / 4f + (float)Math.PI / 4f;
                if (!On(a) || reveal < 1f) continue;
                p.Line((float)Math.Cos(a) * (Rx - 5f), (float)Math.Sin(a) * (Rx - 5f) * Sy,
                    (float)Math.Cos(a) * (Rx + 5f), (float)Math.Sin(a) * (Rx + 5f) * Sy,
                    hot ? PxColor.White : near ? _c[6] : _c[4], a0);
            }
            if (t > 0.3f)
                for (float a = 0f; a < PxMath.TAU; a += 0.09f)
                {
                    if (!On(a)) continue;
                    p.Dot((float)Math.Cos(a) * 14f, (float)Math.Sin(a) * 14f * Sy,
                        hot ? PxColor.White : near ? _c[4] : _c[2], a0 * PxMath.Clamp((t - 0.3f) / 0.12f));
                }
            if (near && burnt < 0f)
            {
                float pulse = 0.6f + 0.4f * (float)Math.Sin(t * (10f + 30f * k));
                p.Px(0f, 0f, k > 0.5f ? PxColor.White : _c[6]);
                foreach (var d in new[] { new[] { 1f, 0f }, new[] { -1f, 0f }, new[] { 0f, -1f } })
                    p.Px(d[0], d[1], _c[5]);
                p.Glow(0f, -1f, 10f + 10f * k, _c[5], 0.3f + 0.4f * k * pulse);
            }
        }

        public void DrawBack(PxPainter p)
        {
            // 落雷前一拍场景压暗，雷闪时散去
            float dark = 0.5f * PxMath.Smooth(0.46f, 0.66f, _t) * (1f - PxMath.Smooth(S1 - 0.01f, S1 + 0.02f, _t));
            if (dark > 0.01f)
                for (float y = -228f; y < 36f; y++)
                    for (float x = -W; x < W; x++)
                    {
                        float d = (float)Math.Sqrt((x / W) * (x / W) + ((y + 96f) / 132f) * ((y + 96f) / 132f));
                        float a = dark * (1f - PxMath.Smooth(0.55f, 1f, d));
                        if (a > 0.01f) p.Blend(x + 0.5f, y + 0.5f, Night, a);
                    }

            Sigil(p, _t, Charge(), false);

            if (_struck >= 0)
            {
                var s = Now();
                float front = Reach * PxMath.OutCubic(PxMath.Clamp((_t - S1) / 0.35f));
                float T0 = HeatAt();
                float fade = 1f - PxMath.Smooth(2.3f, 2.95f, _t);
                float elec = s != null && s.A < 0.14f ? s.K * (1f - s.A / 0.14f) : 0f;
                foreach (var br in _tree)
                    for (int pi = 0; pi < br.Pts.Count; pi++)
                    {
                        var pt = br.Pts[pi];
                        float d = pt[2];
                        if (d > front) break;
                        float q = d / Reach;
                        float n = PxMath.Rand((int)Math.Round(pt[0] * 2), (int)Math.Round(pt[1] * 2), 9);
                        bool fresh = d > front - 6f && front < Reach;
                        float T = T0 * (1.15f - q) * (br.W < 1f ? 0.8f : 1f) - n * 0.25f;
                        uint c = fresh || (elec > 0.3f && n < 0.85f) ? (q < 0.5f ? PxColor.White : _c[6])
                            : PxLightningLib.Heat(T) != 0u ? PxLightningLib.Heat(T) : PxLightningLib.Soot2;
                        p.Dot(pt[0], pt[1] + 1f, PxLightningLib.Soot, fade);
                        p.Dot(pt[0], pt[1], c, fade);
                        if (br.W >= 1f && d < 9f) p.Dot(pt[0], pt[1] + 2f, PxLightningLib.Soot, fade);
                        if ((fresh || elec > 0.3f) && ((int)Math.Round(d) & 3) == 0)
                            p.Glow(pt[0], pt[1], 7f, _c[5], 0.4f);
                        else if (T > 0.2f && ((int)Math.Round(d) & 3) == 0)
                            p.Glow(pt[0], pt[1], 5f, c, 0.2f * T);
                    }
                PxLightningLib.Scorch(p, 0f, 0f, 12f, T0, fade);
                if (T0 > 0f) p.Glow(0f, -2f, 34f, PxLightningLib.Heat(0.55f), 0.3f * T0);
            }

            _ps.Draw(p, "back");
            _hot.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            var s = Now();
            int f = (int)Math.Floor(_t * 30 + 1e-4);
            float k = Charge();
            Sigil(p, _t, k, true);

            // 符文上升起的静电，越多越密
            if (_t > 0.15f && _t < S1)
            {
                var r = PxLightningLib.RngOf(_seed, 61, f);
                for (int i = 0; i < Math.Round(1 + 4 * k); i++)
                {
                    float a = r.Range(0f, PxMath.TAU);
                    float x = (float)Math.Cos(a) * Rx, y = (float)Math.Sin(a) * Rx * Sy;
                    var bolt = PxLightningLib.Zigzag(r, x, y, x + r.Range(-2.5f, 2.5f),
                        y - r.Range(4f, 9f) * (0.6f + k), 0.45f, 0.3f);
                    PxLightningLib.Crackle(p, bolt, 0.45f + 0.4f * k, _c, 0.3f);
                }
                p.Glow(0f, -2f, 36f, _c[4], 0.12f + 0.3f * k);
            }

            // 阶梯先导自天而下，符文中升起一道流注相接
            if (_t >= Lead0 && _t < S1)
            {
                float u = PxMath.Clamp((_t - Lead0) / (S1 - Lead0));
                int st = Math.Min(Steps, (int)Math.Floor(u * Steps) + 1);
                float fresh = 1f - ((u * Steps) % 1);
                float reach = Top + (Meet - Top) * (float)Math.Pow(st / Steps, 1.2);
                float prev = Top + (Meet - Top) * (float)Math.Pow((st - 1f) / Steps, 1.2);
                foreach (var q in _bolts[0].Paths)
                {
                    bool tk = q.W >= 1f;
                    for (int i = 0; i < q.Pts.Count - 1; i++)
                    {
                        float ax = q.Pts[i][0], ay = q.Pts[i][1];
                        float bx = q.Pts[i + 1][0], by = q.Pts[i + 1][1];
                        if (by > reach)
                        {
                            if (ay <= reach && i > 0)
                            {
                                p.Px(ax, ay, PxColor.White);
                                p.Glow(ax, ay, 7f, _c[5], 0.5f * fresh + 0.15f);
                            }
                            break;
                        }
                        bool young = by > prev;
                        p.Line(ax, ay, bx, by, young ? (fresh > 0.4f ? (tk ? _c[6] : _c[5]) : _c[4]) : tk ? _c[3] : _c[2]);
                        if (i % 4 == 0 && ay > Top + 14f)
                            p.Glow(ax, ay, young ? 8f : 5f, _c[4], young ? 0.3f * fresh + 0.1f : 0.12f);
                    }
                }
                if (_t > 0.62f)
                {
                    float h = -Meet * PxMath.OutQuad((_t - 0.62f) / (S1 - 0.62f));
                    var r = PxLightningLib.RngOf(_seed, 77, f);
                    var b = PxLightningLib.Zigzag(r, 0f, -1f, r.Range(-2f, 2f), -Math.Max(3f, h), 0.3f, 0.3f);
                    var tip = b.Paths[0].Pts[b.Paths[0].Pts.Count - 1];
                    PxLightningLib.Crackle(p, b, 0.85f, _c, 0.45f);
                    p.Px(tip[0], tip[1], PxColor.White);
                    p.Glow(tip[0], tip[1], 9f, _c[5], 0.5f);
                }
            }

            // 每次闪动前跑下通道的飞镖，随后主击、通道冷却崩解
            int nextIdx = -1;
            for (int i = 0; i < Strokes.Length; i++)
                if (Strokes[i][0] > _t) { nextIdx = i; break; }
            if (nextIdx >= 0 && nextIdx != 0 && _t > Strokes[nextIdx][0] - 0.06f)
            {
                var tr = _bolts[nextIdx].Paths[0].Pts;
                float u = (_t - (Strokes[nextIdx][0] - 0.06f)) / 0.06f;
                int i1 = (int)Math.Floor(u * tr.Count);
                PxLightningLib.Trace(p, tr, _c[3], 1f);
                PxLightningLib.Trace(p, tr, _c[6], 1f, Math.Max(0, i1 - 18), i1);
                for (int i = Math.Max(0, i1 - 18); i < Math.Min(tr.Count, i1); i += 4)
                    if (tr[i][1] > Top + 14f) p.Glow(tr[i][0], tr[i][1], 9f, _c[4], 0.35f);
            }
            else if (s != null && s.K > 0f)
            {
                bool hero = s.I == 0 && s.A < 1f / 30f;
                PxLightningLib.Stroke(p, _bolts[s.I], s.K, _c, s.I == 0 ? 1.5f : 1.2f,
                    new PxStrokeOpts
                    {
                        Hero = hero,
                        Core = s.K > 0.6f ? (hero ? 1.2f : 0.8f) : 0f,
                        MinY = Top + 14f
                    });
                float r = 4.5f * s.K;
                p.Circle(0f, -1f, r + 1.5f, _c[2]);
                p.Circle(0f, -1f, r + 0.5f, _c[5]);
                p.Circle(0f, -1f, r * 0.65f, PxColor.White);
                if (s.A < 0.07f)
                    PxSim.Sparkle(p, 0f, -2f, (float)Math.Round(12f * s.K * (1f - s.A / 0.07f)), _c[6], _c[4], 0.25f);
                p.Glow(0f, -16f, 96f, _c[3], 0.42f * s.K);
                p.Glow(0f, -3f, 22f, _c[5], 0.3f * s.K);
                if (hero) p.Glow(_x0 * 0.5f, -110f, 170f, _c[3], 0.3f);
            }
            else if (s != null)
            {
                bool crumble = s.I == Strokes.Length - 1;
                float cool = PxMath.Clamp((s.A - 0.23f) / 0.45f);
                var tr = _bolts[s.I].Paths[0].Pts;
                var last = Strokes[Strokes.Length - 1];
                for (int i = 0; i < tr.Count - 1; i++)
                {
                    if (crumble && _t >= _gone[i]) continue;
                    float h = crumble ? 1f - PxMath.Clamp((_t - last[0] - 0.23f) / (_gone[i] - last[0] - 0.23f)) : 1f - cool;
                    p.Line(tr[i][0], tr[i][1], tr[i + 1][0], tr[i + 1][1],
                        h > 0.7f ? _c[5] : h > 0.4f ? _c[4] : h > 0.15f ? _c[3] : _c[2]);
                    if (i % 6 == 0 && h > 0.3f && tr[i][1] > Top + 14f)
                        p.Glow(tr[i][0], tr[i][1], 6f, _c[4], 0.15f * h);
                }
            }

            // 电弧沿地纹窜出
            if (s != null && s.A < 0.4f)
            {
                var r = PxLightningLib.RngOf(_seed, 91, f);
                float run = s.I == 0 ? Reach * PxMath.OutCubic(PxMath.Clamp(s.A / 0.35f)) : Reach * PxMath.Clamp(s.A / 0.22f);
                foreach (var br in _tree)
                {
                    if (br.W < 1f || r.Next() < 0.3f) continue;
                    int j1 = br.Pts.FindIndex(pt => pt[2] > run);
                    if (j1 < 0) j1 = br.Pts.Count;
                    int j0 = Math.Max(0, j1 - r.Int(7, 13));
                    var pts = new List<float[]>();
                    for (int i = j0; i < j1; i++)
                        pts.Add(new[] { br.Pts[i][0] + r.Range(-0.6f, 0.6f),
                            br.Pts[i][1] - 1.5f - r.Range(0f, 2.5f) });
                    if (pts.Count > 1)
                    {
                        var bolt = new PxBolt { Paths = new List<PxBoltPath> { new PxBoltPath { Pts = pts, W = 1f } } };
                        PxLightningLib.Crackle(p, bolt, 0.9f * (1f - s.A / 0.4f) + 0.1f, _c, 0.35f);
                    }
                }
            }

            _ps.Draw(p, "front");
            _hot.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
