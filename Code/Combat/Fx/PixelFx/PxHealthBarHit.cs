using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 血条受击（上游 src/fx/ui/health-bar-hit.js 的移植）：分段血条一顿一沉，掉血段白闪并剥落碎块，
    /// 稳住后沿冒火的边回到底值，末尾收折。160×64、原点 (80,30)、时长 2.0s、暗底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHealthBarHit : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("health-bar-hit", "血条受击",
            160, 64, 80, 30, 2.0f, 30, "dark");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#1a0508"), PxColor.Hex("#4a0b12"), PxColor.Hex("#8c1420"), PxColor.Hex("#d42a2e"),
            PxColor.Hex("#ff5a4a"), PxColor.Hex("#ff9a86"), PxColor.Hex("#ffd8cc"), PxColor.Hex("#ffffff")
        };

        private const float Hit = 0.2f, Drain = 0.62f, Drained = 1.05f, Fold = 1.62f;
        private const float Bx = -48f, Bw = 104f, By = -4f, Bh = 8f;
        private const int Cells = 10;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly float _from, _to;
        private readonly uint _pale;
        private readonly uint _inkOutline, _inkRim, _inkTop, _inkBody, _inkLow;

        private float _t;
        private bool _hit;

        public PxHealthBarHit(uint[] palette = null, float from = 0.8f, float to = 0.45f, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _c[7], _c[6], _c[5], _c[3] });
            _bits = new PxBits();
            _lights = new PxLights();
            _from = PxMath.Clamp(from);
            _to = PxMath.Clamp(Math.Min(to, _from));
            _pale = PxColor.Mix(_c[6], PxColor.Hex("#ffe9a8"), 0.5f);
            _inkOutline = PxColor.Hex("#0d0a14");
            _inkRim = PxColor.Hex("#4a4060");
            _inkTop = PxColor.Hex("#2a2338");
            _inkBody = PxColor.Hex("#1e1929");
            _inkLow = PxColor.Hex("#141019");
        }

        private float GhostAt(float tt)
        {
            return tt < Drain ? _from : _from - (_from - _to) * PxMath.InOutQuad(PxMath.Seg(tt, Drain, Drained));
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_hit && _t >= Hit)
            {
                _hit = true;
                float mx = Bx + Bw * (_to + _from) / 2f;
                _lights.Add(mx, By + 4f, 50f, _c[5], 0.7f, 0.3f);
                _lights.Add(mx, By + 4f, 24f, PxColor.White, 0.6f, 0.08f);
                for (int i = 0; i < 12; i++)
                {
                    float x = Bx + Bw * _r.Range(_to, _from);
                    float an = -(float)Math.PI / 2f + _r.Range(-1.2f, 1.2f), sp = _r.Range(50f, 130f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard,
                        X = x, Y = By + _r.Range(1f, 7f),
                        VX = (float)Math.Cos(an) * sp, VY = (float)Math.Sin(an) * sp,
                        G = 0.45f, Drag = 1.2f, Life = _r.Range(0.35f, 0.6f),
                        A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-20f, 20f),
                        S = _r.Range(1.5f, 3f), Col = _r.Pick(new[] { _c[7], _c[6], _c[5], _c[4] })
                    });
                }
                for (int i = 0; i < 10; i++)
                {
                    float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(60f, 160f);
                    _ps.Spawn(PxKind.Spark, Bx + Bw * _r.Range(_to, _from), By + 4f,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp * 0.6f - 30f, _r.Range(0.12f, 0.26f));
                }
            }
            if (_t > Drain && _t < Drained && _r.Chance(0.5f))
            {
                float x = Bx + Bw * GhostAt(_t);
                _ps.Spawn(PxKind.Spark, x, By + _r.Range(1f, 7f), _r.Range(-20f, 60f), -_r.Range(20f, 70f),
                    _r.Range(0.1f, 0.22f));
            }
            _bits.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            var (jx, jy) = PxUiLib.Shake(_t, 3f, Hit, 0.28f, 3);
            float dip = _t > Hit ? (float)Math.Round(3f * Math.Exp(-(_t - Hit) * 10f) * Math.Cos((_t - Hit) * 24f)) : 0f;
            float open = PxMath.OutBack(PxMath.Seg(_t, 0f, 0.14f), 2f) *
                         (1f - PxMath.InBack(PxMath.Seg(_t, Fold, Fold + 0.18f), 2f));
            if (open > 0.04f)
            {
                float ox = jx, oy = jy + dip, h = 18f * open, y0 = -9f + (18f - h) / 2f;
                bool red = _t >= Hit && _t < Hit + 0.07f;
                var ink = new PxUiLib.UiPanelCol
                {
                    Outline = red ? _c[4] : _inkOutline,
                    Rim = red ? _c[6] : _inkRim,
                    Top = _inkTop, Body = _inkBody, Low = _inkLow
                };
                PxUiLib.Panel(p, Bx - 22f + ox, y0 + oy, Bw + 26f, h, ink, Math.Min(5f, h / 2f));
                if (open > 0.75f)
                {
                    float val = _t < Hit ? _from : _to;
                    float ghost = _t < Hit ? _from : GhostAt(_t);
                    bool white = _t >= Hit && _t < Hit + 0.07f;
                    p.Rect(Bx + ox, By + oy, Bw, Bh, _inkOutline);
                    p.Shade(Bx + ox, By + oy, Bx + Bw + ox, By + Bh + oy, (x, y, o) =>
                    {
                        float u = (x - Bx - ox) / Bw, v = y - By - oy;
                        if (u < val) { o.C = v < 1 ? _c[6] : v < 2 ? _c[5] : v < 5 ? _c[4] : v < 7 ? _c[3] : _c[2]; return; }
                        if (u < ghost) { o.C = white ? PxColor.White : v < 1 ? PxColor.White : v < 6 ? _pale : _c[5]; return; }
                        o.C = v < 1 ? PxColor.Hex("#2a2338") : PxColor.Hex("#191424");
                    });
                    for (int i = 1; i < Cells; i++)
                        p.Rect(Bx + ox + (float)Math.Round(Bw * i / Cells), By + oy, 1f, Bh, _inkOutline);
                    if (_t > Hit) p.Rect(Bx + ox + (float)Math.Round(Bw * val) - 1f, By + oy, 1f, Bh, _c[7]);
                    if (_t > Drain && _t < Drained)
                    {
                        float gx = Bx + ox + Bw * ghost;
                        p.Rect(gx - 1f, By + oy - 1f, 2f, Bh + 2f, PxColor.White);
                        p.Glow(gx, By + oy + 4f, 10f, _c[5], 0.6f);
                    }
                    p.Glow(Bx + ox + Bw * val * 0.5f, By + oy + 4f, Bw * 0.4f, _c[3], 0.12f);

                    float hk = _t - Hit;
                    float hop = hk > 0 ? (float)Math.Round(-3f * Math.Exp(-hk * 12f) * Math.Abs(Math.Cos(hk * 22f))) : 0f;
                    var pal = PxUiLib.HeartPal(_c);
                    PxArt.Sprite(p, PxUiLib.Heart, pal, Bx - 17f + ox, oy - 6f + hop);
                    if (hk > 0 && hk < 0.07f)
                    {
                        Func<char, uint> flash = ch =>
                        {
                            switch (ch)
                            {
                                case 'k': return 0u;
                                case 'w': case 'h': case 'o': case 'm': return PxColor.White;
                                case 'd': return _c[6];
                                default: return _c[5];
                            }
                        };
                        PxArt.Sprite(p, PxUiLib.Heart, flash, Bx - 17f + ox, oy - 6f + hop);
                    }
                    p.Glow(Bx - 11f + ox, oy, 10f, _c[4], 0.25f + (hk > 0 && hk < 0.2f ? 0.4f : 0f));
                    if (_t < Hit && (_t * 2.5f) % 1f < 0.3f)
                        PxSim.Sparkle(p, Bx - 14f + ox, oy - 3f, 2f, _c[7], _c[6], 0.3f);
                }
            }
            _bits.Draw(p);
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
