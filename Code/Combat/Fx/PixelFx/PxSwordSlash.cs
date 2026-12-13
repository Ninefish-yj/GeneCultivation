using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 剑斩（上游 melee/sword-slash.js 的移植）：倾斜月牙两帧甩出，白热转深蓝随尾冷却，
    /// 刃口闪光并甩出火星。136×104、原点 (44, 92)、时长 0.75s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 月牙、回声、拖尾、闪光与火星配方改编自 Sprite Fusion 的开源斩击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSwordSlash : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("sword-slash", "剑斩",
            136, 104, 44, 92, 0.75f, 30, "ground");

        private sealed class Streak
        {
            public PxMeleeLib.Swing S;
            public float A1;
        }

        private readonly uint[] _c;
        private readonly int _n;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly Streak _a, _e;
        private readonly float _tipX, _tipY, _tipDx, _tipDy;
        private float _t;
        private bool _landed;

        public PxSwordSlash() : this(null, 2) { }

        public PxSwordSlash(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#b8c9e8"), PxColor.Hex("#e8f1ff"),
                PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 7);
            _n = _c.Length;
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });

            const float R0 = 42f, A0 = -2.55f, A1 = 0.95f;
            _a = new Streak
            {
                S = new PxMeleeLib.Swing
                {
                    Cx = 6f, Cy = -26f, R = R0, Sy = 0.6f, Rot = -0.38f, A0 = A0, Dir = 1,
                    Span = A1 - A0, W = 12f, T0 = 0f, Sweep = 0.06f, Hold = 0.06f, Trail = 0.24f, Ramp = _c
                },
                A1 = A1
            };
            var er = R0 * (33f / 42f);
            var eRamp = new uint[6];
            Array.Copy(_c, eRamp, 6);
            _e = new Streak
            {
                S = new PxMeleeLib.Swing
                {
                    Cx = 6f, Cy = -26f, R = er, Sy = 0.6f, Rot = -0.38f,
                    A0 = A0 + (A1 - A0) * 0.1f, Dir = 1,
                    Span = A1 - A0, W = R0 * (4.5f / 42f), T0 = 0.017f, Sweep = 0.06f, Hold = 0.03f, Trail = 0.2f, Ramp = eRamp
                },
                A1 = A1 - (A1 - A0) * (0.15f / 3.5f)
            };

            var t0 = PxMeleeLib.OnSwing(_a.S, _a.S.R - _a.S.W * 0.3f, _a.A1);
            var t1 = PxMeleeLib.OnSwing(_a.S, _a.S.R - _a.S.W * 0.3f, _a.A1 + 0.05f);
            var dl = t1[0] - t0[0]; var dy = t1[1] - t0[1];
            var l = (float)Math.Sqrt(dl * dl + dy * dy); if (l < 1e-6f) l = 1f;
            _tipX = t0[0]; _tipY = t0[1]; _tipDx = dl / l; _tipDy = dy / l;
        }

        private void Crescent(PxPainter p, PxMeleeLib.Swing s, float ta, float L, float w, float age)
        {
            if (Math.Abs(L) < 0.02f || w < 0.3f) return;
            var R = s.Ramp; int n = R.Length;
            float dir = Math.Sign(L), span = Math.Abs(L);
            float c = (float)Math.Cos(s.Rot), sn = (float)Math.Sin(s.Rot), B = s.R + 2f;
            p.Shade(s.Cx - B, s.Cy - B, s.Cx + B, s.Cy + B, (x, y, o) =>
            {
                float dx = x - s.Cx, dy = y - s.Cy;
                float lx = dx * c + dy * sn, ly = (-dx * sn + dy * c) / s.Sy;
                float r = (float)Math.Sqrt(lx * lx + ly * ly);
                if (r > s.R + 0.5f || r < s.R - w - 1f) return;
                float u = (dir * (float)(Math.Atan2(ly, lx) - ta)) % PxMath.TAU;
                if (u < 0f) u += PxMath.TAU;
                if (u > span) return;
                float v = u / span;
                float ww = w * (float)Math.Pow(Math.Sin((float)Math.PI * (float)Math.Pow(v, 2.2f)), 0.6f);
                if (ww < 0.35f) return;
                float q = (s.R - r) / ww;
                if (q < 0f || q > 1f) return;
                int ci = q < 0.22f && age < 0.5f
                    ? 0
                    : (int)Math.Round(q * (n - 1) * 0.75f + age * 2.4f - v * 0.8f + 0.4f);
                o.C = R[n - 1 - PxMath.ClampInt(ci, 0, n - 1)];
                o.A = Math.Min(1f, v / 0.4f);
            });
            for (float u = 0f; u <= span; u += 0.3f)
            {
                var pt = PxMeleeLib.OnSwing(s, s.R - w * 0.4f, ta + dir * u);
                p.Glow(pt[0], pt[1], 5f + w, R[n - 3], 0.22f * (1f - age) * (u / span));
            }
        }

        private void DrawSlash(PxPainter p, PxMeleeLib.Swing s)
        {
            float u = _t - s.T0;
            if (u < 0f) return;
            float span = s.Span;
            float head = PxMath.OutExpo(PxMath.Clamp(u / s.Sweep));
            float tail = PxMath.Smooth(s.Sweep + s.Hold, s.Sweep + s.Hold + s.Trail, u);
            float age = PxMath.Clamp(u / (s.Sweep + s.Hold + s.Trail));
            if (tail < 1f)
                Crescent(p, s, s.A0 + span * tail, span * (head - tail), s.W * (1f - tail * 0.55f), age);
            float th = 0.7f * (1f - PxMath.Clamp((u - s.Sweep - s.Hold) / (s.Trail + 0.2f)));
            if (tail > 0.02f && th > 0f)
            {
                for (float k = 0f; k <= tail; k += 0.6f / (Math.Abs(span) * s.R))
                {
                    var pt = PxMeleeLib.OnSwing(s, s.R - 0.5f, s.A0 + span * k);
                    p.Dot(pt[0], pt[1], s.Ramp[1], th * (0.4f + 0.6f * k));
                }
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_landed && _t >= _a.S.Sweep)
            {
                _landed = true;
                for (int i = 0; i < 10; i++)
                {
                    float a = (float)Math.Atan2(_tipDy, _tipDx) + _rng.Range(-0.5f, 0.5f);
                    float sp = _rng.Range(150f, 400f);
                    _ps.Spawn(PxKind.Spark, _tipX, _tipY, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _rng.Range(0.12f, 0.35f));
                }
                for (int i = 0; i < 16; i++)
                {
                    float a = _a.S.A0 + (_a.A1 - _a.S.A0) * _rng.Range(0.3f, 1f);
                    var pt = PxMeleeLib.OnSwing(_a.S, _a.S.R, a);
                    float ox = pt[0] - _a.S.Cx, oy = pt[1] - _a.S.Cy;
                    float l = (float)Math.Sqrt(ox * ox + oy * oy); if (l < 1e-6f) l = 1f;
                    float sp = _rng.Range(30f, 100f);
                    _ps.Spawn(PxKind.Mote, pt[0], pt[1], (ox / l) * sp, (oy / l) * sp - 10f,
                        _rng.Range(0.25f, 0.55f), _c[4 + _rng.Int(0, 1)], 0.6f);
                }
            }
            _ps.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            DrawSlash(p, _e.S);
            DrawSlash(p, _a.S);
            float g = _t - _a.S.Sweep * 0.6f;
            if (g > 0f && g < 0.22f)
                PxSim.Sparkle(p, _tipX, _tipY,
                    9f * PxMath.OutBack(Math.Min(1f, g / 0.05f)) * (1f - g / 0.22f),
                    _c[5], _c[3], 0.6f);
            if (_t < 0.3f)
            {
                var pt = PxMeleeLib.OnSwing(_a.S, _a.S.R - 4f,
                    _a.S.A0 + (_a.A1 - _a.S.A0) * PxMath.OutExpo(PxMath.Clamp(_t / _a.S.Sweep)));
                p.Glow(pt[0], pt[1], 40f, _c[3], 0.5f * (1f - _t / 0.3f));
            }
            _ps.Draw(p);
        }
    }
}
