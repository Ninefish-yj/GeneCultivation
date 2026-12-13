using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 藤蔓鞭（上游 nature/vine-whip.js 的移植）：棘藤破土后仰盘卷，再向右挥出脆响，喷溅汁液、扯落叶片，最后滑入土中。
    /// 216×128、原点 (60, 114)、时长 1.4s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 挥扫拖尾改编自 Sprite Fusion 的开源斩击（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxVineWhip : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("vine-whip", "藤蔓鞭",
            216, 128, 60, 114, 1.4f, 30, "ground");

        private const int N = 24;
        private const float LS = 3.3f, LASH = 0.36f, LAG = 0.0052f, TAU_S = 0.055f;
        private static readonly float Omega = PxMath.TAU / 0.21f;
        private static readonly float Crack = LASH + LAG * N + (PxMath.PI - (float)Math.Atan(Omega * TAU_S)) / Omega;

        private sealed class Chip { public float X, Y, VX, VY, A, Va, S, Life; public float[][] Pts; }
        private sealed class Torn { public float X, Y, VX, VY, A, Va, Fl, Vf, Life, Max; }
        private sealed class Spot { public float X, T0, W; }

        private readonly uint[] _c, _th, _s;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxNatureLib.Drops _drops;
        private readonly PxLights _lights;
        private readonly List<Chip> _chips = new List<Chip>();
        private readonly List<Torn> _torn = new List<Torn>();
        private readonly List<Spot> _spots = new List<Spot>();
        private float _t;
        private bool _burst, _cracked, _sunk;

        public PxVineWhip() : this(null, null, null, 3) { }

        public PxVineWhip(uint[] palette, uint[] thorn, uint[] soil, int seed)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0c1a10"), PxColor.Hex("#173a1a"), PxColor.Hex("#24582a"), PxColor.Hex("#357a34"),
                PxColor.Hex("#52a03e"), PxColor.Hex("#86c84e"), PxColor.Hex("#c4ec7a"), PxColor.Hex("#f4ffd0")
            }, 8);
            _th = PxColor.Fit(thorn ?? new[]
            {
                PxColor.Hex("#2a1410"), PxColor.Hex("#5e2a1a"), PxColor.Hex("#a04c2e"), PxColor.Hex("#e89a6a")
            }, 4);
            _s = PxColor.Fit(soil ?? new[]
            {
                PxColor.Hex("#120c0c"), PxColor.Hex("#251917"), PxColor.Hex("#3b2a24"), PxColor.Hex("#553d31"),
                PxColor.Hex("#715440"), PxColor.Hex("#8f6e52"), PxColor.Hex("#b8966e"), PxColor.Hex("#e6d0a8")
            }, 8);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _c[7], _c[6], _c[5], _c[4] });
            _drops = new PxNatureLib.Drops(x => 0f);
            _lights = new PxLights();
        }

        private static float Spring(float u)
        {
            if (u <= 0f) return 0f;
            return 1f - (float)Math.Exp(-u / TAU_S) * ((float)Math.Cos(Omega * u) + (float)Math.Sin(Omega * u) / (Omega * TAU_S));
        }

        private float[][] Pose(float tt)
        {
            float grow = PxMath.OutCubic(PxMath.Clamp(tt / 0.14f)) * (1f - PxMath.InCubic(PxMath.Clamp((tt - 1f) / 0.3f)));
            float rear = PxMath.Smooth(0.1f, LASH, tt), relax = PxMath.Smooth(0.82f, 1.0f, tt);
            var pts = new List<float[]> { new[] { 0f, (1f - grow) * (N * LS + 6f) } };
            for (int i = 0; i < N; i++)
            {
                float s = i / (float)N;
                float stand = -PxMath.PI / 2f + 0.25f * (float)Math.Sin(s * 3f + tt * 7f) * s;
                float back = -PxMath.PI / 2f - 0.3f - 1.65f * (float)Math.Pow(s, 1.3f);
                float outp = -1.0f + 0.9f * (float)Math.Pow(s, 0.6f);
                float a = PxMath.Lerp(stand, back, rear);
                a = PxMath.Lerp(a, outp, Spring(tt - LASH - LAG * i));
                a = PxMath.Lerp(a, stand, relax);
                var prev = pts[i];
                pts.Add(new[] { prev[0] + (float)Math.Cos(a) * LS, prev[1] + (float)Math.Sin(a) * LS });
            }
            return pts.ToArray();
        }

        private static float Width(float s) => 1.2f + 4.8f * (float)Math.Pow(1f - s, 0.7f);

        private void Haze(PxPainter p, float[][] pts, uint c, float a)
        {
            float x0 = float.PositiveInfinity, y0 = float.PositiveInfinity, x1 = float.NegativeInfinity, y1 = float.NegativeInfinity;
            foreach (var pt in pts) { x0 = Math.Min(x0, pt[0]); x1 = Math.Max(x1, pt[0]); y0 = Math.Min(y0, pt[1]); y1 = Math.Max(y1, pt[1]); }
            for (int y = (int)Math.Floor(y0); y <= (int)Math.Ceiling(y1); y++)
                for (int x = (int)Math.Floor(x0); x <= (int)Math.Ceiling(x1); x++)
                {
                    bool inside = false;
                    for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
                    {
                        float xi = pts[i][0], yi = pts[i][1], xj = pts[j][0], yj = pts[j][1];
                        if ((yi > y + 0.5f) != (yj > y + 0.5f) && x + 0.5f < ((xj - xi) * (y + 0.5f - yi)) / (yj - yi) + xi) inside = !inside;
                    }
                    if (inside) p.Blend(x, y, c, a);
                }
        }

        private void Vine(PxPainter p, float[][] pts)
        {
            for (int i = 0; i < N; i++)
            {
                float ax = pts[i][0], ay = pts[i][1], bx = pts[i + 1][0], by = pts[i + 1][1];
                float dx = bx - ax, dy = by - ay;
                float L = (float)Math.Sqrt(dx * dx + dy * dy);
                if (L < 0.001f) L = 1f;
                float nx = -dy / L, ny = dx / L;
                float w0 = Width(i / (float)N) / 2f, w1 = Width((i + 1f) / N) / 2f;
                int up = nx * -0.6f + ny * -0.8f > 0 ? 1 : -1;
                int X0 = (int)Math.Floor(Math.Min(ax, bx) - 4f), X1 = (int)Math.Ceiling(Math.Max(ax, bx) + 4f);
                int Y0 = (int)Math.Floor(Math.Min(ay, by) - 4f), Y1 = (int)Math.Ceiling(Math.Max(ay, by) + 4f);
                for (int y = Y0; y <= Y1; y++)
                    for (int x = X0; x <= X1; x++)
                    {
                        if (y > 0) continue;
                        float px = x + 0.5f - ax, py = y + 0.5f - ay, u = (px * dx + py * dy) / (L * L);
                        if (u < -0.15f || u > 1.15f) continue;
                        float d = px * nx + py * ny, w = PxMath.Lerp(w0, w1, PxMath.Clamp(u)) + 0.35f;
                        if (Math.Abs(d) > w) continue;
                        int side = (int)Math.Sign(d) * up; float q = Math.Abs(d) / w, arc = (i + u) * LS;
                        uint c = q > 0.8f ? (side > 0 ? _c[5] : _c[1]) : side > 0 ? (q > 0.35f ? _c[4] : _c[3]) : q > 0.4f ? _c[2] : _c[3];
                        if (w > 1.6f && Math.Abs(((arc + d * 0.8f) % 5f) - 2.5f) < 0.45f && q < 0.8f) c = _c[2];
                        p.Px(x, y, c);
                    }
            }
        }

        private void Thorns(PxPainter p, float[][] pts)
        {
            for (int i = 2; i < N - 1; i += 2)
            {
                float ax = pts[i][0], ay = pts[i][1], bx = pts[i + 1][0], by = pts[i + 1][1];
                float dx = bx - ax, dy = by - ay;
                float L = (float)Math.Sqrt(dx * dx + dy * dy);
                if (L < 0.001f) L = 1f;
                int side = (i / 2) % 2 != 0 ? 1 : -1;
                float nx = (-dy / L) * side, ny = (dx / L) * side, w = Width(i / (float)N) / 2f, len = 1.8f + 2.4f * (1f - i / (float)N);
                float tx0 = dx / L, ty0 = dy / L;
                float x0 = ax + nx * (w - 0.5f), y0 = ay + ny * (w - 0.5f);
                float tx = x0 + nx * len - tx0 * len * 0.7f, ty = y0 + ny * len - ty0 * len * 0.7f;
                if (y0 > 0f) continue;
                PxNatureLib.Tri(p, x0 - tx0 * 1.6f, y0 - ty0 * 1.6f, x0 + tx0 * 1.4f, y0 + ty0 * 1.4f, tx, ty, _th[1]);
                p.Line(x0 + tx0 * 0.8f, y0 + ty0 * 0.8f, tx, ty, _th[2]);
                p.Px(tx, ty, _th[3]);
            }
            foreach (int k in new[] { 7, 13, 18 })
            {
                float ax = pts[k][0], ay = pts[k][1], bx = pts[k + 1][0], by = pts[k + 1][1];
                float a = (float)Math.Atan2(by - ay, bx - ax), side = k % 2 != 0 ? 1 : -1;
                if (ay > -2f) continue;
                float la = a + side * 1.1f + (float)Math.Sin(_t * 9f + k) * 0.2f;
                float lx = ax + (float)Math.Cos(la) * 4f, ly = ay + (float)Math.Sin(la) * 4f;
                PxNatureLib.DrawLeaf(p, lx, ly, 7f, 2.2f, la, 0.3f + (float)Math.Sin(_t * 5f + k) * 0.4f, new[] { _c[1], _c[3], _c[5], _c[6] });
            }
        }

        private void Dirt(int n, float sp)
        {
            for (int i = 0; i < n; i++)
            {
                float a = -(float)Math.PI / 2f + _rng.Range(-1.2f, 1.2f), v = _rng.Range(60f, 200f) * sp;
                _chips.Add(new Chip { X = _rng.Range(-3f, 3f), Y = -1f, VX = (float)Math.Cos(a) * v, VY = (float)Math.Sin(a) * v, A = _rng.Range(0f, PxMath.TAU), Va = _rng.Range(-15f, 15f), S = _rng.Range(1.4f, 2.6f), Pts = PxNatureLib.StoneShape(_rng), Life = Math.Min(_rng.Range(0.6f, 0.9f), Meta.Duration - 0.05f - _t) });
            }
            for (int i = 0; i < n * 3; i++)
            {
                float a = -(float)Math.PI / 2f + _rng.Range(-1f, 1f), v = _rng.Range(50f, 200f) * sp;
                _ps.Spawn(PxKind.Grit, _rng.Range(-3f, 3f), -1f, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v,
                    Math.Min(_rng.Range(0.5f, 0.9f), Meta.Duration - 0.05f - _t), _rng.Pick(new[] { _s[5], _s[4], _s[3] }), _rng.Chance(0.3f) ? 2f : 1f);
            }
            for (int i = 0; i < n; i++)
                _ps.Spawn(PxKind.Dust, _rng.Range(-4f, 4f), -_rng.Range(0f, 3f), _rng.Sign() * _rng.Range(15f, 60f), -_rng.Range(4f, 20f),
                    Math.Min(_rng.Range(0.4f, 0.8f), Meta.Duration - 0.05f - _t), _s[5], _rng.Range(2f, 4f));
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_burst) { _burst = true; Dirt(6, 1f); }
            if (!_cracked && _t >= Crack)
            {
                _cracked = true;
                var a = Pose(_t); var b = Pose(_t - 0.01f);
                float x = a[N][0], y = a[N][1], vx = (x - b[N][0]) / 0.01f, vy = (y - b[N][1]) / 0.01f;
                float sp = (float)Math.Sqrt(vx * vx + vy * vy);
                if (sp < 0.001f) sp = 1f;
                _lights.Add(x, y, 22f, PxColor.White, 0.5f, 0.08f);
                _lights.Add(x, y, 50f, _c[5], 0.35f, 0.4f);
                for (int i = 0; i < 18; i++)
                {
                    float ang = (float)Math.Atan2(vy, vx) + _rng.Range(-0.7f, 0.7f), v = _rng.Range(80f, 260f);
                    _drops.Add(x, y, (float)Math.Cos(ang) * v, (float)Math.Sin(ang) * v - _rng.Range(0f, 60f), _rng.Chance(0.3f) ? 2f : 1f);
                }
                for (int i = 0; i < 4; i++)
                {
                    var l = new Torn
                    {
                        X = x, Y = y, VX = (vx / sp) * _rng.Range(40f, 120f) + _rng.Range(-30f, 30f), VY = _rng.Range(-90f, -20f),
                        A = _rng.Range(0f, PxMath.TAU), Va = _rng.Range(-12f, 12f), Fl = _rng.Range(0f, PxMath.TAU), Vf = _rng.Range(8f, 16f), Life = _rng.Range(0.65f, 0.8f)
                    };
                    l.Max = l.Life; _torn.Add(l);
                }
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Star, x + _rng.Range(-6f, 6f), y + _rng.Range(-6f, 6f), _rng.Range(-20f, 20f), _rng.Range(-20f, 20f),
                        _rng.Range(0.15f, 0.35f), _c[7], _rng.Range(0.6f, 1.6f));
            }
            if (!_sunk && _t >= 1.08f) { _sunk = true; Dirt(3, 0.5f); }
            _drops.Update(dt, (d, g) => _spots.Add(new Spot { X = d.X, T0 = _t, W = d.S * 0.7f + _rng.Range(0.2f, 1f) }));
            for (int i = _chips.Count - 1; i >= 0; i--)
            {
                var c = _chips[i];
                c.Life -= dt;
                if (c.Life <= 0f) { _chips.RemoveAt(i); continue; }
                c.VY += 950f * dt; c.X += c.VX * dt; c.Y += c.VY * dt; c.A += c.Va * dt;
                if (c.Y > 0f) { c.Y = 0f; c.VY *= -0.3f; c.VX *= 0.6f; }
            }
            for (int i = _torn.Count - 1; i >= 0; i--)
            {
                var l = _torn[i];
                l.Life -= dt;
                if (l.Life <= 0f) { _torn.RemoveAt(i); continue; }
                l.VY += 160f * dt; l.VX -= l.VX * 2.5f * dt; l.VY -= l.VY * 2f * dt;
                l.X += l.VX * dt + (float)Math.Sin(l.Fl) * 20f * dt;
                l.Y += l.VY * dt; l.A += l.Va * dt; l.Fl += l.Vf * dt;
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = 1f - PxMath.Smooth(1.15f, 1.35f, _t);
            for (int x = -5; x <= 5; x++) p.Dot(x, 0, Math.Abs(x) < 3 ? _s[0] : _s[1], k * (1f - Math.Abs(x) / 7f));
            foreach (var s in _spots)
            {
                float a = (1f - PxMath.Smooth(0.25f, 0.6f, _t - s.T0)) * (1f - PxMath.Smooth(1.2f, 1.35f, _t));
                for (int x = (int)Math.Floor(s.X - s.W); x <= (int)Math.Ceiling(s.X + s.W); x++) p.Dot(x, 0, _t - s.T0 < 0.1f ? _c[6] : _c[4], a);
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            var pts = Pose(_t);
            if (_t > LASH + 0.04f && _t < Crack + 0.1f)
            {
                float age = PxMath.Clamp((_t - Crack + 0.02f) / 0.12f);
                var hist = new List<float[][]>();
                for (int k = 0; k < 12; k++) hist.Add(Pose(_t - k * 0.0045f));
                for (int k = 0; k < 6; k++)
                    Haze(p, new[] { hist[k][N], hist[k + 1][N], hist[k + 1][N - 12], hist[k][N - 12] }, k < 2 ? _c[6] : _c[5], 0.4f * (1f - k / 6f) * (1f - age));
                for (int i = N - 12; i <= N; i += 2)
                {
                    float q = (N - i) / 12f;
                    uint col = q < 0.1f ? PxColor.White : q < 0.3f ? _c[7] : q < 0.55f ? _c[6] : q < 0.8f ? _c[5] : _c[4];
                    int len = (int)Math.Round(11f * (1f - q * 0.6f));
                    for (int k = 0; k < len; k++)
                        p.Line(hist[k][i][0], hist[k][i][1], hist[k + 1][i][0], hist[k + 1][i][1],
                            k < 2 && q < 0.1f ? PxColor.White : col, (1f - age) * (k < len * 0.5f ? 1f : 2f * (1f - k / len)));
                }
                p.GlowLine(hist[0][N][0], hist[0][N][1], hist[6][N][0], hist[6][N][1], 14f, _c[5], 0.35f * (1f - age));
            }
            Vine(p, pts);
            Thorns(p, pts);
            float lk = PxMath.Smooth(LASH, Crack, _t) * (1f - PxMath.Smooth(Crack, Crack + 0.35f, _t));
            if (lk > 0f)
                for (int i = 6; i <= N; i += 6) p.Glow(pts[i][0], pts[i][1], 12f, _c[5], 0.18f * lk);
            float e = _t - Crack;
            if (e >= 0f && e < 0.12f)
            {
                float x = pts[N][0], y = pts[N][1], k = 1f - e / 0.12f;
                for (int j = 0; j < 7; j++)
                {
                    float a = (j / 7f) * PxMath.TAU + 0.3f, r0 = 4f + 10f * (1f - k), r1 = r0 + 5f * k;
                    p.Line(x + (float)Math.Cos(a) * r0, y + (float)Math.Sin(a) * r0, x + (float)Math.Cos(a) * r1, y + (float)Math.Sin(a) * r1, k > 0.5f ? PxColor.White : _c[6]);
                }
                PxNatureLib.Ring(p, x, y, 3f + 8f * (1f - k), 1f, _c[7], k);
                PxSim.Sparkle(p, x, y, 7f * k, _c[7], _c[5], 0.4f);
            }
            foreach (var c in _chips) PxNatureLib.DrawRock(p, c.X, c.Y, c.S, c.A, c.Pts, _s, Math.Min(1f, c.Life / 0.25f));
            foreach (var l in _torn) PxNatureLib.DrawLeaf(p, l.X, l.Y, 6f, 2f, l.A, l.Fl, new[] { _c[1], _c[3], _c[5], _c[6] }, Math.Min(1f, l.Life / 0.3f));
            _drops.Draw(p, _c);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
