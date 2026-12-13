using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 铁火盆（上游 src/fx/fire/brazier.js 的移植）：三脚架上架着一口盛满炭火的铁盆，火苗冲天、火星四溅，
    /// 铁沿和地面都被照亮。112×148、原点 (56, 136)、时长 3s 循环。
    /// 火舌/火苗/火团/烟/余烬/火星配方改编自 Sprite Fusion 的开源火焰（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBrazier : IPxEffect
    {
        public const int FrameW = 112;
        public const int FrameH = 148;
        public const int FrameOx = 56;
        public const int FrameOy = 136;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("brazier", "火盆",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Rim = -25f, Rx = 15f, Ry = 3f;

        /// <summary>火：[x, 沿口向下起的 y, 高度占比, 半宽, 是否远排]。</summary>
        private static readonly float[][] Tongues =
        {
            new[] { -7f, -1.5f, 0.5f, 2f, 1f },
            new[] { 7.2f, -1.5f, 0.55f, 2f, 1f },
            new[] { -3f, -2.5f, 0.84f, 2.2f, 1f },
            new[] { 3.3f, -2.5f, 0.86f, 2.2f, 1f },
            new[] { -11.5f, 0.5f, 0.2f, 1.5f, 0f },
            new[] { 11.5f, 0.5f, 0.22f, 1.5f, 0f },
            new[] { -8.3f, 0f, 0.34f, 2f, 0f },
            new[] { 8.5f, 0f, 0.38f, 2f, 0f },
            new[] { -4.7f, -0.5f, 0.6f, 2.8f, 0f },
            new[] { 4.9f, -0.5f, 0.64f, 2.8f, 0f },
            new[] { 0f, -1f, 1f, 3.6f, 0f }
        };

        private readonly uint[] _hot;
        private readonly uint[] _iron;
        private readonly int _s;
        private float _t;

        public PxBrazier(uint[] palette = null, uint[] iron = null, int seed = 8)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"),
                PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 9));
            _iron = PxColor.Fit(iron ?? new[]
            {
                PxColor.Hex("#0b0910"), PxColor.Hex("#1c1924"), PxColor.Hex("#302c3a"),
                PxColor.Hex("#4c4658"), PxColor.Hex("#78708a")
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

        /// <summary>三脚架：两条外撇的腿、朝我们的一条、卷起的脚和把它们箍住的铁环。</summary>
        private void Stand(PxPainter p, float fl)
        {
            uint[] I = _iron, H = _hot;
            void Leg(float x0, float y0, float x1, float y1)
            {
                p.Line(x0, y0, x1, y1, u => I[0]);
                p.Line(x0 + 1f, y0, x1 + 1f, y1, u => I[2]);
                p.Line(x0 + 2f, y0, x1 + 2f, y1, u => I[0]);
            }

            // 铁环：远半边在朝我们的那条腿后面
            p.Ellipse(0f, -9f, 9f, 1.8f, d => d > 0.6f ? I[2] : 0u);
            Leg(-6f, -17f, -12f, -1f);
            Leg(4f, -17f, 10f, -1f);
            p.Rect(-14f, -1f, 5f, 1f, I[2]); p.Rect(-15f, 0f, 6f, 1f, I[0]); p.Px(-15f, -1f, I[3]);
            p.Rect(9f, -1f, 5f, 1f, I[2]); p.Rect(9f, 0f, 6f, 1f, I[0]); p.Px(13f, -1f, I[3]);
            p.Rect(-1f, -16f, 3f, 15f, I[0]);
            p.Rect(0f, -16f, 1f, 15f, PxColor.Mix(I[3], H[4], 0.15f * fl));
            p.Rect(-2f, -1f, 5f, 1f, I[2]); p.Rect(-2f, 0f, 5f, 1f, I[0]);
            // 近半边的环：受火光照到的上缘
            p.Ellipse(0f, -9f, 9f, 1.8f, (d, a) =>
                (float)Math.Sin(a) > 0f && d > 0.55f ? (d > 0.85f ? I[0] : I[3]) : 0u);
        }

        /// <summary>盆的前半：铆钉一圈，盆沿被火照亮，往下收成一个暗肚子。</summary>
        private void Bowl(PxPainter p, float fl)
        {
            uint[] I = _iron, H = _hot;
            p.Shade(-Rx - 1f, Rim - 1f, Rx + 1f, Rim + 9f, (x, y, o) =>
            {
                float v = (y - Rim) / 9f, hw = Rx * (float)Math.Sqrt(Math.Max(0f, 1f - v * v * 0.9f))
                                                  - (v > 0.5f ? (v - 0.5f) * 6f : 0f);
                if (Math.Abs(x) > hw + 0.5f || y < Rim) return;
                if (Math.Abs(x) > hw - 0.5f || v > 0.92f) { o.C = I[0]; return; }
                if (y < Rim + 1f) { o.C = PxColor.Mix(I[3], H[4], 0.5f * fl); return; }
                if (y < Rim + 2f) { o.C = I[2]; return; }
                if (y < Rim + 3f)
                {
                    o.C = (int)Math.Round(x) % 4 == 0 ? PxColor.Mix(I[4], H[4], 0.25f * fl) : I[0];
                    return;
                }
                o.C = x < -Rx * 0.45f ? I[2] : x < Rx * 0.25f ? I[1] : I[0];
            });
        }

        /// <summary>盆里堆起的炭：中间鼓出盆沿，缝里保持暗，炭块在热里呼吸。</summary>
        private void Coals(PxPainter p)
        {
            uint[] I = _iron, H = _hot;
            float t = _t, D0 = D;
            int S = _s;
            p.Shade(-Rx, Rim - 6f, Rx, Rim + 1f, (x, y, o) =>
            {
                float top = Rim - 1f - 4f * Math.Max(0f, 1f - (x / (Rx - 1f)) * (x / (Rx - 1f)));
                if (y < top || y > Rim + 0.5f || Math.Abs(x) > Rx - 0.5f) return;
                float lump = PxMath.Rand((int)Math.Floor((x + (int)Math.Floor(y) * 1.5f) / 3f), (int)Math.Floor(y / 2f), S + 20);
                bool edge = y < top + 1f;
                if (PxMath.Rand((int)Math.Floor(x), (int)Math.Floor(y), S + 21) < 0.16f || (edge && lump < 0.3f))
                {
                    o.C = I[0];
                    return;
                }
                float g = (0.5f + 0.5f * (float)Math.Sin((t / D0) * Math.PI * 4 + lump * 40f)) * (edge ? 0.7f : 1f);
                o.K = 0.3f * g;
                o.C = g > 0.72f ? H[2] : g > 0.5f ? H[3] : g > 0.3f ? H[4] : g > 0.15f ? H[5] : H[6];
            });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int S = _s;
            uint[] H = _hot;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);
            float fl = 0.74f + 0.16f * n(7.3f, S + 1, 0f) + 0.1f * n(19f, S + 2, 0f);
            uint glow = PxColor.Mix(PxColor.Mix(H[3], H[4], 0.5f), PxColor.White, 0.25f);
            uint[] sparks = { H[1], H[2], H[4], H[5] };
            uint[] emb = { H[1], H[2], H[4], H[6] };

            PxFireLib.FloorLight(p, 0f, 0.5f, 40f, 7f, glow, 0.32f * fl);
            Stand(p, fl);
            // 盆沿的后半，在火后面
            p.Ellipse(0f, Rim, Rx, Ry, (d, a) =>
                (float)Math.Sin(a) < 0f && d > 0.7f ? (d > 0.88f ? _iron[0] : PxColor.Mix(_iron[3], H[4], 0.3f * fl)) : 0u);
            PxFireLib.Burn(p, t, Tongues, new PxBurnOpts
            {
                Hot = H, D = D, Seed = S, X = 0f, Y = Rim, Height = 32f, Lean = 0.1f, Spread = 7f,
                Puffs = 8f, Licks = 4f, Smoke = 14f, SmokeSize = 3f, SmokeLifeMin = 1.6f, SmokeLifeMax = 2.4f,
                Embers = 10f, GlowR = 58f, Glow = 1.4f, Wind = 3f,
                Mid = () => { Coals(p); Bowl(p, fl); }
            });

            // 火星：顺着热流冲上去的快线，慢了、飘了、凉成高处的余烬
            var rnd = new PxMath.Rng(unchecked((int)PxMath.Hash(S + 600, 3)));
            int count = (int)Math.Round(60f * D);
            for (int i = 0; i < count; i++)
            {
                float side = rnd.Range(-1f, 1f);
                float qx = side * 8f, qy = Rim - rnd.Range(4f, 18f);
                float vx0 = side * rnd.Range(10f, 40f), vy0 = -rnd.Range(70f, 150f);
                float life = rnd.Range(0.7f, 1.7f), a0 = rnd.Range(0f, 6.3f), w = rnd.Range(1.8f, 3.2f);
                float m = rnd.Range(3f, 8f);
                bool big = rnd.Chance(0.12f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float x, y, vx, vy;
                    PxFireLib.Drift(qx, qy, vx0, vy0, age, 0f, -22f, 1.9f, 1.9f, out x, out y, out vx, out vy);
                    float k = 1f - age / life;
                    float wob = m * ((float)Math.Sin(age * w + a0) - (float)Math.Sin(a0)) * Math.Min(1f, age * 1.5f);
                    float wv = m * w * (float)Math.Cos(age * w + a0) * Math.Min(1f, age * 1.5f);
                    if ((float)Math.Sqrt((vx + wv) * (vx + wv) + vy * vy) > 40f)
                        PxFireLib.Spark(p, x + wob, y, vx + wv, vy, k, sparks);
                    else
                        PxFireLib.Ember(p, x + wob, y, k, big ? 2f : 1f, emb, age * 40f + a0);
                }
            }
        }
    }
}
