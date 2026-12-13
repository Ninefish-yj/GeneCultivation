using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雾（上游 src/fx/weather/fog.js 的移植）：三层深度的雾 banks 缓慢交错漂移，带受光雾脊；
    /// 前缘几条更快的薄雾丝滑过。320×180、原点 (160,170)、时长 12s 循环。
    /// 雾带分层配方改编自 Sprite Fusion 开源雾（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFog : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 170;
        public const float Duration = 12f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fog", "迷雾",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private const int W = FrameW;
        private static readonly float[] T = { 0.3f, 0.5f, 0.7f };
        private const float BW = 0.06f;

        private sealed class BankCfg
        {
            public float Top, Base, Bot, Sx, Sy, Lap, Alpha, Warp, CrestFrom;
            public int[] Tone;
            public int Crest;
        }

        private static readonly BankCfg[] Banks =
        {
            new BankCfg { Top = -84, Base = -40, Bot = -20, Sx = 1.6f, Sy = 2.2f, Lap = 1, Alpha = 0.24f, Tone = new[] { 2, 3, 4 }, Crest = 5, Warp = 16, CrestFrom = 3 },
            new BankCfg { Top = -62, Base = -24, Bot = -2,  Sx = 1.0667f, Sy = 2.5f, Lap = 1, Alpha = 0.30f, Tone = new[] { 2, 3, 4 }, Crest = 5, Warp = 22, CrestFrom = 2 },
            new BankCfg { Top = -42, Base = -8,  Bot = 10,  Sx = 0.8f, Sy = 2.8f, Lap = 1, Alpha = 0.36f, Tone = new[] { 2, 3, 5 }, Crest = 6, Warp = 28, CrestFrom = 1 },
        };

        private readonly uint[] _C;
        private readonly int _s;
        private readonly float[] _br = new float[W];
        private readonly float[][] _p1 = { new float[W], new float[W], new float[W] };
        private readonly float[][] _p2 = { new float[W], new float[W], new float[W] };
        private readonly float[] _warp = new float[W];
        private float _t;

        public PxFog() : this(null, 5) { }

        public PxFog(uint[] palette = null, int seed = 5)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#14121e"), PxColor.Hex("#24213a"), PxColor.Hex("#363250"),
                PxColor.Hex("#4f4a6c"), PxColor.Hex("#6d688b"), PxColor.Hex("#918cab"),
                PxColor.Hex("#bdb8d4"), PxColor.Hex("#ece8f6")
            };
            _C = PxColor.Fit(pal, 8);
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private void Bank(PxPainter p, int n)
        {
            var B = Banks[n];
            var F = new PxWeatherLib.Field(_s * 7 + n, 256, 128);
            var G = new PxWeatherLib.Field(_s * 7 + 11, 256, 128, new[] { 4, 8, 16 });
            float drift = (256f * B.Lap * _t) / D;
            float boil = (128f * _t) / D;
            var prev1 = _p1[n];
            var prev2 = _p2[n];
            var tones = new[] { _C[B.Tone[0]], _C[B.Tone[1]], _C[B.Tone[2]] };
            uint crest = PxColor.Mix(_C[B.Crest], PxColor.White, 0.12f + 0.08f * n);
            Array.Clear(prev1, 0, prev1.Length);
            Array.Clear(prev2, 0, prev2.Length);
            for (int i = 0; i < W; i++)
                _br[i] = 2f * (float)Math.Sin(PxWeatherLib.Tau * _t / D + (i - 160) * 0.006f + n * 1.7f);

            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Rows(p, box, B.Top - 2f, B.Bot, (y, R) =>
            {
                float prof = PxMath.Smooth(B.Top, B.Base, y) * (1f - PxMath.Smooth(B.Bot - (B.Bot < 10 ? 14 : 4), B.Bot + 1f, y));
                for (int i = 0; i < W; i += 2)
                {
                    float w = G.Sample(i * 0.35f + n * 70f, y * 0.5f + boil) - 0.5f;
                    _warp[i] = w;
                    _warp[i + 1] = w;
                }
                for (int i = 0; i < W; i++)
                {
                    float x = i - 160f + 0.5f, w = _warp[i];
                    float nn = PxMath.Clamp((F.Sample(x * B.Sx + drift + w * B.Warp, (y + _br[i]) * B.Sy + w * 8f) - 0.5f) * 2.6f + 0.5f) - 0.5f;
                    float f = prof <= 0.01f ? 0f : (prof * 0.72f + nn * 0.95f) * (0.6f + 0.5f * prof);
                    float above = prev2[i];
                    prev2[i] = prev1[i];
                    prev1[i] = f;
                    if (f <= T[0]) continue;
                    float th = PxWeatherLib.Bayer(i, (int)y) * BW;
                    int band = f > T[2] + th ? 2 : f > T[1] + th ? 1 : 0;
                    int solid = f > T[2] ? 2 : f > T[1] ? 1 : 0;
                    if (solid >= B.CrestFrom && above < T[solid])
                    {
                        R.C[i] = crest;
                        R.A[i] = B.Alpha * 0.95f;
                        R.L[i] = _C[6];
                        R.K[i] = 0.07f;
                    }
                    else
                    {
                        R.C[i] = tones[band];
                        R.A[i] = B.Alpha * (0.55f + 0.25f * band);
                        if (band == 2) { R.L[i] = _C[5]; R.K[i] = 0.03f + 0.02f * n; }
                    }
                    R.B[i] = 1;
                }
            });
        }

        private void Streaks(PxPainter p, bool front)
        {
            var F = new PxWeatherLib.Field(_s * 7 + 20 + (front ? 1 : 0), 256, 128);
            float drift = (256f * _t) / D;
            float sx = front ? 0.4f : 0.5f;
            float y0 = front ? -40f : -96f, y1 = front ? 6f : -30f;
            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Rows(p, box, y0, y1, (y, R) =>
            {
                float env = PxMath.Smooth(y0, y0 + 10f, y) * (1f - PxMath.Smooth(y1 - 10f, y1, y));
                for (int i = 0; i < W; i++)
                {
                    float x = i - 160f + 0.5f;
                    float s = (F.Sample(x * sx + drift, y * 6.5f + 30f) - 0.64f) * 3f * env;
                    if (s <= 0.05f) continue;
                    R.C[i] = s > 0.35f ? _C[5] : _C[4];
                    R.A[i] = Math.Min(0.4f, s);
                    R.B[i] = 1;
                    R.L[i] = _C[5];
                    R.K[i] = s * 0.05f;
                }
            });
        }

        public void DrawBack(PxPainter p)
        {
            Bank(p, 0);
            Bank(p, 1);
        }

        public void Draw(PxPainter p)
        {
            Bank(p, 2);
            Streaks(p, true);
        }
    }
}
