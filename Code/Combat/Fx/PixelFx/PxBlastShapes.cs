using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>Plume 的参数（对应上游 { ...defaults, ...o }）。</summary>
    public sealed class PxPlumeOpts
    {
        public float X = 0f, Y = -20f;
        public float Rise = 100f, Tau = 1.2f, Drift = 4f;
        public float Tube = 8f, TubeEnd = 20f;
        public float Ring = 1f, RingEnd = 18f;
        public float Grow = 0.9f;
        public int N = 40;
        public float SizeMin = 5f, SizeMax = 10f;
        public float Swell = 0.5f, Spin = 2.4f, SpinTau = 1.6f;
        public float Heat = 1.15f, Cool = 0.45f, Under = 0.5f, Tilt = 0.2f, Squash = 0.7f;
        public float Fade0 = 4f, Fade1 = 6f;
        public float Glow = 1f, Spread = 10f;
        public int Style = 0;
        public bool Inner, Hollow;
        public bool HasFray;
        public float Fray0, FrayRate, Fray1 = float.PositiveInfinity;
    }

    /// <summary>Plume 的形态快照：中心与两级半径。</summary>
    public struct PxPlumeShape
    {
        public float X, Y, Tube, Ring, G;
    }

    /// <summary>一朵云瓣在某一时刻的位置与热度。</summary>
    public struct PxPlumeLobeState
    {
        public float X, Y, Z, Up, Out, Heat, Fade, R, D, C;
        public int Index;
    }

    /// <summary>
    /// 翻滚的火球云（上游 explosions/_lib.js 的 Plume 移植）：n 朵云瓣挂在一个上升、膨胀、滚动的涡环上，
    /// 从白热烧成内里发光的烟，再慢慢稀掉；视角略从下往上，所以近侧压得低。
    /// 可选项支持核爆式平顶：style 1 赛璐璐分层、inner 内里余光久留并向中间收、hollow 底面暗一档、
    /// fray 后期边缘蜕皮（onFray 回调）。
    /// </summary>
    public sealed class PxPlume
    {
        private struct Lobe
        {
            public float Th, Ph, J, S, H, Dx, Dy, F, Gv;
        }

        private readonly PxMath.Rng _r;
        public readonly PxPlumeOpts O;
        private readonly Lobe[] _lobes;
        private float _t, _roll;

        /// <summary>蜕皮回调：(x, y, r, 外法线 x, 外法线 y)。</summary>
        public Action<float, float, float, float, float> OnFray;

        public PxPlume(PxMath.Rng r, PxPlumeOpts o)
        {
            _r = r;
            O = o ?? new PxPlumeOpts();
            _lobes = new Lobe[O.N];
            for (int i = 0; i < O.N; i++)
                _lobes[i] = new Lobe
                {
                    Th = PxMath.TAU * PxMath.Fract(i * 0.618034f + r.Range(-0.08f, 0.08f)),
                    Ph = PxMath.TAU * (i + r.Range(-0.35f, 0.35f)) / O.N,
                    J = r.Range(-0.55f, 0.12f),
                    S = r.Range(O.SizeMin, O.SizeMax),
                    H = r.Range(-0.22f, 0.08f),
                    Dx = r.Range(-1f, 1f),
                    Dy = r.Range(-1f, 0.4f),
                    F = r.Range(-0.9f, 0.5f),
                    Gv = r.Range(0.55f, 1.15f)
                };
        }

        public float Time { get { return _t; } }

        public PxPlumeShape Shape()
        {
            return Shape(_t);
        }

        public PxPlumeShape Shape(float t)
        {
            float u = Math.Max(0f, t), g = 1f - (float)Math.Exp(-u / O.Grow);
            return new PxPlumeShape
            {
                X = O.X,
                Y = O.Y - O.Rise * (1f - (float)Math.Exp(-u / O.Tau)) - O.Drift * u,
                Tube = O.Tube + (O.TubeEnd - O.Tube) * g,
                Ring = O.Ring + (O.RingEnd - O.Ring) * g,
                G = g
            };
        }

        public float Hot() { return Hot(_t); }
        public float Hot(float t) { return PxMath.Clamp(O.Heat - O.Cool * t + 0.3f); }

        /// <summary>内里还在发光的强度（0..1），比明火留得久得多。</summary>
        public float Ember() { return PxMath.Clamp((O.Heat - O.Cool * _t + 1f) / 1.1f); }

        public List<PxPlumeLobeState> LobesAt(float t)
        {
            var s = Shape(t);
            float baseHeat = O.Heat - O.Cool * t, span = s.Ring + s.Tube;
            if (span == 0f) span = 1f;
            var list = new List<PxPlumeLobeState>(_lobes.Length);
            for (int i = 0; i < _lobes.Length; i++)
            {
                var q = _lobes[i];
                float fade = 1f - PxMath.Smooth(O.Fade0 + q.F, O.Fade1 + q.F * 0.5f, t);
                float loose = (float)Math.Pow(PxMath.Smooth(O.Fade0 - 1.8f + q.F, O.Fade1, t), 1.5) * O.Spread;
                if (fade <= 0f) continue;
                float th = q.Th - _roll, rt = s.Tube * (1f + q.J), rho = s.Ring + rt * (float)Math.Cos(th), up = (float)Math.Sin(th);
                float x = rho * (float)Math.Cos(q.Ph), z = rho * (float)Math.Sin(q.Ph);
                float heat = baseHeat + q.H - 0.18f * Math.Max(0f, (float)Math.Cos(th)) * PxMath.Clamp(t * 2f)
                             + O.Under * Math.Max(0f, -up) * PxMath.Clamp(baseHeat + 0.6f);
                float r = q.S * (0.5f + 0.5f * s.G) * (1f + O.Swell * PxMath.Clamp(1f - heat)) * (1f + 0.35f * (1f - fade));
                list.Add(new PxPlumeLobeState
                {
                    X = s.X + x + q.Dx * loose,
                    Y = s.Y - rt * up * O.Squash + z * O.Tilt + q.Dy * loose,
                    Z = z / span,
                    Up = up,
                    Out = (float)Math.Cos(th),
                    Heat = heat,
                    Fade = fade,
                    R = r,
                    D = (float)Math.Sqrt(x * x + z * z) / span,
                    C = 1f - Math.Min(1f, Math.Abs(x) / span),
                    Index = i
                });
            }
            list.Sort((a, b) => a.Z.CompareTo(b.Z));
            return list;
        }

        public void Update(float dt)
        {
            _t += dt;
            _roll += O.Spin * (0.12f + 0.88f * (float)Math.Exp(-_t / O.SpinTau)) * dt;
            // 后期边缘蜕皮：外侧的云瓣掉出小团，飘走、变薄
            if (O.HasFray && OnFray != null && _t > O.Fray0 && _t < O.Fray1)
            {
                var s = Shape();
                float k = O.FrayRate * dt * PxMath.Smooth(O.Fray0, O.Fray0 + 1f, _t);
                foreach (var e in LobesAt(_t))
                {
                    if (e.Out < 0.2f || !_r.Chance(k * e.Fade)) continue;
                    float ux = e.X - s.X, uy = e.Y - s.Y, l = (float)Math.Sqrt(ux * ux + uy * uy);
                    if (l == 0f) l = 1f;
                    OnFray(e.X + (ux / l) * e.R * 0.6f, e.Y + (uy / l) * e.R * 0.6f, e.R, ux / l, uy / l);
                }
            }
        }

        /// <summary>画整朵云。mid 画在远侧与近侧云瓣之间（例如从下往上通进云里的一道柱）。</summary>
        public void Draw(PxPainter p, uint[] fr, uint[] sm, Action mid = null)
        {
            if (_t >= O.Fade1 + 0.5f) return;
            var s = Shape(_t);
            float baseHeat = O.Heat - O.Cool * _t, span = s.Ring + s.Tube;
            if (span == 0f) span = 1f;
            var list = LobesAt(_t);
            float age = PxMath.Clamp(_t / O.Fade1);
            float ember = Ember(), reach = 0.3f + 1.15f * ember;
            bool drawn = false;
            foreach (var e in list)
            {
                if (!drawn && e.Z >= 0f && mid != null) { drawn = true; mid(); }
                float h = e.Heat, fire = PxMath.Clamp((h - 0.2f) / 0.75f);
                float glow = O.Inner
                    ? ember * PxMath.Clamp((reach - e.D) / 0.45f) * (0.45f + 0.55f * Math.Max(0f, -e.Up)) * _lobes[e.Index].Gv * O.Glow
                    : PxMath.Clamp((baseHeat + 0.45f) / 0.85f) * O.Glow *
                      (0.4f + 0.35f * Math.Max(0f, -e.Up) + 0.4f * e.C) * _lobes[e.Index].Gv;
                PxExplosionLib.Lobe(p, e.X, e.Y, e.R, fr, sm, fire, glow, e.Fade * (0.82f + 0.18f * fire), e.Z,
                    (age > 0.72f ? 1 : 0) + (O.Hollow && e.Up < -0.35f ? 1 : 0), O.Style);
                if (fire > 0.25f) p.Glow(e.X, e.Y, e.R * 1.25f + 2f, fr[2], 0.07f * fire);
            }
            if (!drawn && mid != null) mid();
            float hot = Hot(_t);
            if (hot > 0f) p.Glow(s.X, s.Y, span * 1.8f + 14f, fr[3], 0.32f * hot * O.Glow);
            if (O.Inner && ember > 0.05f) p.Glow(s.X, s.Y + s.Tube * 0.3f, span * (0.5f + 0.7f * ember) + 8f, fr[4], 0.22f * ember * ember);
        }
    }

    /// <summary>Column 的参数。</summary>
    public sealed class PxColumnOpts
    {
        public float W = 7f, Foot = 16f, Speed = 70f;
        public float SizeMin = 5f, SizeMax = 8f;
        public int N = 18;
        public float Sway = 2.5f, Fade = 0.5f;
        public int Style = 0;
    }

    /// <summary>
    /// 升腾柱（上游 Column 移植）：云瓣顺着柱身从地面翻上去、汇进顶上的东西里，
    /// 越靠脚越宽、随高度摆、火转成烟尘。feed 归零后不再产新瓣，柱子从底部开始散。
    /// </summary>
    public sealed class PxColumn
    {
        private struct Blob
        {
            public float Y, X, S, Ph, A, V;
        }

        private readonly PxMath.Rng _r;
        public readonly PxColumnOpts O;
        private readonly List<Blob> _lobes = new List<Blob>();
        private float _t, _acc;

        public PxColumn(PxMath.Rng r, PxColumnOpts o)
        {
            _r = r;
            O = o ?? new PxColumnOpts();
        }

        public int Count { get { return _lobes.Count; } }

        public void Spawn(float y)
        {
            _lobes.Add(new Blob
            {
                Y = y, X = _r.Range(-1f, 1f), S = _r.Range(O.SizeMin, O.SizeMax),
                Ph = _r.Range(0f, PxMath.TAU), A = 0f, V = _r.Range(0.8f, 1.2f)
            });
        }

        public void Update(float dt, float top, float feed)
        {
            float l = Math.Max(10f, -top);
            _t += dt;
            if (feed > 0f)
                for (_acc += dt * feed * O.N * (O.Speed / l); _acc > 1f; _acc -= 1f) Spawn(-1f);
            for (int i = _lobes.Count - 1; i >= 0; i--)
            {
                var b = _lobes[i];
                float u = PxMath.Clamp(-b.Y / l);
                b.Y -= O.Speed * b.V * (0.45f + 0.55f * Math.Min(1f, -b.Y / 24f)) * dt;
                b.A = Math.Min(1f, b.A + dt * 4f);
                bool dead = b.Y < top;
                if (feed <= 0f)
                {
                    b.A -= dt * (2f - u);
                    dead |= b.A <= 0f;
                }
                if (dead) _lobes.RemoveAt(i);
                else _lobes[i] = b;
            }
        }

        public void Draw(PxPainter p, float top, uint[] fr, uint[] sm, float fire, float glow)
        {
            float l = Math.Max(10f, -top);
            var list = new List<Blob>(_lobes);
            list.Sort((a, b) => a.Y.CompareTo(b.Y));
            foreach (var b in list)
            {
                float u = PxMath.Clamp(-b.Y / l), foot = (float)Math.Pow(1f - u, 4.0);
                float w = O.W + O.Foot * foot;
                float x = b.X * w * 0.45f + (float)Math.Sin(_t * 1.7f + b.Ph + u * 3f) * O.Sway * u;
                float r = b.S * (0.75f + 0.5f * foot + 0.35f * u) * Math.Min(1f, b.A * 1.5f);
                float end = 1f - PxMath.Smooth(0.85f, 1f, u);
                PxExplosionLib.Lobe(p, x, b.Y - r * 0.3f * foot, r, fr, sm, PxMath.Clamp(fire * (1.1f - u * 0.9f)),
                    glow * PxMath.Smooth(0.55f, 1f, u), Math.Min(1f, b.A) * end * 0.9f, 0f, u > 0.5f ? 0 : 1, O.Style);
            }
        }
    }
}
