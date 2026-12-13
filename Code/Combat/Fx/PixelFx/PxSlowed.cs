using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 迟缓（上游 status/slowed）：头后悬着一枚玻璃质感的时钟盘，重步一格一格走动，每次落步盘面闪光；
    /// 水滴以慢动作下沉，拖出残影，落地后摊成缓慢扩散的涟漪。64×76、原点 (32,68)、时长 2.4s 循环、地面背景。
    /// 注：上游 actor=2，身体覆一层时间冷膜、步后的轮廓残影都画在角色像素上；本工程无 actor 剪影，
    /// 本移植仅画特效层——身体冷膜与轮廓残影省略，表盘按头部固定位置放置，此为已知差异。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSlowed : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("slowed", "迟缓", 64, 76, 32, 68, 2.4f, 30, "ground");

        private const float D = 2.4f;
        private const int TICKS = 4;
        private const float STEP = D / TICKS;
        private const float R = 18f;
        // 无 actor 固定锚点：表盘中心 (0,-22)（对应上游 a.y+3）
        private const float CX = 0f;
        private const float CY = -22f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxSlowed(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#081a24"), PxColor.Hex("#0e3446"), PxColor.Hex("#165a6e"), PxColor.Hex("#2a8a9a"),
                PxColor.Hex("#52bcc4"), PxColor.Hex("#9ee6e0"), PxColor.Hex("#e2fff8"), PxColor.Hex("#ffffff")
            }, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        // 指针角度：等待、略回拉、弹过四分之一圈、过冲后稳住
        private (float Ang, float Flash) Hand(float t)
        {
            int k = (int)Math.Floor(t / STEP);
            float ph = (t - k * STEP) / STEP;
            float baseAng = -PxMath.TAU / 4f + (k * PxMath.TAU) / TICKS;
            float q = PxMath.TAU / TICKS;
            if (ph < 0.62f) return (baseAng, 0f);
            if (ph < 0.72f)
            {
                float ang = baseAng - 0.1f * (float)Math.Sin(((ph - 0.62f) / 0.1f) * Math.PI * 0.5f);
                return (ang, 0f);
            }
            float s = (ph - 0.72f) / 0.28f;
            float snap = PxMath.OutBack(PxMath.Clamp(s / 0.35f), 2.2f);
            float wob = (float)Math.Exp(-s * 6f) * (float)Math.Sin(s * 22f) * 0.05f;
            float ang2 = baseAng - 0.1f * (1f - PxMath.Clamp(s / 0.2f)) + q * snap + wob;
            return (ang2, (float)Math.Exp(-s * 5f));
        }

        // 上次落步后残留的闪光
        private static float Afterglow(float t)
        {
            float s = PxMath.Wrap(t - STEP * 0.72f, STEP);
            return (float)Math.Exp(-s * 4f);
        }

        private void Dial(PxPainter p, float t)
        {
            var C = _c;
            var h = Hand(t);
            float fl = Math.Max(h.Flash, Afterglow(t));

            // 玻璃盘面，左上受光
            p.Disc(CX, CY, R - 1f, C[2], 0.2f);
            p.Disc(CX - R * 0.25f, CY - R * 0.3f, R * 0.5f, C[4], 0.08f);

            // 外圈：深边、亮带、细内线
            PxArt.Ring(p, CX, CY, R + 1f, 1f, C[0]);
            PxArt.Ring(p, CX, CY, R, 2f, (v, ang) =>
                (float)Math.Sin(ang + 0.8f) < -0.3f ? (fl > 0.4f ? C[7] : C[6]) : v > 0.5f ? C[5] : C[4],
                (v, ang) => 1f);
            PxArt.Ring(p, CX, CY, R - 3.5f, 1f, C[3], 0.6f);

            // 秒点，再是刻度（四分刻度更长更亮）
            for (int i = 0; i < 60; i++)
            {
                if (i % 5 == 0) continue;
                float a = (i / 60f) * PxMath.TAU;
                p.Dot(CX + (float)Math.Cos(a) * (R - 2.6f), CY + (float)Math.Sin(a) * (R - 2.6f), C[4], 0.8f);
            }
            for (int i = 0; i < 12; i++)
            {
                float a = (i / 12f) * PxMath.TAU;
                bool big = i % 3 == 0;
                float r0 = R - 2.5f, r1 = R - (big ? 6f : 4.5f);
                float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                p.Line(CX + c * r0, CY + s * r0, CX + c * r1, CY + s * r1, big ? C[6] : C[5]);
            }

            // 短针只轻颤，长针沉重走动
            float shud = h.Flash * (float)Math.Sin(t * 60f) * 0.06f;
            float ha = -PxMath.TAU / 4f + 2.2f + shud;
            PxArt.Beam(p, CX, CY, CX + (float)Math.Cos(ha) * R * 0.5f, CY + (float)Math.Sin(ha) * R * 0.5f, 2.2f, C[5]);
            float tx = CX + (float)Math.Cos(h.Ang) * (R - 4f);
            float ty = CY + (float)Math.Sin(h.Ang) * (R - 4f);
            PxArt.Beam(p, CX, CY, tx, ty, 2.4f, (u, v) => u > 0.8f ? C[7] : C[6], (u, v) => 1f);
            p.Circle(CX, CY, 2f, C[6]);
            p.Px(CX, CY, C[1]);

            // 盘面光晕，落步时外圈炸开一圈
            p.Glow(CX, CY, R + 8f, C[4], 0.14f + 0.2f * fl);
            p.GlowRing(CX, CY, R, 3f, C[5], 0.12f + 0.35f * fl);
            p.Glow(tx, ty, 5f, C[6], 0.3f + 0.3f * h.Flash);
            if (h.Flash > 0.02f)
            {
                float s = 1f - h.Flash;
                PxArt.Ring(p, CX, CY, R + 2f + 10f * s, 1f, C[5], h.Flash);
                p.GlowRing(CX, CY, R + 2f + 10f * s, 3f, C[4], 0.3f * h.Flash);
            }
        }

        public void DrawBack(PxPainter p) { Dial(p, _t); }

        public void Draw(PxPainter p)
        {
            var C = _c;
            // 慢动作下沉的水滴，落地摊成慢涟漪
            PxStatusLib.Cycle(_t, D, 6, _seed + 3, 1.6f, 2.2f, (age, life, r, i) =>
            {
                float side = r.Next() < 0.5f ? -1f : 1f;
                float x = side * r.Range(10f, 17f);
                float y0 = -r.Range(6f, 22f);
                float v0 = r.Range(18f, 30f);
                const float k = 1.1f;
                float YAt(float g) => y0 + (v0 * (1f - (float)Math.Exp(-k * g))) / k + 4f * g;
                float y = YAt(age);
                float u = age / life;
                if (y < -1f)
                {
                    // 拖在身后的两段残影
                    foreach (var lag in new[] { (0.22f, 0.35f), (0.11f, 0.6f) })
                        if (age > lag.Item1) p.Dot(x, YAt(age - lag.Item1), C[4], lag.Item2);
                    p.Px(x, y - 1f, C[5]);
                    p.Px(x, y, C[6]);
                    p.Px(x, y + 1f, C[5]);
                    p.Px(x - 1f, y + 1f, C[4]);
                    p.Px(x - 1f, y, C[7]);
                    p.Glow(x, y, 4f, C[5], 0.3f * (1f - u));
                }
                else
                {
                    float g = age;
                    while (g > 0f && YAt(g) >= -1f) g -= 0.02f;
                    float s = PxMath.Clamp((age - g) / 0.9f);
                    if (s >= 1f) return;
                    float rx = 1f + 7f * (float)Math.Sqrt(s);
                    uint col = s < 0.3f ? C[6] : C[5];
                    foreach (float sd in new[] { -1f, 1f })
                        p.Line(x + sd * rx, -0.5f, x + sd * (rx - 1.5f), -0.5f, col, (1f - s) * 1.2f);
                    for (float dx = -rx + 2f; dx <= rx - 2f; dx += 1f)
                        p.Dot(x + dx, -1.5f, C[4], (1f - s) * 0.5f * (1f - Math.Abs(dx) / rx));
                    p.Glow(x, -1f, 4f + rx, C[4], 0.12f * (1f - s));
                }
            });
        }
    }
}
