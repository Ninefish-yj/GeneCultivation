using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 荆棘（上游 nature/thorns.js 的移植）：地面缝痕奔行，弯钩荆棘依次破土、一根比一根大，尘土绿光迸溅后下沉。
    /// 232×92、原点 (48, 78)、时长 2.4s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 荆棘浪改编自 Sprite Fusion 的开源冰刺（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxThorns : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("thorns", "荆棘",
            232, 92, 48, 78, 2.4f, 30, "ground");

        private const float RISE = 0.11f, SINK = 0.36f;

        private sealed class Thorn { public float X, H, W, Lean, Hook, At, Sink, Seed; public bool Up, Down; }
        private sealed class Chip { public float X, Y, VX, VY, A, Va, S, Life; public float[][] Pts; }

        private readonly uint[] _c, _g, _s;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<Thorn> _list = new List<Thorn>();
        private readonly List<Chip> _chips = new List<Chip>();
        private readonly float _reach;
        private float _t;

        public PxThorns() : this(null, null, null, 6, 8) { }

        public PxThorns(uint[] palette, uint[] glow, uint[] soil, int count, int seed)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#160c0e"), PxColor.Hex("#2e1418"), PxColor.Hex("#4e2224"), PxColor.Hex("#743a30"),
                PxColor.Hex("#9a5a3e"), PxColor.Hex("#c08458"), PxColor.Hex("#e2b484"), PxColor.Hex("#fbe8c8")
            }, 8);
            _g = PxColor.Fit(glow ?? new[]
            {
                PxColor.Hex("#123818"), PxColor.Hex("#2f7a2a"), PxColor.Hex("#6cb83a"), PxColor.Hex("#c8f070")
            }, 4);
            _s = PxColor.Fit(soil ?? new[]
            {
                PxColor.Hex("#120c0c"), PxColor.Hex("#251917"), PxColor.Hex("#3b2a24"), PxColor.Hex("#553d31"),
                PxColor.Hex("#715440"), PxColor.Hex("#8f6e52"), PxColor.Hex("#b8966e"), PxColor.Hex("#e6d0a8")
            }, 8);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _g[3], _g[2], _g[1], _g[0] });
            _lights = new PxLights();
            int n = Math.Max(2, count);
            for (int i = 0; i < n; i++)
            {
                float k = i / (float)(n - 1), h = 12f + 36f * k + _rng.Range(-1.5f, 1.5f);
                _list.Add(new Thorn
                {
                    X = 10f + i * (104f / (n - 1)) + _rng.Range(-3f, 3f), H = h, W = 6f + 9f * k,
                    Lean = _rng.Range(-1f, 1.5f) + k * 2f, Hook = h * _rng.Range(0.14f, 0.22f),
                    At = 0.12f + i * 0.075f, Sink = 1.45f + i * 0.06f, Seed = _rng.Int(1, 999)
                });
            }
            _reach = _list[n - 1].X + 8f;
        }

        private void ThornShape(PxPainter p, Thorn s, float h, bool white, float baseY)
        {
            if (h < 1.5f) return;
            float Cx(float u) => s.X + s.Lean * u + s.Hook * (float)Math.Pow(u, 2.4);
            float Hw(float u) => (s.W / 2f) * (float)Math.Pow(1f - u, 0.9f) + 0.25f;
            bool Inside(int px, int py)
            {
                float u = (baseY - (py + 0.5f)) / h;
                if (u < 0f || u > 1f || py + 0.5f > 0f) return false;
                float c = Cx(u), fx = px + 0.5f;
                return Math.Abs(fx - c) <= Hw(u);
            }
            int X0 = (int)Math.Floor(s.X - s.W - 6f), X1 = (int)Math.Ceiling(s.X + s.W / 2f + Math.Abs(s.Lean) + Math.Abs(s.Hook) + 2f);
            for (int py = (int)Math.Floor(baseY - h) - 1; py <= Math.Min(0, (int)Math.Ceiling(baseY)); py++)
                for (int px = X0; px <= X1; px++)
                {
                    if (!Inside(px, py))
                    {
                        if (py <= 0 && (Inside(px - 1, py) || Inside(px + 1, py) || Inside(px, py + 1) || Inside(px, py - 1)))
                            p.Dot(px, py, _c[0], 1f);
                        continue;
                    }
                    if (white) { p.Px(px, py, PxColor.White); continue; }
                    float u = (baseY - (py + 0.5f)) / h, c = Cx(u), r = Hw(u), q = (px + 0.5f - (c - r)) / (2f * r);
                    int i = q < 0f ? 4 : q < 0.16f ? 6 : q < 0.36f ? 5 : q < 0.46f ? 7 : q < 0.7f ? 4 : q < 0.86f ? 3 : 2;
                    if (u > 0.86f) i = q < 0.6f ? 7 : 5;
                    if (i < 7 && i > 2 && PxMath.Rand(px, (int)Math.Floor((py + 0.5f - baseY) / 3f), (int)s.Seed) < 0.12f) i -= 1;
                    p.Px(px, py, _c[i]);
                }
            if (!white && h > 14f)
            {
                float u0 = 0.34f, u1 = 0.46f, y0 = baseY - u0 * h, y1 = baseY - u1 * h, e0 = Cx(u0) - Hw(u0), e1 = Cx(u1) - Hw(u1), L = s.W * 0.45f;
                if (y0 <= 0f)
                {
                    PxNatureLib.Tri(p, e0 + 0.5f, y0, e1 + 0.5f, y1, e1 - L, y1 - L * 0.7f, _c[3]);
                    p.Line(e1, y1, e1 - L, y1 - L * 0.7f, _c[6]);
                    p.Px(e1 - L, y1 - L * 0.7f, _c[7]);
                    p.Line(e0, y0 + 1f, e1 - L + 1f, y1 - L * 0.7f + 1f, _c[0]);
                }
            }
        }

        private void ChipBurst(float x, float sp, int nn)
        {
            for (int i = 0; i < nn; i++)
            {
                float a = -(float)Math.PI / 2f + _rng.Range(-1.1f, 1.1f), v = _rng.Range(60f, 210f) * sp;
                _chips.Add(new Chip
                {
                    X = x + _rng.Range(-3f, 3f), Y = -1f, VX = (float)Math.Cos(a) * v, VY = (float)Math.Sin(a) * v,
                    A = _rng.Range(0f, PxMath.TAU), Va = _rng.Range(-15f, 15f), S = _rng.Range(1.3f, 2.6f) * (float)Math.Sqrt(sp),
                    Pts = PxNatureLib.StoneShape(_rng), Life = Math.Min(_rng.Range(0.7f, 1.1f), Meta.Duration - 0.05f - _t)
                });
            }
        }

        private float Grown(Thorn s) => _t < s.At ? 0f : PxMath.OutBack(PxMath.Clamp((_t - s.At) / RISE), 2.4f);
        private float Sunk(Thorn s) => PxMath.Smooth(s.Sink, s.Sink + SINK, _t);

        public void Update(float dt)
        {
            _t += dt;
            float f = Math.Min(1f, dt * 120f);
            foreach (var s in _list)
            {
                float k = s.H / 48f;
                if (!s.Up && _t >= s.At)
                {
                    s.Up = true;
                    _lights.Add(s.X, -s.H * 0.5f, 18f + 18f * k, PxColor.White, 0.45f, 0.08f);
                    _lights.Add(s.X, -s.H * 0.4f, 26f + 26f * k, _g[2], 0.45f, 0.4f);
                    ChipBurst(s.X, 0.6f + 0.6f * k, 3 + (int)Math.Round(5 * k));
                    int grit = (int)Math.Round(10 + 18 * k);
                    for (int i = 0; i < grit; i++)
                    {
                        float a = -(float)Math.PI / 2f + _rng.Range(-1f, 1f), v = _rng.Range(60f, 230f) * (0.6f + 0.6f * k);
                        _ps.Spawn(PxKind.Grit, s.X + _rng.Range(-s.W / 3f, s.W / 3f), -1f, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v,
                            _rng.Range(0.6f, 1.1f), _rng.Pick(new[] { _s[5], _s[4], _s[3] }), _rng.Chance(0.3f) ? 2f : 1f);
                    }
                    int smoke = (int)Math.Round(3 + 5 * k);
                    for (int i = 0; i < smoke; i++)
                        _ps.Spawn(PxKind.Smoke, s.X + _rng.Range(-4f, 4f), -_rng.Range(1f, 4f), _rng.Sign() * _rng.Range(20f, 80f), -_rng.Range(5f, 25f),
                            _rng.Range(0.7f, 1.2f), _s[5], _rng.Range(3f, 5.5f) * (0.6f + 0.5f * k));
                    int star = (int)Math.Round(2 + 3 * k);
                    for (int i = 0; i < star; i++)
                        _ps.Spawn(PxKind.Star, s.X + s.Hook * 0.8f + _rng.Range(-3f, 3f), -s.H * _rng.Range(0.5f, 1f),
                            _rng.Range(-10f, 10f), -_rng.Range(5f, 20f), _rng.Range(0.3f, 0.6f), _g[3], _rng.Range(0.8f, 2f), _rng.Range(0f, 0.12f));
                    for (int i = 0; i < 4; i++)
                        _ps.Spawn(PxKind.Mote, s.X + _rng.Range(-3f, 3f), -_rng.Range(2f, s.H * 0.6f), _rng.Range(-20f, 20f), -_rng.Range(30f, 70f),
                            _rng.Range(0.4f, 0.8f), _g[3], 0.7f);
                }
                if (!s.Down && _t >= s.Sink)
                {
                    s.Down = true;
                    ChipBurst(s.X, 0.35f, 2 + (int)Math.Round(2 * k));
                    int dust = (int)Math.Round(3 + 3 * k);
                    for (int i = 0; i < dust; i++)
                        _ps.Spawn(PxKind.Dust, s.X + _rng.Range(-s.W / 2f, s.W / 2f), -_rng.Range(0f, 3f), _rng.Sign() * _rng.Range(15f, 50f), -_rng.Range(2f, 10f),
                            Math.Min(_rng.Range(0.4f, 0.7f), Meta.Duration - 0.05f - _t), _s[5], _rng.Range(2f, 4f));
                }
                if (s.Up && !s.Down && _t > s.At + 0.2f && _rng.Chance(0.05f * f))
                    _ps.Spawn(PxKind.Star, s.X + s.Lean * 0.5f - s.W * 0.15f, -s.H * _rng.Range(0.3f, 0.8f), 0f, -3f,
                        _rng.Range(0.25f, 0.45f), _c[7], _rng.Range(0.8f, 1.8f));
            }
            for (int i = _chips.Count - 1; i >= 0; i--)
            {
                var c = _chips[i];
                c.Life -= dt;
                if (c.Life <= 0f) { _chips.RemoveAt(i); continue; }
                c.VY += 950f * dt;
                c.X += c.VX * dt;
                c.Y += c.VY * dt;
                c.A += c.Va * dt;
                if (c.Y > 0f && c.VY > 0f)
                {
                    if (c.VY > 120f) { c.Y = 0f; c.VY *= -0.3f; c.VX *= 0.6f; c.Va *= 0.5f; }
                    else { c.Y = 0f; c.VY = c.VX = c.Va = 0f; }
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float run = PxMath.OutCubic(PxMath.Clamp((_t - 0.04f) / 0.5f)) * _reach, fade = 1f - PxMath.Smooth(1.9f, 2.3f, _t);
            for (int x = -2; x <= run; x++)
            {
                float hot = PxMath.Clamp(1f - (run - x) / 18f) * (1f - PxMath.Smooth(0.6f, 1.2f, _t)), h = PxMath.Rand(x, 31);
                p.Dot(x, 0, hot > 0.4f ? _g[3] : hot > 0.1f ? _g[2] : _s[0], fade);
                if (h < 0.5f) p.Dot(x, 1, _s[1], fade * 0.8f);
                if (h < 0.15f) p.Dot(x, -1, _s[4], fade);
                if (hot > 0.3f && (x & 3) == 0) p.Glow(x, 0, 6f, _g[2], 0.3f * hot);
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            foreach (var s in _list)
            {
                float g = Grown(s), k = Sunk(s);
                if (g <= 0f || k >= 1f) continue;
                ThornShape(p, s, s.H * g, _t - s.At < 0.035f, k * s.H * 1.05f);
                if (_t - s.At < 0.3f) p.Glow(s.X, -s.H * 0.5f * g, s.H * 0.6f + 6f, _g[2], 0.35f * (1f - (_t - s.At) / 0.3f));
                float lk = PxMath.Clamp((_t - s.At - 0.04f) / 0.18f) * (1f - k), lw = s.W * 0.5f;
                if (lk > 0.05f)
                {
                    var leaves = new[] { new[] { -1f, -2.5f, 1f }, new[] { 1f, -0.55f, 0.9f }, new[] { -1f, -1.9f, 0.7f } };
                    foreach (var lf in leaves)
                    {
                        float sd = lf[0], a0 = lf[1], sz = lf[2];
                        float la = a0 + sd * 0.25f * (1f - lk) + (float)Math.Sin(_t * 4f + s.X) * 0.06f;
                        float L = (5f + s.W * 0.45f) * sz * lk;
                        PxNatureLib.DrawLeaf(p, s.X + sd * lw + (float)Math.Cos(la) * L * 0.5f, -1f + (float)Math.Sin(la) * L * 0.5f, L,
                            1.4f + s.W * 0.1f * sz, la, 0.35f, new[] { _g[0], _g[1], _g[2], _g[3] });
                    }
                }
                p.Glow(s.X, -2f, s.W + 6f, _g[2], 0.18f * lk);
            }
            foreach (var c in _chips)
                PxNatureLib.DrawRock(p, c.X, c.Y, c.S, c.A, c.Pts, _s, Math.Min(1f, c.Life / 0.25f));
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
