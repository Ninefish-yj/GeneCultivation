using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚天火沼·Ember Mire（px-tech-huozhao）：落点地面灼裂，一座贴地椭圆火沼翻卷——池内高火舌与
    /// 外圈低舌上下层叠，池面亮斑随噪声涌动占满池心，浮烬漂起后逐片塌落。184×104、原点 (92,86)、
    /// 时长 2.5s、30fps 单发；贴地落点。
    /// 自研贴地焦土火沼造型：间歇泉竖直水柱/雨珠/蒸汽几何不搬，仅借「冒泡→爆开→塌落」三段节奏。
    /// Terrain 火由结算层 ApplyTerrain，本特效不做常驻场域节拍。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechHuozhao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-huozhao", "焚天火沼·Ember Mire",
            184, 104, 92, 86, 2.5f, 30, "ground");

        private const float Sy = 0.28f;
        private const float Charge = 0.30f;
        private const float Spread = 0.50f;
        private const float Fall = 1.70f;
        private const float Gone = 2.50f;
        private const float Rx = 46f;
        private const float Ry = 16f;

        private sealed class Tongue
        {
            public float A, X, Y, T0, Life, H, W, Seed;
            public bool Inner;
        }

        private readonly uint[] _hot;
        private readonly uint _soot = PxColor.Hex("#140D0A");
        private readonly uint _soot2 = PxColor.Hex("#1C120D");
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<Tongue> _tongues = new List<Tongue>();
        private readonly float _reach;
        private float _t;
        private bool _lit;

        public PxTechHuozhao(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#2A1208"), PxColor.Hex("#7A2E10"), PxColor.Hex("#D05A18"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#FFB85C"), PxColor.Hex("#FFE0AC"),
                PxColor.Hex("#FFFFFF")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 7));
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            _lights = new PxLights();
            _reach = Rx;
            BuildTongues(seed);
        }

        private void BuildTongues(int seed)
        {
            var r = new PxMath.Rng(seed * 13 + 5);
            // 外圈低矮火舌（背层）：贴池沿一圈压边
            for (int i = 0; i < 16; i++)
            {
                float a = (i / 16f) * PxMath.TAU + r.Range(-0.15f, 0.15f);
                float q = r.Range(0.75f, 1f);
                _tongues.Add(new Tongue
                {
                    A = a,
                    X = (float)Math.Cos(a) * Rx * q,
                    Y = (float)Math.Sin(a) * Ry * Sy,
                    T0 = Charge + r.Range(0f, 0.35f),
                    Life = r.Range(0.9f, 1.5f),
                    H = r.Range(7f, 12f),
                    W = r.Range(2.2f, 3.2f),
                    Seed = r.Int(0, 100000),
                    Inner = false
                });
            }
            // 池内翻涌高火舌：散布椭圆池内部，形成上下层叠
            for (int i = 0; i < 24; i++)
            {
                float a = r.Range(0f, PxMath.TAU);
                float q = r.Range(0.25f, 0.85f);
                _tongues.Add(new Tongue
                {
                    A = a,
                    X = (float)Math.Cos(a) * Rx * q,
                    Y = (float)Math.Sin(a) * Ry * Sy * r.Range(0.3f, 1f),
                    T0 = Charge + r.Range(0f, 0.35f),
                    Life = r.Range(0.9f, 1.5f),
                    H = r.Range(11f, 20f) * (0.7f + 0.3f * q),
                    W = r.Range(2.4f, 3.6f),
                    Seed = r.Int(0, 100000),
                    Inner = true
                });
            }
        }

        private float PoolR(float tt)
        {
            if (tt < Charge) return 4f;
            float k = PxMath.OutCubic(PxMath.Clamp((tt - Charge) / Spread));
            float fade = 1f - 0.3f * PxMath.Smooth(Fall, Gone, tt);
            return (6f + (_reach - 6f) * k) * fade;
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            var R = _r;

            if (!_lit && t >= Charge)
            {
                _lit = true;
                _lights.Add(0f, -8f, 50f, _hot[3], 0.8f, 0.5f);
                _lights.Add(0f, -3f, 20f, PxColor.White, 0.7f, 0.1f);
            }

            if (t > Charge && t < Fall)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (!R.Chance(0.7f * dt * 60f)) continue;
                    float a = R.Range(0f, PxMath.TAU);
                    float rr = PoolR(t) * R.Range(0.2f, 1f);
                    float x = (float)Math.Cos(a) * rr;
                    float y = (float)Math.Sin(a) * Ry * Sy * R.Range(0.3f, 1f);
                    _ps.Spawn(PxKind.Fire, x, y - 1f, R.Range(-6f, 6f), -R.Range(24f, 48f),
                        R.Range(0.25f, 0.5f), 0u, R.Range(1.2f, 2.2f));
                    if (R.Chance(0.16f))
                        _ps.Spawn(PxKind.Ember, x, y - 2f, R.Range(-14f, 14f), -R.Range(30f, 70f),
                            R.Range(0.6f, 1.2f), _hot[3], 1f);
                }
            }

            _ps.Update(dt);
            _lights.Update(dt);
        }

        private void DrawPool(PxPainter p)
        {
            float pr = PoolR(_t);
            if (pr < 1f) return;
            float active = 1f - PxMath.Smooth(Fall, Gone, _t);
            // 焦土底：暗炭椭圆池心，由内向外叠暖橙、暗褐，池面被火填满
            p.Shade(-pr, -Ry * Sy - 2f, pr, 1f, (x, y, o) =>
            {
                float dx = x / pr, dy = y / Math.Max(1f, Ry * Sy);
                float d = dx * dx + dy * dy;
                if (d > 1f) return;
                float heat = (1f - d) * active;
                o.C = heat > 0.5f ? _hot[3] : heat > 0.28f ? _hot[2] : heat > 0.12f ? _soot2 : _soot;
                o.A = Math.Min(1f, (0.45f + 0.55f * (1f - d))) * active;
            });
            // 池心翻涌的亮斑，布满椭圆池面
            var nz = PxFireLib.NoiseAt(_t);
            for (int i = 0; i < 18; i++)
            {
                float a = (i / 18f) * PxMath.TAU + _t * 1.3f;
                float rr = pr * (0.3f + 0.55f * PxMath.Rand(i, 9));
                float x = (float)Math.Cos(a) * rr;
                float y = (float)Math.Sin(a) * Ry * Sy * 0.75f;
                float h = 0.5f + 0.5f * nz(2f, i + 3, 0f);
                p.Dot(x, y, h > 0.6f ? _hot[4] : _hot[3], 0.5f * active * h);
            }
        }

        private void DrawTongues(PxPainter p)
        {
            var nz = PxFireLib.NoiseAt(_t);
            float active = 1f - PxMath.Smooth(Fall, Gone, _t);
            foreach (var s in _tongues)
            {
                float age = _t - s.T0;
                if (age < 0f || age > s.Life) continue;
                float u = age / s.Life;
                float rise = PxMath.OutBack(PxMath.Clamp(age / 0.1f), 2f);
                float fade = 1f - (float)Math.Pow(Math.Max(0f, (u - 0.25f) / 0.75f), 1.2);
                float h = s.H * rise * fade * active
                          * (0.85f + 0.15f * PxMath.Noise(_t * 3.1f, (int)s.Seed));
                if (h < 1f) continue;
                PxFireLib.FlameTongue(p, s.X, s.Y, h, s.W, (float)Math.Cos(s.A) * 2.5f,
                    nz, (int)s.Seed, _hot, PxFireLib.Layers);
            }
        }

        public void DrawBack(PxPainter p)
        {
            DrawPool(p);
            float k = (_t - Charge) / 0.5f;
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0f, 0f, 6f + PoolR(_t) * PxMath.OutCubic(k), Sy,
                    Math.Max(1.5f, 4.5f * (1f - k)), 1.1f - k,
                    new[] { _soot2, _hot[2], _hot[4], _hot[5] }, g => (float)Math.Sin(g) < 0f, k < 0.25f);
            PxFireLib.SimDraw(p, _ps, _hot, "back");
        }

        public void Draw(PxPainter p)
        {
            DrawTongues(p);
            float k = (_t - Charge) / 0.5f;
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0f, 0f, 6f + PoolR(_t) * PxMath.OutCubic(k), Sy,
                    Math.Max(1.5f, 4.5f * (1f - k)), 1.1f - k,
                    new[] { _soot2, _hot[2], _hot[4], _hot[5] }, g => (float)Math.Sin(g) >= 0f, k < 0.25f);
            PxFireLib.SimDraw(p, _ps, _hot, "front");

            if (_t > Charge && _t < Fall)
                PxFireLib.FloorLight(p, 0f, -2f, PoolR(_t), Ry, _hot[3], 0.3f * (1f - PxMath.Smooth(Fall, Gone, _t)));
            _lights.Draw(p);
        }
    }
}
