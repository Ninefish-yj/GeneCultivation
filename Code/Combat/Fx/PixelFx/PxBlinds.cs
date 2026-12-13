using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 百叶帘（上游 src/fx/transitions/blinds.js 移植）：帘片先侧对受光、自上而下转平闭合，
    /// 合拢缝隙里挤出暖光并带浮尘；再反向翻开淡出。320×180、原点 (0,0)、时长 2.0s、30fps、夜空底。
    /// 光缝里的浮尘与挤光改编自 Sprite Fusion 开源圣光（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBlinds : IPxEffect
    {
        public const int FrameW = PxTransitionsLib.W;
        public const int FrameH = PxTransitionsLib.H;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 2.0f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("blinds", "百叶帘",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const int N = 12;
        private const float SH = FrameH / (float)N;
        private const float SHUT0 = 0.08f, OPEN0 = 1.02f, STEP = 0.038f, TURN = 0.42f;
        private const float OSTEP = 0.03f, OTURN = 0.4f, FADE0 = 1.72f, FADE1 = 1.94f;

        private readonly uint[] _C;
        private readonly uint _ink;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly bool[] _open = new bool[FrameH];
        private float _t;

        public PxBlinds() : this(null, 1) { }

        public PxBlinds(uint[] palette = null, int seed = 1)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1a120c"), PxColor.Hex("#33241a"), PxColor.Hex("#5a4030"), PxColor.Hex("#8a6848"),
                PxColor.Hex("#c09a6a"), PxColor.Hex("#e8cc98"), PxColor.Hex("#fff0cc"), PxColor.White
            };
            _C = PxColor.Fit(pal, 8);
            _ink = PxColor.Hex("#0b0a10");
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, sparks: new[] { PxColor.White, _C[6], _C[5], _C[4] });
        }

        private float Angle(int i, float t)
        {
            if (t < OPEN0) return (float)Math.PI / 2f * PxMath.OutBack(PxMath.Clamp((t - SHUT0 - i * STEP) / TURN), 1.6f);
            return (float)Math.PI / 2f * (1f - PxTransitionsLib.InOutCubic(PxMath.Clamp((t - OPEN0 - i * OSTEP) / OTURN)));
        }

        public void Update(float dt)
        {
            _t += dt;
            float end = Duration - 0.05f;
            if (_t < FADE0 && _r.Chance(0.8f))
            {
                int i = _r.Int(0, N - 1);
                float th = Angle(i, _t);
                if (th > 0.2f && th < 1.45f)
                    _ps.Spawn(PxKind.Ember, _r.Range(0, FrameW), (i + 1) * SH + _r.Range(-2, 2),
                        _r.Range(-8, 8), -_r.Range(2, 8), Math.Min(_r.Range(0.5f, 1f), end - _t), 0u, 1f);
            }
            _ps.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            // net48 没有 Array.Fill，手写回填（行为一致）
            for (int i2 = 0; i2 < _open.Length; i2++) _open[i2] = true;
            for (int i = 0; i < N; i++)
            {
                float h = Math.Max(1f, (SH + 1f) * (float)Math.Abs(Math.Sin(Angle(i, t))));
                float yc = (i + 0.5f) * SH;
                for (int y = Math.Max(0, (int)Math.Ceiling(yc - h / 2f - 0.5f));
                    y <= Math.Min(FrameH - 1, (int)Math.Floor(yc + h / 2f - 0.5f)); y++)
                    _open[y] = false;
            }

            foreach (var q in _ps.List)
            {
                int y = (int)Math.Floor(q.Y);
                float k = q.K;
                if (q.Delay > 0f || y < 0 || y >= FrameH || !_open[y] || q.X < 0 || q.X >= FrameW) continue;
                bool tw = (q.Seed % 1f) < 0.3f && Math.Sin(t * 14f + q.Seed) > 0f;
                p.Px(q.X, y, tw || k > 0.5f ? PxColor.White : _C[5]);
                if (tw)
                {
                    if (y + 1 < FrameH && _open[y + 1]) p.Px(q.X, y + 1, _C[6]);
                    if (y - 1 >= 0 && _open[y - 1]) p.Px(q.X, y - 1, _C[6]);
                    p.Px(q.X + 1, y, _C[6]);
                    p.Px(q.X - 1, y, _C[6]);
                }
                p.Light(q.X, y, _C[6], (tw ? 0.7f : 0.4f) * k);
            }

            float fade = 1f - PxMath.Clamp((t - FADE0) / (FADE1 - FADE0));
            float appear = PxMath.Clamp(t / SHUT0);

            for (int i = 0; i < N; i++)
            {
                float th = Angle(i, t);
                float s = (float)Math.Sin(th), c = (float)Math.Cos(th);
                float yc = (i + 0.5f) * SH;
                float h = Math.Max(1f, (SH + 1f) * Math.Abs(s));
                int y0 = Math.Max(0, (int)Math.Ceiling(yc - h / 2f - 0.5f));
                int y1 = Math.Min(FrameH - 1, (int)Math.Floor(yc + h / 2f - 0.5f));
                bool under = th > (float)Math.PI / 2f;

                if (h < 2.5f)
                {
                    float k = Math.Min(appear, fade);
                    if (k <= 0f) continue;
                    int yy = (int)Math.Round(yc - 0.5f);
                    p.Rect(0, yy, FrameW, 1, k > 0.66f ? _C[6] : k > 0.33f ? _C[4] : _C[2]);
                    if (h >= 1.5f && yy + 1 < FrameH) p.Rect(0, yy + 1, FrameW, 1, k > 0.5f ? _C[3] : _C[1]);
                    for (int x = 0; x < FrameW; x += 2) p.Light(x, yy, _C[5], 0.18f * k);
                    continue;
                }

                float lit = under ? 0f : c;
                for (int y = y0; y <= y1; y++)
                {
                    int r = y - y0;
                    bool last = y == y1;
                    float v = r / (float)Math.Max(1, y1 - y0);
                    float f = lit * (1f - v * 0.8f);
                    uint col = r == 0 ? (lit > 0.55f ? PxColor.White : lit > 0.3f ? _C[6] : lit > 0.12f ? _C[4] : _ink)
                        : r == 1 ? (lit > 0.45f ? _C[5] : lit > 0.2f ? _C[3] : _ink)
                        : last ? _ink
                        : f > 0.55f ? _C[3] : f > 0.35f ? _C[2] : f > 0.15f ? _C[1] : _ink;
                    p.Rect(0, y, FrameW, 1, col);
                    if (r == 0 && lit > 0.12f)
                        for (int x = 0; x < FrameW; x += 2) p.Light(x, y, _C[5], 0.35f * lit);
                }

                float gap = SH - h;
                if (gap > 0.5f && th > 0.12f && !under)
                {
                    float k = (0.2f + 0.45f * (float)Math.Pow(1f - gap / SH, 1.5)) * Math.Min(1f, th / 0.4f);
                    int gy = y1 + 1;
                    for (int y = gy; y < Math.Min(FrameH, gy + (int)Math.Ceiling(gap)); y++)
                    {
                        float v = (y - gy + 0.5f) / gap;
                        float kk = k * (1f - Math.Abs(v - 0.5f) * 1.2f);
                        if (kk > 0.01f)
                            for (int x = 0; x < FrameW; x++)
                            {
                                p.Light(x, y, _C[6], kk);
                                p.Light(x, y, _C[4], kk * 0.5f);
                            }
                    }
                }

                float u = t < OPEN0 ? PxMath.Clamp((t - SHUT0 - i * STEP) / TURN)
                    : PxMath.Clamp((t - OPEN0 - i * OSTEP) / OTURN);
                if (lit > 0.3f && u > 0.05f && u < 0.95f)
                    PxTransitionsLib.Glint(p, FrameW * (t < OPEN0 ? u : 1f - u), y0,
                        6f * (float)Math.Sin(Math.PI * u), u * 3f, _C[6], _C[5]);
            }
        }
    }
}
