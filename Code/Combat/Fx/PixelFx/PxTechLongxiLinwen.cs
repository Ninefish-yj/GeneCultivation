using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙息·鳞纹（px-tech-longxi_linwen）：鳞缝热意顺着双臂浮出热浪竖纹，热纹贴在皮肉下渐次铺开，
    /// 气力随热意回升，护住下半身边际。
    /// 自绘重做（暖橙 8 阶，228×150 / 2.9s / 30fps / 贴地）。
    /// 分镜：底部一圈低矮实心护边先铺开（0–0.20s）→ 左右两条臂廓上各三道波浪状粗细不一的实心焰纹，
    /// 自下而上逐条浮起（0.10–1.10s，逐条延迟，下半段更烫），纹间夹少量小鳞格与短热斑 → 整体渐次铺开、
    /// 护住下半身边际 → 尾段热纹回落成余烬，贴地余温留到最后一帧。全程实心落色，不做规整网格、不用细线椭圆环、
    /// 不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechLongxiLinwen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longxi_linwen", "龙息·鳞纹", 228, 150, 114, 124, 2.9f, 30, "ground");

        // 暖橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351407");
        private static readonly uint C2 = PxColor.Hex("#531E09");
        private static readonly uint C3 = PxColor.Hex("#92350E");
        private static readonly uint C4 = PxColor.Hex("#D05014");
        private static readonly uint C5 = PxColor.Hex("#FF6418");
        private static readonly uint C6 = PxColor.Hex("#FFB583");
        private static readonly uint C7 = PxColor.Hex("#FFDCC2");
        private static readonly uint[] Spark = { PxColor.Hex("#FFDCC2"), PxColor.Hex("#FFA23C"), PxColor.Hex("#FF6418"), PxColor.Hex("#DA4B13") };

        private static readonly PxTechFamKit.Ramp CellRamp = new PxTechFamKit.Ramp(
            C1, C2, C3, C4, C6);

        private const int Arms = 2, Stripes = 3;
        private readonly int _seed = 8744;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float GuardK { get { return PxMath.Smooth(0f, 0.20f, _t); } }
        private float Retract { get { return PxMath.Smooth(2.05f, 2.55f, _t); } }
        private float Settle { get { return 1f - PxMath.Smooth(2.72f, 2.95f, _t); } }

        /// <summary>第 a 臂第 j 道焰纹的浮起进度（逐条延迟，自下而上）。</summary>
        private float StripePop(int a, int j)
        {
            float t0 = 0.10f + 0.14f * a + 0.07f * j;
            return PxMath.Smooth(t0, t0 + 0.25f, _t);
        }

        private float ArmX(int a) { return a == 0 ? -28f : 28f; }

        // ======================= 背层：底部护边 =======================

        public void DrawBack(PxPainter p)
        {
            float k = GuardK * Settle;
            if (_t < 0.04f || k <= 0.30f) return;
            // 低矮实心环带：护住下半身边际
            PxTechFamKit.GroundBand(p, 0f, -2f, 64f, 10f, 0.70f, C2, C4, C5, k);
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(0f, 1f, 34f, 4.6f, C1, 1f); }
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float settle = Settle;
            if (settle <= 0.01f) return;

            // 起手锚点：双臂根各一点实心热亮，保证首帧不空
            if (t < 0.10f)
            {
                p.Dot(-24f, -2f, C5, 1f);
                p.Dot(24f, -2f, C5, 1f);
            }

            DrawStripes(p, settle, t);
            DrawCells(p, settle, t);
            DrawGuardFlames(p, settle, t);
            DrawEmbers(p, settle, t);
        }

        /// <summary>双臂上的波浪焰纹：每臂三道，粗细高低不一，自下而上浮起，下半段更烫。</summary>
        private void DrawStripes(PxPainter p, float settle, float t)
        {
            for (int a = 0; a < Arms; a++)
            {
                float ax = ArmX(a);
                int side = a == 0 ? -1 : 1;
                for (int j = 0; j < Stripes; j++)
                {
                    float pop = StripePop(a, j);
                    if (pop <= 0.02f) continue;
                    float x = ax + (j - 1) * 7f;
                    float hMax = 34f + 34f * PxStick.H(_seed, a * 7 + j, 3);
                    float h = hMax * pop * (1f - 0.60f * Retract);
                    if (h < 3f) continue;
                    float w = 5.5f + 2.0f * PxStick.H(_seed, a * 7 + j, 5);
                    float lean = side * 1.4f + (j - 1) * 1.2f;
                    float aa = pop * settle;
                    PxTechFamKit.SolidFlame(p, x, 0f, h, w, lean, 1.6f, t + a * 0.11f + j * 0.07f,
                        _seed + 10 + a * 7 + j, C3, C5, C6, aa);
                    // 纹顶一点白热
                    if (pop > 0.7f) p.Dot(x + lean * 0.4f, -h, C7, aa);
                }
            }
        }

        /// <summary>纹间小鳞格与短热斑：稀疏嵌在两臂下半段，不成网格。</summary>
        private void DrawCells(PxPainter p, float settle, float t)
        {
            for (int i = 0; i < 4; i++)
            {
                float u = i / 3f;
                float x = -30f + 60f * u;
                float y = -14f - 12f * (float)Math.Sin(Math.PI * u);
                float pop = PxMath.Smooth(0.30f + 0.08f * i, 0.55f + 0.08f * i, _t);
                if (pop <= 0.02f) continue;
                PxTechFamKit.Scale(p, x, y, 4.4f, 0f, CellRamp, pop * settle);
                float tw = 0.5f + 0.5f * (float)Math.Sin(t * 10f + i * 1.7f);
                if (tw > 0.6f) p.Dot(x, y - 1f, C6, pop * settle);
            }
        }

        /// <summary>护边上一圈低矮火焰护边：沿环排开的短焰，守住下半身边际。</summary>
        private void DrawGuardFlames(PxPainter p, float settle, float t)
        {
            float k = GuardK * (1f - 0.5f * Retract) * settle;
            if (k <= 0.30f) return;
            for (int i = 0; i < 8; i++)
            {
                float ang = (float)Math.PI * (0.15f + 0.70f * i / 7f);
                float fx = 62f * (float)Math.Cos(ang);
                float fy = -2f + 9f * (float)Math.Sin(ang);
                float h = (8f + 3f * PxStick.H(_seed, i, 9)) * k;
                if (h < 2.5f) continue;
                PxTechFamKit.SolidFlame(p, fx, fy, h, 5.0f, fx * 0.03f, 0.8f, t + i * 0.09f,
                    _seed + 40 + i, C3, C5, C6, k);
            }
        }

        /// <summary>上升余烬 + 贴地余温点（留到最后一帧）。</summary>
        private void DrawEmbers(PxPainter p, float settle, float t)
        {
            float k = (1f - Retract) * settle;
            if (k > 0.05f)
            {
                for (int i = 0; i < 8; i++)
                {
                    float life = 0.9f + 0.5f * PxStick.H(_seed, i, 21);
                    float cyc = PxMath.Fract(t * 0.9f / life + PxStick.H(_seed, i, 22));
                    float bx = -34f + 68f * PxStick.H(_seed, i, 23);
                    float x = bx + 6f * cyc;
                    float y = -6f - 40f * cyc;
                    PxEmberBrush.Ember(p, x, y, (1f - cyc) * k, 1.5f, Spark, 0.4f);
                }
            }
            if (Settle > 0.03f)
            {
                for (int i = 0; i < 5; i++)
                {
                    float ex = -28f + 14f * i;
                    p.Dot(ex, 1f, C4, 1f);
                }
            }
        }
    }
}
