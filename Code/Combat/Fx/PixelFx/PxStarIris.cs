using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 星芒光圈（上游 src/fx/transitions/star-iris.js 移植）：五芒星旋转向屏幕中心收拢，金边受光、角尖闪烁并抖落金尘；
    /// 收成一颗闪光后，再从白闪中旋开。320×180、原点 (0,0)、时长 2.2s、30fps、夜空底。
    /// 角尖旋闪与抖落光尘改编自 Sprite Fusion 开源星芒（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxStarIris : IPxEffect
    {
        public const int FrameW = PxTransitionsLib.W;
        public const int FrameH = PxTransitionsLib.H;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 2.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("star-iris", "星芒光圈",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float CLOSE = 0.98f, OPEN0 = 1.16f, OPEN1 = 2.0f, RMAX = 430f, INNER = 0.46f, RW = 4f;

        private readonly uint[] _C;
        private readonly uint _ink;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly float _fx, _fy;
        private float _t, _prevR, _prevA;
        private bool _shut, _opened;

        private sealed class Star { public float R, A; }

        public PxStarIris() : this(null, 160, 96, 1) { }

        public PxStarIris(uint[] palette = null, int focusX = 160, int focusY = 96, int seed = 1)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1e1206"), PxColor.Hex("#4a2c08"), PxColor.Hex("#86520c"), PxColor.Hex("#c48412"),
                PxColor.Hex("#f0b424"), PxColor.Hex("#ffe066"), PxColor.Hex("#fff6c4"), PxColor.White
            };
            _C = PxColor.Fit(pal, 8);
            _ink = PxColor.Hex("#0b0a10");
            _r = new PxMath.Rng(seed);
            _fx = focusX; _fy = focusY;
            _ps = new PxParticles(seed, sparks: new[] { PxColor.White, _C[6], _C[5], _C[4] });
            _lights = new PxLights();
            var p0 = StarAt(0f);
            _prevR = p0.R; _prevA = p0.A;
        }

        private Star StarAt(float t)
        {
            var s = new Star();
            if (t < CLOSE)
            {
                s.R = RMAX * (float)Math.Pow(1f - PxMath.InOutQuad(t / CLOSE), 1.3);
                s.A = -(float)Math.PI / 2f + PxTransitionsLib.InOutCubic(t / CLOSE) * 1.6f * PxMath.TAU;
            }
            else if (t < OPEN0) { s.R = 0f; s.A = 0f; }
            else
            {
                float u = PxMath.Clamp((t - OPEN0) / (OPEN1 - OPEN0));
                s.R = RMAX * (float)Math.Pow(PxTransitionsLib.InOutCubic(u), 1.15);
                s.A = -(float)Math.PI / 2f - PxTransitionsLib.InOutCubic(u) * 1.6f * PxMath.TAU;
            }
            return s;
        }

        private List<float[]> Points(float r, float a)
        {
            var pts = new List<float[]>();
            for (int i = 0; i < 10; i++)
            {
                float rr = i % 2 != 0 ? r * INNER : r;
                float an = a + i * (float)Math.PI / 5f;
                pts.Add(new[] { _fx + (float)Math.Cos(an) * rr, _fy + (float)Math.Sin(an) * rr });
            }
            return pts;
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            var s = StarAt(t);
            var pts = Points(s.R, s.A);
            float spin = (s.A - _prevA) / dt;
            float end = Duration - 0.05f;

            if (s.R > 2f)
            {
                for (int i = 0; i < 10; i += 2)
                {
                    float x = pts[i][0], y = pts[i][1];
                    if (x < 0 || y < 0 || x >= FrameW || y >= FrameH || !_r.Chance(0.35f)) continue;
                    float an = s.A + i * (float)Math.PI / 5f;
                    float v = spin * s.R * 0.25f;
                    _ps.Spawn(_r.Chance(0.6f) ? PxKind.Star : PxKind.Mote, x, y,
                        -(float)Math.Sin(an) * v + (float)Math.Cos(an) * 20f,
                        (float)Math.Cos(an) * v + (float)Math.Sin(an) * 20f,
                        Math.Min(_r.Range(0.25f, 0.55f), end - t),
                        _r.Chance(0.5f) ? _C[6] : _C[5], _r.Range(0.6f, 1.8f));
                }
            }
            if (!_shut && t >= CLOSE)
            {
                _shut = true;
                _lights.Add(_fx, _fy, 60, _C[5], 0.7f, 0.3f);
            }
            if (!_opened && t >= OPEN0)
            {
                _opened = true;
                _lights.Add(_fx, _fy, 120, _C[5], 0.7f, 0.4f);
                _lights.Add(_fx, _fy, 40, PxColor.White, 0.8f, 0.12f);
                for (int i = 0; i < 24; i++)
                {
                    float a = _r.Range(0, PxMath.TAU), v = _r.Range(60, 200);
                    _ps.Spawn(PxKind.Star, _fx, _fy, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v,
                        _r.Range(0.3f, 0.6f), _r.Chance(0.5f) ? PxColor.White : _C[6], _r.Range(0.6f, 2f));
                }
            }
            _prevR = s.R; _prevA = s.A;
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            var s = StarAt(t);

            if (t >= CLOSE && t < OPEN0)
            {
                p.Rect(0, 0, FrameW, FrameH, _ink);
            }
            else if (s.R < RMAX - 2f)
            {
                var pts = Points(s.R, s.A);
                var xs = new List<float>();
                for (int y = 0; y < FrameH; y++)
                {
                    float yc = y + 0.5f;
                    xs.Clear();
                    for (int i = 0, j = 9; i < 10; j = i++)
                    {
                        float xi = pts[i][0], yi = pts[i][1], xj = pts[j][0], yj = pts[j][1];
                        if (yi > yc != yj > yc)
                            xs.Add(xi + ((yc - yi) * (xj - xi)) / (yj - yi));
                    }
                    xs.Sort();
                    float x = 0f;
                    for (int k = 0; k + 1 < xs.Count; k += 2)
                    {
                        int a = PxMath.ClampInt((int)Math.Round(xs[k]), 0, FrameW);
                        if (a > x) p.Rect(x, y, a - x, 1, _ink);
                        x = Math.Max(x, PxMath.Clamp((int)Math.Round(xs[k + 1]), 0, FrameW));
                    }
                    if (x < FrameW) p.Rect(x, y, FrameW - x, 1, _ink);
                }

                for (int i = 0, j = 9; i < 10; j = i++)
                {
                    float ax = pts[j][0], ay = pts[j][1], bx = pts[i][0], by = pts[i][1];
                    float L = (float)Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));
                    if (L < 0.5f) continue;
                    float ux = (bx - ax) / L, uy = (by - ay) / L;
                    float nx = -uy, ny = ux;
                    bool lit = nx * -0.6f + ny * -0.8f > 0.1f;
                    for (float sx = 0; sx <= L; sx += 0.5f)
                    {
                        float x0 = ax + ux * sx, y0 = ay + uy * sx;
                        if (x0 < -RW || y0 < -RW || x0 > FrameW + RW || y0 > FrameH + RW) continue;
                        for (float d = 0; d < RW; d += 0.5f)
                        {
                            uint c = d < 1f ? (lit ? PxColor.White : _C[6]) : d < 2f ? _C[5] : d < 3f ? _C[4] : _C[3];
                            p.Px(x0 + nx * d, y0 + ny * d, c);
                        }
                        if ((int)sx % 2 == 0) p.Light(x0, y0, _C[5], 0.5f);
                    }
                }

                for (int i = 0; i < 10; i += 2)
                {
                    float x = pts[i][0], y = pts[i][1];
                    if (x < 2 || y < 2 || x > FrameW - 2 || y > FrameH - 2) continue;
                    PxTransitionsLib.Glint(p, x, y, 5f + 3f * (float)Math.Sin(t * 13f + i), t * 2f + i, _C[6], _C[5]);
                }
                if (s.R < 140f) p.Glow(_fx, _fy, s.R * 0.7f + 8, _C[5], 0.35f * (1f - s.R / 140f));
            }

            float u = t - CLOSE;
            if (u > -0.05f && u < 0.2f)
                PxTransitionsLib.Glint(p, _fx, _fy, 14f * (1f - Math.Abs(u) / 0.2f), u * 4f, _C[6], _C[5]);
            float v = t - OPEN0;
            if (v >= 0f && v < 0.16f)
            {
                PxTransitionsLib.Glint(p, _fx, _fy, 18f * (1f - v / 0.16f), 0.3f - v * 5f, _C[6], _C[5]);
                p.Glow(_fx, _fy, 50, PxColor.White, 0.5f * (1f - v / 0.16f));
            }

            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
