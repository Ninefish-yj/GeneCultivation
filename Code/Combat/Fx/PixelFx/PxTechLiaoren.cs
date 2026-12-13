using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎刃专属特效「余温线」：一条从握把爬到刃尖、随刀挥出、最后在接触点拧成螺旋收束的细橙线。
    /// 单一母题四阶段——收束(0–0.10s) / 划出(0.10–0.28s) / 算账(0.28–0.42s) / 余温(0.42–1.2s)。
    /// 不叠任何现成特效、不出粒子云、不做大爆闪；配色四档：冷白 #FFFFFF / 亮橙 #FF7A2A / 暗红 #8F2B10 / 炭黑 #1A1010。
    /// 160×160、1.2s、30fps 共 36 帧；全像素取整对齐，无半像素、无抗锯齿、无渐变；每帧只画当前阶段图元。
    /// </summary>
    public sealed class PxTechLiaoren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liaoren", "燎刃·余温线", 160, 160, 80, 80, 1.2f, 30, "ground");

        private static readonly uint White = PxColor.Hex("#FFFFFF");
        private static readonly uint Orange = PxColor.Hex("#FF7A2A");
        private static readonly uint Ember = PxColor.Hex("#8F2B10");
        private static readonly uint Coal = PxColor.Hex("#1A1010");

        private const float CrawlEnd = 0.10f;
        private const float SwingEnd = 0.28f;
        private const float ScrewEnd = 0.42f;

        // 局部坐标（原点画布中心），全部取整落点。
        private const int Gx = -28, Gy = 24;
        private const int Tx = 28, Ty = -20;
        private const int Cx = 18, Cy = -14;

        // 划出阶段二次贝塞尔弧：握把侧 → 外鼓控制点 → 刃尖接触点。
        private const int Ax = -28, Ay = 22;
        private const int Qx = 34, Qy = -4;
        private const int Bx = 26, By = -18;

        // 余温阶段落点（地面 4 个 2px 暗红点，确定性位置）。
        private static readonly int[,] Embers =
        {
            { 18, 18 }, { 4, -2 }, { -10, 20 }, { -24, 8 }
        };

        private float _t;

        public PxTechLiaoren() { }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Meta.Duration) _t = Meta.Duration;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            if (_t < CrawlEnd) DrawCrawl(p);
            else if (_t < SwingEnd) DrawSwing(p);
            else if (_t < ScrewEnd) DrawScrew(p);
            else DrawEmbers(p);
        }

        // ---- 阶段一：收束。握把起一条 2px 亮橙线沿刃口爬到尖端，两侧 1px 暗红外沿；8fps 阶梯轻抖。
        private void DrawCrawl(PxPainter p)
        {
            float u = PxMath.Clamp(_t / CrawlEnd);
            int step = (int)Math.Floor(_t * 8f);
            int shake = (PxMath.Rand(step, 11) - 0.5f) > 0.5f ? 1 : 0;

            int hx = RX(PxMath.Lerp(Gx, Tx, u)) + shake;
            int hy = RX(PxMath.Lerp(Gy, Ty, u));

            var pts = PolyLine(Gx + shake, Gy, hx, hy);
            Stroke(p, pts, Orange, Ember, true);
            Block(p, Gx, Gy, Coal);
        }

        // ---- 阶段二：划出。连续贝塞尔弧，2px 主线 + 暗红外沿；尾端最多 3 处 1px 短划；留暗红焦痕弧。
        private void DrawSwing(PxPainter p)
        {
            float u = PxMath.Seg(_t, CrawlEnd, SwingEnd);

            // 焦痕弧：固定 6 帧不衰减，之后每 4 帧降一级，最低剩 1/4。
            int k = (int)Math.Round((_t - CrawlEnd) * Meta.Fps);
            float scorchA = 0.35f;
            if (k > 6)
            {
                int level = (k - 6) / 4;
                scorchA *= Math.Max(0.25f, 1f - level * 0.25f);
            }
            Stroke(p, BezierPoints(1f), Ember, Ember, false, scorchA);

            // 主线：沿弧连续长出，2px。
            Stroke(p, BezierPoints(u), Orange, Ember, true);

            // 尾端离散短划：最多 3 条 1px 短杠，不是粒子云。
            if (u > 0.55f)
            {
                for (int i = 0; i < 3; i++)
                {
                    float a = PxMath.Rand(i, 23) * 1.6f - 0.8f;
                    int px = RX(Bx + PxMath.Rand(i, 31) * 8f - 4f);
                    int py = RX(By + PxMath.Rand(i, 37) * 6f - 3f);
                    p.Line(px, py, RX(px + (float)Math.Cos(a) * 3f), RX(py + (float)Math.Sin(a) * 3f), Orange, 0.85f);
                }
            }
        }

        // ---- 阶段三：算账。接触点拧成 2.5 圈等角螺旋，2px 主线、无外沿；中心白芯 2×2 只亮 1 帧。
        private void DrawScrew(PxPainter p)
        {
            // 焦痕弧继续垫底，再衰减。
            int k = (int)Math.Round((_t - CrawlEnd) * Meta.Fps);
            float scorchA = 0.35f * Math.Max(0.25f, 1f - Math.Max(0, (k - 6) / 4) * 0.25f);
            Stroke(p, BezierPoints(1f), Ember, Ember, false, scorchA);

            float u = PxMath.OutCubic(PxMath.Seg(_t, SwingEnd, ScrewEnd));
            const float turns = 2.5f;
            float thetaMax = turns * PxMath.TAU;
            float theta = thetaMax * u;
            const float b = 0.75f; // 螺旋步进：每弧度外扩 0.75px，圈距约 1px

            var pts = new List<(int, int)>();
            for (float th = 0f; th <= theta; th += 0.16f)
            {
                float r = b * th;
                pts.Add((RX(Cx + r * (float)Math.Cos(th)), RX(Cy + r * (float)Math.Sin(th))));
            }
            Stroke(p, pts, Orange, Ember, false);

            // 白芯：仅一帧，2×2 共 4px，只占螺旋中心。
            int frame = (int)Math.Round(_t * Meta.Fps);
            if (frame == 10) Block(p, Cx - 1, Cy - 1, White);
        }

        // ---- 阶段四：余温。螺旋散成 4 个 2px 暗红点，每 4 帧亮/暗一档；最后 2 帧同时消失。
        private void DrawEmbers(PxPainter p)
        {
            int frame = (int)Math.Round(_t * Meta.Fps);
            if (frame >= Meta.Fps * Meta.Duration - 2) return;

            bool on = (frame / 4) % 2 == 0;
            uint c = on ? Ember : Coal;
            for (int i = 0; i < Embers.GetLength(0); i++)
                Block(p, Embers[i, 0], Embers[i, 1], c);
        }

        // ---------- 笔触工具：全部落点取整，无半像素 ----------

        private static int RX(float v) { return (int)Math.Round(v); }

        private static List<(int, int)> BezierPoints(float portion)
        {
            var pts = new List<(int, int)>();
            const int steps = 48;
            for (int i = 0; i <= steps; i++)
            {
                float t = (i / (float)steps) * portion;
                pts.Add((RX(Bezier(Ax, Qx, Bx, t)), RX(Bezier(Ay, Qy, By, t))));
            }
            return pts;
        }

        private static List<(int, int)> PolyLine(int x0, int y0, int x1, int y1)
        {
            var pts = new List<(int, int)> { (x0, y0) };
            int dx = Math.Abs(x1 - x0), dy = -Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1;
            int err = dx + dy, x = x0, y = y0;
            while (x != x1 || y != y1)
            {
                int e2 = err * 2;
                if (e2 >= dy) { err += dy; x += sx; }
                if (e2 <= dx) { err += dx; y += sy; }
                pts.Add((x, y));
            }
            return pts;
        }

        /// <summary>沿点串描连续 2px 主线（段间 Bresenham 连线，不留采样空隙）；halo 时两侧再各补 1px 暗红外沿。alpha 仅焦痕弧使用。</summary>
        private static void Stroke(PxPainter p, List<(int, int)> pts, uint core, uint edge, bool halo, float alpha = 1f)
        {
            for (int i = 0; i < pts.Count; i++)
            {
                int x = pts[i].Item1, y = pts[i].Item2;
                if (i >= pts.Count - 1)
                {
                    p.Px(x, y, core);
                    continue;
                }
                int nx = pts[i + 1].Item1, ny = pts[i + 1].Item2;
                int dx = nx - x, dy = ny - y;

                // 段法向（像素级：取主轴垂直方向）
                int ox = 0, oy = 0;
                if (Math.Abs(dx) >= Math.Abs(dy)) oy = 1; else ox = 1;

                // 主线 + 法向错开一行的第二根主线，凑成连续 2px 宽。
                p.Line(x, y, nx, ny, core, alpha);
                p.Line(x + ox, y + oy, nx + ox, ny + oy, core, alpha);

                if (halo)
                {
                    p.Dot(x + ox * 2, y + oy * 2, edge, alpha);
                    p.Dot(x - ox * 2, y - oy * 2, edge, alpha);
                }
                else if (alpha < 1f)
                {
                    p.Dot(x - ox, y - oy, edge, alpha);
                }
            }
        }

        /// <summary>2×2 实心小块（余温点 / 白芯）。</summary>
        private static void Block(PxPainter p, int x, int y, uint c)
        {
            p.Px(x, y, c);
            p.Px(x + 1, y, c);
            p.Px(x, y + 1, c);
            p.Px(x + 1, y + 1, c);
        }

        private static float Bezier(float a, float q, float b, float t)
        {
            float mt = 1f - t;
            return mt * mt * a + 2f * mt * t * q + t * t * b;
        }
    }
}
