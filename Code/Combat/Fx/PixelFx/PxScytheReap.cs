using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 镰刀收割（上游 melee/scythe-reap.js 的移植）：一道缓慢巨大的深色月牙扫过身前，刃缘苍白如鬼，
    /// 悬住后从尾段撕成卷曲的飘带与冷雾。184×116、原点 (84, 98)、时长 2.1s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 月牙与拖尾配方改编自 Sprite Fusion 的开源斩击，雾气改编自其冰与毒（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxScytheReap : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("scythe-reap", "镰刀收割",
            184, 116, 84, 98, 2.1f, 30, "ground");

        private const float Wind = 0.08f;
        private const float Sweep = 0.34f;
        private const float Hang = 0.14f;
        private const float Tear = 0.55f;
        private const float T0 = Wind;
        private const float T1 = Wind + Sweep;
        private const float T2 = T1 + Hang;
        private const float T3 = T2 + Tear;

        private sealed class Wisp
        {
            public float X, Y, VX, VY;
            public float Life, Max, Seed;
            public List<float[]> Pts = new List<float[]>();
            public bool Far;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMeleeLib.Swing _a;
        private readonly List<Wisp> _wisps = new List<Wisp>();
        private const float W = 21f;
        private float _t;
        private float _lastTear;

        public PxScytheReap() : this(null, 13) { }

        public PxScytheReap(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#07040c"), PxColor.Hex("#140a22"), PxColor.Hex("#24113a"),
                PxColor.Hex("#3b1d58"), PxColor.Hex("#5a3a82"), PxColor.Hex("#7fd6c0"),
                PxColor.Hex("#d8fff2"), PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 8);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, null, _c[5]);
            _lights = new PxLights();

            // 一道从右侧外、绕过身前扫到左侧的宽收割弧
            _a = new PxMeleeLib.Swing
            {
                Cx = 8f, Cy = -33f, R = 52f, Sy = 0.6f, K = 0.1f,
                Rot = 0.08f, A0 = -0.5f, Dir = 1, Span = 3.5f
            };
        }

        private float Head(float t)
        {
            return PxMeleeLib.InOutSine(PxMath.Clamp((t - T0) / Sweep));
        }

        private float TearK()
        {
            return PxMath.Smooth(T2, T3, _t);
        }

        private void AddWisp(float x, float y, bool far)
        {
            _wisps.Add(new Wisp
            {
                X = x, Y = y,
                VX = _rng.Range(-12f, 12f),
                VY = -_rng.Range(8f, 26f),
                Life = _rng.Range(0.5f, 0.9f),
                Max = 0f,
                Seed = _rng.Range(0f, 100f),
                Far = far
            });
        }

        public void Update(float dt)
        {
            _t += dt;
            // 动刃之前寒气先聚在刃上
            if (_t < Wind && _rng.Chance(0.5f))
            {
                var pt = PxMeleeLib.OnSwing(_a, _a.R - 4f, 0f);
                _ps.Spawn(PxKind.Vapour, pt[0] + _rng.Range(-14f, 14f), pt[1] + _rng.Range(-8f, 8f),
                    _rng.Range(-10f, 10f), _rng.Range(-6f, 6f),
                    _rng.Range(0.3f, 0.5f), _c[5], _rng.Range(1.5f, 2.5f));
            }
            // 刃划过途中掉出一点雾气
            if (_t > T0 && _t < T1 && _rng.Chance(0.5f))
            {
                var tr = PxMeleeLib.Travel(_a, _a.Span * Head(_t) * _rng.Range(0.75f, 1f));
                bool far = (float)Math.Sin(tr.A) < 0f;
                _ps.Spawn(PxKind.Vapour, tr.X, tr.Y, tr.Dx * 20f, -_rng.Range(4f, 14f),
                    _rng.Range(0.5f, 0.9f), _c[6], _rng.Range(2f, 3.5f), 0f, far ? PxFlag.Back : PxFlag.None);
            }
            // 撕散：月牙裂开处剥出飘带
            float k = TearK();
            for (float u = _lastTear; u < k * 1.15f; u += 0.022f)
            {
                float uu = Math.Min(1f, u) * _a.Span;
                var tmp = _a.Clone();
                tmp.R = _a.R - _rng.Range(0f, 8f);
                var tr = PxMeleeLib.Travel(tmp, uu);
                bool far = (float)Math.Sin(tr.A) < 0f;
                AddWisp(tr.X, tr.Y, far);
                if (_rng.Chance(0.5f))
                    _ps.Spawn(PxKind.Vapour, tr.X, tr.Y, _rng.Range(-10f, 10f), -_rng.Range(6f, 18f),
                        _rng.Range(0.55f, 0.85f), _rng.Chance(0.5f) ? _c[5] : _c[4],
                        _rng.Range(2.5f, 4.5f), 0f, far ? PxFlag.Back : PxFlag.None);
                if (_rng.Chance(0.2f))
                    _ps.Spawn(PxKind.Star, tr.X + _rng.Range(-3f, 3f), tr.Y + _rng.Range(-3f, 3f),
                        0f, -6f, _rng.Range(0.25f, 0.5f),
                        _rng.Chance(0.5f) ? _c[6] : PxColor.White,
                        _rng.Range(0.6f, 1.6f), 0f, far ? PxFlag.Back : PxFlag.None);
            }
            _lastTear = Math.Max(_lastTear, k * 1.15f);
            // 飘带上升、摆动、卷曲，身后拖一条渐隐细线
            for (int i = _wisps.Count - 1; i >= 0; i--)
            {
                var w = _wisps[i];
                w.Max += dt;
                if (w.Max > w.Life) { _wisps.RemoveAt(i); continue; }
                w.VY -= 30f * dt;
                w.VX += (float)Math.Sin(w.Max * 9f + w.Seed) * 120f * dt;
                w.VX -= w.VX * 2f * dt;
                w.VY -= w.VY * 1.2f * dt;
                w.X += w.VX * dt;
                w.Y += w.VY * dt;
                w.Pts.Add(new[] { w.X, w.Y });
                if (w.Pts.Count > 14) w.Pts.RemoveAt(0);
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        /// <summary>月牙刃：half=-1 远半（背层）、1 近半（前层）。</summary>
        private void Blade(PxPainter p, int half)
        {
            float U = _a.Span * Head(_t);
            float k = TearK();
            if (U < 0.02f || k >= 1f) return;
            uint[] ramp = half < 0
                ? new[] { _c[0], _c[0], _c[1], _c[2], _c[3], _c[4], _c[5], _c[6] }
                : _c;
            PxMeleeLib.Smear(p, _a, 0f, U, W, (u, r, o, a) =>
            {
                float v = u / U;
                float w = W * (float)Math.Pow(Math.Sin(Math.PI * (float)Math.Pow(v, 1.7f)), 0.55f);
                if (w < 0.5f) return;
                float q = (_a.R - r) / w;
                if (q < 0f || q > 1f) return;
                // 从尾段撕入：逐像素阈值的参差前缘
                float n = PxMath.Rand((int)Math.Floor(u * 40f), (int)Math.Floor(r), 7);
                if (k > 0f && (u / _a.Span) < k * 1.2f - n * 0.2f) return;
                int ci = q < 0.08f ? 7 : q < 0.16f ? 6 : q < 0.25f ? 5
                    : q < 0.4f ? 4 : q < 0.62f ? 3 : 2;
                o.C = ramp[_t > T1 && q < 0.2f ? ci - 1 : ci];
                o.A = Math.Min(1f, v / 0.25f);
            }, half);
            PxMeleeLib.GlowAlong(p, _a, _a.R - 2f, Math.Max(0f, k * 1.2f * _a.Span - 0.3f), U,
                14f, _c[5], (u) => 0.3f * (u / U), half, 0.25f);
        }

        /// <summary>飘带身后的细线：far 选远半/近半。</summary>
        private void Threads(PxPainter p, bool back)
        {
            foreach (var w in _wisps)
            {
                if (w.Far != back) continue;
                float life = 1f - w.Max / w.Life;
                for (int i = 1; i < w.Pts.Count; i++)
                {
                    float f = i / (float)w.Pts.Count;
                    uint c = f > 0.75f ? _c[6] : f > 0.4f ? _c[5] : _c[3];
                    p.Line(w.Pts[i - 1][0], w.Pts[i - 1][1], w.Pts[i][0], w.Pts[i][1], c, life * (0.3f + 0.7f * f));
                }
                if (life > 0.5f) p.Glow(w.X, w.Y, 5f, _c[5], 0.25f * life);
            }
        }

        public void DrawBack(PxPainter p)
        {
            Blade(p, -1);
            _ps.Draw(p, "back");
            Threads(p, true);
        }

        public void Draw(PxPainter p)
        {
            Blade(p, 1);
            // 刃尖起动时与停住时各闪一下冷光
            if (_t < Wind + 0.05f)
            {
                var pt = PxMeleeLib.OnSwing(_a, _a.R - 3f, 0f);
                PxSim.Sparkle(p, pt[0], pt[1], 6f * Math.Min(1f, _t / 0.04f)
                    * (1f - PxMath.Smooth(Wind - 0.02f, Wind + 0.05f, _t)), _c[6], _c[5], 0.45f);
            }
            float g = _t - T1 + 0.06f;
            if (g > 0f && g < 0.3f)
            {
                var pt = PxMeleeLib.OnSwing(_a, _a.R - 3f, _a.Span);
                PxSim.Sparkle(p, pt[0], pt[1], 9f * PxMath.OutBack(Math.Min(1f, g / 0.06f)) * (1f - g / 0.3f),
                    _c[6], _c[5], 0.55f);
            }
            _ps.Draw(p, "front");
            Threads(p, false);
            _lights.Draw(p);
        }
    }
}
