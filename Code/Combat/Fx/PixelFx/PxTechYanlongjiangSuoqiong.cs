using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·锁穹（tq_yanlongjiang_suoqiong）：sprite_122「炎龙降」·「龙影落定前先竖起四柱顶环，把方圆困在龙身阴影里，逃得慢的便被一并压进火中」。
    /// 自绘重做（暗红橙 8 阶，228×150 / 2.6s / 30fps / 贴地）。
    /// 分镜：四根粗火柱自地面逐根拔起（0–0.35s，每根延迟 0.07s，起时带小尘环；柱身亮芯条 + 两道节环）
    /// → 柱顶升起一圈厚顶环把四柱连成穹（y≈-66，环上立 8 根小焰尖）→ 龙身阴影压在笼内地面（暗红斑 + 内暗环），俯冲余烬自上方落下
    /// → 两段微收：顶环下沉 5px、四柱略内收 → 尾段柱/环变暗、余烬散。全程实心绘制，不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechYanlongjiangSuoqiong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlongjiang_suoqiong", "炎龙降·锁穹", 228, 150, 114, 124, 2.6f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#320C04");
        private static readonly uint C2 = PxColor.Hex("#4C0E04");
        private static readonly uint C3 = PxColor.Hex("#861905");
        private static readonly uint C4 = PxColor.Hex("#BB2104");
        private static readonly uint C5 = PxColor.Hex("#E01E00");
        private static readonly uint C6 = PxColor.Hex("#F4A989");
        private static readonly uint C7 = PxColor.Hex("#FBE0D0");
        private static readonly uint[] Spark =
        {
            PxColor.Hex("#FBE0D0"), PxColor.Hex("#F07F30"), PxColor.Hex("#E01E00"), PxColor.Hex("#CA2807")
        };

        // 四柱落点：后、左、右、前（椭圆四点）
        private static readonly float[][] Pillar =
        {
            new[] { 0f, -14f },
            new[] { -46f, 0f },
            new[] { 46f, 0f },
            new[] { 0f, 14f }
        };
        private const float RingY0 = -66f;
        private readonly int _seed = 1068;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Settle { get { return 1f - PxMath.Smooth(1.95f, 2.63f, _t); } }
        /// <summary>两段微收：顶环下沉、四柱内收。</summary>
        private float Crush { get { return PxMath.Smooth(1.0f, 1.9f, _t); } }

        public void DrawBack(PxPainter p)
        {
            if (_t < 0.03f || Settle <= 0.01f) return;
            // 龙身压在笼内地面的暗红斑
            p.Ellipse(0f, 1f, 44f, 11f, C1, 1f);
            p.Ellipse(0f, 1f, 30f, 7f, C2, 1f);
            p.Glow(0f, -8f, 30f, C4, 0.16f * Settle);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float settle = Settle;
            if (settle > 0.01f)
            {
                DrawPillars(p, t);
                DrawTopRing(p, t);
            }
            DrawDive(p, t);
            DrawTailResidual(p, t);
        }

        /// <summary>尾段笼内余温：柱/环变暗后留几粒实心暗红余烬，不随 settle 归零。</summary>
        private void DrawTailResidual(PxPainter p, float t)
        {
            if (t < 1.95f) return;
            float tw = 0.55f + 0.45f * (float)Math.Sin(t * 14f);
            p.Dot(-12f, -2f, tw > 0.6f ? C4 : C3, 1f);
            p.Dot(10f, 0f, C3, 1f);
            p.Dot(0f, -6f, C2, 1f);
        }

        /// <summary>四根粗火柱：逐根拔起，柱身亮芯条 + 两道节环，起时落小尘环。</summary>
        private void DrawPillars(PxPainter p, float t)
        {
            float sq = Crush, settle = Settle;
            for (int i = 0; i < Pillar.Length; i++)
            {
                float t0 = i * 0.07f;
                float age = t - t0;
                if (age <= 0f) continue;
                float rise = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.14f));
                float h = (62f + 8f * PxStick.H(_seed, i, 3)) * rise * settle;
                if (h < 3f) continue;
                float x = Pillar[i][0] * (1f - 0.06f * sq);
                float y0 = Pillar[i][1] * (1f - 0.06f * sq);
                float w = 12.5f;
                float lean = 1.5f * (float)Math.Sin(t * 6f + i * 1.3f);
                PxTechFamKit.SolidFlame(p, x, y0, h, w, lean, 1.6f, t + i * 0.13f,
                    _seed + 20 + i * 5, C3, C5, C6, 1f);
                PxTechFamKit.SolidFlame(p, x + 0.8f, y0, h * 0.70f, w * 0.55f, lean, 1.2f,
                    t + i * 0.17f, _seed + 60 + i * 5, C4, C5, C7, 1f);
                // 柱身亮芯条
                p.Line(x, y0 - h * 0.72f, x, y0, C6, 1f);
                // 两道节环
                for (int b = 1; b <= 2; b++)
                {
                    float yy = y0 - h * b / 3f;
                    p.Line(x - 3.5f, yy, x + 3.5f, yy, C4, 1f);
                    p.Dot(x, yy - 1f, C7, 1f);
                }
                // 拔起时的小尘环
                if (age < 0.14f)
                {
                    float dr = 9f + 5f * PxMath.Seg(age, 0f, 0.14f);
                    PxTechFamKit.GroundBand(p, x, y0, dr, dr * 0.34f, 0.70f, C2, C3, C4, 1f);
                }
            }
        }

        /// <summary>穹顶厚环：连成四柱之顶，环上立 8 根小焰尖；随微收下沉内缩。</summary>
        private void DrawTopRing(PxPainter p, float t)
        {
            float age = t - 0.30f;
            if (age <= 0f) return;
            float g = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.20f));
            if (g <= 0.02f) return;
            float sq = Crush, settle = Settle;
            float rx = (46f - 4f * sq) * g;
            float ry = 13f * g;
            float ryTop = RingY0 + 5f * sq;
            PxTechFamKit.GroundBand(p, 0f, ryTop, rx, ry, 0.68f, C2, C4, C6, 1f);
            PxStick.Ring(p, 0f, ryTop, rx * 0.68f, ry * 0.66f, 1.4f, C6, 1f, 0f, 0f, 0);
            // 环上 8 根小焰尖
            for (int i = 0; i < 8; i++)
            {
                float an = PxMath.TAU * i / 8f;
                float tx = (float)Math.Cos(an) * rx;
                float ty = ryTop + (float)Math.Sin(an) * ry;
                float h = 9f * settle * (0.8f + 0.3f * PxStick.H(_seed, i, 7));
                if (h < 2.5f) continue;
                PxTechFamKit.SolidFlame(p, tx, ty, h, 4.5f, (float)Math.Cos(an) * 2f, 0.8f,
                    t + i * 0.12f, _seed + 100 + i * 5, C3, C5, C7, 1f);
            }
        }

        /// <summary>俯冲余烬自上方落下 + 笼内打转烬屑。</summary>
        private void DrawDive(PxPainter p, float t)
        {
            for (int i = 0; i < 8; i++)
            {
                float cyc = PxMath.Fract(t * 0.85f + i / 8f);
                float x = -38f + 76f * PxStick.H(_seed, i, 51);
                float y = -84f + 76f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * Settle, 1.5f, Spark, 0.4f);
            }
            PxStick.Sparks(p, 0f, -6f, t, 0.40f, 0.70f, 10, 0f, PxMath.TAU, 20f, 48f, -16f,
                _seed + 11, Spark, 1f, 1f, 0f);
        }
    }
}
