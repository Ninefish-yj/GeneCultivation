using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 能量之星（上游 pickups/power-star）：一颗厚倒角的星左右摇晃、每拍鼓起，身后光芒缓慢旋转，
    /// 火花从星尖旋出。88×84、原点 (44,76)、时长 1.6s 循环、地面背景。
    /// 光芒与白芯星芒改编自 Sprite Fusion 的开源闪光
    /// （https://www.spritefusion.com/pixel-art-vfx/sparkle），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxPowerStar : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("power-star", "能量之星", 88, 84, 44, 76, 1.6f, 30, "ground");

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxPickupLib.PxPickupLayer _layer = new PxPickupLib.PxPickupLayer(44, 44);

        private const float HOVER = 25f, RO = 11.5f, RI = 5.2f;
        private static readonly uint Ink = PxColor.Hex("#1a0e04");
        private static readonly float[] BEATS = { 0.25f, 0.75f };
        private const int RAYS = 10;
        private static readonly float LA = (float)Math.Atan2(-0.8, -0.6);

        private float _t;

        public PxPowerStar(uint[] palette = null, int seed = 9)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#2a1604"), PxColor.Hex("#5e3208"), PxColor.Hex("#a05c0c"), PxColor.Hex("#e09414"),
                PxColor.Hex("#ffc626"), PxColor.Hex("#ffe866"), PxColor.Hex("#fff8c4"), PxColor.White
            }, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        // 一记鼓包：骤起慢落
        private float Swell(float ph)
        {
            float s = 0f;
            foreach (float b in BEATS)
            {
                float u = (((ph - b) % 1f) + 1f) % 1f;
                s += (float)Math.Exp(-u * 14f) * (1f - u * 2.5f > 0f ? 1f : 0f);
            }
            return s;
        }

        // 星：五个角，每角中脊一道棱，两半受光不同
        private void Star(PxPainter p, uint[] C, float cx, float cy, float rot, float sc)
        {
            _layer.Begin((float)Math.Floor(cx) - 21, (float)Math.Floor(cy) - 21);
            _layer.Fill((float)Math.Floor(cx) - 21, (float)Math.Floor(cy) - 21, (float)Math.Floor(cx) + 20, (float)Math.Floor(cy) + 20, (px, py) =>
            {
                float dx = (px - cx) / sc, dy = (py - cy) / sc;
                float r = (float)Math.Sqrt(dx * dx + dy * dy);
                if (r > RO + 0.5f) return 0u;
                float a = (float)Math.Atan2(dy, dx) - rot + (float)Math.PI / 2f;
                a = (((a % PxMath.TAU) + PxMath.TAU) % PxMath.TAU);
                int k = (int)Math.Floor(a / (Math.PI / 5f));
                int half = k % 2;
                float tip = ((float)Math.Floor(k / 2f) + half) * ((2f * (float)Math.PI) / 5f);
                // 从本角尖到内侧邻角的边，判断是否在边内
                float tA = tip - (float)Math.PI / 2f + rot;
                float iA = tA + (half != 0 ? -1f : 1f) * ((float)Math.PI / 5f);
                float tx = (float)Math.Cos(tA) * RO, ty = (float)Math.Sin(tA) * RO;
                float ix = (float)Math.Cos(iA) * RI, iy = (float)Math.Sin(iA) * RI;
                float ex = ix - tx, ey = iy - ty;
                float side = (dx - tx) * ey - (dy - ty) * ex;
                float cside = -tx * ey + ty * ex;
                if (side * cside < 0f) return 0u;
                // 切面从脊向内角下斜：按这个方向打光
                float n = tA + (half != 0 ? -1f : 1f) * ((float)Math.PI / 2f);
                float l = (float)Math.Cos(n - LA);
                bool ridge = Math.Abs((float)Math.Sin((float)Math.Atan2(dy, dx) - tA)) * r < 0.6f;
                if (r < 1.2f) return PxColor.White;
                float toLight = (float)Math.Cos(tA - LA);
                if (ridge) return toLight > 0.3f ? PxColor.White : toLight > -0.4f ? C[6] : C[5];
                return C[l > 0.6f ? 6 : l > 0.15f ? 5 : l > -0.35f ? 4 : l > -0.75f ? 3 : 2];
            });
            _layer.Outline(Ink).Draw(p);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float ph = t / Meta.Duration;
            float y = -HOVER - 1.5f * (float)Math.Sin(ph * PxMath.TAU * 2f);
            float sw = Swell(ph);
            PxPickupLib.BlobShadow(p, 0f, 9f + 2f * sw, 0.7f);

            // 身后光芒：长短交替，一径宽一个循环，随鼓包鼓起
            float spin = ph * ((PxMath.TAU / RAYS) * 2f);
            for (int i = 0; i < RAYS; i++)
            {
                float a = spin + (i * PxMath.TAU) / RAYS;
                float len = (i % 2 != 0 ? 22f : 34f) * (1f + 0.18f * sw);
                float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                float w = i % 2 != 0 ? 0.06f : 0.09f;
                p.Shade(-len - 2f, y - len - 2f, len + 2f, y + len + 2f, (x, yy, o) =>
                {
                    float rx = x, ry = yy - y, d = rx * ca + ry * sa;
                    if (d < 8f || d > len) return;
                    float q = Math.Abs(rx * sa - ry * ca), hw = 0.5f + d * w;
                    if (q > hw + 1.5f) return;
                    o.L = q < hw * 0.5f ? _c[6] : _c[5];
                    o.K = (0.32f + 0.22f * sw) * (q < hw ? 1f : 1f - (q - hw) / 1.5f)
                        * (float)Math.Pow(1f - d / len, 1.2f) * Math.Min(1f, (d - 8f) / 4f);
                });
                // 每道长光里一道细亮线
                if (i % 2 == 0)
                {
                    float d0 = RO + 3f;
                    float d1 = Math.Min(len * 0.88f, sa > 0.05f ? (-2f - y) / sa : float.PositiveInfinity);
                    if (d1 > d0)
                        p.Line(ca * d0, y + sa * d0, ca * d1, y + sa * d1,
                            u => u < 0.35f ? _c[6] : _c[5],
                            u => (u < 0.5f ? 1f : 1.6f - u * 1.4f) * (0.75f + 0.35f * sw));
                }
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float ph = t / Meta.Duration;
            float y = -HOVER - 1.5f * (float)Math.Sin(ph * PxMath.TAU * 2f);
            float sw = Swell(ph);
            float rot = 0.22f * (float)Math.Sin(ph * PxMath.TAU);
            float sc = 1f + 0.13f * sw;

            p.GlowRing(0f, y, RO * sc + 3f, 13f, _c[4], 0.32f + 0.25f * sw);
            p.Glow(0f, y, 6f, _c[6], 0.12f + 0.2f * sw);
            Star(p, _c, 0f, y, rot, sc);

            // 每记一拍，每个星尖甩出一颗火花
            foreach (float b in BEATS)
            {
                float age = (((((ph - b) % 1f) + 1f) % 1f) * Meta.Duration);
                if (age > 0.45f) continue;
                for (int i = 0; i < 5; i++)
                {
                    float a = rot + (i * PxMath.TAU) / 5f - (float)Math.PI / 2f;
                    float sp = 70f + PxMath.Rand(i, (int)(b * 10f), 3) * 30f;
                    float tan = 35f;
                    float vx = (float)Math.Cos(a) * sp - (float)Math.Sin(a) * tan;
                    float vy = (float)Math.Sin(a) * sp + (float)Math.Cos(a) * tan;
                    var pos = PxPickupLib.Fly((float)Math.Cos(a) * RO * sc, y + (float)Math.Sin(a) * RO * sc, vx, vy, age, 60f, 4f);
                    float k = 1f - age / 0.45f;
                    PxPickupLib.Glint(p, pos[0], pos[1], (float)Math.Round(2f * k), k > 0.5f ? PxColor.White : _c[6], 0.45f * k);
                }
            }

            // 周围眨动的碎光，与一颗接一颗冒出的小星芒
            int f = (int)Math.Floor(ph * 24f);
            for (int i = 0; i < 18; i++)
            {
                if (PxMath.Rand(f + i * 3, i, _seed) > 0.32f) continue;
                float a = PxMath.Rand(i, 1, _seed) * PxMath.TAU;
                float d = 13f + PxMath.Rand(i, 2, _seed) * 20f;
                float sy = y + (float)Math.Sin(a) * d * 0.85f;
                if (sy < -2f) p.Px((float)Math.Cos(a) * d, sy, PxMath.Rand(f, i, 5) < 0.5f ? PxColor.White : _c[6]);
            }
            for (int i = 0; i < 4; i++)
            {
                float life = 0.3f;
                float age = (((t - ((i + 0.3f) / 4f) * Meta.Duration) % Meta.Duration) + Meta.Duration) % Meta.Duration;
                if (age > life) continue;
                float a = PxMath.Rand(i, 7, _seed) * PxMath.TAU;
                float d = 15f + PxMath.Rand(i, 8, _seed) * 12f;
                float k = (float)Math.Sin((age / life) * Math.PI);
                PxPickupLib.Glint(p, (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d * 0.85f,
                    (float)Math.Round(2.5f * k), i % 2 != 0 ? _c[6] : PxColor.White, 0.4f * k);
            }
            // 上肩偶尔一道高光
            float g = (((ph + 0.1f) % 0.5f) + 0.5f) % 0.5f;
            if (g < 0.14f)
                PxPickupLib.Glint(p, -2f + rot * 4f, y - 6f, 3f * (float)Math.Sin((g / 0.14f) * Math.PI), PxColor.White, 0.5f);
        }
    }
}
