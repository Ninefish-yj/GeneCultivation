using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>折线与分叉（上游 core/shapes.js 的 bolt / forks 移植），电弧、闪电、裂纹共用。</summary>
    public static class PxArc
    {
        /// <summary>中点位移生成一条折线：depth 次细分，每段中点横向偏移 ±jag×段长。</summary>
        public static List<float[]> Bolt(PxMath.Rng r, float x0, float y0, float x1, float y1, float jag = 0.22f, int depth = 5)
        {
            var pts = new List<float[]> { new[] { x0, y0 }, new[] { x1, y1 } };
            for (int d = 0; d < depth; d++)
            {
                var next = new List<float[]> { pts[0] };
                for (int i = 1; i < pts.Count; i++)
                {
                    float ax = pts[i - 1][0], ay = pts[i - 1][1], bx = pts[i][0], by = pts[i][1];
                    float dx = bx - ax, dy = by - ay, L = (float)Math.Sqrt(dx * dx + dy * dy);
                    float off = (r.Next() * 2f - 1f) * jag * L;
                    float nx = -dy / (L == 0f ? 1f : L), ny = dx / (L == 0f ? 1f : L);
                    next.Add(new[] { (ax + bx) / 2f + nx * off, (ay + by) / 2f + ny * off });
                    next.Add(pts[i]);
                }
                pts = next;
            }
            return pts;
        }

        /// <summary>从一条折线上分叉出 count 条短支。</summary>
        public static List<List<float[]>> Forks(PxMath.Rng r, List<float[]> path, int count = 3, float len = 20f,
            float jag = 0.3f, float spread = 0.9f)
        {
            var outp = new List<List<float[]>>();
            if (path.Count < 3) return outp;
            for (int k = 0; k < count; k++)
            {
                int i = 1 + (int)Math.Floor(r.Next() * (path.Count - 2));
                float x = path[i][0], y = path[i][1], px = path[i - 1][0], py = path[i - 1][1];
                float a = (float)Math.Atan2(y - py, x - px) + (r.Next() < 0.5f ? -1f : 1f) * spread * (0.4f + 0.6f * r.Next());
                float l = len * (0.4f + 0.6f * r.Next());
                outp.Add(Bolt(r, x, y, x + (float)Math.Cos(a) * l, y + (float)Math.Sin(a) * l, jag, 3));
            }
            return outp;
        }

        /// <summary>画一条弧：沿线的柔光、内层光晕线、白热芯。</summary>
        public static void Draw(PxPainter p, List<float[]> path, uint halo, uint glow, float k)
        {
            if (k <= 0.05f) return;
            for (int i = 1; i < path.Count; i++)
            {
                float ax = path[i - 1][0], ay = path[i - 1][1], bx = path[i][0], by = path[i][1];
                p.GlowLine(ax, ay, bx, by, 5f, glow, 0.18f * k);
                p.Line(ax + 1f, ay, bx + 1f, by, halo, k * 0.8f);
                p.Line(ax, ay, bx, by, i < path.Count * 0.6f ? PxColor.White : halo, Math.Min(1f, k * 1.4f));
            }
        }
    }
}
