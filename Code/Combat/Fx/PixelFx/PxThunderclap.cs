using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    // 闪光与耀斑、闪电及其闪动、等离子喷散、落地焦痕与沿地面抛起的尘屑改编自 Sprite Fusion 开源闪电与爆炸
    // (https://www.spritefusion.com/pixel-art-vfx/lightning)，MIT License, Copyright (c) 2026 Hugo Duprez。

    /// <summary>
    /// 雷暴震响（上游 lightning/thunderclap）：环绕施法者的一声雷暴——白闪、分叉闪电刺向地面与空中，
    /// 重震荡环掠过地面卷起尘土与碎石，火花四散。1.9s 单次，288×156，原点 (144,124)。
    /// 差异：上游 actor:2 会在爆发一帧把角色掩膜闪白，此为无 actor 版，不读取/绘制角色本体，只保留特效层。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxThunderclap : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "thunderclap", "雷暴震响", 288, 156, 144, 124, 1.9f, 30, "ground");

        private const float CLAP = 0.12f;
        private const float CY = -22f;
        private const float REACH = 104f;
        private static readonly float[] Bk = { 1f, 0.7f, 0.95f, 0.5f, 0.8f, 0.3f };
        private static readonly uint Dust = PxColor.Hex("#6e6382");
        private static readonly uint[] Stone =
        {
            PxColor.Hex("#655b7a"), PxColor.Hex("#4a4263"), PxColor.Hex("#342d45")
        };
        private static readonly uint Ash = PxColor.Hex("#5b5566");

        private readonly uint[] _c;
        private readonly uint[] _s;
        private readonly int _seed;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxParticles _hot;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Bolt> _bolts = new List<Bolt>();
        private readonly bool[] _landed;
        private bool _clapped;
        private float _t;

        private sealed class Bolt
        {
            public bool Down;
            public float X1, Y1, T0;
        }

        public PxThunderclap() : this(null, null, 6) { }

        public PxThunderclap(uint[] palette = null, uint[] sparks = null, int seed = 6)
        {
            _c = PxColor.Fit(palette ?? PxLightningLib.Volt, 8);
            _s = sparks ?? PxLightningLib.Plasma;
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, _s);
            _hot = new PxParticles(seed, x => 0f);
            for (int i = 0; i < 8; i++)
            {
                bool down = i % 2 == 0;
                int side = i % 4 < 2 ? -1 : 1;
                float a = down ? (side > 0 ? _r.Range(0.35f, 0.75f) : (float)Math.PI - _r.Range(0.35f, 0.75f))
                    : side > 0 ? -_r.Range(0.15f, 1.2f) : (float)Math.PI + _r.Range(0.15f, 1.2f);
                float L = down ? -CY / (float)Math.Sin(a) : _r.Range(40f, 62f);
                _bolts.Add(new Bolt
                {
                    Down = down,
                    X1 = (float)Math.Cos(a) * L,
                    Y1 = down ? 0f : CY + (float)Math.Sin(a) * L,
                    T0 = CLAP + _r.Range(0f, 0.06f)
                });
            }
            _landed = new bool[8];
        }

        private float Front(float t)
        {
            if (t < CLAP) return 0f;
            return 8f + (REACH - 8f) * PxMath.OutCubic(PxMath.Clamp((t - CLAP) / 0.5f));
        }

        public void Update(float dt)
        {
            _t += dt;

            // 爆发前：火花卷向胸口
            if (_t < CLAP && _r.Chance(60f * dt))
            {
                float a = _r.Range(0f, PxMath.TAU);
                float d = _r.Range(16f, 30f);
                float T = _r.Range(0.07f, 0.1f);
                float v = (d * 3f) / ((float)Math.Exp(3f * T) - 1f);
                _ps.Spawn(PxKind.Streak, (float)Math.Cos(a) * d, CY + (float)Math.Sin(a) * d * 0.8f,
                    -(float)Math.Cos(a) * v, -(float)Math.Sin(a) * v * 0.8f, T,
                    _r.Chance(0.5f) ? _c[6] : _c[5]);
            }

            if (_t >= CLAP && !_clapped)
            {
                _clapped = true;
                _lights.Add(0, CY - 10, 100f, _c[4], 0.65f, 0.45f);
                _lights.Add(0, CY, 26f, PxColor.White, 0.5f, 0.07f);
                for (int i = 0; i < 64; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU);
                    float sp = _r.Range(170f, 380f) * ((float)Math.Sin(a) > 0.4f ? 0.5f : 1f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(a) * 6, CY + (float)Math.Sin(a) * 6,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f, _r.Range(0.2f, 0.55f));
                }
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Smoke, _r.Range(-8f, 8f), CY + _r.Range(-6f, 6f),
                        _r.Range(-25f, 25f), -_r.Range(10f, 30f), _r.Range(0.8f, 1.3f),
                        PxColor.Mix(Ash, _c[4], 0.3f), _r.Range(4f, 7f), _r.Range(0.05f, 0.2f));
            }

            for (int i = 0; i < _bolts.Count; i++)
            {
                var b = _bolts[i];
                if (b.Down && !_landed[i] && _t >= b.T0)
                {
                    _landed[i] = true;
                    _lights.Add(b.X1, -4, 46f, _c[4], 0.7f, 0.25f);
                    for (int j = 0; j < 12; j++)
                    {
                        float a = -PxMath.PI / 2f + _r.Range(-1.2f, 1.2f);
                        float sp = _r.Range(70f, 240f);
                        _ps.Spawn(PxKind.Spark, b.X1, -1, (float)Math.Cos(a) * sp,
                            (float)Math.Sin(a) * sp, _r.Range(0.2f, 0.5f));
                    }
                    for (int j = 0; j < 5; j++)
                        _hot.Spawn(PxKind.Spark, b.X1 + _r.Range(-2f, 2f), -1,
                            _r.Range(-80f, 80f), -_r.Range(60f, 180f), _r.Range(0.4f, 0.8f));
                }
            }

            float fr = Front(_t);
            if (_t > CLAP && _t < CLAP + 0.5f)
                for (int s = -1; s <= 1; s += 2)
                {
                    if (_r.Chance(70f * dt))
                        _ps.Spawn(PxKind.Smoke, s * fr + _r.Range(-3f, 3f), -_r.Range(1f, 4f),
                            s * _r.Range(10f, 40f), -_r.Range(5f, 20f), _r.Range(0.6f, 1.1f),
                            Dust, _r.Range(3f, 6f) * (1f - 0.4f * (fr / REACH)), 0, PxFlag.Big);
                    if (_r.Chance(50f * dt))
                        _ps.Spawn(PxKind.Grit, s * fr, -1, s * _r.Range(10f, 60f),
                            -_r.Range(60f, 180f), _r.Range(0.8f, 1.3f), _r.Pick(Stone),
                            _r.Chance(0.3f) ? 2f : 1f);
                }

            _ps.Update(dt);
            _hot.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            foreach (var b in _bolts)
                if (b.Down && _t >= b.T0)
                    PxLightningLib.Scorch(p, b.X1, 0, 9,
                        (float)Math.Pow(PxMath.Clamp(1f - (_t - b.T0) / 1.1f), 1.3f),
                        1f - PxMath.Smooth(1.4f, 1.85f, _t));
            float u = (_t - CLAP) / 0.5f;
            if (u > 0f && u < 1f)
                PxSim.Band(p, 0, 0.5f, Front(_t), 0.18f, Math.Max(2f, 16f * (1f - u)), 1.25f - u,
                    new[] { _c[1], _c[2], _c[4], _c[6] }, g => Math.Sin(g) < 0, u < 0.15f);
            _ps.Draw(p, "back");
            _hot.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int f = (int)Math.Floor(t * 30 + 1e-4f);
            float u = (t - CLAP) / 0.5f;
            float a = t - CLAP;

            // 爆发白闪（无 actor 版不闪白角色掩膜）
            if (a >= 0f && a < 0.2f)
            {
                float q = a / 0.2f;
                PxSim.Flare(p, 0, CY, 44f * (float)Math.Pow(1f - q, 1.4), 1f - q, _c);
                if (q < 0.35f) p.Circle(0, CY, 10f * (1f - q * 2f) + 2f, PxColor.White);
                p.Glow(0, CY, 44f, _c[5], 0.32f * (1f - q));
            }

            // 闪电：逐记闪动，落地的有命中点，空中的端点出星芒
            for (int i = 0; i < _bolts.Count; i++)
            {
                var b = _bolts[i];
                int ba = (int)Math.Floor((t - b.T0) * 30 + 1e-4f);
                if (t < b.T0 || ba >= Bk.Length) continue;
                var r = PxLightningLib.RngOf(_seed, 3, i, ba >> 1);
                var bolt = PxLightningLib.Zigzag(r, 0, CY, b.X1, b.Y1, 0.25f, b.Down ? 0.5f : 0.8f);
                PxLightningLib.Stroke(p, bolt, Bk[ba], _c, ba == 0 ? 1f : 0.8f,
                    new PxStrokeOpts { Hero = ba == 0 });
                if (b.Down)
                {
                    p.Circle(b.X1, -1, 3f * Bk[ba] + 1f, _c[5]);
                    p.Px(b.X1, -1, PxColor.White);
                    p.Glow(b.X1, -3, 20f, _c[5], 0.5f * Bk[ba]);
                }
                else if (ba < 2)
                    PxSim.Sparkle(p, b.X1, b.Y1, 4, _c[6], _c[4], 0.4f);
            }

            // 近半环与空中震荡环
            if (u > 0f && u < 1f)
            {
                PxSim.Band(p, 0, 0.5f, Front(t), 0.18f, Math.Max(2f, 16f * (1f - u)), 1.25f - u,
                    new[] { _c[1], _c[2], _c[4], _c[6] }, g => Math.Sin(g) >= 0, u < 0.15f);
                for (int s = -1; s <= 1; s += 2)
                    p.Glow(s * Front(t), -3, 28f, _c[4], 0.45f * (1f - u));
                float ua = (t - CLAP) / 0.26f;
                float ra = 8f + 60f * PxMath.OutCubic(ua);
                if (ua < 1f)
                    PxLightningLib.Ring(p, 0, CY, ra, Math.Max(1f, 2f * (1f - ua)),
                        (v, g) => ua < 0.25f ? _c[5] : ua < 0.6f ? _c[4] : _c[3],
                        (v, g) => CY + (float)Math.Sin(g) * ra > -1f ? 0f : 0.85f - 0.85f * ua);
            }

            // 余电：电荷泄尽时绕身噼啪小弧
            if (a > 0.2f && a < 0.9f)
            {
                var r = PxLightningLib.RngOf(_seed, 9, f);
                float k = 1f - (a - 0.2f) / 0.7f;
                if (r.Next() < 0.8f)
                {
                    float x0 = r.Range(-14f, 14f), y0 = r.Range(-34f, -4f);
                    float b = r.Range(0f, PxMath.TAU), l = r.Range(6f, 13f);
                    var hum = PxLightningLib.Zigzag(r, x0, y0,
                        x0 + (float)Math.Cos(b) * l, y0 + (float)Math.Sin(b) * l, 0.4f, 0.3f);
                    PxLightningLib.Crackle(p, hum, 0.85f * k + 0.1f, _c, 0.35f);
                }
            }

            _ps.Draw(p, "front");
            _hot.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
