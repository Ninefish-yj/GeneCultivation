using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// MIT License, Copyright (c) 2026 Hugo Duprez）。ice 片共用库：多边形几何、冰面玻璃片 Panes、冰锥/晶刺、
    /// 雪花、裂纹游走与绘制、循环粒子、抛体闭式解。
    /// </summary>
    public static class PxIceLib
    {
        // ---- 多边形几何（_lib.js inPoly / centroid / splitPoly）

        public static bool InPoly(List<float[]> pts, float x, float y)
        {
            bool inside = false;
            for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
            {
                float xi = pts[i][0], yi = pts[i][1], xj = pts[j][0], yj = pts[j][1];
                if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) inside = !inside;
            }
            return inside;
        }

        public static (float X, float Y, float Area) Centroid(List<float[]> pts)
        {
            float a = 0, cx = 0, cy = 0;
            for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
            {
                float x0 = pts[j][0], y0 = pts[j][1], x1 = pts[i][0], y1 = pts[i][1];
                float k = x0 * y1 - x1 * y0;
                a += k; cx += (x0 + x1) * k; cy += (y0 + y1) * k;
            }
            if (Math.Abs(a) < 1e-6f)
            {
                float sx = 0, sy = 0;
                foreach (var q in pts) { sx += q[0]; sy += q[1]; }
                return (sx / pts.Count, sy / pts.Count, 0f);
            }
            return (cx / (3 * a), cy / (3 * a), Math.Abs(a) / 2);
        }

        public static List<List<float[]>> SplitPoly(List<float[]> pts, float x, float y, float ang)
        {
            float nx = -(float)Math.Sin(ang), ny = (float)Math.Cos(ang);
            float Side(float[] q) => (q[0] - x) * nx + (q[1] - y) * ny;
            var L = new List<float[]>(); var Rt = new List<float[]>();
            for (int i = 0; i < pts.Count; i++)
            {
                var p = pts[i]; var q = pts[(i + 1) % pts.Count];
                float sp = Side(p), sq = Side(q);
                (sp >= 0 ? L : Rt).Add(p);
                if (sp >= 0 != sq >= 0)
                {
                    float u = sp / (sp - sq);
                    var m = new[] { p[0] + (q[0] - p[0]) * u, p[1] + (q[1] - p[1]) * u };
                    L.Add(m); Rt.Add(m);
                }
            }
            var out_ = new List<List<float[]>>();
            if (L.Count >= 3) out_.Add(L);
            if (Rt.Count >= 3) out_.Add(Rt);
            return out_;
        }

        /** 颜色按亮度取冰阶（冰色阶 C 暗→亮），永不用最暗阶。 */
        public static uint IceOf(uint c, uint[] C)
        {
            int n = C.Length;
            float l = PxColor.Luma(c);
            int i = (int)Math.Round(((l < 0.12f ? 2 : 2 + l * 5.2f) * (n - 1)) / 7f);
            return C[PxMath.ClampInt(i, 1, n - 1)];
        }

        /** 多边形半透明填充（真混合，无抖动）：玻璃、冰面、光。 */
        public static void GlassPoly(PxPainter p, List<float[]> pts, uint c, float a)
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var q in pts)
            {
                x0 = Math.Min(x0, q[0]); x1 = Math.Max(x1, q[0]);
                y0 = Math.Min(y0, q[1]); y1 = Math.Max(y1, q[1]);
            }
            p.Each(x0, y0, x1, y1, (x, y, sx, sy) =>
            {
                if (InPoly(pts, x + 0.5f, y + 0.5f)) p.BlendPx(sx, sy, c, a);
            });
        }

        /** 实心圆环：内半径 r-w 到 r，纯色不透明。 */
        public static void Ring(PxPainter p, float cx, float cy, float r, float w, uint c, float a = 1f)
        {
            float r0 = Math.Max(0f, r - w);
            p.Shade(cx - r, cy - r, cx + r, cy + r, (x, y, o) =>
            {
                float dx = x - cx, dy = y - cy, d2 = dx * dx + dy * dy;
                if (d2 > r * r || d2 < r0 * r0) return;
                o.C = c; o.A = a;
            });
        }

        /** 纯色不透明多边形填充（奇偶规则）。 */
        public static void PolySolid(PxPainter p, List<float[]> pts, uint c, float a = 1f)
        {
            PolyFill(p, pts, (x, y) => c, a);
        }

        /** 逐像素着色的多边形填充。 */
        public static void PolyFill(PxPainter p, List<float[]> pts, Func<float, float, uint> fn, float a = 1f)
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var q in pts)
            {
                x0 = Math.Min(x0, q[0]); x1 = Math.Max(x1, q[0]);
                y0 = Math.Min(y0, q[1]); y1 = Math.Max(y1, q[1]);
            }
            p.Each(x0, y0, x1, y1, (x, y, sx, sy) =>
            {
                if (InPoly(pts, x + 0.5f, y + 0.5f)) p.Put(sx, sy, fn(x, y), a);
            });
        }

        // ---- 冰面玻璃片（_lib.js Panes）

        public sealed class Pane
        {
            public List<float[]> Pts;
            public float X, Y, VX, VY, A, VA, F, VF;
            public float Lit = 0.6f, G = 1f, Drag = 0.3f, Bounce = 0.35f;
            public bool Rest;
            public float Brittle = 0f; // 0 = 不脆；否则为硬落地次数阈值
            public float Life, Max;
            public float RestT, Hits;
            public bool Solid;
            public float Tone, Ridge;
            public float Crumble;
        }

        public sealed class PxPanes
        {
            public List<Pane> List = new List<Pane>();
            private readonly Func<float, float> _ground;
            private readonly Action<Pane, float, float, float> _onLand;
            private readonly Action<Pane> _onCrumble;
            private readonly Action<Pane, float, float> _onSkid;

            public PxPanes(Func<float, float> ground, Action<Pane, float, float, float> onLand = null,
                Action<Pane> onCrumble = null, Action<Pane, float, float> onSkid = null)
            {
                _ground = ground ?? (x => float.PositiveInfinity);
                _onLand = onLand; _onCrumble = onCrumble; _onSkid = onSkid;
            }

            public int Count { get { return List.Count; } }

            public Pane Add(Pane q)
            {
                q.Max = q.Life;
                List.Add(q);
                return q;
            }

            public List<float[]> Corners(Pane q)
            {
                float ca = (float)Math.Cos(q.A), sa = (float)Math.Sin(q.A), k = (float)Math.Cos(q.F);
                var pts = new List<float[]>();
                foreach (var pt in q.Pts)
                {
                    float yy = pt[1] * k;
                    pts.Add(new[] { q.X + pt[0] * ca - yy * sa, q.Y + pt[0] * sa + yy * ca });
                }
                return pts;
            }

            public float Seat(Pane q)
            {
                float low = float.NegativeInfinity;
                foreach (var c in Corners(q)) low = Math.Max(low, c[1]);
                return low;
            }

            public void Update(float dt)
            {
                for (int i = List.Count - 1; i >= 0; i--)
                {
                    var q = List[i];
                    q.Life -= dt;
                    if (q.Life <= 0f) { List.RemoveAt(i); continue; }
                    float floor = _ground(q.X) - 0.5f;
                    if (q.Rest && !float.IsNaN(q.Crumble) && q.Crumble > 0)
                    {
                        q.RestT += dt;
                        if (q.RestT > q.Crumble)
                        {
                            _onCrumble?.Invoke(q);
                            List.RemoveAt(i);
                            continue;
                        }
                    }
                    if (q.Rest)
                    {
                        if (Math.Abs(q.VX) > 8) _onSkid?.Invoke(q, q.X, floor + 0.5f);
                        q.X += q.VX * dt;
                        q.VX -= q.VX * 7 * dt;
                        q.A += q.VA * dt;
                        q.VA -= q.VA * 9 * dt;
                        q.VF -= q.VF * 9 * dt;
                        q.F += q.VF * dt;
                        q.Y -= Seat(q) - floor;
                        continue;
                    }
                    q.VY += PxParticles.Gravity * q.G * dt;
                    q.VX -= q.VX * q.Drag * dt;
                    q.VY -= q.VY * q.Drag * dt;
                    q.X += q.VX * dt;
                    q.Y += q.VY * dt;
                    q.A += q.VA * dt;
                    q.F += q.VF * dt;
                    float low = Seat(q);
                    if (q.G <= 0 || low < floor || q.VY <= 0) continue;
                    q.Y -= low - floor;
                    if (q.VY > 70) { q.Hits++; _onLand?.Invoke(q, q.X, floor + 0.5f, q.VY); }
                    if (q.Brittle > 0 && q.VY > 70 && q.Hits >= q.Brittle) { List.RemoveAt(i); continue; }
                    if (q.VY > 70 && q.Bounce > 0)
                    {
                        q.VY = -q.VY * q.Bounce;
                        q.VX *= 0.75f; q.VA *= 0.6f; q.VF *= 0.5f;
                    }
                    else { q.Rest = true; q.VY = 0; }
                }
            }

            public void Draw(PxPainter p, uint[] C)
            {
                int n = C.Length;
                foreach (var q in List)
                {
                    float a = Math.Min(1f, q.Life / 0.35f);
                    var pts = Corners(q);
                    float k = (float)Math.Cos(q.F), face = Math.Abs(k);
                    float lv = q.Lit * (0.35f + 0.65f * face);
                    bool flash = face > 0.97f && !q.Rest;
                    if (face > 0.25f)
                    {
                        if (q.Solid && !float.IsNaN(q.Tone))
                        {
                            uint col = flash ? C[n - 1] : C[PxMath.ClampInt((int)Math.Round(1 + q.Tone * 5 * (0.6f + 0.4f * face)), 1, n - 2)];
                            PolyFill(p, pts, (x, y) => col, a);
                        }
                        else if (q.Solid)
                        {
                            float rr = float.IsNaN(q.Ridge) ? -(float)Math.PI / 2 : q.Ridge;
                            float cr = (float)Math.Cos(rr), sr = (float)Math.Sin(rr), ca = (float)Math.Cos(q.A), sa = (float)Math.Sin(q.A);
                            float rx = cr * ca - sr * k * sa, ry = cr * sa + sr * k * ca;
                            float nx = -ry, ny = rx;
                            if (nx * -0.55f + ny * -0.84f < 0) { nx = -nx; ny = -ny; }
                            uint lit = flash ? C[n - 1] : C[PxMath.ClampInt((int)Math.Round(3 + lv * 3), 3, n - 2)];
                            uint deep = C[PxMath.ClampInt((int)Math.Round(1 + lv * 2), 1, 3)];
                            PolyFill(p, pts, (x, y) =>
                            {
                                float d = (x - q.X) * nx + (y - q.Y) * ny;
                                return d > 0.6f ? lit : d > -0.6f ? C[n - 2] : deep;
                            }, a);
                        }
                        else
                        {
                            uint col = flash ? C[n - 1] : C[PxMath.ClampInt((int)Math.Round(3 + lv * 3), 3, n - 2)];
                            GlassPoly(p, pts, col, (0.3f + 0.35f * lv + (flash ? 0.3f : 0)) * a);
                        }
                    }
                    float cx = 0, cy = 0; int top = 0;
                    for (int i = 0; i < pts.Count; i++) { cx += pts[i][0]; cy += pts[i][1]; if (pts[i][1] < pts[top][1]) top = i; }
                    cx /= pts.Count; cy /= pts.Count;
                    for (int i = 0; i < pts.Count; i++)
                    {
                        float x0 = pts[i][0], y0 = pts[i][1];
                        float x1 = pts[(i + 1) % pts.Count][0], y1 = pts[(i + 1) % pts.Count][1];
                        float nx = y1 - y0, ny = x0 - x1;
                        if (nx * ((x0 + x1) / 2 - cx) + ny * ((y0 + y1) / 2 - cy) < 0) { nx = -nx; ny = -ny; }
                        float l = (float)Math.Sqrt(nx * nx + ny * ny); if (l < 1e-6f) l = 1f;
                        float lit = (-nx * 0.55f - ny * 0.84f) / l;
                        uint ec = face < 0.25f || lit > 0.35f ? C[n - 1] : lit > -0.25f ? C[n - 2]
                            : q.Solid ? C[1] : C[Math.Max(2, n - 4)];
                        p.Line(x0, y0, x1, y1, ec, a);
                    }
                    if (face > 0.7f) p.Dot(pts[top][0], pts[top][1], PxColor.White, a);
                    p.Glow(cx, cy, 5, C[n - 3], (flash ? 0.5f : 0.14f) * a);
                }
            }
        }

        // ---- 冰锥（_lib.js blade）

        public sealed class BladeOpts
        {
            public float A = 1f, Dim, Jag = -1f, Glint = -1f;
            public bool White;
        }

        public static void Blade(PxPainter p, float bx, float by, float tx, float ty, float w, uint[] C, BladeOpts o = null)
        {
            o = o ?? new BladeOpts();
            float dx = tx - bx, dy = ty - by, L = (float)Math.Sqrt(dx * dx + dy * dy);
            if (L < 1.5f || w < 0.5f) return;
            float ux = dx / L, uy = dy / L, nx = -uy, ny = ux;
            float a = o.A, dim = o.Dim, jag = o.Jag, glint = o.Glint;
            uint K(int i) => C[PxMath.ClampInt(i - (int)dim, 0, C.Length - 1)];
            float hw = w / 2;
            float Left(float u) => hw * (1 - u) + 0.35f;
            float Right(float u) => hw * (1 - u) * (jag >= 0 && u > jag ? 0.55f : 1) + 0.35f;
            float Ridge(float u) => -w * 0.12f * (1 - u);
            float pad = hw + 2;
            p.Shade(Math.Min(bx, tx) - pad, Math.Min(by, ty) - pad, Math.Max(bx, tx) + pad, Math.Max(by, ty),
                (x, y, osh) =>
                {
                    float rx = x - bx, ry = y - by;
                    float u = (rx * ux + ry * uy) / L, s = rx * nx + ry * ny;
                    if (u < 0) return;
                    float l = Left(Math.Min(u, 1)), r = Right(Math.Min(u, 1));
                    if (u > 1 || s < -l || s > r)
                    {
                        float over = u > 1 ? (u - 1) * L : 0;
                        float out_ = Math.Max(over, s < -l ? -l - s : s - r);
                        if (out_ < 1 && u < 1 + 1 / L) { osh.C = K(0); osh.A = a; }
                        return;
                    }
                    osh.A = a;
                    if (o.White) { osh.C = PxColor.White; return; }
                    float rd = Ridge(u);
                    uint c;
                    if (u > 0.88f) c = PxColor.White;
                    else if (Math.Abs(s - rd) < 0.55f) c = K(6);
                    else if (s < rd) c = s + l < 1 ? K(6) : (s + l) / Math.Max(1, rd + l) > 0.55f ? K(5) : K(4);
                    else c = r - s < 1.1f ? K(1) : (s - rd) / Math.Max(1, r - rd) > 0.5f ? K(2) : K(3);
                    if (jag >= 0 && Math.Abs(u - jag) * L < 0.8f && s > rd) c = K(6);
                    else if (s < rd && c != K(6) && (((int)Math.Floor(x) * 73856093) ^ ((int)Math.Floor(y) * 19349663)) % 997 < 30) c = K(7);
                    if (glint >= 0 && s <= rd + 0.6f)
                    {
                        float g = Math.Abs(u - glint) * L;
                        if (g < 0.8f) c = PxColor.White;
                        else if (g < 1.8f) c = K(6);
                    }
                    osh.C = c;
                });
        }

        // ---- 晶刺（sim.js crystal）

        public sealed class CrystalOpts
        {
            public float A = 1f, Glint = -1f;
            public bool White;
        }

        public static void Crystal(PxPainter p, float x, float baseY, float h, float w, float lean,
            uint[] ramp, CrystalOpts o = null)
        {
            o = o ?? new CrystalOpts();
            if (h < 1.5f) return;
            int n = ramp.Length;
            uint Cc(int i) => ramp[Math.Max(0, n - 1 - i)];
            float a = o.A, top = baseY - h, ridge0 = x - w * 0.14f, glint = o.Glint;
            bool Inside(float px, float py)
            {
                float u = (baseY - (py + 0.5f)) / h;
                return u >= 0 && u <= 1 && Math.Abs(px + 0.5f - (x + lean * u)) <= (w / 2) * (1 - u) + 0.35f;
            }
            for (int py = (int)Math.Floor(top) - 1; py < (int)Math.Ceiling(baseY); py++)
                for (int px = (int)Math.Floor(x - w / 2 - Math.Abs(lean) - 2); px <= (int)Math.Ceiling(x + w / 2 + Math.Abs(lean) + 2); px++)
                {
                    if (!Inside(px, py))
                    {
                        if (Inside(px - 1, py) || Inside(px + 1, py) || Inside(px, py + 1) || (Inside(px, py - 1) && py < baseY - 1))
                            p.Dot(px, py, ramp[0], a);
                        continue;
                    }
                    if (o.White) { p.Dot(px, py, PxColor.White, a); continue; }
                    float u = (baseY - (py + 0.5f)) / h;
                    float rx = ridge0 + (x + lean - ridge0) * u;
                    float c = x + lean * u, hw = (w / 2) * (1 - u) + 0.35f, fx = px + 0.5f;
                    uint col;
                    if (u > 0.9f) col = PxColor.White;
                    else if (Math.Abs(fx - rx) < 0.55f) col = Cc(1);
                    else if (fx < rx) col = fx - (c - hw) < 1 ? Cc(1) : (fx - (c - hw)) / Math.Max(1, rx - (c - hw)) > 0.55f ? Cc(2) : Cc(3);
                    else col = c + hw - fx < 1.2f ? Cc(Math.Min(n - 2, 6)) : (fx - rx) / Math.Max(1, c + hw - rx) > 0.5 ? Cc(5) : Cc(4);
                    if (glint >= 0 && fx <= rx + 0.6f)
                    {
                        float g = Math.Abs(u - glint);
                        if (g < 0.05f) col = PxColor.White;
                        else if (g < 0.1f) col = Cc(1);
                    }
                    p.Dot(px, py, col, a);
                }
        }

        // ---- 雪花（_lib.js flakeDesign / snowflake）

        public sealed class FlakeDesign
        {
            public List<float[]> Branches = new List<float[]>();
            public bool Plate, Fork;
        }

        public static FlakeDesign FlakeDesignOf(PxMath.Rng R)
        {
            int n = R.Int(1, 3);
            var b = new List<float[]>();
            for (int i = 0; i < n; i++)
                b.Add(new[] { 0.38f + (0.4f * (i + R.Range(0.2f, 0.8f))) / n, R.Range(0.24f, 0.36f) * (1 - i * 0.15f) });
            return new FlakeDesign { Branches = b, Plate = R.Chance(0.45f), Fork = R.Chance(0.45f) };
        }

        public sealed class SnowOpts
        {
            public float A = 1f, Hot;
        }

        public static void Snowflake(PxPainter p, float x, float y, float r, float rot, FlakeDesign d, uint[] C, SnowOpts o = null)
        {
            o = o ?? new SnowOpts();
            int n = C.Length;
            float a = o.A, hot = o.Hot;
            rot = (float)Math.Round(rot / (Math.PI / 18)) * (float)(Math.PI / 18);
            if (r < 1.2f) { p.Dot(x, y, PxColor.White, a); return; }
            if (r < 2.6f)
            {
                int pose = (int)Math.Floor(((rot % (Math.PI / 3)) + Math.PI / 3) / (Math.PI / 6)) % 2;
                float[][] pts = pose != 0 ? new[] { new[] { 1f, 0f }, new[] { -1f, 0f }, new[] { 0f, 1f }, new[] { 0f, -1f } }
                    : new[] { new[] { 1f, 1f }, new[] { -1f, -1f }, new[] { 1f, -1f }, new[] { -1f, 1f } };
                foreach (var q in pts) p.Dot(x + q[0], y + q[1], hot > 0.5f ? PxColor.White : C[n - 3], a);
                p.Dot(x, y, PxColor.White, a);
                p.Glow(x, y, 4, C[n - 3], 0.2f * a);
                return;
            }
            uint arm = hot > 0.5f ? PxColor.White : C[n - 2];
            uint br = hot > 0.5f ? C[n - 2] : C[n - 3];
            bool big = r >= 7;
            var branches = r < 4 ? new List<float[]>() : big ? d.Branches.GetRange(0, Math.Min(2, d.Branches.Count)) : new List<float[]> { new[] { 0.58f, 0.36f } };
            for (int k = 0; k < 6; k++)
            {
                float g = rot + k * PxMath.TAU / 6, ca = (float)Math.Cos(g), sa = (float)Math.Sin(g);
                p.Line(x, y, x + ca * r, y + sa * r, arm, a);
                foreach (var b in branches)
                {
                    float bx = x + ca * r * b[0], by = y + sa * r * b[0], bl = Math.Max(1, r * b[1]);
                    foreach (var s in new[] { -1f, 1f })
                        p.Line(bx, by, bx + (float)Math.Cos(g + s * Math.PI / 3) * bl, by + (float)Math.Sin(g + s * Math.PI / 3) * bl, br, a);
                }
                if (d.Fork && big && !d.Plate)
                    foreach (var s in new[] { -1f, 1f })
                        p.Dot(x + ca * r + (float)Math.Cos(g + s * 0.9f) * 1.2f, y + sa * r + (float)Math.Sin(g + s * 0.9f) * 1.2f, br, a);
                p.Dot(x + ca * r, y + sa * r, PxColor.White, a);
            }
            if (d.Plate && big)
            {
                float q = r * 0.34f;
                for (int k = 0; k < 6; k++)
                {
                    float g0 = rot + (float)Math.PI / 6 + k * PxMath.TAU / 6, g1 = g0 + PxMath.TAU / 6;
                    p.Line(x + (float)Math.Cos(g0) * q, y + (float)Math.Sin(g0) * q,
                        x + (float)Math.Cos(g1) * q, y + (float)Math.Sin(g1) * q, C[n - 3], a);
                }
            }
            p.Px(x, y, PxColor.White);
            p.Glow(x, y, 3 + r * 1.2f, C[n - 4], (0.14f + 0.35f * hot) * a);
            if (hot > 0.3f) p.Glow(x, y, 2 + r * 0.5f, PxColor.White, 0.3f * hot * a);
        }

        // ---- 裂纹（_lib.js fractures / drawFractures）

        public sealed class FractureOpts
        {
            public float[] Step; public int Len = 18; public float Fork = 0.16f, A0, Spread = PxMath.TAU;
        }

        public static List<List<float[]>> Fractures(PxMath.Rng R, Func<float, float, bool> inside, float x, float y,
            int n, FractureOpts o = null)
        {
            o = o ?? new FractureOpts();
            var step = o.Step ?? new[] { 1.6f, 2.6f };
            var walk = new List<List<float[]>>();
            void Go(float wx, float wy, float d, float ang, int len, int depth)
            {
                var pts = new List<float[]> { new[] { wx, wy, d } };
                for (int s = 0; s < len; s++)
                {
                    ang += R.Range(-0.55f, 0.55f);
                    float st = R.Range(step[0], step[1]);
                    float nx = wx + (float)Math.Cos(ang) * st, ny = wy + (float)Math.Sin(ang) * st;
                    if (!inside(nx, ny)) break;
                    wx = nx; wy = ny; d += st;
                    pts.Add(new[] { wx, wy, d });
                    if (depth < 2 && pts.Count > 2 && R.Chance(o.Fork))
                        Go(wx, wy, d, ang + R.Sign() * R.Range(0.6f, 1.2f), (int)Math.Ceiling(len * 0.5f), depth + 1);
                }
                if (pts.Count > 1) walk.Add(pts);
            }
            for (int i = 0; i < n; i++)
                Go(x, y, 0, o.A0 + (i / (float)n) * o.Spread + R.Range(-0.3f, 0.3f) * Math.Min(1f, o.Spread / PxMath.TAU), o.Len, 0);
            return walk;
        }

        public sealed class FractureDrawOpts
        {
            public float Ox, Oy; public bool Hot = true; public float A = 1f;
        }

        public static void DrawFractures(PxPainter p, List<List<float[]>> cracks, float reach, uint[] C, FractureDrawOpts o = null)
        {
            o = o ?? new FractureDrawOpts();
            int n = C.Length;
            float ox = o.Ox, oy = o.Oy, a = o.A;
            float[] Seg(List<float[]> pts, int i)
            {
                float d0 = pts[i - 1][2], d1 = pts[i][2];
                if (d0 >= reach) return null;
                float u = Math.Min(1f, (reach - d0) / Math.Max(0.01f, d1 - d0));
                return new[] { pts[i - 1][0] + ox, pts[i - 1][1] + oy, pts[i][0] + ox + (pts[i][0] - pts[i - 1][0]) * u,
                    pts[i][1] + oy + (pts[i][1] - pts[i - 1][1]) * u, reach - d1 < 3 ? 1f : 0f };
            }
            foreach (var pts in cracks)
                for (int i = 1; i < pts.Count; i++)
                {
                    var s = Seg(pts, i);
                    if (s == null) break;
                    p.Line(s[0], s[1] + 1, s[2], s[3] + 1, C[Math.Min(2, n - 1)], a);
                }
            foreach (var pts in cracks)
                for (int i = 1; i < pts.Count; i++)
                {
                    var s = Seg(pts, i);
                    if (s == null) break;
                    bool tip = o.Hot && s[4] > 0.5f;
                    p.Line(s[0], s[1], s[2], s[3], tip ? PxColor.White : C[n - 2], a);
                    if (tip) p.Glow(s[2], s[3], 5, C[n - 3], 0.5f * a);
                    else if (i % 2 != 0) p.Glow(s[2], s[3], 3, C[n - 3], 0.18f * a);
                }
        }

        // ---- 寿命截断：超过 D 的粒子/碎片/片一律截到剩余寿命

        public static void EndBy(float t, float D, PxParticles ps, PxBits bits, PxPanes panes)
        {
            float left = Math.Max(0.001f, D - 0.05f - t);
            if (ps != null) foreach (var q in ps.List) if (q.Life > left) q.Life = left;
            if (bits != null) foreach (var q in bits.List) if (q.Life > left) q.Life = left;
            if (panes != null) foreach (var q in panes.List) if (q.Life > left) q.Life = left;
        }

        // ---- 闭式抛体（particles.js fly / flyV）

        public static void Fly(float x, float y, float vx, float vy, float t, float g, float drag, out float ox, out float oy)
        {
            if (drag <= 0) { ox = x + vx * t; oy = y + vy * t + 0.5f * g * t * t; return; }
            float f = (1 - (float)Math.Exp(-drag * t)) / drag, vt = g / drag;
            ox = x + vx * f; oy = vt * t + (vy - vt) * f;
        }

        public static void FlyV(float vx, float vy, float t, float g, float drag, out float ovx, out float ovy)
        {
            if (drag <= 0) { ovx = vx; ovy = vy + g * t; return; }
            float e = (float)Math.Exp(-drag * t), vt = g / drag;
            ovx = vx * e; ovy = vt + (vy - vt) * e;
        }

        /** 可平铺的二维值噪声（math.js tileNoise），px/py 为 0 表示该方向不平铺。 */
        public static float TileNoise(float x, float y, int px, int py, int seed)
        {
            float fx0 = (float)Math.Floor(x), fy0 = (float)Math.Floor(y);
            int ix = (int)fx0, iy = (int)fy0;
            float fx = x - fx0, fy = y - fy0;
            float ux = fx * fx * (3f - 2f * fx), uy = fy * fy * (3f - 2f * fy);
            int x0 = px != 0 ? PxMath.WrapInt(ix, px) : ix, x1 = px != 0 ? PxMath.WrapInt(ix + 1, px) : ix + 1;
            int y0 = py != 0 ? PxMath.WrapInt(iy, py) : iy, y1 = py != 0 ? PxMath.WrapInt(iy + 1, py) : iy + 1;
            float a = PxMath.Rand(x0, y0, seed), b = PxMath.Rand(x1, y0, seed);
            float c = PxMath.Rand(x0, y1, seed), d = PxMath.Rand(x1, y1, seed);
            return PxMath.Lerp(PxMath.Lerp(a, b, ux), PxMath.Lerp(c, d, ux), uy) * 2f - 1f;
        }

        /** 可平铺的分形噪声（math.js tileFbm）。 */
        public static float TileFbm(float x, float y, int px, int py, int seed, int octaves)
        {
            float s = 0f, a = 0.5f, n = 0f, k = 1f;
            for (int o = 0; o < octaves; o++)
            {
                s += TileNoise(x * k, y * k, (int)(px * k), (int)(py * k), seed + o * 101) * a;
                n += a; a *= 0.5f; k *= 2f;
            }
            return s / n;
        }

        /** 首尾相接的循环噪声（math.js loopNoise）。 */
        public static float LoopNoise(float phase, float radius, int seed)
        {
            float a = phase * PxMath.TAU;
            return PxMath.Noise2((float)Math.Cos(a) * radius + 50, (float)Math.Sin(a) * radius + 50, seed);
        }

        // ---- 循环粒子（particles.js cycle）

        public static void Cycle(float t, float period, int count, int seed,
            Func<PxMath.Rng, float> life, Action<float, float, PxMath.Rng, int> fn)
        {
            for (int i = 0; i < count; i++)
            {
                var g = new PxMath.Rng((int)PxMath.Hash(seed, i, 911));
                float born = g.Next() * period;
                float L = life != null ? life(g) : 1f;
                float age = PxMath.Wrap(t - born, period);
                for (; age < L; age += period)
                    fn(age, L, new PxMath.Rng((int)PxMath.Hash(seed, i)), i);
            }
        }
    }
}
