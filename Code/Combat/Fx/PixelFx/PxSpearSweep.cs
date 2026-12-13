using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 横扫（上游 melee/spear-sweep.js 的移植）：低位长月牙从腿后绕到身前，风把地面卷出尘 wake 与砂砾。
    /// 216×84、原点 (104, 70)、时长 1.5s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 月牙、拖尾与闪光改编自 Sprite Fusion 的开源斩击；扬尘、砂砾与撞击星改编自其爆炸与撞击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSpearSweep : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("spear-sweep", "横扫",
            216, 84, 104, 70, 1.5f, 30, "ground");

        private readonly uint[] _c;
        private readonly PxMeleeLib.Stone _st;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMeleeLib.Swing _a;
        private readonly float _ex, _ey, _edx, _edy;
        private float _t;
        private float _lastU;
        private bool _done;

        public PxSpearSweep() : this(null, 10) { }

        public PxSpearSweep(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#0f2a2a"), PxColor.Hex("#18504a"), PxColor.Hex("#22806e"),
                PxColor.Hex("#3fb894"), PxColor.Hex("#8fe6c0"), PxColor.Hex("#dcfff0"),
                PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 7);
            _st = PxMeleeLib.StoneFrom(PxColor.Hex("#4a3f69"));
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            _lights = new PxLights();

            _a = new PxMeleeLib.Swing
            {
                Cx = 2f, Cy = -12f, R = 50f, Sy = 0.2f, Rot = -0.04f,
                A0 = (float)Math.PI + 0.55f, Dir = -1, K = 0.19f,
                Span = (float)Math.PI + 0.35f, W = 19f,
                T0 = 0f, Sweep = 0.13f, Hold = 0.05f, Trail = 0.3f, Ramp = _c
            };
            var end = PxMeleeLib.SlashEnd(_a);
            _ex = end.X; _ey = end.Y; _edx = end.Dx; _edy = end.Dy;
        }

        public void Update(float dt)
        {
            _t += dt;
            float U = _a.Span * PxMath.OutExpo(PxMath.Clamp(_t / _a.Sweep));
            for (float u = _lastU; u < U; u += 0.09f)
            {
                var tr = PxMeleeLib.Travel(_a, u);
                bool near = (float)Math.Sin(tr.A) >= 0f;
                float fy = near ? -1f : -3f;
                float sp = _rng.Range(30f, 90f);
                _ps.Spawn(PxKind.Smoke, tr.X, fy - _rng.Range(0f, 2f), tr.Dx * sp, -_rng.Range(4f, 16f),
                    _rng.Range(0.7f, 1.15f), _st.Dust, _rng.Range(3f, 5.5f), _rng.Range(0f, 0.05f));
                if (_rng.Chance(0.6f))
                    _ps.Spawn(PxKind.Grit, tr.X, fy,
                        tr.Dx * _rng.Range(40f, 120f) + _rng.Range(-20f, 20f),
                        -_rng.Range(40f, 130f), _rng.Range(0.6f, 1.0f),
                        _rng.Pick(new[] { _st.Light, _st.Body, _st.Shade }), _rng.Chance(0.3f) ? 2f : 1f);
                if (_rng.Chance(0.35f))
                    _ps.Spawn(PxKind.Mote, tr.X, tr.Y,
                        tr.Dx * _rng.Range(40f, 100f), tr.Dy * 40f - _rng.Range(5f, 20f),
                        _rng.Range(0.2f, 0.4f), _rng.Chance(0.5f) ? _c[4] : _c[5], 0.6f, 0f,
                        near ? PxFlag.None : PxFlag.Back);
            }
            _lastU = U;
            if (!_done && _t >= _a.Sweep)
            {
                _done = true;
                _lights.Add(_ex, _ey - 4f, 50f, _c[3], 0.5f, 0.35f);
                for (int i = 0; i < 8; i++)
                {
                    float a = (float)Math.Atan2(_edy, _edx) + _rng.Range(-0.5f, 0.3f);
                    float sp = _rng.Range(120f, 260f);
                    _ps.Spawn(PxKind.Spark, _ex, _ey, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f,
                        _rng.Range(0.12f, 0.3f));
                }
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Smoke, _ex + _rng.Range(-6f, 4f), -_rng.Range(1f, 4f),
                        _rng.Range(30f, 90f), -_rng.Range(4f, 14f), _rng.Range(0.9f, 1.25f),
                        _st.Dust, _rng.Range(4.5f, 7f), _rng.Range(0f, 0.08f), PxFlag.Big);
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            PxMeleeLib.Slash(p, _a, _t, -1);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            PxMeleeLib.Slash(p, _a, _t, 1);
            float g = _t - _a.Sweep * 0.6f;
            if (g > 0f && g < 0.24f)
                PxSim.Sparkle(p, _ex, _ey,
                    9f * PxMath.OutBack(Math.Min(1f, g / 0.05f)) * (1f - g / 0.24f),
                    _c[5], _c[3], 0.55f);
            if (_t < _a.Sweep + 0.12f)
            {
                var pt = PxMeleeLib.OnSwing(_a, _a.R - 5f,
                    _a.Span * PxMath.OutExpo(PxMath.Clamp(_t / _a.Sweep)));
                p.Glow(pt[0], pt[1], 36f, _c[3], 0.45f * (1f - _t / (_a.Sweep + 0.12f)));
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
