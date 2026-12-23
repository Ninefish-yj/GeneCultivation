using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔滴·弹灼（px-tech-rongdi_tanzhuo）：指尖凝出一滴暗红弹出去，落上甲面还是软的，不炸不响，只一个点慢慢烫进去。
    /// 自绘重做（暗红橙 8 阶，204×136 / 1.6s / 30fps / 贴地，落点拍 f20=0.667s）。
    /// 分镜：指尖（左侧）暗红熔滴由小凝大、两缕小火舌托着它（0–0.25s）→ 弹出：饱满暗红熔滴带亮核，
    /// 拖 4 粒火绒与两缕后曳尾迹沿弧线飞向右侧甲面（0.25–0.667s）→ 落上甲面：只一摊「软」的熔滴摊开（宽扁水滴，无闪光无冲击）
    /// → 慢慢烫进去：焦圈一圈圈扩开、熔心缩小下陷变暗、四颗气泡依次鼓起破裂、两缕实心烟团升起飘散、
    /// 甲面热辉随呼吸脉动、甲沿小块崩起 → 尾段甲面余热暗红波纹仍在一圈圈推开。全程克制不炸，实心落色。
    /// </summary>
    public sealed class PxTechRongdiTanzhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rongdi_tanzhuo", "熔滴·弹灼", 204, 136, 102, 112, 1.6f, 30, "ground");

        private const float TFly = 0.25f;                      // 凝滴完成、弹出
        private const float HitTime = 20f / 30f;               // 0.667s 落上甲面
        private const float X0 = -42f, Y0 = -44f;              // 指尖凝滴点
        private const float XT = 44f, YT = -36f;               // 甲面落点

        // 暗红橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351308");
        private static readonly uint C2 = PxColor.Hex("#531C0B");
        private static readonly uint C3 = PxColor.Hex("#923111");
        private static readonly uint C4 = PxColor.Hex("#D04919");
        private static readonly uint C5 = PxColor.Hex("#FF5A1F");
        private static readonly uint C6 = PxColor.Hex("#FFB186");
        private static readonly uint C7 = PxColor.Hex("#FFDAC3");
        private static readonly uint[] Spark = { PxColor.Hex("#FFDAC3"), PxColor.Hex("#FF9D40"), PxColor.Hex("#FF5A1F"), PxColor.Hex("#DA4616") };

        private readonly int _seed = 3131;
        private float _t;

        public void Update(float dt) { _t += dt; }

        // ======================= 背层：甲面 + 焦圈 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            // 右侧甲面（落到哪块甲上）：暗铜圆角甲板，从开场就在（淡入 0.12s）
            float kIn = 0.35f + 0.65f * PxMath.Smooth(0f, 0.14f, t);
            DrawPlate(p, XT, YT, kIn);
            // 甲面下的淡影
            p.Ellipse(XT, 1f, 22f, 4.5f, C1, 1f);

            float age = t - HitTime;
            if (age < 0f) return;
            // 焦圈：一圈圈慢慢烫开（先是暗焦，再透红边）
            float q = PxMath.Smooth(0.05f, 0.90f, age);
            float rx = 5f + 10.5f * q, ry = 2.4f + 4.2f * q;
            p.Ellipse(XT, YT + 0.5f, rx + 2.4f, ry + 1.4f, C1, 1f);
            p.Ellipse(XT, YT + 0.5f, rx, ry, C2, 1f);
            if (q < 1f) p.Ellipse(XT, YT + 0.5f, rx * 0.72f, ry * 0.72f, C3, 1f);
        }

        /// <summary>一块甲面：暗铜描边 + 甲身 + 上棱亮边 + 两颗甲钉。</summary>
        private static void DrawPlate(PxPainter p, float cx, float cy, float k)
        {
            float w = 22f * (0.7f + 0.3f * k), h = 14f * (0.7f + 0.3f * k);
            var o = new[]
            {
                new[] { cx - w, cy - h + 4f }, new[] { cx - w + 5f, cy - h }, new[] { cx + w - 4f, cy - h },
                new[] { cx + w, cy - h + 4f }, new[] { cx + w, cy + h - 4f }, new[] { cx + w - 5f, cy + h },
                new[] { cx - w + 5f, cy + h }, new[] { cx - w, cy + h - 4f }
            };
            p.Poly(o, C0, 1f);
            float w2 = w - 2f, h2 = h - 2f;
            var i = new[]
            {
                new[] { cx - w2, cy - h2 + 4f }, new[] { cx - w2 + 5f, cy - h2 }, new[] { cx + w2 - 4f, cy - h2 },
                new[] { cx + w2, cy - h2 + 4f }, new[] { cx + w2, cy + h2 - 4f }, new[] { cx + w2 - 5f, cy + h2 },
                new[] { cx - w2 + 5f, cy + h2 }, new[] { cx - w2, cy + h2 - 4f }
            };
            p.Poly(i, C2, 1f);
            var top = new[]
            {
                new[] { cx - w2 + 2f, cy - h2 + 4f }, new[] { cx - w2 + 6f, cy - h2 + 1f },
                new[] { cx + w2 - 5f, cy - h2 + 1f }, new[] { cx + w2 - 2f, cy - h2 + 4f }
            };
            p.Poly(top, C3, 1f);
            p.Line(cx - w2 + 7f, cy - h2 + 2.8f, cx + w2 - 7f, cy - h2 + 2.8f, C4, 1f);
            p.Line(cx - w2 + 6f, cy - h2 + 3.8f, cx + w2 - 12f, cy - h2 + 3.8f, C3, 1f);
            p.Dot(cx - w2 + 4f, cy - h2 + 6f, C4, 1f);
            p.Dot(cx + w2 - 4f, cy - h2 + 6f, C4, 1f);
            p.Dot(cx - w2 + 4f, cy + h2 - 5f, C3, 1f);
            p.Dot(cx + w2 - 4f, cy + h2 - 5f, C3, 1f);
            // 甲面中部一道铜棱
            p.Line(cx - w2 + 6f, cy + 3f, cx + w2 - 6f, cy + 3f, C3, 1f);
        }

        // ======================= 前层：凝滴 → 弹出 → 落甲慢烫 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            if (t < TFly) { DrawGather(p, t); return; }
            if (t < HitTime) { DrawFlight(p, t); return; }
            DrawSizzle(p, t - HitTime, t);
        }

        /// <summary>指尖凝滴：暗红熔滴由小凝大，两缕细火舌托在底部，一粒火绒绕它打转。</summary>
        private void DrawGather(PxPainter p, float t)
        {
            float u = PxMath.Seg(t, 0f, TFly);
            float e = PxMath.OutCubic(u);
            float cx = X0, cy = Y0;
            float r = 1.2f + 4.4f * e;
            // 指尖烘着的两缕火舌（托着熔滴）
            float fh = 8f + 6f * e;
            PxTechFamKit.SolidFlame(p, cx - 5f, cy + 7f, fh, 5.4f, 1.6f + 0.8f * (float)Math.Sin(t * 26f), 0.8f, t, _seed + 3, C2, C4, C5, 1f);
            PxTechFamKit.SolidFlame(p, cx + 5f, cy + 7f, fh * 0.86f, 5.0f, -1.4f + 0.8f * (float)Math.Sin(t * 26f + 1.4f), 0.8f, t, _seed + 5, C2, C4, C5, 1f);
            // 熔滴本体：暗红壳 → 橙红 → 亮心 → 白热点
            p.Circle(cx, cy, r + 1.0f, C1, 1f);
            p.Circle(cx, cy, r, C2, 1f);
            p.Circle(cx - 0.3f, cy - 0.4f, r * 0.74f, C3, 1f);
            if (r > 2.2f) p.Circle(cx - 0.6f, cy - 0.9f, r * 0.44f, C4, 1f);
            if (r > 3.2f) p.Circle(cx - 0.6f, cy - 0.9f, r * 0.24f, C5, 1f);
            if (r > 4.2f) p.Dot(cx - 0.8f, cy - 1.2f, C6, 1f);
            p.Glow(cx, cy, 9f + 4f * e, C4, 0.30f * e);
            // 绕滴一粒火绒
            float a = t * 14f;
            p.Dot(cx + (float)Math.Cos(a) * (r + 5f), cy + (float)Math.Sin(a) * (r + 3.5f) * 0.8f, C4, 1f);
        }

        /// <summary>弹出：暗红熔滴带亮核与后曳细火，沿微拱弧线飞向甲面；4 粒火绒 + 两缕尾迹。</summary>
        private void DrawFlight(PxPainter p, float t)
        {
            float u = PxMath.Seg(t, TFly, HitTime);
            float x = X0 + (XT - X0) * u;
            float y = Y0 + (YT - Y0) * u - 17f * (float)Math.Sin(Math.PI * u);
            // 拖尾：四粒火绒沿抛物线落后 + 尾迹
            for (int i = 1; i <= 4; i++)
            {
                float uu = u - 0.045f * i;
                if (uu < 0f) continue;
                float ex = X0 + (XT - X0) * uu;
                float ey = Y0 + (YT - Y0) * uu - 17f * (float)Math.Sin(Math.PI * uu);
                uint ec = i == 1 ? C4 : i == 2 ? C3 : C2;
                p.Dot(ex, ey, ec, 1f);
                if (i == 1) { p.Dot(ex + 1f, ey - 1f, C5, 1f); }
                if (i <= 2) p.Dot(ex - 1.5f, ey + 1f, C2, 1f);
            }
            // 后曳两缕细火（朝左后方拖）
            float wag = 2f * (float)Math.Sin(t * 34f);
            for (int j = 0; j < 2; j++)
            {
                float oy = (j == 0 ? -2.6f : 2.6f);
                p.Line(x - 4f, y + oy * 0.6f, x - 12f, y + oy + wag + 1.5f, C3, 1f);
                p.Line(x - 12f, y + oy + wag + 1.5f, x - 18f, y + oy * 0.4f + wag * 1.4f, C2, 1f);
                p.Dot(x - 17f, y + oy * 0.5f + wag * 1.3f, C4, 1f);
            }
            // 熔滴本体（略朝右拉长）
            p.Ellipse(x, y, 5.8f, 4.8f, C1, 1f);
            p.Ellipse(x, y, 4.9f, 4.0f, C2, 1f);
            p.Ellipse(x - 0.3f, y - 0.3f, 3.7f, 3.0f, C3, 1f);
            p.Ellipse(x - 0.6f, y - 0.6f, 2.3f, 1.9f, C4, 1f);
            p.Circle(x - 0.8f, y - 0.8f, 1.2f, C5, 1f);
            p.Dot(x - 1f, y - 1.2f, C6, 1f);
            p.Glow(x, y, 11f, C4, 0.30f);
        }

        /// <summary>落上甲面后的慢烫：先摊成一滩软的（窄幅外摊无闪光），随后焦圈扩、熔心缩、冒小泡、起细烟、余热波纹。</summary>
        private void DrawSizzle(PxPainter p, float age, float t)
        {
            float q = PxMath.Smooth(0.05f, 0.90f, age);
            // 刚落到甲面的一小摊「软的」：宽扁暗红水滴，轻轻外摊（无闪光、无冲击）
            if (age < 0.22f)
            {
                float s = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.10f));
                float rx = 6.5f + 3.5f * s, ry = 3.4f + 1.2f * s;
                p.Ellipse(XT, YT + 0.5f, rx + 1.2f, ry + 1.0f, C1, 1f);
                p.Ellipse(XT, YT + 0.5f, rx, ry, C3, 1f);
                p.Ellipse(XT - 0.5f, YT, rx * 0.66f, ry * 0.62f, C4, 1f);
                p.Ellipse(XT - 0.8f, YT - 0.4f, rx * 0.34f, ry * 0.36f, C5, 1f);
                p.Dot(XT - 1f, YT - 0.8f, C6, 1f);
                // 甲面上贴开的薄薄一圈晕（暗红、不亮）
                if (age < 0.16f)
                {
                    float rq = age / 0.16f;
                    float rr = 9f + 8f * rq;
                    PxTechFamKit.GroundBand(p, XT, YT + 0.5f, rr, rr * 0.38f, 0.82f, C2, C3, C3, 1f);
                }
            }

            // 熔心：慢慢缩小、下陷、变暗（越烫越深）
            float sink = 1.8f * q;
            float rr0 = 3.9f * (1f - 0.42f * q);
            float cy = YT + 0.5f + sink;
            if (age < 0.92f)
            {
                p.Circle(XT, cy, rr0 + 0.9f, C2, 1f);
                p.Circle(XT, cy, rr0, C4, 1f);
                uint coreC = q < 0.45f ? C6 : q < 0.78f ? C5 : C4;
                if (rr0 > 1.9f) p.Circle(XT - 0.3f, cy - 0.4f, rr0 * 0.52f, coreC, 1f);
                if (q < 0.6f && rr0 > 2.4f) p.Dot(XT - 0.5f, cy - 0.7f, C7, 1f);
                p.Glow(XT, cy, 9f - 2f * q, C4, 0.28f - 0.16f * q);
            }
            else
            {
                // 烫完：只留一个暗红烫点
                p.Circle(XT, cy, 2.2f, C2, 1f);
                p.Circle(XT, cy, 1.4f, C3, 1f);
                p.Dot(XT - 0.3f, cy - 0.3f, C4, 1f);
            }

            // 四颗小泡：依次冒出、破掉（0.12 / 0.32 / 0.52 / 0.72s）
            float[] bub = { 0.12f, 0.32f, 0.52f, 0.72f };
            for (int i = 0; i < bub.Length; i++)
            {
                float ba = age - bub[i];
                if (ba < 0f || ba > 0.22f) continue;
                float bx = XT + (i - 1.5f) * 2.6f + 1.6f * (float)Math.Sin(i * 2.3f);
                float by = cy - 1f - 5f * PxMath.OutQuad(PxMath.Seg(ba, 0f, 0.16f));
                if (ba < 0.14f)
                {
                    p.Dot(bx, by, C4, 1f);
                    p.Dot(bx, by - 1f, C5, 1f);
                }
                else
                {
                    float pk = (ba - 0.14f) / 0.08f;
                    p.Dot(bx - 1.6f - 2f * pk, by, C4, 1f);
                    p.Dot(bx + 1.6f + 2f * pk, by - 0.5f, C4, 1f);
                    p.Dot(bx, by - 1.5f - 1.5f * pk, C3, 1f);
                }
            }

            // 两缕实心烟团：依次鼓起三节上浮、飘散（暗暖色，不用网点）
            if (age > 0.18f)
            {
                for (int s = 0; s < 2; s++)
                {
                    float cyc = PxMath.Fract(age * 1.20f + s * 0.45f);
                    float sx = XT + (s == 0 ? -4f : 4f) + 3f * (float)Math.Sin(cyc * 6f + s);
                    for (int j = 0; j < 3; j++)
                    {
                        float u = PxMath.Fract(cyc + j * 0.33f);
                        float sy = YT - 6f - 17f * u;
                        float sr = 2.8f - 1.5f * u;
                        if (sr < 0.8f) continue;
                        p.Circle(sx, sy, sr, C2, 1f);
                        p.Circle(sx - 0.8f, sy - 0.8f, sr * 0.55f, C3, 1f);
                    }
                }
            }

            // 烫点上几缕小火舌：随烫点呼吸节拍起熄（起时整片舔出、熄时整片缩回），把余热撑到尾段
            if (age < 0.92f)
            {
                float beat = 0f;
                for (int bi = 0; bi < 5; bi++)
                {
                    float b0 = 0.10f + bi * 0.22f;
                    beat = Math.Max(beat, PxStick.Pulse(age, b0, 0.05f, 0.07f, 0.16f));
                }
                // 节拍热圈：随呼吸在甲面烫开一圈实心窄环
                if (beat > 0.08f)
                {
                    float rr = 5f + 9f * beat;
                    PxTechFamKit.GroundBand(p, XT, YT + 0.5f, rr, rr * 0.38f, 0.72f, C2, C4, C5, 1f);
                }
                for (int i = 0; i < 8; i++)
                {
                    float flick = 0.75f + 0.5f * (0.5f + 0.5f * (float)Math.Sin(t * 13f + i * 2.1f));
                    float h = 2f + 17f * beat * flick;
                    if (h < 2.8f) continue;
                    float fx = XT + (i - 3.5f) * 2.6f;
                    PxTechFamKit.SolidFlame(p, fx, YT - 14f, h, 6f, (i - 3.5f) * 0.8f, 0.8f, t,
                        _seed + 90 + i, C3, C5, C6, 1f);
                }
                // 节拍上溅出的细小火星（不炸，短拖线）
                PxStick.Sparks(p, XT, YT - 8f, t, HitTime + 0.30f, 0.40f, 8, -2.4f, 0.8f, 18f, 46f, 30f,
                    _seed + 100, Spark, 1f, 1.4f, 0f);
                PxStick.Sparks(p, XT, YT - 8f, t, HitTime + 0.70f, 0.40f, 8, -2.4f, 0.8f, 18f, 46f, 30f,
                    _seed + 101, Spark, 1f, 1.4f, 0f);
            }

            // 甲面热辉随呼吸脉动：上棱一道亮线 + 两粒甲钉随拍明灭
            if (age > 0.05f && age < 0.9f)
            {
                float tw = 0.5f + 0.5f * (float)Math.Sin(t * 10f);
                if (tw > 0.35f)
                {
                    p.Dot(XT - 9f, YT - 4f, tw > 0.7f ? C5 : C4, 1f);
                    p.Dot(XT + 10f, YT - 5f, tw > 0.7f ? C5 : C4, 1f);
                }
            }

            // 甲沿小块崩起：落点两侧各一小片翘起的甲屑
            if (age > 0.25f && age < 0.85f)
            {
                p.Poly(new[]
                {
                    new[] { XT - 13f, YT + 3f }, new[] { XT - 10f, YT + 2f }, new[] { XT - 11f, YT + 5.5f }
                }, C3, 1f);
                p.Poly(new[]
                {
                    new[] { XT + 13f, YT + 2f }, new[] { XT + 10f, YT + 3f }, new[] { XT + 11f, YT + 5.5f }
                }, C2, 1f);
            }

            // 尾段余热：甲面暗红波纹一圈圈推开，直到最后一帧
            if (age > 0.5f)
            {
                for (int r = 0; r < 2; r++)
                {
                    float rc = PxMath.Fract((age - 0.5f) * 0.8f + r * 0.5f);
                    float rr = 4f + 11f * rc;
                    uint rcC = rc < 0.6f ? C3 : C2;
                    PxTechFamKit.GroundBand(p, XT, YT + 0.5f, rr, rr * 0.36f, 0.84f, C1, rcC, C3, 1f);
                }
            }

            // 甲面旁边两粒暗红火绒微闪（不炸）
            if (age > 0.05f && age < 0.9f)
            {
                float fk = 1f - PxMath.Seg(age, 0.3f, 0.9f);
                float tw = 0.5f + 0.5f * (float)Math.Sin(t * 16f);
                if (tw > 0.35f)
                {
                    p.Dot(XT - 9f - 2f * q, YT - 4f - 3f * q, C4, 1f);
                    p.Dot(XT + 10f + 1.5f * q, YT - 5f - 2f * q, tw > 0.7f ? C5 : C4, 1f);
                }
                p.Dot(XT - 10f - 3f * q, YT - 6f - 4f * q, C3, 1f);
            }
        }
    }
}
