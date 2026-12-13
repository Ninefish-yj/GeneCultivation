using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 经验法球（上游 pickups/xp-orb）：一颗小法球沿八字形疾行，身后沿路径拖出渐细彗星尾，
    /// 尾上剥落的碎光眨灭，光随它在地面滑过。72×56、原点 (36,48)、时长 1.8s 循环、地面背景。
    /// 法球明暗与辉光改编自 Sprite Fusion 的开源拾取物法球
    /// （https://www.spritefusion.com/pixel-art-vfx/pickup），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxXpOrb : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("xp-orb", "经验法球", 72, 56, 36, 48, 1.8f, 30, "ground");

        private readonly uint[] _c;
        private readonly int _seed;

        private const float A = 16f, B = 9f, HOVER = 20f, TAIL = 0.48f;
        private static readonly uint Ink = PxColor.Hex("#0a1406");

        private float _t;

        public PxXpOrb(uint[] palette = null, int seed = 2)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0c1806"), PxColor.Hex("#1e3a0a"), PxColor.Hex("#36620e"), PxColor.Hex("#5c9614"),
                PxColor.Hex("#8cd024"), PxColor.Hex("#c4f060"), PxColor.Hex("#effcc0"), PxColor.White
            }, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        // 八字形：时间的函数（一圈一个循环），带一点起落
        private (float x, float y) At(float t)
        {
            float a = (t / Meta.Duration) * PxMath.TAU;
            return (A * (float)Math.Sin(a),
                -HOVER + B * (float)Math.Sin(a) * (float)Math.Cos(a) - 1.2f * (float)Math.Cos(2f * a));
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t % Meta.Duration;
            var (x, y) = At(t);
            // 影子与光在脚下地面随它滑动
            PxPickupLib.BlobShadow(p, x, 3.5f, 0.55f);
            PxPickupLib.Pool(p, x, 0.5f, 14f, 3f, _c[5], 0.3f);
            // 尾上剥落的碎光飘下、眨灭
            PxPickupLib.Cycle(t, Meta.Duration, 16, _seed, g => g.Range(0.35f, 0.7f), (age, life, r, i) =>
            {
                var (fx, fy) = At(t - age);
                float k = 1f - age / life;
                float tw = (float)Math.Sin(age * r.Range(20f, 30f) + r.Range(0f, PxMath.TAU));
                float x2 = fx + r.Range(-2f, 2f) + age * r.Range(-6f, 6f);
                float y2 = fy + r.Range(-2f, 2f) + age * r.Range(4f, 10f);
                if (tw * k > -0.2f)
                    p.Px(x2, y2, tw > 0.6f && k > 0.5f ? PxColor.White : k > 0.5f ? _c[6] : _c[5]);
                p.Glow(x2 + 0.5f, y2 + 0.5f, 3f, _c[5], 0.3f * k);
            });
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            var (x, y) = At(t);
            float beat = 0.5f + 0.5f * (float)Math.Sin((t / Meta.Duration) * PxMath.TAU * 3f);

            // 彗尾：法球自己刚走过的路径，渐细、沿色阶退冷
            int n = 60;
            for (int i = n; i >= 1; i--)
            {
                float u = i / (float)n;
                var (tx, ty) = At(t - u * TAIL);
                float r = 3.1f * (float)Math.Pow(1f - u, 1.1f);
                uint c = u < 0.25f ? _c[5] : u < 0.55f ? _c[4] : _c[3];
                if (r > 0.6f) p.Circle(tx, ty, r, c, u < 0.7f ? 1f : (1f - u) * 3.3f);
                else p.Dot(tx, ty, c, (1f - u) * 3f);
                if (i % 6 == 0) p.Glow(tx, ty, 7f * (1f - u) + 2f, _c[5], 0.24f * (1f - u));
            }
            // 中间一道亮芯线
            for (int i = (int)Math.Floor(n * 0.6f); i >= 1; i--)
            {
                float u = i / (float)n;
                var (tx, ty) = At(t - u * TAIL);
                p.Dot(tx, ty, u < 0.2f ? PxColor.White : _c[6], (0.6f - u) * 4f);
            }

            // 法球：暗边、亮体、白心与高光，随光脉动
            float X = (float)Math.Round(x), Y = (float)Math.Round(y);
            p.Circle(X, Y, 4.4f, Ink);
            float rBody = 3.6f;
            p.Shade(X - rBody, Y - rBody, X + rBody, Y + rBody, (px, py, o) =>
            {
                float dx = px - X, dy = py - Y, d2 = dx * dx + dy * dy;
                if (d2 > rBody * rBody) return;
                float d = (float)Math.Sqrt(d2) / rBody;
                float ang = (float)Math.Atan2(dy, dx);
                o.C = d > 0.72f ? ((float)Math.Cos(ang + 2.4f) > 0.3f ? _c[5] : _c[3])
                    : d > 0.4f ? ((float)Math.Cos(ang + 2.4f) > -0.2f ? _c[6] : _c[5]) : PxColor.White;
                o.A = 1f;
            });
            p.Px(X - 2, Y - 2, PxColor.White);
            p.Px(X - 1, Y - 2, _c[7]);
            p.Glow(x, y, 16f + 3f * beat, _c[5], 0.36f + 0.14f * beat);

            // 时不时一道高光
            float g = ((t / Meta.Duration) * 3f) % 1f;
            if (g < 0.12f)
                PxPickupLib.Glint(p, X - 2, Y - 2, 2.4f * (float)Math.Sin((g / 0.12f) * Math.PI), PxColor.White, 0.4f);
        }
    }
}
