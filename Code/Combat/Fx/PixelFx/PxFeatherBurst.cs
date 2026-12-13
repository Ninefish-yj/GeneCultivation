using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 羽爆（上游 holy/feather-burst）：一团白雾爆开，甩出的羽毛急刹后边晃边沉、渐淡，绒絮随之飘散。
    /// 160×160、原点 (80,60)、时长 3s 一次性、暗色背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFeatherBurst : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("feather-burst", "羽爆", 160, 160, 80, 60, 3f, 30, "dark");

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#4a4560"), PxColor.Hex("#7a7494"), PxColor.Hex("#aaa5c2"),
            PxColor.Hex("#d6d3e6"), PxColor.Hex("#f4f3fa"), PxColor.White
        };

        private sealed class Lobe
        {
            public float X, Y, R0, R1, Life;
        }

        private readonly uint[] _f;
        private readonly uint _g;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxHolyLib.Feathers _loose;
        private readonly List<Lobe> _lobes = new List<Lobe>();
        private float _t;

        public PxFeatherBurst(uint[] palette = null, string glow = "#fff0c0", int seed = 4)
        {
            _f = PxColor.Fit(palette ?? DefaultPalette, 6);
            _g = PxColor.Hex(glow);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { PxColor.White, _f[4], _f[3], _f[2] });
            _lights = new PxLights();
            _loose = new PxHolyLib.Feathers(_r, 1e6f);

            // 爆开的柔瓣：自中心点甩出，鼓起又变薄
            for (int i = 0; i < 11; i++)
            {
                float a = (i / 11f) * PxMath.TAU + _r.Range(-0.25f, 0.25f), d = _r.Range(5f, 14f);
                _lobes.Add(new Lobe
                {
                    X = (float)Math.Cos(a) * d,
                    Y = (float)Math.Sin(a) * d * 0.8f,
                    R0 = _r.Range(2.5f, 4f),
                    R1 = _r.Range(6f, 9.5f),
                    Life = _r.Range(0.45f, 0.8f)
                });
            }

            // 主羽：扇形甩出
            for (int i = 0; i < 20; i++)
            {
                float a = (i / 20f) * PxMath.TAU + _r.Range(-0.15f, 0.15f), sp = _r.Range(110f, 230f);
                float up = (float)Math.Sin(a) < 0f ? 0.7f : 0.9f;
                _loose.Add((float)Math.Cos(a) * 3f, (float)Math.Sin(a) * 3f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * up - 20f,
                    a + _r.Range(-0.5f, 0.5f), _r.Range(10f, 14f), _r.Range(2.6f, 3.4f),
                    _r.Range(1.9f, 2.6f), _r.Range(0f, 0.03f), false, 0f,
                    _r.Range(26f, 38f), _r.Range(8f, 13f));
            }
            // 小羽与绒絮，慢一些
            for (int i = 0; i < 10; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(50f, 130f);
                _loose.Add(0f, 0f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 20f,
                    _r.Range(0f, PxMath.TAU), _r.Range(6f, 8f), _r.Range(1.8f, 2.2f),
                    _r.Range(1.6f, 2.4f), 0f, true, 0f, _r.Range(18f, 28f), 0f);
            }
            for (int i = 0; i < 26; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(30f, 140f);
                _ps.Spawn(PxKind.Flake, _r.Range(-3f, 3f), _r.Range(-3f, 3f),
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 15f, _r.Range(1.4f, 2.6f),
                    _r.Chance(0.6f) ? PxColor.White : _f[4], _r.Range(0.6f, 1.6f));
            }
            for (int i = 0; i < 10; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(60f, 160f);
                _ps.Spawn(PxKind.Star, 0f, 0f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    _r.Range(0.3f, 0.6f), _r.Chance(0.5f) ? PxColor.White : _g, _r.Range(0.8f, 2.2f));
            }
            _lights.Add(0f, 0f, 50f, _g, 0.75f, 0.45f);
            _lights.Add(0f, 0f, 20f, PxColor.White, 0.7f, 0.1f);
        }

        public void Update(float dt)
        {
            _t += dt;
            // 羽毛翻转时接住光
            if (_t > 0.3f && _t < 2.2f && _loose.Count > 0 && _r.Chance(0.14f))
            {
                var q = _loose.List[(int)Math.Floor(_r.Next() * _loose.Count)];
                if (q.Delay <= 0f)
                    _ps.Spawn(PxKind.Star, q.X + _r.Range(-2f, 2f), q.Y + _r.Range(-1f, 1f), 0f, 0f,
                        _r.Range(0.2f, 0.4f), _r.Chance(0.5f) ? PxColor.White : _g, _r.Range(1f, 2.2f));
            }
            _ps.Update(dt);
            _loose.Update(dt);
            _lights.Update(dt);
        }

        private void Puff(PxPainter p)
        {
            foreach (var l in _lobes)
            {
                float u = _t / l.Life;
                if (u >= 1f) continue;
                float e = PxMath.OutCubic(u);
                float x = l.X * (0.4f + e * 1.3f), y = l.Y * (0.4f + e * 1.3f) - u * 5f;
                float r = (l.R0 + (l.R1 - l.R0) * PxMath.OutCubic(Math.Min(1f, u * 3f))) * (1f - PxMath.InQuad(u));
                if (r < 0.6f) continue;
                p.Circle(x, y, r + 0.8f, _f[2]);
                PxHolyLib.CircleTint(p, x, y, r, (d, a) =>
                    d > 0.55f && (float)Math.Sin(a + 0.8f) > 0.3f ? _f[3]
                    : d < 0.45f && (float)Math.Sin(a + 0.8f) < -0.2f ? PxColor.White : _f[4]);
            }
        }

        public void DrawBack(PxPainter p)
        {
            _loose.Draw(p, _f, "back");
            _ps.Draw(p, "back");
            Puff(p);
        }

        public void Draw(PxPainter p)
        {
            // 爆开：白闪与一圈气浪
            if (_t < 0.07f) p.Circle(0f, 0f, 9f * (1f - _t / 0.14f), PxColor.White);
            if (_t < 0.25f)
            {
                float u = _t / 0.25f;
                PxArt.Ring(p, 0f, 0f, 6f + 24f * PxMath.OutCubic(u), Math.Max(1f, 2.5f * (1f - u)),
                    (v, ang) => v > 0.5f ? PxColor.White : PxColor.Mix(_f[4], _g, 0.4f), (v, ang) => 1.1f - u);
            }
            if (_t < 0.2f) PxSim.Sparkle(p, 0f, 0f, 10f * (1f - _t / 0.2f), PxColor.White, _g, 0.6f);
            // 爆开的暖意留片刻
            p.Glow(0f, 4f, 46f, _g, 0.28f * (1f - PxMath.Smooth(0f, 1.3f, _t)));
            _loose.Draw(p, _f, "front");
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
