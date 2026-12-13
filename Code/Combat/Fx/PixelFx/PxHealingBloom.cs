using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 治愈绽放（上游 nature/healing-bloom.js 的移植）：嫩芽上顶、花苞鼓起，围着金色心芯绽开，花瓣逐片飞散成光点。
    /// 124×120、原点 (62, 108)、时长 3.3s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 治愈光与光点改编自 Sprite Fusion 的开源治疗（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHealingBloom : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("healing-bloom", "治愈绽放",
            124, 120, 62, 108, 3.3f, 30, "ground");

        private const float STEM = 0.42f, BUD = 0.75f, OPEN = 1.05f, LIFT = 1.7f, WILT = 2.4f, H = 36f;
        private const int NPET = 6;

        private sealed class Petal { public float Az, Off; public bool Gone; public float At; }
        private sealed class Fly { public float X, Y, VX, VY, A, Va, Fl, Vf, Life, Max; }
        private sealed class Glyph { public float X, Y, T0, Life, L, Seed; }

        private readonly uint[] _c, _pt, _ht;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<Petal> _petals = new List<Petal>();
        private readonly List<Fly> _flying = new List<Fly>();
        private readonly List<Glyph> _glyphs = new List<Glyph>();
        private float _t;
        private bool _popped, _sprouted;

        public PxHealingBloom() : this(null, null, null, 4) { }

        public PxHealingBloom(uint[] palette, uint[] petal, uint[] heart, int seed)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0c1a10"), PxColor.Hex("#173a1a"), PxColor.Hex("#24582a"), PxColor.Hex("#357a34"),
                PxColor.Hex("#52a03e"), PxColor.Hex("#86c84e"), PxColor.Hex("#c4ec7a"), PxColor.Hex("#f4ffd0")
            }, 8);
            _pt = PxColor.Fit(petal ?? new[]
            {
                PxColor.Hex("#4a1a3a"), PxColor.Hex("#a8406e"), PxColor.Hex("#ec8ab0"), PxColor.Hex("#ffd8e8")
            }, 4);
            _ht = PxColor.Fit(heart ?? new[]
            {
                PxColor.Hex("#a8641a"), PxColor.Hex("#f0b42e"), PxColor.Hex("#ffe680"), PxColor.Hex("#fffbe0")
            }, 4);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _ht[3], _ht[2], _ht[1], _ht[0] });
            _lights = new PxLights();
            for (int i = 0; i < NPET; i++)
                _petals.Add(new Petal { Az = (i / (float)NPET) * PxMath.TAU + 0.3f, Off = (i * 0.7f) % 1f, At = LIFT + ((i * 0.37f) % 1f) * 0.55f });
        }

        private float Grow() => PxMath.OutCubic(PxMath.Clamp(_t / STEM)) * (1f - PxMath.InCubic(PxMath.Clamp((_t - WILT) / 0.6f)));
        private float Sway() => (float)Math.Sin(_t * 2.6f) * 1.4f * PxMath.Smooth(0.2f, 0.6f, _t);
        private float[][] Stem()
        {
            var g = Grow(); var pts = new List<float[]>();
            for (int i = 0; i <= 12; i++)
            {
                float s = i / 12f;
                pts.Add(new[] { (float)Math.Sin(s * 3.2f) * 2.2f * s + Sway() * s * s, (1f - g) * H * 1.1f - s * H });
            }
            return pts.ToArray();
        }
        private float Open() => PxMath.OutBack(PxMath.Clamp((_t - BUD) / (OPEN - BUD)), 1.4f);

        private void Cross(PxPainter p, float x, float y, float L, float a, bool glint)
        {
            int X = (int)Math.Round(x), Y = (int)Math.Round(y);
            bool Ins(int dx, int dy) => (dx == 0 && Math.Abs(dy) <= L) || (dy == 0 && Math.Abs(dx) <= L);
            for (int dy = -(int)L - 1; dy <= (int)L + 1; dy++)
                for (int dx = -(int)L - 1; dx <= (int)L + 1; dx++)
                {
                    if (Ins(dx, dy)) p.Dot(X + dx, Y + dy, glint && dx == 0 && dy == 0 ? PxColor.White : dy < 0 || dx < 0 ? _c[6] : _c[5], a);
                    else if (L > 1 && (Ins(dx - 1, dy) || Ins(dx + 1, dy) || Ins(dx, dy - 1) || Ins(dx, dy + 1))) p.Dot(X + dx, Y + dy, _c[2], a * 0.8f);
                }
            p.Glow(x, y, 5f + L * 2f, _c[6], 0.35f * a);
        }

        private void DrawPetal(PxPainter p, Petal q, float topX, float topY)
        {
            float op = Open(), e = PxMath.Lerp(0.15f, PxMath.PI / 2f - 0.2f, op);
            float dx = (float)Math.Sin(e) * (float)Math.Cos(q.Az), dz = (float)Math.Sin(e) * (float)Math.Sin(q.Az), dy = -(float)Math.Cos(e);
            bool back = dz < 0f;
            float L = PxMath.Lerp(8f, 12f, op), len = L * (float)Math.Sqrt(dx * dx + dy * dy), ang = (float)Math.Atan2(dy, dx), cy = topY - 3f;
            if (len < 1.5f) return;
            PxNatureLib.DrawLeaf(p, topX + dx * L * 0.5f, cy + dy * L * 0.5f, len + 1f, 3f + (1f - Math.Abs(dz)) * 0.8f, ang,
                back ? 0.9f : 0.2f, back ? new[] { _pt[0], _pt[0], _pt[1], _pt[2] } : new[] { _pt[0], _pt[1], _pt[2], _pt[3] });
        }

        public void Update(float dt)
        {
            _t += dt;
            float f = Math.Min(1f, dt * 120f);
            var top = Stem()[12];
            if (!_sprouted)
            {
                _sprouted = true;
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Grit, _rng.Range(-3f, 3f), -1f, _rng.Range(-40f, 40f), -_rng.Range(40f, 100f),
                        _rng.Range(0.5f, 0.8f), _rng.Pick(new[] { _c[2], _c[3] }), 1f);
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Dust, _rng.Range(-3f, 3f), -1f, _rng.Sign() * _rng.Range(10f, 30f), -_rng.Range(4f, 10f),
                        _rng.Range(0.4f, 0.6f), _c[3], _rng.Range(1.5f, 2.5f));
            }
            if (_t > STEM && _t < BUD && _rng.Chance(0.3f * f))
            {
                float a = _rng.Range(0f, PxMath.TAU), d = _rng.Range(14f, 26f), x = top[0] + (float)Math.Cos(a) * d, y = top[1] - 3f + (float)Math.Sin(a) * d * 0.8f;
                _ps.Spawn(PxKind.Streak, x, y, (top[0] - x) * 3.4f, (top[1] - 3f - y) * 3.4f, _rng.Range(0.18f, 0.26f),
                    _rng.Chance(0.5f) ? _ht[2] : _c[6]);
            }
            if (!_popped && _t >= OPEN - 0.12f)
            {
                _popped = true;
                _lights.Add(top[0], top[1] - 3f, 22f, PxColor.White, 0.45f, 0.08f);
                _lights.Add(top[0], top[1] - 3f, 70f, _ht[2], 0.5f, 0.8f);
                for (int i = 0; i < 16; i++)
                {
                    float a = _rng.Range(0f, PxMath.TAU), sp = _rng.Range(40f, 120f);
                    _ps.Spawn(PxKind.Mote, top[0], top[1] - 3f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 20f,
                        _rng.Range(0.4f, 0.8f), _rng.Chance(0.5f) ? _ht[3] : _c[7], 0.7f);
                }
                for (int i = 0; i < 5; i++)
                    _ps.Spawn(PxKind.Star, top[0] + _rng.Range(-10f, 10f), top[1] - _rng.Range(0f, 14f), 0f, -6f,
                        _rng.Range(0.3f, 0.6f), _ht[3], _rng.Range(1f, 2.4f), _rng.Range(0f, 0.3f));
            }
            if (_t > OPEN && _t < WILT && _rng.Chance(0.13f * f))
                _glyphs.Add(new Glyph { X = _rng.Range(-22f, 22f), Y = -_rng.Range(2f, 36f), T0 = _t, Life = Math.Min(_rng.Range(0.7f, 1.1f), Meta.Duration - 0.05f - _t), L = _rng.Chance(0.35f) ? 3f : 2f, Seed = _rng.Next() * 9f });
            if (_t > OPEN - 0.1f && _t < WILT && _rng.Chance(0.35f * f))
                _ps.Spawn(PxKind.Ember, _rng.Range(-20f, 20f), -_rng.Range(0f, 8f), _rng.Range(-6f, 6f), -_rng.Range(25f, 55f),
                    Math.Min(_rng.Range(0.6f, 1.1f), Meta.Duration - 0.05f - _t), _rng.Chance(0.6f) ? _c[6] : _ht[2], _rng.Chance(0.3f) ? 2f : 1f);
            for (int i = _glyphs.Count - 1; i >= 0; i--) if (_t - _glyphs[i].T0 > _glyphs[i].Life) _glyphs.RemoveAt(i);
            foreach (var q in _petals)
                if (!q.Gone && _t >= q.At)
                {
                    q.Gone = true;
                    float e = PxMath.PI / 2f - 0.15f, dx = (float)Math.Sin(e) * (float)Math.Cos(q.Az), L = 10f;
                    var fly = new Fly
                    {
                        X = top[0] + dx * L * 0.6f, Y = top[1] - 3f - (float)Math.Cos(e) * L * 0.6f,
                        VX = dx * 30f + _rng.Range(-10f, 10f), VY = -_rng.Range(25f, 45f),
                        A = (float)Math.Atan2(-(float)Math.Cos(e), dx), Va = _rng.Range(-5f, 5f), Fl = 0f,
                        Vf = _rng.Range(5f, 9f), Life = Math.Min(_rng.Range(0.75f, 1.0f), Meta.Duration - 0.45f - _t)
                    };
                    fly.Max = fly.Life;
                    _flying.Add(fly);
                }
            for (int i = _flying.Count - 1; i >= 0; i--)
            {
                var q = _flying[i];
                q.Life -= dt;
                if (q.Life <= 0f)
                {
                    _ps.Spawn(PxKind.Star, q.X, q.Y, 0f, -8f, Math.Min(0.35f, Meta.Duration - 0.05f - _t), _pt[3], 1.8f);
                    _flying.RemoveAt(i); continue;
                }
                q.VX -= q.VX * 1.5f * dt;
                q.VY -= q.VY * 0.8f * dt + 10f * dt;
                q.X += q.VX * dt + (float)Math.Sin(q.Fl) * 12f * dt;
                q.Y += q.VY * dt;
                q.A += q.Va * dt;
                q.Fl += q.Vf * dt;
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float bloom = PxMath.Smooth(OPEN - 0.15f, OPEN + 0.2f, _t) * (1f - PxMath.Smooth(WILT - 0.2f, WILT + 0.5f, _t));
            var top = Stem()[12];
            for (int h = 0; h < 70; h += 7) p.Glow(0f, -h, 22f, _c[5], 0.12f * bloom * (1f - h / 80f));
            float k = PxMath.Clamp((_t - OPEN + 0.12f) / 0.6f);
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0f, 0.5f, 6f + 30f * PxMath.OutCubic(k), 0.18f, Math.Max(1f, 3f * (1f - k)), 1.1f - k,
                    new[] { _c[3], _c[5], _ht[2], _ht[3] }, g => (float)Math.Sin(g) < 0f);
            float fw = 6f + 16f * PxMath.Smooth(0f, 0.8f, _t);
            for (int x = (int)Math.Floor(-fw); x <= (int)Math.Ceiling(fw); x++)
            {
                float u = Math.Abs(x) / fw, a = (float)Math.Sqrt(1f - u) * PxMath.Smooth(0f, 0.4f, _t) * (1f - PxMath.Smooth(WILT, WILT + 0.6f, _t));
                p.Dot(x, 0, u < 0.3f ? _c[6] : u < 0.65f ? _c[5] : _c[4], a);
                if ((x % 5) == 0) p.Glow(x, 0, 8f, _c[5], 0.2f * a * (1f - u));
            }
            if (_t > BUD - 0.05f) foreach (var q in _petals) if ((float)Math.Sin(q.Az) < 0f && !q.Gone) DrawPetal(p, q, top[0], top[1]);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            var pts = Stem(); var top = pts[12]; float g = Grow();
            if (g > 0.02f)
            {
                for (int i = 1; i < pts.Length; i++)
                {
                    float x0 = pts[i - 1][0], y0 = pts[i - 1][1], x1 = pts[i][0], y1 = pts[i][1];
                    if (y1 > 0f) continue;
                    p.Line(x0, y0, x1, y1, _c[5]);
                    p.Line(x0 + 1f, y0, x1 + 1f, y1, _c[3]);
                }
                var leaves = new[] { new[] { 4f, -1f, 0.1f }, new[] { 7f, 1f, 0.22f } };
                foreach (var lf in leaves)
                {
                    int idx = (int)lf[0]; float sd = lf[1], d = lf[2];
                    float lk = PxMath.OutBack(PxMath.Clamp((_t - d - 0.12f) / 0.3f), 1.6f) * (1f - PxMath.Smooth(WILT, WILT + 0.5f, _t) * 0.4f);
                    float lx = pts[idx][0], ly = pts[idx][1];
                    if (lk <= 0f || ly > -1f) continue;
                    float la = sd < 0 ? -2.6f + 0.4f * (1f - lk) : -0.55f - 0.4f * (1f - lk);
                    PxNatureLib.DrawLeaf(p, lx + (float)Math.Cos(la) * 6f * lk, ly + (float)Math.Sin(la) * 6f * lk, 12f * lk, 3.4f, la, 0.25f,
                        new[] { _c[1], _c[3], _c[5], _c[6] });
                }
                if (_t > STEM - 0.1f && _t < OPEN - 0.1f)
                {
                    float b = PxMath.Clamp((_t - STEM + 0.1f) / (BUD - STEM)), w = 2f + 2.5f * b, h = 3.5f + 5f * b;
                    p.Ellipse(top[0], top[1] - h * 0.6f, w, h, (ang, a) => (float)Math.Cos(ang) < -0.2f ? _pt[2] : a > 0.7f ? _pt[0] : _pt[1]);
                    p.Glow(top[0], top[1] - h * 0.6f, 8f + 8f * b, _ht[2], 0.25f * b);
                }
            }
            foreach (var q in _petals) if ((float)Math.Sin(q.Az) >= 0f && !q.Gone && _t > BUD - 0.05f) DrawPetal(p, q, top[0], top[1]);
            if (_t > OPEN - 0.12f && _t < WILT + 0.3f)
            {
                float pulse = 0.85f + 0.15f * (float)Math.Sin(_t * 9f), k = 1f - PxMath.Smooth(WILT - 0.3f, WILT + 0.3f, _t), cy = top[1] - 4f;
                p.Circle(top[0], cy, 3.3f * k, _ht[1]);
                p.Circle(top[0] - 0.5f, cy - 0.5f, 2.2f * k, _ht[2]);
                p.Px(top[0] - 1, cy - 1, _ht[3]);
                p.Glow(top[0], cy, 16f * pulse, _ht[2], 0.5f * k);
                p.Glow(top[0], cy, 34f, _c[5], 0.2f * k);
            }
            float e = _t - OPEN + 0.12f;
            if (e > 0f && e < 0.16f) PxSim.Sparkle(p, top[0], top[1] - 3f, 10f * (1f - e / 0.16f), _ht[3], _ht[2], 0.6f);
            foreach (var q in _flying)
                PxNatureLib.DrawLeaf(p, q.X, q.Y, 6f, 2.2f, q.A, q.Fl, new[] { _pt[0], _pt[1], _pt[2], _pt[3] }, Math.Min(1f, q.Life / 0.3f));
            foreach (var q in _glyphs)
            {
                float k = (_t - q.T0) / q.Life;
                Cross(p, q.X + (float)Math.Sin(k * 5f + q.Seed) * 2f, q.Y - k * 24f, q.L, (float)Math.Sin(PxMath.PI * k), (float)Math.Sin(k * 14f + q.Seed) > 0.8f);
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
