using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙鳞·鳞铺（px-tech-longlin_linpu）：皮肉下赤鳞一层层铺到半身，硬过铁片，火打在鳞上只留白痕，鳞缝里仍透着一线红热。
    /// 自绘重做（赤橙 8 阶，228×150 / 3.0s / 30fps / 贴地）。
    /// 分镜：半身轮廓先沉出暗影 → 赤鳞自下而上、逐行逐列错落长出（每片带亮边与一点弹出微动，刚铺到的一片更亮）→
    /// 铺满后鳞面沉稳，鳞缝透出一线红热随呼吸明暗 → 中段一记火打：鳞面留下短促亮白擦痕并迅速暗下去，附带被挡开的火星
    /// → 余温与上浮火星拖到最后一帧。全程实心绘制，不用细线椭圆环、不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechLonglinLinpu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longlin_linpu", "龙鳞·鳞铺", 228, 150, 114, 124, 3f, 30, "ground");

        // 赤橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#35180B");
        private static readonly uint C2 = PxColor.Hex("#532611");
        private static readonly uint C3 = PxColor.Hex("#92441C");
        private static readonly uint C4 = PxColor.Hex("#D0672A");
        private static readonly uint C5 = PxColor.Hex("#FF883A");
        private static readonly uint C6 = PxColor.Hex("#FFC491");
        private static readonly uint C7 = PxColor.Hex("#FFE3C8");
        private static readonly uint[] Spark = { PxColor.Hex("#FFE3C8"), PxColor.Hex("#FFB44D"), PxColor.Hex("#FF883A"), PxColor.Hex("#DA5D24") };

        private static readonly PxTechFamKit.Ramp ScaleRamp = new PxTechFamKit.Ramp(C1, C2, C3, C4, C6);
        private static readonly PxTechFamKit.Ramp ScaleHot = new PxTechFamKit.Ramp(C2, C3, C4, C5, C7);
        private static readonly PxTechFamKit.Ramp ScaleCold = new PxTechFamKit.Ramp(C0, C1, C2, C3, C4);

        private const int Rows = 5;
        private const float RowY0 = -18f, RowDY = -12.5f;
        private readonly int _seed = 8553;
        private float _t;

        public void Update(float dt) { _t += dt; }

        /// <summary>整体铺完进度。</summary>
        private float Lay { get { return PxMath.Smooth(0.10f, 1.30f, _t); } }
        /// <summary>尾段压暗（留底量保证末帧可见）。</summary>
        private float Settle { get { return Math.Max(0.16f, 1f - PxMath.Smooth(2.50f, 2.92f, _t)); } }
        private bool Dim { get { return Settle < 0.55f; } }

        /// <summary>第 (r,j) 片鳞的长出时刻（行优先、列错落）。</summary>
        private float PopAt(int r, int j) { return 0.12f + r * 0.16f + j * 0.030f; }

        // ======================= 背层：半身暗影 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            // 只落地面暗影，躯干轮廓由前层鳞片定义，避免背层大面积填色压住前层明灭。
            p.Ellipse(0f, 1f, 34f, 5.0f, C1, 1f);
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f || Settle <= 0.01f) return;
            DrawOpening(p, t);
            DrawSeams(p, t);
            DrawRows(p, t);
            DrawGroundBreath(p, t);
            DrawGlints(p, t);
            DrawWhiteMark(p, t);
            DrawBeatSparks(p, t);
            DrawEmbers(p, t);
        }

        /// <summary>起手引子：躯干上沿三片浮鳞先浮起来 + 两粒火点，别让第 0 帧只便宜余烬。</summary>
        private void DrawOpening(PxPainter p, float t)
        {
            if (t > 0.45f) return;
            float k = 1f - PxMath.Smooth(0.30f, 0.45f, t);
            if (k <= 0.10f) return;
            PxTechFamKit.Ramp ramp = Dim ? ScaleCold : ScaleHot;
            float rise = 9f * t;
            PxTechFamKit.Scale(p, -15f, -76f - rise, 5.2f, 14f, ramp, 1f);
            PxTechFamKit.Scale(p, 1f, -80f - rise * 0.8f, 4.4f, -12f, ramp, 1f);
            PxTechFamKit.Scale(p, 16f, -74f - rise * 1.1f, 4.8f, 20f, ramp, 1f);
            p.Dot(-8f, -68f - rise * 0.6f, C7, 1f);
            p.Dot(9f, -70f - rise * 0.5f, C6, 1f);
            p.Dot(-1f, -64f - rise * 0.4f, C5, 1f);
        }

        /// <summary>行间红热缝：两条细亮横线 + 错落亮点，随呼吸明灭。</summary>
        private void DrawSeams(PxPainter p, float t)
        {
            float glow = 0.55f + 0.45f * (float)Math.Sin(t * 5f);
            for (int r = 1; r < Rows; r++)
            {
                if (RowPop(r) < 0.3f || RowPop(r - 1) < 0.3f) continue;
                float y = RowY0 + RowDY * (r - 1) + RowDY * 0.5f;
                float hw = RowHalfW(r - 1);
                p.Line(-hw, y, hw, y, Dim ? C3 : C4, 1f);
                for (int i = 0; i < 6; i++)
                {
                    float x = -hw + 2f * hw * (i + 0.5f) / 6f;
                    float tw = 0.5f + 0.5f * (float)Math.Sin(t * 10f + i * 1.7f + r);
                    if (tw > 0.35f) p.Dot(x, y - 1f, tw > 0.7f ? C6 : C5, 1f);
                }
            }
        }

        /// <summary>五行交错赤鳞：自下而上逐片错落长出，刚铺到的一片亮一阶；尾段压暗阶。</summary>
        private void DrawRows(PxPainter p, float t)
        {
            for (int r = 0; r < Rows; r++)
            {
                float y = RowY0 + RowDY * r;
                float hw = RowHalfW(r);
                int cols = Math.Max(4, (int)Math.Round(2f * hw / 11f));
                for (int j = 0; j < cols; j++)
                {
                    float u = cols == 1 ? 0.5f : j / (float)(cols - 1);
                    float x = -hw + 2f * hw * u;
                    x += (r & 1) != 0 ? 2.6f : 0f;
                    float pop = PxMath.Smooth(PopAt(r, j), PopAt(r, j) + 0.18f, t);
                    if (pop <= 0.03f) continue;
                    float grow = PxMath.OutBack(pop);
                    float sz = 8.6f * grow;
                    PxTechFamKit.Ramp ramp = Dim ? ScaleCold : pop < 0.97f ? ScaleHot : ScaleRamp;
                    PxTechFamKit.Scale(p, x, y, sz, 0f, ramp, 1f);
                    if (pop > 0.6f && pop < 0.97f && !Dim) p.Dot(x + 1f, y - 1f, C7, 1f);
                }
            }
        }

        /// <summary>第 r 行铺到的进度。</summary>
        private float RowPop(int r)
        {
            float t0 = 0.12f + r * 0.16f;
            return PxMath.Smooth(t0, t0 + 0.18f, _t);
        }

        /// <summary>贴地余温呼吸：脚下一圈低矮热边随呼吸明暗，外围一簇簇短舌随节拍明灭。
        /// 都画在躯干轮廓之外，保证铺满后帧间仍有可见的增减。</summary>
        private void DrawGroundBreath(PxPainter p, float t)
        {
            if (Lay < 0.6f) return;
            if (Dim)
            {
                // 尾段：纯色暗阶实心环，不压 alpha，避免 Bayer 网点。
                PxTechFamKit.GroundBand(p, 0f, 0f, 50f, 8f, 0.60f, C1, C2, C3, 1f);
            }
            else
            {
                float breath = 0.5f + 0.5f * (float)Math.Sin(t * 5.2f);
                float k = 0.50f + 0.35f * breath;
                PxTechFamKit.GroundBand(p, 0f, 0f, 58f, 10f, 0.55f, C3, C4, C5, k);
            }
            for (int i = 0; i < 8; i++)
            {
                float ang = (float)Math.PI * (0.12f + 0.76f * i / 7f);
                float fx = 56f * (float)Math.Cos(ang);
                float fy = -1f + 9f * (float)Math.Sin(ang);
                float b = (float)Math.Sin(t * 6.2f + i * 1.25f);
                if (b < 0.25f) continue;
                float h = (9f + 4f * PxStick.H(_seed, i, 41)) * (0.55f + 0.55f * b) * Settle;
                if (h < 2.5f) continue;
                PxTechFamKit.SolidFlame(p, fx, fy, h, 3.0f, fx * 0.04f, 1.4f, t, _seed + 41 + i,
                    Dim ? C3 : C4, Dim ? C4 : C5, Dim ? C4 : C6, 1f);
            }
        }

        /// <summary>鳞面热闪光：铺满后零星鳞片逐帧明灭，像甲面下透出的红热。</summary>
        private void DrawGlints(PxPainter p, float t)
        {
            if (Lay < 0.8f) return;
            for (int i = 0; i < 12; i++)
            {
                float tw = (float)Math.Sin(t * 11f + i * 2.3f);
                if (tw < 0.45f) continue;
                float gx = -50f + 100f * PxStick.H(_seed, i, 31);
                float gy = -20f - 46f * PxStick.H(_seed, i, 32);
                p.Dot(gx, gy, tw > 0.75f ? C7 : C6, 1f);
            }
        }

        /// <summary>火打白痕：胸前三道短促亮白擦痕，迅速暗下去；火星被挡开两侧。</summary>
        private void DrawWhiteMark(PxPainter p, float t)
        {
            float age = t - 1.60f;
            if (age < 0f || age > 0.28f) return;
            float k = 1f - age / 0.28f;
            var marks = new[]
            {
                new[] { -16f, -42f }, new[] { -4f, -45f }, new[] { 10f, -42f }
            };
            for (int i = 0; i < marks.Length; i++)
            {
                float mx = marks[i][0], my = marks[i][1];
                if (k > 0.22f)
                {
                    p.Line(mx - 4f, my, mx + 4f, my - 1f, C7, 1f);
                    p.Dot(mx, my - 1f, C6, 1f);
                }
            }
            PxStick.Sparks(p, 0f, -42f, t, 1.60f, 0.40f, 8, -2.6f, 0.6f, 26f, 60f, 60f,
                _seed + 31, Spark, 1f, 1.3f, 0f);
        }

        /// <summary>铺满后三记被鳞面挡开的火星短拖线：节拍式迸溅，抬升帧间增减。</summary>
        private void DrawBeatSparks(PxPainter p, float t)
        {
            float[] beats = { 1.55f, 2.05f, 2.55f };
            for (int i = 0; i < beats.Length; i++)
            {
                if (t < beats[i] || t > beats[i] + 0.35f) continue;
                PxStick.Sparks(p, 0f, -34f, t, beats[i], 0.35f, 6, -2.4f, 0.5f, 24f, 58f, 60f,
                    _seed + 61 + i, Spark, 1f, 1.3f, 0f);
            }
        }

        /// <summary>尾段上浮的余烬与偶尔溅起的火星。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            if (Settle < 0.25f) return;
            for (int i = 0; i < 12; i++)
            {
                float life = 0.8f + 0.5f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 1.1f / life + PxStick.H(_seed, i, 22));
                float bx = -34f + 68f * PxStick.H(_seed, i, 23);
                float x = bx + 6f * cyc + 2.5f * (float)Math.Sin(cyc * 8f + i);
                float y = -18f - 30f * cyc;
                if (Dim)
                {
                    // 尾段只落实心暗阶小点，不刷 Glow 低 alpha 光晕。
                    p.Px(x, y, C3);
                }
                else
                {
                    PxEmberBrush.Ember(p, x, y, (1f - cyc) * Settle, 1.4f, Spark, 0.4f);
                }
            }
        }

        /// <summary>半身行宽：肩宽腰窄。</summary>
        private static float RowHalfW(int r)
        {
            float u = r / (float)(Rows - 1);
            return 30f + 28f * u;
        }
    }
}
