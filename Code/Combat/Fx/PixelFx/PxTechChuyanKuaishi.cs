using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 初炎·快矢（tq_chuyan_kuaishi）：⑨「掌心初炎化成一道快直金焰送出，不烈却极纯，落点干净，只在衣上留一颗火核」。
    /// 自绘重做（金色系 8 阶，480×270 / 1.5s / 30fps / 定向 IPxAimEffect）。
    /// 分镜：掌焰聚拢(0–5f) → 推掌射出饱满金焰矢：亮金尖核 + 三层焰身 + 四缕后曳火尾 + 速度线(5–22f, 沿掌→目标直线)
    /// → 命中(22f)：金辉闪一瞬 + 一圈金环 + 十枚短焰芒（不炸大烟） → 只留一颗金火核钉在落点：小火舌明灭 + 金屑绕核，尾段淡出。
    /// 全程无黑底、无蓝像素；飞行段填满 480 画布中段，命中段留干净的核而非满天星。
    /// </summary>
    public sealed class PxTechChuyanKuaishi : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 1.5f;
        public const int Fps = 30;
        public const float LaunchTime = 5f / 30f;      // 0.1667s 推掌发射帧
        public const float HitTime = 22f / 30f;        // 0.7333s 金焰矢抵达帧（伤害结算）
        public const float MaxAimPx = 224f;
        public const float DefaultAimPx = 150f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyan_kuaishi", "初炎·快矢", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        private const float PalmX = 16f, PalmY = -34f;

        // 金色 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#352215");
        private static readonly uint C2 = PxColor.Hex("#533722");
        private static readonly uint C3 = PxColor.Hex("#92643B");
        private static readonly uint C4 = PxColor.Hex("#D09C5E");
        private static readonly uint C5 = PxColor.Hex("#FFD888");
        private static readonly uint C6 = PxColor.Hex("#FFE6B2");
        private static readonly uint C7 = PxColor.Hex("#FFF3D8");
        private static readonly uint[] Spark = { PxColor.Hex("#FFE6B2"), PxColor.Hex("#FFD888"), PxColor.Hex("#D09C5E"), PxColor.Hex("#92643B") };

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;

        public void SetAim(float pDistPx, float pDyPx, bool pHasTarget)
        {
            _aimX = PxMath.Clamp(pDistPx, 40f, MaxAimPx);
            _aimY = PxMath.Clamp(pDyPx, -48f, 48f);
        }

        public void Update(float dt) { _t += dt; if (_t > Duration + 0.05f) _t = Duration + 0.05f; }

        private float PalmNow { get { return PalmX + 6f * PxMath.OutQuad(PxMath.Seg(_t, 0f, LaunchTime)); } }
        private float HitX { get { return _aimX; } }
        private float HitY { get { return -_aimY - 30f; } }

        // ======================= 背层：极淡贴地金辉（落点干净，不留焦痕） =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < LaunchTime + 0.12f)
            {
                float u = PxMath.Seg(t, 0f, LaunchTime);
                p.Glow(PalmNow, -2f, 26f, C3, 0.22f * u);
            }
            if (t >= HitTime)
            {
                float age = t - HitTime;
                float k = 1f - PxMath.Seg(age, 0.30f, 0.80f);
                if (k > 0.30f)
                {
                    p.Ellipse(HitX, -1f, 20f, 2.8f, C2, 1f);
                    p.Ellipse(HitX, -1f, 12f, 1.9f, C3, 1f);
                }
            }
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            float px = PalmNow, py = PalmY;
            float hx = HitX, hy = HitY;
            float dx = hx - px, dy = hy - py;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            if (dist < 1f) dist = 1f;
            float ux = dx / dist, uy = dy / dist;
            float ang = (float)Math.Atan2(uy, ux);

            if (t < LaunchTime)
            {
                DrawCharge(p, t, px, py);
                return;
            }

            if (t < HitTime)
            {
                DrawFlight(p, t, px, py, ux, uy, ang, dist);
                return;
            }

            DrawImpact(p, t, hx, hy, px, py, dist);
        }

        // ---------- 1. 起手：掌心聚金焰 ----------

        private void DrawCharge(PxPainter p, float t, float px, float py)
        {
            float u = PxMath.Seg(t, 0f, LaunchTime);
            float e = 0.25f + 0.75f * PxMath.OutQuad(u);
            // 掌心金晕 + 实体亮核（alpha=1 的实心层，避免半透明抖动网点）
            p.Glow(px, py, 16f + 10f * e, C4, 0.40f + 0.25f * e);
            p.Circle(px, py, 3.2f + 4.0f * e, C3, 1f);
            p.Circle(px, py, 2.2f + 3.0f * e, C4, 1f);
            p.Circle(px, py, 1.2f + 2.0f * e, C6, 1f);
            p.Dot(px - 0.4f, py - 0.6f, C7, 1f);
            // 三根金火舌（由根部往上窜）
            for (int i = 0; i < 3; i++)
            {
                float fx = px - 5.5f + i * 5.5f;
                float h = (7f + 17f * e) * (i == 1 ? 1.2f : 0.86f);
                float lean = (i - 1) * 1.6f + 0.9f * (float)Math.Sin(t * 30f + i);
                PxTechFamKit.SolidFlame(p, fx, py + 6f, h, 6.2f, lean, 1.2f, t, 41 + i, C2, C4, C6, 1f);
            }
            // 向内收拢的十枚金屑（掌心聚火）
            for (int i = 0; i < 10; i++)
            {
                float a = i * (PxMath.TAU / 10f) + t * 5.2f;
                float r = 26f * (1f - 0.74f * e) + 2f;
                float ex = px + (float)Math.Cos(a) * r, ey = py + (float)Math.Sin(a) * r * 0.82f;
                float r2 = r + 8f;
                p.Line(px + (float)Math.Cos(a) * r2, py + (float)Math.Sin(a) * r2 * 0.82f, ex, ey, C3, 1f);
                p.Dot(ex, ey, i % 2 == 0 ? C6 : C5, 1f);
                p.Dot(ex + ((ex > px) ? 1f : -1f), ey, C4, 1f);
            }
        }

        // ---------- 2. 飞行：一道快直、饱满的金焰矢 ----------

        private void DrawFlight(PxPainter p, float t, float px, float py, float ux, float uy, float ang, float dist)
        {
            float u = PxMath.Seg(t, LaunchTime, HitTime);
            float e = PxMath.OutQuad(u);
            float reach = dist * e;
            float headX = px + ux * reach, headY = py + uy * reach;
            // 刚出掌时焰矢由细到满（0.15s 内拉满），不整根顶出画布左界
            float lenK = 0.56f + 0.44f * PxMath.OutCubic(PxMath.Seg(t, LaunchTime, LaunchTime + 0.16f));

            // 推掌口的短促金辉 + 三缕掌口残焰
            float mz = 1f - PxMath.Seg(t, LaunchTime, LaunchTime + 0.13f);
            if (mz > 0.02f) p.Glow(px + 8f, py, 20f, C5, 0.40f * mz);
            if (mz > 0.22f)
            {
                for (int i = 0; i < 3; i++)
                {
                    float oy = (i - 1) * 7f;
                    p.Line(px + 4f, py + oy, px + 4f - 22f * mz, py + oy * 1.5f, i == 1 ? C5 : C4, 1f);
                }
            }

            // 尾迹：掌口到矢尾之间两条古金实线 + 散落金屑（实心不抖动）
            float tailLen = 100f * lenK;
            float tailX = headX - ux * tailLen, tailY = headY - uy * tailLen;
            float nx0 = -uy, ny0 = ux;
            p.Line(tailX + nx0 * 9f, tailY + ny0 * 9f, px + nx0 * 3f, py + ny0 * 3f, C2, 1f);
            p.Line(tailX - nx0 * 9f, tailY - ny0 * 9f, px - nx0 * 3f, py - ny0 * 3f, C2, 1f);
            p.Line(tailX, tailY, px, py, C3, 1f);
            for (int d = 0; d < 10; d++)
            {
                if (PxStick.H(17 + d, (int)(t * 30f), 5) < 0.42f) continue;
                float q = (d + 0.5f) / 10f;
                float fx = tailX + (px - tailX) * q, fy = tailY + (py - tailY) * q;
                fx += PxStick.HS(d, 3, 9) * 7f; fy += PxStick.HS(d, 4, 11) * 7f;
                p.Dot(fx, fy, d % 2 == 0 ? C5 : C4, 1f);
                p.Dot(fx, fy + 1f, C3, 1f);
            }

            // 矢身（切到旋转局部系：+x 为飞行方向）
            PxTechFamKit.Frame(p, headX, headY, ang, () => DrawDartBody(p, lenK, t));
            // 矢尖白金星点
            p.Dot(headX + ux * 2f, headY + uy * 2f, C7, 0.95f);
            p.Glow(headX, headY, 13f, C5, 0.38f);
        }

        /// <summary>旋转局部系里的金焰矢：暗描边 → 古金身 → 亮金身 → 浅金芯 → 白热尖；四缕后曳火尾 + 两片侧焰鳍。</summary>
        private static void DrawDartBody(PxPainter p, float lenK, float t)
        {
            float L = 100f * lenK;
            float seedT = t * 30f;

            // 四缕后曳火尾（沿 -x 甩出的波状细焰）
            for (int k = 0; k < 4; k++)
            {
                float v0 = -9f + k * 6f;
                float sway = (float)Math.Sin(t * 24f + k * 1.4f) * 3.5f;
                float len = (30f + 9f * k) * lenK;
                for (float q = 0f; q <= 1f; q += 0.06f)
                {
                    float x = -L * 0.60f - q * len;
                    float y = v0 * (1f - 0.5f * q) + sway * q * q;
                    uint c = q < 0.3f ? C5 : q < 0.62f ? C4 : C3;
                    p.Dot(x, y, c, 1f);
                    if (q < 0.55f && Math.Abs(v0) > 3f)
                        p.Dot(x, y + (v0 > 0f ? 1.2f : -1.2f), C4, 0.85f);
                }
                // 尾端一粒脱离的金屑
                float em = (t * 2.2f + k * 0.27f) % 1f;
                p.Dot(-L * 0.62f - len - em * 14f, v0 * 0.5f + sway, C4, 0.65f * (1f - em));
            }

            // 两片侧焰鳍（在矢身中后段朝外后斜出的小火舌）
            for (int s = -1; s <= 1; s += 2)
            {
                for (int j = 0; j < 2; j++)
                {
                    float bx = (-28f - j * 14f) * lenK;
                    float by = s * (11f - j * 3f) * lenK;
                    float fl = (16f - j * 4f) * lenK;
                    var fin = new[]
                    {
                        new[] { bx + fl, by - s * 2f },
                        new[] { bx, by + s * 5f },
                        new[] { bx - fl * 0.9f, by + s * 8f + 2f * s * (float)Math.Sin(t * 30f + j) },
                        new[] { bx - fl * 0.2f, by + s * 1.2f }
                    };
                    p.Poly(fin, C3, 1f);
                    var finIn = new[]
                    {
                        new[] { bx + fl * 0.62f, by - s * 0.8f },
                        new[] { bx, by + s * 3.6f },
                        new[] { bx - fl * 0.55f, by + s * 4.6f },
                        new[] { bx - fl * 0.2f, by + s * 0.8f }
                    };
                    p.Poly(finIn, C5, 0.92f);
                }
            }

            // 白热矢尖（锐三角前导）
            var tip = new[]
            {
                new[] { 24f * lenK, 0f },
                new[] { 2f * lenK, -6.2f },
                new[] { 2f * lenK, 6.2f }
            };
            p.Poly(tip, C7, 1f);
            var tip2 = new[]
            {
                new[] { 16f * lenK, 0f },
                new[] { 0f, -4.0f },
                new[] { 0f, 4.0f }
            };
            p.Poly(tip2, C6, 1f);

            // 矢身四层：暗描边 / 古金 / 亮金 / 浅金芯
            Blob(p, 16f * lenK, -86f * lenK, 17.5f, C2, 7, 0.00f, 0f);
            Blob(p, 14f * lenK, -82f * lenK, 15.8f, C4, 9, 0.07f, seedT);
            Blob(p, 11f * lenK, -70f * lenK, 10.4f, C5, 11, 0.12f, seedT + 3f);
            Blob(p, 7f * lenK, -52f * lenK, 5.4f, C6, 13, 0.10f, seedT + 6f);
            Blob(p, 3f * lenK, -24f * lenK, 2.2f, C7, 15, 0f, 0f);

            // 矢身脊上三粒亮金点（沿轴）
            for (int i = 0; i < 4; i++)
                p.Dot((-6f - i * 13f) * lenK, -1f + PxStick.HS(21, i, (int)(t * 30f)) * 1.2f, C7, 0.9f);
        }

        /// <summary>一层水滴形焰身多边形：uHead 尖端在前、uTail 尾端在后；profile 两头收尖、中前段最鼓；jag 为边缘火舌锯齿幅度。</summary>
        private static void Blob(PxPainter p, float uHead, float uTail, float wMax, uint col, int seed, float jag, float t)
        {
            const int N = 22;
            var pts = new float[N * 2 + 2][];
            for (int i = 0; i <= N; i++)
            {
                float q = i / (float)N;
                float u = uHead + (uTail - uHead) * q;
                float prof = (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(q, 0.56)), 0.72);
                float j = 1f + jag * (PxStick.H(seed, i, 3) * 2f - 1f) * (0.6f + 0.4f * (float)Math.Sin(t * 1.7f + i));
                pts[i] = new[] { u, -wMax * prof * j };
            }
            for (int i = N; i >= 0; i--)
            {
                float q = i / (float)N;
                float u = uHead + (uTail - uHead) * q;
                float prof = (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(q, 0.56)), 0.72);
                float j = 1f + jag * (PxStick.H(seed, i + 61, 3) * 2f - 1f) * (0.6f + 0.4f * (float)Math.Sin(t * 1.7f + i + 2f));
                pts[N + 1 + (N - i)] = new[] { u, wMax * prof * j };
            }
            p.Poly(pts, col, 1f);
        }

        // ---------- 3. 命中：金辉一闪 + 干净金环 + 一颗金火核 ----------

        private void DrawImpact(PxPainter p, float t, float hx, float hy, float px, float py, float dist)
        {
            float age = t - HitTime;
            float fade = 1f - PxMath.Smooth(Duration - 0.26f, Duration, t);

            // 命中瞬间：三层实心金核一缩 + 十二枚短金焰芒（实心，不抖动）
            if (age < 0.12f)
            {
                float k = 1f - age / 0.12f;
                float r = 5f + 13f * k;
                p.Circle(hx, hy, r, C4, 1f);
                p.Circle(hx, hy, r * 0.66f, C5, 1f);
                p.Circle(hx, hy, r * 0.36f, C7, 1f);
                p.Glow(hx, hy, r * 2.1f, C5, 0.44f * k);
            }
            if (age < 0.18f)
            {
                float k = 1f - age / 0.18f;
                float r0 = 8f + 4f * (1f - k), r1 = 15f + 13f * k;
                for (int i = 0; i < 12; i++)
                {
                    float a = i * (PxMath.TAU / 12f) + 0.26f;
                    float cs = (float)Math.Cos(a), sn = (float)Math.Sin(a);
                    // 焰芒：根部细、中段粗的短火舌（两层实心线）
                    PxStick.Seg(p, hx + cs * r0, hy + sn * r0, hx + cs * r1, hy + sn * r1, 2, C4, 1f);
                    p.Line(hx + cs * (r0 + 1f), hy + sn * (r0 + 1f), hx + cs * (r0 + (r1 - r0) * 0.62f), hy + sn * (r0 + (r1 - r0) * 0.62f), C6, 1f);
                }
            }
            // 干净的一圈金环：外扩并逐步换成暗一阶（实心细环，不用半透明网点）
            if (age < 0.26f)
            {
                float q = age / 0.26f;
                float e = PxMath.OutCubic(q);
                float rr = 8f + 26f * e;
                uint rc = q < 0.35f ? C5 : q < 0.66f ? C4 : C3;
                PxStick.Ring(p, hx, hy, rr, rr * 0.90f, q < 0.5f ? 2.0f : 1.2f, rc, 1f, 0.20f, 0.3f + q, 0);
            }

            // 一颗金火核钉在落点：三根小火舌 + 亮核 + 绕核金屑，尾段收成一点余烬
            if (fade > 0.01f)
            {
                float settle = PxMath.Smooth(0f, 0.18f, age);
                float flick = 0.88f + 0.12f * (float)Math.Sin(t * 17f);
                float hh = (7f + 15f * settle) * fade * flick;
                for (int i = 0; i < 3; i++)
                {
                    float fx = hx - 5.5f + i * 5.5f;
                    float hgt = hh * (i == 1 ? 1.22f : 0.82f);
                    float lean = (i - 1) * 1.8f + 1.0f * (float)Math.Sin(t * 13f + i * 1.7f);
                    PxTechFamKit.SolidFlame(p, fx, hy + 6f, hgt, 6.4f, lean, 1.3f, t, 71 + i, C2, C4, C6, 1f);
                }
                float cr = (3.6f + 2.2f * settle) * (0.55f + 0.45f * fade);
                p.Circle(hx, hy + 2f, cr, C4, 1f);
                p.Circle(hx, hy + 1.5f, cr * 0.62f, C5, 1f);
                if (cr > 1.4f) p.Circle(hx, hy + 1f, cr * 0.32f, C7, 1f);
                p.Glow(hx, hy + 1f, 13f + 4f * settle, C4, 0.40f * fade);
                // 三枚绕核金屑
                for (int i = 0; i < 3; i++)
                {
                    float a = i * 2.094f + t * 4.4f;
                    float rr = 8.5f + 2.5f * settle;
                    p.Dot(hx + (float)Math.Cos(a) * rr, hy + 1.5f + (float)Math.Sin(a) * rr * 0.62f, i == 0 ? C6 : C5, 1f);
                    if (i == 0) p.Dot(hx + (float)Math.Cos(a) * (rr + 1.5f), hy + 1.5f + (float)Math.Sin(a) * (rr + 1.5f) * 0.62f, C4, 1f);
                }
            }
            // 余韵：一粒金火星顺着衣面轻飘起
            if (age > 0.18f && age < 0.62f)
            {
                float q = PxMath.Seg(age, 0.18f, 0.62f);
                PxEmberBrush.Ember(p, hx + 4f + 4f * q + 2f * (float)Math.Sin(q * 7f), hy - 8f - 22f * q, 1f - q, 1.8f, Spark, 0.5f);
            }
        }
    }
}