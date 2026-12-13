using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 闪现入场（上游 src/fx/arcane/blink-in.js 的移植）：光粒旋汇入光点 → 绽开成竖线 → 收束冷却，
    /// 脚下贴地环、星芒爆发与一记闪光。
    /// 136×96、原点 (68, 80)、时长 1.4s 单发。
    /// 差异：上游依赖角色剪影（meta.actor=2），此为实现无 actor 版；剪影挤压/身体点亮/轮廓噼啪等角色相位不画，
    /// 仅保留竖线、光团、爆发、贴地环与粒子等独立特效。
    /// 闪现画法改编自 Sprite Fusion 开源闪现（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBlinkIn : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 96;
        public const int FrameOx = 68;
        public const int FrameOy = 80;
        public const float Duration = 1.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("blink-in", "闪现入场",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float LINE = 0.26f;
        private const float GROW = 0.1f;
        private const float OPEN = 0.12f;
        private const float ARRIVE = LINE + GROW + OPEN;
        private const int Seed = 12;

        // 无 actor 版沿用上游占位角色的高度/中线几何，仅用于竖线与光团定位，不画角色掩膜。
        private const float StandH = 38f;
        private const float MX = 0f;
        private const float MY = -17.1f;

        private sealed class Bit
        {
            public float Tx, Ty, Ox, Oy, T0, T1, Spin;
            public uint Col;
        }

        private readonly uint[] _c;
        private readonly uint[] _cols;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Bit> _bits = new List<Bit>();
        private float _t;
        private bool _arrived;

        public PxBlinkIn() : this(null, Seed) { }

        public PxBlinkIn(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
            _r = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.White, _c[6], _c[5], _c[4] };
            _ps = new PxParticles(seed, x => 0f, sparks);
            _cols = new[] { PxColor.White, _c[6], _c[6], _c[5], _c[4] };
            for (int i = 0; i < 230; i++)
            {
                float a = _r.Range(0f, PxMath.TAU);
                float d = _r.Range(16f, 46f);
                float ty = -StandH + _r.Range(3f, StandH - 2);
                float oy = (float)Math.Sin(a) * d * 0.8f - 6f;
                if (ty + oy > -2f) oy = -Math.Abs(oy) - 2f;
                _bits.Add(new Bit
                {
                    Tx = MX + _r.Range(-1f, 1f),
                    Ty = ty,
                    Ox = (float)Math.Cos(a) * d,
                    Oy = oy,
                    T0 = _r.Range(0f, 0.1f),
                    T1 = LINE + _r.Range(-0.02f, GROW),
                    Spin = _r.Range(0.8f, 1.8f) * _r.Sign(),
                    Col = _r.Pick(_cols)
                });
            }
        }

        private float[] At(Bit b, float tt)
        {
            float k = PxMath.Clamp((tt - b.T0) / (b.T1 - b.T0));
            float e = PxMath.OutCubic(k);
            float rr = 1f - e;
            float sp = b.Spin * rr * 1.2f;
            float ox = b.Ox * (float)Math.Cos(sp) - b.Oy * (float)Math.Sin(sp);
            float oy = b.Ox * (float)Math.Sin(sp) + b.Oy * (float)Math.Cos(sp);
            return new[] { b.Tx + ox * rr, Math.Min(-1f, b.Ty + oy * rr), k };
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            uint[] C = _c;
            if (_t < LINE && R.Chance(0.6f))
            {
                float a = R.Range(0f, PxMath.TAU);
                float D = R.Range(22f, 44f);
                float T = R.Range(0.12f, 0.18f);
                float v = (D * 3f) / ((float)Math.Exp(3f * T) - 1f);
                float x = MX + (float)Math.Cos(a) * D;
                float y = Math.Min(-2f, MY + (float)Math.Sin(a) * D);
                float l = (float)Math.Sqrt((x - MX) * (x - MX) + (y - MY) * (y - MY));
                if (l <= 0.0001f) l = 1f;
                _ps.Spawn(PxKind.Streak, x, y, ((MX - x) / l) * v, ((MY - y) / l) * v, T,
                    R.Chance(0.5f) ? C[6] : C[5]);
            }
            if (!_arrived && _t >= ARRIVE)
            {
                _arrived = true;
                _lights.Add(MX, MY - 6f, 56f, C[5], 0.9f, 0.35f);
                _lights.Add(MX, MY, 24f, PxColor.White, 0.8f, 0.1f);
                for (int i = 0; i < 30; i++)
                {
                    float a = R.Range(0f, PxMath.TAU);
                    float sp = R.Range(35f, 110f);
                    _ps.Spawn(R.Chance(0.6f) ? PxKind.Star : PxKind.Mote, MX, MY,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.7f - 30f,
                        R.Range(0.4f, 0.85f), R.Pick(_cols), R.Range(0.6f, 1.6f));
                }
                for (int i = 0; i < 12; i++)
                {
                    float s = R.Sign();
                    _ps.Spawn(PxKind.Spark, MX + s * R.Range(2f, 8f), -1f,
                        s * R.Range(60f, 180f), -R.Range(20f, 110f), R.Range(0.2f, 0.45f));
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            uint[] C = _c;
            float k = (_t - ARRIVE + 0.03f) / 0.5f;
            var ramp = new[] { C[3], C[5], C[6], PxColor.White };
            if (k >= 0f && k < 1f)
                PxSim.Band(p, 0f, 0f, 4f + 30f * PxMath.OutCubic(k), 0.2f, Math.Max(1f, 3f * (1f - k)),
                    1.15f - k, ramp, g => (float)Math.Sin(g) < 0f, k < 0.25f);
            p.Glow(0f, -1f, 26f, C[5], 0.3f * (_t < ARRIVE ? _t / ARRIVE : 1f - PxMath.Clamp((_t - ARRIVE) / 0.5f)));
        }

        public void Draw(PxPainter p)
        {
            uint[] C = _c;
            // 汇入的光粒：加速时拖尾，落地转白
            foreach (var b in _bits)
            {
                if (_t < b.T0 || _t > b.T1 + 0.02f) continue;
                var at = At(b, _t);
                float x = at[0], y = at[1], k = at[2];
                p.Dot(x, y, k > 0.75f ? PxColor.White : b.Col, Math.Min(1f, 0.35f + k * 2f));
                if (k > 0.55f)
                {
                    var prev = At(b, _t - 0.015f);
                    p.Dot((x + prev[0]) / 2f, (y + prev[1]) / 2f, C[5], 0.8f);
                }
                if (k > 0.8f) p.Glow(x, y, 3f, C[6], 0.3f);
            }

            if (_t >= LINE - 0.04f && _t < LINE)
            {
                float q = (_t - LINE + 0.04f) / 0.04f;
                PxSim.Sparkle(p, MX, MY, 2f + 3f * q, C[6], C[5], 0.6f);
            }
            else if (_t >= LINE && _t < LINE + GROW)
            {
                // 绽开成竖线，上下展开
                float q = PxMath.OutCubic((_t - LINE) / GROW);
                float hh = (StandH / 2f + 3f) * q;
                for (float y = -hh - 2f; y <= hh + 2f; y++)
                    p.Dot(MX, MY + y, Math.Abs(y) < hh ? PxColor.White : C[6], Math.Abs(y) < hh ? 1f : 0.7f);
                for (float y = -hh * 0.7f; y <= hh * 0.7f; y++)
                {
                    p.Dot(MX - 1f, MY + y, C[5], 0.6f);
                    p.Dot(MX + 1f, MY + y, C[5], 0.6f);
                }
                p.Glow(MX, MY, 30f, C[5], 0.9f);
                p.Glow(MX, MY, 8f, PxColor.White, 0.5f);
            }
            else if (_t >= LINE + GROW && _t < ARRIVE)
            {
                // 无 actor 版：剪影展开相位不画角色，仅留中心光团
                p.Glow(MX, MY, 36f, C[5], 0.8f);
            }
            else if (_t >= ARRIVE && _t < ARRIVE + 0.42f)
            {
                float k = 1f - (_t - ARRIVE) / 0.42f;
                p.Glow(MX, MY, 34f, C[5], 0.6f * k);
            }

            if (_t >= ARRIVE && _t < ARRIVE + 0.2f)
            {
                float q = (_t - ARRIVE) / 0.2f;
                PxSim.Flare(p, MX, MY - 4f, 18f * (float)Math.Pow(1f - q, 1.5f) + 2f, 1f - q, C);
            }

            float k2 = (_t - ARRIVE + 0.03f) / 0.5f;
            if (k2 >= 0f && k2 < 1f)
                PxSim.Band(p, 0f, 0f, 4f + 30f * PxMath.OutCubic(k2), 0.2f, Math.Max(1f, 3f * (1f - k2)),
                    1.15f - k2, new[] { C[3], C[5], C[6], PxColor.White }, g => (float)Math.Sin(g) >= 0f, k2 < 0.25f);

            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
