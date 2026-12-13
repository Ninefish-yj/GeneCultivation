using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 地裂（上游 nature/quake.js 的移植）：地面三震，裂缝向两侧撕开、深处透光，板片掀起落回，碎石尘土迸出。
    /// 288×104、原点 (144, 88)、时长 3.1s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 扬尘碎石改编自 Sprite Fusion 的开源爆炸（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxQuake : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("quake", "地裂",
            288, 104, 144, 88, 3.1f, 30, "ground");

        private static readonly float[] Jolts = { 0.06f, 0.5f, 0.92f };
        private const float CLOSE = 2.2f;

        private sealed class Slab { public float X, Y, Vy, A, Va, S, Side; public bool Rest; public float[][] Pts; }
        private sealed class Rift { public float X, D; }

        private readonly uint[] _s, _g;
        private readonly uint _dust, _dust2;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly List<Rift> _rift = new List<Rift>();
        private readonly List<Slab> _slabs = new List<Slab>();
        private readonly float _reach;
        private float _t;
        private int _j;

        public PxQuake() : this(null, null, 118f, 12) { }

        public PxQuake(uint[] palette, uint[] glow, float reach, int seed)
        {
            _s = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0e0c14"), PxColor.Hex("#1a1724"), PxColor.Hex("#211d2d"), PxColor.Hex("#2b2639"),
                PxColor.Hex("#3a3450"), PxColor.Hex("#4a4263"), PxColor.Hex("#6a6088"), PxColor.Hex("#8e86a8")
            }, 8);
            _g = PxColor.Fit(glow ?? new[]
            {
                PxColor.Hex("#4a1a0c"), PxColor.Hex("#a8401a"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffd27a"), PxColor.Hex("#fff4d0")
            }, 5);
            _dust = PxColor.Mix(_s[6], PxColor.Hex("#8c8494"), 0.4f);
            _dust2 = PxColor.Mix(_s[5], PxColor.Hex("#6c6474"), 0.35f);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _g[4], _g[3], _g[2], _g[1] });
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();
            _reach = reach;
            for (float x = -reach; x <= reach; x += _rng.Range(2.5f, 5f)) _rift.Add(new Rift { X = x, D = _rng.Int(0, 2) });
            for (float x = -reach + 8f; x < reach - 6f; x += _rng.Range(12f, 17f))
                _slabs.Add(new Slab
                {
                    X = x + _rng.Range(-2f, 2f), S = _rng.Range(4.5f, 6f), Side = _rng.Sign(), Rest = true,
                    Pts = new[] { new[] { -1f, -0.38f }, new[] { 1f, -0.42f }, new[] { 1.02f, 0.4f }, new[] { -0.98f, 0.38f } }
                });
        }

        private float Open() => PxMath.OutCubic(PxMath.Clamp((_t - Jolts[0]) / 0.45f)) * _reach * (0.55f + 0.45f * PxMath.Smooth(Jolts[1], Jolts[1] + 0.3f, _t));
        private float Gap(float x) => (1f - PxMath.Smooth(CLOSE, CLOSE + 0.5f, _t)) * (1f + 2.6f * (1f - Math.Abs(x) / _reach)) * (0.6f + 0.4f * PxMath.Smooth(Jolts[1], Jolts[2] + 0.2f, _t));
        private float Heat() => PxMath.Smooth(0f, 0.3f, _t) * (1f - PxMath.Smooth(1.4f, CLOSE + 0.3f, _t)) * (0.8f + 0.2f * (float)Math.Sin(_t * 17f));
        private float Shake()
        {
            float s = 0f;
            for (int i = 0; i < Jolts.Length; i++)
            {
                float tj = Jolts[i];
                if (_t > tj) s += (float)Math.Exp(-(_t - tj) * 9f) * (float)Math.Sin((_t - tj) * 80f) * (1.6f - i * 0.3f);
            }
            return s;
        }

        public void Update(float dt)
        {
            _t += dt;
            float f = Math.Min(1f, dt * 120f);
            while (_j < Jolts.Length && _t >= Jolts[_j])
            {
                float k = 1f - _j * 0.2f, L = Open() + 10f;
                _j++;
                _lights.Add(0f, -2f, 60f, _g[2], 0.5f * k, 0.5f);
                _lights.Add(0f, -2f, 26f, PxColor.White, 0.4f * k, 0.07f);
                foreach (var s in _slabs)
                {
                    float d = Math.Abs(s.X) / _reach;
                    if (Math.Abs(s.X) > L || _rng.Chance(0.25f + d * 0.3f)) continue;
                    s.Rest = false; s.Vy = -_rng.Range(70f, 170f) * k * (1f - d * 0.5f); s.Va = s.Side * _rng.Range(3f, 8f);
                }
                int grit = (int)Math.Round(70 * k);
                for (int i = 0; i < grit; i++)
                {
                    float x = _rng.Range(-L, L), a = -(float)Math.PI / 2f + _rng.Range(-0.6f, 0.6f), sp = _rng.Range(40f, 200f) * k;
                    _ps.Spawn(PxKind.Grit, x, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _rng.Range(0.6f, 1.2f),
                        _rng.Pick(new[] { _s[7], _s[6], _s[5], _s[4] }), _rng.Chance(0.35f) ? 2f : 1f);
                }
                int chunk = (int)Math.Round(8 * k);
                for (int i = 0; i < chunk; i++)
                {
                    float x = _rng.Range(-L, L) * 0.8f, a = -(float)Math.PI / 2f + _rng.Range(-0.9f, 0.9f), sp = _rng.Range(100f, 230f) * k;
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk, X = x, Y = -2f, VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp,
                        G = 1f, Drag = 0.5f, Bounce = 0.3f, Life = Math.Min(_rng.Range(1.1f, 1.6f), Meta.Duration - 0.1f - _t),
                        A = _rng.Range(0f, PxMath.TAU), VA = _rng.Range(-14f, 14f), S = _rng.Range(1.6f, 3.2f), Ramp = _s
                    });
                }
                int smoke = (int)Math.Round(14 * k);
                for (int i = 0; i < smoke; i++)
                {
                    float x = _rng.Range(-L, L) * 0.9f;
                    _ps.Spawn(PxKind.Smoke, x, -_rng.Range(1f, 4f), _rng.Range(-40f, 40f), -_rng.Range(15f, 55f) * k,
                        _rng.Range(1f, 1.7f), _rng.Chance(0.5f) ? _dust : _dust2, _rng.Range(4f, 7f) * k, _rng.Range(0f, 0.15f), PxFlag.Big);
                }
                int spark = (int)Math.Round(10 * k);
                for (int i = 0; i < spark; i++)
                {
                    float x = _rng.Range(-L, L) * 0.7f, a = -(float)Math.PI / 2f + _rng.Range(-1f, 1f), sp = _rng.Range(120f, 300f);
                    _ps.Spawn(PxKind.Spark, x, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _rng.Range(0.12f, 0.3f));
                }
            }
            if (_t > Jolts[0] && _t < CLOSE && _rng.Chance(0.3f * f))
            {
                float x = _rng.Range(-1f, 1f) * Open();
                _ps.Spawn(PxKind.Grit, x, -1f, _rng.Range(-20f, 20f), -_rng.Range(20f, 70f), _rng.Range(0.5f, 0.8f), _rng.Pick(new[] { _s[6], _s[5] }), 1f);
                if (_rng.Chance(0.3f)) _ps.Spawn(PxKind.Ember, x, -1f, _rng.Range(-10f, 10f), -_rng.Range(20f, 45f), Math.Min(_rng.Range(0.6f, 1.2f), Meta.Duration - 0.1f - _t), _g[3], 1f);
                if (_rng.Chance(0.25f)) _ps.Spawn(PxKind.Dust, x, -1f, _rng.Range(-15f, 15f), -_rng.Range(4f, 14f), _rng.Range(0.5f, 0.8f), _dust2, _rng.Range(2f, 3.5f));
            }
            foreach (var s in _slabs)
            {
                if (s.Rest) continue;
                s.Vy += 950f * dt; s.Y += s.Vy * dt; s.A += s.Va * dt;
                if (s.Y >= 0f && s.Vy > 0f)
                {
                    s.Y = 0f;
                    s.A = PxMath.Clamp(s.A, -0.45f, 0.45f);
                    if (s.Vy > 160f) { s.Vy *= -0.25f; s.Va *= -0.4f; }
                    else
                    {
                        s.Rest = true;
                        for (int i = 0; i < 3; i++)
                            _ps.Spawn(PxKind.Dust, s.X + _rng.Range(-5f, 5f), -0.5f, _rng.Sign() * _rng.Range(10f, 40f), -_rng.Range(2f, 12f),
                                _rng.Range(0.4f, 0.7f), _dust2, _rng.Range(1.5f, 3f));
                    }
                }
            }
            _bits.Update(dt);
            foreach (var b in _bits.List)
                if (b.Rest && b.Heat == 0f)
                {
                    b.Heat = 1f;
                    _ps.Spawn(PxKind.Dust, b.X, -0.5f, _rng.Sign() * _rng.Range(8f, 30f), -_rng.Range(2f, 10f),
                        Math.Min(_rng.Range(0.3f, 0.6f), Meta.Duration - 0.1f - _t), _dust2, _rng.Range(1.3f, 2.4f));
                }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float L = Open(), hk = Heat(), jx = Shake(), fade = 1f - PxMath.Smooth(CLOSE + 0.3f, CLOSE + 0.7f, _t);
            if (_t > Jolts[0])
                for (int i = 1; i < _rift.Count; i++)
                {
                    var p0 = _rift[i - 1]; var p1 = _rift[i];
                    if (Math.Abs(p0.X) > L) continue;
                    for (int x = (int)Math.Ceiling(p0.X); x < p1.X; x++)
                    {
                        float u = (x - p0.X) / (p1.X - p0.X), d = (int)Math.Round(p0.D + (p1.D - p0.D) * u), w = Gap(x), X = x + jx;
                        if (w < 0.4f) { p.Dot(X, d, _s[1], fade); continue; }
                        p.Dot(X, d - 1, _s[6], fade);
                        float deep = PxMath.Rand((int)Math.Floor(x / 3f), 41) + (w - 1.5f) * 0.35f;
                        float hot = hk * PxMath.Clamp(deep - 0.35f, 0f, 1f) * 1.6f;
                        for (int y = 0; y < w; y++)
                            p.Dot(X, d + y, y > w / 2 - 1 && hot > 0.25f ? (hot > 0.9f && PxMath.Rand(x, (int)Math.Floor(_t * 12f)) < 0.6f ? _g[3] : _g[2]) : y > w / 2 - 1 && hot > 0.08f ? _g[1] : _s[0], fade);
                        p.Dot(X, d + (int)Math.Ceiling(w), _s[2], fade);
                    }
                    if (i % 3 == 0 && hk > 0f) p.Glow(p1.X + jx, p1.D + 1f, 9f, _g[2], 0.35f * hk * (1f - Math.Abs(p1.X) / (_reach * 1.2f)));
                }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float jx = Shake(), sink = PxMath.Smooth(CLOSE, CLOSE + 0.6f, _t);
            foreach (var s in _slabs)
                if (!(s.Rest && s.A == 0f && s.Y == 0f) && sink < 1f)
                    PxNatureLib.DrawRock(p, s.X + jx, s.Y - 1.5f + sink * 4f, s.S, s.A, s.Pts, _s, 1f - sink);
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
