using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 命中火花（上游 impacts/hit-spark）：沿出拳方向的一长条十字闪光 + 白钻核心，
    /// 随后是一锥火星与烧红的碎屑，落地弹跳后熄灭。0.5s。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHitSpark : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("hit-spark", "命中火花", 136, 80, 44, 64, 0.5f, 30, "ground");

        private struct Ray
        {
            public float A, L, W;
        }

        private readonly uint[] _c;
        private readonly List<Ray> _rays = new List<Ray>();
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly float _aim;
        private const float X = 0f;
        private readonly float _y;
        private float _t;

        public PxHitSpark(uint[] palette = null, float height = 20f, float aim = 0.1f, int seed = 4)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 7);
            _aim = aim;
            _y = -height;
            var r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _c[6], _c[5], _c[4], _c[2] });
            _lights = new PxLights();

            float tilt = r.Range(-0.08f, 0.08f);
            _rays.Add(new Ray { A = aim + tilt, L = r.Range(33f, 37f), W = 2.2f });
            _rays.Add(new Ray { A = aim + (float)Math.PI + tilt, L = r.Range(8f, 10f), W = 2.2f });
            _rays.Add(new Ray { A = aim - (float)Math.PI / 2f + tilt, L = r.Range(15f, 18f), W = 2.6f });
            _rays.Add(new Ray { A = aim + (float)Math.PI / 2f + tilt, L = r.Range(10f, 12f), W = 2.3f });
            _rays.Add(new Ray { A = aim - (float)Math.PI / 4f + tilt, L = r.Range(5f, 7f), W = 1f });

            _lights.Add(X, _y, 38f, _c[4], 0.35f, 0.18f);
            _lights.Add(X + (float)Math.Cos(aim) * 10f, _y + (float)Math.Sin(aim) * 10f, 22f, _c[5], 0.45f, 0.1f);
            _lights.Add(X, -2f, 26f, _c[3], 0.22f, 0.22f);

            for (int i = 0; i < 9; i++)
            {
                float a = aim + r.Range(-0.6f, 0.6f) - 0.15f, v = r.Range(170f, 360f);
                _ps.Spawn(PxKind.Spark, X + 1f, _y, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v - 40f,
                    r.Range(0.25f, 0.45f), PxColor.White, 1f, i > 6 ? r.Range(0.01f, 0.03f) : 0f);
            }
            for (int i = 0; i < 6; i++)
            {
                float a = aim + r.Range(-1.1f, 0.5f) - 0.3f, v = r.Range(70f, 170f);
                uint[] chips = { _c[5], _c[4], _c[4], _c[3] };
                _ps.Spawn(PxKind.Grit, X + 1f, _y, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v - r.Range(30f, 80f),
                    r.Range(0.35f, 0.45f), chips[r.Int(0, chips.Length - 1)], 1f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            _ps.Update(dt);
            _lights.Update(dt);
        }

        private void Ray1(PxPainter p, float a, float len, float w, uint[] c, float from = 0f)
        {
            float cs = (float)Math.Cos(a), sn = (float)Math.Sin(a);
            for (float d = from * len; d <= len; d += 0.5f)
            {
                float u = d / len, hw = w * (float)Math.Pow(1f - u, 1.6);
                uint col = u < 0.3f ? PxColor.White : u < 0.62f ? c[5] : u < 0.88f ? c[4] : c[3];
                p.Px(X + cs * d, _y + sn * d, col);
                if (hw > 0.45f)
                    for (float o = 0.5f; o <= hw; o += 0.5f)
                    {
                        uint side = u < 0.3f && o < 1f ? c[5] : c[4];
                        p.Px(X + cs * d - sn * o, _y + sn * d + cs * o, side);
                        p.Px(X + cs * d + sn * o, _y + sn * d - cs * o, side);
                    }
            }
        }

        private void Diamond(PxPainter p, float r)
        {
            for (int dy = -(int)r - 1; dy <= (int)r + 1; dy++)
                for (int dx = -(int)r - 1; dx <= (int)r + 1; dx++)
                {
                    int m = Math.Abs(dx) + Math.Abs(dy);
                    if (m <= r) p.Px(X + dx, _y + dy, PxColor.White);
                    else if (m == r + 1) p.Px(X + dx, _y + dy, _c[3]);
                }
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            _ps.Draw(p);
            if (_t < 0.025f)
            {
                foreach (var r in _rays) Ray1(p, r.A, r.L, r.W, _c);
                Diamond(p, 4f);
            }
            else if (_t < 0.058f)
            {
                foreach (var r in _rays) Ray1(p, r.A, r.L * 1.2f, r.W * 0.55f, _c, 0.12f);
                Diamond(p, 3f);
            }
            else if (_t < 0.092f)
            {
                var r = _rays[0];
                Ray1(p, r.A, r.L * 1.3f, 0.6f, new[] { _c[0], _c[1], _c[2], _c[3], _c[3], _c[4] }, 0.4f);
            }

            float pop = (float)Math.Exp(-_t / 0.045f);
            if (pop > 0.02f)
            {
                p.Glow(X, _y, 22f, _c[4], 0.3f * pop);
                p.Glow(X, _y, 7f, PxColor.White, 0.15f * pop);
                p.GlowLine(X, _y, X + (float)Math.Cos(_aim) * 26f, _y + (float)Math.Sin(_aim) * 26f, 4f, _c[5], 0.25f * pop);
            }
            _lights.Draw(p);
        }
    }
}
