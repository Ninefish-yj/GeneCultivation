using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 光圈收拢（上游 src/fx/transitions/iris.js 移植）：光圈向暖光焦点收合，收拢时边缘闪烁并扬起尘粒，
    /// 咔哒收成一颗闪光；再从白闪中炸开，白热边缘甩出火花。320×180、原点 (0,0)、时长 2.2s、30fps、夜空底。
    /// 光尘与闪光改编自 Sprite Fusion 开源圣光/星芒（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxIris : IPxEffect
    {
        public const int FrameW = PxTransitionsLib.W;
        public const int FrameH = PxTransitionsLib.H;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 2.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("iris", "光圈收拢",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float CLOSE = 0.62f, SNAP = 0.9f, SHUT = 0.99f, POP = 1.2f, OPEN = 1.75f;
        private const float RS = 24f, RW = 5f, GLO = 16f;

        private readonly uint[] _C;
        private readonly uint _ink;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly float _fx, _fy, _r0;
        private float _t, _prevR;
        private bool _shut, _popped;

        public PxIris() : this(null, 160, 100, 1) { }

        public PxIris(uint[] palette = null, int focusX = 160, int focusY = 100, int seed = 1)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1c140c"), PxColor.Hex("#3b2a18"), PxColor.Hex("#6e5233"), PxColor.Hex("#a8875a"),
                PxColor.Hex("#d9bd8a"), PxColor.Hex("#f3e2bd"), PxColor.Hex("#fff7e8"), PxColor.White
            };
            _C = PxColor.Fit(pal, 8);
            _ink = PxColor.Hex("#0b0a10");
            _r = new PxMath.Rng(seed);
            _fx = focusX; _fy = focusY;
            _ps = new PxParticles(seed, sparks: new[] { PxColor.White, _C[6], _C[5], _C[4] });
            _lights = new PxLights();
            _r0 = (float)Math.Max(Math.Sqrt(_fx * _fx + _fy * _fy),
                Math.Max(Math.Sqrt((FrameW - _fx) * (FrameW - _fx) + _fy * _fy),
                Math.Max(Math.Sqrt(_fx * _fx + (FrameH - _fy) * (FrameH - _fy)),
                Math.Sqrt((FrameW - _fx) * (FrameW - _fx) + (FrameH - _fy) * (FrameH - _fy))))) + RW + 2f;
            _prevR = _r0;
        }

        private float Radius(float t)
        {
            if (t < CLOSE) return RS + (_r0 - RS) * (1f - PxTransitionsLib.InOutCubic(t / CLOSE));
            if (t < SNAP) return RS + (float)Math.Sin((t - CLOSE) * 22f) * 0.8f * (1f - (t - CLOSE) / (SNAP - CLOSE));
            if (t < SHUT) return RS * (1f - PxMath.InCubic((t - SNAP) / (SHUT - SNAP)));
            if (t < POP) return 0f;
            return _r0 * PxMath.OutQuart(PxMath.Clamp((t - POP) / (OPEN - POP)));
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            float r = Radius(t);
            float end = Duration - 0.05f;

            if (t > CLOSE - 0.25f && t < SNAP && _r.Chance(0.25f))
            {
                float a = _r.Range(0, PxMath.TAU), d = (float)Math.Sqrt(_r.Next()) * r * 0.9f;
                _ps.Spawn(PxKind.Ember, _fx + (float)Math.Cos(a) * d, _fy + (float)Math.Sin(a) * d,
                    _r.Range(-6, 6), -_r.Range(4, 14), _r.Range(0.4f, 0.8f), 0u, 1f);
            }
            if (t > CLOSE - 0.1f && t < SNAP && _r.Chance(0.3f))
            {
                float a = _r.Range(0, PxMath.TAU);
                _ps.Spawn(PxKind.Star, _fx + (float)Math.Cos(a) * (r + 1), _fy + (float)Math.Sin(a) * (r + 1),
                    0, 0, _r.Range(0.2f, 0.4f), _r.Chance(0.5f) ? PxColor.White : _C[6], _r.Range(1, 2.4f));
            }
            if (!_shut && t >= SHUT)
            {
                _shut = true;
                _lights.Add(_fx, _fy, 50, _C[5], 0.7f, 0.3f);
            }
            if (!_popped && t >= POP)
            {
                _popped = true;
                _lights.Add(_fx, _fy, 140, _C[5], 0.7f, 0.45f);
                _lights.Add(_fx, _fy, 50, PxColor.White, 0.9f, 0.12f);
                for (int i = 0; i < 40; i++)
                {
                    float a = _r.Range(0, PxMath.TAU), v = _r.Range(150, 420);
                    _ps.Spawn(PxKind.Spark, _fx + (float)Math.Cos(a) * 3, _fy + (float)Math.Sin(a) * 3,
                        (float)Math.Cos(a) * v, (float)Math.Sin(a) * v, _r.Range(0.2f, 0.5f));
                }
            }
            if (t > POP && t < OPEN - 0.1f)
            {
                float vr = (r - _prevR) / dt;
                for (int k = 0; k < 2; k++)
                {
                    if (!_r.Chance(0.6f)) continue;
                    float a = _r.Range(0, PxMath.TAU);
                    float x = _fx + (float)Math.Cos(a) * r, y = _fy + (float)Math.Sin(a) * r;
                    if (x < 0 || y < 0 || x >= FrameW || y >= FrameH) continue;
                    _ps.Spawn(PxKind.Mote, x, y, (float)Math.Cos(a) * vr * 0.35f, (float)Math.Sin(a) * vr * 0.35f,
                        Math.Min(_r.Range(0.2f, 0.45f), end - t), _r.Chance(0.5f) ? _C[6] : _C[5], 0.7f);
                }
            }
            _prevR = r;
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float r = Radius(t);
            float hot = t >= POP ? 1f - PxMath.Smooth(POP, OPEN, t)
                : t < SNAP ? 0.45f + 0.25f * PxMath.Smooth(CLOSE - 0.2f, CLOSE, t) : 0.7f;
            float rw = RW + (t >= POP ? 3f * hot : 0f);

            if (t < OPEN + 0.05f && !(t >= SHUT && t < POP && r <= 0f))
            {
                for (int y = 0; y < FrameH; y++)
                {
                    float dy = y + 0.5f - _fy;
                    float xo = (float)Math.Sqrt(Math.Max(0, (r + rw) * (r + rw) - dy * dy));
                    if (xo <= 0f) { p.Rect(0, y, FrameW, 1, _ink); continue; }
                    int a0 = PxMath.ClampInt((int)Math.Floor(_fx - xo), 0, FrameW);
                    int b1 = PxMath.ClampInt((int)Math.Ceiling(_fx + xo), 0, FrameW);
                    if (a0 > 0) p.Rect(0, y, a0, 1, _ink);
                    if (b1 < FrameW) p.Rect(b1, y, FrameW - b1, 1, _ink);

                    float g = r > GLO ? (float)Math.Sqrt(Math.Max(0, (r - GLO) * (r - GLO) - dy * dy)) : 0f;
                    for (int x = a0; x < b1; x++)
                    {
                        float dx = x + 0.5f - _fx;
                        if (Math.Abs(dx) < g) continue;
                        float d = (float)Math.Sqrt(dx * dx + dy * dy) - r;
                        if (d >= 0f)
                        {
                            float q = d / rw;
                            float lit = 0.5f - 0.5f * (dx * 0.7f + dy * 0.7f) / (r + d + 0.01f);
                            float h = hot * (0.55f + 0.6f * lit);
                            uint c = q >= 1f ? _ink
                                : q < 0.2f ? (h > 0.5f ? PxColor.White : h > 0.3f ? _C[6] : _C[5])
                                : q < 0.4f ? (h > 0.38f ? _C[6] : _C[5])
                                : q < 0.65f ? (h > 0.3f ? _C[5] : _C[4])
                                : q < 0.85f ? _C[3] : _C[2];
                            p.Px(x, y, c);
                            if (q < 0.5f) p.Light(x, y, _C[5], 0.45f * h * (1f - q * 2f));
                        }
                        else if (d > -GLO)
                        {
                            p.Light(x, y, _C[5], (0.18f + 0.3f * hot) * (1f + d / GLO) * (1f + d / GLO));
                        }
                    }
                }
            }
            else if (t >= SHUT && t < POP) p.Rect(0, 0, FrameW, FrameH, _ink);

            if (r > 0f && r < 80f && t < SHUT)
            {
                float k = 1f - r / 80f;
                p.Glow(_fx, _fy, r * 1.15f + 6, _C[5], 0.18f + 0.32f * k);
                p.Glow(_fx, _fy, r * 0.6f + 3, _C[6], 0.25f * k);
            }

            if (t > 0.08f && t < SNAP)
            {
                float a = -2.4f + ((t - 0.08f) / (SNAP - 0.08f)) * PxMath.TAU;
                float gx = _fx + (float)Math.Cos(a) * (r + 1), gy = _fy + (float)Math.Sin(a) * (r + 1);
                if (gx > 2 && gy > 2 && gx < FrameW - 2 && gy < FrameH - 2)
                    PxTransitionsLib.Glint(p, gx, gy, 7f + 3f * (float)Math.Sin(t * 9f), t * 3f, _C[6], _C[5], 0.9f);
            }

            float s = t - SHUT;
            if (s > -0.06f && s < 0.22f)
                PxTransitionsLib.Glint(p, _fx, _fy, 14f * (1f - Math.Abs(s + 0.01f) / 0.23f), s * 4f, _C[6], _C[5]);

            float u = t - POP;
            if (u >= 0f && u < 0.18f)
            {
                PxTransitionsLib.Glint(p, _fx, _fy, 20f * (1f - u / 0.18f), 0.4f - u * 3f, _C[6], _C[5]);
                p.Glow(_fx, _fy, 60, PxColor.White, 0.6f * (1f - u / 0.18f));
            }

            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
