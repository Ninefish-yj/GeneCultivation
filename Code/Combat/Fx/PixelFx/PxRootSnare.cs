using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 根须绞缚（上游 nature/root-snare.js 的移植）：地面开裂，根须绕腿螺旋上卷、收紧咬合，持握后碎成树皮与尘雾。
    /// 128×96、原点 (64, 78)、时长 2.7s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 收束崩解改编自 Sprite Fusion 的开源冰封（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxRootSnare : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("root-snare", "根须绞缚",
            128, 96, 64, 78, 2.7f, 30, "ground");

        private const float SY = 0.34f, CINCH = 0.62f, BREAK = 1.75f;
        private const int NP = 48;

        private sealed class Root
        {
            public float Th0, Dir, Turns, R0, Leg, H, At;
            public float[] Buds;
            public bool Burst;
        }
        private sealed class Chip { public float X, Y, VX, VY, A, Va, S, Life; public float[][] Pts; }
        private sealed class Pt { public float X, Y, Z, S; }

        private readonly uint[] _c, _g;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<Root> _roots = new List<Root>();
        private readonly List<List<float[]>> _cracks = new List<List<float[]>>();
        private readonly List<Chip> _chips = new List<Chip>();
        private float _t;
        private bool _cinched, _broken;

        public PxRootSnare() : this(null, null, 7) { }

        public PxRootSnare(uint[] palette, uint[] glow, int seed)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#140c08"), PxColor.Hex("#2a1a10"), PxColor.Hex("#46301e"), PxColor.Hex("#64462a"),
                PxColor.Hex("#86623a"), PxColor.Hex("#a8824e"), PxColor.Hex("#ccaa70"), PxColor.Hex("#ecd6a0")
            }, 8);
            _g = PxColor.Fit(glow ?? new[]
            {
                PxColor.Hex("#123818"), PxColor.Hex("#2f7a2a"), PxColor.Hex("#6cb83a"), PxColor.Hex("#c8f070")
            }, 4);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _g[3], _g[2], _g[1], _g[0] });
            _lights = new PxLights();
            for (int i = 0; i < 5; i++)
                _roots.Add(new Root
                {
                    Th0 = (i / 5f) * PxMath.TAU + _rng.Range(-0.3f, 0.3f), Dir = i % 2 != 0 ? 1 : -1,
                    Turns = _rng.Range(1.1f, 1.6f), R0 = _rng.Range(14f, 19f), Leg = _rng.Range(8f, 10f),
                    H = _rng.Range(13f, 21f), At = 0.16f + i * 0.07f + _rng.Range(0f, 0.04f),
                    Buds = new[] { _rng.Range(0.35f, 0.55f), _rng.Range(0.6f, 0.85f) }
                });
            _cracks.Add(PxNatureLib.FloorCrack(_rng, -1, _rng.Range(18f, 26f)));
            _cracks.Add(PxNatureLib.FloorCrack(_rng, 1, _rng.Range(18f, 26f)));
        }

        private List<Pt> Path(Root r, float cinch)
        {
            var pts = new List<Pt>();
            for (int i = 0; i <= NP; i++)
            {
                float s = i / (float)NP;
                float th = r.Th0 + r.Dir * PxMath.TAU * r.Turns * s;
                float rad = PxMath.Lerp(r.R0, r.Leg - cinch * 1.6f, PxMath.OutCubic(Math.Min(1f, s * 3.5f)));
                pts.Add(new Pt
                {
                    X = (float)Math.Cos(th) * rad,
                    Y = -r.H * (float)Math.Pow(s, 1.05f) + (float)Math.Sin(th) * rad * SY,
                    Z = (float)Math.Sin(th), S = s
                });
            }
            return pts;
        }

        private void RootStroke(PxPainter p, List<Pt> pts, float g, bool back, float a)
        {
            int n = (int)Math.Floor(NP * g);
            for (int i = 0; i < n; i++)
            {
                var A = pts[i]; var Bp = pts[i + 1];
                bool front = (A.Z + Bp.Z) / 2f >= 0f;
                if (front == back) continue;
                float dx = Bp.X - A.X, dy = Bp.Y - A.Y;
                float L = (float)Math.Sqrt(dx * dx + dy * dy);
                if (L < 0.001f) L = 1f;
                float nx = -dy / L, ny = dx / L;
                int up = nx * -0.6f + ny * -0.8f > 0 ? 1 : -1;
                float w = (1.4f + 3.6f * (float)Math.Pow(1f - A.S, 0.8f)) / 2f + 0.35f;
                int dim = back ? 1 : 0;
                int X0 = (int)Math.Floor(Math.Min(A.X, Bp.X) - w - 1f), X1 = (int)Math.Ceiling(Math.Max(A.X, Bp.X) + w + 1f);
                int Y0 = (int)Math.Floor(Math.Min(A.Y, Bp.Y) - w - 1f), Y1 = (int)Math.Ceiling(Math.Max(A.Y, Bp.Y) + w + 1f);
                for (int y = Y0; y <= Y1; y++)
                    for (int x = X0; x <= X1; x++)
                    {
                        if (y > 0) continue;
                        float px = x + 0.5f - A.X, py = y + 0.5f - A.Y, u = (px * dx + py * dy) / (L * L);
                        if (u < -0.2f || u > 1.2f) continue;
                        float d = px * nx + py * ny;
                        if (Math.Abs(d) > w) continue;
                        int side = (int)Math.Sign(d) * up; float q = Math.Abs(d) / w;
                        int i2 = q > 0.72f ? (side > 0 ? 7 : 1) : side > 0 ? (q > 0.3f ? 6 : 5) : q > 0.35f ? 2 : 3;
                        if (q < 0.25f && PxMath.Rand((int)Math.Round(A.S * 40f), 3) < 0.4f) i2 = 4;
                        p.Dot(x, y, _c[Math.Max(1, i2 - dim)], a);
                    }
                if (i % 7 == 3 && w > 1.2f) p.Dot(A.X - nx * up * (w + 1f), A.Y - ny * up * (w + 1f), _c[2 - dim], a);
            }
        }

        private float Grow(Root r) => PxMath.OutCubic(PxMath.Clamp((_t - r.At) / 0.32f));
        private float Squeeze() => PxMath.Smooth(CINCH - 0.03f, CINCH + 0.05f, _t) * (1f - 0.4f * PxMath.Smooth(CINCH + 0.05f, CINCH + 0.25f, _t));

        public void Update(float dt)
        {
            _t += dt;
            float f = Math.Min(1f, dt * 120f);
            if (_t < 0.4f && _rng.Chance(0.3f * f))
            {
                float sd = _rng.Sign();
                _ps.Spawn(PxKind.Grit, sd * _rng.Range(4f, 22f), -1f, _rng.Range(-20f, 20f), -_rng.Range(30f, 90f),
                    _rng.Range(0.5f, 0.9f), _rng.Pick(new[] { _c[5], _c[4] }), 1f);
            }
            foreach (var r in _roots)
                if (!r.Burst && _t >= r.At)
                {
                    r.Burst = true;
                    float x = (float)Math.Cos(r.Th0) * r.R0;
                    for (int i = 0; i < 4; i++)
                        _chips.Add(new Chip { X = x, Y = -1f, VX = _rng.Range(-60f, 60f), VY = -_rng.Range(60f, 160f), A = _rng.Range(0f, PxMath.TAU), Va = _rng.Range(-15f, 15f), S = _rng.Range(1.2f, 2f), Pts = PxNatureLib.StoneShape(_rng), Life = _rng.Range(0.6f, 0.9f) });
                    for (int i = 0; i < 3; i++)
                        _ps.Spawn(PxKind.Dust, x, -1f, _rng.Range(-25f, 25f), -_rng.Range(4f, 18f), _rng.Range(0.4f, 0.8f), _c[5], _rng.Range(2f, 3.5f));
                    _lights.Add(x, -4f, 20f, _g[2], 0.35f, 0.3f);
                }
            if (!_cinched && _t >= CINCH)
            {
                _cinched = true;
                _lights.Add(0f, -10f, 40f, _g[3], 0.5f, 0.3f);
                _lights.Add(0f, -10f, 16f, PxColor.White, 0.4f, 0.06f);
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Dust, _rng.Range(-12f, 12f), -_rng.Range(0f, 4f), _rng.Sign() * _rng.Range(20f, 60f), -_rng.Range(4f, 14f),
                        _rng.Range(0.5f, 0.9f), _c[5], _rng.Range(2f, 3.5f));
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Star, _rng.Range(-9f, 9f), -_rng.Range(4f, 20f), 0f, -4f, _rng.Range(0.25f, 0.5f), _g[3], _rng.Range(0.8f, 1.8f), _rng.Range(0f, 0.1f));
            }
            if (_t > CINCH && _t < BREAK && _rng.Chance(0.06f * f))
                _ps.Spawn(PxKind.Mote, _rng.Range(-9f, 9f), -_rng.Range(3f, 18f), _rng.Range(-6f, 6f), -_rng.Range(14f, 30f),
                    _rng.Range(0.5f, 0.9f), _g[3], 0.6f);
            if (!_broken && _t >= BREAK)
            {
                _broken = true;
                _lights.Add(0f, -10f, 36f, _g[2], 0.4f, 0.25f);
                foreach (var r in _roots)
                {
                    var pts = Path(r, 1f);
                    for (int i = 2; i < NP; i += 4)
                    {
                        var q = pts[i];
                        float w = 1.4f + 3.6f * (float)Math.Pow(1f - q.S, 0.8f);
                        _chips.Add(new Chip { X = q.X, Y = Math.Min(q.Y, -1f), VX = (Math.Sign(q.X) == 0 ? 1 : Math.Sign(q.X)) * _rng.Range(25f, 85f) + q.X * 3f, VY = -_rng.Range(50f, 150f), A = _rng.Range(0f, PxMath.TAU), Va = _rng.Range(-10f, 10f), S = PxMath.Clamp(w * 0.75f, 1.5f, 3f), Pts = PxNatureLib.StoneShape(_rng), Life = Math.Min(_rng.Range(0.7f, 0.95f), Meta.Duration - 0.05f - _t) });
                        if (i % 10 == 2)
                            _ps.Spawn(PxKind.Grit, q.X, Math.Min(q.Y, -1f), _rng.Range(-40f, 40f), -_rng.Range(20f, 80f),
                                Math.Min(_rng.Range(0.6f, 0.9f), Meta.Duration - 0.05f - _t), _rng.Pick(new[] { _c[4], _c[3], _c[2] }), _rng.Chance(0.3f) ? 2f : 1f);
                    }
                }
                for (int i = 0; i < 10; i++)
                    _ps.Spawn(PxKind.Smoke, _rng.Range(-12f, 12f), -_rng.Range(2f, 16f), _rng.Range(-25f, 25f), -_rng.Range(5f, 20f),
                        Math.Min(_rng.Range(0.6f, 0.9f), Meta.Duration - 0.05f - _t), _c[5], _rng.Range(3f, 5f));
            }
            for (int i = _chips.Count - 1; i >= 0; i--)
            {
                var c = _chips[i];
                c.Life -= dt;
                if (c.Life <= 0f) { _chips.RemoveAt(i); continue; }
                c.VY += 950f * dt; c.X += c.VX * dt; c.Y += c.VY * dt; c.A += c.Va * dt;
                if (c.Y > 0f && c.VY > 0f)
                {
                    if (c.VY > 110f) { c.Y = 0f; c.VY *= -0.3f; c.VX *= 0.5f; }
                    else { c.Y = 0f; c.VY = c.VX = c.Va = 0f; }
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float open = PxMath.OutCubic(PxMath.Clamp(_t / 0.25f)), hot = PxMath.Smooth(0f, 0.3f, _t) * (1f - PxMath.Smooth(0.5f, 1.4f, _t));
            float fade = 1f - PxMath.Smooth(Meta.Duration - 0.6f, Meta.Duration - 0.15f, _t);
            foreach (var c in _cracks)
            {
                int m = Math.Max(2, (int)Math.Ceiling(c.Count * open));
                for (int k = 1; k < m; k++)
                {
                    var p0 = c[k - 1]; var p1 = c[k];
                    p.Line(p0[0], p0[1] + 1f, p1[0], p1[1] + 1f, _c[0], fade);
                    p.Line(p0[0], p0[1], p1[0], p1[1], hot > 0.5f ? _g[3] : hot > 0.2f ? _g[2] : _c[1], fade);
                    if (k % 2 == 0) p.Glow(p1[0], p1[1], 6f, _g[2], 0.3f * hot);
                }
            }
            float hold = PxMath.Smooth(0.3f, CINCH, _t) * (1f - PxMath.Smooth(BREAK, BREAK + 0.3f, _t)) * (0.8f + 0.2f * (float)Math.Sin(_t * 8f));
            if (hold > 0f) { p.Glow(0f, -12f, 30f, _g[2], 0.3f * hold); p.Glow(0f, -1f, 22f, _g[3], 0.16f * hold); }
            if (_t < BREAK) foreach (var r in _roots) if (_t > r.At) RootStroke(p, Path(r, Squeeze()), Grow(r), true, 1f);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            if (_t < BREAK)
            {
                foreach (var r in _roots)
                {
                    if (_t <= r.At) continue;
                    var pts = Path(r, Squeeze());
                    RootStroke(p, pts, Grow(r), false, 1f);
                    foreach (var b in r.Buds)
                    {
                        var q = pts[(int)Math.Floor(b * NP)];
                        float lk = PxMath.Clamp((_t - CINCH - 0.1f - b * 0.2f) / 0.25f);
                        if (b > Grow(r) || lk <= 0f || q.Z < 0f) continue;
                        PxNatureLib.DrawLeaf(p, q.X + 2f, q.Y - 2f, 5f * lk, 1.6f, -0.6f + (float)Math.Sin(_t * 5f + b * 9f) * 0.2f, 0.3f, new[] { _g[0], _g[1], _g[2], _g[3] });
                    }
                }
                float e = _t - CINCH;
                if (e > 0f && e < 0.12f)
                    foreach (var off in new[] { new[] { -8, -6 }, new[] { 8, -10 }, new[] { -7, -15 } })
                        PxSim.Sparkle(p, off[0], off[1], 5f * (1f - e / 0.12f), _c[7], _g[3], 0.4f);
                float w = BREAK - _t;
                if (w > 0f && w < 0.05f)
                    foreach (var r in _roots)
                        foreach (var q in Path(r, 1f)) if (q.Z >= 0f) p.Px(q.X, q.Y, PxColor.White);
            }
            var bark = new[] { _c[0], _c[1], _c[2], _c[2], _c[3], _c[4], _c[5] };
            foreach (var c in _chips) PxNatureLib.DrawRock(p, c.X, c.Y, c.S, c.A, c.Pts, bark, Math.Min(1f, c.Life / 0.25f));
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
