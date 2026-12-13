using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灵焰（上游 src/fx/fire/spirit-flame.js 的移植）：一团悬在空中的冷蓝青色鬼火——亮边围绕空心的暗心，
    /// 一道波顺着细尾往上爬，尖端卷下絮片，冷火星上升。80×124、原点 (40, 94)、时长 3s 循环。
    /// 分层火舌、被噪声撕开的边缘与甩出的火团改编自 Sprite Fusion 开源火焰（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSpiritFlame : IPxEffect
    {
        public const int FrameW = 80;
        public const int FrameH = 124;
        public const int FrameOx = 40;
        public const int FrameOy = 94;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("spirit-flame", "灵焰",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;
        private const float Tau = (float)(Math.PI * 2);

        /// <summary>反相分层：边缘最亮，往内一圈青、暗空心，底部一颗淡核。</summary>
        private static readonly float[][] Ghost =
        {
            new[] { 1f, 1f, 1f }, new[] { 0.8f, 0.92f, 3f }, new[] { 0.6f, 0.78f, 6f },
            new[] { 0.3f, 0.42f, 2f }, new[] { 0.14f, 0.22f, 0f }
        };

        private readonly uint[] _hot;
        private readonly int _s;
        private float _t;

        public PxSpiritFlame(uint[] palette = null, int seed = 7)
        {
            _hot = PxFireLib.HotFirst(PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#040a16"), PxColor.Hex("#08203a"), PxColor.Hex("#0b3a52"),
                PxColor.Hex("#0f5e6e"), PxColor.Hex("#16908e"), PxColor.Hex("#2cc4b4"),
                PxColor.Hex("#7ef0dc"), PxColor.Hex("#c8fff2"), PxColor.Hex("#ffffff")
            }, 9));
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

        /// <summary>
        /// 中心线带波的泪滴状火舌：按层逐行画，底部圆、中段鼓、上端拉细。
        /// centre(v, r) 给出该行中心的横向偏移（波 + 倾斜）。
        /// </summary>
        private static void GhostTongue(PxPainter p, float x, float y, float h, float w,
            Func<float, float, float> centre, PxFireLib.NoiseFn n, int seed, uint[] hot,
            float[][] layers, float jit = 0.5f)
        {
            foreach (var layer in layers)
            {
                float lw = layer[0], lh = layer[1], L = h * lh;
                uint c = hot[(int)layer[2]];
                for (int r = 0; r <= L; r++)
                {
                    float u = r / Math.Max(1f, L), v = r / h;
                    float half = w * lw * (float)Math.Pow(1f - u, 0.75f) * Math.Min(1f, (r + 1.5f) / 4f)
                                 + n(6f, seed, r * 0.4f) * jit * u;
                    if (half < 0.3f) continue;
                    float cx = x + centre(v, r), Y = (float)Math.Round(y - r);
                    for (float px = (float)Math.Round(cx - half), x1 = (float)Math.Round(cx + half); px <= x1; px++)
                        p.Px(px, Y, c);
                }
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t, ph = t / D;
            int S = _s;
            uint[] H = _hot;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);
            uint cold = PxColor.Mix(H[3], PxColor.White, 0.15f);
            float bob = (float)Math.Sin(ph * Tau) * 1.5f;

            // 波：一个循环里沿火舌爬两次、越往上越大；整团火还随慢速漂移倾斜
            float lean = n(0.67f, S + 2, 0f) * 3f;
            float Wave(float v, float r, float k = 0f)
            {
                return ((float)Math.Sin(r * 0.24f - ph * Tau * 2f + k) * 2.2f
                        + (float)Math.Sin(r * 0.11f - ph * Tau + k * 0.5f) * 3.2f) * v * v + lean * v * v;
            }

            float h0 = 44f * (0.92f + 0.08f * n(1.3f, S + 3, 0f)), y0 = bob;

            // 投出的冷光
            float br = 0.9f + 0.1f * n(2f, S + 4, 0f);
            p.Glow(0f, y0 - 16f, 60f, cold, 0.36f * br);
            p.Glow(Wave(0.5f, 20f) * 0.5f, y0 - 20f, 26f, H[2], 0.2f * br);

            // 尖端卷下的絮片：往上飘、越飘越薄
            var rnd = new PxMath.Rng(unchecked((int)PxMath.Hash(S + 300, 40)));
            int curlN = (int)Math.Round(40f * D);
            for (int i = 0; i < curlN; i++)
            {
                float qx = rnd.Range(-4f, 4f), qy = -h0 * rnd.Range(0.55f, 0.95f);
                float qvx = rnd.Range(-7f, 7f), qvy = -rnd.Range(10f, 22f);
                float life = rnd.Range(1f, 1.9f), size = rnd.Range(1.4f, 2.8f);
                float a0 = rnd.Range(0f, Tau), w = rnd.Range(2f, 3.5f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float x, y, vx, vy;
                    PxFireLib.Drift(qx + Wave(0.9f, 26f) * 0.5f, qy + y0, qvx, qvy, age, 0f, -6f, 1.2f, 0.6f,
                        out x, out y, out vx, out vy);
                    float cx = x + (float)Math.Sin(age * w + a0) * 3f * (age + 0.2f);
                    float a = Math.Min(1f, age * 5f) * (1f - age / life);
                    PxFireLib.Soft(p, cx, y, size * (0.8f + age * 0.8f), H[4], 0.35f * a);
                    PxFireLib.Soft(p, cx - 0.4f, y - 0.6f, size * 0.5f * (0.8f + age * 0.5f), H[2], 0.4f * a * (1f - age / life));
                    p.Glow(cx, y, 6f, H[3], 0.15f * a);
                }
            }

            // 两侧细絮：忽长忽短、卷着飘出去
            float wl = Math.Max(0f, 0.25f + 0.55f * n(1.7f, S + 6, 0f));
            float wr = Math.Max(0f, 0.25f + 0.55f * n(1.7f, S + 7, 0f));
            if (wl > 0.12f)
                GhostTongue(p, -4f, y0 - 4f, h0 * wl, 2.4f,
                    (v, r) => Wave(v, r, 2.1f) - 6f * v * v + 3f * (float)Math.Sin(v * 5f - ph * Tau * 2f) * v,
                    n, S * 11 + 1, H, Ghost);
            if (wr > 0.12f)
                GhostTongue(p, 4.2f, y0 - 4f, h0 * wr, 2.4f,
                    (v, r) => Wave(v, r, -1.8f) + 6f * v * v - 3f * (float)Math.Sin(v * 5f - ph * Tau * 2f + 1f) * v,
                    n, S * 11 + 2, H, Ghost);

            // 空心的主体
            GhostTongue(p, 0f, y0, h0, 8.6f, (v, r) => Wave(v, r), n, S * 11, H, Ghost, 0.6f);

            // 空心处往上飘的两条亮丝
            for (int k = 0; k < 2; k++)
            {
                for (int r = 4; r < h0 * 0.72f; r++)
                {
                    float v = r / h0;
                    float x = Wave(v, r) + (float)Math.Sin(r * 0.35f - ph * Tau * 3f + k * Math.PI) * 2.2f * (1f - v);
                    bool on = (float)Math.Sin(r * 0.2f - ph * Tau * 4f + k * 2f) > 0.2f;
                    if (on) p.Px(x, y0 - r, k != 0 ? H[2] : H[1]);
                }
            }

            // 沿火体的光
            foreach (float v in new[] { 0.2f, 0.45f, 0.7f })
                p.Glow(Wave(v, h0 * v), y0 - h0 * v, 12f, H[2], 0.16f * br);

            // 火里低声呼吸的淡核
            p.Glow(0f, y0 - 4f, 9f, H[1], 0.22f + 0.06f * n(3f, S + 5, 0f));

            // 冷火星：升起来、闪着
            var sparkRnd = new PxMath.Rng(unchecked((int)PxMath.Hash(S + 400, 34)));
            int sparkN = (int)Math.Round(34f * D);
            for (int i = 0; i < sparkN; i++)
            {
                float qx = sparkRnd.Range(-7f, 7f), qy = -sparkRnd.Range(4f, 28f);
                float qvx = sparkRnd.Range(-12f, 12f), qvy = -sparkRnd.Range(14f, 34f);
                float life = sparkRnd.Range(0.9f, 1.8f), a0 = sparkRnd.Range(0f, Tau);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float x, y, vx, vy;
                    PxFireLib.Drift(qx, qy + y0, qvx, qvy, age, 0f, -10f, 1.2f, 1.2f, out x, out y, out vx, out vy);
                    float k = 1f - age / life, tw = 0.5f + 0.5f * (float)Math.Sin(age * 14f + a0);
                    float sx = x + (float)Math.Sin(age * 3f + a0) * 3f;
                    if (k * (0.4f + 0.6f * tw) < 0.2f) continue;
                    p.Px(sx, y, tw > 0.7f && k > 0.5f ? H[0] : k > 0.5f ? H[1] : H[3]);
                    if (tw > 0.85f && k > 0.6f)
                    {
                        p.Px(sx - 1f, y, H[3]); p.Px(sx + 1f, y, H[3]);
                        p.Px(sx, y - 1f, H[3]); p.Px(sx, y + 1f, H[3]);
                    }
                    p.Glow(sx, y, 4f, H[2], 0.3f * k);
                }
            }
        }
    }
}
