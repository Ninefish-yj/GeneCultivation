using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 爪击（上游 melee/claw-swipe.js 的移植）：三道爪痕依次向下撕开，白热熔成橙再红，
    /// 随后两端合拢，留下一条点状红疤，甩出热碎屑与滴落。
    /// 128×96、原点 (36, 84)、时长 0.9s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 阴影弧带、光带与点状拖尾配方改编自 Sprite Fusion 的开源斩击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxClawSwipe : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("claw-swipe", "爪击",
            128, 96, 36, 84, 0.9f, 30, "ground");

        private const float Rake = 0.05f;       // 每道痕撕开的时长
        private const float Stagger = 0.04f;    // 三道之间的错开
        private const float Close0 = 0.16f;      // 合拢开始
        private const float Close = 0.3f;        // 合拢时长

        private sealed class Mark
        {
            public PxMeleeLib.Swing S;
            public float T0;
            public float W;
            public bool Open;
            public float Ex, Ey, Edx, Edy;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxBits _drips;
        private readonly PxLights _lights;
        private readonly List<Mark> _marks = new List<Mark>();
        private float _t;

        public PxClawSwipe() : this(null, 8) { }

        public PxClawSwipe(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#2a0808"), PxColor.Hex("#5c0f12"), PxColor.Hex("#a51d1d"),
                PxColor.Hex("#e2401f"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffd166"),
                PxColor.Hex("#fff3c4"), PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 8);
            var sparks = new[]
            {
                PxColor.Hex("#fff3c4"), PxColor.Hex("#ffd166"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#c42a1a")
            };
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, sparks);
            _drips = new PxBits(x => 0f);
            _lights = new PxLights();

            // 三道痕由上往下、一道比一道偏外
            for (int i = 0; i < 3; i++)
            {
                var s = PxMeleeLib.Through(31f + i * 8, -23f + i * 2, 1.84f, 1, 40f, 0.84f - i * 0.05f, 0.5f);
                var end = PxMeleeLib.Travel(s, s.Span);
                _marks.Add(new Mark
                {
                    S = s,
                    T0 = i * Stagger,
                    W = 4.2f - i * 0.4f,
                    Ex = end.X, Ey = end.Y, Edx = end.Dx, Edy = end.Dy
                });
            }
        }

        private float HeatAt(Mark m)
        {
            return PxMath.Clamp(1f - (_t - m.T0) / 0.42f);
        }

        public void Update(float dt)
        {
            _t += dt;
            foreach (var m in _marks)
            {
                if (m.Open || _t < m.T0 + Rake * 0.7f) continue;
                m.Open = true;
                _lights.Add(m.Ex, m.Ey - 6f, 34f, _c[4], 0.45f, 0.3f);
                // 沿爪痕甩出的热碎屑
                for (int i = 0; i < 7; i++)
                {
                    float a = (float)Math.Atan2(m.Edy, m.Edx) + _rng.Range(-0.5f, 0.5f);
                    float sp = _rng.Range(110f, 260f);
                    _ps.Spawn(PxKind.Spark, m.Ex, m.Ey, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _rng.Range(0.12f, 0.32f));
                }
                // 伤口上的余烬与滴落
                for (int i = 0; i < 5; i++)
                {
                    var pt = PxMeleeLib.OnSwing(m.S, m.S.R, m.S.Span * _rng.Range(0.15f, 0.9f));
                    _ps.Spawn(PxKind.Mote, pt[0], pt[1], _rng.Range(-60f, -10f), _rng.Range(-30f, 30f),
                        _rng.Range(0.2f, 0.4f), _rng.Chance(0.5f) ? _c[5] : _c[4], 0.5f);
                }
                for (int i = 0; i < 2; i++)
                {
                    var pt = PxMeleeLib.OnSwing(m.S, m.S.R - 1f, m.S.Span * _rng.Range(0.35f, 0.75f));
                    _drips.Add(new PxBit
                    {
                        Kind = PxBitKind.Drip,
                        X = pt[0], Y = pt[1],
                        VX = _rng.Range(-8f, 8f), VY = _rng.Range(10f, 40f),
                        G = 0.55f, Life = 1.2f, Col = _c[3]
                    });
                }
            }
            _drips.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            int n = _c.Length;
            foreach (var m in _marks)
            {
                float u = _t - m.T0;
                if (u < 0f) continue;
                float S = m.S.Span;
                float head = S * PxMath.OutExpo(PxMath.Clamp(u / Rake));
                float c = PxMath.Smooth(Close0, Close0 + Close, u);
                float lo = (S / 2f) * c;
                float hi = Math.Min(head, S - (S / 2f) * c);
                float heat = HeatAt(m);
                if (hi - lo > 0.02f)
                {
                    // 中间厚、两头尖的透镜形；芯白热，向外、随时间冷却
                    PxMeleeLib.Smear(p, m.S, lo, hi, m.W, (uu, r, o, a) =>
                    {
                        float v = uu / S;
                        float w = m.W * (float)Math.Pow(Math.Sin(Math.PI * v), 1.15f) * (1f - 0.55f * c);
                        float off = Math.Abs(r - (m.S.R - m.W / 2f)) / (w / 2f + 0.01f);
                        if (w < 0.5f || off > 1f) return;
                        int ci = (int)Math.Round((1f - heat) * 5.2f + off * 1.6f
                            + (head < S ? (S - uu) / S : 0f) * 0.5f);
                        o.C = _c[n - 1 - PxMath.ClampInt(ci, 0, n - 2)];
                    }, 0, 2f);
                    PxMeleeLib.GlowAlong(p, m.S, m.S.R - m.W / 2f, lo, hi, 11f, _c[4],
                        (uu) => 0.42f * heat * heat, 0, 0.2f);
                }
                // 合拢的位置留下一条点状红疤，渐隐
                float k = 0.8f * (1f - PxMath.Clamp((u - Close0 - Close * 0.5f) / 0.4f));
                if (c > 0.05f && k > 0f)
                {
                    PxMeleeLib.Trace(p, m.S, m.S.R - m.W / 2f, 0.04f * S, lo, _c[2], (uu) => k);
                    PxMeleeLib.Trace(p, m.S, m.S.R - m.W / 2f, S - lo, 0.96f * S, _c[2], (uu) => k);
                }
                // 爪刃扎入时刃口闪一下
                float g = u - Rake * 0.4f;
                if (g > 0f && g < 0.16f)
                    PxSim.Sparkle(p, m.Ex, m.Ey, 5f * PxMath.OutBack(Math.Min(1f, g / 0.04f)) * (1f - g / 0.16f),
                        _c[6], _c[4], 0.4f);
            }
            _drips.Draw(p);
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
