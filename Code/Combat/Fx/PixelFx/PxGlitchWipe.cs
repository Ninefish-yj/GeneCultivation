using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 故障擦除（上游 src/fx/transitions/glitch-wipe.js 移植）：撕裂的黑带抖动扫过屏幕，卡住又回跳，
    /// 锯齿边裂成品红/青色重影并喷数据碎片；随后黑带继续撕裂离开。320×180、原点 (0,0)、时长 1.8s、30fps、夜空底。
    /// 白/青/品红碎点改编自 Sprite Fusion 开源 blink（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGlitchWipe : IPxEffect
    {
        public const int FrameW = PxTransitionsLib.W;
        public const int FrameH = PxTransitionsLib.H;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 1.8f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("glitch-wipe", "故障擦除",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float TICK = 1f / 18f;
        private const float IN0 = 0.03f, IN1 = 0.78f, OUT0 = 0.98f, OUT1 = 1.66f;

        private sealed class Band
        {
            public int I, Y, H, Dir;
            public float Off, T0, T1, O0, O1;
        }

        private readonly uint[] _C;
        private readonly uint _ink, _red;
        private readonly int _s;
        private readonly List<Band> _bands;
        private float _t;

        public PxGlitchWipe() : this(null, "#ff2d6f", 1) { }

        public PxGlitchWipe(uint[] palette = null, string split = "#ff2d6f", int seed = 1)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#041418"), PxColor.Hex("#08303a"), PxColor.Hex("#0c5260"), PxColor.Hex("#108088"),
                PxColor.Hex("#18b4b0"), PxColor.Hex("#4ce8d8"), PxColor.Hex("#b4fff0"), PxColor.White
            };
            _C = PxColor.Fit(pal, 8);
            _ink = PxColor.Hex("#0b0a10");
            _red = PxColor.Hex(split);
            _s = seed;
            _bands = BuildBands(seed);
        }

        private List<Band> BuildBands(int seed)
        {
            var outp = new List<Band>();
            int y = 0, i = 0;
            while (y < FrameH)
            {
                float r = PxMath.Rand(i, seed);
                int h = Math.Min(FrameH - y, r < 0.4f ? 5 + (int)Math.Floor(PxMath.Rand(i, seed + 1) * 6f)
                    : r < 0.85f ? 10 + (int)Math.Floor(PxMath.Rand(i, seed + 1) * 10f)
                    : 20 + (int)Math.Floor(PxMath.Rand(i, seed + 1) * 12f));
                float a = PxMath.Clamp(0.5f + 0.55f * PxMath.Noise(y / 40f, seed + 9) + (PxMath.Rand(i, seed + 2) - 0.5f) * 0.25f);
                float b = PxMath.Clamp(0.5f + 0.55f * PxMath.Noise(y / 40f, seed + 19) + (PxMath.Rand(i, seed + 3) - 0.5f) * 0.25f);
                float span = 0.32f + PxMath.Rand(i, seed + 6) * 0.12f;
                outp.Add(new Band
                {
                    I = i, Y = y, H = h,
                    Dir = PxMath.Rand(i, seed + 4) < 0.82f ? 1 : -1,
                    Off = PxMath.Rand(i, seed + 5),
                    T0 = IN0 + a * (IN1 - IN0 - span),
                    T1 = IN0 + a * (IN1 - IN0 - span) + span,
                    O0 = OUT0 + b * (OUT1 - OUT0 - span),
                    O1 = OUT0 + b * (OUT1 - OUT0 - span) + span
                });
                y += h;
                i++;
            }
            return outp;
        }

        private float Tear(Band b, float t, float t0, float t1, int salt)
        {
            if (t <= t0) return 0f;
            if (t >= t1) return 1f;
            int n = (int)Math.Floor((t + b.Off * TICK) / TICK);
            while (n > 0 && PxMath.Rand(n, b.I, salt) < 0.22f) n--;
            float tq = n * TICK - b.Off * TICK;
            float u = PxMath.Clamp((tq - t0) / (t1 - t0));
            return PxMath.Clamp(PxMath.InOutQuad(u) + (PxMath.Rand(n, b.I, salt + 1) - 0.6f) * 0.12f * (float)Math.Sin(Math.PI * u));
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int fr = (int)Math.Floor(t / TICK);
            bool outg = t >= OUT0;

            foreach (var b in _bands)
            {
                float k = outg ? Tear(b, t, b.O0, b.O1, 7) : Tear(b, t, b.T0, b.T1, 3);
                if ((!outg && k <= 0f) || (outg && k >= 1f)) continue;
                bool moving = k > 0f && k < 1f;
                float slip = moving && PxMath.Rand(fr, b.I, 11) < 0.12f
                    ? (float)Math.Round((PxMath.Rand(fr, b.I, 12) - 0.5f) * 18f) : 0f;
                float fwd = b.Dir;
                float e = (fwd > 0 ? k * FrameW : FrameW - k * FrameW) + slip;

                for (int y = b.Y; y < b.Y + b.H; y++)
                {
                    float jag = moving ? (float)Math.Round((PxMath.Rand(fr, y, 14) - 0.5f) * 6f
                        + (PxMath.Rand(fr >> 1, b.I, 15) - 0.5f) * 6f) : 0f;
                    int ex = PxMath.ClampInt((int)Math.Round(e + jag), 0, FrameW);
                    bool behind = (fwd > 0) != outg;
                    if (behind) { if (ex > 0) p.Rect(0, y, ex, 1, _ink); }
                    else if (ex < FrameW) p.Rect(ex, y, FrameW - ex, 1, _ink);
                    if (!moving) continue;

                    int e1 = behind ? ex - 1 : ex;
                    int side = behind ? 1 : -1;
                    int sp = 2 + ((b.I + fr) % 3);
                    p.Px(e1, y, PxColor.White);
                    p.Px(e1 + side * sp, y, _red);
                    p.Px(e1 + side * (sp + 1), y, _red);
                    p.Px(e1 - side * (sp + 1), y, _C[5]);
                    p.Px(e1 - side * (sp + 2), y, _C[4]);
                    p.Light(e1, y, PxColor.White, 0.45f);
                    p.Light(e1 + side * (sp + 1), y, _red, 0.5f);
                    p.Light(e1 + side * (sp + 3), y, _red, 0.22f);
                    p.Light(e1 - side * (sp + 1), y, _C[5], 0.45f);
                    p.Light(e1 - side * (sp + 3), y, _C[5], 0.22f);
                }

                if (!moving) continue;
                int edge2 = PxMath.ClampInt((int)Math.Round(e), 0, FrameW);
                int open = ((fwd > 0) != outg) ? 1 : -1;
                p.Glow(edge2, b.Y + b.H / 2f, b.H * 0.7f + 7, (b.I & 1) != 0 ? _red : _C[5], 0.28f);

                for (int s = 0; s < b.H; s++)
                {
                    if (PxMath.Rand(fr, b.I, 100 + s) > 0.55f) continue;
                    int x = edge2 + open * (int)Math.Round(PxMath.Rand(fr, b.I, 200 + s) * PxMath.Rand(fr, b.I, 200 + s) * 22f - 4f);
                    int y = b.Y + (int)Math.Floor(PxMath.Rand(fr, b.I, 300 + s) * b.H);
                    uint[] tab = { PxColor.White, _C[6], _C[5], _red };
                    p.Px(x, y, tab[(int)Math.Floor(PxMath.Rand(fr, b.I, 400 + s) * 4f)]);
                }

                for (int s = 0; s < 4; s++)
                {
                    if (PxMath.Rand(fr, b.I, 20 + s) > 0.5f) continue;
                    int len = 2 + (int)Math.Floor(PxMath.Rand(fr, b.I, 30 + s) * PxMath.Rand(fr, b.I, 30 + s) * 60f);
                    bool ahead = PxMath.Rand(fr, b.I, 40 + s) < 0.6f;
                    int d = (int)Math.Floor(Math.Pow(PxMath.Rand(fr, b.I, 50 + s), 1.5) * 70f) + 4;
                    int y = b.Y + (int)Math.Floor(PxMath.Rand(fr, b.I, 60 + s) * b.H);
                    int x = ahead ? (open > 0 ? edge2 + d : edge2 - d - len) : open > 0 ? edge2 - d - len : edge2 + d;
                    uint[] tab = { PxColor.White, _C[6], _C[5], _red };
                    uint c = tab[(int)Math.Floor(PxMath.Rand(fr, b.I, 70 + s) * 4f)];
                    p.Rect(x, y, len, 1, c);
                    for (int q = 0; q < len; q += 3) p.Light(x + q, y, c, 0.35f);
                }

                if (b.H >= 8 && PxMath.Rand(fr, b.I, 80) < 0.35f)
                {
                    int bw = 6 + (int)Math.Floor(PxMath.Rand(fr, b.I, 81) * 10f);
                    int bh = 3 + (int)Math.Floor(PxMath.Rand(fr, b.I, 82) * Math.Min(6, b.H - 3));
                    int x = edge2 + open * (int)Math.Floor(PxMath.Rand(fr, b.I, 83) * 24f - 4f) - (open < 0 ? bw : 0);
                    int y = b.Y + (int)Math.Floor(PxMath.Rand(fr, b.I, 84) * (b.H - bh));
                    uint c = PxMath.Rand(fr, b.I, 85) < 0.5f ? _C[5] : _red;
                    p.Rect(x, y, bw, 1, c);
                    p.Rect(x, y + bh - 1, bw, 1, c);
                    p.Rect(x, y, 1, bh, c);
                    p.Rect(x + bw - 1, y, 1, bh, c);
                    for (int q = 0; q < bw; q += 2) p.Light(x + q, y, c, 0.25f);
                }
            }

            if (t > IN1 && t < OUT0 + 0.05f)
            {
                for (int s = 0; s < 3; s++)
                {
                    if (PxMath.Rand(fr, s, 90) > 0.4f) continue;
                    int y = (int)Math.Floor(PxMath.Rand(fr, s, 91) * FrameH);
                    int x = (int)Math.Floor(PxMath.Rand(fr, s, 92) * FrameW);
                    int len = 3 + (int)Math.Floor(PxMath.Rand(fr, s, 93) * PxMath.Rand(fr, s, 93) * 40f);
                    uint c = s == 0 ? _C[4] : s == 1 ? _C[3] : _red;
                    p.Rect(x, y, len, 1, c);
                }
            }
        }
    }
}
