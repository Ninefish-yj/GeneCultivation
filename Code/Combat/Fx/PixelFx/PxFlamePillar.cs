using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火柱（上游 src/fx/fire/flame-pillar.js 的移植）：地面先裂开发光、地火从裂缝漏出，
    /// 0.55s 后白热地喷发成柱、怒吼甩火吐余烬，再塌落成一团滚烟。
    /// 184×256、原点 (92, 232)、时长 5s 一次性。
    /// 火团/烟/火星/碎石配方改编自 Sprite Fusion 的开源爆炸，柱体的层次/脉冲/火线改编自其圣光（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFlamePillar : IPxEffect
    {
        public const int FrameW = 184;
        public const int FrameH = 256;
        public const int FrameOx = 92;
        public const int FrameOy = 232;
        public const float Duration = 5f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("flame-pillar", "火柱",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Erupt = 0.55f, Rise = 0.12f, Fall = 1.95f, Gone = 2.45f;
        private const float Height = 140f;

        private static readonly uint[] Palette =
        {
            PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
            PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"),
            PxColor.Hex("#ffffff")
        };

        private static readonly uint Soot = PxColor.Hex("#0d0a12");
        private static readonly uint Outline = PxColor.Hex("#1a1422");
        private static readonly uint Warm = PxColor.Rgb(255, 176, 96);

        private sealed class Crack
        {
            public List<float[]> Pts = new List<float[]>();
            public float T0, Grow, W;
        }

        private struct Strand
        {
            public float O, W, F;
        }

        private readonly uint[] _hot;
        private readonly int[] _hc = new int[8];
        private readonly PxStone _st;
        private readonly uint _glow;
        private readonly int _s;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly List<Crack> _cracks = new List<Crack>();
        private readonly HashSet<PxBit> _dusted = new HashSet<PxBit>();
        private readonly Strand[] _strands = new Strand[7];
        private readonly PxMath.Rng _r;
        private float _t;
        private bool _erupted, _fell;

        public PxFlamePillar(uint[] palette = null, uint stone = 0u, float height = Height, int seed = 5)
        {
            _hot = PxFireLib.HotFirst(PxColor.Fit(palette ?? Palette, 9));
            for (int i = 0; i < 8; i++) _hc[i] = i;
            _st = PxStone.From(stone == 0u ? PxColor.Hex("#4a3f69") : stone);
            _glow = PxColor.Mix(PxColor.Mix(_hot[3], _hot[4], 0.5f), PxColor.White, 0.25f);
            _s = seed * 13;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _hot[1], _hot[2], _hot[4], _hot[5] });
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();
            HeightPx = height;
            BuildCracks();
            for (int i = 0; i < _strands.Length; i++)
                _strands[i] = new Strand
                {
                    O = (PxMath.Rand(i, _s, 1) - 0.5f) * 1.4f,
                    W = 0.05f + PxMath.Rand(i, _s, 2) * 0.06f,
                    F = 1f + PxMath.Rand(i, _s, 3) * 2f
                };
        }

        public float HeightPx { get; private set; }

        /// <summary>裂缝：从中间朝四面八方窜出去的锯齿线（按透视压扁），带分叉。</summary>
        private List<float[]> CrackLine(float x, float y, float a, float len, float t0, float w)
        {
            var pts = new List<float[]> { new[] { x, y } };
            for (float d = 0f; d < len; d += 2f)
            {
                a += _r.Range(-0.55f, 0.55f);
                x += (float)Math.Cos(a) * 2f;
                y += (float)Math.Sin(a) * 0.76f;
                pts.Add(new[] { x, y });
            }
            _cracks.Add(new Crack { Pts = pts, T0 = t0, Grow = _r.Range(0.22f, 0.36f), W = w });
            return pts;
        }

        private void BuildCracks()
        {
            for (int i = 0; i < 9; i++)
            {
                float a = (i / 9f) * PxMath.TAU + _r.Range(-0.25f, 0.25f);
                var pts = CrackLine(_r.Range(-1f, 1f), _r.Range(-0.3f, 0.3f), a, _r.Range(20f, 40f), _r.Range(0f, 0.16f), 1f);
                int j = 3 + _r.Int(0, pts.Count - 6);
                if (pts.Count > 8)
                    CrackLine(pts[j][0], pts[j][1], a + _r.Sign() * _r.Range(0.5f, 1f), _r.Range(6f, 14f),
                        0.18f + _r.Range(0f, 0.15f), 0f);
            }
        }

        private float HeightAt(float tt)
        {
            if (tt < Erupt) return 0f;
            if (tt < Erupt + Rise) return HeightPx * PxMath.OutCubic((tt - Erupt) / Rise);
            if (tt < Fall) return HeightPx * (1f + 0.05f * PxMath.Noise(tt * 3f, _s));
            return HeightPx * (1f - PxMath.InQuad(PxMath.Clamp((tt - Fall) / (Gone - Fall))));
        }

        private float WidthAt(float tt)
        {
            if (tt < Erupt) return 0f;
            if (tt < Fall)
                return 12f * (1f + 0.45f * (float)Math.Exp(-(tt - Erupt) * 7f)) * (0.94f + 0.06f * PxMath.Noise(tt * 9f, _s + 1));
            return 12f * (1f - PxMath.Smooth(Fall, Gone, tt)) + 1.5f * (1f - PxMath.Smooth(Gone - 0.1f, Gone, tt));
        }

        private float Heat(float tt)
        {
            return PxMath.Smooth(0f, Erupt, tt) * 0.75f + 0.25f * PxMath.Smooth(Erupt - 0.05f, Erupt + 0.1f, tt)
                 - PxMath.Smooth(Gone - 0.3f, Duration - 0.6f, tt) * 1.05f;
        }

        private PxFireLib.NoiseFn Nz(float tt)
        {
            return (rate, seed, off) => PxMath.Noise(tt * rate + off, (int)seed);
        }

        private void Column(PxPainter p)
        {
            float h = HeightAt(_t), w0 = WidthAt(_t);
            if (h < 1f || w0 < 0.3f) return;

            // 柱顶冠：柱体冲破空气的地方先长出一圈火舌（先画，柱体往上流进去）
            if (_t < Fall + 0.25f)
            {
                float k = PxMath.Clamp(w0 / 12f);
                var nz = Nz(_t);
                for (int i = 0; i < 5; i++)
                {
                    int n = (_s + i) * 17;
                    float dx = (i - 2) * w0 * 0.4f;
                    float th = (12f + 12f * (0.5f + 0.5f * PxMath.Noise(_t * 3.3f + i, n))) * k *
                               (i == 2 ? 1.2f : i % 4 == 0 ? 0.6f : 0.9f);
                    PxFireLib.FlameTongue(p, dx + PxMath.Noise(_t * 2f, n + 2) * 1.5f, -h + 12f, th,
                        3.4f * k * (i % 4 == 0 ? 0.7f : 1f), -dx * 0.3f + PxMath.Noise(_t * 2.2f, n + 1) * 3f,
                        nz, n, _hot, PxFireLib.Layers);
                }
            }

            int top = -(int)Math.Round(h);
            for (int y = 0; y >= top; y--)
            {
                float v = -y / h;
                float cx = PxMath.Noise(-y * 0.04f + _t * 1.6f, _s + 2) * 1.6f * v;
                float foot = 1f + 0.7f * (float)Math.Pow(Math.Max(0f, 1f - -y / 12f), 2.0);
                float topN = 1f - PxMath.Smooth(0.82f, 1f, v) * 0.7f;
                float wl = w0 * foot * topN * (1f + 0.65f * (float)Math.Pow(Math.Max(0f, PxMath.Noise(y * 0.2f + _t * 8f, _s + 3)), 1.5));
                float wr = w0 * foot * topN * (1f + 0.65f * (float)Math.Pow(Math.Max(0f, PxMath.Noise(y * 0.2f + _t * 8f, _s + 4)), 1.5));
                bool pulse = PxMath.Fract(-y * 0.032f + _t * 3.6f) < 0.09f;
                for (int x = (int)Math.Floor(cx - wl * 1.15f); x <= (int)Math.Ceiling(cx + wr * 1.15f); x++)
                {
                    float dx = x + 0.5f - cx, q = Math.Abs(dx) / (dx < 0f ? wl : wr);
                    if (q > 1.15f) continue;
                    int lvl = q < 0.12f ? 0 : q < 0.26f ? 1 : q < 0.42f ? 2 : q < 0.56f ? 3
                            : q < 0.7f ? 4 : q < 0.84f ? 5 : q < 0.96f ? 6 : 7;
                    for (int si = 0; si < _strands.Length; si++)
                    {
                        var s = _strands[si];
                        if (Math.Abs(dx / w0 - s.O - 0.06f * (float)Math.Sin(_t * s.F * 3f + s.O * 9f)) < s.W)
                            lvl = Math.Max(0, lvl - 1);
                    }
                    if (pulse) lvl = Math.Max(0, lvl - 1);
                    if (lvl == 7 && PxMath.Rand(x, y, (int)(_t * 20f)) < 0.5f) continue;
                    p.Px(x, y, _hot[lvl]);
                }
                if (y % 12 == 0) p.Glow(cx, y, w0 * 2.4f + 8f, _glow, 0.28f * PxMath.Clamp(w0 / 12f));
            }
            p.Glow(0f, -h * 0.45f, 92f, _glow, 0.3f * PxMath.Clamp(w0 / 12f));
        }

        private void CracksDraw(PxPainter p)
        {
            float k = Heat(_t);
            if (k <= -0.05f) return;
            foreach (var c in _cracks)
            {
                int n = (int)Math.Floor(c.Pts.Count * PxMath.Clamp((_t - c.T0) / c.Grow));
                for (int i = 1; i < n; i++)
                {
                    float u = i / (float)c.Pts.Count, hot = k * (1f - 0.45f * u);
                    float x0 = c.Pts[i - 1][0], y0 = c.Pts[i - 1][1], x1 = c.Pts[i][0], y1 = c.Pts[i][1];
                    if (hot < 0f)
                    {
                        float a = 1f + hot * 3f;
                        if (a > 0f) p.Line(x0, y0, x1, y1, Soot, a);
                        continue;
                    }
                    uint col = hot > 0.85f ? _hot[1] : hot > 0.65f ? _hot[2] : hot > 0.45f ? _hot[4]
                             : hot > 0.25f ? _hot[5] : hot > 0.1f ? _hot[6] : _hot[7];
                    // 裂缝：一道热缝带一圈暗红光唇，中间更宽
                    if (c.W > 0f && i < c.Pts.Count * 0.5f && hot > 0.2f)
                    {
                        p.Line(x0, y0 + 1f, x1, y1 + 1f, hot > 0.6f ? _hot[5] : _hot[6]);
                        p.Line(x0, y0 - 1f, x1, y1 - 1f, _hot[7]);
                    }
                    p.Line(x0, y0, x1, y1, col);
                    if (i % 2 == 0) p.Glow(x1, y1, 5f + 7f * hot, _glow, 0.3f * hot);
                }
            }
            if (k > 0f) PxFireLib.FloorLight(p, 0f, 0.5f, 44f, 8f, _glow, 0.35f * k);
        }

        public void Update(float dt)
        {
            _t += dt;
            // 蓄势：中间地壳发亮、小火烧出来、热从裂缝往上漏
            if (_t < Erupt && _r.Chance(0.6f * dt * 60f * PxMath.Smooth(0.15f, Erupt, _t)))
                _ps.Spawn(PxKind.Fire, _r.Range(-5f, 5f), -1f, _r.Range(-6f, 6f), -_r.Range(20f, 45f),
                    _r.Range(0.15f, 0.3f), 0u, _r.Range(1f, 2.2f));
            if (_t < Erupt && _r.Chance(0.5f * dt * 60f * PxMath.Smooth(0f, Erupt, _t)))
            {
                var c = _cracks[_r.Int(0, _cracks.Count - 1)];
                int i = _r.Int(0, (int)Math.Floor(c.Pts.Count * PxMath.Clamp((_t - c.T0) / c.Grow)) - 1);
                if (i >= 0)
                {
                    float x = c.Pts[i][0], y = c.Pts[i][1];
                    if (_r.Chance(0.5f))
                        _ps.Spawn(PxKind.Fire, x, y - 1f, _r.Range(-5f, 5f), -_r.Range(15f, 35f),
                            _r.Range(0.15f, 0.3f), 0u, _r.Range(0.8f, 1.6f));
                    else
                        _ps.Spawn(PxKind.Ember, x, y - 1f, _r.Range(-15f, 15f), -_r.Range(30f, 70f),
                            _r.Range(0.5f, 1f), _hot[3], 1f);
                }
            }

            if (!_erupted && _t >= Erupt)
            {
                _erupted = true;
                _lights.Add(0f, -40f, 90f, Warm, 0.7f, 0.6f);
                _lights.Add(0f, -8f, 44f, PxColor.White, 0.7f, 0.1f);
                for (int i = 0; i < 70; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.1f, 1.1f), sp = _r.Range(100f, 260f);
                    _ps.Spawn(PxKind.Spark, _r.Range(-4f, 4f), -2f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.25f, 0.7f));
                }
                for (int i = 0; i < 18; i++)
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk, X = _r.Range(-6f, 6f), Y = -2f,
                        VX = _r.Range(-110f, 110f), VY = -_r.Range(120f, 330f), G = 1f, Drag = 0.4f, Bounce = 0.3f,
                        Life = _r.Range(1.6f, 2.4f), A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-16f, 16f),
                        S = _r.Range(1f, 3f)
                    });
                for (int i = 0; i < 60; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-0.9f, 0.9f), sp = _r.Range(80f, 260f);
                    _ps.Spawn(PxKind.Grit, _r.Range(-5f, 5f), -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(1f, 1.8f), _r.Pick(new[] { _st.Light, _st.Body, _st.Body, _st.Shade }),
                        _r.Chance(0.4f) ? 2f : 1f);
                }
                for (int i = 0; i < 14; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Smoke, s * _r.Range(2f, 10f), -_r.Range(1f, 4f), s * _r.Range(40f, 110f),
                        -_r.Range(2f, 10f), _r.Range(1f, 1.8f), _st.Dust, _r.Range(4f, 7f),
                        _r.Range(0f, 0.06f), PxFlag.Big);
                }
            }

            // 怒吼：两侧甩火、顶上翻卷火盖、余烬高高喷出
            float h = HeightAt(_t), w = WidthAt(_t);
            if (_t > Erupt && _t < Gone && h > 4f)
            {
                if (_r.Chance(0.9f * dt * 60f))
                {
                    float s = _r.Sign(), y = -_r.Range(4f, h * 0.9f);
                    _ps.Spawn(PxKind.Fire, s * w * _r.Range(0.7f, 1.1f), y, s * _r.Range(15f, 40f), -_r.Range(30f, 70f),
                        _r.Range(0.25f, 0.5f), 0u, _r.Range(1.6f, 3.2f), 0f,
                        _r.Chance(0.35f) ? PxFlag.Smokes : PxFlag.None);
                }
                if (_r.Chance(0.7f * dt * 60f))
                    _ps.Spawn(PxKind.Fire, _r.Range(-w, w), -h + _r.Range(0f, 6f), _r.Range(-20f, 20f), -_r.Range(30f, 80f),
                        _r.Range(0.35f, 0.7f), 0u, _r.Range(3f, 5.5f), 0f,
                        _r.Chance(0.6f)
                            ? (PxFlag.Smokes | (_t < Fall - 0.3f ? PxFlag.Big : PxFlag.None))
                            : PxFlag.None);
                if (_t < Fall && _r.Chance(0.5f * dt * 60f))
                    _ps.Spawn(PxKind.Ember, _r.Range(-w, w) * 0.6f, -h + 4f, _r.Range(-60f, 60f), -_r.Range(50f, 110f),
                        _r.Range(0.7f, 1.3f), _hot[3], _r.Chance(0.2f) ? 2f : 1f);
            }

            // 塌落：落下的柱顶碎成一团团滚开去的烟
            if (_t >= Fall && !_fell) _fell = true;
            if (_fell && _t < Gone - 0.1f && _r.Chance(1.6f * dt * 60f))
                _ps.Spawn(PxKind.Fire, _r.Range(-w - 2f, w + 2f), -h - _r.Range(0f, 8f), _r.Range(-30f, 30f),
                    -_r.Range(10f, 50f), _r.Range(0.4f, 0.75f), 0u, _r.Range(3.5f, 6.5f), 0f, PxFlag.Smokes);

            _bits.Update(dt);
            foreach (var b in _bits.List)
                if (b.Rest && _dusted.Add(b))
                {
                    // 停住的那一瞬扬一次尘，只扬一次
                    for (int i = 0; i < 3; i++)
                        _ps.Spawn(PxKind.Dust, b.X + _r.Range(-1.5f, 1.5f), -0.5f, _r.Sign() * _r.Range(8f, 35f),
                            -_r.Range(2f, 18f), _r.Range(0.3f, 0.6f), _st.Dust, _r.Range(1.3f, 2.6f));
                }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            CracksDraw(p);
            PxFireLib.SimDraw(p, _ps, _hot, "back");
            float k = (_t - Erupt) / 0.45f;
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0f, 0.5f, 84f * PxMath.OutCubic(k), 0.18f, Math.Max(1f, 4f * (1f - k)), 1.15f - k,
                    new[] { _st.Body, _st.Light, _hot[4], _hot[1] }, g => Math.Sin(g) < 0f);
        }

        public void Draw(PxPainter p)
        {
            Column(p);
            foreach (var b in _bits.List) Rock(p, b);
            PxFireLib.SimDraw(p, _ps, _hot, "front");
            float k = (_t - Erupt) / 0.45f;
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0f, 0.5f, 84f * PxMath.OutCubic(k), 0.18f, Math.Max(1f, 4f * (1f - k)), 1.15f - k,
                    new[] { _st.Body, _st.Light, _hot[4], _hot[1] }, g => Math.Sin(g) >= 0f, k < 0.15f);
            // 喷发那一瞬脚下的白闪
            float f = (_t - Erupt) / 0.08f;
            if (f > 0f && f < 1f)
            {
                p.Ellipse(0f, -2f, 16f * (1f - f * 0.3f), 6f, _hot[2]);
                p.Ellipse(0f, -3f, 11f * (1f - f * 0.3f), 4f, f < 0.5f ? PxColor.White : _hot[1]);
            }
            _lights.Draw(p);
        }

        private void Rock(PxPainter p, PxBit b)
        {
            float r = 0.6f + b.S * 0.75f, fade = Math.Min(1f, b.Life / 0.5f);
            float lx = (float)Math.Cos(b.A) * r * 0.4f, ly = (float)Math.Sin(b.A) * r * 0.4f;
            p.Shade(b.X - r - 1f, b.Y - r - 1f, b.X + r + 1f, b.Y + r + 1f, (x, y, o) =>
            {
                float dx = x - b.X, dy = y - b.Y, d = (float)Math.Sqrt(dx * 1.15f * dx * 1.15f + dy * dy);
                if (d > r + 0.9f) return;
                float lit = dx * lx + dy * ly;
                o.C = d > r ? Outline : lit < -0.4f ? _st.Light : lit > 0.6f ? _st.Shade : _st.Body;
                o.A = fade;
            });
        }
    }
}
