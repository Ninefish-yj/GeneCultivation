using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 法力迸发（上游 src/fx/arcane/mana-burst.js 的移植）：能量汇聚成白点，爆成白闪与双环，
    /// 抛出的符文 flare 后逐一爆开成火花与星芒。
    /// 208×150、原点 (104,124)、时长 1.8s 单发。
    /// 能量充能/爆发画法改编自 Sprite Fusion 开源能量（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxManaBurst : IPxEffect
    {
        public const int FrameW = 208;
        public const int FrameH = 150;
        public const int FrameOx = 104;
        public const int FrameOy = 124;
        public const float Duration = 1.8f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("mana-burst", "法力迸发",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float CY = -28f;
        private const float GATHER = 0.22f;
        private const int N = 9;
        private const int Seed = 9;

        private sealed class Rune
        {
            public int G;
            public float X, Y, Vx, Vy, Pop, Ph;
            public bool Popped;
        }

        private sealed class Pop
        {
            public float T, X, Y;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Rune> _runes = new List<Rune>();
        private readonly List<Pop> _pops = new List<Pop>();
        private float _t;
        private bool _released;

        public PxManaBurst() : this(null, Seed) { }

        public PxManaBurst(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
            _r = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.White, _c[6], _c[5], _c[4] };
            _ps = new PxParticles(seed, x => 0f, sparks);
            for (int i = 0; i < N; i++)
            {
                float a = i / (float)N * PxMath.TAU + _r.Range(-0.25f, 0.25f) - (float)Math.PI / 2f;
                float sp = _r.Range(150f, 210f);
                var rn = new Rune
                {
                    G = i,
                    X = 0f,
                    Y = CY,
                    Vx = (float)Math.Cos(a) * sp,
                    Vy = (float)Math.Sin(a) * sp * ((float)Math.Sin(a) > 0f ? 0.42f : 0.85f),
                    Pop = GATHER + 0.42f + i * 0.065f + _r.Range(0f, 0.05f),
                    Ph = _r.Range(0f, PxMath.TAU)
                };
                _runes.Add(rn);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            uint[] C = _c;

            if (_t < GATHER - 0.03f)
            {
                for (int i = 0; i < 2; i++)
                {
                    float a = R.Range(0f, PxMath.TAU);
                    float Dd = R.Range(24f, 52f);
                    float T = R.Range(0.12f, 0.18f);
                    float v = (Dd * 3f) / ((float)Math.Exp(3f * T) - 1f);
                    float x = (float)Math.Cos(a) * Dd;
                    float y = Math.Min(-2f, CY + (float)Math.Sin(a) * Dd * 0.85f);
                    float l = (float)Math.Sqrt(x * x + (y - CY) * (y - CY));
                    if (l <= 0.0001f) l = 1f;
                    _ps.Spawn(PxKind.Streak, x, y, (-x / l) * v, ((CY - y) / l) * v, T,
                        R.Chance(0.5f) ? C[6] : C[5]);
                }
            }

            if (_t >= GATHER && !_released)
            {
                _released = true;
                _lights.Add(0, CY - 12f, 96f, C[5], 1f, 0.5f);
                _lights.Add(0, CY, 40f, PxColor.White, 0.9f, 0.1f);
                for (int i = 0; i < 96; i++)
                {
                    float a = R.Range(0f, PxMath.TAU);
                    float sp = R.Range(100f, 250f);
                    float dn = (float)Math.Sin(a) > 0f ? 0.45f : 1f;
                    _ps.Spawn(R.Chance(0.65f) ? PxKind.Mote : PxKind.Star, 0, CY,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * dn,
                        R.Range(0.25f, 0.55f), R.Pick(new[] { PxColor.White, C[6], C[5] }),
                        R.Range(0.8f, 1.8f));
                }
                for (int i = 0; i < 20; i++)
                {
                    float a = R.Range(0f, PxMath.TAU);
                    float sp = R.Range(130f, 280f);
                    _ps.Spawn(PxKind.Spark, 0, CY, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        R.Range(0.2f, 0.45f));
                }
            }

            if (_released)
            {
                foreach (var r in _runes)
                {
                    if (r.Popped) continue;
                    r.Vx -= r.Vx * 4.2f * dt;
                    r.Vy -= r.Vy * 4.2f * dt + 8f * dt;
                    r.X += r.Vx * dt;
                    r.Y += r.Vy * dt;
                    if (R.Chance(0.35f))
                        _ps.Spawn(PxKind.Mote, r.X + R.Range(-1.5f, 1.5f), r.Y,
                            r.Vx * 0.2f + R.Range(-10f, 10f), r.Vy * 0.2f - R.Range(5f, 25f),
                            R.Range(0.2f, 0.4f), C[5], 0.5f);
                    if (_t >= r.Pop)
                    {
                        r.Popped = true;
                        _pops.Add(new Pop { T = _t, X = r.X, Y = r.Y });
                        _lights.Add(r.X, r.Y, 34f, C[5], 0.9f, 0.22f);
                        _lights.Add(r.X, r.Y, 12f, PxColor.White, 0.8f, 0.06f);
                        for (int i = 0; i < 9; i++)
                        {
                            float a = R.Range(0f, PxMath.TAU);
                            float sp = R.Range(70f, 200f);
                            _ps.Spawn(PxKind.Spark, r.X, r.Y, (float)Math.Cos(a) * sp,
                                (float)Math.Sin(a) * sp - 40f, R.Range(0.15f, 0.4f));
                        }
                        for (int i = 0; i < 5; i++)
                        {
                            float a = R.Range(0f, PxMath.TAU);
                            float sp = R.Range(20f, 80f);
                            _ps.Spawn(i % 2 != 0 ? PxKind.Star : PxKind.Mote, r.X, r.Y,
                                (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 20f,
                                R.Range(0.3f, 0.6f), R.Pick(new[] { PxColor.White, C[6] }),
                                R.Range(0.8f, 1.6f));
                        }
                    }
                }
            }

            _ps.Update(dt);
            _lights.Update(dt);
        }

        /// <summary>贴地裁掉的整环：只画 y≤0 的半圈（下方被地面遮住）。</summary>
        private static void RingClip(PxPainter p, float cx, float cy, float r, float w, uint c, float a)
        {
            if (r <= 0f) return;
            float r0 = Math.Max(0f, r - w);
            p.Shade(cx - r, cy - r, cx + r, cy + r, (x, y, o) =>
            {
                if (y > 0f) return;
                float dx = x - cx, dy = y - cy, d2 = dx * dx + dy * dy;
                if (d2 > r * r || d2 < r0 * r0) return;
                o.C = c;
                o.A = a;
            });
        }

        public void DrawBack(PxPainter p)
        {
            float k = _t < GATHER ? 0.4f * (_t / GATHER) : Math.Max(0f, 1f - (_t - GATHER) / 1.1f);
            if (k > 0f) p.Glow(0f, -1f, 50f, _c[4], 0.3f * k);
        }

        public void Draw(PxPainter p)
        {
            uint[] C = _c;

            if (_t < GATHER)
            {
                float k = _t / GATHER;
                float r = 1f + 3.5f * k * k;
                p.Circle(0f, CY, r + 1.2f, C[4]);
                p.Circle(0f, CY, r, C[6]);
                p.Circle(0f, CY, r * 0.5f, PxColor.White);
                p.Glow(0f, CY, 10f + 20f * k, C[5], 0.4f + 0.4f * k);
                float q = PxMath.Clamp((_t - GATHER * 0.35f) / (GATHER * 0.65f));
                if (q > 0f && q < 1f)
                    RingClip(p, 0f, CY, r + 2f + 16f * (1f - PxMath.OutCubic(q)), 1f,
                        q > 0.6f ? PxColor.White : C[6], 1f - q * 0.5f);
            }
            else
            {
                float q = (_t - GATHER) / 0.6f;
                if (q < 1f)
                {
                    float e = PxMath.OutCubic(q);
                    if (q < 0.12f)
                    {
                        p.Circle(0f, CY, 12f * (1f - q / 0.12f) + 2f, C[5]);
                        p.Circle(0f, CY, 12f * (1f - q / 0.12f), PxColor.White);
                    }
                    if (q < 0.32f)
                        PxSim.Flare(p, 0f, CY, 30f * (1f - q / 0.32f) + 4f, 1f - q / 0.32f, C);
                    RingClip(p, 0f, CY, 4f + 62f * e, Math.Max(1f, 5f * (1f - q)),
                        q < 0.2f ? PxColor.White : C[6], 1.2f - q);
                    RingClip(p, 0f, CY, 2f + 38f * PxMath.OutCubic(Math.Min(1f, q * 1.4f)),
                        Math.Max(1f, 2f * (1f - q)), C[5], 1f - q);
                    p.Glow(0f, CY, 60f * (0.4f + 0.6f * e), C[5], 0.9f * (1f - q));
                }
            }

            foreach (var r in _runes)
            {
                if (!_released || r.Popped) continue;
                float left = r.Pop - _t;
                bool hot = _t - GATHER < 0.08f || left < 0.06f;
                float bob = (float)Math.Sin(_t * 9f + r.Ph) * 0.6f;
                PxArcaneLib.Sigil(p, r.G, r.X, r.Y + bob, hot ? PxColor.White : C[6], 1f, hot ? C[4] : C[3]);
                p.Glow(r.X, r.Y + bob, 10f, C[5], hot ? 0.7f : 0.35f);
                if (left < 0.06f)
                    PxSim.Sparkle(p, r.X, r.Y + bob, 3f + 4f * (1f - left / 0.06f), C[6], C[5], 0.5f);
            }

            foreach (var q in _pops)
            {
                float k = (_t - q.T) / 0.32f;
                if (k >= 1f) continue;
                if (k < 0.35f)
                    PxSim.Flare(p, q.X, q.Y, 11f * (1f - k / 0.35f) + 2f, 1f - k / 0.35f, C);
                RingClip(p, q.X, q.Y, 2f + 11f * PxMath.OutCubic(k), Math.Max(1f, 2f * (1f - k)),
                    k < 0.3f ? PxColor.White : C[6], 1.15f - k);
            }

            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
