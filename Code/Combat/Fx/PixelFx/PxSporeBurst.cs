using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 孢子爆发（上游 nature/spore-burst.js 的移植）：毒蘑菇上顶鼓起、菌褶发光，压扁后喷出一团鼓胀发亮的孢子云。
    /// 212×132、原点 (106, 118)、时长 3.2s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 菌团改编自 Sprite Fusion 的开源毒雾（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSporeBurst : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("spore-burst", "孢子爆发",
            212, 132, 106, 118, 3.2f, 30, "ground");

        private const float GROW = 0.32f, PUFF = 0.8f, SINK = 2.15f;
        private static readonly float[][] Spots = new[]
        {
            new[] { -0.45f, 0.45f, 1.4f }, new[] { 0.1f, 0.72f, 1.8f }, new[] { 0.55f, 0.38f, 1.2f },
            new[] { -0.12f, 0.25f, 1f }, new[] { 0.3f, 0.12f, 0.9f }, new[] { -0.7f, 0.16f, 0.8f }
        };

        private readonly uint[] _k, _cs, _sm;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxNatureLib.Gas _gas;
        private readonly PxLights _lights;
        private float _t;
        private bool _puffed, _grown;

        public PxSporeBurst() : this(null, null, null, 9) { }

        public PxSporeBurst(uint[] palette, uint[] cap, uint[] stem, int seed)
        {
            _k = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#06141c"), PxColor.Hex("#0c2a34"), PxColor.Hex("#11484e"), PxColor.Hex("#17706a"),
                PxColor.Hex("#22a08a"), PxColor.Hex("#4cd0a8"), PxColor.Hex("#a8f4d0"), PxColor.Hex("#f0fff6")
            }, 8);
            _cs = PxColor.Fit(cap ?? new[]
            {
                PxColor.Hex("#1a0c1e"), PxColor.Hex("#3a1438"), PxColor.Hex("#62204e"), PxColor.Hex("#8e3462"),
                PxColor.Hex("#bc5276"), PxColor.Hex("#e88a96")
            }, 6);
            _sm = PxColor.Fit(stem ?? new[]
            {
                PxColor.Hex("#2a2230"), PxColor.Hex("#5a4e5e"), PxColor.Hex("#9a8e98"), PxColor.Hex("#d8ccd0"), PxColor.Hex("#f6eeee")
            }, 5);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _k[7], _k[6], _k[5], _k[4] }, _k[5]);
            _gas = new PxNatureLib.Gas();
            _lights = new PxLights();
        }

        private float G() => PxMath.OutBack(PxMath.Clamp(_t / GROW), 1.6f) * (1f - PxMath.InCubic(PxMath.Clamp((_t - SINK) / 0.45f)));
        private float Charge() => PxMath.Smooth(GROW, PUFF, _t);
        private (float, float) Shape()
        {
            if (_t < PUFF)
            {
                float k = Charge(), j = (float)Math.Sin(_t * 70f) * 0.04f * k;
                return (1f + 0.28f * k + j, 1f + 0.22f * k - j);
            }
            float e = _t - PUFF, sp = (float)Math.Exp(-e * 7f) * (float)Math.Cos(e * 26f);
            return (1f + 0.25f * sp, 1f - 0.35f * sp);
        }

        private void Toadstool(PxPainter p, float g, float sx, float sy, float glow, float sink)
        {
            float H = 17f * g, cw = 17f * sx * g, ch = 13f * sy * g, baseY = sink, top = baseY - H;
            if (g < 0.05f) return;
            for (int y = (int)Math.Floor(top); y <= Math.Min(0, (int)baseY); y++)
                for (int x = -4; x <= 4; x++)
                {
                    float w = 3f + ((y - top) / H) * 1f;
                    if (Math.Abs(x + 0.5f) > w) continue;
                    float q = (x + 0.5f + w) / (2f * w);
                    p.Px(x, y, Math.Abs(x + 0.5f) > w - 0.8f ? _sm[1] : q < 0.4f ? _sm[4] : q < 0.7f ? _sm[3] : _sm[2]);
                }
            float ring = top + H * 0.3f;
            if (ring <= 0f)
                for (int x = -5; x <= 5; x++)
                    p.Px(x, ring + (Math.Abs(x) > 3 ? 1 : 0), Math.Abs(x) > 4 ? _sm[1] : _sm[3]);
            float gy = top + 1f;
            if (gy <= 0f)
            {
                for (int x = (int)Math.Floor(-cw); x <= (int)Math.Ceiling(cw); x++)
                {
                    float d = Math.Abs(x + 0.5f) / cw;
                    if (d > 0.95f) continue;
                    p.Px(x, gy, d < 0.3f ? _cs[0] : (x & 1) != 0 ? _sm[2] : _sm[3]);
                    if (glow > 0.05f) p.Px(x, gy, glow > 0.6f && (x & 1) != 0 ? _k[7] : _k[5]);
                }
                if (glow > 0.05f) p.Glow(0f, gy + 2f, cw * 1.5f + 6f, _k[5], 0.5f * glow);
            }
            p.Shade(-cw - 1f, top - ch - 1f, cw + 1f, top + 1f, (x, y, o) =>
            {
                float dx = x / cw, dy = (top - y) / ch, d = dx * dx + dy * dy;
                if (dy < -0.12f || d > 1.12f || y > 0f) return;
                if (d > 1f) { o.C = _cs[0]; return; }
                int i = dx < -0.35f && dy > 0.45f ? 5 : dx < 0.05f && dy > 0.3f ? 4 : dy < 0.18f ? 2 : dx > 0.55f ? 2 : 3;
                foreach (var sp in Spots)
                {
                    float ex = (dx - sp[0]) * cw, ey = (dy - sp[1]) * ch;
                    if (ex * ex + ey * ey * 1.6f < sp[2] * sp[2] * g * g) i = ex < 0 && ey > 0 ? 9 : 8;
                }
                o.C = i == 9 ? _sm[4] : i == 8 ? _sm[3] : _cs[i];
            });
            p.Px(-cw * 0.45f, top - ch * 0.8f, _cs[5]);
        }

        public void Update(float dt)
        {
            _t += dt;
            float f = Math.Min(1f, dt * 120f);
            if (!_grown)
            {
                _grown = true;
                for (int i = 0; i < 10; i++)
                    _ps.Spawn(PxKind.Grit, _rng.Range(-4f, 4f), -1f, _rng.Range(-50f, 50f), -_rng.Range(40f, 120f),
                        _rng.Range(0.5f, 0.8f), _rng.Pick(new[] { _sm[1], _sm[2] }), 1f);
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Dust, _rng.Range(-4f, 4f), -1f, _rng.Sign() * _rng.Range(10f, 40f), -_rng.Range(4f, 12f),
                        _rng.Range(0.4f, 0.7f), _sm[1], _rng.Range(2f, 3f));
            }
            if (_t > GROW && _t < PUFF - 0.05f && _rng.Chance(0.25f * f))
            {
                float a = _rng.Range(PxMath.PI * 1.05f, PxMath.PI * 1.95f), d = _rng.Range(20f, 38f), x = (float)Math.Cos(a) * d, y = -18f + (float)Math.Sin(a) * d * 0.7f;
                _ps.Spawn(PxKind.Streak, x, y, -x * 3f, (-18f - y) * 3f, _rng.Range(0.2f, 0.3f), _k[6]);
            }
            if (!_puffed && _t >= PUFF)
            {
                _puffed = true;
                _lights.Add(0f, -22f, 30f, PxColor.White, 0.6f, 0.1f);
                _lights.Add(0f, -28f, 70f, _k[5], 0.55f, 0.9f);
                for (int i = 0; i < 30; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.1f, 1.1f), sp = _rng.Range(15f, 95f);
                    _gas.Add(_t, _rng.Range(-8f, 8f), -20f + _rng.Range(-3f, 3f), (float)Math.Cos(a) * sp * 1.3f,
                        (float)Math.Sin(a) * sp - 10f, _rng.Range(3f, 5f), _rng.Range(8f, 14f), _t + _rng.Range(1.6f, 2.2f), _rng.Range(5f, 10f));
                }
                for (int i = 0; i < 6; i++)
                {
                    float sd = _rng.Sign();
                    _gas.Add(_t, sd * _rng.Range(6f, 12f), -5f, sd * _rng.Range(30f, 70f), -_rng.Range(2f, 14f),
                        _rng.Range(2f, 3f), _rng.Range(4f, 6f), _t + _rng.Range(0.8f, 1.1f), _rng.Range(4f, 8f));
                }
                for (int i = 0; i < 40; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.4f, 1.4f), sp = _rng.Range(40f, 160f);
                    bool mote = _rng.Chance(0.5f); float k = mote ? 0.35f : 0.7f;
                    _ps.Spawn(mote ? PxKind.Mote : PxKind.Flake, _rng.Range(-5f, 5f), -20f, (float)Math.Cos(a) * sp * k,
                        (float)Math.Sin(a) * sp * k, _rng.Range(1f, 2f), _rng.Pick(new[] { _k[7], _k[6], _k[6], _k[5] }), _rng.Range(0.6f, 1.6f));
                }
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Star, _rng.Range(-20f, 20f), -_rng.Range(12f, 40f), 0f, -6f, _rng.Range(0.3f, 0.6f),
                        _k[7], _rng.Range(1f, 2.4f), _rng.Range(0.05f, 0.4f));
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Dust, _rng.Sign() * _rng.Range(4f, 10f), -1f, _rng.Sign() * _rng.Range(30f, 90f), -_rng.Range(2f, 10f),
                        _rng.Range(0.5f, 0.9f), _k[3], _rng.Range(2f, 3.5f));
            }
            if (_puffed && _t < 2.6f && _rng.Chance(0.12f * f))
                _ps.Spawn(PxKind.Flake, _rng.Range(-40f, 40f), -_rng.Range(30f, 70f), _rng.Range(-8f, 8f), _rng.Range(4f, 14f),
                    Math.Min(_rng.Range(0.9f, 1.5f), Meta.Duration - 0.05f - _t), _rng.Chance(0.5f) ? _k[7] : _k[6], _rng.Range(0.6f, 1.5f));
            if (_t > SINK && _t < SINK + 0.4f && _rng.Chance(0.15f * f))
                _ps.Spawn(PxKind.Dust, _rng.Range(-5f, 5f), -1f, _rng.Sign() * _rng.Range(10f, 30f), -_rng.Range(2f, 8f),
                    _rng.Range(0.3f, 0.5f), _sm[1], _rng.Range(1.5f, 2.5f));
            _gas.Prune(_t);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = Charge() * (1f - PxMath.Smooth(PUFF + 0.2f, PUFF + 1.2f, _t));
            if (k > 0f)
                for (int x = -20; x <= 20; x++)
                    p.Dot(x, 0, Math.Abs(x) < 10 ? _k[5] : _k[4], k * (1f - Math.Abs(x) / 21f));
            p.Glow(0f, -2f, 30f, _k[4], 0.25f * k);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            var (sx, sy) = Shape();
            float gl = _t < PUFF ? Charge() * (0.75f + 0.25f * (float)Math.Sin(_t * (20f + 30f * Charge()))) : Math.Max(0f, 1f - (_t - PUFF) * 1.5f);
            Toadstool(p, G(), sx, sy, gl, PxMath.InCubic(PxMath.Clamp((_t - SINK) / 0.45f)) * 20f);
            _gas.Draw(p, _t, _k[2], _k[4], _k[6], _k[7], 0.62f, _k[6]);
            if (_gas.List.Count > 0)
            {
                float cx = 0f, cy = 0f, n = 0f;
                foreach (var q in _gas.List)
                {
                    _gas.At(q, _t, out float gx, out float gy, out float gr, out float ga, out float u);
                    cx += gx * ga; cy += gy * ga; n += ga;
                }
                if (n > 0.2f) p.Glow(cx / n, cy / n, 46f, _k[5], Math.Min(0.32f, 0.03f * n));
            }
            float e = _t - PUFF;
            if (e > 0f && e < 0.1f) PxSim.Sparkle(p, 0f, -20f, 10f * (1f - e / 0.1f), _k[7], _k[6], 0.6f);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
