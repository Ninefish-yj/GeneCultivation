using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 药水（上游 pickups/potion）：一只圆玻璃瓶的发光药剂在空中摇晃——药液滞后于摇晃在液面晃动，
    /// 气泡上浮破裂，光透过玻璃透出，软烟从瓶口卷出。56×72、原点 (28,64)、时长 2.4s 循环、地面背景。
    /// 气泡（亮暗边、高光、点状迸出）改编自 Sprite Fusion 的开源气泡
    /// （https://www.spritefusion.com/pixel-art-vfx/bubbles），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxPotion : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("potion", "药水", 56, 72, 28, 64, 2.4f, 30, "ground");

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxPickupLib.PxPickupLayer _layer = new PxPickupLib.PxPickupLayer(40, 44);

        private const float RB = 7f, HOVER = 17f, NECK = 2f, LIP = -12f, CORK_TOP = -16f;
        private static readonly uint Ink = PxColor.Hex("#120d1a");
        private static readonly uint Glass = PxColor.Hex("#2a2236");
        private static readonly uint[] Cork =
        {
            PxColor.Hex("#2a160c"), PxColor.Hex("#4e2c16"), PxColor.Hex("#7a4a26"),
            PxColor.Hex("#a8703a"), PxColor.Hex("#d09a5a")
        };

        private float _t;

        public PxPotion(uint[] palette = null, int seed = 5)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1a0516"), PxColor.Hex("#3d0a33"), PxColor.Hex("#701560"), PxColor.Hex("#b0228f"),
                PxColor.Hex("#f53cd1"), PxColor.Hex("#ff86e6"), PxColor.Hex("#ffd2f6"), PxColor.White
            }, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        // 瓶身悬浮并摇晃；药液液面在世界里保持水平，滞后于摇晃
        private (float y, float tilt) Pose(float ph)
        {
            float y = -HOVER - 1.4f * (float)Math.Sin(ph * PxMath.TAU);
            float tilt = 0.13f * (float)Math.Sin(ph * PxMath.TAU + 0.4f);
            return (y, tilt);
        }

        private float Surface(float x, float ph)
        {
            return -0.5f + 0.17f * (float)Math.Sin(ph * PxMath.TAU - 0.9f) * x
                + 0.45f * (float)Math.Sin(x * 0.85f + ph * PxMath.TAU * 3f);
        }

        private void Flask(PxPainter p, uint[] C, float t, float ph, float cy, float tilt, int seed)
        {
            float ct = (float)Math.Cos(tilt), st = (float)Math.Sin(tilt);
            _layer.Begin(-20f, (float)Math.Floor(cy) - 22f);
            _layer.Fill(-20f, (float)Math.Floor(cy) - 22f, 19f, (float)Math.Floor(cy) + 12f, (px, py) =>
            {
                float wx = px, wy = py - cy;
                float fx = wx * ct + wy * st, fy = -wx * st + wy * ct;
                float d = (float)Math.Sqrt(fx * fx + fy * fy);
                // 瓶塞、瓶口、瓶颈与瓶肚，在瓶身自己的参考系里
                if (fy < LIP - 0.5f && fy >= CORK_TOP && Math.Abs(fx) <= NECK + 0.2f)
                    return Cork[fy < CORK_TOP + 1f ? 4 : fx < -0.6f ? 3 : fx > 1f ? 1 : 2];
                if (fy >= LIP - 0.5f && fy < LIP + 1f && Math.Abs(fx) <= NECK + 1.4f)
                    return fx < 0f ? PxColor.Mix(PxColor.White, C[6], 0.4f) : PxColor.Mix(Glass, C[5], 0.45f);
                bool inNeck = fy >= LIP + 1f && fy < -RB + 2f && Math.Abs(fx) <= NECK + 0.6f;
                if (d > RB && !inNeck) return 0u;
                bool wall = inNeck ? Math.Abs(fx) > NECK - 0.5f : d > RB - 1f;

                // 药液：液面晃动之下，自内发光，面上一道亮皮
                float s = Surface(wx, ph), depth = wy - s;
                if (!wall && !inNeck && depth > 0f)
                {
                    float core = 1f - (float)Math.Sqrt(wx * wx * 0.85f * 0.85f + (wy - 1.8f) * (wy - 1.8f)) / RB;
                    if (depth < 0.9f) return wx < -1.5f && wx > -4.5f ? PxColor.White : C[6];
                    int k = core > 0.62f ? 5 : core > 0.38f ? 4 : core > 0.18f ? 3 : 2;
                    if (depth < 1.9f && k < 5) k++;
                    if (wx > 1.5f && wy > 2f) k--;
                    return C[Math.Max(2, Math.Min(6, k))];
                }
                if (wall)
                {
                    // 玻璃：左侧吃光，下半透出药液
                    float lit = (-fx * 0.75f - fy * 0.66f) / Math.Max(1f, d);
                    if (inNeck) return fx < 0f ? PxColor.Mix(Glass, C[6], 0.55f) : PxColor.Mix(Glass, C[5], 0.3f);
                    if (lit > 0.82f) return PxColor.Mix(PxColor.White, C[6], 0.3f);
                    if (lit > 0.3f) return PxColor.Mix(Glass, C[6], 0.5f);
                    return depth > 0f ? C[3] : PxColor.Mix(Glass, C[5], 0.28f);
                }
                // 药液上方的空玻璃
                return Glass;
            });
            _layer.Outline(Ink).Draw(p);

            // 玻璃上一道弧形光 streak，与一个针尖高光
            for (float a = 3.45f; a < 4.35f; a += 0.04f)
            {
                float lx = (float)Math.Cos(a + tilt) * (RB - 2.2f);
                float ly = (float)Math.Sin(a + tilt) * (RB - 2.2f);
                p.Px(lx, cy + ly, a > 3.7f && a < 4.1f ? PxColor.White : PxColor.Mix(PxColor.White, C[6], 0.5f));
            }
            p.Px((float)Math.Round(2f * (float)Math.Cos(tilt) + 3f * (float)Math.Sin(tilt)), (float)Math.Round(cy - 3f), PxColor.White);

            // 气泡穿过药液上浮、在液面破裂
            PxPickupLib.Cycle(t, Meta.Duration, 10, seed, g => g.Range(0.7f, 1.3f), (age, life, r, i) =>
            {
                float x0 = r.Range(-4f, 4f), r0 = r.Range(0.6f, 1.7f), vy = r.Range(7f, 13f);
                float x = x0 + (float)Math.Sin(age * r.Range(5f, 9f) + r.Range(0f, PxMath.TAU)) * 0.7f;
                float y = cy + 5.5f - vy * age;
                float ph2 = (t + age) / Meta.Duration;
                float top = cy + Surface(x, ph2);
                if (y > top + 0.8f)
                {
                    float rr = r0 * (0.7f + 0.5f * (age / life));
                    if ((float)Math.Sqrt(x * x + (y - cy) * (y - cy)) > RB - 1.5f) return;
                    if (rr < 0.95f) p.Px(x, y, C[6]);
                    else
                    {
                        p.Px(x, y, C[3]); p.Px(x + 1, y, C[6]); p.Px(x, y - 1, PxColor.White); p.Px(x + 1, y - 1, C[6]);
                        if (rr > 1.4f) { p.Px(x - 1, y, C[5]); p.Px(x, y + 1, C[4]); }
                    }
                    p.Glow(x + 0.5f, y, 3f, C[6], 0.15f);
                }
                else
                {
                    // 破裂：一小弧光与两瓣溅起的碎光
                    float k = PxMath.Clamp((top + 0.8f - y) / 3f);
                    if (k >= 1f) return;
                    for (float a = (float)Math.PI; a < PxMath.TAU; a += 0.6f)
                        p.Dot(x + (float)Math.Cos(a) * (1f + k * 2f), top - 0.5f + (float)Math.Sin(a) * (1f + k * 2f) * 0.5f,
                            k < 0.5f ? PxColor.White : C[6], 1.2f - k);
                    p.Dot(x - 1f, top - 1.5f - k * 3f, C[6], 1f - k);
                    p.Dot(x + 1.5f, top - 2f - k * 4f, PxColor.White, 1f - k);
                }
            });
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float ph = t / Meta.Duration;
            var (y, _) = Pose(ph);
            PxPickupLib.BlobShadow(p, 0f, 7.5f, 0.8f - (-y - HOVER + 1.4f) * 0.06f);
            // 药液把光透到地面
            PxPickupLib.Pool(p, 0f, 0.5f, 18f, 3f, _c[5], 0.3f);
            // 软烟从瓶口卷出：细光丝随升高摆宽、变淡
            PxPickupLib.Cycle(t, Meta.Duration, 7, _seed + 1, g => g.Range(1.2f, 1.8f), (age, life, r, i) =>
            {
                float side = r.Sign(), f = r.Range(3f, 4.5f), ph0 = r.Range(0f, PxMath.TAU), vy = r.Range(11f, 16f), x0 = r.Range(-1f, 1f);
                for (int j = 0; j < 9; j++)
                {
                    float a = age - j * 0.04f;
                    if (a < 0f) break;
                    float wx = x0 + (float)Math.Sin(a * f + ph0) * (0.8f + a * 3.2f) * side;
                    float wy = y + CORK_TOP - 1f - a * vy;
                    float k = (1f - a / life) * Math.Min(1f, a / 0.15f) * (1f - j / 9f);
                    p.Dot(wx, wy, j == 0 ? PxColor.White : j < 3 ? _c[6] : _c[5], k * 1.4f);
                    if (j == 0) p.Glow(wx, wy, 4f, _c[5], 0.3f * k);
                }
            });
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float ph = t / Meta.Duration;
            var (y, tilt) = Pose(ph);
            // 药液透过玻璃发光
            p.Glow(0f, y + 1.5f, 26f, _c[4], 0.22f);
            Flask(p, _c, t, ph, y, tilt, _seed);
            p.Glow(0f, y + 2f, 10f, _c[5], 0.38f + 0.08f * (float)Math.Sin(ph * PxMath.TAU * 2f));
            // 玻璃上时不时一道高光
            float g = (((ph + 0.2f) % 0.5f) + 0.5f) % 0.5f;
            if (g < 0.16f)
                PxPickupLib.Glint(p, -4f, y - 4f, 2.6f * (float)Math.Sin((g / 0.16f) * Math.PI), PxColor.White, 0.4f);
        }
    }
}
