using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暗影触须（上游 shadow/shadow-tendrils）：地面裂开一潭暗池，带受光边与弯钩的触须破水而出、甩动、
    /// 随池合拢沉回。208×130、原点 (104,106)、时长 3.2s 一次性、地面背景。
    /// 烟团与旋涡拉力改编自 Sprite Fusion 的开源黑洞（https://www.spritefusion.com/pixel-art-vfx/black-hole），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxShadowTendrils : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("shadow-tendrils", "暗影触须", 208, 130, 104, 106, 3.2f, 30, "ground");

        private const float RX = 40f, OPEN = 0.34f, SHUT = 2.5f, SINK = 0.5f;
        private const float LX = -0.6f, LY = -0.8f;
        private const int SEED = 3;

        private sealed class Pt { public float X, Y, Th, W, U, S; }

        private sealed class Whip { public float T, A; }

        private sealed class Tent
        {
            public float X, Y, L, W, Lean, Curl, Lam, Om, Ph, A, H;
            public float T0, T1;
            public bool Back, Up, Down;
            public Whip Whip;
        }

        private sealed class LightQ { public float X, Y, R, K, Life, Max; }
        private sealed class RippleQ { public float X, T0, Life, W; }
        private sealed class Splat { public float X, T0, S; }

        private readonly uint[] _C;
        private readonly uint[] _DIM;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxShadowLib.Puffs _puffs;
        private readonly PxShadowLib.Drops _drops;
        private readonly List<Tent> _tents = new List<Tent>();
        private readonly List<RippleQ> _ripples = new List<RippleQ>();
        private readonly List<Splat> _splats = new List<Splat>();
        private readonly List<LightQ> _lights = new List<LightQ>();

        private float _t, _acc;

        public PxShadowTendrils()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(PxShadowLib.VOID), 8);
            _DIM = new[] { _C[0], _C[0], _C[1], _C[1], _C[3], _C[4], _C[5], _C[6] };
            _r = new PxMath.Rng(SEED);
            var floor = new Func<float, float>(x => 0f);
            _ps = new PxParticles(SEED, floor, new[] { _C[7], _C[6], _C[5], _C[4] }, _C[4]);
            _puffs = new PxShadowLib.Puffs(_r,
                new[] { Hex(_C[7]), Hex(_C[6]), Hex(_C[5]), Hex(_C[4]), Hex(_C[3]), Hex(_C[2]), Hex(_C[1]), Hex(_C[1]), Hex(_C[0]) },
                new[] { Hex(PxColor.Mix(_C[3], _C[2], 0.55f)), Hex(PxColor.Mix(_C[2], _C[1], 0.5f)) },
                Hex(PxColor.Mix(_C[4], _C[2], 0.5f)),
                new[] { Hex(_C[6]), Hex(_C[5]), Hex(_C[4]) }, floor);
            _drops = new PxShadowLib.Drops(floor, (x, y, v, s) =>
            {
                if (Math.Abs(x) < Rx(_t) * 0.95f)
                    _ripples.Add(new RippleQ { X = x, T0 = _t, Life = 0.5f, W = 0.6f });
                else
                    _splats.Add(new Splat { X = x, T0 = _t, S = s });
            });

            float[,] rows = { { -22f, -2.5f }, { -8f, -3f }, { 7f, -3f }, { 21f, -2.5f }, { -28f, 2.5f }, { -1f, 3f }, { 27f, 2.5f } };
            int[] order = { 3, 0, 5, 2, 4, 1, 6 };
            int[] last = { 1, 5, 0, 6, 3, 2, 4 };
            for (int i = 0; i < 7; i++)
            {
                float x0 = rows[i, 0], y0 = rows[i, 1];
                bool back = y0 < 0;
                float sx = Math.Sign(x0) == 0 ? 1f : Math.Sign(x0);
                _tents.Add(new Tent
                {
                    X = x0 + _r.Range(-3f, 3f), Y = y0, Back = back,
                    L = back ? _r.Range(46f, 62f) : _r.Range(32f, 46f),
                    W = back ? _r.Range(3.2f, 4f) : _r.Range(3.8f, 4.6f),
                    Lean = sx * (0.06f + Math.Abs(x0) / 120f) + _r.Range(-0.06f, 0.06f),
                    Curl = _r.Chance(0.75f) ? -sx : sx,
                    Lam = _r.Range(36f, 50f), Om = _r.Range(4.5f, 7f) * _r.Sign(),
                    Ph = _r.Range(0f, PxMath.TAU), A = _r.Range(0.06f, 0.085f),
                    H = _r.Range(0.15f, 0.32f),
                    T0 = 0.3f + order[i] * 0.045f + _r.Range(0f, 0.03f),
                    T1 = 1.5f + last[i] * 0.1f + _r.Range(0f, 0.05f),
                    Whip = _r.Chance(0.45f) ? new Whip { T = _r.Range(0.9f, 1.5f), A = _r.Range(0.28f, 0.45f) * _r.Sign() } : null
                });
            }
        }

        private static string Hex(uint c)
        {
            return ((c >> 16) & 255).ToString("x2") + ((c >> 8) & 255).ToString("x2") + (c & 255).ToString("x2");
        }

        private float Rx(float tt)
        {
            return RX * PxMath.OutCubic(PxMath.Clamp(tt / OPEN))
                * (1f - PxMath.InCubic(PxMath.Clamp((tt - SHUT) / 0.45f)));
        }

        private static float InOutCubic(float t)
        {
            if (t < 0.5f) return 4f * t * t * t;
            float u = -2f * t + 2f;
            return 1f - u * u * u / 2f;
        }

        /// <summary>触须在 t 时刻的脊线：沿自身曲线破水，波沿脊线上行，倾角摇摆偶发甩动，尖端卷成钩。</summary>
        private List<Pt> Spine(Tent T, float t)
        {
            float e = PxMath.Clamp((t - T.T0) / 0.2f), s1 = PxMath.Clamp((t - T.T1) / SINK);
            if (e <= 0f || s1 >= 1f) return null;
            // 冲过自身长度后落定；退场时先抬一点再滑回水下
            float lift = 0.07f * (float)Math.Sin(Math.PI * PxMath.Clamp(s1 / 0.3f));
            float down = InOutCubic(PxMath.Clamp((s1 - 0.12f) / 0.88f));
            float rise = PxMath.OutBack(e, 1.8f) * (1f + lift) * (1f - down);
            float hidden = (1f - rise) * T.L;
            float writhe = T.A * (0.25f + 0.75f * PxMath.Smooth(T.T0 + 0.08f, T.T0 + 0.5f, t));
            float hook = (0.04f + T.H * PxMath.OutBack(PxMath.Clamp((t - T.T0 - 0.1f) / 0.32f), 2.5f))
                * (1f + 0.5f * s1) * (1f + 0.18f * (float)Math.Sin(t * 2.3f + T.Ph));
            float lean = T.Lean + 0.12f * (float)Math.Sin(t * 1.6f + T.Ph);
            if (T.Whip != null)
                lean += T.Whip.A * (float)Math.Exp(-((t - T.Whip.T) / 0.14f) * ((t - T.Whip.T) / 0.14f));
            float th = -(float)Math.PI / 2f + lean;
            float x = T.X - (float)Math.Cos(th) * hidden;
            float y = T.Y - (float)Math.Sin(th) * hidden;
            int n = (int)Math.Ceiling(T.L / 0.5f);
            var pts = new List<Pt>();
            for (int i = 0; i <= n; i++)
            {
                float s = i * 0.5f, u = s / T.L;
                pts.Add(new Pt { X = x, Y = y, Th = th, W = T.W * (float)Math.Pow(1f - u, 0.75f) + 0.45f, U = u, S = s });
                th += 0.5f * (writhe * (float)Math.Sin((s / T.Lam) * PxMath.TAU - T.Om * t + T.Ph)
                    + T.Curl * hook * PxMath.Smooth(0.58f, 1f, u));
                x += (float)Math.Cos(th) * 0.5f;
                y += (float)Math.Sin(th) * 0.5f;
            }
            return pts;
        }

        /// <summary>横截面：暗身朝光一侧偏亮，再走受光边（正对光处发白）、池侧紫光，钩内留吸盘。</summary>
        private void Tentacle(PxPainter p, Tent T, List<Pt> pts, uint[] C, float t)
        {
            float surf = T.Y;
            foreach (var q in pts)
            {
                if (q.Y > surf) continue;
                float nx = -(float)Math.Sin(q.Th), ny = (float)Math.Cos(q.Th);
                float ks = nx * LX + ny * LY >= 0f ? 1f : -1f;
                for (float v = -q.W; v <= q.W; v += 0.5f)
                {
                    float x = q.X + nx * v, y = q.Y + ny * v;
                    float u = (v / q.W) * ks;
                    if (y <= surf) p.Px(x, y, u > 0.55f ? C[2] : u > -0.45f ? C[1] : C[0]);
                }
            }
            // 甩起时一道光脉冲沿身上行，之后慢脉冲继续游走
            float pulse = (t - T.T0) * 150f;
            float slow = (((t - T.T0) * 55f) % (T.L * 1.8f)) - 4f;
            foreach (var q in pts)
            {
                if (q.Y > surf) continue;
                float nx = -(float)Math.Sin(q.Th), ny = (float)Math.Cos(q.Th);
                float f = nx * LX + ny * LY, ks = f >= 0f ? 1f : -1f;
                float lit = ks * q.W;
                float x0 = q.X + nx * lit, y0 = q.Y + ny * lit;
                float x1 = q.X - nx * lit, y1 = q.Y - ny * lit;
                if (y1 <= surf) p.Px(x1, y1, C[3]);
                if (y0 <= surf)
                    p.Px(x0, y0, Math.Abs(f) > 0.8f && q.U > 0.15f ? C[7] : q.U > 0.85f ? C[6] : Math.Abs(f) > 0.3f ? C[6] : C[5]);
                if (q.U > 0.62f && q.U < 0.93f && q.S % 3f < 0.5f)
                    p.Px(q.X + nx * T.Curl * q.W * 0.45f, q.Y + ny * T.Curl * q.W * 0.45f, C[4]);
                float dp = Math.Min(Math.Abs(q.S - pulse), Math.Abs(q.S - slow) * 1.6f);
                if (dp < 2.5f) p.Px(q.X, q.Y, dp < 1f ? C[7] : C[5]);
            }
            var tip = pts[pts.Count - 1];
            if (tip.Y <= surf)
            {
                p.Px(tip.X, tip.Y, PxColor.White);
                p.Glow(tip.X, tip.Y, 6f, C[6], 0.25f);
            }
            for (int i = 0; i < pts.Count; i += 8)
                if (pts[i].Y < surf) p.Glow(pts[i].X, pts[i].Y, 9f, C[4], 0.1f);
            int pq = Math.Min(pts.Count - 1, Math.Max(0, (int)Math.Round(pulse * 2f)));
            if (pulse < T.L && pts[pq].Y < surf) p.Glow(pts[pq].X, pts[pq].Y, 10f, C[6], 0.45f);
            Pt basePt = null;
            foreach (var q in pts) if (q.Y <= surf) { basePt = q; break; }
            if (basePt != null)
            {
                float w = basePt.W + 1.5f;
                p.Line(basePt.X - w, surf, basePt.X + w, surf, C[5]);
                p.Px(basePt.X - w - 1f, surf + 0.5f, C[3]);
                p.Px(basePt.X + w + 1f, surf + 0.5f, C[3]);
            }
        }

        private void Splash(float x, float y, int n, float power)
        {
            for (int i = 0; i < n; i++)
                _drops.Add(x + _r.Range(-2f, 2f), y - 1f, _r.Range(-70f, 70f) * power, -_r.Range(90f, 230f) * power,
                    _r.Chance(0.4f) ? 2f : 1f);
            _ripples.Add(new RippleQ { X = x, T0 = _t, Life = 0.7f, W = 1f });
            _lights.Add(new LightQ { X = x, Y = y - 7f, R = 30f, K = 0.6f * power, Life = 0.25f, Max = 0.25f });
        }

        public void Update(float dt)
        {
            _t += dt;
            foreach (var T in _tents)
            {
                if (!T.Up && _t >= T.T0)
                {
                    T.Up = true;
                    Splash(T.X, T.Y, 12, 1f);
                    for (int i = 0; i < 4; i++)
                        _ps.Spawn(PxKind.Spark, T.X, T.Y - 2f, _r.Range(-80f, 80f), -_r.Range(120f, 260f), _r.Range(0.2f, 0.45f));
                }
                if (!T.Down && _t >= T.T1 + SINK * 0.8f)
                {
                    T.Down = true;
                    Splash(T.X, T.Y, 6, 0.6f);
                }
                // 立着时光斑沿受光边游走
                if (_t > T.T0 + 0.2f && _t < T.T1 && _r.Chance(dt * 1.6f))
                {
                    var pts = Spine(T, _t);
                    if (pts != null)
                    {
                        var q = pts[(int)Math.Floor(_r.Range(0.3f, 0.95f) * pts.Count)];
                        if (q.Y < T.Y)
                            _ps.Spawn(PxKind.Star, q.X - (float)Math.Sin(q.Th) * q.W, q.Y + (float)Math.Cos(q.Th) * q.W,
                                0f, -4f, _r.Range(0.25f, 0.5f), _C[6], _r.Range(1f, 2.2f));
                    }
                }
            }
            // 池开着时呼出雾缕与光尘
            float r = Rx(_t);
            if (r > 8f && _t < SHUT - 0.4f)
            {
                for (_acc += dt * 9f; _acc > 1f; _acc--)
                    _puffs.Spawn(PxShadowLib.PuffKind.Soot, _r.Range(-0.8f, 0.8f) * r, -_r.Range(1f, 4f),
                        _r.Range(-8f, 8f), -_r.Range(14f, 30f), _r.Range(0.6f, 0.85f), _r.Range(3f, 6f));
                if (_r.Chance(dt * 16f))
                    _ps.Spawn(PxKind.Mote, _r.Range(-0.8f, 0.8f) * r, -2f, _r.Range(-8f, 8f), -_r.Range(30f, 80f),
                        _r.Range(0.5f, 1f), _r.Pick(new[] { _C[7], _C[6], _C[6], _C[5] }), _r.Range(0.6f, 1.1f));
                if (_r.Chance(dt * 5f))
                    _ps.Spawn(PxKind.Ember, _r.Range(-0.8f, 0.8f) * r, -3f, _r.Range(-10f, 10f), -_r.Range(20f, 45f),
                        _r.Range(0.6f, 1f), _C[6]);
                if (_r.Chance(dt * 3f))
                    _ripples.Add(new RippleQ { X = _r.Range(-0.7f, 0.7f) * r, T0 = _t, Life = 0.6f, W = 0.5f });
                // 池上悬一层紫雾，由内部照亮
                if (_r.Chance(dt * 7f))
                    _ps.Spawn(PxKind.Vapour, _r.Range(-0.7f, 0.7f) * r, -_r.Range(2f, 8f), _r.Range(-6f, 6f), -_r.Range(10f, 22f),
                        _r.Range(0.6f, 0.9f), _r.Chance(0.5f) ? _C[3] : _C[4], _r.Range(3f, 6f));
            }
            foreach (var a in new List<RippleQ>(_ripples))
                for (int i = _ripples.Count - 1; i >= 0; i--)
                    if (_t - _ripples[i].T0 > _ripples[i].Life) _ripples.RemoveAt(i);
            foreach (var a in new List<Splat>(_splats))
                for (int i = _splats.Count - 1; i >= 0; i--)
                    if (_t - _splats[i].T0 > 0.6f) _splats.RemoveAt(i);
            for (int i = _lights.Count - 1; i >= 0; i--)
                if ((_lights[i].Life -= dt) <= 0f) _lights.RemoveAt(i);
            _drops.Update(dt);
            _puffs.Update(dt);
            _ps.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float r = Rx(_t), k = r / RX;
            var rp = new List<PxShadowLib.Ripple>();
            foreach (var q in _ripples) rp.Add(new PxShadowLib.Ripple { X = q.X, T0 = q.T0, Life = q.Life, W = q.W });
            PxShadowLib.FloorPool(p, _C, r, _t, rp);
            if (k > 0f)
            {
                p.Glow(0, -16f, 86f, _C[4], 0.22f * k);
                p.Glow(0, -8f, r * 1.7f + 12f, _C[4], 0.32f * k * (0.9f + 0.1f * (float)Math.Sin(_t * 5f)));
                p.Glow(0, 0f, r * 1.15f, _C[5], 0.18f * k);
            }
            _puffs.Draw(p, PxShadowLib.PuffKind.Soot, new PxShadowLib.PuffLight { X = 0, Y = 6f, K = k, Reach = 70f });
            _ps.Draw(p, "back");
            foreach (var T in _tents)
                if (T.Back)
                {
                    var pts = Spine(T, _t);
                    if (pts != null) Tentacle(p, T, pts, _DIM, _t);
                }
        }

        public void Draw(PxPainter p)
        {
            foreach (var T in _tents)
                if (!T.Back)
                {
                    var pts = Spine(T, _t);
                    if (pts != null) Tentacle(p, T, pts, _C, _t);
                }
            _drops.Draw(p, _C[1], _C[5]);
            foreach (var s in _splats)
            {
                float a = 1f - (_t - s.T0) / 0.6f;
                p.Dot(s.X, -0.5f, _C[1], a * 1.5f);
                p.Dot(s.X + 1f, -0.5f, _C[2], a);
                if (s.S > 1f) p.Dot(s.X - 1f, -0.5f, _C[2], a);
                p.Dot(s.X, -1.5f, _C[5], a);
            }
            _ps.Draw(p, "front");
            foreach (var l in _lights)
            {
                float q = l.Max <= 0f ? 0f : l.Life / l.Max;
                p.Glow(l.X, l.Y, l.R * (0.6f + 0.4f * q), _C[5], l.K * q * q);
            }
        }
    }
}
