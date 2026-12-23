using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙鳞·鳞撞（tq_longlin_linchong）：sprite_118「龙鳞」·「臂上浮起细密赤鳞，人借着鳞臂向前一撞，硬邦邦顶开来势，鳞面擦过只留下一道发白的红痕」。
    /// 自绘重做（赤橙 8 阶，228×150 / 1.5s / 30fps / 贴地，撞上拍 f11=0.367s）。
    /// 分镜：一条横在身前的粗臂由肘到拳逐列「浮」起细密赤鳞（每片盾形鳞带描边/身/上缘亮边，刚浮起的更亮，0–0.20s）
    /// → 鳞臂带着身后速度线硬邦邦向前一撞（0.20–0.367s）→ 撞上：冷硬的一记短促实心顶撞 + 一圈顶开环 + 鳞片崩飞
    /// → 鳞面擦过在对手身上犁出三道「发白的红痕」（白热芯 C7 / 橙红边，先白后红再淡）→ 收臂，红痕余温明灭收尾。
    /// </summary>
    public sealed class PxTechLonglinLinchong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longlin_linchong", "龙鳞·鳞撞", 228, 150, 114, 124, 1.5f, 30, "ground");

        private const float TThrust0 = 0.20f;
        private const float HitTime = 11f / 30f;           // 0.367s 撞上
        private const float TRetract0 = 0.58f, TRetract1 = 0.96f;
        private const float TFade0 = 1.16f, TFade1 = 1.53f;

        // 赤橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351709");
        private static readonly uint C2 = PxColor.Hex("#53230D");
        private static readonly uint C3 = PxColor.Hex("#923E16");
        private static readonly uint C4 = PxColor.Hex("#D05E20");
        private static readonly uint C5 = PxColor.Hex("#FF7A2A");
        private static readonly uint C6 = PxColor.Hex("#FFBE8A");
        private static readonly uint C7 = PxColor.Hex("#FFE0C5");
        private static readonly uint[] Spark = { PxColor.Hex("#FFE0C5"), PxColor.Hex("#FFAD45"), PxColor.Hex("#FF7A2A"), PxColor.Hex("#DA561C") };

        private static readonly PxTechFamKit.Ramp ArmRamp = new PxTechFamKit.Ramp(
            PxColor.Hex("#100402"), PxColor.Hex("#53230D"), PxColor.Hex("#923E16"), PxColor.Hex("#D05E20"), PxColor.Hex("#FF7A2A"));
        private static readonly PxTechFamKit.Ramp ScaleRamp = new PxTechFamKit.Ramp(
            PxColor.Hex("#351709"), PxColor.Hex("#53230D"), PxColor.Hex("#923E16"), PxColor.Hex("#D05E20"), PxColor.Hex("#FFBE8A"));
        private static readonly PxTechFamKit.Ramp ScaleHot = new PxTechFamKit.Ramp(
            PxColor.Hex("#53230D"), PxColor.Hex("#923E16"), PxColor.Hex("#D05E20"), PxColor.Hex("#FF7A2A"), PxColor.Hex("#FFE0C5"));

        private const int Cols = 9, Rows = 4;
        private const float ArmLen = 46f;                   // 肘→拳长
        private const float ArmY = -44f;
        private readonly int _seed = 8485;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Pop { get { return PxMath.Smooth(0f, TThrust0, _t); } }
        private float Thrust { get { return PxMath.OutCubic(PxMath.Seg(_t, TThrust0, HitTime)); } }
        private float Retract { get { return PxMath.Smooth(TRetract0, TRetract1, _t); } }
        private float FadeK { get { return 1f - PxMath.Smooth(TFade0, TFade1, _t); } }
        /// <summary>肘部 x：蓄势时在左，撞出时冲前 62px，随后回收 13px。</summary>
        private float Xe { get { return -58f + 62f * Thrust - 13f * Retract; } }
        private float Xf { get { return Xe + ArmLen; } }

        // ======================= 背层：脚下淡影 =======================

        public void DrawBack(PxPainter p)
        {
            float k = FadeK;
            if (_t < 0.04f || k <= 0.01f) return;
            if (k <= 0.30f) return;
            float cx = (Xe + Xf) * 0.5f;
            p.Ellipse(cx, 0f, 30f, 4.6f, C1, 1f);
            p.Ellipse(cx + 4f, 0f, 18f, 3.0f, C2, 1f);
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            // 收臂：不做 Bayer 网点淡出（PxStick.Fade 会抖动），改为在臂身收束段用实心绘制、收束尾端整臂收走，只留抓痕与余烬
            if (FadeK > 0.42f) DrawAll(p, t);
            DrawTailResidual(p, t);
        }

        /// <summary>尾段红痕余温：收臂后沿抓痕留几粒实心暗红余烬，不随 fadeK 归零。</summary>
        private void DrawTailResidual(PxPainter p, float t)
        {
            if (t < HitTime + 0.6f) return;
            float bx = Xf + 14f, by = ArmY + 2f;
            float tw = 0.55f + 0.45f * (float)Math.Sin(t * 15f);
            p.Dot(bx + 4f, by - 6f, tw > 0.7f ? C5 : C4, 1f);
            p.Dot(bx + 9f, by + 3f, C4, 1f);
            p.Dot(bx - 1f, by + 9f, tw > 0.6f ? C5 : C4, 1f);
        }

        private void DrawAll(PxPainter p, float t)
        {
            DrawArm(p, t);
            if (t >= HitTime)
            {
                DrawHit(p, t);
                DrawScar(p, t);
            }
        }

        /// <summary>鳞臂：粗臂本体（蛇形原语）+ 四行九列赤鳞（由肘到拳逐列浮起）+ 拳端大鳞 + 撞击速度线。</summary>
        private void DrawArm(PxPainter p, float t)
        {
            float xe = Xe, xf = Xf;
            // 臂本体：暗描边粗棒，自肘到腕微斜
            PxTechFamKit.Serpent(p, (float s, out float x, out float y) =>
            {
                x = xe + (ArmLen - 3f) * s;
                y = ArmY + 4f * s;
            }, 0f, 1f, 11.5f, 10.8f, ArmRamp, 1f, 0f, 9f, 0f, 0);

            // 速度线：撞出阶段从肘后甩出 5 道短横线
            float sp = PxMath.Seg(t, TThrust0, HitTime) * (1f - 0.35f * Retract);
            if (sp > 0.02f)
            {
                for (int i = 0; i < 5; i++)
                {
                    float yy = ArmY - 10f + i * 5f;
                    float len = (14f + 12f * PxStick.H(_seed, i, 3)) * sp;
                    float x1 = xe - 3f;
                    p.Line(x1 - len, yy, x1, yy, i == 2 ? C5 : C4, 1f);
                    p.Dot(x1 - len - 1f, yy, C6, 1f);
                }
            }

            // 四行九列鳞：浮起进度按「列」推进（由肘到拳），刚浮起 6 列更亮
            float pop = Pop;
            int shown = pop >= 0.999f ? Cols : (int)Math.Floor(pop * (Cols + 1));
            int hotFrom = Math.Max(0, shown - 2);
            for (int c = 0; c < shown; c++)
            {
                float u = (c + 0.5f) / Cols;
                float bx = xe + 5f + u * (ArmLen - 15f);
                for (int r = 0; r < Rows; r++)
                {
                    float rr = r - 1.5f;
                    float y = ArmY + 4f * u + rr * 4.9f + ((c & 1) == 0 ? 1.2f : -1.2f);
                    float s = 5.5f + 0.7f * PxStick.H(_seed, c * 7 + r, 5);
                    bool hot = c >= hotFrom && pop < 0.999f;
                    // 刚浮起：微大一点、亮一阶
                    if (hot) s *= 1.14f;
                    PxTechFamKit.Scale(p, bx - (c & 1) * 1.4f, y, s, -1.5708f, hot ? ScaleHot : ScaleRamp, 1f);
                    if (hot) p.Dot(bx + 1.5f, y - 1f, C7, 1f);
                }
            }
            // 拳端：一圈更大的甲鳞（臂的「鳞面」），从中心向外扩
            if (pop > 0.55f)
            {
                float fk = PxMath.Smooth(0.55f, 0.85f, pop);
                float fx = xf + 1f, fy = ArmY + 4f;
                p.Circle(fx, fy, 11.5f * fk, C1, 1f);
                p.Circle(fx, fy, 10.2f * fk, C3, 1f);
                for (int r = -1; r <= 1; r++)
                {
                    float yy = fy + r * 6.2f * fk;
                    PxTechFamKit.Scale(p, fx - 2f, yy, 7.6f * fk, -1.5708f, r == 0 ? ScaleHot : ScaleRamp, 1f);
                }
                // 拳锋白亮点
                if (fk > 0.8f)
                {
                    p.Dot(fx + 7f, fy - 1f, C7, 1f);
                    p.Dot(fx + 6f, fy + 3f, C6, 1f);
                    p.Dot(fx + 6f, fy - 4f, C6, 1f);
                }
            }
        }

        /// <summary>撞上瞬间：冷硬的实心顶撞（短促小核，不炸开）+ 一圈顶开环 + 崩飞的四片碎鳞 + 短焰芒。</summary>
        private void DrawHit(PxPainter p, float t)
        {
            float age = t - HitTime;
            float hx = Xf + 8f, hy = ArmY + 4f;
            if (age < 0.10f)
            {
                float k = 1f - age / 0.10f;
                float r = 4f + 8f * k;
                p.Circle(hx, hy, r, C5, 1f);
                p.Circle(hx, hy, r * 0.62f, C6, 1f);
                p.Circle(hx, hy, r * 0.30f, C7, 1f);
                p.Glow(hx, hy, r * 2.2f, C5, 0.42f * k);
            }
            // 顶开的环：短促外扩（颜色逐阶换暗）
            if (age < 0.24f)
            {
                float q = age / 0.24f;
                float rr = 8f + 22f * PxMath.OutCubic(q);
                uint rc = q < 0.4f ? C6 : q < 0.72f ? C5 : C4;
                PxStick.Ring(p, hx, hy, rr, rr * 0.86f, q < 0.5f ? 2.0f : 1.2f, rc, 1f, 0.26f, 0.2f + q * 0.4f, 0);
            }
            // 六枚短焰芒（沿撞向 ±80°）
            if (age < 0.14f)
            {
                float k = 1f - age / 0.14f;
                for (int i = 0; i < 6; i++)
                {
                    float a = -1.25f + 2.5f * i / 5f;
                    float r0 = 6f + 4f * (1f - k), r1 = 12f + 10f * k;
                    float cs = (float)Math.Cos(a), sn = (float)Math.Sin(a);
                    PxStick.Seg(p, hx + cs * r0, hy + sn * r0, hx + cs * r1, hy + sn * r1, 2, C4, 1f);
                    p.Line(hx + cs * r0, hy + sn * r0, hx + cs * (r0 + (r1 - r0) * 0.6f), hy + sn * (r0 + (r1 - r0) * 0.6f), C6, 1f);
                }
            }
            // 崩飞的四片碎鳞（旋转着向外飞散，落地后停住）
            for (int i = 0; i < 4; i++)
            {
                float a = -1.9f + 1.2f * i + 0.35f * PxStick.H(_seed, i, 51);
                float sp = 70f + 70f * PxStick.H(_seed, i, 53);
                float x = hx + (float)Math.Cos(a) * sp * age;
                if (x > 100f) x = 100f - 0.3f * (x - 100f);
                float y = hy - 4f + (float)Math.Sin(a) * sp * age * 0.9f + 160f * age * age;
                if (y > -2f) y = -2f;
                float al = 1f - PxMath.Seg(age, 0.55f, 0.95f);
                if (al < 0.05f) continue;
                float rot = PxStick.H(_seed, i, 57) * 6.28f + 16f * age * (i % 2 == 0 ? 1f : -1f);
                PxTechFamKit.Scale(p, x, y, 4.8f, rot, ScaleRamp, 1f);
                p.Dot(x + 1f, y - 1f, C6, 1f);
            }
        }

        /// <summary>鳞面擦过留下的一道发白红痕：三道并排的锯齿抓痕，先白热（C7 芯）→ 转红（C5）→ 暗下去。</summary>
        private void DrawScar(PxPainter p, float t)
        {
            float age = t - HitTime;
            if (age < 0.02f) return;
            float grow = PxStick.EaseT(PxStick.Ease.Snap, PxMath.Seg(age, 0.02f, 0.11f));
            float cool = PxMath.Seg(age, 0.20f, 0.95f);
            float fade = 1f - PxMath.Seg(age, 0.82f, 1.08f);
            if (grow < 0.02f || fade < 0.02f) return;

            // 痕的位置：擦在对手身前（撞点右前方一点），三道从左上斜向右下的抓痕
            float bx = Xf + 14f, by = ArmY + 2f;
            uint edgeC = cool < 0.5f ? C5 : cool < 0.8f ? C4 : C3;
            uint coreC = cool < 0.25f ? C7 : cool < 0.55f ? C6 : cool < 0.85f ? C5 : C4;
            uint outerC = cool < 0.45f ? C4 : C3;
            for (int k = 0; k < 3; k++)
            {
                float ox = k * 5.4f;
                // 三道抓痕：上段略弯、下段收尖
                float[] xs = { bx + ox - 2f, bx + ox + 1.5f, bx + ox + 0.5f, bx + ox - 3f };
                float[] ys = { by - 15f, by - 5f, by + 4f, by + 15f };
                int segs = 4;
                for (int s = 1; s < segs; s++)
                {
                    float q0 = (s - 1) / (float)(segs - 1), q1 = s / (float)(segs - 1);
                    if (q1 > grow + 0.01f) break;
                    float x0 = xs[s - 1], y0 = ys[s - 1], x1 = xs[s], y1 = ys[s];
                    // 外晕（橙红粗线）→ 白热芯（细线）
                    PxStick.Seg(p, x0, y0, x1, y1, 3, outerC, 1f);
                    p.Line(x0, y0, x1, y1, edgeC, 1f);
                    p.Line(x0, y0 - 1f, x1, y1 - 1f, coreC, 1f);
                }
                // 起点与终点的白热点
                if (grow > 0.05f) { p.Dot(xs[0], ys[0], coreC, 1f); p.Dot(xs[0] - 1f, ys[0], C7, 1f); }
                if (grow > 0.9f) p.Dot(xs[3], ys[3], edgeC, 1f);
            }
            // 抓痕旁边溅出的两点白热火星
            if (age < 0.30f)
            {
                float k = 1f - age / 0.30f;
                float dx = 8f * (1f - k);
                p.Dot(bx + 12f + dx, by - 16f - 3f * dx, C7, 1f);
                p.Dot(bx + 16f + dx * 0.8f, by - 6f - 2f * dx, C6, 1f);
                p.Dot(bx - 4f - dx * 0.6f, by + 14f + 2f * dx, C6, 1f);
            }
            // 红痕余温：沿痕缓慢明灭的暗红余烬
            if (age > 0.25f && age < 0.95f)
            {
                float tw = 0.55f + 0.45f * (float)Math.Sin(t * 15f);
                p.Dot(bx + 4f, by - 6f, tw > 0.7f ? C5 : C4, 1f);
                p.Dot(bx + 9f, by + 3f, C4, 1f);
                p.Dot(bx - 1f, by + 9f, tw > 0.6f ? C5 : C4, 1f);
            }
            p.Glow(bx + 4f, by - 2f, 18f, C5, 0.20f * (1f - cool) * fade);
        }
    }
}