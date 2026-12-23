using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙怒·尾扫（px-tech-longnu_weisao）：鳞片倒竖，侧身一记回旋扫出，鳞锋夹着热浪撩近身侧，像被龙尾狠狠抽了一记。
    /// 自绘重做（红橙 8 阶，228×150 / 1.6s / 30fps / 贴地）。
    /// 分镜：起手身侧鳞片一片片倒竖翻起（0–0.22s）→ 侧身回旋一记大尾扫：粗壮弧尾自身后沿大弧线横扫过画面
    /// （0.16–0.55s），尾梢带鳞锋与实心火舌，扫过处拖出热浪带与弧线火迹 → 0.40s 命中拍：弧末甩出实心扫击
    /// 短焰舌 + 崩飞鳞屑与火星 → 尾段热浪条与余烬一直拖到最后一帧。全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechLongnuWeisao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longnu_weisao", "龙怒·尾扫", 228, 150, 114, 124, 1.6f, 30, "ground");

        // 红橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351007");
        private static readonly uint C2 = PxColor.Hex("#531708");
        private static readonly uint C3 = PxColor.Hex("#92290D");
        private static readonly uint C4 = PxColor.Hex("#D03C11");
        private static readonly uint C5 = PxColor.Hex("#FF4614");
        private static readonly uint C6 = PxColor.Hex("#FFB690");
        private static readonly uint C7 = PxColor.Hex("#FFE4D2");
        private static readonly uint[] Spark = { PxColor.Hex("#FFE4D2"), PxColor.Hex("#FF933A"), PxColor.Hex("#FF4614"), PxColor.Hex("#DA3C11") };

        private static readonly PxTechFamKit.Ramp TailRamp = new PxTechFamKit.Ramp(
            C0, C2, C3, C4, C5);
        private static readonly PxTechFamKit.Ramp HeatRamp = new PxTechFamKit.Ramp(
            C1, C2, C3, C3, C4);
        private static readonly PxTechFamKit.Ramp ScaleRamp = new PxTechFamKit.Ramp(
            C1, C2, C4, C5, C6);

        private const float CX = 0f, CY = -26f, R = 66f, SY = 0.44f;
        private const float A0 = 2.55f, Span = 3.20f, ArcSpan = 1.30f;
        private const float TSweep0 = 0.16f, TSweep1 = 0.55f;
        private const float THit = 0.40f;
        private const float Tail0 = 0.62f, Tail1 = 1.25f;
        private const float Done0 = 1.46f, Done1 = 1.64f;
        private readonly int _seed = 8853;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float SweepU { get { return PxMath.OutCubic(PxMath.Seg(_t, TSweep0, TSweep1)); } }
        /// <summary>尾身可见度：扫出阶段随进度起势，随后渐隐。</summary>
        private float TailK { get { return PxMath.Seg(_t, 0.10f, 0.20f) * (1f - PxMath.Smooth(Tail0, Tail1, _t)); } }
        private float Settle { get { return 1f - PxMath.Smooth(Done0, Done1, _t); } }
        /// <summary>余烬拖尾寿命：一直留到最后一帧。</summary>
        private float EmberK { get { return 1f - PxMath.Smooth(1.30f, 1.62f, _t); } }

        private void TailPos(float s, float sweepU, out float x, out float y)
        {
            float a = A0 - Span * sweepU - ArcSpan * s;
            x = CX + R * (float)Math.Cos(a);
            y = CY + R * SY * (float)Math.Sin(a);
        }

        // ======================= 背层：贴地扫痕与压影 =======================

        public void DrawBack(PxPainter p)
        {
            float k = TailK * Settle;
            if (_t < 0.02f) return;
            // 身下压影（随尾身渐隐）
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(0f, 1f, 26f, 4.6f, C1, 1f); }
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(0f, 1f, 16f, 2.8f, C2, 1f); }
            // 扫过的贴地弧痕：自起手角度一路铺到当前尾根
            float aB = A0 - Span * SweepU;
            if (SweepU > 0.03f && k > 0.45f)
                PxTechFamKit.GroundBandArc(p, CX, 1f, R * 0.88f, 9.5f, 0.74f, C1, C2, C3, 0.95f * k,
                    aB, A0);
            // 贴地余烬点：实心小亮点拖到最后一帧（低亮阶，不大面积填充）
            if (Settle > 0.03f)
            {
                for (int i = 0; i < 3; i++)
                {
                    float ex = -30f + 30f * i;
                    p.Dot(ex, 1f, C4, 1f);
                    if (Settle > 0.25f) p.Dot(ex, 0f, C5, 1f);
                }
            }
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float settle = Settle;
            if (settle <= 0.01f) return;

            DrawRaiseScales(p, t, settle);
            float k = TailK * settle;
            if (k > 0.35f)
            {
                if (k > 0.50f) DrawTrailBand(p, k, t);
                DrawTail(p, k, t);
                DrawTailScales(p, k);
                DrawTailFlames(p, k, t);
            }
            DrawHit(p, t);
            DrawEmbers(p, EmberK * settle, t);
        }

        /// <summary>起手鳞片倒竖：身侧一团躯干锚影 + 一排盾鳞自下而上一片片翻竖，刚竖起的更亮。</summary>
        private void DrawRaiseScales(PxPainter p, float t, float settle)
        {
            const int N = 7;
            float bodyK = PxMath.Smooth(0f, 0.08f, t) * (1f - PxMath.Smooth(0.35f, 0.60f, t)) * settle;
            if (bodyK > 0.02f)
            {
                { float _ea = bodyK; if (_ea > 0.18f) p.Ellipse(0f, -20f, 17f, 24f, C1, 1f); }
                { float _ea = bodyK; if (_ea > 0.18f) p.Ellipse(0f, -18f, 12f, 19f, C2, 1f); }
            }
            for (int i = 0; i < N; i++)
            {
                float u = i / (N - 1);
                float t0 = 0.01f * i;
                float pop = PxMath.Smooth(t0, t0 + 0.08f, t);
                if (pop <= 0.02f) continue;
                float x = -27f + 54f * u;
                float y = -14f - 18f * (float)Math.Sin(Math.PI * u);
                float linger = 1f - 0.65f * PxMath.Smooth(0.45f, 0.75f, t);
                float aa = pop * linger * settle;
                if (aa <= 0.02f) continue;
                float ang = (u - 0.5f) * 0.55f;
                PxTechFamKit.Scale(p, x, y, 7.0f, ang, ScaleRamp, aa);
                if (pop > 0.8f) p.Dot(x, y - 1.4f, C6, aa);
            }
        }

        /// <summary>尾后宽热浪带：比尾身更粗更暗的一道弧，显出扫过的热浪余迹。</summary>
        private void DrawTrailBand(PxPainter p, float k, float t)
        {
            PxTechFamKit.Serpent(p, (float s, out float x, out float y) =>
            {
                TailPos(s, SweepU, out x, out y);
            }, 0f, 1f, 9.6f, 3.8f, HeatRamp, 0.85f * k, 0.8f, 9f, 0f, 0);
        }

        /// <summary>粗壮龙尾：蛇身自粗根扫到细尖，脊亮一道。</summary>
        private void DrawTail(PxPainter p, float k, float t)
        {
            PxTechFamKit.Serpent(p, (float s, out float x, out float y) =>
            {
                TailPos(s, SweepU, out x, out y);
            }, 0f, 1f, 8.6f, 2.8f, TailRamp, k, 0.6f, 9f, 0f, 5);
        }

        /// <summary>尾背倒竖的鳞锋：六片盾鳞沿尾背上侧排开，尖端朝外。</summary>
        private void DrawTailScales(PxPainter p, float k)
        {
            for (int i = 0; i < 6; i++)
            {
                float s = 0.10f + 0.80f * i / 5f;
                TailPos(s, SweepU, out float x, out float y);
                PxTechFamKit.Scale(p, x, y - 3.6f, 5.4f, -0.25f, ScaleRamp, k);
            }
        }

        /// <summary>尾梢与尾背实心火舌：三根跟随焰舌 + 尾梢一记短焰。</summary>
        private void DrawTailFlames(PxPainter p, float k, float t)
        {
            for (int i = 0; i < 3; i++)
            {
                float s = 0.30f + 0.30f * i;
                TailPos(s, SweepU, out float x, out float y);
                float h = (11f + 5f * PxStick.H(_seed, i, 5)) * k;
                if (h < 3f) continue;
                PxTechFamKit.SolidFlame(p, x, y - 2f, h, 6.0f, 1.8f * (i - 1), 1.1f, t + i * 0.13f,
                    _seed + 20 + i * 5, C3, C5, C6, k);
            }
            TailPos(1f, SweepU, out float tx, out float ty);
            float th = (16f + 4f * (float)Math.Sin(t * 8f)) * k;
            if (th > 3f)
                PxTechFamKit.SolidFlame(p, tx, ty - 2f, th, 7.0f, 3.0f, 1.4f, t, _seed + 40, C4, C5, C7, k);
        }

        /// <summary>命中拍：弧末实心扫击亮核 + 四片崩飞鳞屑 + 散射火星。</summary>
        private void DrawHit(PxPainter p, float t)
        {
            float age = t - THit;
            if (age < 0f || age > 0.36f) return;
            TailPos(1f, SweepU, out float hx, out float hy);
            float k = 1f - age / 0.36f;
            p.Circle(hx, hy, 4.6f * k + 1.4f, C5, 1f);
            p.Circle(hx, hy, 2.5f * k, C7, 1f);
            p.Glow(hx, hy, 13f, C5, 0.32f * k);
            PxStick.Shards(p, hx, hy, age, 4, -0.6f, 2.2f, 36f, 80f, 120f, _seed + 31, 3.0f,
                C4, C1, 1f, 0.8f, -1f, 0.55f);
            PxStick.Sparks(p, hx, hy, t, THit, 0.42f, 8, -2.6f, -0.3f, 26f, 62f, 60f, _seed + 43, Spark, 1f, 1.3f, 0f);
        }

        /// <summary>尾段拖走的余烬：沿尾弧一路明灭到最后一帧。</summary>
        private void DrawEmbers(PxPainter p, float k, float t)
        {
            if (k < 0.05f) return;
            for (int i = 0; i < 7; i++)
            {
                float life = 0.8f + 0.4f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.95f / life + PxStick.H(_seed, i, 22));
                TailPos(cyc, SweepU, out float bx, out float by);
                PxEmberBrush.Ember(p, bx, by - 4f * cyc, (1f - cyc) * k, 1.5f, Spark, 0.4f);
            }
        }
    }
}
