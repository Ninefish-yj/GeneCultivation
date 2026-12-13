using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 酸液泼溅（上游 nature/acid-splash.js 的移植）：酸团落地爆成杯冠与液滴，在地面蚀出发光冒烟的坑，
    /// 液面下涌、吐亮珠、飘淡汽。184×116、原点 (92, 100)、时长 2.8s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 落地液滴改编自 Sprite Fusion 的开源血滴（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxAcidSplash : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("acid-splash", "酸液泼溅",
            184, 116, 92, 100, 2.8f, 30, "ground");

        private const float HIT = 0.3f, Y0 = -62f, V0 = 60f, SPREAD = 0.4f, DRY = 0.7f, GONE = 2.2f, W = 30f, PIT = 5f;

        private sealed class Spike { public float A, H, R; public bool Shed; }
        private sealed class Stain { public float X, T0, W; }
        private sealed class Wisp { public float X, Y, T0, Life, Rise, Len, Amp, K, Ph, Drift; }
        private sealed class Pop { public float X, Y, T0; }

        private readonly uint[] _c;
        private readonly uint _scorch, _burnt, _steam;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxNatureLib.Drops _drops;
        private readonly PxLights _lights;
        private readonly List<Spike> _spikes = new List<Spike>();
        private readonly List<Stain> _stains = new List<Stain>();
        private readonly List<Wisp> _wisps = new List<Wisp>();
        private readonly List<Pop> _pops = new List<Pop>();
        private readonly float[] _rag;
        private float _t;
        private bool _hit;

        public PxAcidSplash() : this(null, 6) { }

        public PxAcidSplash(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#0e140a"), PxColor.Hex("#1c3010"), PxColor.Hex("#2c5214"), PxColor.Hex("#457e18"),
                PxColor.Hex("#6aae1c"), PxColor.Hex("#a0dc2a"), PxColor.Hex("#dcff6a"), PxColor.Hex("#f8ffd0")
            };
            _c = PxColor.Fit(pal, 8);
            _scorch = PxColor.Mix(_c[0], PxColor.Hex("#140f0c"), 0.6f);
            _burnt = PxColor.Mix(_c[1], PxColor.Hex("#2a1a10"), 0.6f);
            _steam = PxColor.Mix(_c[7], PxColor.Hex("#e8ece6"), 0.75f);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _c[7], _c[6], _c[5], _c[4] });
            _drops = new PxNatureLib.Drops(x => 0f);
            _lights = new PxLights();
            for (int i = 0; i < 13; i++)
                _spikes.Add(new Spike { A = (i / 13f) * PxMath.TAU + _rng.Range(-0.18f, 0.18f), H = _rng.Range(4f, 10f), R = _rng.Range(0.85f, 1.12f) });
            _rag = new float[80];
            for (int i = 0; i < 80; i++) _rag[i] = PxMath.Rand(i, seed, 5) - 0.5f;
        }

        private float Pw() => W * PxMath.OutCubic(PxMath.Clamp((_t - HIT) / SPREAD)) * 1.02f;
        private float PitD() => PIT * PxMath.OutCubic(PxMath.Clamp((_t - HIT) / 1.1f));
        private float Depth(float x)
        {
            float w = Pw(), d = Math.Abs(x) / Math.Max(1f, w);
            if (d >= 1f) return -1f;
            return PitD() * (float)Math.Sqrt(1f - d * d) + _rag[((int)Math.Round(x) + 200) % 80] * 0.9f;
        }
        private float Level() => _t < HIT ? 0f : -1.6f + (PIT + 1.6f) * PxMath.InQuad(PxMath.Smooth(DRY, GONE, _t));
        private float Width()
        {
            float L = Level(), w = Pw();
            return L <= 0f ? w : w * (float)Math.Sqrt(Math.Max(0f, 1f - (L / Math.Max(0.1f, PitD())) * (L / Math.Max(0.1f, PitD()))));
        }
        private float Heat() => PxMath.Smooth(HIT, HIT + 0.3f, _t) * (1f - PxMath.Smooth(GONE - 0.3f, GONE + 0.25f, _t));
        private float GobY() => Y0 + V0 * _t + 0.5f * 950f * _t * _t;
        private float CrownR() => 4f + 11f * PxMath.OutCubic(PxMath.Clamp((_t - HIT) / 0.16f));
        private float CrownH() => 5f * (float)Math.Sin(PxMath.PI * PxMath.Clamp((_t - HIT) / 0.26f));
        private float SpikeK()
        {
            float u = PxMath.Clamp((_t - HIT - 0.015f) / 0.26f);
            return (float)Math.Sin(PxMath.PI * (float)Math.Pow(u, 0.6f));
        }
        private float[] TipOf(Spike s)
        {
            float r = CrownR() * s.R, h = CrownH(), sn = (float)Math.Sin(s.A), sh = s.H * SpikeK();
            float bx = (float)Math.Cos(s.A) * r, by = sn * r * 0.3f - h * (0.75f + 0.25f * Math.Abs(sn));
            return new[] { bx, by, bx + (float)Math.Cos(s.A) * sh * 0.55f, by - sh };
        }
        private void Steam(float x, float y, bool big)
        {
            _wisps.Add(new Wisp
            {
                X = x, Y = y, T0 = _t, Life = Math.Min(_rng.Range(0.5f, 0.9f) * (big ? 1.3f : 1f), Meta.Duration - 0.05f - _t),
                Rise = _rng.Range(22f, 32f), Len = _rng.Range(5f, 10f) * (big ? 1.4f : 1f), Amp = _rng.Range(1f, 2.5f),
                K = _rng.Range(0.35f, 0.6f), Ph = _rng.Range(0f, PxMath.TAU), Drift = _rng.Range(-4f, 4f)
            });
        }

        private void Crown(PxPainter p, bool back)
        {
            if (_t < HIT || _t > HIT + 0.27f) return;
            float r = CrownR(), h = CrownH(), ry = r * 0.3f;
            for (int x = (int)Math.Floor(-r); x <= (int)Math.Ceiling(r); x++)
            {
                float c = (x + 0.5f) / r;
                if (Math.Abs(c) > 1f) continue;
                float e = (float)Math.Sqrt(1f - c * c), yb = (back ? -ry : ry) * e, hh = h * (0.75f + 0.25f * e);
                for (int y = (int)Math.Floor(yb - hh); y <= (int)Math.Round(yb); y++)
                {
                    bool rim = y == (int)Math.Floor(yb - hh);
                    if (rim) p.Px(x, y, back ? _c[5] : c < 0.1f ? _c[7] : _c[6]);
                    else p.Blend(x, y, _c[(c < -0.25f ? 5 : c > 0.45f ? 3 : 4) - (back ? 1 : 0)], back ? 0.55f : 0.7f);
                }
            }
            foreach (var s in _spikes)
            {
                if ((float)Math.Sin(s.A) < 0 != back) continue;
                var tp = TipOf(s);
                p.Line(tp[0], tp[1], tp[2], tp[3], back ? _c[4] : _c[6]);
                p.Line(tp[0] + 1f, tp[1], (tp[0] + tp[2]) / 2f + 0.5f, (tp[1] + tp[3]) / 2f, back ? _c[3] : _c[5]);
                if (!s.Shed) { p.Px(tp[2], tp[3] - 1, back ? _c[5] : _c[7]); p.Px(tp[2] + 1f, tp[3] - 1, _c[5]); }
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            float f = Math.Min(1f, dt * 120f), w = Width();
            if (!_hit && _t >= HIT)
            {
                _hit = true;
                _lights.Add(0f, -4f, 28f, PxColor.White, 0.6f, 0.08f);
                _lights.Add(0f, -10f, 56f, _c[5], 0.5f, 0.6f);
                for (int i = 0; i < 26; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.35f, 1.35f), sp = _rng.Range(60f, 250f);
                    _drops.Add(_rng.Range(-3f, 3f), -2f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _rng.Chance(0.3f) ? 2f : 1f);
                }
                for (int i = 0; i < 10; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.2f, 1.2f), sp = _rng.Range(120f, 260f);
                    _ps.Spawn(PxKind.Spark, 0f, -2f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _rng.Range(0.12f, 0.3f));
                }
                for (int i = 0; i < 5; i++) Steam(_rng.Range(-10f, 10f), -_rng.Range(2f, 6f), true);
            }
            if (_hit)
                foreach (var s in _spikes)
                    if (!s.Shed && _t > HIT + 0.09f)
                    {
                        s.Shed = true;
                        var tp = TipOf(s);
                        _drops.Add(tp[2], tp[3] - 1f, (float)Math.Cos(s.A) * _rng.Range(30f, 80f), -_rng.Range(50f, 130f), _rng.Chance(0.4f) ? 2f : 1f);
                    }
            _drops.Update(dt, (d, g) =>
            {
                if (Math.Abs(d.X) > Pw()) _stains.Add(new Stain { X = d.X, T0 = _t, W = d.S * 0.8f + _rng.Range(0.3f, 1.2f) });
                if (_t < GONE) Steam(d.X, -1f, false);
            });
            float lv = Level(), w2 = Width();
            if (_t > HIT + 0.15f && _t < GONE && w2 > 2f)
            {
                if (_rng.Chance(0.3f * f))
                {
                    float x = _rng.Range(-0.85f, 0.85f) * w2, y = Math.Min(lv, Depth(x)) - 1f;
                    _pops.Add(new Pop { X = x, Y = y, T0 = _t });
                    for (int j = 0; j < _rng.Int(1, 3); j++) _drops.Add(x, Math.Min(y - 1f, -1f), _rng.Range(-40f, 40f), -_rng.Range(50f, 110f), 1f);
                }
                if (_rng.Chance(0.14f * f)) Steam(_rng.Range(-0.9f, 0.9f) * w2, Math.Min(lv, 0f) - 1f, _rng.Chance(0.25f));
            }
            if (_t > GONE - 0.2f && _t < Meta.Duration - 0.5f && _rng.Chance(0.08f * f)) Steam(_rng.Range(-0.7f, 0.7f) * Pw(), 0f, false);
            for (int i = _pops.Count - 1; i >= 0; i--) if (_t - _pops[i].T0 > 0.1f) _pops.RemoveAt(i);
            for (int i = _wisps.Count - 1; i >= 0; i--) if (_t - _wisps[i].T0 > _wisps[i].Life) _wisps.RemoveAt(i);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(Meta.Duration - 0.6f, Meta.Duration - 0.08f, _t), hk = Heat(), w = Pw(), lv = Level();
            foreach (var s in _stains)
            {
                float age = _t - s.T0, k = 1f - PxMath.Smooth(1f, 1.8f, age);
                uint c = age < 0.15f ? _c[7] : age < 0.5f ? _c[6] : age < 0.9f ? _c[4] : _burnt;
                for (int x = (int)Math.Floor(s.X - s.W); x <= (int)Math.Ceiling(s.X + s.W); x++)
                    p.Dot(x, 0, Math.Abs(x - s.X) < s.W * 0.5f ? _scorch : c, k * fade);
                if (age < 0.5f) p.Glow(s.X, -1f, 5f, _c[5], 0.3f * (1f - age / 0.5f));
            }
            Crown(p, true);
            if (_t > HIT && w > 1f)
            {
                for (int x = (int)Math.Floor(-w) - 1; x <= (int)Math.Ceiling(w) + 1; x++)
                {
                    float dp = Depth(x + 0.5f);
                    if (dp < 0f) continue;
                    int bottom = Math.Max(0, (int)Math.Round(dp)), edge = Math.Abs(x + 0.5f) / w > 0.88f ? 1 : 0;
                    for (int y = 0; y <= bottom; y++) p.Dot(x, y, y == bottom ? (hk > 0.5f ? _c[6] : hk > 0.15f ? _c[4] : _burnt) : _scorch, fade);
                    p.Dot(x, bottom + 1, hk > 0.5f ? _c[5] : hk > 0.15f ? _c[3] : _scorch, fade * 0.8f);
                    if (edge != 0) p.Dot(x, -1, hk > 0.4f ? _c[7] : hk > 0.1f ? _c[5] : _burnt, fade);
                }
                foreach (var sd in new[] { -1f, 1f }) p.Glow(sd * w, -1f, 8f, _c[6], 0.45f * hk);
                if (_t < GONE)
                    for (int x = (int)Math.Floor(-w); x <= (int)Math.Ceiling(w); x++)
                    {
                        float dp = Depth(x + 0.5f);
                        if (dp < 0f) continue;
                        float d = Math.Abs(x + 0.5f) / w;
                        int dome = lv < 0 ? (int)Math.Round(lv * (float)Math.Sqrt(Math.Max(0f, 1f - d * d))) : (int)Math.Round(lv);
                        int bottom = (int)Math.Round(dp);
                        if (dome > bottom) continue;
                        float n = PxMath.Noise(x * 0.25f - _t * 2.4f, 3) + PxMath.Noise(x * 0.1f + _t * 1.4f, 5) * 0.6f;
                        for (int y = dome; y <= bottom; y++)
                            p.Px(x, y, y == dome ? (n > 0.7f ? _c[7] : _c[6]) : y == dome + 1 ? (n > 0.2f ? _c[5] : _c[4]) : y >= bottom ? _c[3] : _c[4]);
                    }
                p.Glow(0f, -6f, w * 1.4f + 10f, _c[4], 0.3f * hk * (0.85f + 0.15f * (float)Math.Sin(_t * 9f)));
                p.Glow(0f, 1f, w * 0.9f, _c[6], 0.2f * hk);
            }
            _ps.Draw(p, "back");
        }

        private void DrawWisp(PxPainter p, Wisp q, uint col)
        {
            float age = _t - q.T0, u = age / q.Life;
            if (u < 0f || u >= 1f) return;
            float head = q.Rise * age, tail = Math.Max(0f, head - q.Len), fade = PxMath.Smooth(0f, 0.15f, u) * (1f - PxMath.Smooth(0.4f, 1f, u));
            for (float h = tail; h <= head; h += 0.5f)
            {
                float s = (h - tail) / Math.Max(1f, head - tail), x = q.X + q.Amp * (float)Math.Sin(h * q.K + q.Ph) * (0.2f + s) + q.Drift * age;
                p.Blend(x, q.Y - h, col, fade * (float)Math.Sin(PxMath.PI * s) * 0.42f);
            }
        }

        public void Draw(PxPainter p)
        {
            if (_t < HIT)
            {
                float y = GobY(), v = V0 + 950f * _t, st = 1f + v * 0.0022f, rx = 2.6f / (float)Math.Sqrt(st), ry = 2.8f * st;
                p.Shade(-rx - 1f, y - ry - 4f, rx + 1f, y + ry + 1f, (x, yy, o) =>
                {
                    float dx = x / rx, dy = (yy - y) / ry;
                    bool tail = dy < 0 && Math.Abs(x) < rx * (1f + dy * 0.9f) + 0.4f && dy > -1.7f;
                    float d = dx * dx + dy * dy;
                    if (d > 1.25f && !tail) return;
                    o.C = d > 1f && !tail ? _c[2] : dx < -0.2f && dy < -0.1f ? _c[7] : dy > 0.45f ? _c[4] : _c[5];
                });
                p.Px(-1, y - ry * 0.3f, PxColor.White);
                for (int i = 1; i <= 3; i++) p.Dot(0, y - ry - 2f - i * 4f, _c[5], 1f - i * 0.25f);
                p.Glow(0f, y, 10f, _c[5], 0.45f);
            }
            Crown(p, false);
            float e = _t - HIT;
            if (e >= 0f && e < 0.07f)
            {
                float k = 1f - e / 0.07f;
                p.Ellipse(0f, -2f, 6f + 6f * (1f - k), 2.5f, k > 0.5f ? PxColor.White : _c[7]);
                PxSim.Sparkle(p, 0f, -4f, 8f * k, _c[7], _c[6], 0.6f);
            }
            foreach (var q in _pops)
            {
                float k = (_t - q.T0) / 0.1f;
                p.Px(q.X, q.Y, PxColor.White);
                foreach (var off in new[] { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, -1 } })
                    p.Dot(q.X + off[0] * (1f + k * 2f), q.Y + off[1] * (1f + k * 2f), _c[7], 1f - k);
                p.Glow(q.X, q.Y, 4f, _c[6], 0.4f * (1f - k));
            }
            foreach (var q in _wisps) DrawWisp(p, q, _steam);
            _drops.Draw(p, _c);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
