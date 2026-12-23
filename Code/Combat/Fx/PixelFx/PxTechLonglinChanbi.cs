using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙鳞·缠臂（tq_longlin_chanbi）：sprite_118「龙鳞」的控制技。
    /// 母题 Chain#2；鳞缝透出的热汽缠上对方手臂，一截截收紧，赤鳞贴住对方腕骨，人被这股热意拽得挪不开手。
    /// 自绘重做（赤橙 8 阶，228×150 / 2.3s / 30fps / 贴地）。
    /// 分镜：热汽自下而上缠上竖直手臂、鳞带一圈圈盘住（0–0.38s）→ 两记收紧脉冲：圈径缩窄、鳞面提亮、
    /// 鳞缝挤出火星与上升热汽（0.62s / 1.20s）→ 尾段松一圈、鳞面转暗、余烬散出。全程实心绘制，不用细线环、
    /// 不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechLonglinChanbi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longlin_chanbi", "龙鳞·缠臂", 228, 150, 114, 124, 2.3f, 30, "ground");

        // 赤橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351608");
        private static readonly uint C2 = PxColor.Hex("#53210B");
        private static readonly uint C3 = PxColor.Hex("#923B12");
        private static readonly uint C4 = PxColor.Hex("#D05919");
        private static readonly uint C5 = PxColor.Hex("#FF7220");
        private static readonly uint C6 = PxColor.Hex("#FFBB86");
        private static readonly uint C7 = PxColor.Hex("#FFDFC3");
        private static readonly uint[] Spark = { PxColor.Hex("#FFDFC3"), PxColor.Hex("#FFA940"), PxColor.Hex("#FF7220"), PxColor.Hex("#DA5217") };

        private static readonly PxTechFamKit.Ramp WrapRamp = new PxTechFamKit.Ramp(
            PxColor.Hex("#100402"), PxColor.Hex("#53210B"), PxColor.Hex("#923B12"), PxColor.Hex("#D05919"), PxColor.Hex("#FF7220"));
        private static readonly PxTechFamKit.Ramp ScaleRamp = new PxTechFamKit.Ramp(
            PxColor.Hex("#351608"), PxColor.Hex("#53210B"), PxColor.Hex("#923B12"), PxColor.Hex("#D05919"), PxColor.Hex("#FFBB86"));
        private static readonly PxTechFamKit.Ramp ScaleHot = new PxTechFamKit.Ramp(
            PxColor.Hex("#53210B"), PxColor.Hex("#923B12"), PxColor.Hex("#D05919"), PxColor.Hex("#FF7220"), PxColor.Hex("#FFDFC3"));

        private const float ArmTop = -84f, ArmBot = -10f;
        private const float BaseR = 13.5f;
        private readonly int _seed = 8573;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float WrapK { get { return 0.08f + 0.92f * PxMath.Smooth(0.05f, 0.36f, _t); } }   // 起手即有像素（f0 非空）
        private float P1 { get { return PxStick.Pulse(_t, 0.62f, 0.08f, 0.16f, 0.30f); } }
        private float P2 { get { return PxStick.Pulse(_t, 1.20f, 0.08f, 0.16f, 0.30f); } }
        private float Tight { get { return Math.Max(P1, P2); } }
        private float Loose { get { return PxMath.Smooth(1.72f, 2.10f, _t); } }
        private float Settle { get { return 1f - PxMath.Smooth(2.18f, 2.30f, _t); } }
        private float WrapR { get { return BaseR * (1f - 0.24f * Tight) * (1f + 0.10f * Loose); } }

        /// <summary>鳞带螺旋路径采样：s∈[0,1] 自腕到肘。</summary>
        private void WrapPos(float s, float r, out float x, out float y)
        {
            float yy = ArmBot + (ArmTop - ArmBot) * s;
            float ang = s * 3f * PxMath.TAU + 0.6f;
            x = r * (float)Math.Cos(ang);
            y = yy + r * 0.40f * (float)Math.Sin(ang);
        }

        // ======================= 背层：脚下压影 =======================

        public void DrawBack(PxPainter p)
        {
            float k = WrapK * Settle;
            if (_t < 0.04f || k <= 0.01f) return;
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(0f, 1f, 26f, 5.0f, C1, 1f); }
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(0f, 1f, 16f, 3.0f, C2, 1f); }
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float settle = Settle;
            if (settle <= 0.01f) return;
            float k = WrapK * settle;

            DrawArmCore(p, k);
            DrawWrap(p, k, t);
            DrawScales(p, k, t);
            DrawVapor(p, k, t);
            DrawSparks(p, t);
            DrawEmbers(p, k, t);
        }

        /// <summary>手臂芯：暗红粗竖柱（被缠的那一截手臂轮廓），暗描边 + 身色 + 中脊暗痕。</summary>
        private void DrawArmCore(PxPainter p, float k)
        {
            float h = (ArmTop - ArmBot) * k;
            if (h < 3f) return;
            float yTop = ArmBot - h;
            p.Rect(-6.5f, yTop, 13f, h, C1, 1f);
            p.Rect(-4.8f, yTop + 1.5f, 9.6f, h - 3f, C2, 1f);
            p.Circle(0f, yTop, 5.2f, C1, 1f);
            p.Circle(0f, yTop, 3.6f, C2, 1f);
            p.Circle(0f, ArmBot, 5.2f, C1, 1f);
            p.Circle(0f, ArmBot, 3.6f, C2, 1f);
            // 臂中一条暗脊，暗示腕骨轮廓
            p.Line(0f, yTop + 3f, 0f, ArmBot - 3f, C1, 1f);
        }

        /// <summary>鳞带蛇身：沿竖直柱状螺旋盘住手臂，收紧时圈径缩窄、脊亮更烫。</summary>
        private void DrawWrap(PxPainter p, float k, float t)
        {
            float r = WrapR;
            PxTechFamKit.Serpent(p, (float s, out float x, out float y) =>
            {
                WrapPos(s, r, out x, out y);
            }, 0f, 1f, 6.6f, 5.4f, WrapRamp, k, 0f, 9f, 0f, 6);
            // 收紧时鳞缝里挤出的亮缝点
            if (Tight > 0.35f)
            {
                for (int i = 0; i < 7; i++)
                {
                    float s = (i + 0.5f) / 7f;
                    WrapPos(s, r, out float x, out float y);
                    p.Dot(x, y, Tight > 0.7f ? C7 : C6, 1f);
                }
            }
        }

        /// <summary>带上嵌的 7 片赤鳞：收紧时提亮一阶并略微放大。</summary>
        private void DrawScales(PxPainter p, float k, float t)
        {
            float r = WrapR;
            bool hot = Tight > 0.45f;
            for (int i = 0; i < 7; i++)
            {
                float s = (i + 0.5f) / 7f;
                WrapPos(s, r, out float x, out float y);
                float sz = 5.4f * (hot ? 1.12f : 1f);
                PxTechFamKit.Scale(p, x, y, sz, 0f, hot ? ScaleHot : ScaleRamp, k);
                if (hot && k > 0.25f) p.Dot(x + 1f, y - 1f, C7, 1f);
            }
        }

        /// <summary>鳞缝上升的热汽：三股实心小圆云团，自臂侧一股股往上冒，不用半透明网点。</summary>
        private void DrawVapor(PxPainter p, float k, float t)
        {
            for (int i = 0; i < 3; i++)
            {
                float cyc = PxMath.Fract(t * 0.72f + i * 0.34f);
                if (cyc < 0.06f) continue;
                float y = -18f - 62f * cyc;
                float bx = -11f + 11f * i + 3f * (float)Math.Sin(t * 3.1f + i * 2.2f);
                float r = 2.6f + 1.6f * (1f - cyc);
                if (k <= 0.15f) continue;
                p.Circle(bx, y, r, C3, 1f);
                p.Circle(bx + r * 0.4f, y - r * 0.3f, r * 0.62f, C4, 1f);
                if (cyc > 0.55f) p.Circle(bx - r * 0.5f, y + r * 0.3f, r * 0.5f, C2, 1f);
            }
        }

        /// <summary>两记收紧脉冲挤出的火星：向两侧斜上甩出短焰。</summary>
        private void DrawSparks(PxPainter p, float t)
        {
            PxStick.Sparks(p, 0f, -44f, t, 0.62f, 0.50f, 8, -2.8f, -0.4f, 28f, 66f, 70f, _seed + 11, Spark, 1f, 1.4f, 0f);
            PxStick.Sparks(p, 0f, -44f, t, 1.20f, 0.50f, 8, -2.8f, -0.4f, 28f, 66f, 70f, _seed + 23, Spark, 1f, 1.4f, 0f);
        }

        /// <summary>尾段散出的余烬：自臂侧缓缓上浮、转暗。</summary>
        private void DrawEmbers(PxPainter p, float k, float t)
        {
            if (k < 0.25f) return;
            for (int i = 0; i < 7; i++)
            {
                float life = 0.9f + 0.5f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.9f / life + PxStick.H(_seed, i, 22));
                float bx = -16f + 32f * PxStick.H(_seed, i, 23);
                float x = bx + 7f * cyc + 2.5f * (float)Math.Sin(cyc * 8f + i);
                float y = -20f - 46f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * k, 1.4f + 0.6f * PxStick.H(_seed, i, 26), Spark, 0.4f);
            }
        }
    }
}
