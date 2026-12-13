using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暴击数字（上游 src/fx/ui/crit-number.js 的移植）：CRIT 128! 巨大白闪砸入锯齿星芒，硬震 +
    /// 速度线，冷却成火色，停留扫光后爆成火花。152×120、原点 (76,60)、时长 1.5s、暗底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCritNumber : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("crit-number", "暴击数字",
            152, 120, 76, 60, 1.5f, 30, "dark");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#2a0710"), PxColor.Hex("#5e0f16"), PxColor.Hex("#a3191c"), PxColor.Hex("#e0401c"),
            PxColor.Hex("#ff7b22"), PxColor.Hex("#ffb93b"), PxColor.Hex("#ffe68a"), PxColor.Hex("#ffffff")
        };

        private const float Fold = 0.92f, TagOut = 0.98f, Pop = 1.06f, Sx = 1.3f, Ns = 4f, Ny = 5f;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly PxUiLib.UiWord _num, _lab;
        private readonly List<float[]> _tips = new List<float[]>();
        private readonly List<float[]> _lines = new List<float[]>();
        private readonly uint _shadow;

        private float _t;
        private bool _slammed, _stamped, _popped, _tagGone;

        private static float Reach(float v, float d)
        {
            return v <= d * 2.2f ? 9f : -(float)Math.Log(1 - (d * 2.2f) / v) / 2.2f;
        }

        public PxCritNumber(uint[] palette = null, string text = "128!", string label = "CRIT", int seed = 3)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _c[7], _c[6], _c[5], _c[3] });
            _bits = new PxBits();
            _lights = new PxLights();
            _num = PxUiLib.Spell(text);
            _lab = PxUiLib.Spell(label, "mini");
            _shadow = PxColor.Scale(_c[0], 0.5f);
            for (int i = 0; i < 13; i++)
                _tips.Add(new[] { _r.Range(0.86f, 1.12f), _r.Range(-0.06f, 0.06f) });
            for (int i = 0; i < 18; i++)
                _lines.Add(new[] { (i / 18f) * PxMath.TAU + _r.Range(-0.1f, 0.1f), _r.Range(31f, 34f), _r.Range(8f, 15f) });
        }

        private void Starburst(PxPainter p, float cx, float cy, float R, float rot, float heat, float boil, float a)
        {
            if (R < 2 || a <= 0) return;
            int n = _tips.Count;
            var V = new List<float[]>();
            for (int i = 0; i < n * 2; i++)
            {
                float an = rot + (i * (float)Math.PI) / n;
                float r = R * (i % 2 != 0 ? 0.6f + _tips[i >> 1][1] : _tips[i >> 1][0] * (1 + 0.14f * (PxMath.Rand((int)boil, i) - 0.5f)));
                V.Add(new[] { (float)Math.Cos(an) * r, (float)Math.Sin(an) * r, an });
            }
            float step = (float)Math.PI / n;
            float Edge(float dx, float dy)
            {
                float an = (float)Math.Atan2(dy, dx) - rot;
                an -= (float)Math.Floor(an / PxMath.TAU) * PxMath.TAU;
                int i = Math.Min(V.Count - 1, (int)Math.Floor(an / step));
                var x0 = V[i]; var x1 = V[(i + 1) % V.Count];
                float ex = x1[0] - x0[0], ey = x1[1] - x0[1];
                float den = dx * ey - dy * ex;
                if (Math.Abs(den) < 1e-9f) return (float)Math.Sqrt(x0[0] * x0[0] + x0[1] * x0[1]);
                return (x0[0] * ey - x0[1] * ex) / den;
            }
            float M = R * 1.15f + 2;
            p.Shade(cx - M * Sx, cy - M, cx + M * Sx, cy + M, (x, y, o) =>
            {
                float dx = (x - cx) / Sx, dy = y - cy, d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d < 0.01f) { o.C = PxColor.White; o.A = a; return; }
                float L = Edge(dx / d, dy / d);
                float gap = (L - d) * (1 + 0.3f * Math.Abs(dx / d));
                float q = d / L;
                if (gap < 0) return;
                o.A = a;
                if (heat > 0.85f) { o.C = gap < 1 ? _c[6] : PxColor.White; return; }
                if (gap < 1) { o.C = _c[1]; return; }
                if (gap < 2.2f) { o.C = heat > 0.3f ? PxColor.White : _c[6]; return; }
                if (gap < 3.4f) { o.C = heat > 0.3f ? _c[6] : _c[5]; return; }
                if (gap >= 6 && gap < 7) { o.C = heat > 0.5f ? PxColor.White : _c[4]; return; }
                float sp = Math.Abs(((float)Math.Floor((Math.Atan2(dy, dx) - rot) / PxMath.TAU) * n + 0.5f) % 1 - 0.5f) *
                           (PxMath.TAU / n) * d;
                if (sp < 0.6f && q > 0.25f) { o.C = heat > 0.5f ? PxColor.White : q > 0.6f ? _c[5] : _c[4]; return; }
                int idx = (int)Math.Round((q > 0.72f ? 3 : q > 0.45f ? 4 : 5) - heat * 5);
                var ramp = new[] { PxColor.White, _c[6], _c[5], _c[4], _c[3], _c[2] };
                o.C = idx <= 0 ? PxColor.White : ramp[Math.Min(ramp.Length - 1, idx)];
            });
        }

        private void Tag(PxPainter p, float x, float y, float w, float h, float lean)
        {
            p.Shade(x - 1f, y - 1f, x + w + lean + 1f, y + h + 1f, (px, py, o) =>
            {
                float lx = px - x - lean * ((y + h - py) / h);
                if (py < y || py > y + h || lx < 0 || lx > w) return;
                if (lx < 1 || lx > w - 1 || py < y + 1 || py > y + h - 1) { o.C = _c[0]; return; }
                o.C = py < y + 2 ? _c[4] : py < y + h * 0.55f ? _c[3] : _c[2];
            });
        }

        private void SpeedLines(PxPainter p, float tt)
        {
            float k = tt / 0.24f;
            if (k <= 0 || k >= 1) return;
            foreach (var l in _lines)
            {
                float r0 = l[1] * (1 + 0.5f * PxMath.OutExpo(k));
                float r1 = r0 + l[2] * (1 - k) + 2f;
                float ca = (float)Math.Cos(l[0]) * 1.2f, sa = (float)Math.Sin(l[0]) * 0.92f;
                p.Line(ca * r0, sa * r0, ca * r1, sa * r1, u => u > 0.5f || k < 0.3f ? PxColor.White : _c[6]);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            float end = Meta.Duration - 0.05f;
            if (!_slammed)
            {
                _slammed = true;
                _lights.Add(0f, 0f, 70f, PxColor.White, 0.9f, 0.16f);
                _lights.Add(0f, 0f, 60f, _c[4], 0.45f, 0.5f);
                for (int i = 0; i < 30; i++)
                {
                    float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(140f, 300f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(an) * 8f, (float)Math.Sin(an) * 6f,
                        (float)Math.Cos(an) * sp * 1.15f, (float)Math.Sin(an) * sp - 40f,
                        Math.Min(_r.Range(0.12f, 0.32f), Reach(sp * 1.15f, 40)));
                }
                for (int i = 0; i < 10; i++)
                {
                    float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(90f, 170f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard,
                        X = (float)Math.Cos(an) * 10f, Y = (float)Math.Sin(an) * 7f,
                        VX = (float)Math.Cos(an) * sp * 1.15f, VY = (float)Math.Sin(an) * sp - 60f,
                        G = 0.35f, Drag = 1.6f, Life = Math.Min(_r.Range(0.3f, 0.5f), end - _t),
                        A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-24f, 24f),
                        S = _r.Range(2f, 3.5f), Col = _r.Pick(new[] { _c[7], _c[6], _c[5] })
                    });
                }
            }
            if (!_stamped && _t >= 0.09f)
            {
                _stamped = true;
                _lights.Add(-4f, -20f, 30f, _c[6], 0.5f, 0.2f);
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Star, -4f + _r.Range(-16f, 16f), -20f + _r.Range(-4f, 4f),
                        _r.Range(-40f, 40f), _r.Range(-30f, 10f), _r.Range(0.2f, 0.4f), _c[6], _r.Range(0.5f, 1.4f));
            }
            if (!_tagGone && _t >= TagOut)
            {
                _tagGone = true;
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Star, -10f + _r.Range(-16f, 16f), -14f + _r.Range(-5f, 5f),
                        _r.Range(-50f, 50f), -_r.Range(10f, 60f), _r.Range(0.25f, 0.4f),
                        _r.Pick(new[] { _c[7], _c[6] }), i != 0 ? 0.6f : 1.6f);
            }
            if (_t > 0.3f && _t < Fold - 0.1f && _r.Chance(0.07f))
            {
                float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(70f, 150f);
                _ps.Spawn(PxKind.Spark, (float)Math.Cos(an) * 30f * Sx, (float)Math.Sin(an) * 30f,
                    (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp - 30f,
                    Math.Min(_r.Range(0.12f, 0.26f), Reach(sp, 14)));
            }
            if (_t > 0.12f && _t < Fold && _r.Chance(0.16f))
            {
                float an = _r.Range(0f, PxMath.TAU), rr = _r.Range(14f, 28f);
                _ps.Spawn(PxKind.Ember, (float)Math.Cos(an) * rr * Sx, (float)Math.Sin(an) * rr,
                    _r.Range(-10f, 10f), -_r.Range(15f, 40f), Math.Min(_r.Range(0.5f, 0.9f), end - _t),
                    _c[5], _r.Range(1f, 2f));
            }
            if (!_popped && _t >= Pop + 0.05f)
            {
                _popped = true;
                _lights.Add(0f, 0f, 44f, _c[6], 0.7f, 0.25f);
                for (int i = 0; i < 14; i++)
                {
                    float an = (i / 14f) * PxMath.TAU + _r.Range(-0.15f, 0.15f), sp = _r.Range(60f, 130f);
                    _ps.Spawn(PxKind.Star, (float)Math.Cos(an) * 10f * Sx, (float)Math.Sin(an) * 7f,
                        (float)Math.Cos(an) * sp * Sx, (float)Math.Sin(an) * sp - 10f,
                        Math.Min(_r.Range(0.3f, 0.42f), end - _t),
                        _r.Pick(new[] { _c[7], _c[6], _c[5] }), i % 3 != 0 ? 0.6f : _r.Range(1.3f, 2.2f));
                }
                for (int i = 0; i < 8; i++)
                {
                    float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(120f, 240f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(an) * 6f, (float)Math.Sin(an) * 4f,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp - 30f,
                        Math.Min(Math.Min(_r.Range(0.15f, 0.3f), end - _t), Reach(sp, 40)));
                }
            }
            _ps.Update(dt);
            _bits.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        private static float SizeAt(float tt) => Ns + 3f * (float)Math.Exp(-tt * 26f) * (float)Math.Cos(tt * 38f);

        public void Draw(PxPainter p)
        {
            var (sx, sy) = PxUiLib.Shake(_t, 4f, 0f, 0.32f, 3);
            var (lx, ly) = PxUiLib.Shake(_t, 2f, 0.09f, 0.15f, 6);
            float grow = _t < 0.04f ? 1.25f : 1f + 0.1f * (float)Math.Exp(-(_t - 0.04f) * 14f);
            float fold = 1f - PxMath.InBack(PxMath.Seg(_t, Fold - 0.12f, Fold), 2.4f);
            float heat = _t < 0.035f ? 1f : PxMath.Clamp(1f - (_t - 0.035f) / 0.12f);
            float breathe = 1f + 0.04f * (float)Math.Sin(_t * 16f);
            if (fold > 0.02f)
                Starburst(p, sx, sy, 31f * grow * fold * breathe, -(float)Math.PI / 2f + 0.25f * _t, heat,
                    _t < 0.2f ? 0 : (int)Math.Floor(_t * 10f), 1f);
            SpeedLines(p, _t);
            float rk = _t / 0.26f;
            float rr = 30f + 22f * PxMath.OutCubic(rk);
            if (rk > 0 && rk < 1f)
                p.Ellipse(0f, 0f, rr * Sx, rr, rk < 0.35f ? PxColor.White : _c[6], 1.2f - rk);
            _bits.Draw(p);
            _ps.Draw(p);

            float s = SizeAt(_t), sxN = s, syN = s;
            float flash = _t < 0.035f ? 1f : _t < 0.07f ? 0.5f : 0f;
            float pu = (_t - Pop) / 0.05f;
            if (pu >= 1f)
            {
                float k = (_t - Pop - 0.05f) / 0.22f;
                if (k > 0 && k < 1f)
                {
                    float r2 = 6f + 22f * PxMath.OutCubic(k);
                    p.Ellipse(0f, 0f, r2 * Sx, r2, k < 0.4f ? PxColor.White : _c[6], 1.3f - k);
                }
            }
            else
            {
                float sq = PxMath.Seg(_t, Pop - 0.07f, Pop);
                if (sq > 0 && pu <= 0) { sxN = Ns * (1 + 0.14f * sq); syN = Ns * (1 - 0.12f * sq); }
                if (pu > 0) { sxN = syN = Ns * (1 + 0.25f * pu); flash = 1f; }
                float W = _num.W * sxN, H = 7f * syN;
                float x0 = sx - W / 2f - 3f, y0 = sy + Ny - H / 2f - 3f * PxMath.Smooth(0.15f, Fold, _t);
                var items = PxUiLib.WordItems(_num, x0, y0, sxN, syN, flash, 1f, 1f);
                float sh = PxMath.Seg(_t, 0.36f, 0.6f);
                PxUiLib.DrawWord(p, items, new PxUiLib.UiStyle
                {
                    Fill = new[] { _c[5], _c[6], _c[6], _c[7] }, Edge = PxColor.White, Under = _c[4],
                    Outline = _c[0], Ow = 2, Shadow = _shadow,
                    Shine = sh > 0 && sh < 1 ? x0 - 10f + (W + 26f) * sh : (float?)null,
                    ShineY = y0, Glint = _c[5]
                });
                float lk = _t - 0.06f, lo = PxMath.Seg(_t, TagOut - 0.05f, TagOut);
                if (lk > 0 && _t < TagOut)
                {
                    float ls = lk < 0.035f ? 3f : lk < 0.07f ? 1.8f : 2f * (1 + 0.15f * lo);
                    float LW = _lab.W * ls, lh = 5f * ls;
                    float lxo = sx + lx - 8f - LW / 2f, lyo = y0 - 3f - lh + ly - 2f * lo;
                    Tag(p, lxo - 4f, lyo - 3f, LW + 8f, lh + 5f, 3f);
                    var lit = PxUiLib.WordItems(_lab, lxo + 1f, lyo, ls, ls, lk < 0.035f ? 1f : 0f, 1f, 0.5f);
                    PxUiLib.DrawWord(p, lit, new PxUiLib.UiStyle
                    {
                        Fill = new[] { _c[6], _c[7], _c[7] }, Edge = PxColor.White, Under = _c[5], Outline = 0u, Shadow = _c[1]
                    });
                }
                float g = (_t - 0.6f) / 0.24f;
                if (g > 0 && g < 1f) PxSim.Sparkle(p, x0 + W - 2f, y0 + 1f, 6f * (float)Math.Sin(g * Math.PI), _c[6], _c[5], 0.6f);
            }
            float hold = PxMath.Smooth(0f, 0.1f, _t) * (1f - PxMath.Smooth(Fold - 0.1f, Pop + 0.1f, _t));
            p.Glow(sx, sy, 56f, _c[4], 0.14f * hold * (1 + 0.2f * (float)Math.Sin(_t * 16f)));
            if (_t < 0.12f) p.Glow(0f, 0f, 64f, PxColor.White, 0.8f * (1 - _t / 0.12f));
            _lights.Draw(p);
        }
    }
}
