using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 重劈（上游 melee/heavy-cleave.js 的移植）：头顶一记闪光，厚重余烬弧从头顶加速劈进地面，
    /// 白砸点、发光裂纹、两侧扬尘、砂砾与上升余烬。208×116、原点 (68, 96)、时长 1.9s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 月牙与冷却色阶改编自 Sprite Fusion 的开源斩击，撞击星、沙尘、砂砾与余烬改编自其撞击与爆炸（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHeavyCleave : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("heavy-cleave", "重劈",
            208, 116, 68, 96, 1.9f, 30, "ground");

        private const float Raise = 0.2f;    // 头顶闪光
        private const float Swing = 0.135f; // 弧从头顶加速
        private const float Hit = Raise + Swing;
        private const float Hold = 0.05f;
        private const float Trail = 0.22f;

        private sealed class Shard
        {
            public float A, R, V, Arc;
        }

        private readonly uint[] _c;
        private readonly int _n;
        private readonly PxMath.Rng _rng;
        private readonly PxMeleeLib.Stone _st;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly HashSet<PxBit> _dusted = new HashSet<PxBit>();
        private readonly List<PxMeleeLib.Crack> _lines;
        private readonly List<PxSpike> _spikes = new List<PxSpike>();
        private readonly List<Shard> _shards = new List<Shard>();
        private readonly PxMeleeLib.Swing _a, _e;
        private readonly float _u1;
        private readonly float _x;
        private readonly float[] _glint;
        private float _t;
        private bool _hit;

        public PxHeavyCleave() : this(null, default(uint), 5) { }

        public PxHeavyCleave(uint[] palette, uint stoneColor, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#2a0c10"), PxColor.Hex("#5c1414"), PxColor.Hex("#a3241a"),
                PxColor.Hex("#e0481c"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#fff0a0"), PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 8);
            _n = _c.Length;
            _rng = new PxMath.Rng(seed);
            _st = PxMeleeLib.StoneFrom(stoneColor == 0u ? PxColor.Hex("#4a3f69") : stoneColor);
            _ps = new PxParticles(seed, x => 0f, new[] { _c[6], _c[5], _c[4], _c[3] });
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();

            // 弧：从头后、越过头顶、劈进身前地面
            _a = new PxMeleeLib.Swing
            {
                Cx = 3f, Cy = -22f, R = 37f, Sy = 0.88f, Rot = 0.32f, A0 = -2.45f, Dir = 1
            };
            float u1 = 0f;
            while (PxMeleeLib.OnSwing(_a, _a.R, u1)[1] < -0.5f && u1 < 4f) u1 += 0.005f;
            _u1 = u1;
            _e = _a.Clone();
            _e.R = _a.R * 0.76f;
            _x = PxMeleeLib.OnSwing(_a, _a.R - 2f, _u1)[0];
            _glint = PxMeleeLib.OnSwing(_a, _a.R - 3f, 0f);

            _lines = PxMeleeLib.Cracks(_rng, _x, 4, 40f, 7f, 0.4f);

            var spikeAngles = new[] { -(float)Math.PI, -2.7f, -2.15f, -1.62f, -1.05f, -0.45f, 0f };
            for (int i = 0; i < spikeAngles.Length; i++)
            {
                float baseLen = i == 0 || i == 6 ? 20f : i == 3 ? 15f : 9f;
                _spikes.Add(new PxSpike
                {
                    A = spikeAngles[i] + _rng.Range(-0.08f, 0.08f),
                    Len = baseLen + _rng.Range(0f, 4f),
                    W = 1.6f + _rng.Range(0f, 0.6f)
                });
            }
            foreach (var a in new[] { -2.5f, -1.9f, -1.2f, -0.6f })
                _shards.Add(new Shard
                {
                    A = a + _rng.Range(-0.15f, 0.15f),
                    R = 8f + _rng.Range(0f, 3f),
                    V = _rng.Range(80f, 130f),
                    Arc = _rng.Range(0.35f, 0.6f)
                });
        }

        private float Head(float t)
        {
            return PxMath.InQuad(PxMath.Clamp((t - Raise) / Swing));
        }

        private float PassedAt(float f)
        {
            return Raise + Swing * (float)Math.Sqrt(PxMath.Clamp(f));
        }

        /// <summary>主弧与其回声弧：刃头加速扫出，尾段收窄冷却，rim 给外沿挂光。</summary>
        private void Arc(PxPainter p, PxMeleeLib.Swing s, float w0, float lag, bool rim)
        {
            float tt = _t - lag;
            float U = _u1 * Head(tt);
            float T = _u1 * PxMath.Smooth(Hit + Hold, Hit + Hold + Trail, tt);
            if (U < 0.02f || T >= U - 0.02f) return;
            float gone = PxMath.Smooth(Hit + Hold, Hit + Hold + Trail, tt);
            float shrink = 1f - 0.75f * gone;
            PxMeleeLib.Smear(p, s, T, U, w0, (u, r, o, a) =>
            {
                float age = Math.Max(0f, tt - PassedAt(u / _u1));
                float v = (u - T) / (U - T);
                float w = w0 * shrink * (float)Math.Pow(Math.Sin(Math.PI * (float)Math.Pow(v, 2.2f)), 0.6f);
                if (w < 0.4f) return;
                float q = (s.R - r) / w;
                if (q < 0f || q > 1f) return;
                int ci = rim && q < 0.22f && age < 0.12f ? 0
                    : (int)Math.Round(q * (_n - 1) * 0.62f + age * 7f + Math.Max(0f, tt - Hit) * 10f
                        - v * 0.8f + (rim ? 0.7f : 1.7f));
                o.C = _c[_n - 1 - PxMath.ClampInt(ci, 0, _n - 1)];
                o.A = Math.Min(1f, v / 0.35f) * (1.2f - gone);
            });
            if (rim)
                PxMeleeLib.GlowAlong(p, s, s.R - w0 * 0.4f, T, U, 7f + w0 * 0.5f, _c[4],
                    (u) => 0.26f * (float)Math.Exp(-Math.Max(0f, tt - PassedAt(u / _u1)) / 0.2f) * ((u - T) / (U - T)));
        }

        public void Update(float dt)
        {
            _t += dt;
            // 热量聚到抬起的刃上
            if (_t < Raise - 0.04f && _rng.Chance(0.35f))
            {
                float a = _rng.Range(0f, PxMath.TAU);
                float D = _rng.Range(14f, 26f);
                float T = _rng.Range(0.14f, 0.2f);
                float v = (D * 3f) / ((float)Math.Exp(3f * T) - 1f);
                _ps.Spawn(PxKind.Streak, _glint[0] + (float)Math.Cos(a) * D, _glint[1] + (float)Math.Sin(a) * D,
                    -(float)Math.Cos(a) * v, -(float)Math.Sin(a) * v, T,
                    _rng.Chance(0.5f) ? _c[5] : _c[4]);
            }
            // 刃划过途中掉出余烬
            if (_t > Raise && _t < Hit && _rng.Chance(0.7f))
            {
                float u = _u1 * Head(_t) * _rng.Range(0.6f, 1f);
                var pt = PxMeleeLib.OnSwing(_a, _a.R - _rng.Range(0f, 6f), u);
                _ps.Spawn(PxKind.Ember, pt[0], pt[1], _rng.Range(-20f, 20f), _rng.Range(-40f, -10f),
                    _rng.Range(0.5f, 1.1f), _c[4], _rng.Range(1f, 2f));
            }
            if (!_hit && _t >= Hit)
            {
                _hit = true;
                _lights.Add(_x, -6f, 26f, PxColor.White, 0.9f, 0.1f);
                _lights.Add(_x, -12f, 64f, _c[4], 0.5f, 0.8f);
                // 火星向上扇出，大多朝前
                for (int i = 0; i < 26; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.2f, 1.35f);
                    float sp = _rng.Range(140f, 360f);
                    _ps.Spawn(PxKind.Spark, _x, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f,
                        _rng.Range(0.15f, 0.5f));
                }
                // 烟尘沿地滚向两侧
                for (int i = 0; i < 20; i++)
                {
                    float s = i % 2 == 1 ? -1f : 1f;
                    _ps.Spawn(PxKind.Smoke, _x + s * _rng.Range(0f, 8f), -_rng.Range(2f, 6f),
                        s * _rng.Range(45f, 135f), -_rng.Range(2f, 12f),
                        _rng.Range(1.0f, 1.45f), _st.Dust, _rng.Range(5f, 8.5f), _rng.Range(0f, 0.07f), PxFlag.Big);
                }
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Smoke, _x + _rng.Range(-4f, 4f), -_rng.Range(3f, 8f),
                        _rng.Range(-15f, 15f), -_rng.Range(40f, 90f),
                        _rng.Range(1.0f, 1.45f), _st.Dust, _rng.Range(4f, 6.5f), _rng.Range(0.02f, 0.1f), PxFlag.Big);
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Dust, _x + _rng.Range(-4f, 4f), -_rng.Range(1f, 4f),
                        _rng.Range(-60f, 60f), -_rng.Range(8f, 30f),
                        _rng.Range(0.35f, 0.7f), _st.Dust, _rng.Range(2f, 3.5f));
                // 砂砾与几块碎石朝前抛起
                for (int i = 0; i < 44; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-0.7f, 1.0f);
                    float sp = _rng.Range(60f, 230f);
                    uint[] grit = { _st.Light, _st.Body, _st.Body, _st.Shade };
                    _ps.Spawn(PxKind.Grit, _x + _rng.Range(-3f, 3f), -1f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _rng.Range(1.0f, 1.5f), _rng.Pick(grit), _rng.Chance(0.35f) ? 2f : 1f);
                }
                for (int i = 0; i < 6; i++)
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk,
                        X = _x + _rng.Range(-3f, 3f), Y = -2f,
                        VX = _rng.Range(-50f, 110f), VY = -_rng.Range(120f, 260f),
                        G = 1f, Drag = 0.4f, Bounce = 0.3f,
                        Life = _rng.Range(1.15f, 1.5f),
                        A = _rng.Range(0f, PxMath.TAU), VA = _rng.Range(-14f, 14f),
                        S = _rng.Int(1, 2)
                    });
                // 余烬从切口升起
                for (int i = 0; i < 16; i++)
                    _ps.Spawn(PxKind.Ember, _x + _rng.Range(-8f, 8f), -_rng.Range(1f, 6f),
                        _rng.Range(-50f, 60f), -_rng.Range(30f, 110f),
                        _rng.Range(0.7f, 1.5f), _c[4], _rng.Range(1f, 2f));
            }
            // 裂纹还热时从缝里飘出余烬
            if (_hit && _t < Hit + 0.6f && _rng.Chance(0.12f) && _lines.Count > 0)
            {
                var c = _lines[_rng.Int(0, _lines.Count - 1)];
                var pt = c.Pts[_rng.Int(0, c.Pts.Count - 1)];
                _ps.Spawn(PxKind.Ember, pt[0], pt[1] - 1f, _rng.Range(-12f, 12f), -_rng.Range(20f, 50f),
                    _rng.Range(0.5f, 0.9f), _c[4], 1f);
            }
            _bits.Update(dt);
            foreach (var b in _bits.List)
            {
                if (!b.Rest || !_dusted.Add(b)) continue;
                for (int i = 0; i < 2; i++)
                    _ps.Spawn(PxKind.Dust, b.X + _rng.Range(-1.5f, 1.5f), -0.5f,
                        _rng.Sign() * _rng.Range(8f, 30f), -_rng.Range(2f, 12f),
                        _rng.Range(0.3f, 0.6f), _st.Dust, _rng.Range(1.3f, 2.4f));
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float q = _t - Hit;
            if (q >= 0f)
            {
                // 刃下地面：白热，沿色阶冷却到烟炱
                float fade = 1f - PxMath.Smooth(1.0f, 1.5f, q);
                for (int y = 0; y <= 2; y++)
                    for (int x = -9; x <= 9; x++)
                    {
                        float d = (float)Math.Sqrt(((x + 0.5f) / 9f) * ((x + 0.5f) / 9f) + ((y + 0.5f) / 3.5f) * ((y + 0.5f) / 3.5f));
                        if (d > 1f) continue;
                        float T = (float)Math.Pow(PxMath.Clamp(1f - q / 0.8f), 1.4f) * (1.2f - d)
                            - PxMath.Rand(x, y, 3) * 0.3f;
                        if (T > 0.08f)
                            p.Dot(_x + x, y, _c[PxMath.ClampInt((int)Math.Round(T * 9f), 1, 7)], fade);
                        else
                            p.Dot(_x + x, y, d < 0.5f ? _st.Dark : _st.Shade,
                                (d < 0.9f - PxMath.Rand(x, y, 9) * 0.3f ? 1f : 1f - d) * fade);
                    }
                // 冲击波沿地扩散：角色背后的远半
                float k = q / 0.45f;
                if (k < 1f)
                    PxSim.Band(p, _x, 0.5f, 6f + 46f * PxMath.OutCubic(k), 0.16f,
                        Math.Max(1f, 3f * (1f - k)), 1.15f - k,
                        new[] { _st.Body, _st.Light, _c[4], _c[6] }, g => (float)Math.Sin(g) < 0f);
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float q = _t - Hit;
            // 头顶闪光：抬起的刃接住光
            if (_t < Raise + 0.03f)
            {
                float g = PxMath.OutBack(PxMath.Clamp(_t / 0.1f)) * (1f + 0.15f * (float)Math.Sin(_t * 60f))
                    * (_t > Raise ? 1f - (_t - Raise) / 0.03f : 1f);
                PxSim.Sparkle(p, _glint[0], _glint[1], 1f + 7f * g, _c[6], _c[4], 0.5f);
                p.Glow(_glint[0], _glint[1], 22f, _c[4], 0.3f * g);
            }
            if (q >= 0f)
            {
                float heat = (float)Math.Pow(PxMath.Clamp(1f - q / 1.2f), 1.2f);
                float fade = 1f - PxMath.Smooth(1.15f, 1.5f, q);
                foreach (var c in _lines)
                {
                    float reach = 40f * PxMath.OutCubic(PxMath.Clamp((q - c.At * 0.1f) / 0.13f)) * (c.Fork ? 0.3f : 1f);
                    if (reach <= 0f) continue;
                    PxMeleeLib.Along(c.Pts, reach, (x0, y0, x1, y1, d) =>
                    {
                        float h = heat * (1f - d / 46f) - (c.Fork ? 0.12f : 0f);
                        uint col = h > 0.72f ? PxColor.White
                            : h > 0.08f ? _c[PxMath.ClampInt((int)Math.Round(h * 8f), 1, 6)] : _st.Dark;
                        if (y1 > 0.5f) p.Line(x0 + 1f, y0, x1 + 1f, y1, _st.Dark, fade);
                        p.Line(x0, y0, x1, y1, col, fade);
                        if (h > 0.25f && (int)d % 6 < 2) p.Glow(x1, y1, 6f, _c[4], 0.2f * h * fade);
                    });
                }
                if (heat > 0f) p.Glow(_x, -2f, 34f, _c[4], 0.32f * heat * fade);
                // 冲击波近半
                float k = q / 0.45f;
                if (k < 1f)
                    PxSim.Band(p, _x, 0.5f, 6f + 46f * PxMath.OutCubic(k), 0.16f,
                        Math.Max(1f, 3f * (1f - k)), 1.15f - k,
                        new[] { _st.Body, _st.Light, _c[4], _c[6] }, g => (float)Math.Sin(g) >= 0f);
            }
            // 主弧与回声弧，走过的位置留一条余烬点状拖尾
            Arc(p, _e, 5f, 0.02f, false);
            Arc(p, _a, 16f, 0f, true);
            float tail = _u1 * PxMath.Smooth(Hit + Hold, Hit + Hold + Trail, _t);
            float th = 0.8f * (1f - PxMath.Clamp((_t - Hit - Hold) / (Trail + 0.25f)));
            if (tail > 0.02f && th > 0f)
                PxMeleeLib.Trace(p, _a, _a.R - 0.5f, 0f, tail, _c[3], (u) => th * (0.4f + 0.6f * u / _u1));
            if (_t > Raise && _t < Hit + 0.05f)
            {
                var pt = PxMeleeLib.OnSwing(_a, _a.R - 5f, _u1 * Head(_t));
                p.Glow(pt[0], pt[1], 40f, _c[4], 0.5f);
            }
            // 白砸点：贴地命中星，随后碎弧飞散、余烬热池
            if (q >= 0f && q < 0.035f)
                PxMeleeLib.Star(p, _x, -1f, _spikes, 1f, 1f, PxColor.White, _c[6], _c[7], _c[5]);
            else if (q >= 0.035f && q < 0.07f)
                PxMeleeLib.Star(p, _x, -1f, _spikes, 1.25f, 0.55f, _c[7], _c[6], _c[6], _c[4]);
            if (q >= 0.05f && q < 0.16f)
            {
                float k = (q - 0.05f) / 0.11f;
                foreach (var sh in _shards)
                {
                    uint col = k < 0.4f ? _c[6] : k < 0.7f ? _c[5] : _c[4];
                    PxMeleeLib.Sliver(p, _x, -1f, sh.A, sh.R + sh.V * (q - 0.05f),
                        sh.Arc * (1f - 0.4f * k), col, 1f - k);
                }
            }
            if (q >= 0f && q < 0.2f)
            {
                float pop = (float)Math.Exp(-q / 0.05f);
                p.Glow(_x, -6f, 30f, _c[5], 0.8f * pop);
                p.Glow(_x, -2f, 10f, PxColor.White, 0.7f * pop);
            }
            foreach (var b in _bits.List) PxMeleeLib.Rock(p, b, _st);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
