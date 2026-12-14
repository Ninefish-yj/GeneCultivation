using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚风刃·Gust Lash（px-tech-fengren）：一道压缩热风刃离手，走窄弧/窄刃斩击轨迹扫过——
    /// 1–3 道平行窄弧刃痕快速划过，刃口亮橙暖边，沿途甩热碎屑与余烬。要的是窄刃扫过轨迹，
    /// 不是剑斩大月牙，也不是直线光束 + 端点星爆。窄痕扫过几何参考 <see cref="PxClawSwipe"/>
    /// （claw-swipe），去掉月牙宽弧与大星爆。128×96、原点 (36, 84)、时长 0.9s 一次性；地面层。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechFengren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fengren", "焚风刃·Gust Lash",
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
        private readonly PxLights _lights;
        private readonly List<Mark> _marks = new List<Mark>();
        private float _t;

        public PxTechFengren(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#241A12"), PxColor.Hex("#6B3A18"), PxColor.Hex("#B5652A"),
                PxColor.Hex("#E89A3C"), PxColor.Hex("#F5C06A"), PxColor.Hex("#FBE7C4"),
                PxColor.White
            }, 7);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            _lights = new PxLights();

            // 三道窄痕依次扫过，一道比一道偏外；刃宽压窄，只留细线弧轨迹
            for (int i = 0; i < 3; i++)
            {
                var s = PxMeleeLib.Through(30f + i * 7f, -22f + i * 2f, 1.84f, 1, 36f,
                    0.8f - i * 0.05f, 0.5f);
                var end = PxMeleeLib.Travel(s, s.Span);
                _marks.Add(new Mark
                {
                    S = s,
                    T0 = i * Stagger,
                    W = 3.2f - i * 0.3f,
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
                _lights.Add(m.Ex, m.Ey - 5f, 26f, _c[4], 0.4f, 0.25f);
                // 沿刃痕甩出的热碎屑
                for (int i = 0; i < 7; i++)
                {
                    float a = (float)Math.Atan2(m.Edy, m.Edx) + _rng.Range(-0.5f, 0.5f);
                    float sp = _rng.Range(110f, 240f);
                    _ps.Spawn(PxKind.Spark, m.Ex, m.Ey, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _rng.Range(0.12f, 0.32f));
                }
                // 刃路上的余烬小粒
                for (int i = 0; i < 5; i++)
                {
                    var pt = PxMeleeLib.OnSwing(m.S, m.S.R, m.S.Span * _rng.Range(0.15f, 0.9f));
                    _ps.Spawn(PxKind.Mote, pt[0], pt[1], _rng.Range(-60f, -10f), _rng.Range(-30f, 30f),
                        _rng.Range(0.2f, 0.4f), _rng.Chance(0.5f) ? _c[5] : _c[4], 0.5f);
                }
            }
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
                    // 中间厚、两头尖的窄透镜形；芯白热，向外、随时间冷却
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
                    // 刃口亮橙暖边柔光，不叠大星爆
                    PxMeleeLib.GlowAlong(p, m.S, m.S.R - m.W / 2f, lo, hi, 9f, _c[4],
                        (uu) => 0.4f * heat * heat, 0, 0.2f);
                }
                // 合拢的位置留下一条点状暖疤，渐隐
                float k = 0.8f * (1f - PxMath.Clamp((u - Close0 - Close * 0.5f) / 0.4f));
                if (c > 0.05f && k > 0f)
                {
                    PxMeleeLib.Trace(p, m.S, m.S.R - m.W / 2f, 0.04f * S, lo, _c[2], (uu) => k);
                    PxMeleeLib.Trace(p, m.S, m.S.R - m.W / 2f, S - lo, 0.96f * S, _c[2], (uu) => k);
                }
            }
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
