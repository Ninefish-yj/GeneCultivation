using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蜡烛（上游 src/fx/fire/candle.js 的移植）：黄铜碟里一支蜡烛——安静的火焰带一圈蓝色焰根，
    /// 轻轻摇摆、偶尔窜高，光晕里浮着尘埃，一滴蜡沿烛身滑下、停在自己的蜡珠上。
    /// 56×76、原点 (28, 64)、时长 4s 循环。分层火舌改编自 Sprite Fusion 开源火焰（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCandle : IPxEffect
    {
        public const int FrameW = 56;
        public const int FrameH = 76;
        public const int FrameOx = 28;
        public const int FrameOy = 64;
        public const float Duration = 4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("candle", "蜡烛",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration, Top = -16f, Wick = Top - 3f;
        private const float DripX = 4f, DripY0 = Top + 2f, DripY1 = -7f;

        /// <summary>平静的火焰：橙边包金、黄、淡心，底部一小颗白核。</summary>
        private static readonly float[][] Calm =
        {
            new[] { 1f, 1f, 5f }, new[] { 0.8f, 0.88f, 3f }, new[] { 0.6f, 0.72f, 2f },
            new[] { 0.38f, 0.52f, 1f }, new[] { 0.18f, 0.3f, 0f }
        };

        private readonly uint[] _hot;
        private readonly uint[] _root;
        private readonly uint[] _wax;
        private readonly uint[] _brass;
        private readonly int _s;
        private float _t;

        public PxCandle(uint[] palette = null, uint[] root = null, uint[] wax = null, uint[] brass = null, int seed = 2)
        {
            _hot = PxFireLib.HotFirst(PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"),
                PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            }, 9));
            _root = PxColor.Fit(root ?? new[]
            {
                PxColor.Hex("#1b2a8a"), PxColor.Hex("#3a62e0"), PxColor.Hex("#7fb4ff")
            }, 3);
            _wax = PxColor.Fit(wax ?? new[]
            {
                PxColor.Hex("#2e201e"), PxColor.Hex("#5e4436"), PxColor.Hex("#8e6e58"),
                PxColor.Hex("#b8957a"), PxColor.Hex("#d8b896"), PxColor.Hex("#f0dcc0")
            }, 6);
            _brass = PxColor.Fit(brass ?? new[]
            {
                PxColor.Hex("#2a1a10"), PxColor.Hex("#6a4a1e"), PxColor.Hex("#b4862e"),
                PxColor.Hex("#e8c060"), PxColor.Hex("#fff0b0")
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

        /// <summary>黄铜小碟：近半盘受火光照亮，远半盘暗。</summary>
        private void Dish(PxPainter p, float fl)
        {
            uint[] B = _brass, H = _hot;
            p.Ellipse(0f, 1f, 10f, 2.6f, (d, a) =>
                d > 0.82f ? B[0]
                : (float)Math.Sin(a) < -0.2f ? (d > 0.6f ? PxColor.Mix(B[3], H[3], 0.3f * fl) : B[2])
                : d > 0.55f ? B[1] : B[2]);
            p.Rect(-8f, 2f, 17f, 1f, B[1]);
            p.Rect(-7f, 3f, 15f, 1f, B[0]);
        }

        /// <summary>烛身：九条竖带做体块，受光侧高光、背光侧阴影，顶部融蜡池，右侧一道长蜡流和左侧一道短的。</summary>
        private void Body(PxPainter p, float fl)
        {
            uint[] X = _wax, H = _hot;
            uint[] cols = { X[1], X[4], X[5], X[4], X[4], X[3], X[3], X[2], X[0] };
            for (int i = 0; i < 9; i++)
            {
                float x = i - 4;
                p.Rect(x, Top + 1f, 1f, -Top - 2f, cols[i]);
                if (i == 2) p.Rect(x, -8f, 1f, 7f, X[4]);
            }
            p.Rect(-3f, -1f, 7f, 1f, X[2]);
            p.Px(-4f, -1f, X[0]);
            p.Px(4f, -1f, X[0]);
            // 烛口与烛芯周围的融蜡池，被火照亮
            p.Rect(-3f, Top, 7f, 1f, PxColor.Mix(X[5], H[2], 0.25f * fl));
            p.Px(-4f, Top, X[1]);
            p.Px(4f, Top, X[1]);
            p.Rect(-2f, Top + 1f, 5f, 1f, PxColor.Mix(X[5], H[1], 0.5f * fl));
            p.Rect(-1f, Top + 1f, 3f, 1f, PxColor.Mix(X[4], H[2], 0.45f * fl));
            // 长蜡流：右侧一道更亮、带釉光的流，中段鼓出烛身收成一颗蜡珠
            p.Rect(3f, Top + 1f, 1f, DripY1 - Top - 1f, X[4]);
            p.Rect(4f, Top + 2f, 1f, DripY1 - Top - 2f, X[3]);
            p.Px(5f, Top + 3f, X[0]);
            p.Rect(5f, Top + 4f, 1f, DripY1 - Top - 4f, X[0]);
            p.Rect(3f, DripY1, 2f, 2f, X[4]);
            p.Px(5f, DripY1, X[3]);
            p.Px(5f, DripY1 + 1f, X[2]);
            p.Px(6f, DripY1, X[0]);
            p.Px(6f, DripY1 + 1f, X[0]);
            p.Rect(3f, DripY1 + 2f, 3f, 1f, X[0]);
            p.Px(3f, Top + 2f, X[5]);
            // 左侧短蜡流
            p.Rect(-4f, Top + 1f, 1f, 4f, X[4]);
            p.Px(-5f, Top + 3f, X[1]);
            p.Px(-5f, Top + 4f, X[1]);
            p.Px(-4f, Top + 5f, X[3]);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int S = _s;
            uint[] H = _hot;
            PxFireLib.NoiseFn slow = PxFireLib.LoopNoiseAt(t, D);
            float fl = 0.86f + 0.08f * slow(2f, S + 1, 0f) + 0.06f * slow(7f, S + 2, 0f);
            float stretch = Math.Max(0f, slow(0.75f, S + 3, 0f) - 0.3f) * 0.6f;
            float h = 12f * (1f + stretch) * (0.94f + 0.06f * fl);
            float sway = slow(0.5f, S + 4, 0f) * 1.6f + slow(1.5f, S + 5, 0f) * 0.5f;
            uint glow = PxColor.Mix(PxColor.Mix(H[3], H[4], 0.5f), PxColor.White, 0.3f);
            float cy = Wick - h * 0.4f;

            // 地上一摊暖光 + 火焰背后的光晕与一圈光环
            PxFireLib.FloorLight(p, 0f, 1f, 26f, 5f, glow, 0.3f * fl);
            p.Glow(sway * 0.3f, cy, 38f * fl, glow, 0.42f * fl);
            p.GlowRing(sway * 0.3f, cy, 10f, 4f, H[2], 0.12f * fl);
            Dish(p, fl);
            Body(p, fl);

            // 蜡珠：先在烛口鼓起来，再沿蜡流滑下，最后在蜡珠处定住
            float run = PxMath.Wrap(t, D) / D;
            float swell = PxMath.Smooth(0f, 0.3f, run), slide = PxMath.Smooth(0.3f, 0.85f, run), set = PxMath.Smooth(0.85f, 1f, run);
            if (set < 1f && swell > 0.15f)
            {
                float by = (float)Math.Round(DripY0 + (DripY1 - DripY0) * slide);
                p.Px(DripX, by, PxColor.Mix(_wax[5], H[1], 0.4f * fl));
                if (swell > 0.6f && set < 0.5f)
                {
                    p.Px(DripX + 1f, by, _wax[4]);
                    p.Px(DripX + 1f, by + 1f, _wax[2]);
                }
            }

            // 烛芯，尖端发亮
            p.Line(0f, Top, 0f, Wick + 1f, u => _wax[0]);
            p.Px(0f, Wick + 1f, H[4]);

            // 火焰本体与蓝色焰根
            PxFireLib.FlameTongue(p, 0f, Wick + 1f, h, 2.6f, sway, slow, S * 31, H, Calm, 0.25f, 0.6f);
            for (int dx = -2; dx <= 2; dx++)
            {
                float a = 1f - Math.Abs(dx) * 0.2f;
                p.Dot(dx, Wick + 1f, Math.Abs(dx) == 2 ? _root[0] : _root[1], a);
                if (Math.Abs(dx) <= 1) p.Dot(dx, Wick + 2f, _root[0], 0.7f);
            }
            p.Px(0f, Wick, _root[2]);

            // 偶尔从尖端抽出一缕细烟
            var rnd = new PxMath.Rng(unchecked((int)PxMath.Hash(S + 300, 6)));
            int smokeN = (int)Math.Round(6f * D);
            for (int i = 0; i < smokeN; i++)
            {
                float qvx = rnd.Range(-1.5f, 1.5f), qvy = -rnd.Range(8f, 12f);
                float life = rnd.Range(1.4f, 2.2f), size = rnd.Range(0.8f, 1.2f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float x, y, vx, vy;
                    PxFireLib.Drift(sway, Wick - h, qvx, qvy, age, 1f, -6f, 1f, 0.8f, out x, out y, out vx, out vy);
                    PxFireLib.SmokePuff(p, x + PxFireLib.LoopNoiseAt(t - age, D)(0.6f, S + 60, 0f) * (1f + age * 2f), y,
                        1f - age / life, size, 0u, false, 0.6f);
                }
            }

            // 光里飘的尘埃：靠近烛光才亮起来
            int moteN = (int)Math.Round(10f * D);
            for (int i = 0; i < moteN; i++)
            {
                float qx = rnd.Range(-20f, 20f), qy = rnd.Range(-44f, -8f);
                float qvx = rnd.Range(-3f, 3f), qvy = rnd.Range(-4f, 2f);
                float life = rnd.Range(2.5f, 4f), ph = rnd.Range(0f, 6.3f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float x = qx + qvx * age + (float)Math.Sin(age * 1.3f + ph) * 2f, y = qy + qvy * age;
                    float d = (float)Math.Sqrt(x * x + (y - cy) * (y - cy));
                    float k = Math.Min(1f, Math.Min(age * 2f, (life - age) * 2f)) * PxMath.Clamp(1.2f - d / 26f);
                    if (k > 0.15f)
                    {
                        p.Dot(x, y, k > 0.6f ? H[1] : H[3], k);
                        p.Glow(x, y, 3f, H[2], 0.2f * k);
                    }
                }
            }

            // 光的热核
            p.Glow(sway * 0.5f, Wick - h * 0.3f, 10f, H[1], 0.35f * fl);
        }
    }
}
