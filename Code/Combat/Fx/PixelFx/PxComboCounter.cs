using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 连击计数（上游 src/fx/ui/combo-counter.js 的移植）：x5 COMBO 沿速度线冲入、拖影、砸停，
    /// 白闪一圈火花；停留时计时条排空，最后右扫离场。208×100、原点 (104,50)、时长 1.45s、暗底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxComboCounter : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("combo-counter", "连击计数",
            208, 100, 104, 50, 1.45f, 30, "dark");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#1a0516"), PxColor.Hex("#3d0a33"), PxColor.Hex("#701560"), PxColor.Hex("#b0228f"),
            PxColor.Hex("#f53cd1"), PxColor.Hex("#ff86e6"), PxColor.Hex("#ffd2f6"), PxColor.Hex("#ffffff")
        };

        private const float Hit = 0.1f, Beat = 0.5f, Out = 1.1f;
        private const int Bs = 4, Ls = 2, Base = 12;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxUiLib.UiWord _big, _lab;
        private readonly float _w;
        private readonly List<float[]> _spikes = new List<float[]>();
        private readonly uint _shadow;

        private float _t;
        private bool _hit, _out;

        public PxComboCounter(uint[] palette = null, int count = 5, string label = "COMBO", int seed = 6)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _c[7], _c[6], _c[5], _c[3] });
            _lights = new PxLights();
            _big = PxUiLib.Spell("x" + count);
            _lab = PxUiLib.Spell(label);
            _w = _big.W * Bs + 4 + _lab.W * Ls;
            _shadow = PxColor.Scale(_c[0], 0.5f);
            for (int i = 0; i < 10; i++)
                _spikes.Add(new[] { (i / 10f) * PxMath.TAU + _r.Range(-0.15f, 0.15f), _r.Range(14f, 24f) });
        }

        private float XAt(float tt)
        {
            tt = Math.Max(0f, tt);
            if (tt < Hit) return -32f * (float)Math.Pow(1 - tt / Hit, 2);
            if (tt < Out) return 7f * (float)Math.Exp(-(tt - Hit) * 18f) * (float)Math.Sin((tt - Hit) * 34f);
            float u = PxMath.Seg(tt, Out, Out + 0.2f);
            return u < 0.3f ? -4f * PxMath.OutQuad(u / 0.3f) : -4f + 24f * PxMath.InQuad((u - 0.3f) / 0.7f);
        }

        private void SpeedLines(PxPainter p, float tt, float k, int dir)
        {
            if (k <= 0.02f) return;
            int f = (int)Math.Floor(tt * 30);
            for (int i = 0; i < 18; i++)
            {
                if (PxMath.Rand(f, i, 3) > k) continue;
                float y = (float)Math.Round((PxMath.Rand(f, i, 1) - 0.5f) * 60f);
                float L = 16f + PxMath.Rand(f, i, 2) * 50f;
                float x = (PxMath.Rand(f, i, 4) - 0.5f) * 190f;
                float x0 = Math.Max(-100f, x - L / 2), x1 = Math.Min(100f, x + L / 2);
                p.Line(x0, y, x1, y, u =>
                {
                    float q = dir > 0 ? u : 1 - u;
                    return q > 0.75f ? PxColor.White : q > 0.35f ? _c[6] : _c[4];
                }, u =>
                {
                    float q = dir > 0 ? u : 1 - u;
                    return q < 0.25f ? 0.6f : 1f;
                });
            }
        }

        private List<PxUiLib.UiItem> Layout(float dx, float stretch, float pulse, float flash, float a)
        {
            var items = new List<PxUiLib.UiItem>();
            float bs = Bs * (1 + 0.12f * pulse);
            float bx = -_w / 2f + dx - (_big.W * Bs * (stretch - 1f)) / 2f;
            float by = Base - 7f * bs;
            foreach (var L in _big.Letters)
            {
                if (L.G == null) continue;
                items.Add(new PxUiLib.UiItem
                {
                    G = L.G, X = bx + L.X * Bs * stretch, Y = by, Sx = Bs * stretch, Sy = bs,
                    Slant = 1f, Flash = flash, A = a
                });
            }
            float lx = -_w / 2f + dx + _big.W * Bs * stretch + 4;
            foreach (var L in _lab.Letters)
            {
                if (L.G == null) continue;
                items.Add(new PxUiLib.UiItem
                {
                    G = L.G, X = lx + L.X * Ls * stretch, Y = Base - 7f * Ls, Sx = Ls * stretch, Sy = Ls,
                    Slant = 0.5f, Flash = flash, A = a
                });
            }
            return items;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_hit && _t >= Hit)
            {
                _hit = true;
                _lights.Add(0f, 0f, 70f, _c[5], 0.7f, 0.4f);
                _lights.Add(-20f, 0f, 34f, PxColor.White, 0.8f, 0.1f);
                for (int i = 0; i < 26; i++)
                {
                    float an = _r.Range(-1.2f, 1.2f) + (_r.Chance(0.3f) ? (float)Math.PI : 0f);
                    float sp = _r.Range(120f, 300f);
                    _ps.Spawn(PxKind.Spark, _r.Range(-20f, 20f), _r.Range(-8f, 8f),
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp * 0.6f - 20f, _r.Range(0.12f, 0.3f));
                }
            }
            if (_t > Beat && _t < Out && _r.Chance(0.1f))
            {
                float x = -_w / 2f + _r.Range(0f, _big.W * Bs);
                float y = Base - _r.Range(0f, 30f);
                _ps.Spawn(PxKind.Star, x, y, _r.Range(-10f, 10f), -_r.Range(5f, 20f),
                    _r.Range(0.25f, 0.45f), _r.Pick(new[] { _c[7], _c[6] }), _r.Chance(0.3f) ? 1.6f : 0.6f);
            }
            if (!_out && _t >= Out + 0.06f)
            {
                _out = true;
                for (int i = 0; i < 10; i++)
                    _ps.Spawn(PxKind.Mote, _r.Range(-50f, 30f), _r.Range(-14f, 10f),
                        _r.Range(220f, 320f), _r.Range(-10f, 10f), _r.Range(0.06f, 0.14f),
                        _r.Pick(new[] { _c[7], _c[6] }), 1f);
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            var (sx, sy) = PxUiLib.Shake(_t, 3f, Hit, 0.25f, 6);
            float kLines = _t < Hit ? 1f : _t < Out ? Math.Max(0f, 1f - (_t - Hit) / 0.35f) * 0.9f
                : PxMath.Seg(_t, Out + 0.04f, Out + 0.12f) * (1f - PxMath.Seg(_t, Out + 0.18f, Out + 0.3f));
            SpeedLines(p, _t, kLines, _t >= Out ? -1 : 1);

            float hk = _t - Hit;
            if (hk >= 0 && hk < 0.07f)
            {
                float cx = -_w / 2f + (_big.W * Bs) / 2f;
                float k = hk < 0.035f ? 1f : 1.3f;
                foreach (var sp in _spikes)
                {
                    float ca = (float)Math.Cos(sp[0]) * 1.4f, sa = (float)Math.Sin(sp[0]);
                    if (k == 1f)
                        PxArt.Beam(p, cx, 0f, cx + ca * sp[1], sa * sp[1], 3f,
                            (u, v) => u < 0.5f ? PxColor.White : _c[6], (u, v) => 1f);
                    else
                        p.Line(cx + ca * sp[1] * 0.5f, sa * sp[1] * 0.5f, cx + ca * sp[1] * k, sa * sp[1] * k, _c[5]);
                }
            }
            float rk = (_t - Hit) / 0.32f;
            if (rk > 0 && rk < 1f)
            {
                float r = 20f + 34f * PxMath.OutCubic(rk);
                p.Ellipse(sx, sy, r * 1.5f, r * 0.75f, rk < 0.3f ? PxColor.White : _c[5], 1.25f - rk);
            }
            _ps.Draw(p);

            float x = XAt(_t);
            bool moving = _t < Hit || _t > Out + 0.06f;
            float stretch = moving ? (_t < Hit ? 1.22f : 1.12f) : 1f;
            float pulse = (float)Math.Exp(-Math.Pow((_t - Beat) / 0.05f, 2));
            float flash = (_t >= Hit && _t < Hit + 0.07f) || pulse > 0.6f ? 1f : 0f;
            float a = _t > Out ? 1f - PxMath.Seg(_t, Out + 0.08f, Out + 0.2f) : _t < 0.035f ? 0.5f : 1f;

            if (moving && a > 0f)
            {
                foreach (var (lag, col) in new[] { (0.03f, _c[2]), (0.015f, _c[3]) })
                {
                    var items = Layout(XAt(_t - (_t < Hit ? lag : -lag)) + sx, stretch, pulse, 0f, a);
                    PxUiLib.DrawWord(p, items, new PxUiLib.UiStyle
                    {
                        Fill = new[] { col }, Edge = col, Under = col, Outline = 0u, Shadow = 0u
                    });
                }
            }
            if (a > 0f)
            {
                float sh = PxMath.Seg(_t, 0.62f, 0.86f);
                var items = Layout(x + sx, stretch, pulse, flash, a);
                PxUiLib.DrawWord(p, items, new PxUiLib.UiStyle
                {
                    Fill = new[] { _c[4], _c[5], _c[6], _c[7] },
                    Edge = PxColor.White, Under = _c[3], Outline = _c[0], Ow = 2, Shadow = _shadow,
                    Shine = sh > 0f && sh < 1f ? -_w / 2f - 10f + (_w + 24f) * sh : (float?)null,
                    ShineY = Base - 28f, Glint = _c[6]
                });
                float bk = PxMath.Seg(_t, Hit + 0.1f, Hit + 0.2f) * (_t > Out ? 0 : 1);
                if (bk > 0f)
                {
                    float bw = _w * bk, left = 1f - PxMath.Seg(_t, Hit + 0.2f, Out);
                    float bx = -_w / 2f + x + sx, by = Base + 5 + sy;
                    p.Rect(bx - 1f, by - 1f, bw + 2f, 4f, _c[0]);
                    p.Rect(bx, by, bw, 2f, _c[1]);
                    if (left > 0f)
                    {
                        p.Rect(bx, by, bw * left, 2f, _c[5]);
                        p.Rect(bx, by, bw * left, 1f, _c[6]);
                        p.Px(bx + bw * left - 1f, by, PxColor.White);
                    }
                }
            }
            p.Glow(sx - 20f, 0f, 60f, _c[4], 0.2f * a + (_t >= Hit && _t < Hit + 0.15f ? 0.5f * (1f - (_t - Hit) / 0.15f) : 0f) + 0.25f * pulse);
            float g = (_t - 0.86f) / 0.22f;
            if (g > 0 && g < 1f) PxSim.Sparkle(p, -_w / 2f + _w - 2, Base - 14f, 6f * (float)Math.Sin(g * Math.PI), _c[7], _c[5], 0.5f);
            _lights.Draw(p);
        }
    }
}
