using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 光环（上游 holy/halo）：一圈金环浮在头顶，一道高光绕环跑动；细尘自环上筛落，头顶接住光。
    /// 56×80、原点 (28,70)、时长 2s 循环、地面背景。
    /// 上游此处含 actor 头部受光层；本移植仅画特效层（金环、高光、星芒、落尘），人物层未移植。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHalo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("halo", "光环", 56, 80, 28, 70, 2f, 30, "ground");

        private const float Hy = -46f;
        private const float Rx = 9.5f;
        private const float Ry = 2.6f;
        private const float T = 2f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxHalo(uint[] palette = null, int seed = 5)
        {
            _c = PxColor.Fit(palette ?? PxHolyLib.Gold, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        // 两个辐角的间隔（0..PI）
        private static float Apart(float a, float b)
        {
            float d = ((a - b + (float)Math.PI) % PxMath.TAU + PxMath.TAU) % PxMath.TAU - (float)Math.PI;
            return Math.Abs(d);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float ph = (t / T) * PxMath.TAU;
            float y0 = Hy + ((float)Math.Sin(ph) > 0.55f ? -1f : 0f);
            float gl = (float)Math.PI / 2f + ph;

            // 金环：近侧厚亮、远侧薄淡，一圈微光绕环跑动，外加一道高光
            for (int j = 0; j < 92; j++)
            {
                float g = (j / 92f) * PxMath.TAU;
                float x = (float)Math.Cos(g) * Rx;
                float y = y0 + (float)Math.Sin(g) * Ry;
                bool near = Math.Sin(g) >= 0f;
                bool shimmer = (float)Math.Sin(g * 3f - ph * 2f) > 0.7f;
                bool hot = Apart(g, gl) < 0.3f;
                if (near)
                {
                    p.Px(x, y, hot ? PxColor.White : shimmer ? PxColor.White : _c[6]);
                    p.Px(x, y + 1, hot ? _c[6] : _c[4]);
                }
                else p.Dot(x, y, hot ? PxColor.White : shimmer ? _c[6] : _c[5], 0.9f);
            }
            p.Glow(0f, y0, 20f, _c[4], 0.4f);
            p.Glow(0f, y0 + 1f, 9f, PxColor.White, 0.16f);

            float gx = (float)Math.Cos(gl) * Rx;
            float gy = y0 + (float)Math.Sin(gl) * Ry;
            if ((float)Math.Sin(gl) > -0.2f)
                PxSim.Sparkle(p, gx, gy + 0.5f, 1.5f + 2.5f * Math.Max(0f, (float)Math.Sin(gl)), PxColor.White, _c[6], 0.45f);
            else p.Glow(gx, gy, 5f, _c[6], 0.3f);

            // 光从环上落到头顶
            p.GlowLine(0f, y0 + 2f, 0f, y0 + 9f, 9f, _c[4], 0.16f);

            // 环周零星星芒明灭
            PxPickupLib.Cycle(t, T, 6, _seed + 3, g => g.Range(0.3f, 0.5f), (age, life, R, i) =>
            {
                float g = R.Range(0f, PxMath.TAU), d = R.Range(1.1f, 1.5f);
                float k = (float)Math.Sin((age / life) * (float)Math.PI);
                PxSim.Sparkle(p, (float)Math.Cos(g) * Rx * d, y0 + (float)Math.Sin(g) * Ry * d - R.Range(1f, 4f),
                    1f + 2f * k, PxColor.White, _c[6], 0.4f * k);
            });

            // 细尘自环筛落
            PxPickupLib.Cycle(t, T, 16, _seed, g => g.Range(0.8f, 1.5f), (age, life, R, i) =>
            {
                float g = R.Range(0f, PxMath.TAU), u = age / life;
                float x = (float)Math.Cos(g) * Rx * R.Range(0.8f, 1f) + (float)Math.Sin(u * 5f + g) * 1.2f;
                float y = y0 + (float)Math.Sin(g) * Ry + 1f + u * R.Range(7f, 14f);
                float tw = 0.6f + 0.4f * (float)Math.Sin(age * 18f + g * 7f);
                float k = (float)Math.Sin(u * (float)Math.PI) * tw;
                p.Dot(x, y, tw > 0.85f ? PxColor.White : _c[6], Math.Min(1f, k * 1.5f));
                p.Light(x, y, _c[5], 0.5f * k);
            });
        }
    }
}
