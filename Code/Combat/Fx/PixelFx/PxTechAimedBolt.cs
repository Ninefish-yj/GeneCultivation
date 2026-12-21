using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 通用「定向投射」像素特效（px-tech-aimed_bolt）：替所有母题为 Projectile 的通用配方技巧补上
    /// 「出手同帧发射 → 沿施法方向锁定目标飞行 → 命中帧才炸开」的逻辑（见 PxTechniqueDirection 自动登记表）。
    /// 画布原点 = 施法者脚下，x 正向 = 出手方向（向左由宿主镜像）；SetAim 每帧写回真实目标距离与高低差。
    /// 时间轴（1.05s / 30fps）：
    ///   0.00–0.10 手位聚焰（出掌/出手那一拍）；
    ///   0.06–0.36 火弹沿直线（微拱）飞向目标，带火尾拖带与碎火星；
    ///   0.36–0.72 命中：白闪锯齿爆 → 红橙黄爆焰 + 冲击波环 + 放射火星；
    ///   0.72–1.05 烟团与余烬收尾；无目标时在最大射程末端炸开，绝不半空自消散。
    /// </summary>
    public sealed class PxTechAimedBolt : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 320;
        public const int CanvasH = 180;
        public const float OriginX = 64f;
        public const float OriginY = 150f;
        public const float Duration = 1.05f;
        public const int Fps = 30;
        public const float HitTime = 0.36f;
        public const float MaxAimPx = 192f;
        public const float DefaultAimPx = 112f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-aimed_bolt", "定向投射·火弹", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        private static readonly uint C_Ink = PxColor.Hex("#2A0704");
        private static readonly uint C_Dark = PxColor.Hex("#A61B08");
        private static readonly uint C_Red = PxColor.Hex("#D9360E");
        private static readonly uint C_Orange = PxColor.Hex("#FF6A12");
        private static readonly uint C_Yellow = PxColor.Hex("#FFD93A");
        private static readonly uint C_Hot = PxColor.Hex("#FFF2A8");
        private static readonly uint C_White = PxColor.Hex("#FFFBE6");
        private static readonly uint C_Smoke = PxColor.Hex("#5C4034");
        private static readonly uint C_Ash = PxColor.Hex("#8A6046");
        private static readonly uint C_Char = PxColor.Hex("#2E160E");

        private const float T_Muzzle = 0.06f;
        private const float T_Hit = HitTime;

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;
        private float _hitX = DefaultAimPx, _hitY = -30f;

        public void SetAim(float pDistPx, float pDyPx, bool pHasTarget)
        {
            _aimX = PxMath.Clamp(pDistPx, 32f, MaxAimPx);
            _aimY = PxMath.Clamp(pDyPx, -48f, 48f);
            _hitX = _aimX;
            _hitY = -30f - _aimY;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        public void DrawBack(PxPainter p)
        {
            if (_t < T_Hit) return;
            float age = _t - T_Hit;
            float k = 1f - PxMath.Seg(age, 0.22f, Duration - T_Hit);
            if (k <= 0.01f) return;
            // 落点地面焦痕（放射焦纹 + 余火地光）
            p.Ellipse(_hitX, -1f, 16f * k + 4f, 3.0f, C_Char, 0.62f * k);
            for (int i = 0; i < 7; i++)
            {
                float a = i * 0.9f + PxStick.HS(41, i) * 0.5f;
                float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                p.Line(_hitX + c * 4f, -1f + s * 0.8f, _hitX + c * (12f + 8f * k), -1f + s * (2.4f + 1.2f * k), C_Dark, 0.7f * k);
            }
            p.Glow(_hitX, -2f, 16f * k, C_Orange, 0.30f * k);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t > Duration) return;
            DrawHandCharge(p, t);
            if (t < T_Hit) DrawFlight(p, t);
            else DrawImpact(p, t - T_Hit);
        }

        private void DrawHandCharge(PxPainter p, float t)
        {
            float k = 1f - PxMath.Seg(t, T_Muzzle + 0.02f, 0.20f);
            if (k <= 0.01f) return;
            float grow = PxMath.Seg(0f, T_Muzzle, t);
            float hx = 14f, hy = -36f;
            p.Glow(hx, hy, 10f + 8f * grow, C_Orange, 0.50f * k);
            p.Circle(hx, hy, 2.2f + 4.2f * grow, C_Red, k);
            p.Circle(hx, hy, 1.4f + 2.8f * grow, C_Orange, k);
            p.Circle(hx, hy, 0.8f + 1.8f * grow, C_Yellow, k);
            if (grow > 0.5f) p.Circle(hx, hy, 1.6f * grow, C_White, k);
            // 掌前小火星四溅
            PxStick.Sparks(p, hx + 2f, hy, t, 0.02f, 0.24f, 6, -0.9f, 0.9f, 16f, 40f, 40f, 13 + (int)(t * 10f), new[] { C_Yellow, C_Orange, C_Hot, C_Red }, 1f, 1.5f, 0f);
        }

        private void DrawFlight(PxPainter p, float t)
        {
            if (t < T_Muzzle) return;
            float u = PxMath.Clamp((t - T_Muzzle) / (T_Hit - T_Muzzle), 0f, 1f);
            float x0 = 18f, y0 = -36f;
            float hx = PxMath.Lerp(x0, _hitX, PxMath.OutQuad(u));
            float hy = PxMath.Lerp(y0, _hitY, u) - 6f * (float)Math.Sin(Math.PI * u);

            // 拖尾（火尾沿飞行方向拉长，越靠尾越暗越细）
            const int N = 9;
            for (int i = N; i >= 1; i--)
            {
                float uu = PxMath.Clamp(u - i * 0.035f, 0f, 1f);
                float tx = PxMath.Lerp(x0, _hitX, PxMath.OutQuad(uu));
                float ty = PxMath.Lerp(y0, _hitY, uu) - 6f * (float)Math.Sin(Math.PI * uu);
                float k = 1f - i / (float)(N + 1);
                float r = 1.0f + 5.4f * k;
                p.Line(tx, ty, tx - 3f * k, ty + 1.2f * k, C_Dark, 0.80f * k);
                p.Glow(tx, ty, r + 3f, C_Orange, 0.30f * k);
                p.Circle(tx, ty, r, i < 4 ? C_Orange : C_Red, 0.95f * k);
                if (i < 3) p.Circle(tx, ty - 0.6f, r * 0.5f, C_Yellow, 0.90f * k);
            }
            // 速度线（沿飞行方向，强化直线不绕圈）
            float dx = _hitX - x0, dy = _hitY - y0;
            float dl = (float)Math.Sqrt(dx * dx + dy * dy);
            if (dl > 1f)
            {
                float nx = -dy / dl, ny = dx / dl;
                for (int i = 0; i < 6; i++)
                {
                    float off = (PxStick.H(i, 211) - 0.5f) * 20f;
                    float ln = 18f + 18f * PxStick.H(i, 223);
                    float bx = hx - dx / dl * (16f + 22f * PxStick.H(i, 227)) + nx * off;
                    float by = hy - dy / dl * (16f + 22f * PxStick.H(i, 227)) + ny * off;
                    p.Line(bx, by, bx - dx / dl * ln, by - dy / dl * ln, i % 2 == 0 ? C_Yellow : C_Amber(), 0.55f);
                }
            }
            // 火弹核心：墨红描边 → 深红 → 橙 → 黄 → 白热芯
            p.Glow(hx, hy, 18f, C_Orange, 0.55f);
            p.Circle(hx, hy, 8.6f, C_Ink, 0.95f);
            p.Circle(hx, hy, 7.2f, C_Dark, 1f);
            p.Circle(hx, hy, 5.8f, C_Red, 1f);
            p.Circle(hx - 0.6f, hy - 0.8f, 4.4f, C_Orange, 1f);
            p.Circle(hx - 0.9f, hy - 1.1f, 2.9f, C_Yellow, 1f);
            p.Circle(hx - 1.0f, hy - 1.2f, 1.6f, C_Hot, 1f);
            p.Circle(hx - 1.0f, hy - 1.2f, 0.9f, C_White, 1f);
            // 绕弹火星（沿轨迹甩出的碎火星）
            PxStick.Sparks(p, hx - dx / Math.Max(1f, dl) * 10f, hy - dy / Math.Max(1f, dl) * 10f, t, 0.02f, 0.24f,
                5, -0.8f, 0.8f, 14f, 44f, 60f, 41 + (int)(t * 30f), new[] { C_Yellow, C_Orange, C_Hot, C_Red }, 1f, 1.4f, 0f);
        }

        private static uint C_Amber() { return PxColor.Hex("#FFA326"); }

        private void DrawImpact(PxPainter p, float age)
        {
            if (age < 0f || age > Duration - T_Hit) return;
            float fade = 1f - PxMath.Seg(age, 0.42f, Duration - T_Hit);
            float cx = _hitX, cy = _hitY;

            // 0.00–0.10 白闪 + 锯齿爆 + 冲击波
            float flash = PxStick.Hit(age, 0f, 0.015f, 0.085f);
            if (flash > 0.01f)
            {
                p.Glow(cx, cy, 36f * flash, C_Yellow, 0.70f * flash);
                PxStick.Burst(p, cx, cy, 30f * (0.45f + 0.55f * flash), 0.92f, 11, 0.42f, 0.3f, 71, 0.26f, C_Hot, 0.92f * flash);
                PxStick.Burst(p, cx, cy, 19f * (0.45f + 0.55f * flash), 0.92f, 9, 0.45f, -0.2f, 73, 0.22f, C_White, 0.98f * flash);
                PxStick.Rays(p, cx, cy, 8f, 34f * (0.5f + 0.5f * flash), 10, 0f, 6.283f, 75, C_Yellow, 0.72f * flash, 1f, 0.5f);
            }
            // 爆焰云（红橙黄白四层，不规则 6~8 瓣，0.04–0.30s）
            float cloud = 1f - PxMath.Seg(age, 0.04f, 0.32f);
            if (cloud > 0.01f)
            {
                float gr = 0.55f + 0.45f * PxMath.OutCubic(PxMath.Seg(0f, 0.22f, age));
                for (int i = 0; i < 8; i++)
                {
                    float a = i * 0.785f + PxStick.HS(91, i) * 0.5f;
                    float rr = (10f + 7f * PxStick.HS(93, i)) * gr * (0.72f + 0.28f * cloud);
                    float px = cx + (float)Math.Cos(a) * rr * 0.80f;
                    float py = cy + (float)Math.Sin(a) * rr * 0.62f;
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
            // 冲击波环（快速外扩变薄）
            float ring = 1f - PxMath.Seg(age, 0.02f, 0.30f);
            if (ring > 0.01f)
            {
                float rx = 8f + 30f * PxMath.OutQuad(1f - ring);
                PxStick.Ring(p, cx, cy + 2f, rx, rx * 0.45f, 2.2f, C_Hot, 0.82f * ring, 0.10f, age * 2f, 0);
                PxStick.Ring(p, cx, cy + 2f, rx * 0.72f, rx * 0.34f, 1.6f, C_Orange, 0.62f * ring, 0.08f, -age * 2f, 0);
            }
            // 火星碎屑
            PxStick.Sparks(p, cx, cy, T_Hit + age, T_Hit, 0.42f, 14, 0f, 6.283f, 40f, 120f, 110f, 97,
                new[] { C_Yellow, C_Orange, C_Hot, C_Red }, 1f, 1.5f, -1f);
            // 烟团与余烬（0.14s 后）
            float sAge = age - 0.14f;
            if (sAge > 0f)
            {
                float sk = (1f - PxMath.Seg(sAge, 0.15f, 0.58f)) * 0.85f;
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
            // 余烬光点（持续到结束）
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
            if (fade <= 0f) return;
        }
    }
}