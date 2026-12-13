using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水花溅落（上游 water/splash.js 的移植）：石块坠入静水，白色命中点、皇冠 tearing 成水珠
    /// 弧形甩出，落地成环，回弹水柱，泡沫与飘雾。176×100、原点 (88,78)、时长 2.5s 一次性。
    /// 纯特效版本：无角色锚定层。水滴配方（带尾甩珠、落地甩冠）改编自 Sprite Fusion 开源血液特效
    /// （MIT，© 2026 Hugo Duprez）。移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSplash : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("splash", "水花溅落",
            176, 100, 88, 78, 2.5f, 30, "ground");

        private const float SY = 0.22f, HIT = 0.16f, G = 820f, FINGERS = 12f, JET = 0.3f, TEAR = 0.11f;

        private readonly uint[] _c;
        private readonly uint[] _st;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxWaterLib.Ripples _rings;
        private readonly PxWaterLib.Drops _drops;
        private readonly PxWaterLib.Mist _mist;
        private readonly List<Plink> _plinks = new List<Plink>();
        private readonly List<Bubble> _bubbles = new List<Bubble>();
        private readonly Finger[] _spikes;
        private readonly HashSet<string> _done = new HashSet<string>();
        private readonly float _phi;
        private readonly int _seed;
        private float _t;

        private sealed class Plink { public float X, Y, S, Age; }
        private sealed class Bubble { public float X, Z, T0, R; public bool Popped; }
        private sealed class Finger { public float A, L; }
        private sealed class Cell { public int X, Y; public uint C; public float A; public int Rank; }

        public PxSplash() : this(null, true, 3) { }

        public PxSplash(uint[] palette, bool stone, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _st = PxWaterLib.RockRamp();
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _phi = _r.Range(0f, (float)Math.PI * 2f);
            _ps = new PxParticles(seed, null, null);
            _lights = new PxLights();
            _rings = new PxWaterLib.Ripples { Sy = SY };
            _mist = new PxWaterLib.Mist();
            _drops = new PxWaterLib.Drops { Sy = SY, G = G };
            _drops.OnLand = OnLand;
            _spikes = new Finger[(int)FINGERS];
            for (int k = 0; k < (int)FINGERS; k++)
                _spikes[k] = new Finger { A = ((k * (float)Math.PI * 2f) / FINGERS + _phi) % (float)Math.PI * 2f, L = _r.Range(0.2f, 0.36f) };
            Stone = stone;
        }

        public bool Stone { get; }

        private static float Height(float u) =>
            19f * PxMath.OutCubic(PxMath.Clamp(u / 0.09f)) * (1f - PxMath.InQuad(PxMath.Clamp((u - 0.12f) / 0.3f)));
        private static float Foot(float u) => 3f + 7.5f * PxMath.OutCubic(PxMath.Clamp(u / 0.45f));
        private static float Lip(float u) => Foot(u) + Height(u) * 0.42f + 3f * PxMath.OutCubic(PxMath.Clamp(u / 0.25f));
        private static float JetH(float u) =>
            26f * (PxMath.OutCubic(PxMath.Clamp(u / 0.12f)) - PxMath.InQuad(PxMath.Clamp((u - 0.15f) / 0.28f)));

        private bool Once(string key, float at)
        {
            if (!_done.Contains(key) && _t >= at) { _done.Add(key); return true; }
            return false;
        }

        private void OnLand(PxWaterLib.Drop d)
        {
            _rings.Add(d.X, d.Z, 0.6f, 2f + d.S * 1.8f, 0.34f + d.S * 0.1f, n: 1, k: 0.95f, hot: 0.06f);
            _plinks.Add(new Plink { X = d.X, Y = d.Z * SY, S = d.S, Age = 0f });
            if (d.S > 1 && !d.Small)
                for (int i = 0; i < (int)d.S; i++)
                {
                    float a = _r.Range(0f, (float)Math.PI * 2f), v = _r.Range(10f, 34f);
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = d.X, Z = d.Z, H = 0.5f, VX = (float)Math.Cos(a) * v, VZ = (float)Math.Sin(a) * v,
                        VH = _r.Range(55f, 110f), S = 1, Small = true, Life = 1f
                    });
                }
        }

        private float Scallop(float a, float h) =>
            h * (0.86f + 0.14f * PxMath.Noise((float)Math.Cos(a) * 2.2f + (float)Math.Sin(a) * 1.3f + _phi * 3f, _seed));

        private void Crown(PxPainter p, bool back)
        {
            float u = _t - HIT, h = Height(u);
            if (u < 0f || h < 0.7f) return;
            float r0 = Foot(u), rt = Lip(u), white = u < 0.045f ? 1f : 0f;
            var cells = new Dictionary<long, Cell>();
            void Put(float x, float y, uint c, float a, int rank)
            {
                int X = (int)Math.Floor(x), Y = (int)Math.Floor(y);
                long key = (Y + 4096) * 8192L + X + 4096;
                Cell cur;
                if (!cells.TryGetValue(key, out cur) || rank > cur.Rank)
                    cells[key] = new Cell { X = X, Y = Y, C = c, A = a, Rank = rank };
            }
            int n = (int)Math.Ceiling(rt * (float)Math.PI * 2f * 1.6f);
            for (int i = 0; i < n; i++)
            {
                float a = (i / (float)n) * (float)Math.PI * 2f, s = (float)Math.Sin(a), c = (float)Math.Cos(a);
                if (s < 0 != back) continue;
                int lane = (int)Math.Floor(((a + _phi) * rt) / 2.2f);
                bool streak = PxMath.Rand(lane, 31) < 0.3f;
                float keep = 1f - PxMath.Clamp((u - 0.13f - 0.14f * PxMath.Rand(lane, 7)) / 0.1f);
                int steps = (int)Math.Ceiling(h * 1.4f) + 2;
                for (int k = 0; k <= steps * keep; k++)
                {
                    float v = k / (float)steps, r = r0 + (rt - r0) * (float)Math.Pow(v, 2.2f);
                    float x = c * r, y = s * r * SY - h * v;
                    if (white > 0f) Put(x, y, PxColor.White, 1f, 3);
                    else if (back) Put(x, y, v > 0.72f ? (streak ? _c[5] : _c[4]) : streak ? _c[3] : _c[2], 1f, 1);
                    else if (Math.Abs(c) > 0.9f) Put(x, y, c < 0 ? (Math.Abs(c) > 0.97f ? PxColor.White : _c[6]) : _c[4], 1f, 2);
                    else if (v < 0.1f) Put(x, y, v < 0.05f ? PxColor.White : _c[6], 1f, 2);
                    else if (streak) Put(x, y, c < -0.2f ? _c[6] : _c[5], 1f, 1);
                    else Put(x, y, c < 0 ? _c[5] : _c[4], 0.22f, 0);
                }
                if (white <= 0f && keep >= 1f)
                {
                    float x = c * rt, y = s * rt * SY - h;
                    Put(x, y, back ? _c[5] : c < 0.45f ? PxColor.White : _c[6], 1f, 3);
                    if (!back && c < 0.2f) Put(x, y + 1f, _c[6], 1f, 2);
                }
            }
            foreach (var q in cells.Values)
            {
                if (q.Rank == 0) p.Blend(q.X, q.Y, q.C, q.A);
                else p.Px(q.X, q.Y, q.C);
            }

            float reach = 1f - PxMath.Smooth(TEAR, TEAR + 0.1f, u);
            foreach (var f in _spikes)
            {
                if (Math.Sin(f.A) < 0 != back || reach <= 0f) continue;
                float H = Scallop(f.A, h), L = h * f.L * reach;
                float x0 = (float)Math.Cos(f.A) * rt, y0 = (float)Math.Sin(f.A) * rt * SY - H;
                float x1 = x0 + (float)Math.Cos(f.A) * L * 0.45f, y1 = y0 - L;
                if (L >= 1f) p.Line(x0, y0, x1, y1, white > 0f ? PxColor.White : back ? _c[4] : _c[6]);
                if (u > 0.04f && u < TEAR) PxWaterLib.Bead(p, x1 - (back ? 0 : 0.5f), y1 - 1f, 0f, -1f, back ? 1 : 2, _c);
                if (!back && Math.Sin(f.A) > 0.3f) p.Glow(x0, y0, 6f, _c[5], 0.22f * reach);
            }
        }

        private void Jet(PxPainter p)
        {
            float u = _t - HIT - JET, h = JetH(u);
            if (u < 0f || h < 0.8f) return;
            float top = -h;
            p.Ellipse(0, 0, 5f, 2.4f, (d, a) => (float)Math.Sin(a) > 0f ? 0u : d < 0.5f ? PxColor.White : (float)Math.Cos(a) < 0f ? _c[6] : _c[5]);
            p.Shade(-3f, top - 2f, 3f, 0f, (x, y, o) =>
            {
                float v = PxMath.Clamp((y - top) / h), w = 1.15f + 1.5f * v * v * v, q = x / w;
                if (Math.Abs(q) > 1f) return;
                o.C = q < -0.5f ? _c[6] : q < 0.3f ? PxColor.White : q < 0.72f ? _c[5] : _c[4];
            });
            if (u < 0.12f)
            {
                p.Circle(0, top - 1f, 1.7f, _c[5]);
                p.Circle(-0.3f, top - 1.3f, 1.1f, _c[6]);
                p.Px(-1, top - 2, PxColor.White);
            }
            p.GlowLine(0, -1, 0, top, 7f, _c[5], 0.3f);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (Once("hit", HIT))
            {
                _lights.Add(0, -6, 52f, _c[5], 0.6f, 0.45f);
                _lights.Add(0, -4, 16f, PxColor.White, 0.5f, 0.08f);
                _rings.Add(0, 0, 8f, 56f, 2.0f, n: 2, gap: 3.4f, k: 1.35f, hot: 0.16f, glint: 1f);
                _rings.Add(0, 0, 5f, 38f, 1.7f, n: 1, k: 0.9f, delay: 0.14f);
                for (int i = 0; i < 20; i++)
                {
                    float a = _r.Range(0f, (float)Math.PI * 2f), v = _r.Range(50f, 125f);
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = (float)Math.Cos(a) * 3f, Z = (float)Math.Sin(a) * 3f, H = _r.Range(1f, 6f),
                        VX = (float)Math.Cos(a) * v, VZ = (float)Math.Sin(a) * v, VH = _r.Range(160f, 270f),
                        S = _r.Chance(0.25f) ? 2 : 1, Delay = _r.Range(0f, 0.04f)
                    });
                }
                for (int i = 0; i < 9; i++)
                {
                    float s = i % 2 != 0 ? 1f : -1f, x = s * _r.Range(4f, 12f);
                    _mist.Add(x, -_r.Range(1f, 7f), s * _r.Range(25f, 70f), -_r.Range(4f, 16f),
                        _r.Range(2.5f, 4f), _r.Range(7f, 11f), _r.Range(0.9f, 1.5f),
                        _r.Chance(0.5f) ? _c[6] : _c[5], _r.Range(0.3f, 0.42f), _r.Range(0f, 0.1f));
                }
            }
            if (Once("spray", HIT + 0.04f))
            {
                for (int i = 0; i < 20; i++)
                {
                    float a = _r.Range(0f, (float)Math.PI * 2f);
                    _ps.Spawn(PxKind.Flake, (float)Math.Cos(a) * 9f, (float)Math.Sin(a) * 9f * SY - _r.Range(6f, 15f),
                        (float)Math.Cos(a) * _r.Range(25f, 90f), -_r.Range(30f, 100f), _r.Range(0.7f, 1.3f),
                        _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.6f, 1.5f));
                }
                for (int i = 0; i < 5; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-13f, 13f), -_r.Range(6f, 20f), 0f, -4f,
                        _r.Range(0.25f, 0.55f), _c[6], _r.Range(1f, 2.4f), _r.Range(0f, 0.15f));
            }
            if (Once("tear", HIT + TEAR))
            {
                float h = Height(TEAR), rt = Lip(TEAR);
                foreach (var f in _spikes)
                {
                    float a = f.A + _r.Range(-0.08f, 0.08f), v = _r.Range(32f, 88f), L = h * f.L;
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = (float)Math.Cos(f.A) * (rt + L * 0.45f), Z = (float)Math.Sin(f.A) * rt, H = h + L + 1f,
                        VX = (float)Math.Cos(a) * v, VZ = (float)Math.Sin(a) * v, VH = _r.Range(90f, 190f),
                        S = _r.Chance(0.3f) ? 3 : 2
                    });
                }
            }

            float u = _t - HIT;
            if (u > 0.13f && u < 0.3f && _r.Chance(0.3f))
            {
                float a = _r.Range(0f, (float)Math.PI * 2f), rt = Lip(u), v = _r.Range(15f, 45f);
                _drops.Add(new PxWaterLib.Drop
                {
                    X = (float)Math.Cos(a) * rt, Z = (float)Math.Sin(a) * rt, H = Scallop(a, Height(u)) * _r.Range(0.6f, 1f),
                    VX = (float)Math.Cos(a) * v, VZ = (float)Math.Sin(a) * v, VH = _r.Range(-10f, 45f), S = _r.Chance(0.3f) ? 2 : 1
                });
            }
            if (Once("fall", HIT + 0.3f))
            {
                for (int i = 0; i < 8; i++)
                {
                    float a = _r.Range(0f, (float)Math.PI * 2f), r = Lip(0.3f), v = _r.Range(15f, 40f);
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = (float)Math.Cos(a) * r, Z = (float)Math.Sin(a) * r, H = _r.Range(3f, 7f),
                        VX = (float)Math.Cos(a) * v, VZ = (float)Math.Sin(a) * v, VH = _r.Range(30f, 80f), S = _r.Chance(0.4f) ? 2 : 1
                    });
                }
            }
            if (Once("bead", HIT + JET + 0.12f))
            {
                _drops.Add(new PxWaterLib.Drop
                { X = 0, Z = 0.2f, H = JetH(0.12f) + 1f, VX = _r.Range(-6f, 6f), VZ = 0f, VH = 55f, S = 3 });
                for (int i = 0; i < 3; i++)
                    _mist.Add(_r.Range(-3f, 3f), -JetH(0.12f) + _r.Range(2f, 8f), _r.Range(-14f, 14f), -_r.Range(4f, 12f),
                        2f, _r.Range(4f, 6f), _r.Range(0.6f, 1f), _c[6], 0.3f);
            }
            if (Once("slump", HIT + JET + 0.38f))
            {
                _rings.Add(0, 0, 3f, 30f, 1.5f, n: 2, gap: 2.6f, k: 0.9f);
                for (int i = 0; i < 4; i++)
                    _mist.Add(_r.Range(-6f, 6f), -_r.Range(1f, 4f), _r.Range(-30f, 30f), -_r.Range(3f, 10f),
                        2.5f, _r.Range(6f, 9f), _r.Range(0.8f, 1.2f), _c[5], 0.28f);
            }
            foreach (var (i, at) in new[] { (0, 0.95f), (1, 1.2f), (2, 1.5f) })
                if (Once("glug" + i, HIT + at))
                    _bubbles.Add(new Bubble { X = _r.Range(-5f, 5f), Z = _r.Range(-6f, 6f), T0 = _t, R = _r.Range(1.3f, 2.3f), Popped = false });
            foreach (var b in _bubbles)
                if (!b.Popped && _t - b.T0 > 0.2f)
                {
                    b.Popped = true;
                    _rings.Add(b.X, b.Z, 1f, 7f, 0.6f, n: 1, k: 0.9f);
                    _plinks.Add(new Plink { X = b.X, Y = b.Z * SY, S = 1, Age = 0f });
                    for (int i = 0; i < 2; i++)
                        _drops.Add(new PxWaterLib.Drop
                        {
                            X = b.X, Z = b.Z, H = 1f, VX = _r.Range(-20f, 20f), VZ = _r.Range(-10f, 10f),
                            VH = _r.Range(50f, 90f), S = 1, Small = true, Life = 1f
                        });
                }

            for (int i = _plinks.Count - 1; i >= 0; i--) if ((_plinks[i].Age += dt) > 0.14f) _plinks.RemoveAt(i);
            _drops.Update(dt);
            _rings.Update(dt);
            _mist.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float u = _t - HIT;
            if (u > 0f && u < 0.26f)
            {
                float r = Foot(u) * 0.85f * (1f - PxMath.Smooth(0.12f, 0.26f, u));
                p.Ellipse(0, 0, r, r * SY + 0.6f, (d, a) => (float)Math.Sin(a) < 0f ? _c[1] : _c[2]);
            }
            _rings.Draw(p, _c, -1);
            Crown(p, true);
            _drops.Draw(p, _c, "back");
        }

        public void Draw(PxPainter p)
        {
            float u = _t - HIT;
            _rings.Draw(p, _c, 1);
            if (u > 0.2f)
            {
                float rx = 4f + 11f * PxMath.OutCubic(PxMath.Clamp((u - 0.2f) / 0.7f));
                float k = PxMath.Smooth(0.2f, 0.32f, u) * (1f - PxMath.Smooth(0.5f, 2.0f, u)) * 0.9f;
                PxWaterLib.Lace(p, 0, 0, rx, rx * SY + 0.5f, k, _c, _t, _seed);
            }
            Crown(p, false);
            Jet(p);

            foreach (var b in _bubbles)
            {
                float g = (_t - b.T0) / 0.2f;
                if (g > 1f) continue;
                float r = b.R * PxMath.OutBack(g), x = b.X, y = b.Z * SY;
                for (float a = (float)Math.PI; a <= (float)Math.PI * 2f + 0.01f; a += 0.5f / Math.Max(1f, r))
                    p.Dot(x + (float)Math.Cos(a) * r, y + (float)Math.Sin(a) * r, _c[6]);
                p.Px(x - r * 0.4f, y - r * 0.6f, PxColor.White);
                p.Glow(x, y - 1, 4f, _c[5], 0.25f);
            }
            foreach (var q in _plinks)
            {
                float k = q.Age / 0.14f;
                if (k < 0.5f) p.Px(q.X, q.Y, PxColor.White);
                if (q.S > 1f) p.Line(q.X, q.Y - 1, q.X, q.Y - 1f - 3f * (1f - k), k < 0.4f ? PxColor.White : _c[6]);
                p.Glow(q.X, q.Y, 4f, _c[5], 0.3f * (1f - k));
            }
            _drops.Draw(p, _c, "front");

            if (u >= 0f && u < 0.07f)
            {
                p.Ellipse(0, 0, 10f, 2.4f, d => d < 0.6f ? PxColor.White : _c[6]);
                PxSim.Sparkle(p, 0, -3, 5f * (1f - u / 0.07f), _c[6], _c[5], 0.5f);
            }
            if (Stone && _t < HIT)
            {
                float v = _t / HIT, y = -70f + 70f * (0.4f * v + 0.6f * v * v);
                p.Line(0, y - 12, 0, y - 3, u => _st[4], w => w * 0.8f);
                PxWaterLib.Pebble(p, 0, y, 2.6f, _st);
            }
            _mist.Draw(p, _c[5]);
            _ps.Draw(p);
            _lights.Draw(p);

            if (u > 0f)
            {
                p.Glow(0, -2, 34f, _c[4], 0.2f * (1f - PxMath.Smooth(0f, 1.6f, u)));
                p.Glow(0, 2, 64f, _c[3], 0.16f * (1f - PxMath.Smooth(0.1f, 2.1f, u)));
            }
        }
    }
}
