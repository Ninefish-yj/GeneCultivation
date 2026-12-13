using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 匕首连斩（上游 melee/dagger-flurry.js 的移植）：身前各个角度甩出一串小月牙，每道带一点火星，
    /// 最后一记大横斩闪光爆裂、甩出碎弧。148×104、原点 (36, 86)、时长 0.95s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 月牙、拖尾、闪光与碎屑配方改编自 Sprite Fusion 的开源斩击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDaggerFlurry : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("dagger-flurry", "匕首连斩",
            148, 104, 36, 86, 0.95f, 30, "ground");

        private const float Every = 0.055f;

        /// <summary>小斩：[x, y, 转角, 方向]。</summary>
        private static readonly float[][] Cuts =
        {
            new[] { 21f, -27f, -0.5f, 1f }, new[] { 33f, -16f, 0.9f, -1f },
            new[] { 26f, -38f, 2.4f, 1f }, new[] { 37f, -30f, -1.8f, -1f },
            new[] { 19f, -17f, 0.2f, 1f }, new[] { 30f, -24f, 1.4f, -1f }
        };

        private sealed class Sliver
        {
            public float A, R, V, Arc;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<PxMeleeLib.Swing> _all = new List<PxMeleeLib.Swing>();
        private readonly List<(float X, float Y, float Dx, float Dy, float A)> _ends =
            new List<(float, float, float, float, float)>();
        private readonly List<bool> _done = new List<bool>();
        private readonly List<Sliver> _slivers = new List<Sliver>();
        private PxMeleeLib.Swing _big;
        private float _t;

        public PxDaggerFlurry() : this(null, 12) { }

        public PxDaggerFlurry(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1b1630"), PxColor.Hex("#3a2f63"), PxColor.Hex("#6150a3"),
                PxColor.Hex("#9480d8"), PxColor.Hex("#c7b8f5"), PxColor.Hex("#efe9ff"),
                PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 7);
            var sparks = new[]
            {
                PxColor.Hex("#ffffff"), PxColor.Hex("#efe9ff"),
                PxColor.Hex("#c7b8f5"), PxColor.Hex("#9480d8")
            };
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, sparks);
            _lights = new PxLights();

            for (int i = 0; i < Cuts.Length; i++)
            {
                var cut = Cuts[i];
                var s = new PxMeleeLib.Swing
                {
                    Cx = cut[0], Cy = cut[1],
                    R = _rng.Range(12f, 15f),
                    Sy = _rng.Range(0.55f, 0.75f),
                    Rot = cut[2],
                    A0 = _rng.Range(-2.8f, -2.2f),
                    Dir = (int)cut[3],
                    Span = _rng.Range(2.3f, 2.8f),
                    W = _rng.Range(5.2f, 6.4f),
                    T0 = i * Every,
                    Sweep = 0.035f, Hold = 0.03f, Trail = 0.13f,
                    Ramp = _c
                };
                _all.Add(s);
            }
            // 终结一击：身前一道宽而平的横斩，左到右
            _big = new PxMeleeLib.Swing
            {
                Cx = 24f, Cy = -26f, R = 30f, Sy = 0.36f, K = 0.24f,
                Rot = 0.12f, A0 = 3.0f, Dir = -1, Span = 2.85f, W = 11f,
                T0 = _all.Count * Every + 0.04f,
                Sweep = 0.055f, Hold = 0.06f, Trail = 0.24f,
                Ramp = _c
            };
            _all.Add(_big);

            foreach (var s in _all) _ends.Add(PxMeleeLib.SlashEnd(s));
            foreach (var s in _all) _done.Add(false);

            foreach (var a in new[] { -2.6f, -1.5f, -0.4f, 0.7f })
                _slivers.Add(new Sliver
                {
                    A = a + _rng.Range(-0.2f, 0.2f),
                    R = _rng.Range(4f, 7f),
                    V = _rng.Range(70f, 110f),
                    Arc = _rng.Range(0.4f, 0.7f)
                });
        }

        public void Update(float dt)
        {
            _t += dt;
            for (int i = 0; i < _all.Count; i++)
            {
                var s = _all[i];
                if (_done[i] || _t < s.T0 + s.Sweep) continue;
                _done[i] = true;
                var e = _ends[i];
                bool last = ReferenceEquals(s, _big);
                _lights.Add(e.X, e.Y, last ? 56f : 26f, _c[3], last ? 0.6f : 0.4f, last ? 0.4f : 0.14f);
                if (last) _lights.Add(e.X, e.Y, 16f, PxColor.White, 0.7f, 0.08f);
                int sparkN = last ? 12 : 3;
                for (int k = 0; k < sparkN; k++)
                {
                    float a = (float)Math.Atan2(e.Dy, e.Dx) + _rng.Range(-0.5f, 0.5f);
                    float sp = _rng.Range(100f, last ? 340f : 220f);
                    _ps.Spawn(PxKind.Spark, e.X, e.Y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _rng.Range(0.1f, last ? 0.35f : 0.22f));
                }
                PxMeleeLib.Shavings(_ps, _rng, s, last ? 14 : 4, new[] { _c[4], _c[5] });
                if (last)
                    for (int k = 0; k < 5; k++)
                        _ps.Spawn(PxKind.Star, s.Cx + _rng.Range(-22f, 22f), s.Cy + _rng.Range(-14f, 14f),
                            0f, -4f, _rng.Range(0.2f, 0.45f),
                            _rng.Chance(0.5f) ? _c[5] : PxColor.White,
                            _rng.Range(1f, 2.2f), _rng.Range(0.05f, 0.25f));
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            foreach (var s in _all) PxMeleeLib.Slash(p, s, _t);

            for (int i = 0; i < _all.Count; i++)
            {
                var s = _all[i];
                var e = _ends[i];
                float g = _t - s.T0 - s.Sweep * 0.6f;
                bool last = ReferenceEquals(s, _big);
                float life = last ? 0.24f : 0.12f;
                if (g > 0f && g < life)
                    PxSim.Sparkle(p, e.X, e.Y, (last ? 10f : 4f) * PxMath.OutBack(Math.Min(1f, g / 0.04f)) * (1f - g / life),
                        _c[5], _c[3], last ? 0.6f : 0.35f);
                // 刃口移动时沿途挂一条光
                float u = _t - s.T0;
                if (u > 0f && u < s.Sweep + 0.1f)
                {
                    // 上游用当前扫出的跨度临时重算刃端
                    var tmp = s.Clone();
                    tmp.Span = s.Span * PxMath.OutExpo(PxMath.Clamp(u / s.Sweep));
                    var h = PxMeleeLib.SlashEnd(tmp);
                    p.Glow(h.X, h.Y, last ? 40f : 22f, _c[3], (last ? 0.5f : 0.35f) * (1f - u / (s.Sweep + 0.1f)));
                }
            }

            // 终结一击从刃端甩出碎弧
            float q = _t - _big.T0 - _big.Sweep;
            if (q > 0.02f && q < 0.14f)
            {
                float k = (q - 0.02f) / 0.12f;
                var e = _ends[_ends.Count - 1];
                foreach (var sl in _slivers)
                {
                    uint col = k < 0.4f ? _c[6] : k < 0.7f ? _c[5] : _c[4];
                    PxMeleeLib.Sliver(p, e.X, e.Y, sl.A + (float)Math.Atan2(e.Dy, e.Dx),
                        sl.R + sl.V * (q - 0.02f), sl.Arc * (1f - 0.4f * k), col, 1f - k);
                }
            }
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
