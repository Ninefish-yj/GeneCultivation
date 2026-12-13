using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 魂灵升起（上游 src/fx/spawn/soul-rise.js 移植）：身体轮廓爆闪后黯淡，一抹苍白发光的本体脱壳升起，
    /// 腿部融成一缕波纹烟魂，沿途脱落光粒直至薄成光。96×140、原点 (48,126)、时长 3.2s、30fps、地面底。
    /// 角色掩膜按前序（PxFreeze）内联近似：沿用 stockActor(2) 的 HERO2 24×38 位图与灰度阶梯。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSoulRise : IPxEffect
    {
        public const int FrameW = 96;
        public const int FrameH = 140;
        public const int FrameOx = 48;
        public const int FrameOy = 126;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("soul-rise", "魂灵升起",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float LEAVE = 0.35f, TOP = 2.05f, GONE = 2.55f;
        private const int W = PxSpawnLib.MaskW, Hh = PxSpawnLib.MaskH;
        private static readonly uint SHADOW = PxColor.Hex("#0c0f1e");

        private readonly uint[] _C;
        private readonly List<PxSpawnLib.BodyPixel> _body, _rim;
        private readonly int[] _toneAt;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMath.Rng _r;
        private float _t;
        private bool _left;

        public PxSoulRise() : this(null, 27) { }

        public PxSoulRise(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#101a33"), PxColor.Hex("#1f3563"), PxColor.Hex("#35609e"), PxColor.Hex("#5c96d4"),
                PxColor.Hex("#94c8f0"), PxColor.Hex("#d2f0ff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 7);
            _r = new PxMath.Rng(seed);
            _body = PxSpawnLib.BuildBody(_C);
            _rim = PxSpawnLib.BuildRim(_body);
            _toneAt = new int[W * Hh];
            for (int i = 0; i < _toneAt.Length; i++) _toneAt[i] = -1;
            foreach (var b in _body)
            {
                int ti = b.Edge ? 6 : 3 + Math.Min(2, (int)Math.Floor(PxColor.Luma(b.Col) * 3.6f));
                _toneAt[b.My * W + b.Mx] = ti;
            }
            _ps = new PxParticles(seed, ground: null,
                sparks: new[] { PxColor.White, _C[5], _C[4], _C[3] });
            _lights = new PxLights();
        }

        private static float InOutSine(float x) { return -(float)Math.Cos(Math.PI * PxMath.Clamp(x)) * 0.5f + 0.5f; }

        private float Lift() { return 50f * InOutSine((_t - LEAVE) / (TOP - LEAVE)); }
        private float Stretch() { return 1f + 0.22f * InOutSine((_t - LEAVE) / (TOP - LEAVE)); }
        private float Sway(int row) { return (float)Math.Sin(_t * 3 - row * 0.12) * 2.2f * PxMath.Smooth(LEAVE, LEAVE + 0.5f, _t); }
        private float Melt() { return PxMath.Smooth(LEAVE + 0.1f, LEAVE + 0.9f, _t); }
        private float Thin() { return PxMath.Smooth(TOP - 0.25f, GONE, _t); }

        public void Update(float dt)
        {
            _t += dt;
            if (!_left && _t >= LEAVE)
            {
                _left = true;
                _lights.Add(0, -20, 50, _C[4], 0.85f, 0.55f);
                _lights.Add(0, -20, 24, PxColor.White, 0.8f, 0.12f);
                for (int i = 0; i < 10; i++)
                {
                    var c = _r.Pick(_rim.ToArray());
                    _ps.Spawn(PxKind.Star, c.X, c.Y, _r.Range(-20, 20), -_r.Range(20, 60),
                        _r.Range(0.4f, 0.8f), _r.Pick(new[] { PxColor.White, _C[5] }), _r.Range(0.8f, 1.8f));
                }
            }
            if (_t > LEAVE && _t < GONE)
            {
                float s = Stretch(), y0 = -Hh * s - Lift(), th = Thin();
                int n = th > 0f ? 3 : 1;
                for (int i = 0; i < n; i++)
                {
                    if (!_r.Chance(th > 0f ? 0.9f : 0.5f)) continue;
                    var c = _r.Pick(_rim.ToArray());
                    int row = c.My;
                    if (row / (float)Hh < 1f - th * 1.1f - 0.05f && th > 0f) continue;
                    float x = c.X * (1f - 0.12f * (s - 1f) * 4f) + Sway(row);
                    float y = y0 + c.My * s;
                    float life = Math.Min(Math.Min(_r.Range(0.5f, 1.1f), Duration - 0.1f - _t), (y + 120f) / 60f);
                    if (life > 0.1f)
                        _ps.Spawn(_r.Chance(0.7f) ? PxKind.Mote : PxKind.Star, x, y, _r.Range(-12, 12), -_r.Range(25, 60),
                            life, _r.Pick(new[] { PxColor.White, _C[5], _C[5], _C[4] }), _r.Range(0.5f, 1f));
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        private void Ring(PxPainter p, bool near)
        {
            float k = (_t - LEAVE) / 0.5f;
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0, 0, 6f + 26f * PxMath.OutCubic(k), 0.18f,
                    Math.Max(1f, 3f * (1f - k)), 1.15f - k, _C, g => (Math.Sin(g) >= 0) == near, k < 0.12f);
        }

        public void DrawBack(PxPainter p)
        {
            float k = PxMath.Smooth(0, LEAVE, _t) * (1f - PxMath.Smooth(LEAVE + 0.4f, TOP, _t));
            if (k > 0f) p.Glow(0, -1, 26, _C[4], 0.3f * k);
            Ring(p, false);
        }

        public void Draw(PxPainter p)
        {
            if (_t < LEAVE + 0.3f)
            {
                float k = _t < LEAVE ? _t / LEAVE : 1f - (_t - LEAVE) / 0.3f;
                foreach (var c in _rim)
                    if (PxMath.Rand(c.Mx, c.My, (int)Math.Floor(_t * 30)) < 0.25f + 0.7f * k)
                        p.Px(c.X, c.Y, k > 0.7f ? PxColor.White : _C[5]);
                p.Glow(0, -19, 26, _C[4], 0.45f * k);
            }
            float dim = PxMath.Smooth(LEAVE, LEAVE + 0.6f, _t) * (1f - PxMath.Smooth(GONE, Duration - 0.1f, _t));
            if (dim > 0f)
                foreach (var b in _body) p.Blend(b.X, b.Y, SHADOW, 0.45f * dim);
            Ring(p, true);

            if (_t < LEAVE || _t > GONE + 0.1f)
            {
                _ps.Draw(p);
                _lights.Draw(p);
                return;
            }

            float s = Stretch(), L = Lift(), m = Melt(), th = Thin();
            float top = -Hh * s - L;
            float sx = 1f - 0.12f * (s - 1f) * 4f;
            int tail = (int)Math.Round(10f * m);
            float y1 = top + (Hh + tail) * s;
            float fadeIn = PxMath.Clamp((_t - LEAVE) / 0.15f);
            int waist = (int)Math.Round(Hh * 0.6f);

            for (int y = (int)Math.Floor(top); y <= (int)Math.Ceiling(y1); y++)
            {
                int my = (int)Math.Floor((y + 0.5f - top) / s);
                if (my < 0) continue;
                float k = my >= waist ? (my - waist + 1f) / (Hh - waist + tail) : 0f;
                float narrow = 1f - k * m * 0.95f;
                if (narrow <= 0.05f) continue;
                float cx = Sway(my) + (float)Math.Sin(my * 0.7f - _t * 8) * 2f * k * m;
                float a = (my >= waist ? 1f - k * 0.45f : 1f) * fadeIn;
                for (int x = (int)Math.Floor(cx - W / 2f - 4f); x <= (int)Math.Ceiling(cx + W / 2f + 4f); x++)
                {
                    int mx = (int)Math.Floor((x + 0.5f - cx) / (sx * narrow) + W / 2);
                    if (th > 0f && my / (float)(Hh + tail) > 1f - th * 1.25f + 0.25f * PxMath.Rand(mx, my, 5) - 0.1f) continue;
                    int ti;
                    if (my < Hh)
                    {
                        if (mx < 0 || mx >= W) continue;
                        ti = _toneAt[my * W + mx];
                        if (ti < 0) continue;
                    }
                    else
                    {
                        float w = (1f - (my - Hh) / Math.Max(1f, tail)) * 3.2f * m;
                        float d = Math.Abs(x + 0.5f - cx);
                        if (d > w) continue;
                        ti = d > w - 1f ? 5 : 4;
                    }
                    if (_t < LEAVE + 0.07f) p.Px(x, y, ti >= 6 ? _C[5] : PxColor.White);
                    else if (ti >= 5) p.Dot(x, y, ti >= 6 ? PxColor.White : _C[5], Math.Min(1f, a * 1.3f));
                    else p.Blend(x, y, _C[ti], a * 0.7f);
                }
            }

            float cy = top + Hh * s * 0.45f;
            p.Glow(Sway(10), cy, 30, _C[4], 0.42f * fadeIn * (1f - th));
            p.Glow(Sway(10), cy - 6, 14, _C[5], 0.3f * fadeIn * (1f - th));
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
