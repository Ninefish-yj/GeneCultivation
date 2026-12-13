using System;

namespace Code.Combat.Fx.PixelFx
{
    // 分层球、渐细尾迹与落地电击改编自 Sprite Fusion 开源能量球与闪电
    // (https://www.spritefusion.com/pixel-art-vfx/energy)，MIT License, Copyright (c) 2026 Hugo Duprez。

    /// <summary>
    /// 球状闪电（上游 lightning/ball-lightning）：一团噼啪的等离子球沿游走环线漂移，表皮吐出电弧、
    /// 身后留下渐冷的尾迹微粒，贴低时劈一道落地闪电并溅起火花。4s 循环，136×104，原点 (68,92)。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBallLightning : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "ball-lightning", "球状闪电", 136, 104, 68, 92, 4f, 30, "ground");

        private const int FPS = 30;
        private const int N = 120;
        private const float P = 4f;
        private const int ZAP = 62;

        private readonly uint[] _c;
        private readonly uint[] _s;
        private readonly int _seed;
        private float _t;

        public PxBallLightning(uint[] palette = null, uint[] sparks = null, int seed = 9)
        {
            _c = PxColor.Fit(palette ?? PxLightningLib.Volt, 8);
            _s = sparks ?? PxLightningLib.Plasma;
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>球心轨迹：一条周期闭环，每圈贴地一次。</summary>
        private float[] At(float t)
        {
            float a = (t / P) * PxMath.TAU;
            float x = 38f * (float)Math.Sin(a) + 9f * (float)Math.Sin(2 * a + 1);
            float y = -42f + 13f * (float)Math.Sin(2 * a + 0.4f) + 6f * (float)Math.Sin(3 * a + 0.5f);
            return new[] { x, y };
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int f = (int)Math.Floor(t * FPS + 1e-6f) % N;
            var r = PxLightningLib.RngOf(_seed, 1, f);
            var pos = At(t);
            float x = pos[0], y = pos[1];

            // 球下地面的光，越低越亮
            p.Glow(x, -2f, 30f, _c[3], 0.12f + 0.3f * PxMath.Clamp((y + 60f) / 40f));

            // 尾迹：走过的地方渐小渐冷，沿途脱落的微粒漂移熄灭
            for (int i = 14; i >= 1; i--)
            {
                var w = At(t - i * 0.034f);
                float u = i / 14f;
                float rr = 3f * (1f - u) + 0.3f;
                if (u > 0.6f && (i + f) % 2 != 0) continue;
                p.Circle(w[0], w[1], rr + 0.8f, u < 0.35f ? _c[3] : _c[2]);
                p.Circle(w[0], w[1], rr, u < 0.35f ? _c[6] : u < 0.7f ? _c[5] : _c[4]);
                p.Glow(w[0], w[1], 7f * (1f - u) + 3f, _c[4], 0.25f * (1f - u));
            }

            PxLightningLib.Cycle(t, P, 40, _seed + 5, g => g.Range(0.5f, 1f), (age, life, q, i) =>
            {
                var born = At(t - age);
                float bx = born[0], by = born[1];
                float k = 1f - age / life;
                float a = q.Range(0f, PxMath.TAU);
                float sp = q.Range(4f, 14f);
                float mx = bx + (float)Math.Cos(a) * sp * age + q.Range(-3f, 3f);
                float my = by + (float)Math.Sin(a) * sp * age + 6f * age + q.Range(-3f, 3f);
                if (k > 0.25f || f % 2 == 0)
                    p.Px(mx, my, k > 0.6f ? _c[6] : k > 0.3f ? _c[4] : _c[3]);
                p.Glow(mx, my, 3f, _c[4], 0.3f * k);
            });

            // 球：翻滚的表皮与滚动热点、白心、竖起的电芒
            float r0 = 5.2f + 0.6f * (float)Math.Sin(t * 9f) + 0.4f * r.Range(-1f, 1f);
            p.Circle(x, y, r0 + 1.3f, _c[2]);
            p.Circle(x, y, r0, _c[4]);
            p.Circle(x - 0.4f, y - 0.4f, r0 * 0.72f, _c[5]);
            for (int i = 0; i < 3; i++)
            {
                float a = t * (5f + i * 2.3f) + i * 2.1f;
                float d = r0 * 0.6f;
                p.Circle(x + (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d * 0.8f, 1.2f,
                    i > 0 ? _c[6] : PxColor.White);
            }
            p.Circle(x - 0.6f, y - 0.6f, r0 * 0.32f, PxColor.White);
            for (int i = 0; i < 8; i++)
            {
                if (r.Next() < 0.35f) continue;
                float a = (i / 8f) * PxMath.TAU + t * 2f + r.Range(-0.2f, 0.2f);
                float l = r.Range(1.5f, 4f);
                p.Line(x + (float)Math.Cos(a) * (r0 + 1), y + (float)Math.Sin(a) * (r0 + 1),
                    x + (float)Math.Cos(a) * (r0 + 1 + l), y + (float)Math.Sin(a) * (r0 + 1 + l),
                    i % 2 != 0 ? _c[5] : _c[4]);
            }
            p.Glow(x, y, 30f, _c[4], 0.3f);
            p.Glow(x, y, 9f, _c[6], 0.1f);

            // 表皮吐出的电弧，每帧重打
            int arcs = 2 + (r.Next() < 0.4f ? 1 : 0);
            for (int i = 0; i < arcs; i++)
            {
                float a = r.Range(0f, PxMath.TAU);
                float l = r.Range(5f, 11f);
                float x0 = x + (float)Math.Cos(a) * (r0 + 1);
                float y0 = y + (float)Math.Sin(a) * (r0 + 1);
                float b = a + r.Range(-0.7f, 0.7f);
                var bolt = PxLightningLib.Zigzag(r, x0, y0,
                    x0 + (float)Math.Cos(b) * l, y0 + (float)Math.Sin(b) * l, 0.4f, 0.3f);
                PxLightningLib.Crackle(p, bolt, r.Range(0.4f, 0.7f), _c, 0.25f);
            }

            // 每圈一次贴地电击：一道闪电、地面照亮、溅起火花
            int za = f - ZAP;
            var zpos = At(ZAP / (float)FPS);
            var rg = PxLightningLib.RngOf(_seed, 3);
            float gx = zpos[0] + rg.Range(-10f, 10f);
            if (za >= 0 && za < 4)
            {
                float k = new[] { 1f, 0.6f, 0.9f, 0.4f }[za];
                var bolt = PxLightningLib.Zigzag(PxLightningLib.RngOf(_seed, 4, f),
                    x, y + r0, gx, 0f, 0.28f, 0.4f);
                PxLightningLib.Stroke(p, bolt, k, _c, 0.7f, new PxStrokeOpts { Hero = za == 0 });
                p.Circle(gx, -1f, 2.5f * k + 1f, _c[5]);
                p.Px(gx, -1f, PxColor.White);
                p.Glow(gx, -4f, 34f, _c[4], 0.6f * k);
            }

            float sa = ((t - ZAP / (float)FPS) % P + P) % P;
            for (int j = 0; j < 14; j++)
            {
                var q = PxLightningLib.RngOf(_seed, 7, j);
                float life = q.Range(0.25f, 0.55f);
                if (sa >= life) continue;
                float a = -(float)Math.PI / 2f + q.Range(-1.3f, 1.3f);
                float sp = q.Range(50f, 170f);
                var fl = PxLightningLib.Flight(gx, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    sa, floor: 0f);
                PxLightningLib.Spark(p, fl[0], fl[1], fl[2], fl[3], 1f - sa / life, _s);
            }
        }
    }
}
