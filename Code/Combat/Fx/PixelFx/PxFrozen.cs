using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 冰冻（上游 status/frozen）：寒霜蕨自轮廓爬开，下巴与手边垂挂冰凌并滴水，呼吸冒白汽，
    /// 落雪积上肩头，每秒一颤把霜雪抖落，脚下霜面缓缓铺开又收回。72×64、原点 (36,54)、时长 2s 循环、地面背景。
    /// 注：上游 actor=2，霜蕨贴身体轮廓生长、雪落在头顶肩头、冰凌挂在颌与手边，都按 actor.mask 定位；
    /// 本工程无 actor 剪影，本移植仅画特效层——霜蕨/雪层省略，冰凌改为固定垂挂锚点，身体冰染层省略，
    /// 此为已知差异。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFrozen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("frozen", "冰冻", 72, 64, 36, 54, 2f, 30, "ground");

        private const float D = 2f;
        private const float SHIVER = 1f;
        private const float BODY_H = 40f;

        private sealed class Icicle
        {
            public float X, Y, Len, Phase;
            public int Period;
        }

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly Icicle[] _icicles;

        private float _t;

        public PxFrozen(uint[] palette = null, int seed = 4)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.Hex("#ffffff")
            }, 8);
            _seed = seed;
            // 无 actor 固定锚点：发梢两侧、颌下、手边（对应上游六处冰凌的大致位置）
            _icicles = new[]
            {
                new Icicle { X = -6f, Y = -30f, Len = 4.5f, Phase = 0.1f, Period = 2 },
                new Icicle { X = 6f, Y = -30f, Len = 4.5f, Phase = 0.5f, Period = 1 },
                new Icicle { X = -4f, Y = -18f, Len = 4f, Phase = 0.2f, Period = 2 },
                new Icicle { X = 4f, Y = -18f, Len = 4f, Phase = 0.6f, Period = 1 },
                new Icicle { X = -3f, Y = -8f, Len = 3.5f, Phase = 0.3f, Period = 2 },
                new Icicle { X = 3f, Y = -8f, Len = 3.5f, Phase = 0.7f, Period = 1 }
            };
        }

        public void Update(float dt) { _t += dt; }

        private static float Since(float t) { return PxMath.Wrap(t, SHIVER); }

        // 脚下霜面：白壳压着一层淡霜，边缘爬出又缩回
        private void Frost(PxPainter p, float t, float reach)
        {
            var C = _c;
            for (int x = -(int)Math.Ceiling(reach) - 1; x <= reach + 1; x++)
            {
                float q = Math.Abs(x + 0.5f) / reach;
                float h = PxMath.Rand(x, 17);
                float k = 1f - q * q;
                if (q > 1f + h * 0.15f) continue;
                bool tw = (float)Math.Sin((t / D) * PxMath.TAU * 2f + PxMath.Rand(x, 3) * PxMath.TAU) > 0.94f;
                p.Px(x, 0f, tw || h < 0.3f ? C[7] : q > 0.85f ? C[5] : C[6]);
                if (h < 0.3f * k) p.Px(x, -1f, C[6]);
                for (int j = 1; j <= 1 + (int)Math.Round(2f * k); j++)
                    p.Dot(x, j, j == 1 ? C[5] : C[4], (1.05f - j / 4f) * 0.85f);
            }
        }

        public void DrawBack(PxPainter p)
        {
            var C = _c;
            float t = _t % D;
            float reach = 13f + 3.5f * (float)Math.Sin((t / D) * PxMath.TAU);

            p.Shade(-28f, -3f, 28f, 6f, (x, y, o) =>
            {
                float d = (float)Math.Sqrt((x / 24f) * (x / 24f) + ((y - 0.5f) / 4f) * ((y - 0.5f) / 4f));
                if (d < 1f) { o.L = C[4]; o.K = 0.24f * (1f - d) * (1f - d); }
            });
            Frost(p, t, reach);
        }

        public void Draw(PxPainter p)
        {
            var C = _c;
            float t = _t % D;
            float ph = Since(t);

            // 冰凌：长出、珠垂脱落、缩回
            foreach (var ic in _icicles)
            {
                float u = PxMath.Wrap(t / ic.Period + ic.Phase, 1f);
                float L = ic.Len * (0.55f + 0.45f * PxMath.Smooth(0f, 0.7f, u));
                for (int j = 0; j < L; j++)
                {
                    float v = j / L;
                    p.Px(ic.X, ic.Y + j, v > 0.75f ? PxColor.White : v < 0.3f ? C[7] : C[6]);
                    if (v < 0.5f) p.Px(ic.X + 1f, ic.Y + j, C[4]);
                }
                // 滴水：尖端聚珠，脱落后坠向地面
                if (u > 0.7f && u < 0.86f) p.Px(ic.X, ic.Y + L, C[6]);
                else if (u >= 0.86f)
                {
                    float f = (u - 0.86f) * ic.Period;
                    float y = ic.Y + L + 0.5f * 760f * f * f;
                    if (y < -1f) { p.Px(ic.X, y, C[6]); p.Px(ic.X, y - 1f, C[5]); }
                }
                p.Glow(ic.X, ic.Y + L * 0.6f, 4f, C[5], 0.18f);
            }

            // 呼吸在两次寒颤之间冒白汽
            const float mx0 = 0f, my0 = -14f;
            for (int i = 0; i < 4; i++)
            {
                float age = ph - 0.35f - i * 0.05f;
                if (age < 0f || age > 0.65f) continue;
                float u = age / 0.65f;
                float x = mx0 + 1f + PxStatusLib.Travel(16f, 0f, 2.2f, age) + i;
                float y = my0 - PxStatusLib.Travel(6f, 3f, 1f, age) - i * 0.5f;
                float rad = 0.8f + 2.4f * (float)Math.Sqrt(u);
                p.Disc(x, y, rad, C[7], 0.5f * (1f - u) * Math.Min(1f, u * 8f));
                p.Disc(x - rad * 0.2f, y - rad * 0.3f, rad * 0.5f, PxColor.White, 0.4f * (1f - u));
            }

            // 落雪积落；寒颤把霜雪抖飞
            PxStatusLib.Cycle(t, D, 9, _seed + 2, 1.2f, 1.8f, (age, life, r, i) =>
            {
                float x = r.Range(-14f, 14f) + (float)Math.Sin(age * 3f + r.Next() * PxMath.TAU) * 1.5f;
                float y = -16f + age * 14f;
                if (y > 2f) return;
                p.Dot(x, y, r.Next() < 0.5f ? PxColor.White : C[6], Math.Min(1f, age * 4f));
            });
            if (ph < 0.5f)
                for (int i = 0; i < 8; i++)
                {
                    float side = i % 2 != 0 ? 1f : -1f;
                    float vx = side * (20f + 30f * PxMath.Rand(i, 4));
                    float vy = -(20f + 30f * PxMath.Rand(i, 5));
                    float x = side * (6f + 6f * PxMath.Rand(i, 6)) + vx * ph;
                    float y = 3f * PxMath.Rand(i, 7) + vy * ph + 0.5f * 300f * ph * ph;
                    p.Dot(x, y, i % 3 != 0 ? C[6] : PxColor.White, 1.2f - ph * 2f);
                }
            if (ph < 0.25f) PxSim.Sparkle(p, -4f, 4f, (float)Math.Round(3f * (1f - ph / 0.25f)), C[6], C[5], 0.4f);

            // 冷光离体，随每次寒颤提起
            p.Glow(0f, BODY_H * 0.45f, 30f, C[4], 0.2f + 0.12f * (float)Math.Exp(-ph / 0.2f));
            p.Glow(0f, 2f, 16f, C[5], 0.1f);
        }
    }
}
