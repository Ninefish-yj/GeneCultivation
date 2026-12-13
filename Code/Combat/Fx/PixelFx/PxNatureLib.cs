using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// nature 片共享图元：切面碎石、石刺、叶片、液滴、毒雾团与气体云。
    /// 碎石/石刺/叶片/气团配方改编自 Sprite Fusion 的开源石头、冰刺、落叶与毒雾（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public static class PxNatureLib
    {
        // ---- 碎石外形 ----

        /// <summary>不规则碎石的角点（单位半径，按角序）。</summary>
        public static float[][] StoneShape(PxMath.Rng R, int n = 0)
        {
            if (n <= 0) n = R.Int(5, 7);
            var pts = new float[n][];
            float a0 = R.Range(0f, PxMath.TAU), squash = R.Range(0.7f, 1f);
            for (int i = 0; i < n; i++)
            {
                float a = a0 + ((i + R.Range(-0.28f, 0.28f)) * PxMath.TAU) / n;
                float r = R.Range(0.72f, 1.12f);
                pts[i] = new[] { (float)Math.Cos(a) * r, (float)Math.Sin(a) * r * squash };
            }
            return pts;
        }

        private static readonly float LX = -0.6f, LY = -0.8f;

        private static bool InPoly(float[][] V, float x, float y)
        {
            bool inside = false;
            for (int i = 0, j = V.Length - 1; i < V.Length; j = i++)
            {
                float xi = V[i][0], yi = V[i][1], xj = V[j][0], yj = V[j][1];
                if (yi > y != yj > y && x < ((xj - xi) * (y - yi)) / (yj - yi) + xi) inside = !inside;
            }
            return inside;
        }

        /// <summary>
        /// 切面碎石：相邻角之间为一个 facet，按朝向左上的受光程度取色；迎光边亮边、背边暗边，色阶由暗到亮。
        /// </summary>
        public static void DrawRock(PxPainter p, float x, float y, float s, float a, float[][] pts,
            uint[] S, float alpha = 1f, bool white = false)
        {
            int n = S.Length, top = n - 2;
            if (s < 1.4f)
            {
                p.Dot(x, y, S[top - 1], alpha);
                p.Dot(x + 1f, y, S[top - 3], alpha);
                return;
            }
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            var V = new float[pts.Length][];
            var ang = new float[pts.Length];
            for (int i = 0; i < pts.Length; i++)
            {
                float u = pts[i][0], v = pts[i][1];
                V[i] = new[] { (u * ca - v * sa) * s, (u * sa + v * ca) * s };
                ang[i] = (float)Math.Atan2(V[i][1], V[i][0]);
            }
            var lit = new float[V.Length];
            for (int i = 0; i < V.Length; i++)
            {
                float ax = V[i][0], ay = V[i][1];
                float bx = V[(i + 1) % V.Length][0], by = V[(i + 1) % V.Length][1];
                float ex = bx - ax, ey = by - ay;
                float l = (float)Math.Sqrt(ex * ex + ey * ey);
                if (l < 0.001f) l = 1f;
                float nx = ey / l, ny = -ex / l;
                if (nx * (ax + bx) + ny * (ay + by) < 0) { nx = -nx; ny = -ny; }
                lit[i] = nx * LX + ny * LY;
            }
            int X0 = (int)Math.Floor(x) - (int)Math.Ceiling(s * 1.25f) - 1;
            int Y0 = (int)Math.Floor(y) - (int)Math.Ceiling(s * 1.25f) - 1;
            int N = Math.Min(62, 2 * (int)Math.Ceiling(s * 1.25f) + 3);
            var mask = new bool[N, N];
            var face = new int[N, N];
            for (int j = 0; j < N; j++)
                for (int i = 0; i < N; i++)
                {
                    float dx = X0 + i + 0.5f - x, dy = Y0 + j + 0.5f - y;
                    mask[j, i] = InPoly(V, dx, dy);
                    if (!mask[j, i]) continue;
                    float g = (float)Math.Atan2(dy, dx);
                    int f = 0;
                    for (int q = 0; q < ang.Length; q++)
                    {
                        float a0 = ang[q], a1 = ang[(q + 1) % ang.Length];
                        float d = (g - a0) % PxMath.TAU, span = (a1 - a0) % PxMath.TAU;
                        if (d < 0) d += PxMath.TAU;
                        if (span < 0) span += PxMath.TAU;
                        if (d <= span) { f = q; break; }
                    }
                    face[j, i] = f;
                }
            bool At(int i, int j) => i >= 0 && j >= 0 && i < N && j < N && mask[j, i];
            for (int j = -1; j <= N; j++)
                for (int i = -1; i <= N; i++)
                {
                    int X = X0 + i, Y = Y0 + j;
                    if (!At(i, j))
                    {
                        if (At(i - 1, j) || At(i + 1, j) || At(i, j - 1) || At(i, j + 1))
                            p.Dot(X, Y, S[0], alpha);
                        continue;
                    }
                    if (white) { p.Dot(X, Y, PxColor.White, alpha); continue; }
                    int f = face[j, i];
                    float L = lit[f];
                    bool edge = !At(i - 1, j) || !At(i + 1, j) || !At(i, j - 1) || !At(i, j + 1);
                    uint c = L > 0.55f ? S[top] : L > 0.15f ? S[top - 1] : L > -0.3f ? S[top - 2] : S[top - 3];
                    if (edge) c = L > 0.3f ? S[top + 1] : L < -0.2f ? S[Math.Max(1, top - 4)] : c;
                    p.Dot(X, Y, c, alpha);
                }
        }

        // ---- 石刺 ----

        public sealed class NvNotch
        {
            public float U, D;
            public int Side;
        }

        public sealed class NvLook
        {
            public List<NvNotch> Notches = new List<NvNotch>();
            public List<float> Strata = new List<float>();
            public float Slope;
            public int Seed;
        }

        /// <summary>一根刺的随机外观：边缘缺口、层理、坡度。</summary>
        public static NvLook SpikeLook(PxMath.Rng R)
        {
            var look = new NvLook();
            int n = R.Int(3, 5);
            for (int i = 0; i < n; i++)
                look.Notches.Add(new NvNotch { U = R.Range(0.1f, 0.8f), Side = R.Sign() < 0 ? -1 : 1, D = R.Range(0.8f, 1.8f) });
            int m = R.Int(2, 4);
            for (int i = 0; i < m; i++) look.Strata.Add(R.Range(0.12f, 0.8f));
            look.Slope = R.Range(-0.25f, 0.25f);
            look.Seed = R.Int(1, 9999);
            return look;
        }

        /// <summary>沿刺向上分叉的裂纹：点 [u(高 0..1), v(-1 左..1 右)]。</summary>
        public static List<float[]> SpikeCrack(PxMath.Rng R, float u0, float v0, int dir)
        {
            var pts = new List<float[]> { new[] { u0, v0 } };
            float u = u0, v = v0;
            for (int i = 0; i < 9; i++)
            {
                u += R.Range(0.03f, 0.08f);
                v += dir * R.Range(0.05f, 0.28f) + R.Range(-0.12f, 0.12f);
                if (u > 0.95f || Math.Abs(v) > 1f) break;
                pts.Add(new[] { u, v });
            }
            return pts;
        }

        /// <summary>地板上一条锯齿裂缝：点 [x, y]，y 0..3 入土。</summary>
        public static List<float[]> FloorCrack(PxMath.Rng R, int side, float len)
        {
            var pts = new List<float[]> { new[] { 0f, 0f } };
            for (float x = 0f; Math.Abs(x) < len;)
            {
                x += side * R.Range(2f, 5f);
                pts.Add(new[] { x, R.Int(0, 2) });
            }
            return pts;
        }

        public sealed class SpikeOpts
        {
            public float A = 1f;
            public bool White;
            public float Glint = -1f;
            public float Clip = 1f;
            public float Floor = float.PositiveInfinity;
            public int Half;
            public List<List<float[]>> Cracks;
            public float Crack;
            public float Heat;
            public uint[] GlowRamp;
        }

        /// <summary>切面石刺：脊线分受光左脸与背光右脸，层理两侧错开，缺口咬边，暗边包一圈。</summary>
        public static void DrawSpike(PxPainter p, float x, float baseY, float h, float w, float lean,
            NvLook sp, uint[] S, SpikeOpts opts = null)
        {
            if (opts == null) opts = new SpikeOpts();
            if (h < 1.5f) return;
            float a = opts.A; bool white = opts.White; float glint = opts.Glint, clip = opts.Clip, floorY = opts.Floor;
            float Hw(float u, int side)
            {
                float v = (w / 2f) * (float)Math.Pow(Math.Max(0f, 1f - u), 0.85f) + 0.3f;
                foreach (var n in sp.Notches)
                    if (n.Side == side && u > n.U && u < n.U + 0.07f) v -= n.D * (1f - u * 0.5f);
                return Math.Max(0f, v);
            }
            int half = opts.Half;
            int Y0 = (int)Math.Floor(baseY - h) - 2;
            int NR = Math.Min(400, (int)Math.Ceiling(baseY) - Y0 + 2);
            float[] RU = new float[NR], RL = new float[NR], RR = new float[NR];
            for (int k = 0; k < NR; k++)
            {
                float u = (baseY - (Y0 + k + 0.5f)) / h;
                RU[k] = u;
                if (u < 0 || u > 1 || Y0 + k + 0.5f > floorY) { RL[k] = float.PositiveInfinity; RR[k] = float.NegativeInfinity; }
                else { RL[k] = x + lean * u - Hw(u, -1); RR[k] = x + lean * u + Hw(u, 1); }
            }
            bool Inside(float px, float py)
            {
                int k = (int)(py - Y0);
                float fx = px + 0.5f;
                if (k < 0 || k >= NR || fx < RL[k] || fx > RR[k]) return false;
                if (clip < 1 && RU[k] > clip + (PxMath.Rand((int)px, 77) - 0.5f) * 0.07f) return false;
                if (half == 0) return true;
                float q = ((fx - RL[k]) / Math.Max(0.5f, RR[k] - RL[k])) * 2f - 1f;
                return half < 0 ? q < -0.18f : q >= -0.18f;
            }
            int X0 = (int)Math.Floor(x - w / 2f - Math.Abs(lean) - 2);
            int X1 = (int)Math.Ceiling(x + w / 2f + Math.Abs(lean) + 2);
            for (int py = (int)Math.Floor(baseY - h) - 1; py < (int)Math.Ceiling(baseY); py++)
                for (int px = X0; px <= X1; px++)
                {
                    if (!Inside(px, py))
                    {
                        if (py + 0.5f <= floorY && (Inside(px - 1, py) || Inside(px + 1, py) || Inside(px, py + 1) || (Inside(px, py - 1) && py < baseY - 1)))
                            p.Dot(px, py, S[0], a);
                        continue;
                    }
                    if (white) { p.Px(px, py, PxColor.White); continue; }
                    int k0 = py - Y0; float u = RU[k0], c = x + lean * u, l = RL[k0], r = RR[k0], fx = px + 0.5f;
                    int band = 0; bool st = false;
                    foreach (var s in sp.Strata)
                    {
                        float d = u * h - s * h - sp.Slope * (fx - c);
                        if (d > 0) band++;
                        if (Math.Abs(d) < 0.5f) st = true;
                    }
                    float jog = (PxMath.Rand(band, sp.Seed) - 0.5f) * 0.3f;
                    float q = ((fx - l) / Math.Max(0.5f, r - l)) * 2f - 1f;
                    float qr = -0.18f + jog;
                    int i2;
                    if (u > 0.93f) i2 = q < qr + 0.3f ? 7 : 5;
                    else if (Math.Abs(q - qr) < Math.Max(0.09f, 0.55f / Math.Max(1f, r - l))) i2 = 7;
                    else if (q < qr) i2 = fx - l < 1 ? 7 : q < -0.5f + jog ? 6 : 5;
                    else i2 = r - fx < 1 ? 3 : q < 0.38f + jog ? 4 : 2;
                    if (st && i2 < 7) i2 -= 1;
                    float fleck = PxMath.Rand((int)(px * 7 + 3), (int)(py * 13 + 5));
                    if (fleck < 0.035f) i2 = q < qr ? 7 : i2 - 1;
                    else if (fleck > 0.965f) i2 -= 1;
                    if (glint >= 0 && q < qr + 0.1f)
                    {
                        float g = Math.Abs(u - glint);
                        if (g < 0.035f) i2 = 8;
                        else if (g < 0.07f) i2 = Math.Max(i2, 7);
                    }
                    p.Px(px, py, i2 >= 8 ? PxColor.White : S[PxMath.ClampInt(i2, 0, S.Length - 1)]);
                }
            if (opts.Cracks != null && opts.Crack > 0)
                foreach (var path in opts.Cracks)
                {
                    int m = Math.Max(1, (int)Math.Floor(path.Count * opts.Crack));
                    for (int k = 1; k < m; k++)
                    {
                        var a0 = path[k - 1]; var a1 = path[k];
                        if (a1[0] > clip) break;
                        float ax0 = x + lean * a0[0] + a0[1] * Hw(a0[0], a0[1] < 0 ? -1 : 1), ay0 = baseY - a0[0] * h;
                        float ax1 = x + lean * a1[0] + a1[1] * Hw(a1[0], a1[1] < 0 ? -1 : 1), ay1 = baseY - a1[0] * h;
                        if (!Inside((float)Math.Floor(ax0), (float)Math.Floor(ay0)) || !Inside((float)Math.Floor(ax1), (float)Math.Floor(ay1))) continue;
                        float hot = opts.Heat; var Gr = opts.GlowRamp;
                        if (hot > 0.05f && Gr != null)
                        {
                            p.Line(ax0 + 1f, ay0, ax1 + 1f, ay1, S[0], a);
                            p.Line(ax0, ay0, ax1, ay1, hot > 0.7f ? Gr[4] : hot > 0.4f ? Gr[3] : hot > 0.2f ? Gr[2] : Gr[1], a);
                            if (k % 2 == 0) p.Glow(ax1, ay1, 7f, Gr[2], 0.35f * hot);
                        }
                        else
                        {
                            p.Line(ax0, ay0, ax1, ay1, S[0], a);
                            p.Dot(ax1 + 1f, ay1 - 1f, S[6], a * 0.7f);
                        }
                    }
                }
        }

        // ---- 叶片 ----

        /// <summary>一片尖叶：上半受光、下半背光，深色中脉、叶柄、暗边；pal=[暗, 阴, 体, 亮]。</summary>
        public static void DrawLeaf(PxPainter p, float x, float y, float len, float wid, float ang, float fl,
            uint[] pal, float alpha = 1f)
        {
            float ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang), sq = (float)Math.Cos(fl);
            float w = Math.Max(0.55f, Math.Abs(sq) * wid); bool under = sq < 0;
            int R = (int)Math.Ceiling(len / 2f + 2f);
            int X = (int)Math.Round(x), Y = (int)Math.Round(y);
            int Inside(int i, int j)
            {
                float u = (i + 0.5f) * ca + (j + 0.5f) * sa + len / 2f;
                float v = -(i + 0.5f) * sa + (j + 0.5f) * ca;
                if (u < 0 || u > len) return 0;
                float half = w * (float)Math.Pow((float)Math.Sin((Math.PI * u) / len), 0.75f);
                return Math.Abs(v) <= half ? (v < 0 ? 1 : 2) : 0;
            }
            for (int j = -R; j <= R; j++)
                for (int i = -R; i <= R; i++)
                {
                    int s = Inside(i, j);
                    if (s == 0)
                    {
                        if (Inside(i - 1, j) != 0 || Inside(i + 1, j) != 0 || Inside(i, j - 1) != 0 || Inside(i, j + 1) != 0)
                            p.Dot(X + i, Y + j, pal[0], alpha);
                        continue;
                    }
                    float u = (i + 0.5f) * ca + (j + 0.5f) * sa + len / 2f;
                    float v = -(i + 0.5f) * sa + (j + 0.5f) * ca;
                    bool rib = Math.Abs(v) < 0.5f && u > len * 0.12f && u < len * 0.88f && w > 1.2f;
                    p.Dot(X + i, Y + j, rib ? pal[1] : (s == 1) != under ? pal[3] : pal[2], alpha);
                }
            p.Dot(X - ca * (len / 2f + 1f), Y - sa * (len / 2f + 1f), pal[1], alpha);
        }

        // ---- 液滴 ----

        public sealed class NvDrop
        {
            public float X, Y, VX, VY, S, Delay;
        }

        /// <summary>液体液滴：重力抛弧、轻微阻力，落到地面回调 onLand(d, y) 后消失。</summary>
        public sealed class Drops
        {
            public readonly List<NvDrop> List = new List<NvDrop>();
            private readonly Func<float, float> _ground;

            public Drops(Func<float, float> ground = null) { _ground = ground ?? (x => 0f); }

            public void Add(float x, float y, float vx, float vy, float s = 1f, float delay = 0f)
            {
                List.Add(new NvDrop { X = x, Y = y, VX = vx, VY = vy, S = s, Delay = delay });
            }

            public void Update(float dt, Action<NvDrop, float> onLand)
            {
                for (int i = List.Count - 1; i >= 0; i--)
                {
                    var d = List[i];
                    if (d.Delay > 0) { d.Delay -= dt; continue; }
                    float drag = 0.6f / d.S, py = d.Y;
                    d.VY += PxParticles.Gravity * dt;
                    d.VX -= d.VX * drag * dt;
                    d.VY -= d.VY * drag * 0.5f * dt;
                    d.X += d.VX * dt;
                    d.Y += d.VY * dt;
                    float g = _ground(d.X);
                    if (d.VY > 0 && py <= g && d.Y >= g)
                    {
                        onLand?.Invoke(d, g);
                        List.RemoveAt(i);
                    }
                }
            }

            public void Draw(PxPainter p, uint[] C)
            {
                int n = C.Length;
                foreach (var d in List)
                {
                    if (d.Delay > 0) continue;
                    float sp = (float)Math.Sqrt(d.VX * d.VX + d.VY * d.VY);
                    if (sp < 0.001f) sp = 1f;
                    float ux = d.VX / sp, uy = d.VY / sp, len = Math.Min(5f, 0.5f + sp * 0.012f);
                    p.Line(d.X - ux * len, d.Y - uy * len, d.X - ux, d.Y - uy, C[n - 4]);
                    p.Px(d.X, d.Y, C[n - 1]);
                    if (d.S > 1) { p.Px(d.X - ux, d.Y - uy, C[n - 2]); p.Px(d.X + 1f, d.Y, C[n - 3]); }
                    p.Glow(d.X, d.Y, 3f + d.S * 1.5f, C[n - 2], 0.3f);
                }
            }
        }

        // ---- 毒雾 / 气体 ----

        /// <summary>一团气体：低沉腹、体、密芯、左上亮帽（hi 为外缘亮边）。</summary>
        public static void GasPuff(PxPainter p, float x, float y, float r, float a, uint belly, uint body, uint cap, uint hi = 0u)
        {
            if (a < 0.02f || r < 0.6f) return;
            p.Disc(x + r * 0.06f, y + r * 0.28f, r * 0.9f, belly, a * 0.55f);
            p.Disc(x, y, r, body, a * 0.45f);
            p.Disc(x + r * 0.03f, y - r * 0.02f, r * 0.76f, body, a * 0.5f);
            p.Disc(x - r * 0.2f, y - r * 0.34f, r * 0.52f, cap, a * 0.45f);
            if (hi != 0u) p.Disc(x - r * 0.3f, y - r * 0.55f, r * 0.26f, hi, a * 0.32f);
        }

        public sealed class NvGas
        {
            public float X, Y, VX, VY, R0, R1, T0, End, Rise, Seed;
        }

        /// <summary>
        /// 自带时钟的气团：add(t,...) 在时刻 t 喷出，随推力漂移、上升、摆动，由 r0 膨到 r1，到 end 消散。
        /// </summary>
        public sealed class Gas
        {
            public readonly List<NvGas> List = new List<NvGas>();
            private int _n;

            public void Add(float t, float x, float y, float vx, float vy, float r0, float r1, float end, float rise = 0f)
            {
                List.Add(new NvGas
                {
                    X = x, Y = y, VX = vx, VY = vy, R0 = r0, R1 = r1,
                    T0 = t, End = end, Rise = rise, Seed = (_n++ * 37.7f) % 100f
                });
            }

            public void Prune(float t)
            {
                for (int i = List.Count - 1; i >= 0; i--) if (t > List[i].End) List.RemoveAt(i);
            }

            public void At(NvGas q, float t, out float x, out float y, out float r, out float a, out float u)
            {
                float age = t - q.T0, e = 1f - (float)Math.Exp(-age * 2.2f), sw = Math.Min(1f, age);
                x = q.X + (q.VX / 2.2f) * e + (float)Math.Sin(t * 1.7f + q.Seed) * 2.5f * sw;
                y = q.Y + (q.VY / 2.2f) * e - q.Rise * age + (float)Math.Sin(t * 1.3f + q.Seed * 2f) * 1.5f * sw;
                u = PxMath.Clamp(age / Math.Max(0.01f, q.End - q.T0));
                r = q.R0 + (q.R1 - q.R0) * (1f - (float)Math.Pow(1f - Math.Min(1f, age / 1.2f), 3f));
                a = PxMath.Clamp(age / 0.15f) * (1f - PxMath.Clamp((u - 0.4f) / 0.6f));
            }

            public void Draw(PxPainter p, float t, uint belly, uint body, uint cap, uint hi = 0u, float k = 1f, uint glow = 0u)
            {
                foreach (var q in List)
                {
                    At(q, t, out float gx, out float gy, out float gr, out float ga, out float u);
                    if (ga <= 0.02f) continue;
                    GasPuff(p, gx, gy, gr, ga * k, belly, body, cap, u < 0.5f ? hi : 0u);
                    if (glow != 0u && gr > 4f) p.Glow(gx, gy, gr * 1.6f, glow, 0.07f * ga * k);
                }
            }
        }

        // ---- 三角形 / 折线 / 圆环辅助 ----

        /// <summary>填充三角形（奇偶规则）。</summary>
        public static void Tri(PxPainter p, float x1, float y1, float x2, float y2, float x3, float y3, uint c, float a = 1f)
        {
            var pts = new[] { new[] { x1, y1 }, new[] { x2, y2 }, new[] { x3, y3 } };
            p.Poly(pts, c, a);
        }

        /// <summary>折线：逐段 Bresenham 连线。</summary>
        public static void Polyline(PxPainter p, float[][] pts, uint c, float a = 1f)
        {
            for (int i = 1; i < pts.Length; i++)
                p.Line(pts[i - 1][0], pts[i - 1][1], pts[i][0], pts[i][1], c, a);
        }

        /// <summary>实心圆环：半径 r、厚度 th，颜色 c，透明度 a。</summary>
        public static void Ring(PxPainter p, float x, float y, float r, float th, uint c, float a = 1f)
        {
            for (float o = th; o >= 0f; o -= 0.5f)
            {
                float rr = r - o;
                if (rr < 0.5f) break;
                int n = (int)Math.Ceiling(rr * PxMath.TAU);
                for (int j = 0; j < n; j++)
                {
                    float an = j / (float)n * PxMath.TAU;
                    p.Dot(x + (float)Math.Cos(an) * rr, y + (float)Math.Sin(an) * rr, c, a);
                }
            }
        }

        /// <summary>可平铺值噪声（0..1），对齐上游 tileNoise。</summary>
        public static float TileNoise(float x, float y, int seed = 0)
        {
            return PxMath.Noise2(x, y, seed) * 0.5f + 0.5f;
        }
    }
}
