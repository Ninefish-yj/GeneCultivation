using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    // 轮廓边缘间跃跳的电弧、落地导地与周期性电击抛洒火花改编自 Sprite Fusion 开源闪电 crackle
    // (https://www.spritefusion.com/pixel-art-vfx/lightning)，MIT License, Copyright (c) 2026 Hugo Duprez。
    // 差异：上游依赖 actor（读角色轮廓/像素，沿边缘爬弧并把身体闪成电色剪影），此为无 actor 版，
    // 不读取角色掩膜、不绘制角色本体；电弧端点与火花落点改用一组固定局部锚点近似，只保留特效本身。

    /// <summary>
    /// 触电（上游 electrified）：电弧在固定锚点间爬跃、间歇落地导地；每次电击核心一闪并抛洒火花。
    /// 2s 循环，108×92，原点 (54,76)。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxElectrified : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "electrified", "触电", 108, 92, 54, 76, 2f, 30, "ground");

        private const int FPS = 30;
        private const int N = 60;
        private const float P = 2f;
        private static readonly float[][] Jolts = { new[] { 3f, 1f }, new[] { 22f, 0.7f }, new[] { 41f, 0.9f } };

        // 无 actor 锚点：头/肩/手/腰/脚的局部坐标（脚在 y=0 附近），替代上游角色轮廓边缘点。
        private static readonly float[][] Anchors =
        {
            new[] { 0f, -34f }, new[] { -6f, -28f }, new[] { 6f, -28f },
            new[] { -10f, -20f }, new[] { 10f, -20f },
            new[] { -8f, -12f }, new[] { 8f, -12f },
            new[] { -4f, -4f }, new[] { 4f, -4f },
            new[] { -6f, -1f }, new[] { 6f, -1f }, new[] { 0f, -22f }
        };

        private readonly uint[] _c;
        private readonly uint[] _s;
        private readonly int _seed;
        private float _t;

        public PxElectrified(uint[] palette = null, uint[] sparks = null, int seed = 5)
        {
            _c = PxColor.Fit(palette ?? PxLightningLib.Volt, 8);
            _s = sparks ?? PxLightningLib.Plasma;
            _seed = seed;
        }

        private static float[] Jolt(int f)
        {
            foreach (var j in Jolts)
                if (f >= j[0] && f < j[0] + 3f) return new[] { f - j[0], j[1] };
            return null;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            int f = (int)Math.Floor(_t * FPS + 1e-6f) % N;
            var j = Jolt(f);
            var r = PxLightningLib.RngOf(_seed, 4, f);
            // 冷光环：脚下聚光（无 actor 版不描角色轮廓）
            p.Glow(0f, -18f, 30f, _c[3], j != null ? 0.55f * j[1] : 0.16f + 0.1f * r.Next());
            p.Glow(0f, -2f, 22f, _c[4], 0.18f);
        }

        public void Draw(PxPainter p)
        {
            int f = (int)Math.Floor(_t * FPS + 1e-6f) % N;
            var j = Jolt(f);

            // 电击：核心一闪（无 actor 版不把身体像素染成电色）
            if (j != null)
                p.Glow(0f, -19f, 26f, _c[5], 0.5f * j[1] * (1f - j[0] / 3f));

            // 电弧：每次重打，在锚点邻近处跃跳
            var r = PxLightningLib.RngOf(_seed, 7, f >> 1);
            int n = 2 + (j != null ? 2 : r.Int(0, 1));
            for (int i = 0; i < n; i++)
            {
                var a = Anchors[(int)(r.Next() * Anchors.Length)];
                float ang = r.Range(0f, PxMath.TAU), d = r.Range(6f, 14f);
                var b = new[] { a[0] + (float)Math.Cos(ang) * d, a[1] + (float)Math.Sin(ang) * d };
                for (int k = 0; k < 10; k++)
                {
                    var c = Anchors[(int)(r.Next() * Anchors.Length)];
                    if (Math.Sqrt((c[0] - b[0]) * (c[0] - b[0]) + (c[1] - b[1]) * (c[1] - b[1])) < 5f
                        && Math.Sqrt((c[0] - a[0]) * (c[0] - a[0]) + (c[1] - a[1]) * (c[1] - a[1])) > 4f)
                        b = c;
                }
                float kk = (f % 2 == 0 ? 0.75f : 0.95f) * r.Range(0.6f, 1f);
                var bolt = PxLightningLib.Zigzag(PxLightningLib.RngOf(_seed, 8, f, i),
                    a[0], a[1], b[0], b[1], 0.42f, 0.35f);
                PxLightningLib.Crackle(p, bolt, kk, _c, 0.4f);
                foreach (var e in Anchors)
                    if (Math.Sqrt((e[0] - a[0]) * (e[0] - a[0]) + (e[1] - a[1]) * (e[1] - a[1])) < 3.5f
                        || Math.Sqrt((e[0] - b[0]) * (e[0] - b[0]) + (e[1] - b[1]) * (e[1] - b[1])) < 3f)
                        p.Px(e[0] - 0.5f, e[1] - 0.5f, _c[5]);
            }

            // 双脚不时向地面导地
            if (r.Next() < (j != null ? 0.9f : 0.35f))
            {
                float s = r.Sign(), x0 = s * r.Range(3f, 8f);
                var bolt = PxLightningLib.Zigzag(PxLightningLib.RngOf(_seed, 9, f),
                    x0, -1.5f, x0 + s * r.Range(5f, 12f), -0.5f, 0.45f, 0.3f);
                PxLightningLib.Crackle(p, bolt, 0.7f, _c, 0.35f);
                p.Glow(x0, -1f, 10f, _c[5], 0.35f);
            }

            // 电击时从锚点喷洒火花，间歇再掉出几颗
            foreach (var jt in Jolts)
            {
                float f0 = jt[0], k = jt[1];
                float age = ((_t - f0 / FPS) % P + P) % P;
                for (int i = 0; i < 9; i++)
                {
                    var q = PxLightningLib.RngOf(_seed, 21, (int)f0, i);
                    float life = q.Range(0.18f, 0.4f);
                    if (age >= life) continue;
                    var e = Anchors[(int)(q.Next() * Anchors.Length)];
                    float ang = (float)Math.Atan2(e[1] + 19f, e[0]) + q.Range(-0.7f, 0.7f);
                    float sp = q.Range(60f, 150f) * k;
                    var fl = PxLightningLib.Flight(e[0], e[1], (float)Math.Cos(ang) * sp,
                        (float)Math.Sin(ang) * sp - 30f, age, floor: 0f);
                    PxLightningLib.Spark(p, fl[0], fl[1], fl[2], fl[3], 1f - age / life, _s);
                }
            }

            PxLightningLib.Cycle(_t, P, 8, _seed + 3, g => g.Range(0.15f, 0.3f), (age, life, q, i) =>
            {
                var e = Anchors[(int)(q.Next() * Anchors.Length)];
                float ang = (float)Math.Atan2(e[1] + 19f, e[0]) + q.Range(-0.6f, 0.6f);
                float sp = q.Range(50f, 110f);
                var fl = PxLightningLib.Flight(e[0], e[1], (float)Math.Cos(ang) * sp,
                    (float)Math.Sin(ang) * sp - 20f, age, floor: 0f);
                PxLightningLib.Spark(p, fl[0], fl[1], fl[2], fl[3], 1f - age / life, _s);
            });
        }
    }
}
