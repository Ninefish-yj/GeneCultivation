using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙怒·地裂（tq_longnu_dilie）：S 阶「龙怒」技巧 · 专属意象特效。
    /// 意象：热意先聚成脚下收紧的阵环，随即爆发——地面朝四周迸出 7 条带分叉的锯齿状地裂（暗炭沟 + 熔红芯），
    /// 6 块石板被掀起抛飞回落，12 片龙鳞刃（菱形锐鳞，白金边/橙体/暗红背）贴着地皮向外放射飞散，
    /// 裂口沿圈窜起一簇簇火舌与尘烟。
    /// 分镜：聚热/阵环收紧 → 地裂爆发（专属命中：圆盘暖闪 + 熔滴飞溅）→ 冲击环/鳞刃/火舌 → 裂纹熔光渐暗、余烬。
    /// 不使用通用星爆。
    /// </summary>
    public sealed class PxTechLongnuDilie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longnu_dilie", "龙怒·地裂", 228, 150, 114, 124, 2.4f, 30, "ground");

        private float _t;

        private static readonly uint C_Hi = PxColor.Hex("#FFF2CC");
        private static readonly uint C_Gold = PxColor.Hex("#FFC24A");
        private static readonly uint C_Bright = PxColor.Hex("#FF8A2A");
        private static readonly uint C_Body = PxColor.Hex("#E8461E");
        private static readonly uint C_DarkR = PxColor.Hex("#961E10");
        private static readonly uint C_Edge = PxColor.Hex("#54140A");
        private static readonly uint C_Char = PxColor.Hex("#2E120C");
        private static readonly uint C_Stone = PxColor.Hex("#6A4A3C");
        private static readonly uint C_StoneD = PxColor.Hex("#40302A");
        private static readonly uint C_StoneH = PxColor.Hex("#96705A");
        private static readonly uint C_Smoke = PxColor.Hex("#8A6A58");

        private const float TB = 0.50f;          // 地裂爆发时刻
        private const float GR = 0.40f;          // 地面透视压扁

        public void Update(float dt) { _t += dt; }

        // 地面坐标 -> 画面坐标（(gx, gy) 是俯视地面平面坐标，gy 正方向朝画面下方）
        private static float SX(float gx, float gy) { return gx; }
        private static float SY(float gx, float gy) { return -3f + gy * GR; }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float fade = PxArtBrush.FadeTail(t, 2.4f, 0.30f);
            if (t < 2.4f) p.Ellipse(0f, 1f, 44f, 10f, C_Char, 1f);   // 贴地压影保持到末帧（实心，收尾不空白）

            // 蓄势：收缩的地面阵环（越收越亮，0.5s 炸开）
            float chg = PxMath.Smooth(0.02f, 0.16f, t) * (1f - PxMath.Smooth(TB - 0.02f, TB + 0.06f, t));
            if (chg > 0.02f)
            {
                float tight = PxStick.EaseT(PxStick.Ease.In, PxMath.Seg(t, 0.04f, TB));
                float rx = 68f - 36f * tight, ry = 26f - 14f * tight;
                GroundAr(p, 0f, -1.5f, rx, ry, 14, t * (2.2f + 3f * tight), C_DarkR, C_Bright, 1.4f, (0.48f + 0.42f * tight) * chg * fade);
                PxStick.Ring(p, 0f, -1.5f, rx * 0.66f, ry * 0.66f, 1.2f, C_Gold, G(0.55f * tight * chg * fade), 1.1f, -t * 3f, 0);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float fade = PxArtBrush.FadeTail(t, 2.4f, 0.30f);
            DrawCharge(p, t, fade);
            DrawCracks(p, t, fade);
            DrawShock(p, t, fade);
            DrawSlabs(p, t, fade);
            DrawScales(p, t, fade);
            DrawFlames(p, t, fade);
            DrawAfter(p, t, fade);
        }

        // ---------- 1. 蓄势：中心聚热 + 上冲热丝 ----------
        private void DrawCharge(PxPainter p, float t, float fade)
        {
            float g = PxMath.Smooth(0.02f, 0.18f, t) * (1f - PxMath.Smooth(TB - 0.04f, TB + 0.04f, t));
            if (g <= 0.02f) return;
            float tight = PxMath.Seg(t, 0.02f, TB);
            // 中心赤红核（越来越亮、越来越小）
            BloomS(p, 0f, -14f, 22f - 8f * tight + 1.6f * (float)Math.Sin(t * 24f), C_DarkR, C_Body, C_Gold, 0.86f * g * fade);
            // 向上蒸腾的赤红怒气火舌
            for (int i = 0; i < 5; i++)
            {
                float fx = -22f + 11f * i + 2f * (float)Math.Sin(t * 9f + i);
                float fh = (16f + 8f * (float)Math.Sin(i * 1.7f)) * (0.4f + 0.6f * tight);
                PxTechFamKit.SolidFlame(p, fx, -6f, fh, 8f, 1.5f * (float)Math.Sin(i * 2.3f), 1.6f, t, 21 + i, C_DarkR, C_Body, C_Gold, 0.62f * g * fade);
            }
            // 向内收的赤红热丝（从四周收向中心）
            for (int i = 0; i < 12; i++)
            {
                float a = PxMath.TAU * i / 12f + 0.2f;
                float u = PxMath.Fract(t * 2.3f + i * 0.19f);
                float r = 46f * (1f - u) * (1f - 0.45f * tight);
                float x0 = (float)Math.Cos(a) * r, y0 = -8f + (float)Math.Sin(a) * r * 0.72f;
                float r2 = r + 9f;
                p.Line((float)Math.Cos(a) * r2, -8f + (float)Math.Sin(a) * r2 * 0.72f, x0, y0, i % 2 == 0 ? C_Bright : C_Body, G(0.72f * g * fade));
                p.Dot(x0, y0, C_Gold, G(0.9f * g * fade));
            }
            // 龙怒赤气：两道拱形红弧往中心压
            float pr = 26f + 10f * (float)Math.Sin(t * 9f);
            PxStick.Arc(p, 0f, -8f, pr, -2.7f, -1.2f, C_Body, G(0.55f * g * fade), 0.75f, 1.6f);
            PxStick.Arc(p, 0f, -8f, pr, 0.42f, 1.92f, C_Body, G(0.45f * g * fade), 0.75f, 1.6f);
        }

        // ---------- 2. 地裂：7 条带分叉的锯齿裂纹（暗炭沟 + 熔红芯） ----------
        private void DrawCracks(PxPainter p, float t, float fade)
        {
            float age = t - TB;
            if (age < 0f) return;
            float grow = PxStick.EaseT(PxStick.Ease.Snap, PxMath.Seg(age, 0f, 0.20f));
            float cool = 1f - 0.74f * PxMath.Smooth(0.62f, 1.85f, age);       // 熔光渐暗
            float flick = 0.86f + 0.14f * (float)Math.Sin(t * 13f);
            float k = fade * flick;

            int[] seeds = { 3, 11, 19, 27, 41, 53, 67 };
            for (int c = 0; c < 7; c++)
            {
                float a0 = PxMath.TAU * c / 7f + 0.32f + 0.15f * (PxStick.H(seeds[c], 1) - 0.5f);
                float R = (50f + 8f * PxStick.H(seeds[c], 2)) * grow;
                DrawCrack(p, a0, R, seeds[c], age, cool, k, 1f, 0f);
            }
            // 二次细裂：3 条短岔（更细更暗，延后半拍长出）
            float g2 = PxMath.Seg(age, 0.06f, 0.24f);
            if (g2 > 0.02f)
            {
                DrawCrack(p, 0.82f, 28f * g2, 83, age, cool, k * 0.72f, 0.62f, 30f);
                DrawCrack(p, 2.72f, 24f * g2, 87, age, cool, k * 0.72f, 0.62f, 34f);
                DrawCrack(p, 4.62f, 24f * g2, 91, age, cool, k * 0.72f, 0.62f, 30f);
            }
        }

        // 单条裂纹：从 (0,0) 沿方向角 a 的锯齿折线，r 为当前长度，w 为粗细系数，startR 为起点半径
        private void DrawCrack(PxPainter p, float a, float r, int seed, float age, float cool, float k, float w, float startR)
        {
            if (r < 2f) return;
            int n = Math.Max(3, (int)(r / 6f));
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            float px = ca * startR, py = sa * startR;
            for (int i = 1; i <= n; i++)
            {
                float u = i / (float)n;
                float rr = startR + (r - startR) * u;
                float jit = (i == n ? 0f : (PxStick.H(seed, i, 3) - 0.5f) * 0.34f) + 0.16f * (float)Math.Sin(u * 9f + seed);
                float aa = a + jit;
                float qx = (float)Math.Cos(aa) * rr, qy = (float)Math.Sin(aa) * rr;
                float x0 = SX(px, py), y0 = SY(px, py), x1 = SX(qx, qy), y1 = SY(qx, qy);
                // 暗炭沟
                p.Line(x0, y0, x1, y1, C_Char, G(0.95f * k));
                PxStick.Seg(p, x0, y0, x1, y1, (int)Math.Max(1f, Math.Round(3.4f * w)), C_Char, G(0.95f * k));
                // 沟边焦红（被烤红的土沿）
                PxStick.Seg(p, x0, y0 - 2.2f * w, x1, y1 - 2.2f * w, 2, C_DarkR, G(0.62f * cool * k));
                // 熔红芯（喷发最盛时才有亮白芯，冷却后只剩暗红）
                uint core = cool > 0.82f ? C_Hi : cool > 0.52f ? C_Gold : cool > 0.26f ? C_Bright : C_Body;
                PxStick.Seg(p, x0, y0, x1, y1, (int)Math.Max(1f, Math.Round(1.9f * w)), core, G((0.40f + 0.60f * cool) * k));
                if (cool > 0.6f && i % 3 == 0)
                    p.Dot(x1 + (PxStick.H(seed, i, 7) - 0.5f) * 2f, y1 - 1f, C_Hi, G(0.9f * k));
                px = qx; py = qy;
            }
        }

        // ---------- 3. 爆发命中：圆盘暖闪 + 椭圆冲击环 + 熔滴飞溅 ----------
        private void DrawShock(PxPainter p, float t, float fade)
        {
            float age = t - TB;
            if (age < 0f) return;
            float k = fade;

            // 专属命中：圆盘暖闪（非星爆无刺）
            if (age < 0.22f)
            {
                float q = age / 0.22f;
                BloomS(p, 0f, -10f, 28f * (1f - q) + 6f, C_DarkR, C_Body, C_Hi, (1f - q) * 0.9f * k);
            }
            // 贴地椭圆冲击环（两圈）
            for (int i = 0; i < 2; i++)
            {
                float q = (age - i * 0.07f) / 0.44f;
                if (q <= 0f || q >= 1f) continue;
                float rx = 14f + 82f * PxStick.EaseT(PxStick.Ease.Out, q);
                float ry = 4f + 20f * PxStick.EaseT(PxStick.Ease.Out, q);
                uint col = i == 0 ? (q < 0.28f ? C_Hi : C_Bright) : C_Body;
                PxStick.Ring(p, 0f, -3f, rx, ry, 3.6f - 1.8f * q, col, G(0.88f * (1f - q) * k));
            }
            // 熔滴飞溅（12 颗亮点，抛物线甩出落回地面）
            for (int i = 0; i < 12; i++)
            {
                float a = -2.95f + 2.75f * PxStick.H(121, i, 1);
                float sp = 46f + 54f * PxStick.H(121, i, 2);
                float x = (float)Math.Cos(a) * sp * age;
                float y = -6f + (float)Math.Sin(a) * sp * age * 0.55f + 110f * age * age;
                if (y > -1f) continue;
                float lk = (1f - PxMath.Seg(age, 0.30f, 0.56f)) * k;
                if (lk <= 0.03f) continue;
                p.Dot(x, y, age < 0.12f ? C_Hi : C_Gold, G(0.95f * lk));
                p.Line(x - (float)Math.Cos(a) * 3f, y - (float)Math.Sin(a) * 2f, x, y, C_Body, G(0.8f * lk));
                if (age < 0.2f) p.Glow(x, y, 3.2f, C_Bright, 0.20f * lk);
            }
        }

        // ---------- 4. 石板碎块抛飞 ----------
        private void DrawSlabs(PxPainter p, float t, float fade)
        {
            float age = t - TB;
            if (age <= 0f || age > 1.15f) return;
            for (int i = 0; i < 6; i++)
            {
                float a = 0.42f + i * 1.05f + 0.25f * PxStick.H(131, i, 1);
                float sp = 30f + 34f * PxStick.H(131, i, 2);
                float vx = (float)Math.Cos(a) * sp;
                float vy0 = -(54f + 34f * PxStick.H(131, i, 3));
                float sz = 8.5f + 5.5f * PxStick.H(131, i, 4);
                float ag = age - 0.015f * i;
                if (ag <= 0f) continue;
                float x = vx * ag;
                float y = -4f + vy0 * ag + 150f * ag * ag;
                if (y > -2f) y = -2f;
                float rot = ag * (5.5f + 4f * PxStick.H(131, i, 5)) + i * 0.8f;
                float k = (1f - PxMath.Seg(ag, 0.78f, 1.10f)) * fade;
                if (k <= 0.03f) continue;
                // 旋转的六边形石板：暗边 + 石面 + 受热亮边
                float[] xs = new float[7], ys = new float[7];
                for (int v = 0; v < 7; v++)
                {
                    float an = rot + PxMath.TAU * v / 6f;
                    float rr = sz * (0.82f + 0.30f * PxStick.H(131, i, 10 + (v % 6)));
                    xs[v] = x + (float)Math.Cos(an) * rr;
                    ys[v] = y + (float)Math.Sin(an) * rr * 0.86f + (v == 6 ? 1f : 0f);
                }
                p.Poly(new[] { new[] { xs[0], ys[0] }, new[] { xs[1], ys[1] }, new[] { xs[2], ys[2] }, new[] { xs[3], ys[3] }, new[] { xs[4], ys[4] }, new[] { xs[5], ys[5] } }, C_Char, G(0.95f * k));
                for (int v = 0; v < 6; v++)
                {
                    float an = rot + PxMath.TAU * v / 6f;
                    p.Poly(new[]
                    {
                        new[] { x, y },
                        new[] { x + (float)Math.Cos(an) * sz * 0.78f, y + (float)Math.Sin(an) * sz * 0.68f },
                        new[] { x + (float)Math.Cos(an + 1.05f) * sz * 0.78f, y + (float)Math.Sin(an + 1.05f) * sz * 0.68f },
                    }, v % 2 == 0 ? C_Stone : C_StoneD, G(0.96f * k));
                }
                p.Poly(new[]
                {
                    new[] { x - sz * 0.3f, y - sz * 0.3f }, new[] { x + sz * 0.25f, y - sz * 0.42f },
                    new[] { x + sz * 0.4f, y + sz * 0.1f }, new[] { x - sz * 0.1f, y + sz * 0.3f },
                }, C_StoneH, G(0.85f * k));
                // 受热的一面：橙红亮沿（贴着裂纹的底面）
                p.Line(xs[0], ys[0], xs[1], ys[1], C_Bright, G(0.9f * k));
                p.Line(xs[1], ys[1], xs[2], ys[2], C_Body, G(0.8f * k));
                if (ag < 0.5f) p.Glow(x, y + 2f, sz * 1.5f, C_Body, 0.20f * k);
            }
        }

        // ---------- 5. 龙鳞刃：12 片菱形锐鳞贴地放射飞散 ----------
        private void DrawScales(PxPainter p, float t, float fade)
        {
            float age = t - TB;
            if (age <= 0f || age > 0.95f) return;
            for (int i = 0; i < 12; i++)
            {
                float a = PxMath.TAU * i / 12f + 0.18f + 0.16f * (PxStick.H(141, i, 1) - 0.5f);
                float sp = 88f + 56f * PxStick.H(141, i, 2);
                float ag = age - 0.01f * (i % 4);
                if (ag <= 0f) continue;
                float k = (1f - PxMath.Seg(ag, 0.50f, 0.86f)) * fade;
                if (k <= 0.03f) continue;
                float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                // 贴地飞行（地面椭圆透视）+ 轻微腾起
                float dist = Math.Min(sp * ag, 90f + 14f * PxStick.H(141, i, 3));
                float x = ca * dist;
                float lift = 34f * (float)Math.Sin(Math.PI * Math.Min(1f, ag / 0.62f)) + 30f * ag;
                float y = -4f + sa * dist * 0.34f - lift;
                // 朝向：沿飞行方向（地面视角）
                float dx = ca, dy = sa * GR;
                float dl = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dl < 1e-3f) { dx = 1f; dy = 0f; dl = 1f; }
                dx /= dl; dy /= dl;
                float nx = -dy, ny = dx;
                float spin = ag * (10f + 5f * PxStick.H(141, i, 4)) * (i % 2 == 0 ? 1f : -1f);
                float tx = dx * (float)Math.Cos(spin) - dy * (float)Math.Sin(spin);
                float ty = dx * (float)Math.Sin(spin) + dy * (float)Math.Cos(spin);
                float n2x = -ty, n2y = tx;
                float len = 11f + 3.5f * PxStick.H(141, i, 5);
                float wid = 3.8f + 1.4f * PxStick.H(141, i, 6);
                // 残影（两段拖尾）
                if (ag < 0.55f)
                {
                    float lx = ca * (dist - 16f), ly = y + 4f;
                    p.Line(lx, ly, x, y, C_Char, G(0.95f * 0.9f * k));
                    p.GlowLine(lx, ly, x, y, 3.0f, C_Body, 0.22f * k);
                    p.Line(lx, ly, x, y, C_Body, G(0.75f * k));
                }
                // 龙鳞刃本体：菱形（尖端朝前，后端带缺口）
                float[][] pts =
                {
                    new[] { x + tx * len, y + ty * len },
                    new[] { x + n2x * wid, y + n2y * wid },
                    new[] { x - tx * len * 0.72f, y - ty * len * 0.72f },
                    new[] { x - n2x * wid, y - n2y * wid },
                };
                p.Poly(new[]
                {
                    new[] { x + tx * (len + 1.3f), y + ty * (len + 1.3f) },
                    new[] { x + n2x * (wid + 1.3f), y + n2y * (wid + 1.3f) },
                    new[] { x - tx * (len * 0.72f + 1.2f), y - ty * (len * 0.72f + 1.2f) },
                    new[] { x - n2x * (wid + 1.3f), y - n2y * (wid + 1.3f) },
                }, C_Edge, G(0.95f * k));
                // 暗红背（后半）+ 橙体（前半）
                p.Poly(new[] { pts[0], pts[1], pts[3] }, C_DarkR, G(0.96f * k));
                p.Poly(new[]
                {
                    new[] { x + tx * len, y + ty * len },
                    new[] { x + n2x * wid, y + n2y * wid },
                    new[] { x - tx * 0.5f, y - ty * 0.5f },
                }, C_Body, G(0.96f * k));
                // 白金边：刃尖到两侧的亮沿 + 中脊
                p.Line(x + tx * len, y + ty * len, x + n2x * wid, y + n2y * wid, C_Hi, G(0.95f * k));
                p.Line(x + tx * len, y + ty * len, x - n2x * wid, y - n2y * wid, C_Gold, G(0.92f * k));
                p.Line(x + tx * len * 0.92f, y + ty * len * 0.92f, x - tx * len * 0.6f, y - ty * len * 0.6f, C_Hi, G(0.85f * k));
                p.Dot(x + tx * len * 0.45f - n2x * 0.6f, y + ty * len * 0.45f - n2y * 0.6f, C_Hi, G(0.95f * k));
                if (ag < 0.4f) p.Glow(x, y, 8f, C_Body, 0.22f * k);
            }
        }

        // ---------- 6. 裂口火舌 + 尘烟 ----------
        private void DrawFlames(PxPainter p, float t, float fade)
        {
            float age = t - TB;
            if (age <= 0.02f) return;
            float rise = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(age, 0.02f, 0.22f));
            float fall = 1f - PxMath.Smooth(0.72f, 1.42f, age);
            float fk = rise * fall * fade;
            if (fk > 0.02f)
            {
                for (int i = 0; i < 11; i++)
                {
                    float a = PxMath.TAU * i / 11f + 0.5f;
                    float rr = 30f + 24f * PxStick.H(151, i, 1);
                    float gx = (float)Math.Cos(a) * rr, gy = (float)Math.Sin(a) * rr;
                    float x = SX(gx, gy), y = SY(gx, gy);
                    float ph = PxStick.Pulse(t, TB + 0.02f + 0.015f * i, 0.10f, 0.26f, 0.52f);
                    float h = (26f + 16f * PxStick.H(151, i, 2)) * ph + 3.5f * (float)Math.Sin(t * 11f + i * 1.4f) * ph;
                    float w = 10f + 4f * PxStick.H(151, i, 3);
                    PxTechFamKit.SolidFlame(p, x, y, h, w, 2.4f * (float)Math.Sin(i * 1.9f), 2.0f, t, 151 + i, C_DarkR, C_Body, C_Gold, 0.86f * fk);
                    if (ph > 0.4f) p.Glow(x, y - h * 0.4f, h * 0.9f, C_Body, 0.15f * fk);
                }
                // 裂心直冲的一道主火柱
                float mh = 58f * PxStick.Pulse(t, TB, 0.12f, 0.20f, 0.65f);
                PxTechFamKit.SolidFlame(p, 0f, -8f, mh, 22f, 0f, 3.6f, t, 163, C_DarkR, C_Body, C_Gold, 0.86f * fk);
                PxTechFamKit.SolidFlame(p, -13f, -4f, mh * 0.62f, 14f, -4f, 2.4f, t, 165, C_DarkR, C_Body, C_Hi, 0.78f * fk);
                PxTechFamKit.SolidFlame(p, 14f, -4f, mh * 0.66f, 14f, 4f, 2.4f, t, 167, C_DarkR, C_Body, C_Hi, 0.78f * fk);
            }
            // 尘烟：沿裂纹升起的暖灰烟丝
            float sk = PxMath.Seg(age, 0.12f, 0.34f) * fade;
            if (sk > 0.02f)
            {
                for (int i = 0; i < 5; i++)
                {
                    float a = 0.7f + i * 1.22f;
                    float rr = 38f + 14f * (i % 2);
                    float x = (float)Math.Cos(a) * rr, y = SY((float)Math.Cos(a) * rr, (float)Math.Sin(a) * rr);
                    float u = (age - 0.14f - 0.05f * i) / 1.15f;
                    SmokeS(p, x, y, u, 0.85f * sk, 171 + i, C_Smoke, 26f + 4f * (i % 3));
                }
            }
        }

        // ---------- 7. 余韵：裂纹余烬上飘、余烟 ----------
        private void DrawAfter(PxPainter p, float t, float fade)
        {
            float age = t - TB;
            if (age <= 0.25f) return;
            for (int i = 0; i < 18; i++)
            {
                float per = 0.75f + 0.45f * PxStick.H(181, i, 1);
                float ph = PxMath.Fract((age - 0.25f) / per + PxStick.H(181, i, 2));
                if (ph < 0.05f || ph > 0.95f) continue;
                float u = (ph - 0.05f) / 0.90f;
                float a = PxMath.TAU * PxStick.H(181, i, 3);
                float rr = 22f + 54f * PxStick.H(181, i, 4);
                float x = (float)Math.Cos(a) * rr + 4f * (float)Math.Sin(u * 6f + i);
                float y = SY((float)Math.Cos(a) * rr, (float)Math.Sin(a) * rr) - 2f - 58f * u;
                float ek = (1f - u) * (1f - u * 0.3f) * fade * (1f - PxMath.Smooth(2.05f, 2.4f, t));
                if (ek <= 0.04f) continue;
                p.Dot(x, y, u < 0.3f ? C_Hi : u < 0.65f ? C_Gold : C_Body, G(PxMath.Clamp(ek * 1.25f, 0f, 1f)));
            }
        }
    
        // ======================= dither 收口：实心落色辅助 =======================
        // alpha 只作可见性闸门：≥0.10 一跳实心（1f），杜绝 4×4 Bayer 棋盘网点；语义/画法保持原样。
        private static float G(float a) { return a > 0.10f ? 1f : 0f; }

        private static void Gate(float k, Action draw) { if (k > 0.10f) draw(); }

        private static void GroundSh(PxPainter p, float rx, float ry, uint col, float k)
        {
            if (k > 0.10f) p.Ellipse(0f, 1f, rx, ry, col, 1f);
        }

        private static void GroundAr(PxPainter p, float cx, float cy, float rx, float ry, int ticks, float rot,
            uint ringCol, uint tickCol, float thick, float k)
        {
            if (k <= 0.10f || rx < 2f || ry < 1f) return;
            PxStick.Ring(p, cx, cy, rx, ry, thick, ringCol, 1f, 0f, 0f, 0);
            for (int i = 0; i < ticks; i++)
            {
                float a = rot + PxMath.TAU * i / ticks;
                float cs = (float)Math.Cos(a), sn = (float)Math.Sin(a);
                p.Line(cx + cs * rx * 0.78f, cy + sn * ry * 0.78f, cx + cs * rx * 0.98f, cy + sn * ry * 0.98f, tickCol, 1f);
            }
        }

        private static void BloomS(PxPainter p, float x, float y, float r, uint cOut, uint cMid, uint cCore, float k)
        {
            if (r < 0.8f || k <= 0.10f) return;
            p.Circle(x, y, r, cOut, 1f);
            p.Circle(x, y, r * 0.72f, cMid, 1f);
            if (r > 2.2f) p.Circle(x, y, r * 0.44f, cCore, 1f);
            p.Glow(x, y, r * 1.9f, cMid, 0.32f * k);
        }

        private static void SmokeS(PxPainter p, float x, float y, float age, float k, int seed, uint col, float height = 14f)
        {
            if (k <= 0.10f || age < 0f || age > 1f) return;
            float rise = height * age;
            float sway = (PxMath.Noise(age * 3.1f, seed) - 0.5f) * 4.2f;
            const int Steps = 6;
            for (int s = 0; s <= Steps; s++)
            {
                float u = s / (float)Steps;
                float sy = y - rise * u;
                float sx = x + sway * u + (PxMath.Noise(u * 4.2f, seed + s) - 0.5f) * 1.8f * u;
                p.Circle(sx, sy, 0.8f, col, 1f);
                if (u > 0.4f) p.Dot(sx + 1.2f, sy - 0.5f, col, 1f);
            }
        }

    }
}