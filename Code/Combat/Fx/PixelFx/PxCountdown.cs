using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 倒计时（上游 src/fx/ui/countdown.js 的移植）：3、2、1 砸入燃烧计时环、抛火花，
    /// GO! 爆出成冲击波与射线。152×136、原点 (76,68)、时长 3.1s、暗底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCountdown : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("countdown", "倒计时",
            152, 136, 76, 68, 3.1f, 30, "dark");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#0a1030"), PxColor.Hex("#142a66"), PxColor.Hex("#1f4fae"), PxColor.Hex("#2f86e6"),
            PxColor.Hex("#5cc4ff"), PxColor.Hex("#a8e8ff"), PxColor.Hex("#e6fbff"), PxColor.Hex("#ffffff")
        };
        private static readonly uint[] DefaultGo =
        {
            PxColor.Hex("#0b2410"), PxColor.Hex("#16501c"), PxColor.Hex("#22882a"), PxColor.Hex("#3cc23a"),
            PxColor.Hex("#7ee84c"), PxColor.Hex("#c4ff8a"), PxColor.Hex("#f0ffd6"), PxColor.Hex("#ffffff")
        };

        private const float Step = 0.62f, R = 30f, Top = -(float)Math.PI / 2f;

        private readonly uint[] _c, _g;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps, _gs;
        private readonly PxLights _lights;
        private readonly List<PxUiLib.UiWord> _digits = new List<PxUiLib.UiWord>();
        private readonly PxUiLib.UiWord _word;
        private readonly List<float[]> _rays = new List<float[]>();
        private readonly int _n;
        private readonly float _go, _out;

        private float _t;
        private int _beat = -1;
        private bool _went, _popped;

        private static float Reach(float v, float d)
        {
            return v <= d * 2.2f ? 9f : -(float)Math.Log(1 - (d * 2.2f) / v) / 2.2f;
        }

        public PxCountdown(uint[] palette = null, uint[] go = null, int from = 3, string word = "GO!", int seed = 5)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _g = PxColor.Fit(go ?? DefaultGo, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _c[7], _c[6], _c[5], _c[3] });
            _gs = new PxParticles(seed, null, new[] { _g[7], _g[6], _g[5], _g[3] });
            _lights = new PxLights();
            _n = Math.Max(1, Math.Min(3, (int)Math.Round((double)from)));
            for (int i = 0; i < _n; i++) _digits.Add(PxUiLib.Spell((_n - i).ToString()));
            _word = PxUiLib.Spell(word);
            _go = _n * Step;
            _out = _go + 0.78f;
            for (int i = 0; i < 18; i++)
                _rays.Add(new[] { (i / 18f) * PxMath.TAU + _r.Range(-0.06f, 0.06f),
                    i % 2 != 0 ? _r.Range(10f, 16f) : _r.Range(22f, 30f) });
        }

        private void Timer(PxPainter p, float x, float y, float f, bool flash)
        {
            PxArt.Ring(p, x, y, R + 4f, 8f, (v, ang) => v < 0.13f || v > 0.87f ? _c[0] : _c[1], (v, ang) => 1f);
            for (int j = 0; j < 40; j++)
            {
                float an = (j / 40f) * PxMath.TAU + _t * 0.6f;
                p.Dot(x + (float)Math.Cos(an) * (R - 6f), y + (float)Math.Sin(an) * (R - 6f),
                    j % 5 != 0 ? _c[2] : _c[4]);
            }
            float head = Top + PxMath.TAU * (1 - f);
            for (int i = 0; i < 12; i++)
            {
                float an = Top + (i * PxMath.TAU) / 12f;
                bool lit = an >= head - 1e-6f || f >= 0.999f;
                bool near = Math.Abs(an - head) < 0.2f && f < 0.999f;
                float ca = (float)Math.Cos(an), sa = (float)Math.Sin(an);
                p.Line(x + ca * (R + 6f), y + sa * (R + 6f), x + ca * (R + 8f), y + sa * (R + 8f),
                    flash || near ? PxColor.White : lit ? _c[5] : _c[2]);
            }
            if (f <= 0.002f) return;
            PxArt.Arc(p, x, y, R + 2f, 5f, head, Top + PxMath.TAU, (u, v) =>
            {
                float d = u * PxMath.TAU * f;
                if (flash || d < 0.1f) return PxColor.White;
                if (d < 0.32f) return v > 0.5f ? PxColor.White : _c[6];
                return v > 0.75f ? _c[6] : v > 0.4f ? _c[5] : v > 0.15f ? _c[4] : _c[3];
            }, (u, v) => 1f);
            float hx = x + (float)Math.Cos(head) * (R - 0.5f), hy = y + (float)Math.Sin(head) * (R - 0.5f);
            p.Glow(hx, hy, 14f, _c[5], 0.5f);
            if (!flash) PxSim.Sparkle(p, hx, hy, 2f + 1.5f * (0.5f + 0.5f * (float)Math.Sin(_t * 40f)), _c[6], _c[5], 0.4f);
        }

        public void Update(float dt)
        {
            _t += dt;
            int i = (int)Math.Floor(_t / Step);
            if (_t < _go && i != _beat)
            {
                _beat = i;
                _lights.Add(0f, 0f, 54f, _c[5], 0.6f, 0.35f);
                for (int j = 0; j < 14; j++)
                {
                    float an = (j / 14f) * PxMath.TAU + _r.Range(-0.1f, 0.1f), sp = _r.Range(90f, 200f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(an) * (R + 2f), (float)Math.Sin(an) * (R + 2f),
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp, Math.Min(_r.Range(0.12f, 0.3f), Reach(sp, 26)));
                }
            }
            if (_t < _go)
            {
                float k = (_t % Step) / Step, f = 1 - PxMath.Seg(k, 0.06f, 0.97f);
                float head = Top + PxMath.TAU * (1 - f);
                if (f > 0.01f && f < 0.99f && _r.Chance(0.7f))
                {
                    float hx = (float)Math.Cos(head) * R, hy = (float)Math.Sin(head) * R;
                    float tx = -(float)Math.Sin(head), ty = (float)Math.Cos(head);
                    float outR = _r.Range(-0.4f, 1f), sp = _r.Range(60f, 150f);
                    _ps.Spawn(PxKind.Spark, hx, hy, (-tx * 0.8f + (float)Math.Cos(head) * outR) * sp,
                        (-ty * 0.8f + (float)Math.Sin(head) * outR) * sp - 20f, _r.Range(0.12f, 0.28f));
                    if (_r.Chance(0.15f))
                        _ps.Spawn(PxKind.Ember, hx, hy, (float)Math.Cos(head) * _r.Range(5f, 20f),
                            (float)Math.Sin(head) * _r.Range(5f, 20f), _r.Range(0.4f, 0.8f), _c[5], 1f);
                }
            }
            if (!_went && _t >= _go)
            {
                _went = true;
                _lights.Add(0f, 0f, 70f, PxColor.White, 0.9f, 0.18f);
                _lights.Add(0f, 0f, 64f, _g[5], 0.7f, 0.8f);
                for (int j = 0; j < 36; j++)
                {
                    float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(120f, 300f);
                    _gs.Spawn(PxKind.Spark, (float)Math.Cos(an) * R, (float)Math.Sin(an) * R,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp - 40f, Math.Min(_r.Range(0.18f, 0.36f), Reach(sp, 24)));
                }
                for (int j = 0; j < 18; j++)
                {
                    float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(30f, 80f), rr = _r.Range(10f, 28f);
                    _gs.Spawn(PxKind.Star, (float)Math.Cos(an) * rr, (float)Math.Sin(an) * rr,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp - 10f, _r.Range(0.5f, 1f),
                        _r.Pick(new[] { _g[7], _g[6], _g[5] }), _r.Chance(0.4f) ? _r.Range(1.5f, 2.5f) : 0.6f);
                }
            }
            if (_t > _go + 0.2f && _t < _out - 0.1f && _r.Chance(0.12f))
            {
                float an = _r.Range(0f, PxMath.TAU), rr = _r.Range(30f, 46f);
                _gs.Spawn(PxKind.Star, (float)Math.Cos(an) * rr, (float)Math.Sin(an) * rr * 0.8f, 0f,
                    -_r.Range(4f, 12f), _r.Range(0.3f, 0.6f), _r.Pick(new[] { _g[7], _g[6] }),
                    _r.Chance(0.3f) ? 1.6f : 0.6f);
            }
            if (!_popped && _t >= _out + 0.05f)
            {
                _popped = true;
                _lights.Add(0f, 0f, 40f, _g[6], 0.6f, 0.25f);
                float end = Meta.Duration - 0.05f;
                for (int j = 0; j < 14; j++)
                {
                    float an = (j / 14f) * PxMath.TAU + _r.Range(-0.15f, 0.15f), sp = _r.Range(60f, 130f);
                    _gs.Spawn(PxKind.Star, (float)Math.Cos(an) * 12f, (float)Math.Sin(an) * 8f,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp * 0.8f - 10f,
                        Math.Min(_r.Range(0.3f, 0.45f), end - _t),
                        _r.Pick(new[] { _g[7], _g[6], _g[5] }), j % 3 != 0 ? 0.6f : _r.Range(1.3f, 2f));
                }
            }
            _ps.Update(dt);
            _gs.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        private static float SizeAt(float u, float baseS, float big)
        {
            return baseS + big * (float)Math.Exp(-u * 26f) * (float)Math.Cos(u * 38f);
        }

        public void Draw(PxPainter p)
        {
            if (_t < _go)
            {
                int i = (int)Math.Floor(_t / Step);
                float u = _t - i * Step, k = u / Step;
                var (sx, sy) = PxUiLib.Shake(_t, 3f, i * Step, 0.22f, 5 + i);
                float f = 1 - PxMath.Seg(k, 0.06f, 0.97f);
                bool flash = u < 0.07f;
                float rk = u / 0.3f;
                if (rk < 1f)
                    PxArt.Ring(p, sx, sy, R + 6f + 22f * PxMath.OutCubic(rk), 1.5f * (1 - rk) + 1f,
                        rk < 0.3f ? PxColor.White : _c[5], 1.3f * (1 - rk));
                Timer(p, sx, sy, f, flash);
                if (u < 0.035f) p.Circle(sx, sy, R - 3f, PxColor.White);
                else if (u < 0.07f) PxArt.Ring(p, sx, sy, R - 3f, 3f, _c[6]);
                var d = _digits[Math.Max(0, Math.Min(_digits.Count - 1, i))];
                float s = SizeAt(u, 5f, 2f);
                float W = d.W * s, H = 7f * s, x0 = sx - W / 2f, y0 = sy - H / 2f;
                var items = PxUiLib.WordItems(d, x0, y0, s, s, u < 0.035f ? 1f : u < 0.07f ? 0.4f : 0f);
                PxUiLib.DrawWord(p, items, new PxUiLib.UiStyle
                {
                    Fill = new[] { _c[4], _c[5], _c[6], _c[7] }, Edge = PxColor.White, Under = _c[3],
                    Outline = _c[0], Ow = 2, Shadow = PxColor.Scale(_c[0], 0.5f)
                });
                p.Glow(sx, sy, 30f, _c[4], 0.22f + (u < 0.12f ? 0.6f * (1 - u / 0.12f) : 0f));
                p.Glow(sx, sy, R + 8f, _c[3], 0.2f * (1 - k) + 0.08f);
            }
            else
            {
                float u = _t - _go;
                var (sx, sy) = PxUiLib.Shake(_t, 4f, _go, 0.3f, 14);
                float bk = u / 0.4f;
                if (bk < 1f)
                {
                    float r = R + 4f + 30f * PxMath.OutCubic(bk), w = Math.Max(1f, 7f * (1 - bk));
                    PxArt.Ring(p, 0f, 0f, r, w, (v, ang) => bk < 0.2f || v > 0.6f ? PxColor.White : _g[6],
                        (v, ang) => 1.4f * (1 - bk));
                    p.GlowRing(0f, 0f, r - w / 2f, 8f, _g[5], 0.5f * (1 - bk));
                }
                float ik = (u - 0.05f) / 0.3f;
                if (ik > 0 && ik < 1f)
                    PxArt.Ring(p, 0f, 0f, R + 22f * PxMath.OutCubic(ik), 1f, _g[5], 1.2f * (1 - ik));
                float rk = PxMath.OutExpo(PxMath.Clamp(u / 0.18f)) * (1f - PxMath.InQuad(PxMath.Seg(_t, _out - 0.25f, _out + 0.05f)));
                if (rk > 0.02f)
                    foreach (var ry in _rays)
                    {
                        float an = ry[0] + u * 0.35f, ca = (float)Math.Cos(an), sa = (float)Math.Sin(an);
                        float r0 = 1f / (float)Math.Sqrt((ca / 40f) * (ca / 40f) + (sa / 23f) * (sa / 23f)) + 3f * rk;
                        float r1 = r0 + ry[1] * 0.7f * rk;
                        p.Line(ca * r0, sa * r0, ca * r1, sa * r1,
                            q => q < 0.3f ? PxColor.White : q < 0.65f ? _g[6] : _g[5],
                            q => q < 0.6f ? 1.3f : 1.3f * (1 - q) / 0.4f);
                    }
                float pu = (_t - _out) / 0.06f;
                if (pu < 1f)
                {
                    float s = SizeAt(u, 5f, 3.5f);
                    float flash = u < 0.035f ? 1f : u < 0.07f ? 0.4f : 0f;
                    if (pu > 0) { s = 5f * (1 + 0.25f * pu); flash = 1f; }
                    float W = _word.W * s, H = 7f * s, x0 = sx - W / 2f, y0 = sy - H / 2f;
                    var items = PxUiLib.WordItems(_word, x0, y0, s, s, flash, 1f, 1f);
                    float sh = PxMath.Seg(u, 0.32f, 0.56f);
                    PxUiLib.DrawWord(p, items, new PxUiLib.UiStyle
                    {
                        Fill = new[] { _g[4], _g[5], _g[6], _g[7] }, Edge = PxColor.White, Under = _g[3],
                        Outline = _g[0], Ow = 2, Shadow = PxColor.Scale(_g[0], 0.5f),
                        Shine = sh > 0 && sh < 1 ? x0 - 8f + (W + 22f) * sh : (float?)null,
                        ShineY = y0, Glint = _g[6]
                    });
                    p.Glow(sx, sy, 46f, _g[5], 0.25f + (u < 0.12f ? 0.7f * (1 - u / 0.12f) : 0f));
                }
                else
                {
                    float k = (_t - _out - 0.06f) / 0.22f;
                    if (k > 0 && k < 1f)
                        PxArt.Ring(p, 0f, 0f, 8f + 26f * PxMath.OutCubic(k), 1f, k < 0.4f ? PxColor.White : _g[6], 1.3f * (1 - k));
                }
            }
            _ps.Draw(p);
            _gs.Draw(p);
            _lights.Draw(p);
        }
    }
}
