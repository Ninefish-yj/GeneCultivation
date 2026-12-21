using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭爆·踩裂（tq_tanbao_cai）：sprite_086「炭爆」普攻起手 · ⑤/踢踩类「下踏震地」肢体驱动样板。
    /// 四肢发劲点 = 脚底：提膝蓄势(0–0.14) → 跺地下踏发力帧(0.16，脚下火星/地裂环同帧炸开) →
    /// 贴地冲击波沿地面直冲目标(0.18–0.42) → 命中帧在目标脚下炸裂(0.42，炭火爆炸 + 冲击环 + 碎石火星) → 余烟收尾。
    /// 画布原点 = 施法者脚下，x 正向 = 冲击方向（向左由宿主镜像）；无目标时冲满 MaxAimPx 末端炸开；
    /// 伤害结算延迟到 HitTime，与命中爆焰同拍。
    /// （旧程序图元低档回退版，仅在 .pxb 手绘帧书缺失时启用；新默认版见同名主类。）
    /// </summary>
    public sealed class PxTechTanbaoCaiLegacy : IPxEffect, IPxAimEffect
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
            "px-tech-tanbao_cai", "炭爆·踩裂", CanvasW, CanvasH,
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

        private const float T_Stomp = 0.16f;
        private const float T_Shock = 0.18f;
        private const float T_Hit = HitTime;

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;
        private float _hitX = DefaultAimPx, _hitY = -26f;

        public void SetAim(float pDistPx, float pDyPx, bool pHasTarget)
        {
            _aimX = PxMath.Clamp(pDistPx, 32f, MaxAimPx);
            _aimY = PxMath.Clamp(pDyPx, -48f, 48f);
            _hitX = _aimX;
            _hitY = -26f - _aimY;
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
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            // 施法者脚下地裂 + 蓄势阵纹（踩下后持续整个收势段）
            if (t > T_Stomp - 0.02f)
            {
                float k = 1f - PxMath.Seg(t, 0.80f, Duration - 0.10f);
                if (k > 0.01f)
                {
                    p.Ellipse(0f, -1f, 13f * k + 3f, 2.6f, C_Char, 0.70f * k);
                    for (int i = 0; i < 7; i++)
                    {
                        float a = i * 0.9f + PxStick.HS(5, i) * 0.4f;
                        float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                        p.Line(c * 3f, -1f + s * 0.6f, c * (9f + 8f * k), -1f + s * (2.2f + 1.2f * k), C_Dark, 0.72f * k);
                    }
                }
            }
            if (t < 0.02f || t > T_Stomp + 0.08f) { if (t < T_Hit) return; }
            if (t < T_Hit + 0.01f && t < T_Stomp + 0.08f)
            {
                float g = PxMath.Seg(0.02f, T_Stomp, t) * (1f - PxMath.Seg(T_Stomp, T_Stomp + 0.08f, t));
                if (g > 0.02f)
                {
                    p.Glow(0f, -3f, 16f * g + 4f, C_Orange, 0.40f * g);
                    PxArtBrush.GroundArray(p, 0f, 0f, 24f + 10f * g, 6.2f + 2.4f * g, 12, t * 2.2f, C_Orange, C_Yellow, 1.4f, 0.72f * g);
                }
            }
            // 冲击路径上的贴地焦痕（0.20 之后）
            if (t > T_Shock)
            {
                float u = PxMath.Clamp((t - T_Shock) / (T_Hit - T_Shock), 0f, 1f);
                float reach = PxMath.Lerp(4f, _hitX, PxMath.InOutQuad(u));
                float k = 1f - PxMath.Seg(t, T_Hit + 0.10f, Duration - 0.10f);
                p.Ellipse(reach * 0.5f, -1f, reach * 0.5f + 4f, 2.4f, C_Char, 0.42f * k);
                p.Glow(reach * 0.5f, -1.5f, Math.Min(40f, reach * 0.32f), C_Dark, 0.22f * k);
            }
            if (t < T_Hit) return;
            float age = t - T_Hit;
            float hk = 1f - PxMath.Seg(age, 0.26f, Duration - T_Hit);
            if (hk <= 0.01f) return;
            // 命中点焦坑 + 放射裂纹
            p.Ellipse(_hitX, -1f, 19f * hk + 5f, 3.4f, C_Char, 0.72f * hk);
            for (int i = 0; i < 9; i++)
            {
                float a = i * 0.7f + PxStick.HS(41, i) * 0.35f;
                float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                p.Line(_hitX + c * 4f, -1f + s * 0.7f, _hitX + c * (14f + 12f * hk), -1f + s * (3f + 1.8f * hk), C_Dark, 0.78f * hk);
            }
            p.Glow(_hitX, -2f, 18f * hk, C_Orange, 0.32f * hk);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t > Duration) return;
            DrawChargeAndStomp(p, t);
            if (t >= T_Shock && t < T_Hit) DrawShock(p, t);
            if (t >= T_Hit) DrawImpact(p, t - T_Hit);
        }

        private void DrawChargeAndStomp(PxPainter p, float t)
        {
            if (t > T_Stomp + 0.10f) return;
            // 0–0.14 提膝蓄势：脚底聚火星、余火向脚心收拢
            float up = PxMath.Seg(0f, T_Stomp, t);
            float k = 1f - PxMath.Seg(t, T_Stomp + 0.02f, T_Stomp + 0.10f);
            if (t < T_Stomp)
            {
                float grow = PxMath.Seg(0f, T_Stomp - 0.02f, t);
                p.Glow(2f, -3f, 9f + 8f * grow, C_Orange, 0.48f * k);
                p.Circle(2f, -3f, 2f + 4f * grow, C_Red, k);
                p.Circle(2f, -3.4f, 1.4f + 2.6f * grow, C_Orange, k);
                p.Circle(2f, -3.8f, 0.8f + 1.6f * grow, C_Yellow, k);
                if (grow > 0.5f) p.Circle(2f, -4.0f, 1.4f * grow, C_Hot, k);
                // 抬起的脚位余火（脚位随抬膝上移，发力帧砸回地面）
                float footY = -3f - 14f * (float)Math.Sin(Math.PI * PxMath.Clamp(up * 1.05f, 0f, 1f));
                p.Circle(4f, footY - 1f, 3.2f, C_Ink, 0.9f * k);
                p.Circle(4f, footY - 1f, 2.4f, C_Dark, k);
                p.Circle(4f, footY - 1.4f, 1.4f, C_Orange, k);
                for (int i = 0; i < 5; i++)
                {
                    float ph = PxStick.HS(11, i) * 6.28f + t * 5f;
                    float rr = 16f + 7f * PxStick.HS(13, i);
                    float fx = 3f + (float)Math.Cos(ph) * rr * 0.72f;
                    float fy = -4f + (float)Math.Sin(ph) * rr * 0.42f;
                    p.Line(fx, fy, PxMath.Lerp(fx, 2f, 0.55f), PxMath.Lerp(fy, -4f, 0.55f), i % 2 == 0 ? C_Orange : C_Dark, 0.55f * k * grow);
                }
            }
            // 跺地发力帧：脚底白闪 + 环形地裂冲击
            float flash = PxStick.Hit(t, T_Stomp - 0.01f, 0.012f, 0.075f);
            if (flash > 0.01f)
            {
                p.Glow(2f, -4f, 20f * flash, C_Hot, 0.82f * flash);
                PxStick.Burst(p, 2f, -3f, 22f * (0.45f + 0.55f * flash), 0.42f, 10, 0.45f, 0.2f, 53, 0.24f, C_White, 0.95f * flash);
                PxStick.Rays(p, 2f, -3f, 3f, 24f * (0.5f + 0.5f * flash), 10, -3.14f, 0f, 57, C_Yellow, 0.72f * flash, 1f, 0.35f);
                PxStick.Ring(p, 2f, -1f, 10f + 18f * (1f - flash), 4.2f, 2.2f, C_Hot, 0.82f * flash, 0.12f, 0f, 0);
            }
        }

        private void DrawShock(PxPainter p, float t)
        {
            float u = PxMath.Clamp((t - T_Shock) / (T_Hit - T_Shock), 0f, 1f);
            float x = PxMath.Lerp(4f, _hitX, PxMath.InOutQuad(u));
            float y = -4f;
            // 贴地冲击浪：前沿楔形火浪 + 后方被犁开的贴地焰带
            for (int i = (int)Math.Max(0f, x - 34f); i <= (int)x; i += 2)
            {
                float s = PxMath.Clamp((i - (x - 34f)) / 34f, 0f, 1f);
                float h = 2.5f + 7.5f * s * s;
                p.Line(i, y + 2f, i + 2f, y + 2f - 1.2f, C_Ink, 0.85f);
                p.Line(i, y, i + 2f, y - h * 0.55f, C_Dark, 0.92f);
                p.Line(i, y, i + 2f, y - h * 0.34f, C_Orange, 0.95f);
                if (s > 0.35f) p.Line(i, y - 0.6f, i + 2f, y - h * 0.18f, C_Yellow, 0.88f);
            }
            // 前沿火楔（抬头向前扑的焰头）
            float wob = (float)Math.Sin(t * 40f);
            p.Glow(x, y - 6f - 2f * wob, 13f, C_Orange, 0.52f);
            Poly1(p, new float[] { x - 12f, y + 1f, x - 6f, y - 7f, x, y - 15f - 2.2f * wob, x + 6f, y - 6f, x + 9f, y + 1f }, C_Ink, 0.92f);
            Poly1(p, new float[] { x - 9f, y + 1f, x - 4f, y - 6f, x, y - 11.5f - 1.6f * wob, x + 4f, y - 5f, x + 6f, y + 1f }, C_Red, 0.98f);
            Poly1(p, new float[] { x - 6f, y + 1f, x - 2f, y - 5f, x, y - 8f - wob, x + 2.4f, y - 4f, x + 3.4f, y + 1f }, C_Orange, 1f);
            Poly1(p, new float[] { x - 3f, y + 1f, x, y - 4.6f - 0.6f * wob, x + 1.8f, y + 1f }, C_Yellow, 1f);
            if (x == _hitX || u > 0.92f) p.Circle(x, y - 3f, 2.2f, C_Hot, 0.95f);
            // 焰头向后甩出的碎火星
            for (int i = 0; i < 8; i++)
            {
                float age = Frac(t * (2.2f + PxStick.H(i, 71)) + PxStick.H(i, 73));
                float sx = x - 4f - age * (12f + 16f * PxStick.H(i, 79));
                float sy = y - 2f - age * (10f + 14f * PxStick.H(i, 81)) + age * age * 34f;
                float a = (1f - age) * (0.5f + 0.5f * PxStick.H(i, 83));
                if (a > 0.05f) p.Dot(sx, sy, i % 2 == 0 ? C_Yellow : C_Orange, 0.9f * a);
            }
        }

        private void DrawImpact(PxPainter p, float age)
        {
            if (age < 0f || age > Duration - T_Hit) return;
            float cx = _hitX, cy = _hitY;
            float flash = PxStick.Hit(age, 0f, 0.015f, 0.09f);
            if (flash > 0.01f)
            {
                p.Glow(cx, cy, 38f * flash, C_Yellow, 0.75f * flash);
                PxStick.Burst(p, cx, cy, 32f * (0.45f + 0.55f * flash), 0.78f, 12, 0.42f, 0.28f, 71, 0.28f, C_Hot, 0.92f * flash);
                PxStick.Burst(p, cx, cy, 20f * (0.45f + 0.55f * flash), 0.78f, 10, 0.45f, -0.22f, 73, 0.24f, C_White, 0.98f * flash);
                PxStick.Rays(p, cx, cy, 8f, 36f * (0.5f + 0.5f * flash), 12, 0f, 6.283f, 75, C_Yellow, 0.72f * flash, 0.72f, 0.5f);
            }
            // 炭火爆焰：中心亮核 + 向上/四周翻涌的不规则火团（红橙黄白四层）
            float cloud = 1f - PxMath.Seg(age, 0.04f, 0.36f);
            if (cloud > 0.01f)
            {
                float gr = 0.55f + 0.45f * PxMath.OutCubic(PxMath.Seg(0f, 0.22f, age));
                for (int i = 0; i < 9; i++)
                {
                    float a = -2.85f + i * 0.72f + PxStick.HS(91, i) * 0.35f;
                    float rr = (10f + 8f * PxStick.HS(93, i)) * gr * (0.72f + 0.28f * cloud);
                    float px = cx + (float)Math.Cos(a) * rr * 0.88f;
                    float py = cy + 4f + (float)Math.Sin(a) * rr * 0.70f;
                    float r = rr * (0.70f + 0.36f * PxStick.HS(95, i));
                    p.Circle(px, py, r, C_Ink, 1f);
                    p.Circle(px - 0.4f, py - 0.5f, r * 0.86f, C_Red, 1f);
                    p.Circle(px - 0.8f, py - 1.0f, r * 0.62f, C_Orange, 1f);
                    p.Circle(px - 1.0f, py - 1.3f, r * 0.38f, C_Yellow, 1f);
                    if (r > 6f) p.Circle(px - 1.1f, py - 1.5f, r * 0.18f, C_Hot, 1f);
                }
                p.Circle(cx, cy + 3f, 12f * gr, C_Orange, 1f);
                p.Circle(cx - 0.6f, cy + 2.2f, 8f * gr, C_Yellow, 1f);
                p.Circle(cx - 0.8f, cy + 2.0f, 4.4f * gr, C_Hot, 1f);
                if (age < 0.10f) p.Circle(cx - 0.8f, cy + 2.0f, 2.6f * gr, C_White, 1f);
            }
            // 贴地冲击环（沿地面双向扩散）
            float ring = 1f - PxMath.Seg(age, 0.02f, 0.34f);
            if (ring > 0.01f)
            {
                float rx = 10f + 32f * PxMath.OutQuad(1f - ring);
                PxStick.Ring(p, cx, -1f, rx, rx * 0.30f, 2.4f, C_Hot, 0.82f * ring, 0.10f, age * 2f, 0);
                PxStick.Ring(p, cx, -1f, rx * 0.70f, rx * 0.22f, 1.8f, C_Orange, 0.62f * ring, 0.08f, -age * 2f, 0);
            }
            // 被炸起的炭块碎屑（抛物线，落回画布内）
            float shardAge = age - 0.01f;
            if (shardAge > 0f && shardAge < 0.50f)
            {
                for (int i = 0; i < 10; i++)
                {
                    float ang = -2.75f + i * 0.61f + PxStick.HS(121, i) * 0.25f;
                    float v = 46f + 44f * PxStick.HS(123, i);
                    float vx = (float)Math.Cos(ang) * v, vy = (float)Math.Sin(ang) * v;
                    float px = cx + vx * shardAge;
                    float py = cy + 2f + vy * shardAge + 100f * shardAge * shardAge;
                    float a = 1f - PxMath.Seg(shardAge, 0.32f, 0.50f);
                    if (py > 2f) { py = 2f; }
                    p.Circle(px, py, 1.8f + 1.0f * PxStick.HS(125, i), i % 3 == 0 ? C_Dark : C_Char, a);
                    if (i % 3 == 0) p.Dot(px - 0.4f, py - 0.6f, C_Orange, 0.9f * a);
                }
            }
            PxStick.Sparks(p, cx, cy + 3f, T_Hit + age, T_Hit, 0.44f, 16, -3.14f, 0f, 46f, 126f, 120f, 97,
                new[] { C_Yellow, C_Orange, C_Hot, C_Red }, 1f, 1.5f, -1f);
            // 烟团（贴地翻卷上升）与余烬
            float sAge = age - 0.14f;
            if (sAge > 0f)
            {
                float sk = (1f - PxMath.Seg(sAge, 0.15f, 0.62f)) * 0.88f;
                if (sk > 0.02f)
                {
                    for (int i = 0; i < 7; i++)
                    {
                        float ph = PxStick.HS(101, i) * 6.28f;
                        float rr = 6f + 5f * PxStick.HS(103, i);
                        float rise = 3f + sAge * (11f + 8f * PxStick.HS(105, i));
                        float px = cx + (float)Math.Cos(ph) * (5f + 15f * sAge);
                        float py = cy + 3f - rise * 0.55f + (float)Math.Sin(ph) * 2.5f;
                        p.Disc(px, py, rr * (0.8f + 0.5f * sAge), i % 2 == 0 ? C_Smoke : C_Ash, 0.40f * sk);
                    }
                }
            }
            for (int i = 0; i < 8; i++)
            {
                float ph = PxStick.HS(111, i) * 6.28f;
                float sp = 8f + 11f * PxStick.HS(113, i);
                float ex = cx + (float)Math.Cos(ph) * sp * (0.4f + age * 1.5f) + (float)Math.Sin(age * 9f + i) * 1.6f;
                float ey = cy + 2f - (float)Math.Sin(ph) * sp * 0.3f - age * (10f + 8f * PxStick.HS(115, i));
                float a = (1f - PxMath.Seg(age, 0.26f, 0.72f)) * (0.55f + 0.45f * (float)Math.Sin(age * 22f + i * 1.7f));
                if (a > 0.03f)
                {
                    p.Glow(ex, ey, 2.6f, C_Orange, 0.35f * a);
                    p.Dot(ex, ey, i % 3 == 0 ? C_Yellow : C_Orange, 0.9f * a);
                }
            }
        }
    }
}