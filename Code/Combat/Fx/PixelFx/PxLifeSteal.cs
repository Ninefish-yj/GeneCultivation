using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 生命窃取（上游 shadow/life-steal）：右侧目标受击，血珠迸出悬停一瞬，再作彗星尾拖回施法者心口，
    /// 落点时施法者周身泛红。184×100、原点 (36,92)、时长 2.2s 一次性、地面背景。
    /// 注：上游 actor=2，身体洪水填充与轮廓描边依赖角色 actor.mask；本工程无 actor 剪影，按规范仅做无 actor 版本——
    /// 跳过施法者身体上色与轮廓描边，心口红光保留为特效层，此为已知差异。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxLifeSteal : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("life-steal", "生命窃取", 184, 100, 36, 92, 2.2f, 30, "ground");

        private const float TX = 104f, TY = -24f, HX = 1f, HY = -20f;
        private const int N = 7;
        private const int SEED = 11;

        private sealed class Orb
        {
            public float X, Y, VX, VY, Home, Size;
            public bool Done;
            public float At;
            public readonly List<float[]> Trail = new List<float[]>();
        }

        private sealed class LightQ
        {
            public float X, Y, R, K, Life, Max;
            public uint C;
        }

        private sealed class Stain { public float X, T0; }

        private readonly uint[] _C;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxShadowLib.Drops _drops;
        private readonly List<Orb> _orbs = new List<Orb>();
        private readonly List<LightQ> _lights = new List<LightQ>();
        private readonly List<Stain> _stains = new List<Stain>();

        private float _t;
        private bool _hit;
        private float _flush;

        public PxLifeSteal()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(new[]
            {
                "#14040a", "#3a0a14", "#6a101c", "#a01824", "#d42a30", "#ff5a50", "#ff9a8a", "#ffe6de"
            }), 8);
            _r = new PxMath.Rng(SEED);
            var floor = new Func<float, float>(x => 0f);
            _ps = new PxParticles(SEED, floor, new[] { PxColor.White, _C[7], _C[6], _C[5] });
            _drops = new PxShadowLib.Drops(floor, (x, y, v, s) => _stains.Add(new Stain { X = x, T0 = _t }));
            for (int i = 0; i < N; i++)
            {
                float a = -(float)Math.PI / 2f + (i - (N - 1) / 2f) * 0.4f + _r.Range(-0.12f, 0.12f);
                float sp = _r.Range(100f, 170f);
                _orbs.Add(new Orb
                {
                    X = TX, Y = TY,
                    VX = (float)Math.Cos(a) * sp + 10f,
                    VY = (float)Math.Sin(a) * sp,
                    Home = 0.36f + i * 0.05f + _r.Range(0f, 0.04f),
                    Size = _r.Range(1.6f, 2.4f)
                });
            }
        }

        private void AddLight(float x, float y, float r, uint c, float k, float life)
        {
            _lights.Add(new LightQ { X = x, Y = y, R = r, C = c, K = k, Life = life, Max = life });
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_hit)
            {
                _hit = true;
                AddLight(TX, TY, 54f, _C[5], 1f, 0.35f);
                AddLight(TX, TY, 18f, PxColor.White, 1f, 0.08f);
                for (int i = 0; i < 14; i++)
                    _drops.Add(TX + _r.Range(-3f, 3f), TY + _r.Range(-3f, 3f),
                        _r.Range(-40f, 90f), _r.Range(-140f, -20f), _r.Chance(0.4f) ? 2f : 1f);
                for (int i = 0; i < 12; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(80f, 170f);
                    _ps.Spawn(PxKind.Spark, TX, TY, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.15f, 0.35f));
                }
            }
            foreach (var b in _orbs)
            {
                if (b.Done) continue;
                if (_t < b.Home)
                {
                    // 迸出后减速悬停
                    b.VX -= b.VX * 5f * dt;
                    b.VY -= b.VY * 5f * dt;
                }
                else
                {
                    // 掉头回心口：朝心口猛拉，越拉越快
                    float dx = HX - b.X, dy = HY - b.Y, d = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d < 1f) d = 1f;
                    float pull = 2600f * Math.Min(1f, (_t - b.Home) * 3f);
                    b.VX += (dx / d) * pull * dt;
                    b.VY += (dy / d) * pull * dt;
                    b.VX -= b.VX * 2.2f * dt;
                    b.VY -= b.VY * 2.2f * dt;
                    if (d < 6f)
                    {
                        b.Done = true;
                        b.At = _t;
                        _flush = Math.Min(1.5f, _flush + 0.45f);
                        AddLight(HX, HY, 30f, _C[5], 0.8f, 0.25f);
                        for (int i = 0; i < 6; i++)
                        {
                            float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(40f, 100f);
                            _ps.Spawn(PxKind.Spark, HX, HY, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 20f, _r.Range(0.12f, 0.3f));
                        }
                        for (int i = 0; i < 3; i++)
                            _ps.Spawn(PxKind.Ember, HX + _r.Range(-8f, 8f), HY + _r.Range(-6f, 14f),
                                _r.Range(-10f, 10f), -_r.Range(15f, 35f), _r.Range(0.6f, 1.1f), _C[6]);
                    }
                }
                b.X += b.VX * dt;
                b.Y += b.VY * dt;
                b.Trail.Insert(0, new[] { b.X, b.Y });
                if (b.Trail.Count > 26) b.Trail.RemoveAt(b.Trail.Count - 1);
            }
            _flush -= _flush * 2.6f * dt;
            for (int i = _lights.Count - 1; i >= 0; i--)
                if ((_lights[i].Life -= dt) <= 0f) _lights.RemoveAt(i);
            for (int i = _stains.Count - 1; i >= 0; i--)
                if (_t - _stains[i].T0 > 0.8f) _stains.RemoveAt(i);
            _drops.Update(dt);
            _ps.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            // 伤口：目标受击处一团暗红绽开，渐渐收薄
            float k = 1f - PxMath.Smooth(0.1f, 0.9f, _t);
            if (k > 0f)
            {
                p.Disc(TX, TY, 6f + _t * 10f, _C[2], 0.5f * k);
                p.Glow(TX, TY, 30f, _C[4], 0.35f * k);
            }
            foreach (var s in _stains)
                p.Dot(s.X, -0.5f, _C[3], 1f - (_t - s.T0) / 0.8f);
        }

        public void Draw(PxPainter p)
        {
            // 无 actor 版本：跳过上游 actor.mask 的身体上色与轮廓描边；只保留心口红光
            float fk = Math.Min(1f, _flush) * (1f - PxMath.Smooth(1.5f, 2.05f, _t));
            if (fk > 0.03f) p.Glow(HX, HY, 28f, _C[5], 0.45f * fk);
            // 目标处的受击闪光
            if (_t < 0.12f)
                PxSim.Sparkle(p, TX, TY, 10f * (1f - _t / 0.12f), _C[7], _C[5], 0.6f);
            float ru = _t / 0.28f;
            if (ru < 1f)
                PxShadowLib.RingFast(p, TX, TY, 4f + 16f * PxMath.OutCubic(ru),
                    Math.Max(1f, 2f * (1f - ru)), ru < 0.4f ? _C[7] : _C[5]);
            _drops.Draw(p, _C[3], _C[6]);
            // 血珠：彗星尾从灼热头经血红收到暗酒红细线
            foreach (var b in _orbs)
            {
                if (b.Done && _t - b.At > 0.2f) continue;
                // 头落后尾先被吞掉：是缩短而不是淡出
                int n = b.Done ? (int)Math.Floor(b.Trail.Count * (1f - (_t - b.At) / 0.2f)) : b.Trail.Count;
                for (int i = n - 1; i >= 1; i--)
                {
                    float u = i / 25f;
                    float[] prev = b.Trail[i - 1], cur = b.Trail[i];
                    uint tc = u < 0.15f ? _C[7] : u < 0.35f ? _C[6] : u < 0.6f ? _C[5] : u < 0.8f ? _C[4] : _C[2];
                    p.Line(cur[0], cur[1], prev[0], prev[1], tc);
                    if (i < 7)
                        p.Disc(cur[0], cur[1], (b.Size + 0.4f) * (1f - i / 7f), u < 0.12f ? _C[6] : _C[5], 0.8f);
                    if (i % 6 == 3) p.Glow(cur[0], cur[1], 6f, _C[5], 0.2f * (1f - u));
                }
                if (b.Done) continue;
                float pulse = _t < b.Home ? 0.8f + 0.2f * (float)Math.Sin(_t * 30f + b.Size * 9f) : 1f;
                p.Circle(b.X, b.Y, b.Size + 0.9f, _C[4]);
                p.Circle(b.X, b.Y, b.Size * pulse, _C[6]);
                p.Px(b.X - 0.5f, b.Y - 0.5f, PxColor.White);
                p.Glow(b.X, b.Y, 9f, _C[5], 0.5f);
            }
            _ps.Draw(p);
            foreach (var l in _lights)
            {
                float q = l.Max <= 0f ? 0f : l.Life / l.Max;
                p.Glow(l.X, l.Y, l.R * (0.6f + 0.4f * q), l.C, l.K * q * q);
            }
        }
    }
}
