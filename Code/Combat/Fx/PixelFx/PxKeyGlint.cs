using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 钥匙微光（上游 pickups/key-glint）：一把华丽银钥匙悬空摇晃——一道高光从匙圈沿匙杆滑到匙齿，
    /// 甩出时炸成下落的火星；周围零星星芒轮闪，光随高光走动。72×60、原点 (36,54)、时长 2s 循环、地面背景。
    /// 悬浮、地面阴影与星芒改编自 Sprite Fusion 的开源拾取物与闪光
    /// （https://www.spritefusion.com/pixel-art-vfx/pickup），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxKeyGlint : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("key-glint", "钥匙微光", 72, 60, 36, 54, 2f, 30, "ground");

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxPickupLib.PxPickupLayer _layer = new PxPickupLib.PxPickupLayer(48, 40);

        private const float HOVER = 19f, MID = 8f, TIP = 17.5f;
        private const float G0 = 0.18f, G1 = 0.5f; // 高光的跑动区间（循环相位）

        private float _t;

        public PxKeyGlint(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0e1018"), PxColor.Hex("#222838"), PxColor.Hex("#3c4660"), PxColor.Hex("#5e6d8e"),
                PxColor.Hex("#8c9cbc"), PxColor.Hex("#bccae2"), PxColor.Hex("#e6eeff"), PxColor.White
            }, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        // 钥匙自身参考系：u 沿匙杆（匙圈在 0、匙尖在 17.5），v 横跨杆身
        private static int Part(float u, float v)
        {
            float rb = (float)Math.Sqrt(u * u + v * v);
            if (rb <= 4.6f && rb >= 2.1f) return 1; // 匙圈环
            if (u >= 4.3f && u <= 6f && Math.Abs(v) <= 1.9f) return 2; // 匙颈
            if (u >= 6f && u <= TIP && Math.Abs(v) <= 1f) return 3; // 匙杆
            if (u >= 12.6f && u <= TIP - 0.3f && v > 1f && v <= 4.6f && !(u > 14.3f && u < 15.4f && v > 2.7f)) return 4; // 匙齿
            return 0;
        }

        // 钥匙悬挂姿态：上下浮动并摇晃
        private (float y, float a) Pose(float ph)
        {
            float y = -HOVER - 1.6f * (float)Math.Sin(ph * PxMath.TAU);
            float a = 0.42f + 0.11f * (float)Math.Sin(ph * PxMath.TAU + 0.9f);
            return (y, a);
        }

        private (float x, float y) ToWorld(float u, float v, float cx, float cy, float a)
        {
            return (cx + (u - MID) * (float)Math.Cos(a) - v * (float)Math.Sin(a),
                    cy + (u - MID) * (float)Math.Sin(a) + v * (float)Math.Cos(a));
        }

        private static float InOutSine(float u) { return -(float)(Math.Cos(Math.PI * u) - 1.0) / 2f; }

        private void Key(PxPainter p, uint[] C, float cx, float cy, float a, float gu)
        {
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            _layer.Begin((float)Math.Floor(cx) - 24, (float)Math.Floor(cy) - 20);
            _layer.Fill((float)Math.Floor(cx) - 24, (float)Math.Floor(cy) - 20, (float)Math.Floor(cx) + 23, (float)Math.Floor(cy) + 19, (px, py) =>
            {
                float dx = px - cx, dy = py - cy;
                float u = dx * ca + dy * sa + MID, v = -dx * sa + dy * ca;
                int k = Part(u, v);
                if (k == 0) return 0u;
                // 光来自屏幕左上：先算出这块金属面朝哪边
                float ny;
                if (k == 1)
                {
                    float rb = (float)Math.Sqrt(u * u + v * v), outN = rb > 3.4f ? 1f : -1f;
                    float wx = (u / rb) * outN, wy = (v / rb) * outN;
                    ny = -(((wx * ca - wy * sa) * -0.6f) + (wx * sa + wy * ca) * -0.8f);
                }
                else ny = v < -0.35f ? 0.8f : v > 0.35f && k != 4 ? -0.6f : k == 4 ? (v > 3.6f ? -0.5f : 0.1f) : 0.2f;
                int c = ny > 0.55f ? 6 : ny > 0.15f ? 4 : ny > -0.3f ? 3 : 2;
                if (k == 2) c = Math.Min(7, c + 1);
                // 高光：一道斜白条沿钥匙跑过
                float g = Math.Abs(u + v * 0.45f - gu);
                if (g < 0.8f) return PxColor.White;
                if (g < 2f) c = Math.Min(7, c + 2);
                return C[c];
            });
            _layer.Outline(C[0]).Draw(p);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float ph = t / Meta.Duration;
            var (y, _) = Pose(ph);
            PxPickupLib.BlobShadow(p, 0f, 10f, 0.8f - (-y - HOVER + 1.6f) * 0.06f);
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float T = Meta.Duration, ph = t / T;
            var (y, a) = Pose(ph);
            float q = (ph - G0) / (G1 - G0);
            float gu = q > 0f && q < 1f ? -5f + (TIP + 7f) * InOutSine(q) : -100f;

            // 钥匙周身与全长的冷光
            var (bx, by) = ToWorld(0f, 0f, 0f, y, a);
            var (ex, ey) = ToWorld(TIP, 0f, 0f, y, a);
            p.Glow(0f, y, 24f, _c[4], 0.3f);
            p.GlowLine(bx, by, ex, ey, 7f, _c[5], 0.16f);
            Key(p, _c, 0f, y, a, gu);

            // 周围零星星芒，一颗接一颗地闪
            for (int i = 0; i < 4; i++)
            {
                float life = 0.4f;
                float age = (((t - ((i + 0.6f) / 4f) * T) % T) + T) % T;
                if (age > life) continue;
                float an = PxMath.Rand(i, _seed, 8) * PxMath.TAU;
                float d = 9f + PxMath.Rand(i, _seed, 9) * 6f;
                float k = (float)Math.Sin((age / life) * (float)Math.PI);
                PxPickupLib.Glint(p, (float)Math.Cos(an) * d, y + (float)Math.Sin(an) * d * 0.8f - age * 6f,
                    (float)Math.Round(1.8f * k), i % 2 != 0 ? _c[6] : PxColor.White, 0.35f * k);
            }

            // 光随高光走动
            if (gu > -6f)
            {
                var (gx, gy) = ToWorld(PxMath.Clamp(gu, 0f, TIP), 0f, 0f, y, a);
                p.Glow(gx, gy, 10f, _c[6], 0.45f * (float)Math.Sin(q * (float)Math.PI));
            }

            // 离开匙尖时：一颗星芒，随后火星甩开弧线落下
            var (tx, ty) = ToWorld(TIP, 0f, 0f, y, a);
            float at = (ph - G1 + 0.02f) * T;
            if (at > 0f && at < 0.3f)
                PxPickupLib.Glint(p, tx, ty, 4.5f * (1f - at / 0.3f), _c[6], 0.6f * (1f - at / 0.3f));

            for (int i = 0; i < 9; i++)
            {
                float life = 0.32f + PxMath.Rand(i, _seed, 4) * 0.3f;
                float age = at - PxMath.Rand(i, _seed, 5) * 0.05f;
                if (age < 0f || age > life) continue;
                float sp = 25f + PxMath.Rand(i, _seed, 1) * 45f;
                float an = a + (PxMath.Rand(i, _seed, 2) - 0.5f) * 2.2f;
                float ca = (float)Math.Cos(an), sa = (float)Math.Sin(an);
                var pos = PxPickupLib.Fly(tx, ty, ca * sp, sa * sp - 25f, age, 380f, 2.5f);
                var vel = PxPickupLib.FlyV(ca * sp, sa * sp - 25f, age, 380f, 2.5f);
                float x = pos[0], yy = pos[1], vx = vel[0], vy = vel[1];
                if (yy > -0.5f) continue; // 已落到地面
                float s = (float)Math.Sqrt(vx * vx + vy * vy);
                if (s < 1e-6f) s = 1f;
                float L2 = Math.Min(4f, 1f + s * 0.03f);
                float k = 1f - age / life;
                p.Line(x - (vx / s) * L2, yy - (vy / s) * L2, x, yy, u => u > 0.6f ? PxColor.White : _c[5], k * 1.6f);
                p.Glow(x, yy, 3f, _c[5], 0.4f * k);
            }
        }
    }
}
