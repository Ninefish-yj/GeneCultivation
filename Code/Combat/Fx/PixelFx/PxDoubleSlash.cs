using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 十字双斩（上游 melee/double-slash.js 的移植）：一记下劈接一记上挑交叉，X 合拢瞬间两刃闪白，
    /// 交点爆出光与火星，留下一条点状 X 痕。164×108、原点 (44, 92)、时长 0.8s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 月牙、拖尾、闪光与碎屑配方改编自 Sprite Fusion 的开源斩击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDoubleSlash : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("double-slash", "十字双斩",
            164, 108, 44, 92, 0.8f, 30, "ground");

        private const float Up = 0.14f;   // 第二记上挑开始
        private const float R0 = 62f;

        private sealed class Sliver
        {
            public float A, R, V, Arc;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private PxMeleeLib.Swing _down, _up;
        private (float X, float Y, float Dx, float Dy, float A) _endDown, _endUp;
        private readonly List<Sliver> _slivers = new List<Sliver>();
        private readonly float _x = 34f, _y = -23f;
        private float _t;
        private bool _cut1, _cut2, _closed;

        public PxDoubleSlash() : this(null, 6) { }

        public PxDoubleSlash(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#2a0a22"), PxColor.Hex("#5e1238"), PxColor.Hex("#a01f4e"),
                PxColor.Hex("#e0386a"), PxColor.Hex("#ff86a6"), PxColor.Hex("#ffd2dd"),
                PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 7);
            var sparks = new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            };
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, sparks);
            _lights = new PxLights();

            _down = PxMeleeLib.Through(_x, _y, 0.72f, 1, R0, 0.84f, 0.5f, s =>
            {
                s.W = 10f; s.T0 = 0f; s.Sweep = 0.06f; s.Hold = 0.07f; s.Trail = 0.24f;
                s.Ramp = _c; s.Lens = true;
            });
            _up = PxMeleeLib.Through(_x, _y, -0.66f, -1, R0, 0.84f, 0.5f, s =>
            {
                s.W = 11f; s.T0 = Up; s.Sweep = 0.06f; s.Hold = 0.06f; s.Trail = 0.26f;
                s.Ramp = _c; s.Lens = true;
            });
            _endDown = PxMeleeLib.SlashEnd(_down);
            _endUp = PxMeleeLib.SlashEnd(_up);

            foreach (var a in new[] { -2.4f, -1.1f, 0.2f, 1.6f })
                _slivers.Add(new Sliver
                {
                    A = a + _rng.Range(-0.2f, 0.2f),
                    R = _rng.Range(5f, 8f),
                    V = _rng.Range(70f, 120f),
                    Arc = _rng.Range(0.4f, 0.7f)
                });
        }

        private float CloseTime { get { return Up + 0.012f; } }

        public void Update(float dt)
        {
            _t += dt;
            if (!_cut1 && _t >= _down.Sweep)
            {
                _cut1 = true;
                PxMeleeLib.Shavings(_ps, _rng, _down, 10, new[] { _c[4], _c[5] });
                for (int i = 0; i < 6; i++)
                {
                    float a = (float)Math.Atan2(_endDown.Dy, _endDown.Dx) + _rng.Range(-0.5f, 0.5f);
                    float sp = _rng.Range(120f, 300f);
                    _ps.Spawn(PxKind.Spark, _endDown.X, _endDown.Y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _rng.Range(0.12f, 0.3f));
                }
            }
            if (!_closed && _t >= CloseTime)
            {
                _closed = true;
                _lights.Add(_x, _y, 56f, _c[3], 0.45f, 0.4f);
                _lights.Add(_x, _y, 18f, PxColor.White, 0.6f, 0.08f);
                for (int i = 0; i < 18; i++)
                {
                    float a = _rng.Range(-(float)Math.PI, (float)Math.PI) * 0.8f;
                    float sp = _rng.Range(140f, 360f);
                    _ps.Spawn(PxKind.Spark, _x, _y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f,
                        _rng.Range(0.14f, 0.4f));
                }
                for (int i = 0; i < 5; i++)
                    _ps.Spawn(PxKind.Star, _x + _rng.Range(-14f, 14f), _y + _rng.Range(-12f, 12f),
                        0f, -4f, _rng.Range(0.2f, 0.4f),
                        _rng.Chance(0.5f) ? _c[5] : PxColor.White,
                        _rng.Range(1f, 2.2f), _rng.Range(0.05f, 0.2f));
            }
            if (!_cut2 && _t >= Up + _up.Sweep)
            {
                _cut2 = true;
                PxMeleeLib.Shavings(_ps, _rng, _up, 12, new[] { _c[4], _c[5] });
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            // X 合拢的两帧里两刃闪白
            float flash = (_t >= CloseTime && _t < CloseTime + 0.07f) ? 1f : 0f;
            _down.Hot = flash;
            _up.Hot = flash;
            PxMeleeLib.Slash(p, _down, _t);
            PxMeleeLib.Slash(p, _up, _t);

            // 两刃刃口的闪光
            Glint(p, _down, _endDown);
            Glint(p, _up, _endUp);

            // 交点：星芒、碎弧、光
            float q = _t - CloseTime;
            if (q >= 0f && q < 0.26f)
            {
                float k = q / 0.26f;
                PxSim.Flare(p, _x, _y, 22f * (float)Math.Pow(1f - k, 1.4f), 1f - k, _c);
                p.Glow(_x, _y, 34f, _c[4], 0.35f * (1f - k));
            }
            if (q >= 0.03f && q < 0.15f)
            {
                float k = (q - 0.03f) / 0.12f;
                foreach (var sl in _slivers)
                {
                    uint col = k < 0.4f ? _c[6] : k < 0.7f ? _c[5] : _c[4];
                    PxMeleeLib.Sliver(p, _x, _y, sl.A, sl.R + sl.V * (q - 0.03f),
                        sl.Arc * (1f - 0.4f * k), col, 1f - k);
                }
            }

            // 刃口行进时沿途挂光
            foreach (var s in new[] { _down, _up })
            {
                float u = _t - s.T0;
                if (u <= 0f || u >= 0.25f) continue;
                var tmp = s.Clone();
                tmp.Span = s.Span * PxMath.OutExpo(PxMath.Clamp(u / s.Sweep));
                var e = PxMeleeLib.SlashEnd(tmp);
                p.Glow(e.X, e.Y, 40f, _c[3], 0.5f * (1f - u / 0.25f));
            }
            _ps.Draw(p);
            _lights.Draw(p);
        }

        private void Glint(PxPainter p, PxMeleeLib.Swing s, (float X, float Y, float Dx, float Dy, float A) e)
        {
            float g = _t - s.T0 - s.Sweep * 0.6f;
            if (g > 0f && g < 0.2f)
                PxSim.Sparkle(p, e.X, e.Y, 7f * PxMath.OutBack(Math.Min(1f, g / 0.05f)) * (1f - g / 0.2f),
                    _c[5], _c[3], 0.5f);
        }
    }
}
