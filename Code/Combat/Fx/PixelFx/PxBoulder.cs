using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 巨石（上游 nature/boulder.js 的移植）：滚石抛弧右飞、扬尘落石，砸地白闪后碎成翻滚块、砂砾与滚尘。
    /// 264×120、原点 (40, 104)、时长 2.3s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 碎石/撞击配方改编自 Sprite Fusion 的开源石头与爆炸（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBoulder : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("boulder", "巨石",
            264, 120, 40, 104, 2.3f, 30, "ground");

        private const float X0 = 6f, Y0 = -26f, VX = 220f, VY = -170f, G = 860f, RAD = 11f;

        private readonly uint[] _s;
        private readonly uint[] _moss;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly float[][] _shape;
        private readonly float _tHit, _xHit;
        private float _t;
        private bool _thrown, _hit;

        public PxBoulder() : this(null, 11) { }

        public PxBoulder(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#100e12"), PxColor.Hex("#1e1a22"), PxColor.Hex("#302a36"), PxColor.Hex("#463e4c"),
                PxColor.Hex("#5e5464"), PxColor.Hex("#7c7080"), PxColor.Hex("#a0949e"), PxColor.Hex("#cec4c8")
            };
            _s = PxColor.Fit(pal, 8);
            _moss = new[] { PxColor.Hex("#1f3a1e"), PxColor.Hex("#3f7a2c"), PxColor.Hex("#7cb83a") };
            _rng = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d") };
            _ps = new PxParticles(seed, x => 0f, sparks);
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();
            _shape = PxNatureLib.StoneShape(_rng, 8);
            _tHit = (-VY + (float)Math.Sqrt(VY * VY - 2 * G * (Y0 + RAD * 0.8f))) / G;
            _xHit = X0 + VX * _tHit;
        }

        private void Surface(PxPainter p, float x, float y, float r, float a)
        {
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
            (float, float) At(float u, float v) => (x + (u * c - v * s) * r, y + (u * s + v * c) * r);
            var pit = At(0.42f, 0.12f);
            p.Px(pit.Item1, pit.Item2, _s[3]);
            pit = At(-0.3f, 0.38f);
            p.Px(pit.Item1, pit.Item2, _s[3]);
            for (int k = 0; k < 9; k++)
            {
                float g = 3.6f + (k / 8f) * 1.3f, rr = k % 3 == 1 ? 0.78f : 0.92f;
                var pt = At((float)Math.Cos(g) * rr, (float)Math.Sin(g) * rr);
                p.Px(pt.Item1, pt.Item2, _moss[k % 3 == 1 ? 0 : pt.Item2 < y ? 2 : 1]);
            }
        }

        private (float, float) At(float tt) => (X0 + VX * tt, Y0 + VY * tt + 0.5f * G * tt * tt);

        public void Update(float dt)
        {
            _t += dt;
            float f = Math.Min(1f, dt * 120f);
            if (!_thrown)
            {
                _thrown = true;
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Dust, X0 - _rng.Range(0f, 6f), Y0 + _rng.Range(-4f, 4f),
                        -_rng.Range(20f, 70f), _rng.Range(-20f, 20f), _rng.Range(0.4f, 0.7f),
                        PxColor.Mix(_s[6], PxColor.Hex("#9a8f86"), 0.4f), _rng.Range(2.5f, 4.5f));
                _lights.Add(X0, Y0, 30f, PxColor.White, 0.3f, 0.1f);
            }
            if (_t < _tHit)
            {
                var (x, y) = At(_t);
                if (_rng.Chance(0.5f * f))
                    _ps.Spawn(PxKind.Dust, x - _rng.Range(2f, 6f), y + _rng.Range(-4f, 4f),
                        -_rng.Range(10f, 40f), _rng.Range(-10f, 10f), _rng.Range(0.3f, 0.6f),
                        PxColor.Mix(_s[6], PxColor.Hex("#9a8f86"), 0.4f), _rng.Range(2f, 3.5f));
                if (_rng.Chance(0.12f * f))
                    _ps.Spawn(PxKind.Grit, x + _rng.Range(-4f, 4f), y + _rng.Range(-2f, 4f),
                        VX * 0.3f, _rng.Range(-40f, 20f), _rng.Range(0.6f, 0.9f),
                        _rng.Pick(new[] { _s[5], _s[4] }), _rng.Chance(0.3f) ? 2f : 1f);
            }
            if (!_hit && _t >= _tHit)
            {
                _hit = true;
                float x = _xHit, y = -RAD * 0.6f;
                _lights.Add(x, y, 36f, PxColor.White, 0.75f, 0.1f);
                _lights.Add(x, y, 60f, PxColor.Hex("#ffb060"), 0.45f, 0.5f);
                for (int i = 0; i < 9; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.2f, 1.1f), sp = _rng.Range(100f, 240f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk, X = x + _rng.Range(-5f, 5f), Y = y + _rng.Range(-5f, 5f),
                        VX = (float)Math.Cos(a) * sp + 30f, VY = (float)Math.Sin(a) * sp, G = 1f, Drag = 0.7f,
                        Bounce = 0.35f, Life = _rng.Range(1.3f, 1.7f), A = _rng.Range(0f, PxMath.TAU),
                        VA = _rng.Range(-14f, 14f), S = _rng.Range(2.8f, 5.2f), Ramp = _s
                    });
                }
                for (int i = 0; i < 14; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.4f, 1.4f), sp = _rng.Range(120f, 280f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk, X = x + _rng.Range(-4f, 4f), Y = y,
                        VX = (float)Math.Cos(a) * sp + 25f, VY = (float)Math.Sin(a) * sp, G = 1f, Drag = 0.8f,
                        Bounce = 0.3f, Life = _rng.Range(1.1f, 1.5f), A = _rng.Range(0f, PxMath.TAU),
                        VA = _rng.Range(-18f, 18f), S = _rng.Range(1.4f, 2.6f), Ramp = _s
                    });
                }
                for (int i = 0; i < 60; i++)
                {
                    float u = _rng.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 1.1f, sp = _rng.Range(80f, 300f) * (1f - 0.3f * Math.Abs(u));
                    _ps.Spawn(PxKind.Grit, x + u * 6f, -1f, (float)Math.Cos(a) * sp + 30f, (float)Math.Sin(a) * sp,
                        _rng.Range(1f, 1.8f), _rng.Pick(new[] { _s[6], _s[5], _s[4], _s[4], _s[3] }), _rng.Chance(0.4f) ? 2f : 1f);
                }
                for (int i = 0; i < 12; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.3f, 1.3f), sp = _rng.Range(150f, 380f);
                    _ps.Spawn(PxKind.Spark, x, y, (float)Math.Cos(a) * sp + 40f, (float)Math.Sin(a) * sp, _rng.Range(0.15f, 0.4f));
                }
                for (int i = 0; i < 14; i++)
                {
                    float sd = _rng.Sign();
                    _ps.Spawn(PxKind.Smoke, x + sd * _rng.Range(2f, 10f), -_rng.Range(1f, 5f),
                        sd * _rng.Range(40f, 140f) + 10f, -_rng.Range(4f, 20f), _rng.Range(1.1f, 1.8f),
                        _rng.Chance(0.5f) ? PxColor.Mix(_s[6], PxColor.Hex("#8c8494"), 0.4f) : PxColor.Mix(_s[5], PxColor.Hex("#6c6474"), 0.35f),
                        _rng.Range(4.5f, 8f), _rng.Range(0f, 0.05f), PxFlag.Big);
                }
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Smoke, x + _rng.Range(-6f, 6f), -_rng.Range(4f, 14f),
                        _rng.Range(-15f, 25f), -_rng.Range(30f, 80f), _rng.Range(1.2f, 1.8f),
                        PxColor.Mix(_s[6], PxColor.Hex("#8c8494"), 0.4f), _rng.Range(6f, 9f), _rng.Range(0f, 0.1f), PxFlag.Big);
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Star, x + _rng.Range(-8f, 8f), y + _rng.Range(-10f, 4f), 0f, -4f,
                        _rng.Range(0.2f, 0.4f), _s[7], _rng.Range(1f, 2f));
            }
            _bits.Update(dt);
            foreach (var b in _bits.List)
                if (b.Rest && b.Heat == 0f)
                {
                    b.Heat = 1f;
                    for (int i = 0; i < 2; i++)
                        _ps.Spawn(PxKind.Dust, b.X + _rng.Range(-1.5f, 1.5f), -0.5f,
                            _rng.Sign() * _rng.Range(8f, 35f), -_rng.Range(2f, 12f),
                            Math.Min(_rng.Range(0.3f, 0.6f), Meta.Duration - 0.05f - _t),
                            PxColor.Mix(_s[5], PxColor.Hex("#6c6474"), 0.35f), _rng.Range(1.3f, 2.6f));
                }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float e = _t - _tHit;
            if (e > 0f)
            {
                float fade = 1f - PxMath.Smooth(Meta.Duration - 0.6f, Meta.Duration - 0.15f, _t);
                float w = 10f * Math.Min(1f, e / 0.05f);
                for (int x = (int)Math.Floor(-w); x <= (int)Math.Ceiling(w); x++)
                {
                    float d = Math.Abs(x) / w;
                    p.Dot(_xHit + x, 0, d < 0.6f ? _s[0] : _s[1], fade);
                    if (d < 0.5f) p.Dot(_xHit + x, 1, _s[1], fade * 0.8f);
                }
                foreach (var sd in new[] { -1f, 1f })
                    for (int j = 0; j < 4; j++)
                        p.Dot(_xHit + sd * (w + 2f + j * 3f), (j & 1) != 0 ? 1 : 0, _s[1], fade * (1f - j / 4f));
                float k = e / 0.45f;
                if (k < 1f)
                    PxSim.Band(p, _xHit, 0.5f, 46f * PxMath.OutCubic(k), 0.18f, Math.Max(1f, 3f * (1f - k)),
                        1.15f - k, new[] { _s[4], _s[6], PxColor.Hex("#ffd27a"), PxColor.White }, g => (float)Math.Sin(g) < 0f);
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            if (_t < _tHit)
            {
                var (x, y) = At(_t);
                float sp = (float)Math.Sqrt(VX * VX + (VY + G * _t) * (VY + G * _t));
                float ux = VX / sp, uy = (VY + G * _t) / sp;
                for (int i = 0; i < 4; i++)
                {
                    float off = (i - 1.5f) * RAD * 0.55f, nx = -uy * off, ny = ux * off, L = 10f + (i % 2) * 6f;
                    p.Line(x - ux * (RAD + 2f) + nx, y - uy * (RAD + 2f) + ny,
                        x - ux * (RAD + 2f + L) + nx, y - uy * (RAD + 2f + L) + ny,
                        i % 2 != 0 ? _s[5] : _s[6], 0.8f);
                }
                PxNatureLib.DrawRock(p, x, y, RAD, _t * 13f, _shape, _s);
                Surface(p, x, y, RAD * 0.8f, _t * 13f);
                p.Glow(x, y, RAD * 2f, _s[6], 0.12f);
            }
            float e = _t - _tHit;
            if (e >= 0f && e < 0.07f)
            {
                PxNatureLib.DrawRock(p, _xHit, -RAD * 0.8f, RAD, _tHit * 13f, _shape, _s, 1f, true);
                PxSim.Sparkle(p, _xHit, -RAD * 0.6f, 12f * (1f - e / 0.07f), PxColor.White, PxColor.Hex("#ffd27a"), 0.6f);
            }
            if (e >= 0f && e < 0.14f)
            {
                float k = e / 0.14f;
                for (int i = 0; i < 9; i++)
                {
                    float a = -(float)Math.PI + (i / 8f) * (float)Math.PI, r0 = RAD + 4f + 16f * k, r1 = r0 + 8f * (1f - k);
                    p.Line(_xHit + (float)Math.Cos(a) * r0, -RAD * 0.6f + (float)Math.Sin(a) * r0,
                        _xHit + (float)Math.Cos(a) * r1, -RAD * 0.6f + (float)Math.Sin(a) * r1,
                        k < 0.5f ? PxColor.White : _s[6]);
                }
            }
            if (e > 0f)
            {
                float k = e / 0.45f;
                if (k < 1f)
                    PxSim.Band(p, _xHit, 0.5f, 46f * PxMath.OutCubic(k), 0.18f, Math.Max(1f, 3f * (1f - k)),
                        1.15f - k, new[] { _s[4], _s[6], PxColor.Hex("#ffd27a"), PxColor.White }, g => (float)Math.Sin(g) >= 0f);
            }
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
