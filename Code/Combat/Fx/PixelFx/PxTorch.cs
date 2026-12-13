using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 墙上火把（上游 src/fx/fire/torch.js 的移植）：铁托架上浸了沥青的布头在烧——火舌、撕下的火苗与火团、
    /// 烟、余烬，墙上映着一团颤动的光。72×120、原点 (36, 94)、时长 2s 循环。
    /// 火舌/火苗/火团/烟/余烬配方改编自 Sprite Fusion 的开源火焰（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTorch : IPxEffect
    {
        public const int FrameW = 72;
        public const int FrameH = 120;
        public const int FrameOx = 36;
        public const int FrameOy = 94;
        public const float Duration = 2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("torch", "火把",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;
        private const float Base = -16f;

        /// <summary>火焰：[x, 布头顶端起的 y, 高度占比, 半宽, 是否远排]。</summary>
        private static readonly float[][] Tongues =
        {
            new[] { -1.9f, -1f, 0.74f, 2f, 1f },
            new[] { 2.1f, -1f, 0.7f, 2f, 1f },
            new[] { -3.4f, 0.5f, 0.42f, 1.6f, 0f },
            new[] { 3.6f, 0.5f, 0.46f, 1.6f, 0f },
            new[] { 0f, 0f, 1f, 2.9f, 0f }
        };

        private readonly uint[] _hot;
        private readonly uint[] _wood;
        private readonly uint[] _iron;
        private readonly int _s;
        private float _t;

        public PxTorch(uint[] palette = null, uint[] wood = null, uint[] iron = null, int seed = 4)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"),
                PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 9));
            _wood = PxColor.Fit(wood ?? new[]
            {
                PxColor.Hex("#0e080a"), PxColor.Hex("#24130f"), PxColor.Hex("#3b2216"),
                PxColor.Hex("#5a3520"), PxColor.Hex("#8a5a34"), PxColor.Hex("#b9884f")
            }, 6);
            _iron = PxColor.Fit(iron ?? new[]
            {
                PxColor.Hex("#0d0b12"), PxColor.Hex("#1e1b26"), PxColor.Hex("#363242"),
                PxColor.Hex("#5b5566"), PxColor.Hex("#8a8396")
            }, 5);
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p)
        {
        }

        /// <summary>墙上的铁托架：带倒角的板 + 两颗铆钉，火光照在受光边上。</summary>
        private void Plate(PxPainter p, float fl)
        {
            uint[] I = _iron, H = _hot;
            p.Shade(-5.5f, -5.5f, 5.5f, 11.5f, (x, y, o) =>
            {
                if (x < -5f || x > 5f || y < -5f || y > 11f) { o.C = I[0]; return; }
                bool rv = Math.Abs(x) < 0.6f && (Math.Abs(y + 3.5f) < 0.6f || Math.Abs(y - 9.5f) < 0.6f);
                if (rv) { o.C = PxColor.Mix(I[4], H[3], 0.35f * fl); return; }
                if (y < -4f || x < -4f) { o.C = PxColor.Mix(I[3], H[4], 0.3f * fl); return; }
                if (y > 10f || x > 4f) { o.C = I[1]; return; }
                o.C = y < 2f ? I[2] : I[1];
            });
        }

        /// <summary>木柄：越往下越粗，中间一条受光的木纹。</summary>
        private void Handle(PxPainter p)
        {
            uint[] W = _wood;
            p.Shade(-3f, -12f, 3f, 15f, (x, y, o) =>
            {
                float half = 1.3f + PxMath.Clamp((14f - y) / 26f) * 0.9f;
                if (Math.Abs(x) > half + 0.5f || y > 14.5f) return;
                if (Math.Abs(x) > half - 0.5f || y > 13.5f) { o.C = W[0]; return; }
                float g = PxMath.Rand((int)Math.Floor(y / 3f), (int)Math.Round(x), 9);
                o.C = x < -0.3f ? (g < 0.3f ? W[2] : W[4]) : g < 0.4f ? W[1] : W[2];
            });
        }

        /// <summary>扣住木柄的铁环。</summary>
        private void Ring(PxPainter p, float fl)
        {
            uint[] I = _iron, H = _hot;
            p.Rect(-3f, -2f, 7f, 4f, I[0]);
            p.Rect(-2f, -1f, 5f, 1f, PxColor.Mix(I[4], H[3], 0.3f * fl));
            p.Rect(-2f, 0f, 5f, 1f, I[2]);
        }

        /// <summary>
        /// 布头：浸了沥青的破布用绳捆着、上口像杯一样张开，烧着的地方焦黑，褶子里有余烬在呼吸。
        /// </summary>
        private void Wrap(PxPainter p)
        {
            uint[] W = _wood, I = _iron, H = _hot;
            float t = _t, D0 = D;
            p.Shade(-6f, Base - 2f, 6f, -9f, (x, y, o) =>
            {
                float v = (y - (Base - 1.5f)) / 7.5f, half = 4.6f - v * 1.9f;
                if (Math.Abs(x) > half + 0.5f || y < Base - 1.5f || y > -9.5f) return;
                if (Math.Abs(x) > half - 0.5f || y > -10.5f) { o.C = W[0]; return; }
                bool cord = (int)Math.Floor(y - x * 0.6f + 40f) % 3 == 0;
                float h = PxMath.Rand((int)Math.Floor(x), (int)Math.Floor(y), 31);
                if (v < 0.45f)
                {
                    if (h < 0.42f)
                    {
                        float g = 0.5f + 0.5f * (float)Math.Sin((t / D0) * Math.PI * 4 + h * 40f);
                        o.K = 0.3f * g;
                        o.C = g > 0.66f ? H[2] : g > 0.33f ? H[4] : H[5];
                        return;
                    }
                    o.C = h < 0.75f ? W[0] : W[1];
                    return;
                }
                if (cord) { o.C = I[2]; return; }
                o.C = x < -1f ? W[3] : x < 1.5f ? W[2] : W[1];
            });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int S = _s;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);
            float fl = 0.74f + 0.16f * n(7.3f, S + 1, 0f) + 0.1f * n(19f, S + 2, 0f);

            Plate(p, fl);
            Handle(p);
            Ring(p, fl);
            PxFireLib.Burn(p, t, Tongues, new PxBurnOpts
            {
                Hot = _hot, D = D, Seed = S, X = 0f, Y = Base, Height = 20f, Lean = 0.12f, Spread = 4f,
                Puffs = 10f, Licks = 5f, Smoke = 7f, SmokeSize = 2.3f, SmokeLifeMin = 1.3f, SmokeLifeMax = 2.1f,
                Embers = 7f, GlowR = 48f, Glow = 1.25f, Wind = 2f,
                Mid = () => Wrap(p)
            });
        }
    }
}
