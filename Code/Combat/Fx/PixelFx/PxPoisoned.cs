using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 中毒（上游 status/poisoned）：毒波自下而上卷过身体，暗脉自伤口爬出，毒汗聚成珠、滑落落地嘶嘶作响；
    /// 每 0.8s 一颤，水泡鼓起爆开，一圈毒环自脚下脉冲扩散。72×64、原点 (36,54)、时长 1.6s 循环、地面背景。
    /// 注：上游 actor=2，身体染绿、皮肤暗脉、毒汗位置都按角色 actor.mask 轮廓与肤色推算；本工程无 actor 剪影，
    /// 本移植仅画特效层——身体染色与体表脉络省略，伤口/水泡/汗滴锚点改为固定位置，此为已知差异。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxPoisoned : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("poisoned", "中毒", 72, 64, 36, 54, 1.6f, 30, "ground");

        private const float D = 1.6f;
        private const float TICK = 0.8f;
        private const float G = 760f;

        private readonly uint[] _p;
        private readonly int _seed;
        private float _t;

        // 无 actor 固定锚点：伤口在前臂，两簇水泡分处身侧，汗滴自头侧与手边垂落
        private static readonly (float X, float Y) Wound = (8f, -12f);
        private static readonly (float X, float Y, float R)[][] Blisters =
        {
            new[] { (-6f, -16f, 1.4f), (0f, -12f, 1.6f), (6f, -16f, 1.3f) },
            new[] { (-4f, -10f, 1.5f), (4f, -10f, 1.5f), (0f, -18f, 1.4f) }
        };
        private static readonly (float X, float Y)[] Sweat =
        {
            (-6f, -24f), (6f, -24f), (-10f, -12f), (10f, -12f), (0f, -16f)
        };

        public PxPoisoned(uint[] palette = null, string veins = "#2c1a3a", int seed = 5)
        {
            _p = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0e1d14"), PxColor.Hex("#173320"), PxColor.Hex("#23552e"), PxColor.Hex("#318232"),
                PxColor.Hex("#55b92f"), PxColor.Hex("#8eea3f"), PxColor.Hex("#cfff63"), PxColor.Hex("#f6ffc2")
            }, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        private static float Since(float t) => PxMath.Wrap(t, TICK);

        public void DrawBack(PxPainter p)
        {
            var P = _p;
            float ph = Since(_t);
            // 脚下毒环远半圈，随一颤脉冲铺开
            float k = ph / 0.55f;
            if (k < 1f)
                PxSim.Band(p, 0f, 0f, 5f + 22f * (float)Math.Sqrt(k), 0.18f, Math.Max(1f, 2.5f * (1f - k)),
                    1f - k, new[] { P[3], P[4], P[5], P[6] }, g => (float)Math.Sin(g) < 0f);
            // 地面泛着病态绿光，随一颤涌起
            p.Shade(-28f, -3f, 28f, 6f, (x, y, o) =>
            {
                float d = (float)Math.Sqrt((x / 24f) * (x / 24f) + ((y - 0.5f) / 4f) * ((y - 0.5f) / 4f));
                if (d < 1f) { o.L = P[4]; o.K = (0.14f + 0.2f * (float)Math.Exp(-ph / 0.2f)) * (1f - d) * (1f - d); }
            });
        }

        public void Draw(PxPainter p)
        {
            var P = _p;
            float ph = Since(_t);
            int tick = (int)Math.Floor(_t / TICK) % 2;

            // 近半圈毒环
            float kRing = ph / 0.55f;
            if (kRing < 1f)
                PxSim.Band(p, 0f, 0f, 5f + 22f * (float)Math.Sqrt(kRing), 0.18f, Math.Max(1f, 2.5f * (1f - kRing)),
                    1f - kRing, new[] { P[3], P[4], P[5], P[6] }, g => (float)Math.Sin(g) >= 0f);

            // 伤口：亮芯压暗边，一团毒光
            p.Px(Wound.X, Wound.Y, P[6]);
            p.Px(Wound.X - 1f, Wound.Y, P[3]);
            p.Glow(Wound.X, Wound.Y, 6f, P[5], 0.3f);

            // 水泡：随一颤鼓起、发亮、爆开
            foreach (var bl in Blisters[tick])
            {
                float x = bl.X, y = bl.Y;
                float grow = PxMath.Clamp(ph / 0.16f);
                bool pop = ph > 0.38f;
                if (!pop)
                {
                    float r = bl.R * grow;
                    p.Circle(x, y, r + 0.6f, P[3]);
                    p.Circle(x - 0.2f, y - 0.2f, r, P[5]);
                    if (r > 0.8f) p.Px(x - 0.5f, y - 0.8f, PxColor.White);
                    p.Glow(x, y, 4f, P[5], 0.3f * grow);
                }
                else if (ph < 0.56f)
                {
                    float k = (ph - 0.38f) / 0.18f;
                    for (int j = 0; j < 6; j++)
                    {
                        float an = (j / 6f) * PxMath.TAU + bl.X;
                        float d = bl.R + 0.5f + k * 3.5f;
                        p.Dot(x + (float)Math.Cos(an) * d, y + (float)Math.Sin(an) * d - k * 2f,
                            j % 2 != 0 ? P[6] : P[5], 1.2f - k);
                    }
                    p.Glow(x, y, 6f, P[6], 0.4f * (1f - k));
                }
            }

            // 毒汗：聚珠、滑落、落地嘶嘶（绿渍摊开、一缕毒烟、碎星）
            for (int i = 0; i < Sweat.Length; i++)
            {
                var s = Sweat[i];
                float per = D / 2f;
                float age = PxMath.Wrap(_t - i * 0.37f, per);
                const float gather = 0.35f;
                float x = s.X + 0.5f, y0 = s.Y;
                if (age < gather)
                {
                    float k = age / gather;
                    int run = (int)Math.Round(k * 2f);
                    p.Px(x, y0 + run, k > 0.5f ? P[6] : P[5]);
                    if (k > 0.5f) p.Px(x, y0 + run - 1f, P[4]);
                    continue;
                }
                float f = age - gather;
                float fallH = -1f - (y0 + 2f);
                float tf = (float)Math.Sqrt(2f * Math.Max(1f, fallH) / G);
                if (f < tf)
                {
                    float y = y0 + 2f + 0.5f * G * f * f;
                    p.Line(x, y - Math.Min(3f, G * f * 0.012f), x, y, P[4]);
                    p.Px(x, y, P[6]);
                    continue;
                }
                float h = f - tf;
                if (h > 0.4f) continue;
                float hk = h / 0.4f;
                p.Line(x - 1f - hk * 2f, -1f, x + 1f + hk * 2f, -1f, P[hk < 0.4f ? 6 : 4], 1.2f - hk);
                for (int j = 0; j < 3; j++)
                    p.Dot(x + (j - 1f) * (2f + 3f * hk), -2f - j % 2 - 5f * hk * (1f - hk), P[6], 1f - hk);
                p.Disc(x + (float)Math.Sin(hk * 6f) * 1.5f, -3f - hk * 6f, 1f + 1.5f * hk, P[5], 0.35f * (1f - hk));
                p.Glow(x, -1.5f, 5f, P[5], 0.35f * (1f - hk));
            }

            // 身体上一团随一颤涌起的毒光
            p.Glow(0f, -16f, 26f, P[4], 0.14f + 0.2f * (float)Math.Exp(-ph / 0.18f));
        }
    }
}
