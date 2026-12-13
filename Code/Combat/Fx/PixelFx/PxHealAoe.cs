using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 治愈环（上游 holy/heal-aoe）：一粒绿光沉入地面，软环自环心滚出；经过的地面亮起，十字光符破土上浮。
    /// 256×136、原点 (128,104)、时长 2.9s 一次性、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHealAoe : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("heal-aoe", "治愈环", 256, 136, 128, 104, 2.9f, 30, "ground");

        private const float Sy = 0.2f;
        private const float Seed = 0.3f;
        private const float Roll = 1.0f;

        private sealed class Site
        {
            public float X, Z, T0, Rise, Life, Sway;
            public int L, Thick;
            public bool Popped;
        }

        private sealed class Rider
        {
            public float A, W;
        }

        private readonly uint[] _c;
        private readonly float _reach;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<Site> _sites = new List<Site>();
        private readonly List<Rider> _riders = new List<Rider>();
        private float _t;
        private bool _released;

        public PxHealAoe(uint[] palette = null, float reach = 104f, int seed = 6)
        {
            _c = PxColor.Fit(palette ?? PxHolyLib.Green, 8);
            _reach = reach;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _c[6], _c[5], _c[4] });
            _lights = new PxLights();

            // 十字破土点：散在地面，等环滚到才冒出来
            for (int i = 0; i < 26; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), d = _reach * (float)Math.Sqrt(_r.Range(0.04f, 0.92f));
                bool big = i % 5 < 2;
                _sites.Add(new Site
                {
                    X = (float)Math.Cos(a) * d,
                    Z = (float)Math.Sin(a) * d,
                    T0 = Passed(d) + _r.Range(0f, 0.06f),
                    Rise = _r.Range(18f, 34f),
                    Life = _r.Range(0.9f, 1.3f),
                    Sway = _r.Range(0f, PxMath.TAU),
                    L = big ? 3 + (i % 5 == 0 ? 1 : 0) : i % 5 == 2 ? 1 : 2,
                    Thick = big ? 3 : 1
                });
            }
            // 跟着环滚的小光
            for (int i = 0; i < 14; i++)
                _riders.Add(new Rider { A = (i / 14f) * PxMath.TAU + _r.Range(-0.2f, 0.2f), W = _r.Range(0.6f, 1.1f) * (i % 2 != 0 ? 1f : -1f) });
        }

        private float Front(float tt)
        {
            return tt < Seed ? 0f : _reach * PxMath.OutCubic(PxMath.Seg(tt, Seed, Seed + Roll));
        }

        private float Passed(float d)
        {
            return Seed + Roll * (1f - (float)Math.Pow(1f - Math.Min(0.999f, d / _reach), 1.0 / 3.0));
        }

        private static uint[] Sub(uint[] src, int start)
        {
            int n = src.Length - start;
            var o = new uint[n];
            Array.Copy(src, start, o, 0, n);
            return o;
        }

        private void Wash(PxPainter p)
        {
            float fr = Front(_t);
            if (fr < 2f || _t > 2.6f) return;
            p.Shade(-fr - 1f, -fr * Sy - 1f, fr + 1f, fr * Sy + 1f, (x, y, o) =>
            {
                float d = (float)Math.Sqrt(x * x + (y / Sy) * (y / Sy));
                if (d > fr) return;
                float age = _t - Passed(d);
                float k = (float)Math.Exp(-age / 0.35f) * PxMath.Smooth(fr, fr - 6f, d) * (1f - PxMath.Smooth(1.4f, 1.9f, _t));
                if (k < 0.04f) return;
                o.L = _c[4];
                o.K = 0.32f * k;
            });
        }

        private void Ring(PxPainter p, bool back)
        {
            if (_t < Seed) return;
            float u = PxMath.Seg(_t, Seed, Seed + Roll + 0.25f);
            float fr = Front(_t);
            float k = u < 0.7f ? 1f : (1f - u) / 0.3f;
            if (k <= 0f) return;
            Func<float, bool> keep = back ? (Func<float, bool>)PxHolyLib.Far : PxHolyLib.Near;
            PxSim.Band(p, 0f, 0f, fr, Sy, Math.Max(2f, 7f * (1f - u * 0.7f)), k, Sub(_c, 2), keep, _t < Seed + 0.08f);
            PxHolyLib.Oval(p, 0f, 0f, fr + 1f, (fr + 1f) * Sy, g => Math.Sin(g) > 0.3f ? PxColor.White : _c[6], k * (back ? 0.7f : 1f), keep);

            // 前沿一排微光刃随滚动上挑
            int n = (int)Math.Ceiling(fr * 0.9f);
            for (int j = 0; j < n; j++)
            {
                float g = (j / (float)n) * PxMath.TAU;
                bool near = Math.Sin(g) >= 0f;
                if (near == back || PxMath.Rand(j, (int)Math.Floor(_t * 20f)) > 0.45f) continue;
                float x = (float)Math.Cos(g) * fr, y = (float)Math.Sin(g) * fr * Sy;
                float h = (1f + PxMath.Rand(j, 7) * 4f) * k * (near ? 1f : 0.6f);
                for (int i = 1; i <= h; i++)
                    p.Dot(x, y - i, i > h - 1 ? PxColor.White : _c[6], k * (1.2f - i / (h + 1f)));
            }
            // 环上跟着的光
            foreach (var r in _riders)
            {
                float g = r.A + r.W * (_t - Seed) * 2.2f;
                bool near = Math.Sin(g) >= 0f;
                if (near == back) continue;
                float x = (float)Math.Cos(g) * fr, y = (float)Math.Sin(g) * fr * Sy;
                if (near) PxSim.Sparkle(p, x, y - 1f, 2f + ((float)Math.Sin(_t * 9f + r.A * 5f) > 0.3f ? 1f : 0f),
                    PxColor.White, _c[6], 0.35f * k);
                else p.Dot(x, y, _c[6], k);
            }
            if (!back)
                for (int i = 0; i < 8; i++)
                {
                    float g = (i / 8f) * PxMath.TAU;
                    p.Glow((float)Math.Cos(g) * fr, (float)Math.Sin(g) * fr * Sy - 2f, 16f, _c[4], 0.22f * k);
                }
        }

        private void Sprouts(PxPainter p, bool back)
        {
            foreach (var s in _sites)
            {
                float a = _t - s.T0;
                if (a < 0f || a > s.Life || (s.Z < 0f) != back) continue;
                float u = a / s.Life;
                float h = s.Rise * PxMath.OutCubic(u);
                float x = s.X + (float)Math.Sin(a * 4f + s.Sway) * 1.5f * u;
                float y = s.Z * Sy - 2f - h;
                float pop = PxMath.OutBack(PxMath.Clamp(a / 0.12f), 2.6f);
                float end = s.Life - 0.15f;
                int L = Math.Max(1, (int)Math.Round(s.L * pop - (back ? 1f : 0f)));
                if (a < 0.04f) PxSim.Sparkle(p, x, y, 3f, PxColor.White, _c[6], 0.5f);
                else if (a < end)
                    PxHolyLib.Plus(p, x, y, L, back && L < 3 ? 1 : s.Thick, back ? Sub(_c, 0) : _c,
                        back ? 0.8f : 1f, !back && (float)Math.Sin(a * 12f + s.Sway * 3f) > 0.8f);
                else
                {
                    float v = (a - end) / 0.15f;
                    int[,] diag = { { 1, 1 }, { 1, -1 }, { -1, 1 }, { -1, -1 } };
                    for (int d = 0; d < 4; d++)
                        p.Dot(x + diag[d, 0] * (2f + v * 5f), y + diag[d, 1] * (2f + v * 5f) - v * 2f,
                            v < 0.4f ? PxColor.White : _c[6], 1f - v);
                }
                // 上浮期间一根光丝还牵着地面
                if (u < 0.5f)
                    for (float j = 1f; j < h * (1f - u * 2f); j += 1.5f)
                        p.Dot(s.X, s.Z * Sy - 2f - h + j + 3f, _c[5],
                            (1f - j / h) * (1f - u * 2f) * (back ? 0.5f : 0.8f));
                p.Glow(x, y, 7f + L * 2f, _c[5], (back ? 0.2f : 0.34f) * (a < end ? 1f : 1f - (a - end) / 0.15f));
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            // 种粒收拢：地面碎光滑向一点，亮点渐强
            if (_t < Seed - 0.04f && _r.Chance(0.7f))
            {
                float a = _r.Range(0f, PxMath.TAU), D = _r.Range(24f, 48f);
                float x = (float)Math.Cos(a) * D, y = (float)Math.Sin(a) * D * Sy - _r.Range(1f, 8f);
                float T = _r.Range(0.16f, 0.24f), l = (float)Math.Sqrt(x * x + (y + 3f) * (y + 3f)) == 0f
                    ? 1f : (float)Math.Sqrt(x * x + (y + 3f) * (y + 3f));
                float v = (l * 3f) / ((float)Math.Exp(3f * T) - 1f);
                _ps.Spawn(PxKind.Streak, x, y, (-x / l) * v, ((-3f - y) / l) * v, T,
                    _r.Chance(0.5f) ? _c[6] : _c[5]);
            }
            if (!_released && _t >= Seed)
            {
                _released = true;
                _lights.Add(0f, -16f, 76f, _c[5], 0.85f, 0.55f);
                _lights.Add(0f, -6f, 28f, PxColor.White, 0.8f, 0.12f);
                for (int i = 0; i < 10; i++)
                    _ps.Spawn(PxKind.Mote, _r.Range(-2f, 2f), -_r.Range(2f, 10f), _r.Range(-25f, 25f),
                        -_r.Range(80f, 170f), _r.Range(0.3f, 0.6f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.6f, 1f));
                for (int i = 0; i < 16; i++)
                {
                    float a = _r.Range((float)Math.PI * 1.05f, (float)Math.PI * 1.95f), sp = _r.Range(40f, 120f);
                    _ps.Spawn(PxKind.Star, 0f, -3f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.4f, 0.8f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.6f, 2f));
                }
            }
            foreach (var s in _sites)
                if (!s.Popped && _t >= s.T0)
                {
                    s.Popped = true;
                    // 破土处一摊露水
                    for (int i = 0; i < 3; i++)
                        _ps.Spawn(PxKind.Star, s.X + _r.Range(-3f, 3f), s.Z * Sy - 1f, _r.Range(-10f, 10f),
                            -_r.Range(15f, 40f), _r.Range(0.3f, 0.6f), _r.Chance(0.5f) ? PxColor.White : _c[6],
                            _r.Range(0.5f, 1.2f), 0f, s.Z < 0f ? PxFlag.Back : PxFlag.None);
                }
            // 环后亮地上升起露水
            if (_t > Seed + 0.1f && _t < 1.9f && _r.Chance(0.35f))
            {
                float fr = Front(_t), a = _r.Range(0f, PxMath.TAU), d = fr * (float)Math.Sqrt(_r.Next());
                _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * d, (float)Math.Sin(a) * d * Sy - 1f,
                    _r.Range(-5f, 5f), -_r.Range(10f, 30f), _r.Range(0.5f, 1f), _c[5], 1f, 0f,
                    Math.Sin(a) < 0f ? PxFlag.Back : PxFlag.None);
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            Wash(p);
            Ring(p, true);
            Sprouts(p, true);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Ring(p, false);
            // 种粒：地面一点光脉动，松开时一记星芒
            if (_t < Seed)
            {
                float k = _t / Seed;
                PxSim.Sparkle(p, 0f, -3f, 2f + 4f * k * k, PxColor.White, _c[6], 0.3f + 0.4f * k);
                p.Glow(0f, -3f, 10f + 16f * k, _c[4], 0.5f * k);
            }
            else if (_t < Seed + 0.2f)
                PxSim.Flare(p, 0f, -3f, 22f * (float)Math.Pow(1f - (_t - Seed) / 0.2f, 1.5f), 1f - (_t - Seed) / 0.2f, Sub(_c, 3));

            // 松开时一道光柱自地面窜出，随后向上散开
            float g = PxMath.Seg(_t, Seed, Seed + 0.5f);
            if (g > 0f && g < 1f)
            {
                float top = -4f - 46f * PxMath.OutCubic(Math.Min(1f, g * 2.2f)) - 10f * g;
                float bot = -2f - 50f * PxMath.InQuad(PxMath.Seg(g, 0.35f, 1f));
                float w = 1f + 2.4f * (1f - g);
                if (bot - top > 2f)
                {
                    PxArt.Beam(p, 0f, bot, 0f, top, w * 2f, (u, v) => v < 0.45f ? PxColor.White : u > 0.8f ? _c[5] : _c[6], (u, v) => 1f);
                    p.GlowLine(0f, bot, 0f, top, 12f, _c[5], 0.55f * (1f - g));
                    PxSim.Sparkle(p, 0f, top, 4f * (1f - g) + 1f, PxColor.White, _c[6], 0.5f * (1f - g));
                }
            }
            Sprouts(p, false);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
