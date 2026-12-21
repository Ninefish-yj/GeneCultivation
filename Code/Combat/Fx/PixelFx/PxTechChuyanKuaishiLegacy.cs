using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 初炎·快矢（tq_chuyan_kuaishi）：sprite_127「初炎」普攻起手 · ⑨「推掌焰束」肢体驱动样板。
    /// 四肢发劲点 = 掌心：蓄焰回掌(0–0.14) → 推掌发力帧(0.16，焰束同一帧从掌心射出) →
    /// 横向焰束/焰梭沿出手方向直射并锁定目标(0.16–0.42) → 命中帧在目标处炸开(0.42) → 余焰火星收尾。
    /// 运行时走 PxStage.PlayAimed / PxTechniqueDirection：画布原点 = 施法者脚下，x 正向 = 推掌方向（向左由宿主镜像）；
    /// 无目标时飞满 MaxAimPx 末端炸开，不空中自消散；伤害结算延迟到 HitTime，与命中爆焰同拍。
    /// （旧程序图元低档回退版，仅在 .pxb 手绘帧书缺失时启用；新默认版见同名主类。）
    /// </summary>
    public sealed class PxTechChuyanKuaishiLegacy : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 320;
        public const int CanvasH = 180;
        public const float OriginX = 64f;
        public const float OriginY = 150f;
        public const float Duration = 1.25f;
        public const int Fps = 30;
        public const float HitTime = 0.42f;
        public const float MaxAimPx = 192f;
        public const float DefaultAimPx = 112f;

        public static readonly PxEffectMeta LegacyMeta = new PxEffectMeta(
            "px-tech-chuyan_kuaishi", "初炎·快矢", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        private static readonly uint C_Ink = PxColor.Hex("#2A0704");
        private static readonly uint C_Dark = PxColor.Hex("#A61B08");
        private static readonly uint C_Red = PxColor.Hex("#D9360E");
        private static readonly uint C_Orange = PxColor.Hex("#FF6A12");
        private static readonly uint C_Amber = PxColor.Hex("#FFA326");
        private static readonly uint C_Yellow = PxColor.Hex("#FFD93A");
        private static readonly uint C_Hot = PxColor.Hex("#FFF2A8");
        private static readonly uint C_White = PxColor.Hex("#FFFBE6");
        private static readonly uint C_Smoke = PxColor.Hex("#5C4034");
        private static readonly uint C_Ash = PxColor.Hex("#8A6046");
        private static readonly uint C_Char = PxColor.Hex("#2E160E");

        private const float T_Palm = 0.16f;
        private const float T_Hit = HitTime;

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;
        private float _hitX = DefaultAimPx, _hitY = -30f;
        private float _srcX = 20f;

        public void SetAim(float pDistPx, float pDyPx, bool pHasTarget)
        {
            _aimX = PxMath.Clamp(pDistPx, 32f, MaxAimPx);
            _aimY = PxMath.Clamp(pDyPx, -48f, 48f);
            _hitX = _aimX;
            _hitY = -30f - _aimY;
        }

        private static float Frac(float v) { return v - (float)Math.Floor(v); }

        private static void Poly1(PxPainter p, float[] pts, uint c, float a)
        {
            p.Poly(new[] { pts }, c, a);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
            // 推掌后掌心前移：焰束出口跟着前探
            _srcX = 14f + 10f * PxMath.OutQuad(PxMath.Seg(0.10f, T_Palm, _t));
        }

        public void DrawBack(PxPainter p)
        {
            if (_t < T_Hit) return;
            float age = _t - T_Hit;
            float k = 1f - PxMath.Seg(age, 0.24f, Duration - T_Hit);
            if (k <= 0.01f) return;
            p.Ellipse(_hitX, -1f, 15f * k + 4f, 2.8f, C_Char, 0.62f * k);
            p.Glow(_hitX, -2f, 15f * k, C_Orange, 0.28f * k);
            for (int i = 0; i < 6; i++)
            {
                float a = i * 1.05f + PxStick.HS(17, i) * 0.4f;
                float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                p.Line(_hitX + c * 4f, -1f + s * 0.8f, _hitX + c * (10f + 8f * k), -1f + s * (2f + 1.2f * k), C_Dark, 0.7f * k);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t > Duration) return;
            DrawPalmCharge(p, t);
            if (t >= T_Palm - 0.02f && t < T_Hit) DrawBeam(p, t);
            if (t >= T_Hit) DrawImpact(p, t - T_Hit);
        }

        private void DrawPalmCharge(PxPainter p, float t)
        {
            float k = 1f - PxMath.Seg(t, T_Palm, 0.30f);
            if (k <= 0.01f) return;
            float grow = PxMath.Seg(0f, 0.13f, t);
            // 蓄势：掌心回拢聚焰（掌位在手前 (2,-33)，发力帧推到 (18,-34)）
            float hx = PxMath.Lerp(2f, 18f, PxMath.InQuad(PxMath.Seg(0.09f, T_Palm, t)));
            float hy = -33f;
            p.Glow(hx, hy, 9f + 9f * grow, C_Orange, 0.48f * k);
            p.Circle(hx, hy, 2f + 4.4f * grow, C_Red, k);
            p.Circle(hx, hy, 1.3f + 3f * grow, C_Orange, k);
            p.Circle(hx, hy, 0.8f + 1.9f * grow, C_Yellow, k);
            if (grow > 0.45f) p.Circle(hx, hy, 1.8f * grow, C_Hot, k);
            // 聚焰向掌心汇拢的火丝
            for (int i = 0; i < 5; i++)
            {
                float ph = PxStick.HS(23, i) * 6.28f + t * 4f;
                float rr = 20f + 8f * PxStick.HS(29, i);
                float fx = hx + (float)Math.Cos(ph) * rr * 0.7f - 4f * grow;
                float fy = hy + (float)Math.Sin(ph) * rr * 0.6f;
                p.Line(fx, fy, PxMath.Lerp(fx, hx, 0.55f), PxMath.Lerp(fy, hy, 0.55f), i % 2 == 0 ? C_Orange : C_Dark, 0.55f * k * grow);
            }
        }

        private void DrawBeam(PxPainter p, float t)
        {
            float u = PxMath.Clamp((t - (T_Palm - 0.02f)) / (T_Hit - (T_Palm - 0.02f)), 0f, 1f);
            float sx = _srcX, sy = -34f;
            float dx = _hitX - sx, dy = _hitY - sy;
            float dl = (float)Math.Sqrt(dx * dx + dy * dy);
            if (dl < 2f) return;
            float ux = dx / dl, uy = dy / dl;
            float nx = -uy, ny = ux;
            // 焰束前端从掌心推进到目标（OutQuad），命中帧恰好抵达目标点
            float reach = dl * PxMath.OutQuad(u);
            float beamK = 1f - 0.35f * PxMath.Seg(t, T_Palm + 0.05f, T_Hit);

            // 推掌发力白闪（0.14–0.20）
            float flash = PxStick.Hit(t, T_Palm - 0.025f, 0.015f, 0.07f);
            if (flash > 0.01f)
            {
                p.Glow(sx, sy, 16f * flash, C_Hot, 0.75f * flash);
                PxStick.Rays(p, sx, sy, 2f, 16f + 8f * flash, 8, -1.1f, 1.1f, 31, C_Yellow, 0.75f * flash, 1f, 0.4f);
            }

            // 后拖速度线（从掌后拉出，强调平行直射不绕圈）
            float sl = 1f - PxMath.Seg(t, T_Hit, T_Hit + 0.08f);
            if (sl > 0.01f)
            {
                for (int i = 0; i < 7; i++)
                {
                    float off = (PxStick.H(i, 37) - 0.5f) * 22f;
                    float bx = sx + ux * reach * 0.35f + nx * off;
                    float by = sy + uy * reach * 0.35f + ny * off;
                    float ln = reach * 0.55f + 12f;
                    p.Line(bx, by, bx - ux * ln, by - uy * ln, i % 2 == 0 ? C_Amber : C_Orange, 0.42f * sl * u);
                }
            }

            // 三层平行焰梭（中间主束 + 上下两股细流），沿推进长度逐段画
            float[] offs = { 0f, -7f, 6f };
            float[] thick = { 8.2f, 3.4f, 2.8f };
            for (int stream = 0; stream < 3; stream++)
            {
                float o = offs[stream];
                float w = thick[stream];
                int steps = Math.Max(6, (int)(reach / 3f));
                for (int i = 0; i <= steps; i++)
                {
                    float s = i / (float)steps;
                    float dist = reach * s;
                    float wob = (float)Math.Sin(dist * 0.14f - t * 34f + stream * 1.7f) * (stream == 0 ? 1.6f : 2.6f);
                    float px = sx + ux * dist + nx * (o + wob);
                    float py = sy + uy * dist + ny * (o + wob);
                    // 束体：靠掌根粗、前端收尖
                    float taper = (float)Math.Pow(Math.Sin(Math.PI * PxMath.Clamp(s * 0.92f + 0.06f, 0f, 1f)), 0.55f);
                    float r = w * taper * beamK;
                    if (stream == 0)
                    {
                        p.Circle(px, py, r * 1.18f, C_Ink, 0.92f);
                        p.Circle(px, py, r, C_Dark, 1f);
                        p.Circle(px, py - 0.6f, r * 0.78f, C_Red, 1f);
                        p.Circle(px, py - 1.0f, r * 0.54f, C_Orange, 1f);
                        p.Circle(px, py - 1.3f, r * 0.32f, C_Yellow, 1f);
                        if (r > 2.2f) p.Circle(px, py - 1.5f, r * 0.16f, C_White, 1f);
                    }
                    else
                    {
                        p.Circle(px, py, r * 1.1f, C_Dark, 0.9f);
                        p.Circle(px, py, r * 0.75f, stream == 1 ? C_Orange : C_Red, 0.95f);
                        if (r > 1.4f) p.Circle(px, py - 0.5f, r * 0.36f, C_Yellow, 0.95f);
                    }
                }
            }
            // 焰束头部亮点（推进前沿）
            float hx = sx + ux * reach, hy = sy + uy * reach;
            p.Glow(hx, hy, 12f, C_Orange, 0.55f);
            p.Circle(hx, hy, 5.2f, C_Ink, 0.9f);
            p.Circle(hx, hy, 4.4f, C_Red, 1f);
            p.Circle(hx, hy - 0.6f, 3.2f, C_Orange, 1f);
            p.Circle(hx, hy - 0.9f, 1.9f, C_Yellow, 1f);
            p.Circle(hx, hy - 1.0f, 1.0f, C_White, 1f);
            // 沿束散落的碎火星
            for (int i = 0; i < 10; i++)
            {
                float s = PxStick.H(i, 43);
                float dist = reach * s;
                float side = (PxStick.H(i, 47) - 0.5f) * 20f;
                float life = Frac(t * (1.8f + PxStick.H(i, 51)) + PxStick.H(i, 53));
                float px = sx + ux * dist + nx * side;
                float py = sy + uy * dist + ny * side - life * 9f;
                float a = (1f - life) * beamK;
                if (a > 0.05f) p.Dot(px, py, i % 2 == 0 ? C_Yellow : C_Orange, 0.9f * a);
            }
        }

        private void DrawImpact(PxPainter p, float age)
        {
            if (age < 0f || age > Duration - T_Hit) return;
            float cx = _hitX, cy = _hitY;
            float flash = PxStick.Hit(age, 0f, 0.015f, 0.085f);
            if (flash > 0.01f)
            {
                p.Glow(cx, cy, 36f * flash, C_Yellow, 0.72f * flash);
                PxStick.Burst(p, cx, cy, 30f * (0.45f + 0.55f * flash), 0.92f, 11, 0.42f, 0.3f, 71, 0.26f, C_Hot, 0.92f * flash);
                PxStick.Burst(p, cx, cy, 19f * (0.45f + 0.55f * flash), 0.92f, 9, 0.45f, -0.2f, 73, 0.22f, C_White, 0.98f * flash);
                PxStick.Rays(p, cx, cy, 8f, 34f * (0.5f + 0.5f * flash), 10, 0f, 6.283f, 75, C_Yellow, 0.72f * flash, 1f, 0.5f);
            }
            // 爆焰（与龙口同口径的红橙黄白四层不规则花瓣）
            float cloud = 1f - PxMath.Seg(age, 0.04f, 0.34f);
            if (cloud > 0.01f)
            {
                float gr = 0.55f + 0.45f * PxMath.OutCubic(PxMath.Seg(0f, 0.22f, age));
                for (int i = 0; i < 8; i++)
                {
                    float a = i * 0.785f + PxStick.HS(91, i) * 0.5f;
                    float rr = (10f + 7f * PxStick.HS(93, i)) * gr * (0.72f + 0.28f * cloud);
                    float px = cx + (float)Math.Cos(a) * rr * 0.82f;
                    float py = cy + (float)Math.Sin(a) * rr * 0.64f;
                    float r = rr * (0.72f + 0.35f * PxStick.HS(95, i));
                    p.Circle(px, py, r, C_Ink, 1f);
                    p.Circle(px - 0.4f, py - 0.5f, r * 0.86f, C_Red, 1f);
                    p.Circle(px - 0.8f, py - 1.0f, r * 0.62f, C_Orange, 1f);
                    p.Circle(px - 1.0f, py - 1.3f, r * 0.38f, C_Yellow, 1f);
                    if (r > 6f) p.Circle(px - 1.1f, py - 1.5f, r * 0.18f, C_Hot, 1f);
                }
                p.Circle(cx, cy, 11f * gr, C_Orange, 1f);
                p.Circle(cx - 0.6f, cy - 0.8f, 7f * gr, C_Yellow, 1f);
                p.Circle(cx - 0.8f, cy - 1.0f, 4f * gr, C_Hot, 1f);
                if (age < 0.10f) p.Circle(cx - 0.8f, cy - 1.0f, 2.4f * gr, C_White, 1f);
            }
            // 冲击波环
            float ring = 1f - PxMath.Seg(age, 0.02f, 0.32f);
            if (ring > 0.01f)
            {
                float rx = 8f + 30f * PxMath.OutQuad(1f - ring);
                PxStick.Ring(p, cx, cy + 2f, rx, rx * 0.45f, 2.2f, C_Hot, 0.82f * ring, 0.10f, age * 2f, 0);
                PxStick.Ring(p, cx, cy + 2f, rx * 0.72f, rx * 0.34f, 1.6f, C_Orange, 0.62f * ring, 0.08f, -age * 2f, 0);
            }
            PxStick.Sparks(p, cx, cy, T_Hit + age, T_Hit, 0.42f, 14, 0f, 6.283f, 40f, 120f, 110f, 97,
                new[] { C_Yellow, C_Orange, C_Hot, C_Red }, 1f, 1.5f, -1f);
            float sAge = age - 0.14f;
            if (sAge > 0f)
            {
                float sk = (1f - PxMath.Seg(sAge, 0.15f, 0.55f)) * 0.85f;
                if (sk > 0.02f)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        float ph = PxStick.HS(101, i) * 6.28f;
                        float rr = 6f + 5f * PxStick.HS(103, i);
                        float rise = 4f + sAge * (12f + 8f * PxStick.HS(105, i));
                        float px = cx + (float)Math.Cos(ph) * (4f + 12f * sAge) + sAge * 6f;
                        float py = cy - 2f - rise * 0.55f + (float)Math.Sin(ph) * 3f;
                        p.Disc(px, py, rr * (0.8f + 0.5f * sAge), i % 2 == 0 ? C_Smoke : C_Ash, 0.38f * sk);
                    }
                }
            }
            for (int i = 0; i < 7; i++)
            {
                float ph = PxStick.HS(111, i) * 6.28f;
                float sp = 8f + 10f * PxStick.HS(113, i);
                float ex = cx + (float)Math.Cos(ph) * sp * (0.4f + age * 1.5f) + (float)Math.Sin(age * 9f + i) * 1.6f;
                float ey = cy - 3f - (float)Math.Sin(ph) * sp * 0.4f - age * (10f + 8f * PxStick.HS(115, i));
                float a = (1f - PxMath.Seg(age, 0.25f, 0.68f)) * (0.55f + 0.45f * (float)Math.Sin(age * 22f + i * 1.7f));
                if (a > 0.03f)
                {
                    p.Glow(ex, ey, 2.6f, C_Orange, 0.35f * a);
                    p.Dot(ex, ey, i % 3 == 0 ? C_Yellow : C_Orange, 0.9f * a);
                }
            }
        }
    }
}