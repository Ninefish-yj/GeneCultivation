using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨穿·Molten Pierce（px-tech-ronggu）：一束 streak 从手边扎到一点，端点长四星芒与穿刺环，火星与速度线。
    /// 突刺 streak/端点星芒穿刺环几何、时序、粒子数与速度、帧结构、时长逐字复用 <see cref="PxThrust"/>，只把金板换成深红熔金暖火色。无自绘图元逻辑。
    /// 196×76、原点 (34, 62)、时长 0.75s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 速度线改编自 Sprite Fusion 的突进，星芒改编自其闪光（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechRonggu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-ronggu", "熔骨穿·Molten Pierce",
            196, 76, 34, 62, 0.75f, 30, "ground");

        private const float OUT = 0.07f;
        private const float HOLD = 0.06f;
        private const float PULL = 0.2f;

        private sealed class Streak
        {
            public float Off, X0, T0, Len;
            public int W;
            public bool Hot;
        }

        private sealed class SpeedLine
        {
            public float X, Y, L, V, T;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<Streak> _streaks = new List<Streak>();
        private readonly List<SpeedLine> _lines = new List<SpeedLine>();
        private readonly float _hx, _hy, _tx, _ty;
        private float _t;
        private bool _struck;

        public PxTechRonggu() : this(null, 4) { }

        public PxTechRonggu(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#2B0E06"), PxColor.Hex("#6E1F0C"), PxColor.Hex("#B03A12"),
                PxColor.Hex("#E85A1E"), PxColor.Hex("#FF8A3C"), PxColor.Hex("#FFC490"),
                PxColor.Hex("#FFF0DC")
            };
            _c = PxColor.Fit(pal, 7);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            _lights = new PxLights();

            const float reach = 66f;
            _hx = 9f; _hy = -20f; _tx = _hx + reach; _ty = _hy;

            foreach (var off in new[] { -7f, -4f, -2f, 0f, 2f, 4f, 7f })
            {
                _streaks.Add(new Streak
                {
                    Off = off,
                    X0 = _hx + 1f + _rng.Range(0f, 5f) + Math.Abs(off) * 0.6f,
                    T0 = _rng.Range(0f, 0.02f) + Math.Abs(off) * 0.003f,
                    W = off == 0f ? 2 : 1,
                    Hot = off == 0f,
                    Len = _rng.Range(0.75f, 1f)
                });
            }
        }

        private void LongStar(PxPainter p, float x, float y, float L, float k)
        {
            if (L < 1f) return;
            var arms = new[]
            {
                new[] { 1f, 0f, L }, new[] { -1f, 0f, L * 0.7f },
                new[] { 0f, -1f, L * 0.42f }, new[] { 0f, 1f, L * 0.42f }
            };
            foreach (var arm in arms)
            {
                float dx = arm[0], dy = arm[1], len = arm[2];
                for (float d = 1f; d <= len; d += 0.5f)
                {
                    float u = d / len;
                    uint col = u < 0.3f ? PxColor.White : u < 0.65f ? _c[5] : _c[4];
                    p.Dot(x + dx * d, y + dy * d, col, u < 0.7f ? 1f : 1f - (u - 0.7f) / 0.35f);
                    if (u < 0.25f && len > 6f)
                    {
                        p.Dot(x + dx * d - dy, y + dy * d + dx, _c[5]);
                        p.Dot(x + dx * d + dy, y + dy * d - dx, _c[5]);
                    }
                }
            }
            foreach (var d in new[] { 1f, -1f })
                foreach (var e in new[] { 1f, -1f })
                    for (float dd = 1f; dd <= Math.Min(3f, L * 0.14f); dd++)
                        p.Px(x + d * dd, y + e * dd, dd < 2f ? _c[5] : _c[4]);
            p.Px(x, y, PxColor.White);
            p.Glow(x, y, 6f + L * 1.3f, _c[4], 0.35f * k);
            p.Glow(x, y, 3f + L * 0.4f, PxColor.White, 0.3f * k);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < OUT + 0.08f && _rng.Chance(0.5f))
            {
                float s = _rng.Sign();
                _lines.Add(new SpeedLine
                {
                    X = _hx + _rng.Range(0f, 66f * 0.6f),
                    Y = _hy + s * _rng.Range(7f, 17f),
                    L = _rng.Range(18f, 42f),
                    V = _rng.Range(200f, 340f),
                    T = _t
                });
            }
            for (int i = _lines.Count - 1; i >= 0; i--)
                if (_t - _lines[i].T > 0.24f) _lines.RemoveAt(i);
            foreach (var l in _lines) l.X += l.V * dt;

            if (!_struck && _t >= OUT)
            {
                _struck = true;
                _lights.Add(_tx, _ty, 44f, _c[4], 0.45f, 0.3f);
                _lights.Add(_tx, _ty, 14f, PxColor.White, 0.6f, 0.06f);
                for (int i = 0; i < 12; i++)
                {
                    float a = _rng.Range(-0.55f, 0.45f), sp = _rng.Range(150f, 330f);
                    _ps.Spawn(PxKind.Spark, _tx, _ty, (float)Math.Cos(a) * sp,
                        (float)Math.Sin(a) * sp - 30f, _rng.Range(0.12f, 0.35f));
                }
                for (int i = 0; i < 10; i++)
                {
                    float a = _rng.Range(-0.9f, 0.9f) + (_rng.Chance(0.3f) ? (float)Math.PI : 0f);
                    float sp = _rng.Range(40f, 120f);
                    _ps.Spawn(PxKind.Mote, _tx + _rng.Range(-6f, 2f), _ty + _rng.Range(-2f, 2f),
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _rng.Range(0.25f, 0.5f), _rng.Chance(0.5f) ? _c[5] : _c[4], 0.6f);
                }
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Star, _tx + _rng.Range(-10f, 8f), _ty + _rng.Range(-9f, 9f),
                        0f, -3f, _rng.Range(0.2f, 0.4f), _rng.Chance(0.5f) ? _c[5] : PxColor.White,
                        _rng.Range(1f, 2f), _rng.Range(0.06f, 0.2f));
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            if (_t < 0.05f)
                PxSim.Sparkle(p, _hx + 2f, _hy, 5f * (1f - _t / 0.05f) + 1f, _c[5], _c[3], 0.4f);

            foreach (var l in _lines)
            {
                float k = (_t - l.T) / 0.24f;
                for (float d = 0f; d < l.L * (1f - k * 0.6f); d += 0.5f)
                    p.Dot(l.X - d, l.Y, d < 3f ? PxColor.White : d < l.L * 0.4f ? _c[5] : _c[3],
                        (1f - d / l.L) * (1f - k));
            }

            float pull = PxMath.Smooth(OUT + HOLD, OUT + HOLD + PULL, _t);
            foreach (var s in _streaks)
            {
                float u = PxMath.Clamp((_t - s.T0) / OUT);
                float head = PxMath.OutExpo(u);
                if (u <= 0f || pull >= 1f) continue;
                float y0 = _hy + s.Off;
                float end = s.X0 + (_tx - s.X0) * s.Len;
                float x1 = s.X0 + (end - s.X0) * head;
                float xa = s.X0 + (end - s.X0) * Math.Max(pull, head * 0.35f * (1f - s.Len) * 3f);
                float YAt(float x) => y0 + (_ty - y0) * PxMath.Clamp((x - s.X0) / (_tx - s.X0)) * 0.85f;
                for (float x = xa; x <= x1; x += 0.5f)
                {
                    float v = (x - xa) / Math.Max(1f, x1 - xa);
                    uint col = v > 0.88f ? PxColor.White
                        : s.Hot ? (v > 0.35f ? _c[6] : _c[5])
                        : v > 0.55f ? _c[5] : v > 0.25f ? _c[4] : _c[3];
                    p.Dot(x, YAt(x), col, v < 0.12f ? v / 0.12f : 1f);
                    if (s.W > 1 && v > 0.1f)
                        p.Dot(x, YAt(x) + 1f, v > 0.6f ? _c[5] : _c[3], v < 0.2f ? v / 0.2f : 1f);
                }
            }
            if (_t < OUT + HOLD + PULL)
                p.GlowLine(_hx + (_tx - _hx) * pull, _hy,
                    _hx + (_tx - _hx) * PxMath.OutExpo(PxMath.Clamp(_t / OUT)), _ty, 6f, _c[4],
                    0.22f * (1f - pull));

            float q = _t - OUT;
            if (q >= 0f && q < 0.4f)
            {
                float g = PxMath.OutBack(PxMath.Clamp(q / 0.04f), 2.4f)
                    * (1f - PxMath.Smooth(0.08f, 0.4f, q)) * (1f + 0.12f * (float)Math.Sin(q * 70f));
                LongStar(p, _tx, _ty, 24f * g, 1f - q / 0.4f);
            }
            if (q >= 0f && q < 0.2f)
            {
                float k = q / 0.2f;
                float rx = 2f + 7f * PxMath.OutCubic(k), ry = 4f + 12f * PxMath.OutCubic(k);
                for (float a = 0f; a < PxMath.TAU; a += 0.05f)
                    p.Dot(_tx + 4f + 10f * k + (float)Math.Cos(a) * rx,
                        _ty + (float)Math.Sin(a) * ry, k < 0.3f ? PxColor.White : _c[5], 1.15f - k);
            }
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
