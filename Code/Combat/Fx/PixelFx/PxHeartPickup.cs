using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心形拾取（上游 pickups/heart-pickup）：一颗饱满光滑的心在阴影上方 lub-dub 跳动——
    /// 一次大的压扁拉伸、一记小回声，光与细环随心跳弹出，小爱心往上飘走。56×60、原点 (28,52)、
    /// 时长 1.2s 循环、地面背景。
    /// 悬浮、地面阴影与高光改编自 Sprite Fusion 的开源拾取物
    /// （https://www.spritefusion.com/pixel-art-vfx/pickup），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHeartPickup : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("heart-pickup", "心形拾取", 56, 60, 28, 52, 1.2f, 30, "ground");

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxPickupLib.PxPickupLayer _layer = new PxPickupLib.PxPickupLayer(40, 40);
        private const float HOVER = 18f, W = 7.2f;
        private static readonly uint Ink = PxColor.Hex("#12060c");

        private static readonly string[] Mini =
        {
            ".a.a.",
            "abbba",
            ".aba.",
            "..a.."
        };

        private const float Lub = 0.04f, Dub = 0.24f; // 两记心跳，按循环相位

        private float _t;

        public PxHeartPickup(uint[] palette = null, int seed = 4)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1a0408"), PxColor.Hex("#4a0a14"), PxColor.Hex("#8a1222"), PxColor.Hex("#d02436"),
                PxColor.Hex("#ff4a56"), PxColor.Hex("#ff8a8e"), PxColor.Hex("#ffd0cc"), PxColor.Hex("#ffffff")
            }, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        // 一记心跳：骤压后回弹，越过拉伸
        private static float Beat(float ph, float at, float s)
        {
            float u = ph - at;
            if (u < 0f || u > 0.3f) return 0f;
            return s * (float)Math.Exp(-u * 16f) * (float)Math.Cos(u * 34f);
        }

        private float Pulse(float ph)
        {
            return Beat(ph, Lub, 1f) + Beat(ph, Dub, 0.55f) + Beat(ph + 1f, Lub, 1f);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float ph = t / Meta.Duration;
            float y = -HOVER - 1.2f * (float)Math.Sin(ph * PxMath.TAU);
            PxPickupLib.BlobShadow(p, 0f, 8f + 1.5f * Pulse(ph), 0.8f);
            // 小爱心从背后飘出，摇摆着变淡
            PxPickupLib.Cycle(t, Meta.Duration, 4, _seed, 0.95f, (age, life, r, i) =>
            {
                float side = i % 2 != 0 ? 1f : -1f;
                float k = age / life;
                float x = side * (r.Range(2f, 5f) + age * r.Range(9f, 15f)) + (float)Math.Sin(age * 7f + r.Range(0f, PxMath.TAU)) * 1.5f;
                float yy = y - 5f - age * r.Range(14f, 19f);
                float a = Math.Min(1f, age / 0.12f) * (1f - k * k);
                PxArt.Sprite(p, Mini, ch =>
                {
                    switch (ch)
                    {
                        case 'a': return k < 0.5f ? _c[5] : _c[4];
                        case 'b': return k < 0.3f ? PxColor.White : _c[6];
                        default: return 0u;
                    }
                }, (float)Math.Round(x - 2.5f), (float)Math.Round(yy - 2f), 1f, a * 1.3f);
                p.Glow(x, yy, 5f, _c[4], 0.3f * a);
            });
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float ph = t / Meta.Duration;
            float y = -HOVER - 1.2f * (float)Math.Sin(ph * PxMath.TAU);
            float b = Pulse(ph);
            // 心跳时压扁变宽，再回弹越过拉伸
            float sx = 1f + 0.16f * b, sy = 1f - 0.13f * b, cy = (float)Math.Round(y);
            // 每记心跳光鼓起
            p.Glow(0f, cy, 22f + 6f * Math.Max(0f, b), _c[4], 0.26f + 0.3f * Math.Max(0f, b));
            _layer.Begin(-20f, cy - 20f);
            PxPickupLib.Pillow(_layer, -12f, cy - 11f, 12f, cy + 11f,
                (x, yy) => PxPickupLib.HeartSdf(x, yy, 0f, cy, W * sx, W * sy),
                (lt, e, x, yy) =>
                {
                    if (lt > 0.92f && e > 1.2f) return PxColor.White;
                    return lt > 0.8f ? _c[6] : lt > 0.6f ? _c[5] : lt > 0.38f ? _c[4] : lt > 0.12f ? _c[3] : _c[2];
                },
                new PxPickupLib.PillowOpts { Bevel = 3.6f });
            _layer.Outline(Ink).Draw(p);
            // 大心跳时一圈细光弹出
            float u = (((ph - Lub) % 1f) + 1f) % 1f;
            if (u < 0.28f)
            {
                float k = u / 0.28f;
                float r = 9f + 8f * (1f - (float)Math.Pow(1f - k, 3f));
                PxArt.Ring(p, 0f, cy, r, 1f, k < 0.2f ? _c[6] : _c[5], 0.85f * (1f - k));
                p.GlowRing(0f, cy, r, 4f, _c[4], 0.25f * (1f - k));
            }
            // 每记心跳后肩侧挑出一颗高光
            float g = (((ph - Lub - 0.08f) % 0.5f) + 0.5f) % 0.5f;
            if (g < 0.12f)
                PxPickupLib.Glint(p, -3.5f, cy - 4f, 2.6f * (float)Math.Sin((g / 0.12f) * Math.PI), PxColor.White, 0.45f);
        }
    }
}
