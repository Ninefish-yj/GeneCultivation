using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 爆炸类的共用法则（上游 src/fx/explosions/_lib.js 的移植）：火焰色阶与火球、按色阶重绘粒子、
    /// 上升气流、出框剔除、边缘淡出、地面光池、半透明雾、焦痕、炽热碎石、穹顶光、燃烧拖尾、
    /// 飞的土粒、弹坑、半球火穹、烟团（lobe）与两套编排（Plume 火球云 / Column 升腾柱）。
    /// 火球、碎石与焦痕配方改编自 Sprite Fusion 的开源爆炸（MIT，Copyright 2026 Hugo Duprez）。
    /// </summary>
    public static class PxExplosionLib
    {
        public static readonly uint OutLine = PxColor.Hex("#1a1422");
        public static readonly uint Soot = PxColor.Hex("#0d0a12");
        public static readonly uint Soot2 = PxColor.Hex("#17121d");

        /// <summary>9 级火焰色阶（白热→暗红），由 8 级调色板（暗→亮）反转混出中段。</summary>
        public static uint[] FireRamp(uint[] f)
        {
            return new[]
            {
                f[7], f[6], f[5], f[4], f[3], f[2], f[1], PxColor.Mix(f[1], f[0], 0.5f), f[0]
            };
        }

        /// <summary>一颗 FIRE 粒子按火阶 FR 画：暗描边、亮芯、顶上一条火舌、白热的心。</summary>
        public static void FireBall(PxPainter p, PxParticle q, uint[] fr)
        {
            float k = q.Life / q.Max, age = 1f - k;
            int n = fr.Length;
            float heat = Math.Min(0.999f, (float)Math.Pow(age, 0.62) + (q.Seed % 1f) * 0.1f);
            int idx = Math.Min(n - 2, (int)Math.Floor(heat * (n - 1)));
            float r = q.Size * (0.55f + 0.45f * Math.Min(1f, age * 7f)) * (1f - age * 0.55f);
            uint c = fr[idx];
            if (idx >= n - 2) { p.Disc(q.X, q.Y, r, c, Math.Min(1f, k * 3f) * 0.85f); return; }
            p.Circle(q.X, q.Y, r, fr[Math.Min(n - 1, idx + (idx <= 2 ? 3 : 2))]);
            p.Circle(q.X - r * 0.16f, q.Y - r * 0.22f, r * 0.78f, c);
            if (r > 1.6f) p.Circle(q.X, q.Y - r * 0.9f, r * 0.42f, c);
            if (idx <= 3 && r > 1.8f) p.Circle(q.X - r * 0.28f, q.Y - r * 0.34f, r * 0.36f, fr[Math.Max(0, idx - 1)]);
            if (idx < 6) p.Glow(q.X, q.Y, r * 2.4f + 2f, c, 0.18f * k);
        }

        /// <summary>按层画一套粒子：火团用特效自己的火阶重画，其余照常。</summary>
        public static void DrawPs(PxPainter p, PxParticles ps, string layer, uint[] fr)
        {
            bool back = layer == "back";
            if (!back)
                foreach (var q in ps.List)
                    if (q.Kind == PxKind.Fire && q.Delay <= 0f && (q.Flag & PxFlag.Back) == 0) FireBall(p, q, fr);
            ps.Draw(p, layer, true);
            if (back)
                foreach (var q in ps.List)
                    if (q.Kind == PxKind.Fire && q.Delay <= 0f && (q.Flag & PxFlag.Back) != 0) FireBall(p, q, fr);
        }

        /// <summary>上升气流：以 x 为轴的柱内烟尘火烬被往上带并向轴心收，近地处还会从 reach 内被吸过来。</summary>
        public static void Draft(PxParticles ps, float dt, float x = 0f, float top = float.NegativeInfinity, float w = 12f,
            float up = 150f, float squeeze = 4f, float pull = 0f, float low = 10f, float reach = 100f, float k = 1f)
        {
            if (k <= 0f) return;
            foreach (var q in ps.List)
            {
                if (q.Delay > 0f || q.Y < top) continue;
                if (q.Kind != PxKind.Smoke && q.Kind != PxKind.Dust && q.Kind != PxKind.Fire
                    && q.Kind != PxKind.Ember && q.Kind != PxKind.Vapour) continue;
                float dx = q.X - x, ax = Math.Abs(dx), u = ax / w;
                if (u < 1f)
                {
                    float f = (1f - u * u) * k;
                    q.VY -= up * f * dt;
                    q.VX -= dx * squeeze * f * dt;
                }
                if (pull != 0f && q.Y > -low && ax > w * 0.4f && ax < reach)
                    q.VX -= Math.Sign(dx) * pull * k * (1f - ax / reach) * dt;
            }
        }

        /// <summary>剔除飞出画布（本地 px）的粒子。</summary>
        public static void Cull(PxParticles ps, float x0, float y0, float x1, float y1)
        {
            for (int i = ps.List.Count - 1; i >= 0; i--)
            {
                var q = ps.List[i];
                if (q.X < x0 || q.X > x1 || q.Y < y0 || q.Y > y1) ps.List.RemoveAt(i);
            }
        }

        /// <summary>软粒子（烟、尘、雾）靠近左右边 x0/x1 时按 w px 淡出、到底边前先消散。</summary>
        public static void FadeEdges(PxParticles ps, float x0, float x1, float w = 30f, float y1 = float.PositiveInfinity)
        {
            for (int i = ps.List.Count - 1; i >= 0; i--)
            {
                var q = ps.List[i];
                if (q.Kind != PxKind.Smoke && q.Kind != PxKind.Dust && q.Kind != PxKind.Vapour) continue;
                float r = q.Size * 1.65f;
                float e = Math.Min((Math.Min(q.X - x0, x1 - q.X) - r) / w, (y1 - q.Y - r) / 6f);
                if (e <= 0f) ps.List.RemoveAt(i);
                else if (e < 1f) q.Life = Math.Min(q.Life, q.Max * 0.42f * e);
            }
        }

        /// <summary>地上一摊软光：rx by ry 的椭圆（ry 要小，这是透视）。</summary>
        public static void Pool(PxPainter p, float x, float y, float rx, float ry, uint c, float k)
        {
            if (k <= 0.004f || rx < 1f || ry < 0.5f) return;
            p.Shade(x - rx, y - ry, x + rx, y + ry, (px, py, o) =>
            {
                float dx = (px - x) / rx, dy = (py - y) / ry, d = dx * dx + dy * dy;
                if (d >= 1f) return;
                float f = 1f - (float)Math.Sqrt(d);
                o.L = c;
                o.K = f * f * k;
            });
        }

        /// <summary>半透明椭圆（混合，不抖动）：颜色与透明度都可以是 d（0 心 → 1 缘）的函数。</summary>
        public static void Haze(PxPainter p, float x, float y, float rx, float ry, uint c, float a)
        {
            Haze(p, x, y, rx, ry, null, null, c, a);
        }

        public static void Haze(PxPainter p, float x, float y, float rx, float ry, Func<float, uint> cFn, Func<float, float> aFn,
            uint c = 0u, float a = 1f)
        {
            if (rx < 0.5f || ry < 0.5f) return;
            p.Each(x - rx, y - ry, x + rx, y + ry, (lx, ly, sx, sy) =>
            {
                float dx = (lx - x) / rx, dy = (ly - y) / ry, d2 = dx * dx + dy * dy;
                if (d2 > 1f) return;
                float d = (float)Math.Sqrt(d2);
                p.BlendPx(sx, sy, cFn != null ? cFn(d) : c, aFn != null ? aFn(d) : a);
            });
        }

        /// <summary>焦痕的热度色阶：火阶取前 8 级再接两级焦渣。</summary>
        public static uint[] HeatRamp(uint[] fr)
        {
            var r = new uint[10];
            for (int i = 0; i < 8; i++) r[i] = fr[i];
            r[8] = PxColor.Mix(fr[8], Soot, 0.3f);
            r[9] = PxColor.Mix(fr[8], Soot, 0.65f);
            return r;
        }

        /// <summary>爆点地面：一眨眼铺开的灼烧，白热后按热阶 HR 冷却成焦，淡出时整片一起消失。</summary>
        public static void Scorch(PxPainter p, uint[] hr, float t, float rx0, float cool, float fade, float ry = 4f, float crack = 0f)
        {
            if (fade <= 0f) return;
            float rx = rx0 * Math.Min(1f, t / 0.08f);
            int n = hr.Length, rows = (int)Math.Ceiling(ry) - 1;
            for (int y = 0; y <= rows; y++)
                for (int x = (int)Math.Floor(-rx); x <= (int)Math.Ceiling(rx); x++)
                {
                    float dx = (x + 0.5f) / rx, dy = (y + 0.5f) / ry, d = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d > 1f) continue;
                    float k = PxMath.Rand(x * 31 + y, 3);
                    float tt = (float)Math.Pow(PxMath.Clamp(1f - t / cool), 1.4) * (1.25f - d) - k * 0.35f;
                    float cr = crack > 0f && k > 0.88f && d < 0.85f
                        ? (float)Math.Pow(PxMath.Clamp(1f - t / (cool * 2f)), 1.2) * (1.15f - d) * crack : 0f;
                    float h = Math.Max(tt, cr);
                    if (h > 0.06f)
                    {
                        uint c = hr[Math.Min(n - 1, (int)Math.Floor((1f - Math.Min(1f, h)) * (n - 1)))];
                        p.Dot(x, y, c, fade);
                        if ((x & 3) == 0 || cr > tt) p.Glow(x + 0.5f, y, 6f, c, 0.18f * h * fade);
                    }
                    else p.Dot(x, y, d < 0.5f ? Soot : Soot2, (d < 0.95f - k * 0.3f ? 1f : 1f - d) * fade);
                }
        }

        /// <summary>炽热碎石：受光面、背面、描边，翻滚；heat 让它透出熔光并照亮周围，再冷却成石头。</summary>
        public static void Rock(PxPainter p, PxBit b, PxStone st, uint[] fr)
        {
            float r = 0.6f + b.S * 0.75f, fade = Math.Min(1f, b.Life / 0.5f);
            float lx = (float)Math.Cos(b.A) * r * 0.4f, ly = (float)Math.Sin(b.A) * r * 0.4f, heat = b.Heat;
            p.Shade(b.X - r - 1f, b.Y - r - 1f, b.X + r + 1f, b.Y + r + 1f, (x, y, o) =>
            {
                float dx = x - b.X, dy = y - b.Y;
                float d = (float)Math.Sqrt(dx * 1.15f * dx * 1.15f + dy * dy);
                if (d > r + 0.9f) return;
                o.A = fade;
                if (d > r) { o.C = OutLine; return; }
                float lit = dx * lx + dy * ly;
                if (heat > 0.08f)
                {
                    float g = heat * (1.1f - d / (r + 0.5f)) + (lit > 0.3f ? heat * 0.45f : 0f);
                    if (g > 0.5f) { o.C = fr[g > 1f ? 1 : g > 0.8f ? 2 : g > 0.62f ? 3 : 4]; return; }
                    if (g > 0.32f) { o.C = fr[5]; return; }
                }
                o.C = lit < -0.4f ? st.Light : lit > 0.6f ? st.Shade : st.Body;
            });
            if (heat > 0.05f) p.Glow(b.X, b.Y, r * 2f + 3f, fr[3], 0.32f * heat * fade);
        }

        /// <summary>一圈厚 th 的环；alphaFn 收到辐角可返回 0 把这一段藏掉（例如只留贴地那半环）。</summary>
        public static void Ring(PxPainter p, float cx, float cy, float r, float th, uint c, float a = 1f,
            Func<float, float> alphaFn = null)
        {
            if (r <= 0f || a <= 0.002f) return;
            float outer = r + th + 1f;
            p.Each(cx - outer, cy - outer, cx + outer, cy + outer, (lx, ly, sx, sy) =>
            {
                float dx = lx - cx, dy = ly - cy;
                float d = Math.Abs((float)Math.Sqrt(dx * dx + dy * dy) - r);
                if (d > th) return;
                float k = a;
                if (alphaFn != null)
                {
                    var ang = (float)Math.Atan2(dy, dx);
                    k *= alphaFn(ang);
                    if (k <= 0.002f) return;
                }
                p.BlendPx(sx, sy, c, k);
            });
        }

        /// <summary>贴着上半圆的一圈光（穹顶冲击），按宽度 w 衰减。</summary>
        public static void GlowDome(PxPainter p, float x, float y, float radius, float w, uint c, float k,
            float[] box = null)
        {
            if (k <= 0.004f || w < 1f) return;
            float bx0 = box != null ? box[0] : float.NegativeInfinity, by0 = box != null ? box[1] : float.NegativeInfinity;
            float bx1 = box != null ? box[2] : float.PositiveInfinity, by1 = box != null ? box[3] : float.PositiveInfinity;
            p.Shade(Math.Max(bx0, x - radius - w), Math.Max(by0, y - radius - w),
                Math.Min(bx1, x + radius + w), Math.Min(by1, y + 0.5f), (px, py, o) =>
            {
                float d = Math.Abs((float)Math.Sqrt((px - x) * (px - x) + (py - y) * (py - y)) - radius) / w;
                if (d >= 1f) return;
                o.L = c;
                o.K = (1f - d) * (1f - d) * k;
            });
        }

        /// <summary>
        /// 沿椭圆画一条厚 th 的冲击环带（sy 压扁透视），由内向外取 ramp 的四级亮色；
        /// keep(角) 决定这一段画不画，用来把环拆成地面前后两半。
        /// </summary>
        public static void Band(PxPainter p, float cx, float cy, float r, float sy, float th, float k, uint[] ramp,
            Func<float, bool> keep = null, bool hot = false)
        {
            if (r <= 0f || k <= 0f) return;
            int n = ramp.Length;
            int m = (int)Math.Ceiling(r * PxMath.TAU * 1.2f);
            for (int j = 0; j < m; j++)
            {
                float ang = (j / (float)m) * PxMath.TAU, ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang);
                if (keep != null && !keep(ang)) continue;
                for (float o = th; o >= 0f; o -= 0.5f)
                {
                    float u = o / th;
                    uint c = u < 0.15f ? (hot ? PxColor.White : ramp[n - 1]) : u < 0.4f ? ramp[n - 2] : u < 0.7f ? ramp[n - 3] : ramp[n - 4];
                    p.Dot(cx + ca * (r - o), cy + sa * (r - o) * sy, c, k * (u < 0.4f ? 1.2f : 1.15f - u));
                }
            }
        }

        /// <summary>一列 (x, y, t) 的燃烧拖尾：近头是火、往后鼓成薄烟。</summary>
        public static void Trail(PxPainter p, List<float[]> pts, float t, uint[] fr, uint[] sm, float life = 0.5f, float w = 1f, float heat = 1f)
        {
            float lx = float.NaN, ly = float.NaN;
            for (int i = pts.Count - 1; i >= 0; i--)
            {
                var q = pts[i];
                float age = (t - q[2]) / life;
                if (age >= 1f) break;
                if ((float)Math.Sqrt((q[0] - lx) * (q[0] - lx) + (q[1] - ly) * (q[1] - ly)) < 1.6f) continue;
                lx = q[0]; ly = q[1];
                float r = w * (0.7f + age * 2.6f);
                if (age < 0.12f * heat) p.Circle(q[0], q[1] - age * 6f, r * 0.8f, fr[age < 0.05f ? 3 : 5]);
                else p.Disc(q[0], q[1] - age * 6f, r, sm[Math.Min(sm.Length - 1, 1 + (int)Math.Floor(age * 3f))], 0.55f * (1f - age));
            }
        }

        /// <summary>把粒子系统里的 GRIT 当飞土画：快的拉成短条（暗尾＋头部），慢的就是 1~2 px 碎土。</summary>
        public static void DrawDirt(PxPainter p, PxParticles ps, string layer)
        {
            var grit = new List<PxParticle>();
            foreach (var q in ps.List) if (q.Kind == PxKind.Grit) grit.Add(q);
            ps.Draw(p, layer, false, true);
            if (layer == "back") return;
            foreach (var q in grit)
            {
                if (q.Delay > 0f) continue;
                float k = q.Life / q.Max, sp = (float)Math.Sqrt(q.VX * q.VX + q.VY * q.VY);
                if (k < 0.25f && k * 4f < 0.5f) continue;
                if (sp > 140f)
                {
                    float l = Math.Min(5f, sp * 0.012f), ux = q.VX / sp, uy = q.VY / sp;
                    p.Line(q.X - ux * l, q.Y - uy * l, q.X, q.Y, u => u < 0.5f ? PxColor.Scale(q.Col, 0.7f) : q.Col);
                }
                else
                {
                    p.Px(q.X, q.Y, q.Col);
                    if (q.Size >= 2f)
                    {
                        p.Px(q.X + 1f, q.Y, q.Col);
                        p.Px(q.X, q.Y + 1f, PxColor.Scale(q.Col, 0.8f));
                        p.Px(q.X + 1f, q.Y + 1f, PxColor.Scale(q.Col, 0.7f));
                    }
                }
            }
        }

        /// <summary>地面弹坑：暗坑（透视椭圆）带受光远壁、两侧翻起的土堆、四周散落的松土。</summary>
        public static void Crater(PxPainter p, uint[] e, float x, float r, float k, float a = 1f)
        {
            if (k <= 0f || a <= 0f) return;
            int n = e.Length;
            float rx = r * k, ry = Math.Max(1.5f, r * 0.17f * k);
            for (int py = -1; py <= (int)Math.Ceiling(ry) + 1; py++)
                for (int px = (int)Math.Floor(-rx - 1f); px <= (int)Math.Ceiling(rx + 1f); px++)
                {
                    float dx = (px + 0.5f) / rx, dy = (py + 0.5f - ry * 0.35f) / ry;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d > 1.08f) continue;
                    uint c = d > 0.92f ? (dy < 0f ? e[n - 2] : e[2]) : dy < -0.2f ? e[0] : dy < 0.35f ? e[1] : e[2];
                    p.Dot(x + px, py, c, a);
                }
            foreach (int s in new[] { -1, 1 })
                for (int i = 0; i < 9; i++)
                {
                    float u = i / 8f;
                    int h = (int)Math.Round(Math.Sin(Math.PI * u) * 2.2f * k + (PxMath.Rand(i, s > 0 ? 3 : 4) < 0.4f ? 1f : 0f) * k);
                    float hx = x + s * (rx * 0.82f + u * r * 0.55f);
                    for (int j = 0; j <= h; j++) p.Dot(hx, -j, j == h ? e[n - 2] : j == h - 1 ? e[3] : e[2], a);
                }
            for (int i = 0; i < 26; i++)
            {
                int s = PxMath.Rand(i, 7) < 0.5f ? -1 : 1;
                float d = rx * (1.05f + PxMath.Rand(i, 8) * 1.4f);
                float y = (float)Math.Round(PxMath.Rand(i, 9) * 3f) - 1f;
                if (PxMath.Rand(i, 10) < k) p.Dot(x + s * d, y, PxMath.Rand(i, 11) < 0.5f ? e[3] : e[2], a);
            }
        }

        /// <summary>地面上半球的白热空气：橙边、热体、白芯。</summary>
        public static void Dome(PxPainter p, uint[] f, float x, float r, float k)
        {
            float e = 1.4f / r;
            p.Shade(x - r - 1.5f, -r - 1.5f, x + r + 1.5f, 0.5f, (px, py, o) =>
            {
                float d = (float)Math.Sqrt((px - x) * (px - x) + py * py) / r;
                if (d > 1f + e) return;
                o.C = d > 1f ? f[2] : d > 0.8f ? (k > 0.45f ? f[6] : f[5]) : d > 0.5f ? (k > 0.45f ? PxColor.White : f[6]) : k > 0.2f ? PxColor.White : f[6];
            });
        }

        /// <summary>
        /// 一朵翻腾的云瓣：按球面受光（左上）、火在芯里烧并随冷却缩向正中、边缘有一圈暗带与橙红接缝，
        /// 底下被火光照亮。style 1 时烟做赛璐璐分层。
        /// </summary>
        public static void Lobe(PxPainter p, float x, float y, float r, uint[] fr, uint[] sm, float fire, float glow,
            float a, float z = 0f, int dark = 0, int style = 0)
        {
            if (r < 0.7f || a <= 0.01f) return;
            int n = fr.Length, m = sm.Length, back = z < -0.35f ? 1 : 0;
            float rim = 1f - Math.Min(0.35f, 1.6f / r), seam = 1f - Math.Min(0.3f, 1.3f / r);
            float soft = 0.55f + 0.4f * (1f - Math.Min(1f, a));
            p.Each(x - r, y - r, x + r, y + r, (lx, ly, sx, sy) =>
            {
                float dx = (lx - x) / r, dy = (ly - y) / r, d2 = dx * dx + dy * dy;
                if (d2 > 1f) return;
                float d = (float)Math.Sqrt(d2), nz = (float)Math.Sqrt(1f - d2), sky = -0.5f * dx - 0.66f * dy + 0.56f * nz;
                float v = fire * (1.32f - 0.78f * d) + 0.14f * sky * fire;
                uint c = 0u;
                float k = 0f;
                bool solid = false;
                if (v > 0.44f)
                {
                    int i = Math.Min(n - 3, Math.Max(0, (int)Math.Floor((1.3f - v) * (n - 1) * 0.78f)));
                    if (d > seam) i = Math.Min(6, Math.Max(4, i + 2));
                    else if (d > seam - 0.22f) i = Math.Min(n - 3, i + 1);
                    c = fr[i];
                    k = 0.05f * fire;
                    solid = true;
                }
                else if (style != 0)
                {
                    float lam = -0.42f * dx - 0.78f * dy + 0.46f * nz;
                    if (lam > 0.66f && d > 0.4f) c = sm[Math.Min(m - 1, back + dark)];
                    else if (lam > 0.16f) c = sm[Math.Min(m - 1, 1 + back + dark)];
                    else if (lam > -0.3f) c = sm[Math.Min(m - 1, 2 + back + dark)];
                    else
                    {
                        c = sm[Math.Min(m - 1, (lam < -0.64f ? 4 : 3) + back + dark)];
                        float g = glow * (0.6f + 0.4f * dy);
                        if (g > 0.55f) { c = fr[g > 0.8f ? 5 : 6]; k = 0.08f * g; }
                        else if (g > 0.34f) c = PxColor.Mix(c, fr[6], 0.6f);
                        else if (g > 0.16f) c = PxColor.Mix(c, fr[7], 0.45f);
                    }
                }
                else
                {
                    float g = glow * (0.82f * dy + 0.3f * nz);
                    if (g > 0.45f) { c = fr[g > 0.66f ? 4 : 5]; k = 0.1f * glow; }
                    else if (g > 0.3f) c = fr[6];
                    else if (g > 0.2f) c = fr[7];
                    else
                    {
                        float s = sky * 0.5f + 0.5f;
                        c = sm[Math.Min(m - 1, (s > 0.8f ? 0 : s > 0.62f ? 1 : s > 0.42f ? 2 : s > 0.22f ? 3 : 4) + back + dark)];
                    }
                }
                p.BlendPx(sx, sy, c, solid || d <= rim ? a : a * soft);
                if (k > 0f) p.Add(sx, sy, c, k);
            });
        }
    }
}
