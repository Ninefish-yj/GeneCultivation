using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 砸地（上游 impacts/ground-slam，逐函数移植）：地面先闪一下再裂开，两道月牙冲击沿地跑出去，
    /// 尘浪与一根高尘柱立起来，石头炸开、弹跳、落定，裂纹热得发亮再冷掉。3.2s。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGroundSlam : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("ground-slam", "砸地", 288, 208, 144, 164, 3.2f, 30, "ground");

        private const float Wave = 0.6f;

        private struct Ember
        {
            public float X, Y, D, Life, Ph;
        }

        private readonly uint[] _c;
        private readonly PxStone _st;
        private readonly float _reach;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly List<PxCrack> _cracks;
        private readonly List<Ember> _embers = new List<Ember>();
        private readonly PxSpike[] _burst;
        private readonly uint _dustLit;
        private readonly uint[] _hot;
        private readonly PxMath.Rng _r;
        private readonly float[] _acc = new float[2];
        private float _t;

        public PxGroundSlam(uint[] palette = null, uint stone = 0u, float reach = 104f, int seed = 5)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#2a1712"), PxColor.Hex("#5e2c1c"), PxColor.Hex("#a4502a"), PxColor.Hex("#e8893a"),
                PxColor.Hex("#ffc764"), PxColor.Hex("#fff0b4"), PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 7);
            _st = PxStone.From(stone != 0u ? stone : PxColor.Hex("#4a3f69"));
            _reach = reach;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _c[6], _c[5], _c[4], _c[3] });
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();
            _hot = new[] { PxColor.White, _c[5], _c[4], _c[3] };
            _dustLit = PxColor.Mix(_st.Dust, PxColor.White, 0.2f);
            _cracks = PxImpactsLib.MakeCracks(_r, 10, 22f, 58f, 0.55f, 22f, 0.7f, 2f, 9f);

            // 贴地的半颗星：沿地长射线，向上短射线
            _burst = new[]
            {
                new PxSpike { A = -0.07f, Len = _r.Range(34f, 40f), W = 1.9f },
                new PxSpike { A = (float)Math.PI + 0.07f, Len = _r.Range(34f, 40f), W = 1.9f },
                new PxSpike { A = -0.42f + _r.Range(-0.08f, 0.08f), Len = _r.Range(15f, 20f), W = 1.5f },
                new PxSpike { A = -(float)Math.PI + 0.42f + _r.Range(-0.08f, 0.08f), Len = _r.Range(15f, 20f), W = 1.5f },
                new PxSpike { A = -(float)Math.PI / 2f + _r.Range(-0.15f, 0.15f), Len = _r.Range(18f, 24f), W = 1.7f },
                new PxSpike { A = -1.05f + _r.Range(-0.1f, 0.1f), Len = _r.Range(10f, 14f), W = 1.2f },
                new PxSpike { A = -(float)Math.PI + 1.05f + _r.Range(-0.1f, 0.1f), Len = _r.Range(10f, 14f), W = 1.2f }
            };

            // 卡在裂纹里的余烬
            foreach (var c in _cracks)
                foreach (var pt in c.Pts)
                    if (pt.D > 3f && pt.D < 32f && _r.Chance(0.25f))
                        _embers.Add(new Ember { X = pt.X, Y = pt.Y, D = pt.D, Life = _r.Range(0.8f, 2.2f), Ph = _r.Range(0f, PxMath.TAU) });

            _lights.Add(0f, -12f, 96f, _c[4], 0.6f, 0.6f);
            _lights.Add(0f, -4f, 50f, PxColor.White, 0.9f, 0.14f);

            for (int i = 0; i < 56; i++)
            {
                bool low = i < 14;
                float s = _r.Sign();
                float a = low ? (s > 0f ? -_r.Range(0.04f, 0.6f) : (float)Math.PI + _r.Range(0.04f, 0.6f))
                    : -(float)Math.PI / 2f + _r.Range(-1.15f, 1.15f);
                float sp = low ? _r.Range(150f, 380f) : _r.Range(200f, 500f);
                _ps.Spawn(PxKind.Spark, _r.Range(-4f, 4f), -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    low ? _r.Range(0.2f, 0.5f) : _r.Range(0.25f, 0.65f), PxColor.White, 1f, low ? 0f : _r.Range(0f, 0.05f));
            }

            for (int i = 0; i < 20; i++)
            {
                float s = i < 3 ? 4f : _r.Int(1, 3);
                float a = -(float)Math.PI / 2f + _r.Range(-0.5f, 0.5f);
                float sp = s > 3f ? _r.Range(110f, 190f) : _r.Range(170f, 380f) * (s > 2f ? 0.8f : 1f);
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Chunk, X = _r.Range(-7f, 7f), Y = -2f, VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp,
                    G = 1f, Drag = 0.4f, Bounce = 0.38f, Life = _r.Range(1.9f, 2.7f), A = _r.Range(0f, PxMath.TAU),
                    VA = _r.Range(-14f, 14f), S = s, Pts = PxImpactsLib.RockShape(_r)
                });
            }

            for (int i = 0; i < 110; i++)
            {
                float u = _r.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.65f;
                float sp = _r.Range(110f, 380f) * (1f - 0.35f * Math.Abs(u));
                _ps.Spawn(PxKind.Grit, u * 6f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    _r.Range(1f, 2.2f), _r.Pick(new[] { _st.Light, _st.Body, _st.Body, _st.Shade, _st.Shade, _st.Lip }),
                    _r.Chance(0.35f) ? 2f : 1f);
            }

            // 尘柱：中间一柱往上冲、顶上散开，脚下压一层厚的
            for (int i = 0; i < 28; i++)
            {
                bool core = i < 14;
                float s = _r.Sign();
                _ps.Spawn(PxKind.Smoke, core ? _r.Range(-5f, 5f) : s * _r.Range(4f, 12f), -_r.Range(2f, 10f),
                    core ? _r.Range(-12f, 12f) : s * _r.Range(14f, 38f),
                    -_r.Range(50f, 130f) * (core ? 1f : _r.Range(0.3f, 0.6f)),
                    _r.Range(1.9f, 2.7f), _r.Chance(0.35f) ? _dustLit : _st.Dust,
                    core ? _r.Range(4.5f, 9f) : _r.Range(4f, 7.5f), _r.Range(0.02f, 0.22f), PxFlag.Big);
            }
            for (int i = 0; i < 10; i++)
            {
                float s = _r.Sign();
                _ps.Spawn(PxKind.Smoke, s * _r.Range(2f, 14f), -_r.Range(2f, 6f), s * _r.Range(20f, 70f), -_r.Range(4f, 20f),
                    _r.Range(1.4f, 2.3f), _st.Dust, _r.Range(6f, 9f), _r.Range(0f, 0.08f), PxFlag.Big);
            }
            for (int i = 0; i < 26; i++)
                _ps.Spawn(PxKind.Flake, _r.Range(-22f, 22f), -_r.Range(14f, 80f), _r.Range(-12f, 12f), _r.Range(-10f, 4f),
                    _r.Range(1.2f, 2f), _r.Chance(0.5f) ? _st.Lip : _dustLit, _r.Range(0.5f, 1.2f), _r.Range(0.25f, 1f));

            _acc[0] = _r.Next();
            _acc[1] = _r.Next();
        }

        private float Front(float t)
        {
            return 7f + (_reach - 7f) * PxMath.OutCubic(PxMath.Clamp((t - 0.015f) / Wave));
        }

        private static float Heat(float t)
        {
            return (float)Math.Pow(PxMath.Clamp(1f - t / 0.8f), 1.4);
        }

        private static void Crest(float u, out float h, out float w)
        {
            h = 6f + 28f * (float)Math.Pow(1f - u, 0.75);
            w = 1.5f + 5f * (float)Math.Pow(1f - u, 0.9);
        }

        /// <summary>坑：地面边缘塌成浅碟，底还热着发亮，两侧唇翘起。</summary>
        private static void Crater(PxPainter p, PxStone st, float hot, uint[] c, float k)
        {
            for (int x = -12; x <= 11; x++)
            {
                float q = Math.Abs(x + 0.5f) / 12f;
                int dep = (int)Math.Round(2.6f * (1f - q * q));
                if (q < 0.84f)
                {
                    for (int y = 0; y < dep; y++) p.Dot(x, y, PxImpactsLib.Soot, k);
                    p.Dot(x, dep, hot > 0.5f ? c[5] : hot > 0.2f ? c[4] : st.Lip, k);
                }
                else
                {
                    p.Dot(x, -1f, q > 0.93f ? st.Light : st.Lip, k);
                    if (q < 0.9f) p.Dot(x, -2f, st.Light, k * 0.8f);
                }
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            float u = PxMath.Clamp((_t - 0.015f) / Wave);
            if (u > 0f && u < 1f)
            {
                float fr = Front(_t);
                float h, w;
                Crest(u, out h, out w);
                for (int k = 0; k < 2; k++)
                {
                    float s = k == 1 ? 1f : -1f;
                    for (_acc[k] += dt * 120f * (1f - u * 0.7f); _acc[k] > 1f; _acc[k] -= 1f)
                    {
                        _ps.Spawn(PxKind.Smoke, s * (fr - _r.Range(1f, 7f)), -_r.Range(0.5f, 3f),
                            s * _r.Range(15f, 70f) * (1f - u), -_r.Range(2f, 12f), _r.Range(1f, 2.1f),
                            _r.Chance(0.3f) ? _dustLit : _st.Dust, _r.Range(2.5f, 6.5f) * (1f - 0.4f * u), 0f, PxFlag.Big);
                        if (_r.Chance(0.5f))
                            _ps.Spawn(PxKind.Dust, s * (fr - _r.Range(0f, 3f)), -_r.Range(0.3f, 0.9f) * h,
                                s * _r.Range(-15f, 25f), -_r.Range(8f, 35f), _r.Range(0.3f, 0.6f),
                                _r.Chance(0.5f) ? _dustLit : _st.Dust, _r.Range(1.2f, 2.4f));
                        if (_r.Chance(0.4f))
                            _ps.Spawn(PxKind.Grit, s * fr, -1f, s * _r.Range(10f, 60f), -_r.Range(40f, 140f) * (1f - u),
                                _r.Range(0.5f, 1f), _r.Pick(new[] { _st.Light, _st.Body, _st.Lip }), 1f);
                        if (u < 0.45f && _r.Chance(0.2f))
                            _ps.Spawn(PxKind.Spark, s * fr, -1f, s * _r.Range(60f, 200f), -_r.Range(30f, 160f), _r.Range(0.12f, 0.3f));
                    }
                }
            }

            foreach (var b in _bits.List) b.PrevVy = b.VY;
            _bits.Update(dt);
            foreach (var b in _bits.List)
                if (b.PrevVy > 70f && b.VY <= 0f)
                {
                    int n = b.PrevVy > 200f ? 3 : 2;
                    for (int i = 0; i < n; i++)
                        _ps.Spawn(PxKind.Dust, b.X + _r.Range(-1.5f, 1.5f), -0.5f, _r.Sign() * _r.Range(8f, 35f), -_r.Range(2f, 16f),
                            _r.Range(0.3f, 0.65f), _st.Dust, _r.Range(1.3f, 2.4f) * (0.7f + b.S * 0.25f));
                    b.PrevVy = 0f;
                }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        private void Ring(PxPainter p, bool back)
        {
            float u = PxMath.Clamp((_t - 0.015f) / (Wave + 0.1f));
            if (_t < 0.015f || u >= 0.9f) return;
            uint[] ramp = u < 0.35f ? new[] { _c[3], _c[4], _c[5], _c[6] } : new[] { _st.Body, _st.Light, _c[4], _c[5] };
            PxSim.Band(p, 0f, 0.5f, Front(_t) + 1f, 0.16f, Math.Max(1f, 4f * (float)Math.Pow(1f - u, 0.8f)),
                u < 0.55f ? 1.1f : (0.9f - u) / 0.35f, ramp, g => (((float)Math.Sin(g) < 0f) == back), _t < 0.09f);
        }

        private void Fronts(PxPainter p)
        {
            float u = PxMath.Clamp((_t - 0.03f) / (Wave + 0.16f));
            if (_t < 0.03f || u >= 1f) return;
            float fr = Front(_t), h, w;
            Crest(u, out h, out w);
            float k = u < 0.7f ? 1f : (1f - u) / 0.3f;
            uint[][] sets =
            {
                new[] { PxColor.White, _c[6], _c[5] },
                new[] { _c[6], _c[5], _c[4] },
                new[] { _c[5], _c[4], _st.Lip },
                new[] { _st.Lip, _st.Light, _st.Dust }
            };
            uint[] cols = u < 0.14f ? sets[0] : u < 0.34f ? sets[1] : u < 0.55f ? sets[2] : sets[3];
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                PxImpactsLib.FrontCrescent(p, s * fr, s, h, w, cols, k);
                p.Glow(s * fr, -h * 0.3f, 8f + h * 0.7f, _c[4], 0.5f * (1f - u) * k);
            }
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(Meta.Duration - 0.9f, Meta.Duration - 0.15f, _t);
            float H = Heat(_t);
            if (_t > 0.02f) Crater(p, _st, H, _c, fade);
            PxImpactsLib.DrawCracks(p, _cracks, c => c.Len * PxMath.OutCubic(PxMath.Clamp((_t - c.T0) / 0.1f)),
                d => H * PxMath.Clamp(1.2f - d / 40f), _hot, PxImpactsLib.Soot, _st.Light, fade);
            foreach (var e in _embers)
            {
                float k = 1f - (_t - 0.1f) / e.Life;
                if (_t < 0.1f || k <= 0f) continue;
                float f = 0.6f + 0.4f * (float)Math.Sin(_t * 23f + e.Ph);
                p.Px(e.X, e.Y, k * f > 0.55f ? _c[5] : k * f > 0.25f ? _c[4] : _c[3]);
                p.Glow(e.X, e.Y, 4f, _c[4], 0.35f * k * f);
            }
            Ring(p, true);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Ring(p, false);
            Fronts(p);
            foreach (var b in _bits.List) PxImpactsLib.Rock(p, b, _st);
            _ps.Draw(p, "front");

            if (_t < 0.035f)
            {
                p.Ellipse(0f, 0f, 30f, 4.5f, d => d > 0.8f ? _c[4] : d > 0.5f ? _c[6] : PxColor.White);
                PxImpactsLib.Star(p, 0f, -1f, new List<PxSpike>(_burst), 1f, 1f,
                    new[] { _c[4], _c[6], PxColor.White, PxColor.White });
            }
            else if (_t < 0.07f)
                PxImpactsLib.Star(p, 0f, -1f, new List<PxSpike>(_burst), 1.25f, 0.5f,
                    new[] { _c[3], _c[5], _c[6], PxColor.White });

            if (_t < 0.14f) p.GlowLine(-80f, 0f, 80f, 0f, 10f, _c[5], 0.55f * (1f - _t / 0.14f));
            float H = Heat(_t);
            if (H > 0f) p.Glow(0f, 1f, 46f, _c[4], 0.35f * H);
            _lights.Draw(p);
        }
    }
}
