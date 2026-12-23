using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙吟·震胸（px-tech-longyin_zhenxiong）：喉间滚出一声低沉长吟，声浪不响在耳边，
    /// 直震得对面胸口发闷，心气不稳者先软了腿。自绘重做（暖橙红 8 阶，228×150 / 1.8s / 30fps / 贴地，命中拍 0.48s）。
    /// 分镜：喉间蓄一口低吟（胸口位置实心暗火团 + 两圈内压短弧，0–0.20s）→ 三道厚重实心声浪弧
    /// 自左向右层层推压（粗厚、毛边断口，弧口朝胸口）→ 命中拍：胸口一记实心闷震：厚环 + 五根短焰舌 +
    /// 溅火星 + 亮核，不炸开 → 震后热浪余波与余烬拖到末帧。全程实心笔触（a=1 整阶跳变），
    /// 不用细线椭圆环、不用棋盘网点、不用白色星爆。
    /// </summary>
    public sealed class PxTechLongyinZhenxiong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longyin_zhenxiong", "龙吟·震胸", 228, 150, 114, 124, 1.8f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351308");
        private static readonly uint C2 = PxColor.Hex("#531C0A");
        private static readonly uint C3 = PxColor.Hex("#92310F");
        private static readonly uint C4 = PxColor.Hex("#D04915");
        private static readonly uint C5 = PxColor.Hex("#FF5A1A");
        private static readonly uint C6 = PxColor.Hex("#FFB184");
        private static readonly uint C7 = PxColor.Hex("#FFDAC2");
        private static readonly uint[] Spark =
        {
            PxColor.Hex("#FFDAC2"), PxColor.Hex("#FF9D3D"), PxColor.Hex("#FF5A1A"), PxColor.Hex("#DA4614")
        };

        private const float MouthX = -56f, MouthY = -38f;
        private const float HitX = 26f, HitY = -38f;
        private const float THit = 0.48f;
        private readonly int _seed = 8790;
        private float _t;

        public void Update(float dt) { _t += dt; }

        /// <summary>主体包络：1.25s 起回落，末段留一点余波不淡空。</summary>
        private float Tail { get { return 1f - 0.86f * PxMath.Smooth(1.25f, 1.72f, _t); } }

        public void DrawBack(PxPainter p)
        {
            if (_t < 0.03f) return;
            p.Ellipse(HitX, 2f, 24f, 4.5f, C1, 1f);
            p.Ellipse(MouthX, 2f, 16f, 3.5f, C1, 1f);
            p.Ellipse(0f, 2f, 46f, 3.0f, C2, 1f);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;

            DrawMouth(p, t);
            DrawWaves(p, t);
            DrawHit(p, t);
            DrawEmbers(p, t);
        }

        /// <summary>起手喉间蓄吟：三层实心暗火团 + 两圈内压短弧；声浪起后消退。</summary>
        private void DrawMouth(PxPainter p, float t)
        {
            float breath = PxMath.Smooth(0.16f, 0.34f, t);
            float g = 0.4f + 0.6f * (1f - breath);
            if (g < 0.05f) return;
            ThickArc(p, MouthX, MouthY, 9.0f * g, -0.95f * (float)Math.PI, -0.05f * (float)Math.PI, 2, C3);
            ThickArc(p, MouthX, MouthY, 6.5f * g, -0.90f * (float)Math.PI, -0.10f * (float)Math.PI, 2, C4);
            p.Circle(MouthX, MouthY, 6.5f * g, C3, 1f);
            p.Circle(MouthX, MouthY, 4.0f * g, C4, 1f);
            p.Circle(MouthX, MouthY, 2.0f * g, C6, 1f);
        }

        /// <summary>三道厚重声浪弧：自左向右层层推压，粗厚带毛边断口，弧口朝胸口。</summary>
        private void DrawWaves(PxPainter p, float t)
        {
            float tail = Tail;
            for (int j = 0; j < 3; j++)
            {
                float t0 = 0.14f + j * 0.10f;
                float age = t - t0;
                if (age <= 0f) continue;
                float q = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.30f));
                if (q <= 0.02f) continue;
                float x = -56f + 82f * q;
                float r = 26f - 3f * j;
                uint col = j == 0 ? C5 : j == 1 ? C4 : C3;
                ThickArc(p, x, MouthY, r, -0.5f * (float)Math.PI, 0.5f * (float)Math.PI, 3, C3);
                ThickArc(p, x, MouthY, r, -0.5f * (float)Math.PI, 0.5f * (float)Math.PI, 2, col);
                // 弧沿两滴短火涎
                for (int d = -1; d <= 1; d += 2)
                {
                    float h = 6f + 3f * (float)Math.Sin(t * 12f + d + j);
                    if (h < 2.5f) continue;
                    PxTechFamKit.SolidFlame(p, x + d * r * 0.5f, MouthY + d * r * 0.5f, h, 4.5f,
                        d * 1.4f, 0.8f, t + d + j, _seed + 20 + j * 5 + d, C3, C5, C6, 1f);
                }
            }
        }

        /// <summary>命中拍：胸口厚环闷震 + 五根短焰舌 + 亮核；不炸开。</summary>
        private void DrawHit(PxPainter p, float t)
        {
            float age = t - THit;
            if (age <= 0f) return;
            // 两道压缩震环：一紧再紧
            for (int j = 0; j < 2; j++)
            {
                float ag = age - j * 0.09f;
                if (ag <= 0f || ag > 0.10f) continue;
                float rx = 22f - 5f * j;
                uint mid = j == 0 ? C5 : C4;
                uint hot = j == 0 ? C7 : C6;
                PxTechFamKit.GroundBand(p, HitX, HitY, rx, rx * 0.72f, 0.70f, C2, mid, hot, 1f);
            }
            // 胸口贴地热浪带
            if (age < 0.50f)
            {
                PxTechFamKit.GroundBand(p, HitX, -2f, 30f, 8f, 0.72f, C2, C3, C4, 1f);
            }
            // 五根短焰芒
            if (age < 0.14f)
            {
                float k = 1f - age / 0.14f;
                for (int i = 0; i < 5; i++)
                {
                    float ang = -1.1f + 2.2f * i / 4f;
                    float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                    float len = 9f + 5f * k;
                    PxStick.Seg(p, HitX + cs * 5f, HitY + sn * 5f, HitX + cs * len, HitY + sn * len, 2, C4, 1f);
                    p.Dot(HitX + cs * len, HitY + sn * len, C6, 1f);
                }
            }
            // 亮核
            if (age < 0.12f)
            {
                float k = 1f - age / 0.12f;
                float r = 5f + 4f * k;
                p.Circle(HitX, HitY, r, C5, 1f);
                p.Circle(HitX, HitY, r * 0.60f, C6, 1f);
                p.Circle(HitX, HitY, r * 0.30f, C7, 1f);
                p.Glow(HitX, HitY, r * 2.2f, C5, 0.34f * k);
            }
            PxStick.Sparks(p, HitX, HitY, t, THit, 0.50f, 7, -0.9f, 0.9f, 22f, 52f, -8f,
                _seed + 13, Spark, 1f, 1f, 0f);
        }

        /// <summary>震后热浪余波与上浮余烬。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            if (t < 0.30f) return;
            for (int i = 0; i < 7; i++)
            {
                float life = 0.9f + 0.4f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.95f / life + PxStick.H(_seed, i, 22));
                float bx = -45f + 90f * PxStick.H(_seed, i, 23);
                float x = bx + 6f * cyc + 3f * (float)Math.Sin(cyc * 7f + i);
                float y = HitY + 4f - 52f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * Tail, 1.4f, Spark, 0.4f);
            }
            // 尾段胸口几点暗余炭
            if (t > 1.25f)
            {
                for (int i = 0; i < 3; i++)
                {
                    float px0 = HitX - 8f + 8f * i;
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
