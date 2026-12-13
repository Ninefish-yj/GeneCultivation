using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 小爆炸（上游 src/fx/explosions/small-explosion.js 的移植）：地上炸开一团——白闪与冲击环、
    /// 明火冷却成翻滚的烟柱、火星飞溅、落地续燃的烧块、翻滚的碎石，地上一圈发光的焦痕。
    /// 300×240、原点 (150, 196)、时长 5.4s 一次性；火团→烟、火星、余烬、烧块、砂砾、碎石、焦痕的配方
    /// 改编自 Sprite Fusion 的开源爆炸（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSmallExplosion : IPxEffect
    {
        public const int FrameW = 300;
        public const int FrameH = 240;
        public const int FrameOx = 150;
        public const int FrameOy = 196;
        public const float Duration = 5.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("small-explosion", "爆炸",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] Palette =
        {
            PxColor.Hex("#4a1712"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"),
            PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
        };

        private static readonly uint Warm = PxColor.Rgb(255, 176, 96);

        private struct Ring
        {
            public float X, Y, R0, R1, Life, Max, Thick;
            public uint C;
        }

        private readonly uint[] _f = Palette;
        private readonly uint[] _fr;
        private readonly uint[] _heat;
        private readonly PxStone _st = PxStone.From(PxColor.Hex("#4a3f69"));
        private readonly PxMath.Rng _r = new PxMath.Rng(7);
        private readonly PxParticles _ps;
        private readonly PxBlazes _blazes;
        private readonly PxBits _rocks;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Ring> _rings = new List<Ring>();
        private readonly float _rad = 18f, _power = 0.9f, _y;
        private float _flashLife, _flashMax;
        private float _t;

        public PxSmallExplosion()
        {
            _fr = PxExplosionLib.FireRamp(_f);
            _heat = new uint[_f.Length];
            for (int i = 0; i < _f.Length; i++) _heat[i] = _f[_f.Length - 1 - i];
            _y = -_rad * 0.3f;

            _ps = new PxParticles(7, x => 0f, new[] { _f[6], _f[5], _f[3], _f[2] }, 0u,
                (x, y) => _blazes.Add(x, y - 0.25f, _r.Range(0.9f, 1.5f), _r.Range(0.55f, 0.85f)));
            _blazes = new PxBlazes(_ps);
            _rocks = new PxBits(x => 0f);
            Init();
        }

        private void Init()
        {
            var R = _r;
            float rad = _rad, pow = _power, y = _y;
            _flashLife = _flashMax = 0.06f;
            _rings.Add(new Ring { R0 = rad * 0.45f, R1 = rad * 2.7f, Life = 0.34f, Max = 0.34f, Thick = 3f, C = _f[5] });
            _rings.Add(new Ring { R0 = rad * 0.3f, R1 = rad * 1.6f, Life = 0.22f, Max = 0.22f, Thick = 1.8f, C = _f[3] });
            _lights.Add(0f, y, rad * 3.4f, Warm, 0.6f * pow, 0.7f);
            _lights.Add(0f, y, rad * 1.6f, PxColor.White, 0.6f, 0.08f);
            for (int i = 0; i < 5; i++)
                _ps.Spawn(PxKind.Fire, R.Range(-2.5f, 2.5f), y + R.Range(-2.5f, 2.5f), R.Range(-20f, 20f), R.Range(-40f, -10f),
                    R.Range(0.18f, 0.3f), 0u, R.Range(rad * 0.4f, rad * 0.55f));
            for (int i = 0; i < Math.Round(28 * pow); i++)
            {
                float a = R.Range(0f, PxMath.TAU), d = R.Range(0f, rad * 0.55f), sp = R.Range(40f, 210f) * pow;
                _ps.Spawn(PxKind.Fire, (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.8f - 40f, R.Range(0.55f, 1.15f), 0u,
                    R.Range(rad * 0.22f, rad * 0.46f), 0f, R.Chance(0.45f) ? PxFlag.Smokes | PxFlag.Big : PxFlag.None);
            }
            for (int i = 0; i < 5; i++)
            {
                float a = R.Range(0f, PxMath.TAU), d = R.Range(rad * 0.1f, rad * 0.5f);
                _ps.Spawn(PxKind.Smoke, (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * 30f, (float)Math.Sin(a) * 20f - 30f, R.Range(0.9f, 1.5f),
                    PxColor.Rgb(34, 29, 38), R.Range(rad * 0.15f, rad * 0.26f), R.Range(0.06f, 0.2f), PxFlag.Big);
            }
            for (int i = 0; i < 5; i++)
                _ps.Spawn(PxKind.Fire, R.Range(-rad * 0.25f, rad * 0.25f), y, R.Range(-12f, 12f), R.Range(-180f, -100f),
                    R.Range(0.8f, 1.3f), 0u, R.Range(rad * 0.24f, rad * 0.36f), R.Range(0f, 0.1f),
                    R.Chance(0.6f) ? PxFlag.Smokes | PxFlag.Big : PxFlag.None);
            for (int i = 0; i < Math.Round(10 * pow); i++)
            {
                float a = R.Range(0f, PxMath.TAU), d = R.Range(0f, rad * 0.7f), sp = R.Range(15f, 100f);
                _ps.Spawn(PxKind.Smoke, (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.6f - 35f, R.Range(1.8f, 2.8f), 0u,
                    R.Range(rad * 0.26f, rad * 0.44f), R.Range(0.12f, 0.45f), PxFlag.Big);
            }
            for (int i = 0; i < Math.Round(80 * pow); i++)
            {
                float a = R.Range(0f, PxMath.TAU), sp = R.Range(140f, 380f) * pow;
                _ps.Spawn(PxKind.Spark, 0f, y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 70f, R.Range(0.18f, 0.6f));
            }
            for (int i = 0; i < Math.Round(40 * pow); i++)
            {
                float a = R.Range(0f, PxMath.TAU), sp = R.Range(30f, 150f);
                _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * rad * 0.4f, y + (float)Math.Sin(a) * rad * 0.4f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 75f, R.Range(1.2f, 2.6f), _f[3]);
            }
            for (int i = 0; i < Math.Round(R.Range(9f, 14f) * Math.Max(0f, pow - 0.55f)); i++)
            {
                float a = -(float)Math.PI / 2f + R.Range(-1.35f, 1.35f), sp = R.Range(170f, 330f);
                _ps.Spawn(PxKind.Brand, 0f, y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, R.Range(0.7f, 1.3f));
            }
            for (int i = 0; i < Math.Round(rad * 0.5f); i++)
            {
                float s = R.Sign();
                _ps.Spawn(PxKind.Smoke, s * R.Range(0f, rad * 0.6f), -R.Range(1f, 5f + rad * 0.04f),
                    s * R.Range(3f, 9.5f) * rad, -R.Range(2f, 15f), R.Range(1.1f, 2.0f), _st.Dust,
                    R.Range(4f, 7f) + rad / 6f, R.Range(0f, 0.06f), PxFlag.Big);
            }
            for (int i = 0; i < 26 * Math.Min(1.5f, 1f); i++)
                _rocks.Add(new PxBit
                {
                    Kind = PxBitKind.Chunk, X = R.Range(-0.4f, 0.4f) * rad, Y = -3f,
                    VX = R.Range(-9f, 9f) * rad * 0.25f, VY = -R.Range(7f, 16f) * rad * 0.9f,
                    G = 1f, Drag = 0.4f, Bounce = 0.3f, Life = R.Range(1.8f, 2.6f),
                    A = R.Range(0f, PxMath.TAU), VA = R.Range(-16f, 16f), S = R.Int(1, 3)
                });
            for (int i = 0; i < Math.Round(1.6f * rad * 4f); i++)
            {
                float u = R.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.5f;
                float sp = R.Range(5f, 15f) * rad * (1f - 0.45f * Math.Abs(u));
                _ps.Spawn(PxKind.Grit, u * 0.25f * rad, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    R.Range(1.2f, 2.2f), R.Pick(new[] { _st.Light, _st.Body, _st.Body, _st.Shade }), R.Chance(0.45f) ? 2f : 1f);
            }
            for (int i = 0; i < Math.Round(1.6f * 12f); i++)
                _ps.Spawn(PxKind.Smoke, R.Range(-0.3f, 0.3f) * rad, -R.Range(2f, rad * 0.6f), R.Range(-15f, 15f),
                    -R.Range(60f, 190f) * 1.6f * 0.6f, R.Range(1.6f, 2.6f), _st.Dust,
                    R.Range(5f, 9f) + rad / 7f, R.Range(0f, 0.15f), PxFlag.Big);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_flashLife > 0f) _flashLife -= dt;
            for (int i = _rings.Count - 1; i >= 0; i--)
            {
                var r = _rings[i];
                r.Life -= dt;
                if (r.Life <= 0f) _rings.RemoveAt(i);
                else _rings[i] = r;
            }
            _rocks.Update(dt);
            foreach (var b in _rocks.List)
                if (b.Rest && !_dusted.Contains(b))
                {
                    _dusted.Add(b);
                    for (int i = 0; i < 3; i++)
                        _ps.Spawn(PxKind.Dust, b.X + _r.Range(-1.5f, 1.5f), -0.5f,
                            _r.Sign() * _r.Range(10f, 55f) * 0.6f, -_r.Range(2f, 22f), _r.Range(0.3f, 0.65f),
                            _st.Dust, _r.Range(1.3f, 2.8f));
                }
            _blazes.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        private readonly HashSet<PxBit> _dusted = new HashSet<PxBit>();

        public void DrawBack(PxPainter p)
        {
            PxExplosionLib.Scorch(p, _heat, _t, 22f, 1.2f + _rad / 14f, 1f - PxMath.Smooth(Duration - 1.2f, Duration - 0.2f, _t));
            _ps.Draw(p, "back");
            _blazes.DrawBack(p);
            float k = _t / 0.5f;
            if (k < 1f)
                PxExplosionLib.Band(p, 0f, 0.5f, 80f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, (2f + _rad / 9f) * (1f - k)),
                    1.15f - k, new[] { _st.Body, _st.Light, _f[3], _f[6] }, g => Math.Sin(g) < 0f);
        }

        public void Draw(PxPainter p)
        {
            float k = _t / 0.5f;
            if (k < 1f)
                PxExplosionLib.Band(p, 0f, 0.5f, 80f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, (2f + _rad / 9f) * (1f - k)),
                    1.15f - k, new[] { _st.Body, _st.Light, _f[3], _f[6] }, g => Math.Sin(g) >= 0f);
            foreach (var b in _rocks.List) PxExplosionLib.Rock(p, b, _st, _fr);
            _ps.Draw(p, "front");
            if (_flashLife > 0f)
            {
                float k2 = _flashLife / _flashMax, r = _rad * 1.05f * (0.8f + 0.2f * k2);
                p.Circle(0f, _y, r + 1.2f, _f[2]);
                p.Circle(0f, _y, r, k2 > 0.45f ? _f[6] : _f[5]);
                p.Circle(0f, _y, r * 0.6f, k2 > 0.45f ? PxColor.White : _f[6]);
            }
            foreach (var r in _rings)
            {
                float k2 = r.Life / r.Max, e = 1f - (float)Math.Pow(k2, 3.0);
                PxExplosionLib.Ring(p, 0f, _y, r.R0 + (r.R1 - r.R0) * e, Math.Max(1f, r.Thick * k2 + 0.4f), r.C,
                    Math.Min(1f, k2 * 1.6f));
            }
            _lights.Draw(p);
        }
    }
}
