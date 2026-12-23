using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 狱火·压气（tq_yuhuo_yaqi）：sprite_020「狱火」·「一簇压着火气的暗焰拍在对手身上，不烧皮肉，先压他的气力，挨上一拳，人先矮了半截」。
    /// 自绘重做（暗血红 8 阶，204×136 / 1.8s / 30fps / 贴地，拍上拍 f13=0.433s）。
    /// 分镜：左手边一簇被压紧的暗焰越攥越实——深红厚团 + 团内透出的亮红筋 + 三圈向内的压弧（0–0.30s）→ 一拍甩出：
    /// 暗焰团拖着三道暗红尾线拍到对面（0.30–0.433s）→ 不炸开：团一摊成厚重的暗红压顶，自上而下压气——
    /// 一道往下的压弧 + 四条下垂的焰裙，中段两道往下的压条一下一下往下按，脚下一圈气被挤得平贴外扩、
    /// 火星从脚底被挤出 → 越压越低（人矮了半截），最后压顶散成几粒暗红余烬上浮收尾。
    /// 全程实心绘制，不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechYuhuoYaqi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yuhuo_yaqi", "狱火·压气", 204, 136, 102, 112, 1.8f, 30, "ground");

        private const float TFly = 0.30f;                      // 暗焰团拍出
        private const float HitTime = 13f / 30f;               // 0.433s 拍上对手
        private const float X0 = -48f, Y0 = -42f;              // 起手暗焰团
        private const float XT = 34f, YT = -44f;               // 拍上位置（胸口）
        private const float TGone0 = 1.15f, TGone1 = 1.83f;    // 收尾淡出（延到整段末尾）

        // 暗血红 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#350F0B");
        private static readonly uint C2 = PxColor.Hex("#531511");
        private static readonly uint C3 = PxColor.Hex("#92251C");
        private static readonly uint C4 = PxColor.Hex("#D0352B");
        private static readonly uint C5 = PxColor.Hex("#FF3B39");
        private static readonly uint C6 = PxColor.Hex("#FFA491");
        private static readonly uint C7 = PxColor.Hex("#FFD4C9");
        private static readonly uint[] Spark = { PxColor.Hex("#FFD4C9"), PxColor.Hex("#FF8E4C"), PxColor.Hex("#FF3B39"), PxColor.Hex("#DA3624") };

        private readonly int _seed = 3690;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Settle { get { return 1f - PxMath.Smooth(TGone0, TGone1, _t); } }

        /// <summary>两下「往下按」的脉冲（0.36s 与 0.64s 各一下），用于压顶与压条的下沉。</summary>
        private float PressPulse(float age)
        {
            float p = 0f;
            p += PxStick.Pulse(age, 0.36f, 0.06f, 0.05f, 0.16f);
            p += PxStick.Pulse(age, 0.64f, 0.06f, 0.05f, 0.16f);
            return Math.Min(1f, p);
        }

        // ======================= 背层：脚下一圈被压平的气（贴地暗红环） =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float settle = Settle;
            if (t < HitTime || settle <= 0.01f) return;
            float age = t - HitTime;
            float q = PxMath.Seg(age, 0.02f, 0.42f);
            float rx = 16f + 18f * PxMath.OutCubic(q);
            // 脚下压实的暗红印
            PxCharBrush.Patch(p, XT, 0.5f, 20f + 5f * q, 6.2f, _seed + 3, C1, C0, C3, 0.30f * settle);
            // 被挤平外扩的气环（暗红、低平，越扩越细）
            uint mid = q < 0.5f ? C3 : C2;
            uint hot = q < 0.5f ? C5 : C4;
            PxTechFamKit.GroundBand(p, XT, 0.5f, rx, rx * 0.32f, 0.80f, C1, mid, hot, 1f);
            p.Glow(XT, 0f, 22f, C3, 0.22f * settle);
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            float settle = Settle;

            if (t < TFly) { DrawGather(p, t); return; }
            if (t < HitTime) { DrawFly(p, t); return; }

            float age = t - HitTime;
            if (settle > 0.01f)
            {
                DrawSplat(p, age);
                if (age > 0.04f) DrawPressLid(p, age, t, settle);
                DrawBaseSqueeze(p, age, t, settle);
            }
            DrawAfterEmbers(p, age, t, settle);
        }

        /// <summary>起手：一簇被压紧的暗焰越攥越实。深红厚团（三层实心圆）+ 团内三根透出来的亮红筋 + 三圈向内压的弧。</summary>
        private void DrawGather(PxPainter p, float t)
        {
            float u = PxMath.Seg(t, 0f, TFly);
            float e = PxMath.OutCubic(u);
            float cx = X0, cy = Y0;
            float r = 8.5f + 5.5f * e;       // 越攥越紧实、略缩
            // 团外三圈向内收的压弧（脉动）
            for (int j = 0; j < 3; j++)
            {
                float cyc = PxMath.Fract(u * 1.3f + j * 0.33f);
                float rr = r + 12f - 9f * cyc;
                uint col = cyc < 0.4f ? C4 : C3;
                PxStick.Arc(p, cx, cy - 2f, rr, 0.18f * (float)Math.PI, 0.82f * (float)Math.PI, col, 1f, 0.5f, 2.2f * (1f - 0.4f * cyc));
            }
            // 贴团边被压进去的两缕暗焰舌（左右各一，向团心弯）
            float fh = 9f + 4f * e;
            PxTechFamKit.SolidFlame(p, cx - r * 0.82f, cy + r * 0.7f, fh, 6.4f, 3.4f, 0.8f, t, _seed + 3, C2, C4, C5, 1f);
            PxTechFamKit.SolidFlame(p, cx + r * 0.82f, cy + r * 0.7f, fh * 0.9f, 6.0f, -3.4f, 0.8f, t, _seed + 5, C2, C4, C5, 1f);
            // 暗焰厚团：三层实心（被压实的暗红，而不是亮焰）
            p.Circle(cx, cy, r + 1.6f, C0, 1f);
            p.Circle(cx, cy, r + 0.6f, C1, 1f);
            p.Circle(cx, cy, r, C2, 1f);
            p.Circle(cx - 0.5f, cy - 0.8f, r * 0.74f, C3, 1f);
            p.Circle(cx - 0.8f, cy - 1.2f, r * 0.46f, C4, 1f);
            // 团内三根透出的亮红筋（锯齿折线，随攥紧变亮）
            uint vein = e > 0.6f ? C5 : C4;
            uint veinHi = e > 0.75f ? C6 : C5;
            p.Line(cx - r * 0.62f, cy - r * 0.2f, cx - r * 0.2f, cy - r * 0.48f, vein, 1f);
            p.Line(cx - r * 0.2f, cy - r * 0.48f, cx + r * 0.16f, cy - r * 0.14f, vein, 1f);
            p.Line(cx + r * 0.16f, cy - r * 0.14f, cx + r * 0.58f, cy - r * 0.34f, vein, 1f);
            p.Line(cx - r * 0.44f, cy + r * 0.32f, cx - r * 0.05f, cy + r * 0.1f, vein, 1f);
            p.Line(cx - r * 0.05f, cy + r * 0.1f, cx + r * 0.4f, cy + r * 0.36f, vein, 1f);
            p.Dot(cx - r * 0.2f, cy - r * 0.48f, veinHi, 1f);
            p.Dot(cx + r * 0.16f, cy - r * 0.14f, veinHi, 1f);
            p.Dot(cx - r * 0.05f, cy + r * 0.1f, veinHi, 1f);
            p.Glow(cx, cy, r * 1.9f, C4, 0.30f * e);
            // 两粒被吸进团里的暗红火绒
            for (int i = 0; i < 2; i++)
            {
                float a = i * 3.1f + t * 6f;
                float rr = r + 15f * (1f - 0.72f * e);
                p.Dot(cx + (float)Math.Cos(a) * rr, cy + (float)Math.Sin(a) * rr * 0.7f, i == 0 ? C4 : C3, 1f);
            }
        }

        /// <summary>拍出：压紧的暗焰团拖着三道暗红尾线直拍到对面。</summary>
        private void DrawFly(PxPainter p, float t)
        {
            float u = PxMath.Seg(t, TFly, HitTime);
            float cx = X0 + (XT - X0) * u;
            float cy = Y0 + (YT - Y0) * u;
            // 三道尾线（后方拖长）
            for (int i = 0; i < 3; i++)
            {
                float oy = (i - 1) * 5.4f;
                float len = 14f + 6f * i;
                p.Line(cx - 7f, cy + oy, cx - 7f - len, cy + oy * 0.8f, i == 1 ? C4 : C3, 1f);
                p.Line(cx - 7f - len, cy + oy * 0.8f, cx - 9f - len, cy + oy * 0.5f, C2, 1f);
            }
            // 拖尾两粒暗红火绒
            p.Dot(cx - 17f, cy - 2f, C3, 1f);
            p.Dot(cx - 24f, cy + 2f, C2, 1f);
            // 团本体
            float r = 12.6f;
            p.Circle(cx, cy, r + 1.6f, C0, 1f);
            p.Circle(cx, cy, r + 0.6f, C1, 1f);
            p.Circle(cx, cy, r, C2, 1f);
            p.Circle(cx - 0.5f, cy - 0.8f, r * 0.72f, C3, 1f);
            p.Circle(cx - 0.8f, cy - 1.2f, r * 0.44f, C4, 1f);
            uint vein = C5;
            p.Line(cx - r * 0.6f, cy - r * 0.18f, cx - r * 0.18f, cy - r * 0.46f, vein, 1f);
            p.Line(cx - r * 0.18f, cy - r * 0.46f, cx + r * 0.16f, cy - r * 0.12f, vein, 1f);
            p.Line(cx + r * 0.16f, cy - r * 0.12f, cx + r * 0.56f, cy - r * 0.32f, vein, 1f);
            p.Line(cx - r * 0.42f, cy + r * 0.3f, cx - r * 0.04f, cy + r * 0.1f, vein, 1f);
            p.Line(cx - r * 0.04f, cy + r * 0.1f, cx + r * 0.38f, cy + r * 0.34f, vein, 1f);
            p.Dot(cx + 0.2f, cy - r * 0.3f, C6, 1f);
            p.Glow(cx, cy, 24f, C4, 0.34f);
        }

        /// <summary>拍上：暗焰团「摊」在对面胸口（不炸开），只把外圈摊宽一层。</summary>
        private void DrawSplat(PxPainter p, float age)
        {
            if (age > 0.22f) return;
            float k = 1f - PxMath.Seg(age, 0.06f, 0.22f);
            float rx = 13f + 5f * PxMath.OutCubic(PxMath.Seg(age, 0f, 0.10f));
            float ry = 12.5f - 2.5f * PxMath.Seg(age, 0f, 0.10f);
            // 四枚向外摊开的短暗焰（不是芒刺，是压出来的一圈厚晕）
            for (int i = 0; i < 4; i++)
            {
                float a = 0.6f + i * 0.655f;
                float cs = (float)Math.Cos(a), sn = (float)Math.Sin(a);
                float d0 = 10f, d1 = 15f + 5f * (1f - k);
                PxStick.Seg(p, XT + cs * d0, YT + sn * d0 * 0.85f, XT + cs * d1, YT + sn * d1 * 0.85f, 3, C3, 1f);
                p.Line(XT + cs * d0, YT + sn * d0 * 0.85f, XT + cs * (d0 + (d1 - d0) * 0.6f), YT + sn * (d0 + (d1 - d0) * 0.6f) * 0.85f, C5, 1f);
            }
            p.Ellipse(XT, YT, rx + 1.6f, ry + 1.4f, C0, 1f);
            p.Ellipse(XT, YT, rx + 1.0f, ry + 0.8f, C1, 1f);
            p.Ellipse(XT, YT, rx, ry, C2, 1f);
            p.Ellipse(XT - 0.5f, YT - 0.8f, rx * 0.72f, ry * 0.72f, C3, 1f);
            p.Ellipse(XT - 0.8f, YT - 1.0f, rx * 0.44f, ry * 0.44f, C4, 1f);
            p.Line(XT - 6f, YT - 2f, XT - 2f, YT - 5f, C5, 1f);
            p.Line(XT - 2f, YT - 5f, XT + 2f, YT - 2f, C5, 1f);
            p.Line(XT + 2f, YT - 2f, XT + 6f, YT - 5f, C5, 1f);
            p.Dot(XT - 2f, YT - 5f, C6, 1f);
            p.Dot(XT, YT - 2f, C6, 1f);
            p.Glow(XT, YT, 24f, C4, 0.36f * (0.5f + 0.5f * k));
        }

        /// <summary>压顶：向下压的粗弧「盖」自胸口往下按，弧下垂四条焰裙、中间两道往下按的压条（两下脉冲）。</summary>
        private void DrawPressLid(PxPainter p, float age, float t, float settle)
        {
            float lidK = PxMath.OutCubic(PxMath.Seg(age, 0.03f, 0.20f));
            if (lidK <= 0.01f) return;
            float pulse = PressPulse(age);
            float lidY = YT - 6f + (24f * lidK) + 5f * pulse;   // 往下按
            float w = 22f + 2f * lidK;
            float a = settle;
            // 盖的厚度用三层实心弧叠出：暗红厚底 → 红 → 亮红边
            uint cOut = settle > 0.6f ? C2 : C1;
            uint cMid = settle > 0.6f ? C3 : C2;
            uint cHi = settle > 0.35f ? C5 : C3;
            PxStick.Arc(p, XT, lidY - 7f, w + 2f, 0.10f * (float)Math.PI, 0.90f * (float)Math.PI, cOut, 1f, 0.42f, 6.5f * a);
            PxStick.Arc(p, XT, lidY - 7f, w, 0.14f * (float)Math.PI, 0.86f * (float)Math.PI, cMid, 1f, 0.42f, 4.4f * a);
            PxStick.Arc(p, XT, lidY - 7f, w, 0.20f * (float)Math.PI, 0.80f * (float)Math.PI, cHi, 1f, 0.42f, 1.8f * a);

            // 四条下垂的焰裙（向下垂的暗红火舌，随脉冲抖）
            for (int i = 0; i < 4; i++)
            {
                float uu = (i + 0.5f) / 4f;
                float an = (0.22f + 0.56f * uu) * (float)Math.PI;
                float bx = XT + (float)Math.Cos(an) * w;
                float by = lidY - 7f + (float)Math.Sin(an) * w * 0.42f + 3f;
                float h = (8f + 4f * (float)Math.Sin(t * 11f + i * 1.7f) + 4f * pulse) * settle;
                if (h < 2f) continue;
                var sk = new[]
                {
                    new[] { bx - 4.2f, by - 1f }, new[] { bx + 4.2f, by - 1f }, new[] { bx + 1.2f, by + h * 0.55f }, new[] { bx, by + h }
                };
                p.Poly(sk, C3, 1f);
                var skIn = new[]
                {
                    new[] { bx - 2.2f, by - 1f }, new[] { bx + 2.2f, by - 1f }, new[] { bx + 0.6f, by + h * 0.5f }, new[] { bx, by + h * 0.82f }
                };
                p.Poly(skIn, i % 2 == 0 ? C4 : C5, 1f);
                p.Dot(bx, by + h - 1f, C6, 1f);
            }

            // 中间一道往下的粗压柱 + 下方两道向下的压纹「∨」：一下一下往下按（两下脉冲时再沉一截）
            float drop = 6f * lidK + 8f * pulse;
            {
                float y0 = lidY + 2f, y1 = y0 + (12f + drop) * settle;
                if (y1 - y0 > 4f)
                {
                    PxStick.Seg(p, XT, y0, XT, y1, 5, C3, 1f);
                    PxStick.Seg(p, XT, y0, XT, y1, 3, C4, 1f);
                    p.Line(XT, y0, XT, y1 - 1f, C5, 1f);
                    // 下端往下的三角尖头（压）
                    var tip = new[]
                    {
                        new[] { XT - 4.5f, y1 - 1f }, new[] { XT + 4.5f, y1 - 1f }, new[] { XT, y1 + 6f }
                    };
                    p.Poly(tip, C4, 1f);
                    var tipIn = new[]
                    {
                        new[] { XT - 2.2f, y1 - 1f }, new[] { XT + 2.2f, y1 - 1f }, new[] { XT, y1 + 3.5f }
                    };
                    p.Poly(tipIn, C6, 1f);
                    // 压柱下端两侧的向下压纹
                    for (int i = -1; i <= 1; i += 2)
                    {
                        float cx0 = XT + i * 7.5f;
                        float yy0 = y1 - 1f + (i == 0 ? 0f : 0f);
                        p.Line(cx0 - 3f, yy0, cx0, yy0 + 4f, C4, 1f);
                        p.Line(cx0, yy0 + 4f, cx0 + 3f, yy0, C4, 1f);
                    }
                }
            }
            p.Glow(XT, lidY + 6f, 26f, C4, 0.22f * settle);
        }

        /// <summary>脚下一圈气被压得平贴外扩，火星从脚底两侧被挤出来。</summary>
        private void DrawBaseSqueeze(PxPainter p, float age, float t, float settle)
        {
            if (age < 0.06f) return;
            float q = PxMath.Seg(age, 0.06f, 0.40f);
            // 两侧被挤出去的火星（短横线 + 亮点）
            for (int i = 0; i < 6; i++)
            {
                float dir = (i % 2 == 0) ? -1f : 1f;
                float cyc = PxMath.Fract(age * 1.5f + i * 0.17f);
                float x0 = XT + dir * (16f + 22f * cyc);
                float y0 = -1f - 3f * (1f - cyc) * (0.4f + 0.6f * PxStick.H(_seed, i, 31));
                p.Line(x0 + dir * 5f, y0 + 0.5f, x0, y0, i % 2 == 0 ? C4 : C3, 1f);
                p.Dot(x0, y0, i % 2 == 0 ? C5 : C4, 1f);
            }
            if (q < 1f)
            {
                float rx = 18f + 16f * PxMath.OutCubic(q);
                PxTechFamKit.GroundBand(p, XT, 0.5f, rx, rx * 0.30f, 0.86f, C1, C3, C4, 1f);
            }
            PxStick.Sparks(p, XT, -2f, t, HitTime + 0.10f, 0.55f, 8, 0.02f, 0.98f * (float)Math.PI, 34f, 78f, 10f,
                _seed + 11, Spark, 0.38f, 1.6f, 0f);
        }

        /// <summary>收尾：压顶散成几粒暗红余烬慢慢上浮，还有一粒留在原地明灭。</summary>
        private void DrawAfterEmbers(PxPainter p, float age, float t, float settle)
        {
            if (age < 0.5f) return;
            float q = PxMath.Seg(age, 0.5f, TGone1 - HitTime);
            for (int i = 0; i < 6; i++)
            {
                float life = 0.7f + 0.5f * PxStick.H(_seed, i, 41);
                float cyc = PxMath.Fract((age - 0.5f) * 0.9f / life + PxStick.H(_seed, i, 42));
                float bx = XT + (PxStick.H(_seed, i, 43) - 0.5f) * 40f;
                float x = bx + 3f * (float)Math.Sin(cyc * 7f + i);
                float y = -18f - 30f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * settle, 1.5f, Spark, 0.5f);
            }
            // 收尾明灭余烬：末段也留几粒实心暗红余温点，不随 settle 归零
            float tw = 0.55f + 0.45f * (float)Math.Sin(t * 13f);
            p.Dot(XT - 2f, -3f, tw > 0.65f ? C4 : C3, 1f);
            p.Dot(XT + 3f, -2f, C3, 1f);
            p.Dot(XT - 6f, 0f, C2, 1f);
        }
    }
}