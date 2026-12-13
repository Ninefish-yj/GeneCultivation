using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 星落（上游 src/fx/arcane/star-fall.js 的移植）：长拖尾流星斜坠落地，落地白闪、
    /// 贴地光环一圈与一脚火花，余烬星芒溅起。
    /// 232×172、原点 (124,150)、时长 2.5s 单发。
    /// 斜坠拖尾与落地环/碎块改编自 Sprite Fusion 开源雨（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxStarFall : IPxEffect
    {
        public const int FrameW = 232;
        public const int FrameH = 172;
        public const int FrameOx = 124;
        public const int FrameOy = 150;
        public const float Duration = 2.5f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("star-fall", "星落",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const int N = 11;
        private const float SPREAD = 46f;
        private const float H = 124f;
        private const float SLANT = 0.38f;
        private const float TRAIL = 0.17f;
        private const int Seed = 13;

        private sealed class Star
        {
            public float X, Y, Sx, Sy, T0, T, Ph;
            public bool Landed, Big;
        }

        private sealed class Hit
        {
            public float X, Y, T;
            public bool Big;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Star> _stars = new List<Star>();
        private readonly List<Hit> _hits = new List<Hit>();
        private float _t;

        public PxStarFall() : this(null, Seed) { }

        public PxStarFall(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
            _r = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.White, _c[6], _c[5], _c[4] };
            _ps = new PxParticles(seed, x => 0f, sparks);

            var xs = new float[N];
            for (int i = 0; i < N; i++)
                xs[i] = -SPREAD + ((i + _r.Range(0.2f, 0.8f)) * 2f * SPREAD) / N;
            for (int i = N - 1; i > 0; i--)
            {
                int j = _r.Int(0, i);
                float tmp = xs[i]; xs[i] = xs[j]; xs[j] = tmp;
            }
            for (int i = 0; i < N; i++)
            {
                float y = _r.Range(-3f, 2f);
                float h = H * _r.Range(0.85f, 1f);
                _stars.Add(new Star
                {
                    X = xs[i],
                    Y = y,
                    Sx = xs[i] - h * SLANT,
                    Sy = y - h,
                    T0 = 0.04f + i * 0.105f + _r.Range(0f, 0.05f),
                    T = _r.Range(0.3f, 0.4f),
                    Ph = _r.Range(0f, PxMath.TAU),
                    Big = _r.Chance(0.35f)
                });
            }
        }

        private (float X, float Y, float Q) At(Star s, float tt)
        {
            float q = PxMath.Clamp((tt - s.T0) / s.T);
            float e = q * (0.35f + 0.65f * q);
            return (s.Sx + (s.X - s.Sx) * e, s.Sy + (s.Y - s.Sy) * e, q);
        }

        private void StarDraw(PxPainter p, Star s)
        {
            var (x, y, q) = At(s, _t);
            const int n = 20;
            for (int k = n; k >= 1; k--)
            {
                float tA = _t - k * TRAIL / n;
                if (tA < s.T0) continue;
                var (ax, ay, _) = At(s, tA);
                var (bx, by, _) = At(s, _t - (k - 1) * TRAIL / n);
                float u = k / (float)n;
                uint c = u < 0.15f ? PxColor.White : u < 0.4f ? _c[6] : u < 0.7f ? _c[5] : _c[4];
                if (u < (s.Big ? 0.55f : 0.35f))
                    p.Line(ax + 1f, ay, bx + 1f, by, u < 0.2f ? _c[6] : _c[5], 1.1f - u * 1.4f);
                p.Line(ax, ay, bx, by, c, 1.3f - u);
                if (k % 3 == 0) p.Glow(ax, ay, 7f * (1f - u) + 2f, _c[5], 0.3f * (1f - u));
            }
            if (s.Big) PxSim.Flare(p, x, y, 7f + 1.5f * (float)Math.Sin(_t * 40f + s.Ph), 0.8f, _c);
            else PxSim.Sparkle(p, x, y, 3.5f + (float)Math.Sin(_t * 40f + s.Ph), _c[6], _c[5], 0.6f);
            p.Circle(x, y, s.Big ? 1.6f : 1.1f, PxColor.White);
            p.Glow(x, y, s.Big ? 18f : 13f, _c[5], 0.6f);
            p.Glow(x, y, 5f, PxColor.White, 0.35f);
        }

        private void HitDraw(PxPainter p, Hit h, bool far)
        {
            float k = (_t - h.T) / 0.45f;
            if (k < 0f || k >= 1f) return;
            PxSim.Band(p, h.X, h.Y, 3f + (h.Big ? 22f : 16f) * PxMath.OutCubic(k), 0.26f,
                Math.Max(1f, 2.5f * (1f - k)), 1.15f - k,
                new[] { _c[3], _c[5], _c[6], PxColor.White },
                g => (float)Math.Sin(g) < 0f == far, k < 0.2f);
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            uint[] C = _c;
            foreach (var s in _stars)
            {
                if (_t < s.T0 || s.Landed) continue;
                var (x, y, q) = At(s, _t);
                if (R.Chance(0.55f))
                    _ps.Spawn(PxKind.Star, x + R.Range(-1.5f, 1.5f), y + R.Range(-1.5f, 1.5f),
                        R.Range(-12f, 12f), R.Range(-8f, 4f), R.Range(0.35f, 0.7f),
                        R.Pick(new[] { PxColor.White, C[6], C[5] }),
                        R.Chance(0.7f) ? R.Range(0.4f, 0.9f) : R.Range(1.2f, 1.8f));
                if (q >= 1f)
                {
                    s.Landed = true;
                    _hits.Add(new Hit { X = s.X, Y = s.Y, T = _t, Big = s.Big });
                    _lights.Add(s.X, s.Y - 12f, s.Big ? 46f : 38f, C[5], 0.9f, 0.32f);
                    _lights.Add(s.X, s.Y - 3f, 16f, PxColor.White, 0.8f, 0.08f);
                    int sparkN = s.Big ? 14 : 9;
                    for (int i = 0; i < sparkN; i++)
                    {
                        float a = -(float)Math.PI / 2f + R.Range(-1.35f, 1.35f);
                        float sp = R.Range(50f, 150f);
                        _ps.Spawn(PxKind.Spark, s.X, Math.Min(-1f, s.Y - 1f),
                            (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, R.Range(0.2f, 0.5f));
                    }
                    for (int i = 0; i < 4; i++)
                        _ps.Spawn(PxKind.Star, s.X + R.Range(-4f, 4f), s.Y - R.Range(2f, 8f),
                            R.Range(-15f, 15f), -R.Range(10f, 35f), R.Range(0.4f, 0.8f),
                            R.Pick(new[] { PxColor.White, C[6] }), R.Range(0.8f, 2f));
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            uint[] C = _c;
            float k = PxMath.Clamp(_t / 0.3f) * (1f - PxMath.Clamp((_t - 1.7f) / 0.7f));
            if (k > 0f)
                foreach (float x in new[] { -36f, 0f, 36f }) p.Glow(x, -1f, 40f, C[4], 0.14f * k);
            foreach (var h in _hits) HitDraw(p, h, true);
            foreach (var h in _hits)
            {
                float k2 = 1f - (_t - h.T) / 0.7f;
                if (k2 <= 0f) continue;
                p.Dot(h.X, h.Y, k2 > 0.6f ? PxColor.White : C[6], k2 * 1.5f);
                p.Dot(h.X - 1f, h.Y, C[5], k2 * 1.2f);
                p.Dot(h.X + 1f, h.Y, C[5], k2 * 1.2f);
                p.Glow(h.X, h.Y - 1f, 10f, C[5], 0.35f * k2);
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            uint[] C = _c;
            foreach (var s in _stars)
                if (_t >= s.T0 && !s.Landed) StarDraw(p, s);
            foreach (var h in _hits)
            {
                HitDraw(p, h, false);
                float k = (_t - h.T) / 0.22f;
                if (k < 0f || k >= 1f) continue;
                if (k < 0.35f) p.Circle(h.X, h.Y - 2f, 5f * (1f - k / 0.35f) + 1f, PxColor.White);
                PxSim.Flare(p, h.X, h.Y - 2f, (h.Big ? 16f : 12f) * (float)Math.Pow(1f - k, 1.5) + 2f, 1f - k, C);
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
