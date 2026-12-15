using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心火律（006）本批专用画笔：皮下脉络、皮下血光、细热浪。
    /// 仅供本批 PxTechXuefei / PxTechPingxin / PxTechXinyan / PxTechFennian 使用，别的条目不调用。
    /// 几何全部自绘，只沿用像素画通用手法（1px 线、暗到亮内堆叠、逐点抖动）；不借任何上游特效的几何与时序。
    /// hot 约定为 hot-first：hot[0] 最亮，末位最暗。
    /// </summary>
    public static class PxBrushBlood
    {
        /// <summary>一段皮下脉络：暗红打底一条，上叠一条稍亮芯，k 为透出强度 0~1。</summary>
        public static void Vein(PxPainter p, float x0, float y0, float x1, float y1, float k, uint[] hot)
        {
            if (k <= 0.02f) return;
            p.Line(x0, y0, x1, y1, hot[4], 0.60f * k);
            p.Line(x0 + 0.3f, y0 - 0.3f, x1 + 0.3f, y1 - 0.3f, hot[2], 0.42f * k);
        }

        /// <summary>折角脉络：点列逐段相连，分叉结节处点一颗亮红。</summary>
        public static void VeinPoly(PxPainter p, float[][] pts, float k, uint[] hot)
        {
            if (k <= 0.02f || pts.Length < 2) return;
            for (int i = 1; i < pts.Length; i++)
                Vein(p, pts[i - 1][0], pts[i - 1][1], pts[i][0], pts[i][1], k, hot);
            for (int i = 1; i < pts.Length - 1; i++)
                p.Dot(pts[i][0], pts[i][1], hot[3], 0.50f * k);
        }

        /// <summary>一缕细热浪：向上飘 2–3 个抖动点，越往上越淡；只做轻扰，不做蒸汽柱。</summary>
        public static void HeatWisp(PxPainter p, float x, float y, float k, int seed, float t,
            uint[] cols, float wind = 0f)
        {
            if (k <= 0.02f) return;
            for (int i = 0; i < 3; i++)
            {
                float u = i / 2f;
                float yy = y - u * 6f;
                float wob = (float)Math.Sin(t * 6.2f + seed + i * 1.8f) * (0.6f + u * 0.7f);
                float xx = x + wob + wind * u;
                p.Dot(xx, yy, i == 0 ? cols[1] : cols[2], (1f - u * 0.6f) * 0.5f * k);
            }
        }
    }
}
