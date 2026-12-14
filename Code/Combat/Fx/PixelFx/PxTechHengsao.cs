using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨横扫·Molten Sweep（px-tech-hengsao）：一记低矮宽幅的熔橙弧刃从腿后绕到身前横扫过本体，
    /// 弧线刃面发亮、占主帧；沿途崩出暖褐/熔橙小颗粒与甲片碎块，灰烟只作少量碎屑尾迹，不压主体。
    /// 216×84、原点 (104,70)、时长 1.5s 一次性、30fps、地面底。
    /// 宽横扫弧线与沿途碎屑几何复用 <see cref="PxSpearSweep"/>；青绿板全换熔浆暖红橙，
    /// 紫石碎屑换暖褐碎块，烟量压到最少。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechHengsao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-hengsao", "熔骨横扫·Molten Sweep",
            216, 84, 104, 70, 1.5f, 30, "ground");

        private readonly uint[] _c;
        private readonly uint _dust;
        private readonly uint[] _grit;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMeleeLib.Swing _a;
        private readonly float _ex, _ey, _edx, _edy;
        private float _t;
        private float _lastU;
        private bool _done;

        public PxTechHengsao(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#2B0E06"), PxColor.Hex("#6E1F0C"), PxColor.Hex("#B03A12"),
                PxColor.Hex("#E85A1E"), PxColor.Hex("#FF8A3C"), PxColor.Hex("#FFC490"),
                PxColor.Hex("#FFF0DC")
            }, 7);
            _dust = PxColor.Mix(_c[1], _c[6], 0.3f);
            _grit = new[] { _c[2], _c[3], _c[4] };
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            _lights = new PxLights();

            // 低位宽幅横扫：贴近地面的长月牙，从身后绕到身前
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
                // 灰烟压到最少：只在刃口沿途零星飘一点暖褐尾迹
                if (_rng.Chance(0.3f))
                {
                    float sp = _rng.Range(20f, 60f);
                    _ps.Spawn(PxKind.Smoke, tr.X, fy - _rng.Range(0f, 2f), tr.Dx * sp, -_rng.Range(3f, 10f),
                        _rng.Range(0.6f, 0.9f), _dust, _rng.Range(2.2f, 3.6f), _rng.Range(0f, 0.05f));
                }
                // 崩裂碎块：暖褐/熔橙小颗粒，沿刃口抛起
                if (_rng.Chance(0.6f))
                    _ps.Spawn(PxKind.Grit, tr.X, fy,
                        tr.Dx * _rng.Range(40f, 120f) + _rng.Range(-20f, 20f),
                        -_rng.Range(40f, 130f), _rng.Range(0.6f, 1.0f),
                        _rng.Pick(_grit), _rng.Chance(0.3f) ? 2f : 1f);
                // 刃面沿途挑出的暖光余烬点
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
                _lights.Add(_ex, _ey - 4f, 46f, _c[3], 0.5f, 0.35f);
                for (int i = 0; i < 8; i++)
                {
                    float a = (float)Math.Atan2(_edy, _edx) + _rng.Range(-0.5f, 0.3f);
                    float sp = _rng.Range(120f, 260f);
                    _ps.Spawn(PxKind.Spark, _ex, _ey, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f,
                        _rng.Range(0.12f, 0.3f));
                }
                // 收尾只留三小缕薄烟，不堆烟团
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Smoke, _ex + _rng.Range(-6f, 4f), -_rng.Range(1f, 4f),
                        _rng.Range(25f, 60f), -_rng.Range(3f, 10f), _rng.Range(0.7f, 1.0f),
                        _dust, _rng.Range(3.2f, 4.5f), _rng.Range(0f, 0.08f));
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
                    _c[6], _c[3], 0.55f);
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
