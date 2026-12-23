using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙息·初息（px-tech-longxi_chuxi）：胸前凝出一口灼热长息，俯身先吐出一小股锥形热汽，
    /// 前面数步的空气被烘得弯了一下。自绘重做（暖橙 8 阶，228×150 / 1.8s / 30fps / 贴地）。
    /// 分镜：起手胸前聚一口灼息（实心火团 + 两圈内压短弧 + 两根小舌，0–0.28s）→
    /// 吐息：口前由窄到宽的一束实心火舌/火带，多层实心火舌沿锥向堆出锥形（不用网点三角），
    /// 锥前 2–3 道扭曲短弧热浪纹 → 命中拍锥端一记实心闷亮 + 溅火星 → 尾段火束缩矮、余息余烬拖到末帧。
    /// 全程实心笔触（a=1 整阶跳变），不用细线椭圆环、不用棋盘网点、不用白色星爆。
    /// </summary>
    public sealed class PxTechLongxiChuxi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longxi_chuxi", "龙息·初息", 228, 150, 114, 124, 1.8f, 30, "ground");

        // 暖橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351307");
        private static readonly uint C2 = PxColor.Hex("#531C08");
        private static readonly uint C3 = PxColor.Hex("#92330C");
        private static readonly uint C4 = PxColor.Hex("#D04C10");
        private static readonly uint C5 = PxColor.Hex("#FF5E12");
        private static readonly uint C6 = PxColor.Hex("#FFB380");
        private static readonly uint C7 = PxColor.Hex("#FFDBC0");
        private static readonly uint[] Spark =
        {
            PxColor.Hex("#FFDBC0"), PxColor.Hex("#FF9F39"), PxColor.Hex("#FF5E12"), PxColor.Hex("#DA4810")
        };

        private const float Mx = -44f, My = -44f;   // 口部（局部坐标，y 负向上）
        private const float THit = 0.50f;
        private readonly int _seed = 8675;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Gather { get { return PxMath.Smooth(0.02f, 0.28f, _t); } }
        private float Breath { get { return PxMath.Smooth(0.24f, 0.44f, _t); } }
        /// <summary>主体包络：1.12s 起回落，末段留一点余息不淡空。</summary>
        private float Tail { get { return 1f - 0.88f * PxMath.Smooth(1.12f, 1.70f, _t); } }

        // ======================= 背层：口下压痕 =======================

        public void DrawBack(PxPainter p)
        {
            if (_t < 0.03f) return;
            // 口下压着的一摊焦痕（实心暗块，不用半透明填充）
            p.Ellipse(Mx + 6f, 2f, 15f, 3.2f, C1, 1f);
            p.Ellipse(Mx + 8f, 1f, 9f, 1.8f, C2, 1f);
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;

            DrawGather(p, t);
            float k = Breath * Tail;
            if (k > 0.04f)
            {
                DrawWedge(p, k, t);
                DrawShimmer(p, k, t);
            }
            DrawHit(p, t);
            DrawEmbers(p, t);
        }

        /// <summary>起手聚息：三层实心火团 + 两圈内压短弧 + 两根小舌；吐息起后随 Breath 消退。</summary>
        private void DrawGather(PxPainter p, float t)
        {
            float g = Gather * (1f - Breath);
            if (g < 0.03f) return;
            // 内压弧：左右两短弧环抱火团（粗厚断弧，不是细线椭圆）
            ThickArc(p, Mx, My, 9.5f * g, -0.95f * (float)Math.PI, -0.05f * (float)Math.PI, 2, C3);
            ThickArc(p, Mx, My, 7.0f * g, -0.90f * (float)Math.PI, -0.10f * (float)Math.PI, 2, C4);
            p.Circle(Mx, My, 7.0f * g, C3, 1f);
            p.Circle(Mx, My, 4.6f * g, C4, 1f);
            p.Circle(Mx, My, 2.4f * g, C6, 1f);
            // 两根小舌随聚息一吸一吐
            for (int i = 0; i < 2; i++)
            {
                float h = (7f + 3f * (i % 2)) * g;
                if (h < 2.5f) continue;
                PxTechFamKit.SolidFlame(p, Mx + (i - 0.5f) * 5f, My + 1f, h, 4.5f,
                    (i - 0.5f) * 1.4f, 0.8f, t + i * 0.15f, _seed + 10 + i * 5, C3, C5, C6, 1f);
            }
        }

        /// <summary>锥形火束：旋转坐标系内多层实心火舌沿锥向堆出楔形，外暗内亮整阶跳变。</summary>
        private void DrawWedge(PxPainter p, float k, float t)
        {
            PxTechFamKit.Frame(p, Mx, My, (float)Math.PI / 2f, () =>
            {
                const int Bundles = 7;
                for (int i = 0; i < Bundles; i++)
                {
                    float u = i / (Bundles - 1);
                    float axis = 16f + 108f * u;                // 沿锥向的长度
                    float h = axis * k;
                    float w = (6.5f + 6.5f * u) * k;
                    float spread = 3f + 22f * u;
                    float lean = i % 2 == 0 ? -1.6f : 1.6f;
                    for (int v = -1; v <= 1; v++)
                    {
                        float vv = v * spread;
                        PxTechFamKit.SolidFlame(p, vv, 0f, h, w, lean, 1.2f, t + i * 0.10f,
                            _seed + 30 + i * 5 + v, C3, C4, C6, 1f);
                        // 内膛亮芯：略短略窄，收在锥心
                        PxTechFamKit.SolidFlame(p, vv * 0.7f, 0f, h * 0.72f, w * 0.60f,
                            lean * 0.8f, 1.0f, t + i * 0.13f, _seed + 60 + i * 5 + v, C4, C5, C7, 1f);
                    }
                }
            });
        }

        /// <summary>锥前热浪纹：2 道横在锥头前方的扭曲短弧（开口朝吐息方向），表现空气被烘弯。</summary>
        private void DrawShimmer(PxPainter p, float k, float t)
        {
            if (k < 0.22f) return;
            float tip = Mx + 92f * Breath;
            for (int j = 0; j < 2; j++)
            {
                float cyc = PxMath.Fract(t * 1.10f + j * 0.40f);
                if (cyc > 0.80f) continue;
                float x = tip + 6f + 10f * cyc;
                float r = 8f + 4f * cyc;
                uint col = j == 0 ? C5 : C4;
                // 开口朝左（弧包在锥头前方）
                ThickArc(p, x, My, r, 0.45f * (float)Math.PI, 1.55f * (float)Math.PI, 2, col);
            }
        }

        /// <summary>命中拍：锥端一记实心闷亮（不炸星爆）+ 扇形溅火星。</summary>
        private void DrawHit(PxPainter p, float t)
        {
            float age = t - THit;
            if (age < 0f || age > 0.26f) return;
            float k = 1f - age / 0.26f;
            float tip = Mx + 92f * Breath;
            p.Circle(tip, My, 5.5f * k + 1.5f, C5, 1f);
            p.Circle(tip, My, 3.2f * k, C6, 1f);
            p.Circle(tip, My, 1.6f * k, C7, 1f);
            p.Glow(tip, My, 12f, C5, 0.30f * k);
            PxStick.Sparks(p, tip, My, t, THit, 0.40f, 7, -0.3f, 0.5f, 24f, 58f, 34f,
                _seed + 51, Spark, 1f, 1.2f, 0f);
        }

        /// <summary>余息余烬：火束上方循环上浮的烬屑，末帧仍有可见。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            if (t < 0.28f) return;
            for (int i = 0; i < 8; i++)
            {
                float life = 0.9f + 0.4f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.95f / life + PxStick.H(_seed, i, 22));
                float bx = Mx + 8f + 78f * PxStick.H(_seed, i, 23);
                float x = bx + 7f * cyc + 3f * (float)Math.Sin(cyc * 7f + i);
                float y = My + 4f - 60f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc), 1.4f + 0.5f * PxStick.H(_seed, i, 26), Spark, 0.4f);
            }
            // 尾段地面几点暗红余炭，贴着口前焦痕
            if (t > 1.15f)
            {
                for (int i = 0; i < 4; i++)
                {
                    float px0 = Mx - 2f + 18f * PxStick.H(_seed, i, 31);
                    p.Dot(px0, 1f, i % 2 == 0 ? C3 : C2, 1f);
                }
            }
        }

        /// <summary>粗厚断弧：逐点落色、径向多层，全部 a=1，无抖动网点。</summary>
        private static void ThickArc(PxPainter p, float cx, float cy, float r, float a0, float a1, int thick, uint col)
        {
            if (r < 1.5f) return;
            int steps = Math.Max(8, (int)(Math.Abs(a1 - a0) * r * 0.9f) + 8);
            for (int i = 0; i <= steps; i++)
            {
                float ang = a0 + (a1 - a0) * i / steps;
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                for (int k = 0; k < thick; k++)
                {
                    float rr = r - k;
                    p.Dot(cx + cs * rr, cy + sn * rr, col, 1f);
                }
            }
        }
    }
}
