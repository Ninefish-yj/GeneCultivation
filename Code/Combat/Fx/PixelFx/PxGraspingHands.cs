using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 抓握之手（上游 shadow/grasping-hands）：暗影手臂从黑水潭里破水而出，攥成爪、绷紧，再被拖回水下，
    /// 手指在空中抓挠。200×116、原点 (100,100)、时长 3.1s 一次性、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGraspingHands : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("grasping-hands", "抓握之手", 200, 116, 100, 100, 3.1f, 30, "ground");

        private const float RX = 42f, OPEN = 0.32f, SHUT = 2.35f, LX = -0.6f, LY = -0.8f;

        private sealed class Pt { public float X, Y, Th, W, U; }
        private sealed class Arm
        {
            public float X, Y, L, W, Lean, Bend, Curve, Curl, T0, Td, Ph;
            public bool Back, Up, Shut, Down;
            public float SnapX, SnapY, SnapT0;
            public bool Snap;
        }
        private sealed class LightQ { public float X, Y, R, K, Life, Max; }
        private sealed class RippleQ { public float X, T0, Life, W; }
        private sealed class Splat { public float X, T0, S; }

        private readonly uint[] _C;
        private readonly uint[] _DIM;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxShadowLib.Puffs _puffs;
        private readonly List<Arm> _arms = new List<Arm>();
        private readonly List<RippleQ> _ripples = new List<RippleQ>();
        private readonly List<Splat> _splats = new List<Splat>();
        private readonly List<LightQ> _lights = new List<LightQ>();
        private readonly PxShadowLib.Drops _drops;

        private float _t, _acc;

        public PxGraspingHands()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(PxShadowLib.VOID), 8);
            _DIM = new[] { _C[0], _C[0], _C[1], _C[1], _C[3], _C[4], _C[5], _C[6] };
            _r = new PxMath.Rng(5);
            var floor = new Func<float, float>(x => 0f);
            _ps = new PxParticles(5, floor, new[] { _C[7], _C[6], _C[5], _C[4] }, _C[4]);
            _puffs = new PxShadowLib.Puffs(_r,
                new[] { Hex(_C[7]), Hex(_C[6]), Hex(_C[5]), Hex(_C[4]), Hex(_C[3]), Hex(_C[2]), Hex(_C[1]), Hex(_C[1]), Hex(_C[0]) },
                new[] { Hex(PxColor.Mix(_C[3], _C[2], 0.55f)), Hex(PxColor.Mix(_C[2], _C[1], 0.5f)) },
                Hex(PxColor.Mix(_C[4], _C[2], 0.5f)),
                new[] { Hex(_C[6]), Hex(_C[5]), Hex(_C[4]) }, floor);

            int[] t0Order = { 1, 3, 0, 2 }, tdOrder = { 2, 0, 3, 1 };
            float[,] lay = { { -20, -2.5f, 1 }, { 17, -2.5f, -1 }, { -30, 2.5f, 1 }, { 28, 2.5f, -1 } };
            for (int i = 0; i < 4; i++)
            {
                float x0 = lay[i, 0], y0 = lay[i, 1], toward = lay[i, 2];
                var a = new Arm
                {
                    X = x0 + _r.Range(-3f, 3f), Y = y0, Back = y0 < 0,
                    L = y0 < 0 ? _r.Range(44f, 52f) : _r.Range(36f, 44f),
                    W = y0 < 0 ? _r.Range(3.2f, 3.8f) : _r.Range(3.6f, 4.2f),
                    Lean = -toward * _r.Range(0.16f, 0.3f), Bend = toward * _r.Range(0.35f, 0.6f),
                    Curve = toward * _r.Range(0.05f, 0.15f), Curl = toward,
                    T0 = 0.3f + t0Order[i] * 0.06f + _r.Range(0f, 0.03f),
                    Td = 1.45f + tdOrder[i] * 0.09f + _r.Range(0f, 0.05f),
                    Ph = _r.Range(0f, PxMath.TAU)
                };
                _arms.Add(a);
            }

            _drops = new PxShadowLib.Drops(floor, (x, y, v, s) =>
            {
                if (Math.Abs(x) < Rx(_t) * 0.95f)
                    _ripples.Add(new RippleQ { X = x, T0 = _t, Life = 0.5f, W = 0.6f });
                else
                    _splats.Add(new Splat { X = x, T0 = _t, S = s });
            });
        }

        private static string Hex(uint c)
        {
            return ((c >> 16) & 255).ToString("x2") + ((c >> 8) & 255).ToString("x2") + (c & 255).ToString("x2");
        }

        private float Rx(float tt)
        {
            return RX * PxMath.OutCubic(PxMath.Clamp(tt / OPEN)) * (1f - PxMath.InCubic(PxMath.Clamp((tt - SHUT) / 0.45f)));
        }

        private float GripOf(Arm a, float t)
        {
            float shut = PxMath.OutBack(PxMath.Clamp((t - a.T0 - 0.3f) / 0.12f), 2.2f);
            float splay = PxMath.Smooth(a.Td, a.Td + 0.12f, t);
            return shut * (1f - splay) - 0.35f * splay;
        }

        private List<Pt> ArmPath(Arm a, float t)
        {
            float e = PxMath.Clamp((t - a.T0) / 0.22f), d = PxMath.Clamp((t - a.Td) / 0.34f);
            if (e <= 0f || d >= 1f) return null;
            float rise = PxMath.OutBack(e, 1.6f) * (1f - PxMath.InQuad(d));
            float hidden = (1f - rise) * a.L;
            float grip = GripOf(a, t);
            float strain = t > a.T0 + 0.5f && t < a.Td ? (float)Math.Sin(t * 47f + a.Ph) * 0.03f : 0f;
            float elbow = a.Bend * (0.3f + 0.7f * grip) * (1f - d) + strain;
            float lean = a.Lean + 0.06f * (float)Math.Sin(t * 2.2f + a.Ph) + d * a.Lean * 0.6f;
            float th = -(float)Math.PI / 2f + lean;
            float x = a.X - (float)Math.Cos(th) * hidden, y = a.Y - (float)Math.Sin(th) * hidden;
            int n = (int)Math.Ceiling(a.L / 0.5f);
            var pts = new List<Pt>();
            for (int i = 0; i <= n; i++)
            {
                float s = i * 0.5f, u = s / a.L;
                pts.Add(new Pt { X = x, Y = y, Th = th, W = a.W * (1f - 0.5f * u) + 0.4f, U = u });
                th += 0.5f * (elbow * (float)Math.Exp(-((u - 0.52f) / 0.07f) * ((u - 0.52f) / 0.07f)) / (0.07f * (float)Math.Sqrt(Math.PI) * a.L) + a.Curve / a.L);
                x += (float)Math.Cos(th) * 0.5f;
                y += (float)Math.Sin(th) * 0.5f;
            }
            return pts;
        }

        private void DrawArm(PxPainter p, Arm a, List<Pt> pts, uint[] C)
        {
            float surf = a.Y;
            foreach (var q in pts)
            {
                if (q.Y > surf) continue;
                float nx = -(float)Math.Sin(q.Th), ny = (float)Math.Cos(q.Th);
                float ks = nx * LX + ny * LY >= 0f ? 1f : -1f;
                for (float v = -q.W; v <= q.W; v += 0.5f)
                {
                    float x = q.X + nx * v, y = q.Y + ny * v, u = (v / q.W) * ks;
                    if (y <= surf) p.Px(x, y, u > 0.55f ? C[2] : u > -0.45f ? C[1] : C[0]);
                }
            }
            foreach (var q in pts)
            {
                if (q.Y > surf) continue;
                float nx = -(float)Math.Sin(q.Th), ny = (float)Math.Cos(q.Th);
                float f = nx * LX + ny * LY, ks = f >= 0f ? 1f : -1f, l = ks * q.W;
                if (q.Y - ny * l <= surf) p.Px(q.X - nx * l, q.Y - ny * l, C[3]);
                if (q.Y + ny * l <= surf) p.Px(q.X + nx * l, q.Y + ny * l, Math.Abs(f) > 0.8f ? C[7] : C[6]);
            }
            Pt basePt = null;
            foreach (var q in pts) if (q.Y <= surf) { basePt = q; break; }
            if (basePt != null) p.Line(basePt.X - basePt.W - 1.5f, surf, basePt.X + basePt.W + 1.5f, surf, C[5]);
        }

        private void DrawHand(PxPainter p, Arm a, List<Pt> pts, uint[] C, float t)
        {
            var tip = pts[pts.Count - 1];
            if (tip.Y > a.Y - 2f) return;
            float th = tip.Th, dx = (float)Math.Cos(th), dy = (float)Math.Sin(th);
            float nx = -dy, ny = dx, g = GripOf(a, t), side = a.Curl;
            float cx = tip.X + dx * 2.6f, cy = tip.Y + dy * 2.6f;
            p.Shade(cx - 5f, cy - 5f, cx + 5f, cy + 5f, (x, y, o) =>
            {
                float aa = (x - cx) * dx + (y - cy) * dy, bb = (x - cx) * nx + (y - cy) * ny;
                float d = (aa / 3f) * (aa / 3f) + (bb / 2.7f) * (bb / 2.7f);
                if (d > 1.25f) return;
                if (d > 1f) { o.C = bb * side < 0f ? C[6] : C[3]; return; }
                o.C = bb * side < -1f ? C[2] : C[1];
            });
            float[] Bone(float x0, float y0, float ang, float len, bool last)
            {
                float x1 = x0 + (float)Math.Cos(ang) * len, y1 = y0 + (float)Math.Sin(ang) * len;
                float ox = (float)Math.Round(-(float)Math.Sin(ang) * side * -1f);
                float oy = (float)Math.Round((float)Math.Cos(ang) * side * -1f);
                p.Line(x0, y0, x1, y1, C[1]);
                p.Line(x0 + ox, y0 + oy, x1 + ox, y1 + oy, C[5]);
                if (last)
                {
                    p.Px(x1, y1, PxColor.White);
                    p.Px(x1 + (float)Math.Cos(ang), y1 + (float)Math.Sin(ang), C[7]);
                }
                return new[] { x1, y1 };
            }
            float spread = 1f - 0.65f * Math.Max(0f, g), curl = g * 1.2f;
            float[] off = { -2.2f, -0.75f, 0.75f, 2.2f };
            for (int i = 0; i < off.Length; i++)
            {
                float bx = cx + dx * 2.6f + nx * off[i] * 0.9f, by = cy + dy * 2.6f + ny * off[i] * 0.9f;
                float len = i == 0 || i == 3 ? 2.6f : 3.2f;
                float a0 = th + off[i] * 0.2f * spread;
                var j = Bone(bx, by, a0 + curl * side * 0.6f, len, false);
                Bone(j[0], j[1], a0 + curl * side * 1.5f, len * 0.85f, true);
            }
            var tj = Bone(cx - nx * side * 2.4f, cy - ny * side * 2.4f, th - side * (1f - 0.6f * g), 2.4f, false);
            Bone(tj[0], tj[1], th - side * (0.6f - 1.4f * g), 2f, true);
            p.Glow(cx, cy, 8f, C[5], 0.18f + 0.3f * Math.Max(0f, g));
        }

        private void Splash(float x, float y, int n, float k)
        {
            for (int i = 0; i < n; i++)
                _drops.Add(x + _r.Range(-2f, 2f), y - 1f, _r.Range(-70f, 70f) * k, -_r.Range(90f, 220f) * k, _r.Chance(0.4f) ? 2f : 1f);
            _ripples.Add(new RippleQ { X = x, T0 = _t, Life = 0.7f, W = 1f });
            _lights.Add(new LightQ { X = x, Y = y - 7f, R = 30f, K = 0.55f * k, Life = 0.25f, Max = 0.25f });
        }

        public void Update(float dt)
        {
            _t += dt;
            foreach (var a in _arms)
            {
                if (!a.Up && _t >= a.T0) { a.Up = true; Splash(a.X, a.Y, 12, 1f); }
                if (!a.Shut && _t >= a.T0 + 0.36f)
                {
                    a.Shut = true;
                    var pts = ArmPath(a, _t);
                    if (pts != null)
                    {
                        var q = pts[pts.Count - 1];
                        _lights.Add(new LightQ { X = q.X, Y = q.Y, R = 22f, K = 0.7f, Life = 0.2f, Max = 0.2f });
                        a.Snap = true; a.SnapX = q.X + (float)Math.Cos(q.Th) * 4f; a.SnapY = q.Y + (float)Math.Sin(q.Th) * 4f; a.SnapT0 = _t;
                        for (int i = 0; i < 6; i++)
                        {
                            float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(60f, 130f);
                            _ps.Spawn(PxKind.Spark, a.SnapX, a.SnapY, (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp - 20f, _r.Range(0.12f, 0.3f));
                        }
                        _puffs.Spawn(PxShadowLib.PuffKind.Soot, a.SnapX, a.SnapY, 0f, -12f, 0.6f, 3.5f);
                    }
                }
                if (!a.Down && _t >= a.Td + 0.28f) { a.Down = true; Splash(a.X, a.Y, 8, 0.7f); }
            }
            float r = Rx(_t);
            if (r > 8f && _t < SHUT - 0.4f)
            {
                for (_acc += dt * 8f; _acc > 1f; _acc--)
                    _puffs.Spawn(PxShadowLib.PuffKind.Soot, _r.Range(-0.8f, 0.8f) * r, -_r.Range(1f, 4f),
                        _r.Range(-8f, 8f), -_r.Range(14f, 28f), _r.Range(0.6f, 0.85f), _r.Range(3f, 6f));
                if (_r.Chance(dt * 12f))
                    _ps.Spawn(PxKind.Mote, _r.Range(-0.8f, 0.8f) * r, -2f, _r.Range(-8f, 8f), -_r.Range(30f, 70f),
                        _r.Range(0.5f, 0.9f), _r.Pick(new[] { _C[7], _C[6], _C[5] }), _r.Range(0.6f, 1f));
                if (_r.Chance(dt * 6f))
                    _ps.Spawn(PxKind.Vapour, _r.Range(-0.7f, 0.7f) * r, -_r.Range(2f, 8f), _r.Range(-6f, 6f), -_r.Range(10f, 22f),
                        _r.Range(0.6f, 0.9f), _r.Chance(0.5f) ? _C[3] : _C[4], _r.Range(3f, 6f));
                if (_r.Chance(dt * 3f))
                    _ripples.Add(new RippleQ { X = _r.Range(-0.7f, 0.7f) * r, T0 = _t, Life = 0.6f, W = 0.5f });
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
                p.Glow(0, -16, 80f, _C[4], 0.2f * k);
                p.Glow(0, -8, r * 1.7f + 12f, _C[4], 0.3f * k);
                p.Glow(0, 0, r * 1.15f, _C[5], 0.16f * k);
            }
            _puffs.Draw(p, PxShadowLib.PuffKind.Soot, new PxShadowLib.PuffLight { X = 0, Y = 6f, K = k, Reach = 70f });
            _ps.Draw(p, "back");
            foreach (var a in _arms)
                if (a.Back) { var pts = ArmPath(a, _t); if (pts != null) { DrawArm(p, a, pts, _DIM); DrawHand(p, a, pts, _DIM, _t); } }
        }

        public void Draw(PxPainter p)
        {
            foreach (var a in _arms)
                if (!a.Back) { var pts = ArmPath(a, _t); if (pts != null) { DrawArm(p, a, pts, _C); DrawHand(p, a, pts, _C, _t); } }
            foreach (var a in _arms)
                if (a.Snap && _t - a.SnapT0 < 0.22f)
                {
                    float u = (_t - a.SnapT0) / 0.22f;
                    PxShadowLib.RingFast(p, a.SnapX, a.SnapY, 2f + 5f * PxMath.OutCubic(u), 1f, u < 0.4f ? _C[6] : u < 0.7f ? _C[5] : _C[3]);
                }
            _drops.Draw(p, _C[1], _C[5]);
            foreach (var s in _splats)
            {
                float a = 1f - (_t - s.T0) / 0.6f;
                p.Dot(s.X, -0.5f, _C[1], a * 1.5f);
                p.Dot(s.X + 1f, -0.5f, _C[2], a);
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
