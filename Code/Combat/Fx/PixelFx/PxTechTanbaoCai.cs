using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭爆·踩裂（tq_tanbao_cai）：⑤「后退半步一脚踩向闷到极处的炭块，热气轰然炸开，近者先被震得耳膜一紧」。
    /// 自绘重做（暗炭系 8 阶，480×270 / 1.6s / 30fps / 定向 IPxAimEffect，命中=跺脚帧 f5）。
    /// 分镜：脚底一块闷炭闷得缝里透红（前 5 帧蓄势发亮，带火星上飘）→ 踩碎：炭块裂开、原地焰柱成扇炸开
    /// （十二根火舌 + 实心热核 + 两道贴地热浪环 + 七条锯齿地裂 + 抛飞的烧红碎炭 + 扬尘）→ 热浪沿地推到落点
    /// 再炸起第二团小焰柱 → 余烬明灭、裂缝渐暗、尘烟升起收尾。全程实心绘制，不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechTanbaoCai : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 1.6f;
        public const int Fps = 30;
        public const float HitTime = 5f / 30f;         // 0.1667s 跺脚踩碎炭块 = 热气炸开帧（伤害结算）
        public const float LaunchTime = 5f / 30f;
        public const float MaxAimPx = 224f;
        public const float DefaultAimPx = 150f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanbao_cai", "炭爆·踩裂", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        // 暗炭 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#321308");
        private static readonly uint C2 = PxColor.Hex("#4B1C0A");
        private static readonly uint C3 = PxColor.Hex("#853310");
        private static readonly uint C4 = PxColor.Hex("#BA4C17");
        private static readonly uint C5 = PxColor.Hex("#DE5E1C");
        private static readonly uint C6 = PxColor.Hex("#F1B384");
        private static readonly uint C7 = PxColor.Hex("#F8DBC2");
        private static readonly uint[] Spark = { PxColor.Hex("#F8DBC2"), PxColor.Hex("#F1B384"), PxColor.Hex("#DE5E1C"), PxColor.Hex("#BA4C17") };

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;

        public void SetAim(float pDistPx, float pDyPx, bool pHasTarget)
        {
            _aimX = PxMath.Clamp(pDistPx, 40f, MaxAimPx);
            _aimY = PxMath.Clamp(pDyPx, -48f, 48f);
        }

        public void Update(float dt) { _t += dt; if (_t > Duration + 0.05f) _t = Duration + 0.05f; }

        private float AimX { get { return _aimX; } }
        private float AimY { get { return -_aimY; } }
        /// <summary>热浪沿地推到落点的延迟（越远越晚）。</summary>
        private float Arrive { get { return 0.07f + _aimX / 1500f; } }

        // ======================= 背层：脚底炭块（未踩/踩碎）与地面焦痕 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float fade = 1f - PxMath.Smooth(Duration - 0.35f, Duration, t);
            if (t < HitTime)
            {
                // 闷到极处的炭块：暗块 + 缝里透红（越近跺脚越亮）
                float hotK = 0.22f + 0.78f * PxMath.Seg(t, 0f, HitTime);
                hotK *= 0.86f + 0.14f * (float)Math.Sin(t * 46f);
                p.Glow(0f, -8f, 22f, C4, 0.24f * hotK);
                DrawSlab(p, 0f, 0f, hotK);
                return;
            }
            float age = t - HitTime;
            // 脚底焦痕 + 压裂的地面弧坑（铺放宽一点，冷却收得慢，尾段仍留一层暗炭铺面）
            PxCharBrush.Patch(p, 0f, 1f, 42f + 12f * PxMath.Seg(age, 0f, 0.3f), 10f, 411, C1, C0, C3,
                0.42f * (1f - PxMath.Seg(age, 0.45f, 1.50f)));
            // 踩碎的炭块残块（散落在脚边）
            DrawRubble(p, t, fade);
            // 落点焦痕
            float agT = age - Arrive;
            if (agT > 0f)
            {
                PxCharBrush.Patch(p, AimX, AimY + 1f, 26f + 10f * PxMath.Seg(agT, 0f, 0.25f), 7.5f, 417, C1, C0, C3,
                    0.38f * (1f - PxMath.Seg(agT, 0.35f, 1.30f)));
            }
        }

        /// <summary>整块闷炭：暗描边块 + 炭面 + 顶棱亮边 + 三道透红裂口。</summary>
        private static void DrawSlab(PxPainter p, float cx, float cy, float hotK)
        {
            float[][] outer =
            {
                new[] { cx - 19f, cy - 9f }, new[] { cx - 12f, cy - 17f }, new[] { cx + 10f, cy - 18f },
                new[] { cx + 19f, cy - 10f }, new[] { cx + 17f, cy - 2f }, new[] { cx + 7f, cy + 1.5f },
                new[] { cx - 9f, cy + 1.5f }, new[] { cx - 18f, cy - 3f }
            };
            float[][] face =
            {
                new[] { cx - 16f, cy - 9f }, new[] { cx - 10f, cy - 15f }, new[] { cx + 9f, cy - 16f },
                new[] { cx + 16f, cy - 10f }, new[] { cx + 14f, cy - 3f }, new[] { cx + 6f, cy + 0.5f },
                new[] { cx - 8f, cy + 0.5f }, new[] { cx - 15f, cy - 3f }
            };
            p.Poly(outer, C0, 1f);
            p.Poly(face, C1, 1f);
            // 顶面受光棱（炭面两段）
            var top = new[]
            {
                new[] { cx - 12f, cy - 13f }, new[] { cx + 9f, cy - 14f },
                new[] { cx + 12f, cy - 10f }, new[] { cx - 9f, cy - 9.5f }
            };
            p.Poly(top, C2, 1f);
            p.Line(cx - 11f, cy - 13.5f, cx + 8f, cy - 14.5f, C3, 1f);
            p.Line(cx - 11f, cy - 12.5f, cx - 2f, cy - 13f, C4, 1f);
            // 三道透红裂口（随 hotK 变亮）
            uint seam = hotK > 0.86f ? C6 : hotK > 0.62f ? C5 : hotK > 0.38f ? C4 : C3;
            uint seamHi = hotK > 0.8f ? C7 : hotK > 0.5f ? C5 : C4;
            p.Line(cx - 2f, cy - 10f, cx - 10f, cy - 6f, seam, 1f);
            p.Line(cx - 2f, cy - 10f, cx + 4f, cy - 13f, seam, 1f);
            p.Line(cx - 2f, cy - 10f, cx + 8f, cy - 5f, seam, 1f);
            p.Dot(cx - 2f, cy - 10f, seamHi, 1f);
            p.Dot(cx - 7f, cy - 8f, seamHi, 1f);
            p.Dot(cx + 5f, cy - 6f, seamHi, 1f);
        }

        /// <summary>踩碎后的炭块残块：四块分开的棱角小块，表面还留余热。</summary>
        private static void DrawRubble(PxPainter p, float t, float fade)
        {
            float cool = 1f - PxMath.Seg(t, 0.5f, 1.35f);
            float[][] pos =
            {
                new[] { -13f, -4f, 4.6f }, new[] { 11f, -6f, 4.2f }, new[] { -3f, -1f, 3.6f }, new[] { 17f, -2f, 3.0f }
            };
            for (int i = 0; i < pos.Length; i++)
            {
                float cx = pos[i][0], cy = pos[i][1], s = pos[i][2];
                var q = new[]
                {
                    new[] { cx - s, cy - s * 0.35f }, new[] { cx - s * 0.2f, cy - s * 0.75f },
                    new[] { cx + s, cy - s * 0.25f }, new[] { cx + s * 0.6f, cy + s * 0.45f },
                    new[] { cx - s * 0.5f, cy + s * 0.5f }
                };
                p.Poly(q, C0, 1f);
                var qin = new[]
                {
                    new[] { cx - s * 0.76f, cy - s * 0.28f }, new[] { cx - s * 0.15f, cy - s * 0.58f },
                    new[] { cx + s * 0.74f, cy - s * 0.18f }, new[] { cx + s * 0.42f, cy + s * 0.28f },
                    new[] { cx - s * 0.38f, cy + s * 0.32f }
                };
                p.Poly(qin, C1, 1f);
                p.Line(cx - s * 0.5f, cy - s * 0.32f, cx + s * 0.4f, cy - s * 0.3f, C2, 1f);
                if (cool > 0.05f)
                {
                    uint hc = cool > 0.6f ? C5 : C4;
                    p.Dot(cx - s * 0.1f, cy - s * 0.12f, hc, 1f);
                    p.Dot(cx + s * 0.25f, cy + s * 0.08f, C3, 1f);
                }
            }
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;

            if (t < HitTime)
            {
                // 蓄势：炭缝里冒起的热汽与飞出的火星 + 临近跺脚时缝里先窜小火舌
                float hotK = PxMath.Seg(t, 0f, HitTime);
                for (int i = 0; i < 3; i++)
                {
                    float h = (4f + 9f * hotK) * (i == 1 ? 1.2f : 0.8f);
                    PxTechFamKit.SolidFlame(p, -4f + i * 4f, -11f, h, 5.0f, (i - 1) * 1.4f, 1.0f, t, 51 + i, C3, C5, C6, 1f);
                }
                PxStick.Sparks(p, 0f, -12f, t, 0.02f, 0.24f, 5, -1.9f, -1.1f, 26f, 54f, 30f, 53, Spark, 1f, 1.2f, 0f);
                return;
            }

            float age = t - HitTime;
            float fade = 1f - PxMath.Smooth(Duration - 0.35f, Duration, t);

            // 1) 原地焰柱炸开
            BurstAt(p, 0f, -2f, age, 1f, 61, t, HitTime, fade);
            // 2) 沿地推到落点的热浪前锋（贴地弧带一路外扩，直到落点）
            DrawShockFront(p, age);
            // 3) 落点第二团小焰柱
            float agT = age - Arrive;
            if (agT > 0f)
            {
                BurstAt(p, AimX, AimY - 2f, agT, 0.72f, 97, t, HitTime + Arrive, fade);
            }
            // 4) 尾段：两处余烬明灭 + 尘烟轻起
            if (age > 0.45f)
            {
                float q = PxMath.Seg(age, 0.45f, Duration - HitTime);
                float k = 1f - q;
                for (int i = 0; i < 10; i++)
                {
                    float a = i * 0.628f + 0.4f;
                    float rr = 8f + 30f * (i / 9f);
                    float tw = 0.55f + 0.45f * (float)Math.Sin(age * 11f + i * 1.7f);
                    uint c = i % 2 == 0 ? C5 : C4;
                    if (tw > 0.72f) p.Dot((float)Math.Cos(a) * rr, -1f + (float)Math.Sin(a) * rr * 0.3f, c, 1f);
                    if (tw > 0.66f && k > 0.15f) p.Dot(AimX + (float)Math.Cos(a) * rr * 0.7f, AimY - 1f + (float)Math.Sin(a) * rr * 0.28f, c, 1f);
                }
                // 尾段贴地散炭：焦床两侧外缘各铺一排暗炭残点，稳住尾段铺面
                for (int i = 0; i < 14; i++)
                {
                    float side = i % 2 == 0 ? -1f : 1f;
                    float sx = side * (46f + 9f * PxStick.H(411, i, 98));
                    float sy = 0.6f - 1.2f * PxStick.H(411, i, 97);
                    p.Circle(sx, sy, 1.8f, i % 2 == 0 ? C2 : C3, 1f);
                }
                // 尘烟：实心降阶烟团（不用 PxArtBrush.Smoke 的 alpha 网点），随时间缩团、逐节上浮散尽
                if (k > 0.10f)
                {
                    float rise = 14f * q;
                    float grow = 1f - 0.55f * q;
                    for (int i = 0; i < 4; i++)
                    {
                        float xx = -12f + i * 6f;
                        float yy = -10f - rise * (0.7f + 0.15f * i);
                        float rr = (7f - i * 1.3f) * grow;
                        if (rr < 1.2f) continue;
                        p.Circle(xx, yy, rr + 1.2f, C1, 1f);
                        p.Circle(xx, yy, rr, C2, 1f);
                        p.Circle(xx - rr * 0.15f, yy - rr * 0.2f, rr * 0.5f, C3, 1f);
                    }
                    for (int i = 0; i < 3; i++)
                    {
                        float xx = AimX - 7f + i * 5f;
                        float yy = AimY - 8f - rise * (0.65f + 0.2f * i);
                        float rr = (6f - i * 1.4f) * grow * 0.9f;
                        if (rr < 1.2f) continue;
                        p.Circle(xx, yy, rr + 1.1f, C1, 1f);
                        p.Circle(xx, yy, rr, C2, 1f);
                        p.Circle(xx - rr * 0.15f, yy - rr * 0.2f, rr * 0.45f, C3, 1f);
                    }
                }
            }
        }

        /// <summary>贴地热浪前锋：两道低低的暖弧带贴着地面从脚底一路推到落点（每道只在很小范围内画，不出画幅）。</summary>
        private void DrawShockFront(PxPainter p, float age)
        {
            for (int j = 0; j < 2; j++)
            {
                float dur = 0.22f + _aimX / 1100f;
                float q = PxMath.Seg(age, 0.02f + 0.06f * j, 0.02f + 0.06f * j + dur);
                if (q <= 0f || q >= 1f) continue;
                float fx = 10f + (_aimX - 8f) * PxMath.OutQuad(q);
                float fade = 1f - PxMath.Seg(q, 0.82f, 1f);
                uint mid = q < 0.5f ? C5 : C4;
                uint hot = q < 0.5f ? C6 : C5;
                // 贴着地面的小弧带（前沿）
                PxTechFamKit.GroundBand(p, fx, 0f, 11f, 3.4f, 0.66f, C2, mid, hot, 1f);
                // 前沿上被带起的三根矮火舌 + 往前甩的两粒火星
                for (int k = 0; k < 3; k++)
                {
                    float h = (7f + 5f * PxStick.H(71 + j, k, 3)) * fade;
                    if (h < 1.6f) continue;
                    PxTechFamKit.SolidFlame(p, fx + (k - 1) * 4.5f, -1f, h, 5.0f, 4.5f * fade, 0.9f, age * 30f + k, 300 + j * 10 + k, C3, C5, C6, 1f);
                }
                p.Dot(fx + 10f + 3f * fade, -2f, C5, 1f);
                p.Dot(fx + 14f + 4f * fade, -1f, C4, 1f);
            }
        }

        /// <summary>一团炸开的热浪焰柱：(cx,cy) 中心，sc 缩放，age 距起爆时间。</summary>
        private static void BurstAt(PxPainter p, float cx, float cy, float age, float sc, int seed, float t, float t0, float fade)
        {
            float grow = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.10f));
            float life = 1f - PxMath.Seg(age, 0.26f, 0.62f);

            // 热核实心三层（一缩）+ 暖光
            if (age < 0.12f)
            {
                float k = 1f - age / 0.12f;
                float r = (3f + 5f * k) * sc;
                p.Circle(cx, cy - 8f * sc, r, C4, 1f);
                p.Circle(cx, cy - 8f * sc, r * 0.68f, C5, 1f);
                p.Circle(cx, cy - 8f * sc, r * 0.38f, C7, 1f);
                p.Glow(cx, cy - 8f * sc, r * 3.0f, C5, 0.44f * k);
            }

            // 焰柱扇面：十二根火舌 + 四根内芯亮舌
            if (life > 0.02f && grow > 0.02f)
            {
                for (int i = 0; i < 12; i++)
                {
                    float ang = (float)Math.PI + (float)Math.PI * (i + 0.5f) / 12f;
                    float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                    float rx = cx + cs * (5f + 4f * PxStick.H(seed, i, 3)) * sc;
                    float ry = cy - 4f * sc + sn * 3f * sc;
                    float h = (25f + 21f * PxStick.H(seed, i, 5)) * sc * grow * life;
                    if (h < 2f) continue;
                    float w = (6.5f + 3.0f * PxStick.H(seed, i, 7)) * sc;
                    float lean = cs * (7f + 7f * PxStick.H(seed, i, 9)) * (0.45f + 0.55f * life);
                    PxTechFamKit.SolidFlame(p, rx, ry, h, w, lean, 2.2f, t, seed + i * 5, C3, C5, C6, 1f);
                }
                for (int i = 0; i < 4; i++)
                {
                    float fx = cx + (-7.5f + i * 5f) * sc;
                    float h = (20f + 9f * (float)Math.Sin(t * 21f + i * 1.9f)) * sc * grow * life;
                    if (h < 2.5f) continue;
                    float lean = (i - 1.5f) * 1.6f + 1.0f * (float)Math.Sin(t * 17f + i);
                    PxTechFamKit.SolidFlame(p, fx, cy - 3f * sc, h, 6.0f * sc, lean, 1.4f, t, seed + 200 + i, C4, C5, C7, 1f);
                }
            }

            // 两道贴地热浪环（实心椭圆弧带，随外扩换暗一阶）
            for (int j = 0; j < 2; j++)
            {
                float q = PxMath.Seg(age, 0.02f + 0.05f * j, 0.32f + 0.06f * j);
                if (q <= 0f || q >= 1f) continue;
                float rr = (12f + 38f * PxMath.OutCubic(q)) * sc;
                uint mid = q < 0.4f ? C5 : q < 0.72f ? C4 : C3;
                uint hot = q < 0.4f ? C6 : q < 0.72f ? C5 : C4;
                PxTechFamKit.GroundBand(p, cx, cy, rr, rr * 0.32f, 0.82f, C2, mid, hot, 1f);
            }

            // 七条锯齿地裂（暗沟 + 熔红芯，渐暗）
            float cgrow = PxMath.Seg(age, 0f, 0.12f);
            float cool = 1f - PxMath.Seg(age, 0.45f, 1.30f);
            if (cgrow > 0.02f && cool > 0.02f)
            {
                cgrow = PxStick.EaseT(PxStick.Ease.Snap, cgrow);
                uint hotC = cool > 0.55f ? C5 : cool > 0.25f ? C4 : C3;
                uint coreC = cool > 0.5f ? C6 : cool > 0.2f ? C4 : C3;
                for (int c = 0; c < 7; c++)
                {
                    float a = PxMath.TAU * c / 7f + 0.32f + 0.2f * (PxStick.H(seed + c, 1, 2) - 0.5f);
                    float len = (26f + 17f * PxStick.H(seed + c, 2, 1)) * sc;
                    PxTechFamKit.Crack(p, cx, cy, a, len, seed + 17 * c, C1, hotC, coreC, 1f, cgrow);
                }
            }

            // 抛飞的烧红碎炭（带拖尾，落地后停住余热渐暗）
            if (age > 0.01f)
            {
                for (int i = 0; i < 9; i++)
                {
                    float ang = -2.95f + 2.70f * PxStick.H(seed, i, 21);
                    float sp = (90f + 110f * PxStick.H(seed, i, 23)) * sc;
                    float vx = (float)Math.Cos(ang) * sp, vy = (float)Math.Sin(ang) * sp * 0.85f;
                    float gy = 430f * sc;
                    float s = (2.2f + 2.2f * PxStick.H(seed, i, 25)) * sc;
                    float tx = cx + vx * age;
                    if (tx < -58f) tx = -58f;
                    float ty = cy - 6f * sc + vy * age + 0.5f * gy * age * age;
                    bool landed = ty > 0f;
                    if (landed) ty = 0f;
                    float al = 1f - PxMath.Seg(age, 0.72f, 1.15f);
                    if (al <= 0.02f) continue;
                    // 拖尾
                    if (!landed && age > 0.03f)
                    {
                        float a2 = age - 0.03f;
                        float pxT = cx + vx * a2, pyT = cy - 6f * sc + vy * a2 + 0.5f * gy * a2 * a2;
                        p.Line(pxT, pyT, tx, ty, C3, 1f);
                        p.Line((pxT + tx) * 0.5f, (pyT + ty) * 0.5f, tx, ty, C4, 1f);
                    }
                    float rot = PxStick.H(seed, i, 27) * 6.28f + 15f * age;
                    DrawCoalChunk(p, tx, ty, s, rot, !landed && age < 0.3f);
                    if (!landed)
                    {
                        p.Dot(tx, ty - s * 0.4f, C6, 1f);
                    }
                }
                // 细火星：贴地四溅
                PxStick.Sparks(p, cx, cy - 8f * sc, t, t0, 0.62f, 16, -2.85f, -0.25f, 70f, 230f, 280f,
                    seed + 33, Spark, 1f, 1.3f, 0f);
            }

            // 扬尘：贴地几团粗糙暖尘，冷却段慢慢散尽
            float dq = PxMath.Seg(age, 0.02f, 1.05f);
            if (dq > 0f && dq < 1f)
            {
                for (int i = 0; i < 7; i++)
                {
                    float dir = i < 2 ? -1f : i == 2 ? 0f : 1f;
                    float dx = cx + dir * (10f + 14f * dq) * sc * (0.6f + 0.5f * PxStick.H(seed, i, 41));
                    if (dx < -58f) dx = -58f;
                    float dy = cy - 2f - 12f * dq * (0.4f + 0.6f * PxStick.H(seed, i, 43)) * sc;
                    float r = (5f + 5f * PxStick.H(seed, i, 45)) * sc * (0.5f + 0.5f * dq);
                    float rk = 1f - dq;
                    if (rk < 0.15f) continue;
                    p.Circle(dx, dy, r, C2, 1f);
                    p.Circle(dx - r * 0.25f, dy - r * 0.3f, r * 0.62f, C3, 1f);
                    p.Circle(dx - r * 0.4f, dy - r * 0.45f, r * 0.28f, C4, 1f);
                }
            }
        }

        /// <summary>一块棱角碎炭：暗描边 + 炭体 + 顶棱亮边（hot 时带熔红芯）。</summary>
        private static void DrawCoalChunk(PxPainter p, float x, float y, float s, float rot, bool hot)
        {
            float cs = (float)Math.Cos(rot), sn = (float)Math.Sin(rot);
            var q = new float[5][];
            float[] lx = { -1f, -0.1f, 1f, 0.5f, -0.6f };
            float[] ly = { -0.35f, -0.85f, -0.15f, 0.65f, 0.6f };
            for (int i = 0; i < 5; i++)
                q[i] = new[] { x + lx[i] * s * cs - ly[i] * s * sn, y + lx[i] * s * sn + ly[i] * s * cs };
            p.Poly(q, C0, 1f);
            var qin = new float[5][];
            for (int i = 0; i < 5; i++)
                qin[i] = new[] { x + lx[i] * s * 0.74f * cs - ly[i] * s * 0.74f * sn, y + lx[i] * s * 0.74f * sn + ly[i] * s * 0.74f * cs };
            p.Poly(qin, hot ? C2 : C1, 1f);
            p.Line(qin[0][0], qin[0][1], qin[2][0], qin[2][1], hot ? C4 : C3, 1f);
            if (hot) p.Dot(x - s * 0.15f, y - s * 0.25f, C5, 1f);
        }
    }
}