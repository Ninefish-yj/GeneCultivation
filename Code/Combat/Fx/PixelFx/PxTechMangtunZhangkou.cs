using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蟒吞·张口（tq_mangtun_zhangkou）：Ranged 普攻起手。
    /// 白亮巨影张口一合，黑压压的腹影罩向人多的地界，被口风卷到的人先觉一阵闷热。
    /// 自绘重做（赤暗红 8 阶，204×136 / 2.2s / 30fps / 贴地）。
    /// 分镜：上下颚两道厚弧形剪影（暗红厚弧 + 缘上白热亮边 + 一排三角焰齿）张开
    /// → 猛然合拢：咬合处实心亮闪 + 一圈小冲击 → 口下铺开大片暗红腹影（不规则实心暗红斑 + 贴地暗环）
    /// → 口风把几粒火星/碎绒往口心卷，收尾散开。全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechMangtunZhangkou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-mangtun_zhangkou", "蟒吞·张口", 204, 136, 102, 112, 2.2f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#350D04");
        private static readonly uint C2 = PxColor.Hex("#531104");
        private static readonly uint C3 = PxColor.Hex("#921D05");
        private static readonly uint C4 = PxColor.Hex("#D02804");
        private static readonly uint C5 = PxColor.Hex("#FF2800");
        private static readonly uint C6 = PxColor.Hex("#FF9C79");
        private static readonly uint C7 = PxColor.Hex("#FFD0BD");
        private static readonly uint[] Spark = {
            PxColor.Hex("#FFD0BD"), PxColor.Hex("#FF8430"), PxColor.Hex("#FF2800"), PxColor.Hex("#DA2D07") };

        private const float Mx = 0f, My = -34f;
        private const float TClose0 = 0.55f, TClose1 = 0.70f;
        private const float TGone0 = 1.80f, TGone1 = 2.23f;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Settle { get { return 1f - PxMath.Smooth(TGone0, TGone1, _t); } }
        private float Open
        {
            get
            {
                if (_t < TClose0) return PxMath.Smooth(0.05f, 0.35f, _t);
                return 1f - PxMath.Smooth(TClose0, TClose1, _t);
            }
        }

        private static List<float[]> ArcPts(float cy, float a0, float a1, float r, float sy)
        {
            var pts = new List<float[]>();
            int n = 12;
            for (int i = 0; i <= n; i++)
            {
                float th = a0 + (a1 - a0) * i / n;
                pts.Add(new[] { Mx + r * (float)Math.Cos(th), cy + sy * r * (float)Math.Sin(th) });
            }
            return pts;
        }

        private void DrawJaw(PxPainter p, bool upper, float open, float k, float t)
        {
            if (k <= 0.20f) return;
            float offY = upper ? -8f * open : 11f * open;
            float cy = My + offY;
            float a0, a1;
            if (upper) { a0 = (float)Math.PI * 1.18f; a1 = (float)Math.PI * 1.82f; }
            else { a0 = (float)Math.PI * 0.18f; a1 = (float)Math.PI * 0.82f; }

            // 厚弧剪影：外描边 → 厚体 → 内缘白热亮边
            var outer = ArcPts(cy, a0, a1, 44f, 0.62f);
            var inner = ArcPts(cy, a1, a0, 33f, 0.62f);
            var poly = new List<float[]>(outer);
            poly.AddRange(inner);
            p.Poly(poly.ToArray(), C2, 1f);

            var outer2 = ArcPts(cy, a0, a1, 41f, 0.62f);
            var inner2 = ArcPts(cy, a1, a0, 34.5f, 0.62f);
            var poly2 = new List<float[]>(outer2);
            poly2.AddRange(inner2);
            p.Poly(poly2.ToArray(), C3, 1f);

            // 内缘亮边（沿内弧一排亮点）
            for (int i = 0; i <= 6; i++)
            {
                float th = a0 + (a1 - a0) * i / 6f;
                float ex = Mx + 33f * (float)Math.Cos(th);
                float ey = cy + 0.62f * 33f * (float)Math.Sin(th);
                p.Dot(ex, ey, upper ? C6 : C5, 1f);
            }

            // 一排三角焰齿（朝口心）
            int teeth = 6;
            for (int i = 0; i < teeth; i++)
            {
                float th = a0 + (a1 - a0) * (i + 0.5f) / teeth;
                float bx = Mx + 33f * (float)Math.Cos(th);
                float by = cy + 0.62f * 33f * (float)Math.Sin(th);
                float tx = Mx + 24f * (float)Math.Cos(th);
                float ty = cy + 0.62f * 24f * (float)Math.Sin(th);
                float nx = -(float)Math.Sin(th), ny = (float)Math.Cos(th);
                p.Poly(new[]
                {
                    new[] { bx + nx * 2.2f, by + ny * 2.2f },
                    new[] { bx - nx * 2.2f, by - ny * 2.2f },
                    new[] { tx, ty },
                }, C7, 1f);
            }
            p.Glow(Mx, cy, 20f, C5, 0.16f * k);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = Settle;
            // 口下铺开的大片暗红腹影：不规则实心暗红斑 + 贴地暗环
            if (k > 0.18f)
            {
                p.Ellipse(Mx, 2f, 46f, 10f, C1, 1f);
                p.Ellipse(Mx - 10f, 1.4f, 30f, 7f, C2, 1f);
                p.Ellipse(Mx + 14f, 1.8f, 26f, 6f, C2, 1f);
            }
            PxTechFamKit.GroundBand(p, Mx, 1f, 40f, 9f, 0.78f, C1, C2, C3, 1f * k);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = Settle;
            float open = Open;
            float age = t - TClose1;

            if (k > 0.04f)
            {
                DrawJaw(p, false, open, k, t);
                DrawJaw(p, true, open, k, t);

                // 合拢拍：咬合处实心亮闪 + 一圈小冲击
                if (age >= 0f && age < 0.30f)
                {
                    float bk = 1f - age / 0.30f;
                    p.Circle(Mx, My, 8.0f * bk, C4, 1f);
                    p.Circle(Mx, My, 4.6f * bk, C6, 1f);
                    p.Circle(Mx, My, 2.2f * bk, C7, 1f);
                    p.Glow(Mx, My, 14f * bk, C5, 0.34f * bk);
                    if (age < 0.22f)
                    {
                        float q = age / 0.22f;
                        PxStick.Ring(p, Mx, My, 8f + 20f * PxMath.OutCubic(q), 7f + 16f * PxMath.OutCubic(q),
                            1.4f, q < 0.4f ? C6 : C4, 1f);
                    }
                }

                // 口风：几粒火星/碎绒往口心卷
                for (int i = 0; i < 6; i++)
                {
                    float cyc = PxMath.Fract(t * 1.1f + i * 0.17f);
                    float an = i * (float)Math.PI / 3f + 0.3f;
                    float r = 36f * (1f - cyc);
                    float ex = Mx + r * (float)Math.Cos(an);
                    float ey = My + 0.62f * r * (float)Math.Sin(an);
                    PxEmberBrush.Ember(p, ex, ey, (1f - cyc) * k, 1.4f, Spark, 0f);
                }
            }

            // 合拢后口下余热明灭：末段也留几粒实心余温点，不随 k 归零
            if (age > 0.10f)
            {
                for (int i = 0; i < 5; i++)
                {
                    float tw = 0.55f + 0.45f * (float)Math.Sin(t * 13f + i * 1.8f);
                    p.Dot(Mx - 24f + i * 12f, 1f, tw > 0.6f ? C4 : C3, 1f);
                }
            }
        }
    }
}
