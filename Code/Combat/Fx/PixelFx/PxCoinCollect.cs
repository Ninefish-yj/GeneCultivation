using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 金币拾取（上游 src/fx/ui/coin-collect.js 的移植）：金币爆出成旋转飞币喷泉，悬停后
    /// 逐个弧线飞入 HUD 计数器，弹出记数、闪光后收折。176×116、原点 (60,102)、时长 2.45s、地面背景。
    /// 飞币轨迹与弹跳参考 Sprite Fusion 开源拾取（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCoinCollect : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("coin-collect", "金币拾取",
            176, 116, 60, 102, 2.45f, 30, "ground");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#2a1405"), PxColor.Hex("#5c3008"), PxColor.Hex("#9a5a0e"), PxColor.Hex("#d48e18"),
            PxColor.Hex("#f5b92c"), PxColor.Hex("#ffde5e"), PxColor.Hex("#fff4bc"), PxColor.Hex("#ffffff")
        };

        private const float Pop = 0.3f, Fly0 = 0.58f, Gap = 0.075f, Fly = 0.28f, Fold = 2.0f, Cy = -16f;
        private const float Hx = 50f, Hy = -88f, Hw = 60f, Hh = 22f;
        private const float Ix = Hx + 12f, Iy = Hy + 11f;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<CoinBody> _coins = new List<CoinBody>();
        private readonly uint _inkOutline;

        private float _t;
        private bool _popped;
        private int _count;
        private float _bump, _flash;

        private sealed class CoinBody
        {
            public float X, Y, Vx, Vy, Ph, Spin, Fx, Fy, Bob;
            public int State;
            public float T0;
            public List<float[]> Trail = new List<float[]>();
        }

        public PxCoinCollect(uint[] palette = null, int count = 10, int from = 12, int seed = 4)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _c[7], _c[6], _c[5], _c[3] });
            _lights = new PxLights();
            _count = from;
            _inkOutline = PxColor.Hex("#0d0a14");
            int n = Math.Max(1, Math.Min(12, (int)Math.Round((double)count)));
            for (int i = 0; i < n; i++)
            {
                float s = (i / Math.Max(1, n - 1f)) * 2 - 1;
                _coins.Add(new CoinBody
                {
                    X = 0f, Y = Cy,
                    Vx = s * _r.Range(55f, 90f) + _r.Range(-12f, 12f),
                    Vy = -_r.Range(170f, 285f),
                    Ph = _r.Range(0f, PxMath.TAU),
                    Spin = _r.Range(9f, 14f) * _r.Sign(),
                    T0 = Fly0 + i * Gap,
                    Bob = _r.Range(0f, PxMath.TAU)
                });
            }
        }

        private void Coin(PxPainter p, float x, float y, float r, float w, bool white)
        {
            float rx = Math.Max(0.7f, r * w), ry = r;
            p.Shade(x - rx - 1f, y - ry - 1f, x + rx + 1f, y + ry + 1f, (px, py, o) =>
            {
                float u = (px - x) / rx, v = (py - y) / ry;
                float d = (float)Math.Sqrt(u * u + v * v);
                if (d > 1) return;
                float e = (1 - d) * Math.Min(rx * 1.6f, ry);
                if (white) { o.C = e < 1 ? _c[6] : PxColor.White; return; }
                if (e < 1) { o.C = _c[1]; return; }
                if (rx < 2) { o.C = v < -0.2f ? _c[6] : v < 0.4f ? _c[4] : _c[3]; return; }
                if (e < 2) { o.C = u + v < -0.2f ? _c[6] : _c[3]; return; }
                if (Math.Abs(px - x) < 0.55f && Math.Abs(v) < 0.5f) { o.C = _c[3]; return; }
                if (px - x >= 0.55f && px - x < 1.55f && Math.Abs(v) < 0.5f) { o.C = _c[7]; return; }
                float l = -(u * 0.6f + v * 0.8f);
                o.C = l > 0.4f ? _c[7] : l > 0.05f ? _c[6] : l > -0.35f ? _c[5] : _c[4];
            });
        }

        public void Update(float dt)
        {
            _t += dt;
            float end = Meta.Duration - 0.05f;
            if (!_popped && _t >= Pop)
            {
                _popped = true;
                _lights.Add(0f, Cy, 46f, PxColor.White, 0.8f, 0.14f);
                _lights.Add(0f, Cy, 48f, _c[5], 0.6f, 0.5f);
                for (int i = 0; i < 14; i++)
                {
                    float an = (i / 14f) * PxMath.TAU + _r.Range(-0.2f, 0.2f), sp = _r.Range(80f, 170f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(an) * 3f, Cy + (float)Math.Sin(an) * 3f,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp - 30f, _r.Range(0.15f, 0.35f));
                }
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Dust, _r.Range(-6f, 6f), -1f, _r.Sign() * _r.Range(15f, 40f),
                        -_r.Range(2f, 8f), _r.Range(0.3f, 0.5f), PxColor.Hex("#5a4f6e"), _r.Range(1.5f, 2.5f));
                for (int i = 0; i < 10; i++)
                {
                    float an = (i / 10f) * PxMath.TAU + _r.Range(-0.2f, 0.2f), sp = _r.Range(70f, 130f);
                    float down = (float)Math.Sin(an) > 0 ? 0.25f : 1f;
                    _ps.Spawn(PxKind.Star, (float)Math.Cos(an) * 6f, Cy + (float)Math.Sin(an) * 6f,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp * down, _r.Range(0.35f, 0.6f),
                        _r.Pick(new[] { _c[7], _c[6], _c[5] }), i % 3 != 0 ? 0.6f : _r.Range(1.2f, 2f));
                }
            }
            foreach (var c in _coins)
            {
                if (!_popped || c.State == 3) continue;
                c.Ph += c.Spin * dt;
                if (c.State < 2)
                {
                    if (c.State == 0)
                    {
                        c.Vy += 640f * dt;
                        c.Vx -= c.Vx * 2.2f * dt;
                        if (c.Vy > 0) c.State = 1;
                    }
                    else { c.Vy -= c.Vy * 7f * dt; c.Vx -= c.Vx * 4f * dt; }
                    c.X += c.Vx * dt;
                    c.Y += c.Vy * dt;
                    if (_t >= c.T0) { c.State = 2; c.Fx = c.X; c.Fy = c.Y + (float)Math.Sin(_t * 6 + c.Bob) * 1.5f; }
                }
                if (c.State == 2)
                {
                    float u = PxMath.Clamp((_t - c.T0) / Fly), e = u * u;
                    float mx = c.Fx + (Ix - c.Fx) * 0.35f;
                    float my = Math.Min(c.Fy, Iy) - 26f;
                    c.X = (1 - e) * (1 - e) * c.Fx + 2 * (1 - e) * e * mx + e * e * Ix;
                    c.Y = (1 - e) * (1 - e) * c.Fy + 2 * (1 - e) * e * my + e * e * Iy;
                    c.Trail.Insert(0, new[] { c.X, c.Y });
                    if (c.Trail.Count > 7) c.Trail.RemoveAt(c.Trail.Count - 1);
                    if (_r.Chance(0.25f))
                        _ps.Spawn(PxKind.Star, c.X + _r.Range(-2f, 2f), c.Y + _r.Range(-2f, 2f),
                            _r.Range(-8f, 8f), _r.Range(-4f, 10f), _r.Range(0.2f, 0.4f),
                            _r.Pick(new[] { _c[7], _c[6] }), 0.6f);
                    if (u >= 1)
                    {
                        c.State = 3;
                        _count++;
                        _bump = 1f;
                        _flash = 1f;
                        _lights.Add(Ix, Iy, 26f, _c[5], 0.6f, 0.25f);
                        for (int i = 0; i < 3; i++)
                        {
                            float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(18f, 40f);
                            _ps.Spawn(PxKind.Star, Ix + (float)Math.Cos(an) * 5f, Iy + (float)Math.Sin(an) * 5f,
                                (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp,
                                Math.Min(_r.Range(0.25f, 0.45f), end - _t),
                                _r.Pick(new[] { _c[7], _c[6] }), i != 0 ? 0.6f : _r.Range(1.2f, 1.8f));
                        }
                    }
                }
            }
            _bump = Math.Max(0f, _bump - dt / 0.14f);
            _flash = Math.Max(0f, _flash - dt / 0.07f);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = (_t - Pop) / 0.45f;
            if (k > 0 && k < 1f)
                PxSim.Band(p, 0f, 0f, 4f + 34f * PxMath.OutCubic(k), 0.22f, Math.Max(1f, 3f * (1 - k)),
                    1.15f - k, _c, g => Math.Sin(g) < 0);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float k = (_t - Pop) / 0.45f;
            if (k > 0 && k < 1f)
                PxSim.Band(p, 0f, 0f, 4f + 34f * PxMath.OutCubic(k), 0.22f, Math.Max(1f, 3f * (1 - k)),
                    1.15f - k, _c, g => Math.Sin(g) >= 0);

            if (_t < Pop + 0.02f)
            {
                float y = Cy + (float)Math.Sin(_t * 9) * 1.5f;
                float w = Math.Abs((float)Math.Cos(_t * 7));
                p.Ellipse(0f, 0.5f, 6f - 0.5f * (float)Math.Sin(_t * 9), 1.3f, PxColor.Hex("#0d0a14"), 0.6f);
                for (int i = 0; i < 2; i++)
                {
                    float an = _t * 7 + i * (float)Math.PI;
                    float ox = (float)Math.Cos(an) * 11f, oy = (float)Math.Sin(an) * 3f;
                    if (Math.Sin(an) < 0) p.Px(ox, y + oy, _c[4]);
                }
                Coin(p, 0f, y, 7f, Math.Max(0.12f, w), _t > Pop - 0.04f);
                for (int i = 0; i < 2; i++)
                {
                    float an = _t * 7 + i * (float)Math.PI;
                    float ox = (float)Math.Cos(an) * 11f, oy = (float)Math.Sin(an) * 3f;
                    if (Math.Sin(an) >= 0) { p.Px(ox, y + oy, _c[7]); p.Glow(ox, y + oy, 4f, _c[5], 0.4f); }
                }
                p.Glow(0f, y, 20f, _c[5], 0.45f + 0.4f * PxMath.Seg(_t, Pop - 0.15f, Pop));
                if (_t > 0.06f && _t < 0.2f)
                    PxSim.Sparkle(p, -3f, y - 3f, 3.5f * (float)Math.Sin(((_t - 0.06f) / 0.14f) * Math.PI), _c[7], _c[6], 0.4f);
            }
            float pk = (_t - Pop) / 0.1f;
            if (pk > 0 && pk < 1f) p.Circle(0f, Cy, 13f * (1 - pk) + 1f, pk < 0.5f ? PxColor.White : _c[6]);
            float fk = (_t - Pop) / 0.2f;
            if (fk > 0 && fk < 1f) PxSim.Flare(p, 0f, Cy, 26f * (float)Math.Pow(1 - fk, 1.5), 1 - fk, _c);
            float rk = (_t - Pop - 0.03f) / 0.35f;
            if (rk > 0 && rk < 1f)
                PxArt.Ring(p, 0f, Cy, 6f + 22f * PxMath.OutCubic(rk), Math.Max(1f, 2f * (1 - rk)),
                    rk < 0.3f ? PxColor.White : _c[6], 1.2f - rk);

            foreach (var c in _coins)
            {
                if (!_popped || c.State == 3) continue;
                for (int i = 1; i < c.Trail.Count; i++)
                    p.Line(c.Trail[i - 1][0], c.Trail[i - 1][1], c.Trail[i][0], c.Trail[i][1],
                        i < 3 ? _c[6] : _c[4], 1.2f - i / 7f);
                float hover = c.State == 1 ? (float)Math.Sin(_t * 6 + c.Bob) * 1.5f : 0f;
                float w = Math.Abs((float)Math.Cos(c.Ph));
                Coin(p, c.X, c.Y + hover, 5f, Math.Max(0.15f, w), false);
                p.Glow(c.X, c.Y + hover, 10f, _c[5], c.State == 2 ? 0.5f : 0.32f);
                float gl = (_t * 1.7f + c.Bob) % 1f;
                if (c.State == 1 && gl < 0.12f && w > 0.5f)
                    PxSim.Sparkle(p, c.X - 1f, c.Y + hover - 2f, 3f * (float)Math.Sin((gl / 0.12f) * Math.PI), _c[7], _c[6], 0.4f);
            }

            float open = PxMath.OutBack(PxMath.Seg(_t, 0.06f, 0.26f), 2.2f) *
                         (1f - PxMath.InBack(PxMath.Seg(_t, Fold, Fold + 0.2f), 2f));
            if (open > 0.04f)
            {
                float h = Hh * open, y0 = Hy + (Hh - h) / 2f;
                float sh = PxMath.Seg(_t, 1.5f, 1.76f);
                var ink = new PxUiLib.UiPanelCol
                {
                    Outline = _inkOutline, Rim = PxColor.Hex("#4a4060"), Top = PxColor.Hex("#2a2338"),
                    Body = PxColor.Hex("#1e1929"), Low = PxColor.Hex("#141019")
                };
                PxUiLib.Panel(p, Hx, y0, Hw, h, ink, Math.Min(4f, h / 2f), 1f,
                    sh > 0 && sh < 1 ? Hx - 6f + (Hw + 16f) * sh : (float?)null);
                if (open > 0.7f)
                {
                    Coin(p, Ix, Iy, 5.5f * (1 + 0.3f * _bump), 1f, _flash > 0.5f);
                    p.Glow(Ix, Iy, 14f, _c[5], 0.25f + 0.4f * _bump);
                    if (_bump > 0f)
                        PxArt.Ring(p, Ix, Iy, 7f + 8f * (1 - _bump), 1f, _bump > 0.6f ? PxColor.White : _c[6], _bump * 1.3f);
                    float s = 2f * (1 + 0.22f * _bump);
                    var word = PxUiLib.Spell("x" + _count);
                    float W = word.W * s, H = 7f * s;
                    float x0 = Ix + 9f, ty = Iy - H / 2f;
                    var items = PxUiLib.WordItems(word, x0, ty, s, s, _flash > 0.5f ? 1f : 0f);
                    PxUiLib.DrawWord(p, items, new PxUiLib.UiStyle
                    {
                        Fill = new[] { _c[4], _c[5], _c[6], _c[7] }, Edge = PxColor.White, Under = _c[3],
                        Outline = _inkOutline, Shadow = 0u
                    });
                    if (_bump > 0f) p.Glow(x0 + W / 2f, Iy, 16f, _c[5], 0.3f * _bump);
                }
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
