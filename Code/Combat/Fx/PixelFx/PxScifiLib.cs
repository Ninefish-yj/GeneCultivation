using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 科幻类（scifi）特效公共件：逐函数移植自 pixelfx src/fx/scifi/_lib.js。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// Ghosts 循环粒子与运动模拟改编自 Sprite Fusion 开源像素特效 VFX（https://www.spritefusion.com/pixel-art-vfx），
    /// MIT License, Copyright (c) 2026 Hugo Duprez。
    /// </summary>
    public static class PxScifiLib
    {
        /// <summary>循环相位：t 减去 t0 后按周期 D 回绕（上游 since(t, t0, D)）。</summary>
        public static float Since(float t, float t0, float D)
        {
            return PxMath.Wrap(t - t0, D);
        }

        /// <summary>
        /// 一段短暂的闪光：a 秒后从 t0 起亮，随寿命淡出，辉光半径也收缩（上游 flash(p, t, t0, x, y, r, c, k, life)）。
        /// </summary>
        public static void Flash(PxPainter p, float t, float t0, float x, float y, float r, uint c, float k, float life)
        {
            float a = t - t0;
            if (a < 0f || a >= life) return;
            float q = 1f - a / life;
            p.Glow(x, y, r * (0.55f + 0.45f * q), c, k * q * q);
        }

        /// <summary>由整数种子派生确定性随机流（上游 rng(seed, ...)）。</summary>
        public static PxMath.Rng RngOf(params int[] ns)
        {
            return new PxMath.Rng((int)PxMath.Hash(ns));
        }

        /// <summary>
        /// 周期内重复出现的粒子（上游 cycle(t, period, count, seed, life, fn)）：
        /// 粒子 i 在周期内有自己的出生相位，寿命 life（可为按随机流取值的函数）。
        /// </summary>
        public static void Cycle(float t, float period, int count, int seed,
            Func<PxMath.Rng, float> life, Action<float, float, PxMath.Rng, int> fn)
        {
            for (int i = 0; i < count; i++)
            {
                PxMath.Rng g = RngOf(seed, i, 911);
                float born = g.Next() * period;
                float L = life == null ? 1f : life(g);
                float age = PxMath.Wrap(t - born, period);
                for (; age < L; age += period)
                    fn(age, L, RngOf(seed, i), i);
            }
        }

        /// <summary>2D 平铺值噪声：晶格在 x 方向每 px 格、y 方向每 py 格重复（0 表示不重复）。</summary>
        public static float TileNoise(float x, float y, int px, int py, int seed)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            float fx = x - ix, fy = y - iy;
            float ux = fx * fx * (3f - 2f * fx), uy = fy * fy * (3f - 2f * fy);
            int x0 = px != 0 ? PxMath.WrapInt(ix, px) : ix;
            int x1 = px != 0 ? PxMath.WrapInt(ix + 1, px) : ix + 1;
            int y0 = py != 0 ? PxMath.WrapInt(iy, py) : iy;
            int y1 = py != 0 ? PxMath.WrapInt(iy + 1, py) : iy + 1;
            float a = PxMath.Rand(x0, y0, seed), b = PxMath.Rand(x1, y0, seed);
            float c = PxMath.Rand(x0, y1, seed), d = PxMath.Rand(x1, y1, seed);
            return PxMath.Lerp(PxMath.Lerp(a, b, ux), PxMath.Lerp(c, d, ux), uy) * 2f - 1f;
        }

        /// <summary>平铺分形噪声：每个八度都保留平铺周期，滚动后循环无接缝（上游 tileFbm）。</summary>
        public static float TileFbm(float x, float y, int px, int py, int seed, int octaves = 3)
        {
            float s = 0f, a = 0.5f, n = 0f, k = 1f;
            for (int o = 0; o < octaves; o++)
            {
                s += TileNoise(x * k, y * k, (int)(px * k), (int)(py * k), seed + o * 101) * a;
                n += a;
                a *= 0.5f;
                k *= 2f;
            }
            return s / n;
        }

        /// <summary>折线：逐段画线，颜色按段内进度 u 取值（上游 p.polyline(pts, cFn, a)）。</summary>
        public static void Polyline(PxPainter p, List<float[]> pts, Func<float, uint> cFn, float a = 1f)
        {
            for (int i = 1; i < pts.Count; i++)
                p.Line(pts[i - 1][0], pts[i - 1][1], pts[i][0], pts[i][1], cFn, a);
        }

        /// <summary>
        /// 按内-外半径 v ∈ [0,1] 回调颜色/透明度的圆环（上游 p.ring(cx, cy, r, w, cFn, a)）。
        /// </summary>
        public static void Ring(PxPainter p, float cx, float cy, float r, float w,
            Func<float, uint> cFn, Func<float, float> aFn = null, float a = 1f)
        {
            float r0 = Math.Max(0f, r - w);
            p.Each(cx - r, cy - r, cx + r, cy + r, (x, y, sx, sy) =>
            {
                float dx = x - cx, dy = y - cy;
                float d2 = dx * dx + dy * dy;
                if (d2 > r * r || d2 < r0 * r0) return;
                float v = w > 0f ? ((float)Math.Sqrt(d2) - r0) / (r - r0) : 1f;
                p.Put(sx, sy, cFn(v), aFn != null ? aFn(v) : a);
            });
        }

        /// <summary>
        /// 实心多边形（偶奇规则），颜色/透明度按 (x, y) 回调（上游 p.poly(pts, cFn, aFn)）。
        /// </summary>
        public static void PolyFill(PxPainter p, List<float[]> pts,
            Func<float, float, uint> cFn, Func<float, float, float> aFn = null)
        {
            if (pts.Count < 3) return;
            float x0 = float.PositiveInfinity, y0 = float.PositiveInfinity;
            float x1 = float.NegativeInfinity, y1 = float.NegativeInfinity;
            for (int i = 0; i < pts.Count; i++)
            {
                x0 = Math.Min(x0, pts[i][0]); y0 = Math.Min(y0, pts[i][1]);
                x1 = Math.Max(x1, pts[i][0]); y1 = Math.Max(y1, pts[i][1]);
            }
            p.Each(x0, y0, x1, y1, (x, y, sx, sy) =>
            {
                bool inside = false;
                for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
                {
                    float xi = pts[i][0], yi = pts[i][1];
                    float xj = pts[j][0], yj = pts[j][1];
                    if (yi > y != yj > y && x < (xj - xi) * (y - yi) / (yj - yi) + xi)
                        inside = !inside;
                }
                if (!inside) return;
                p.Put(sx, sy, cFn(x, y), aFn != null ? aFn(x, y) : 1f);
            });
        }

        /// <summary>
        /// 描一条折线：外层光晕、内层实体、高光白芯三遍过一遍路径（上游 strokeArc(p, pts, C, k, w)）。
        /// C 顺序：[光晕色, 实体色, 辉光色]；k 为整体亮度 0..1，w 为线宽。
        /// </summary>
        public static void StrokeArc(PxPainter p, List<float[]> pts, uint halo, uint body, uint glow,
            float k = 1f, float w = 1f)
        {
            if (k <= 0.02f || pts.Count < 2) return;
            for (int pass = 0; pass < 3; pass++)
            {
                for (int i = 1; i < pts.Count; i++)
                {
                    float ax = pts[i - 1][0], ay = pts[i - 1][1];
                    float bx = pts[i][0], by = pts[i][1];
                    float dx = bx - ax, dy = by - ay;
                    float L = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (L < 1e-6f) continue;
                    for (float d = 0f; d <= L; d += 0.5f)
                    {
                        float x = ax + dx * d / L, y = ay + dy * d / L;
                        if (pass == 0)
                            p.Circle(x, y, (k > 0.6f ? 1.6f : 1.1f) * w, halo);
                        else if (pass == 1)
                            p.Circle(x, y, (k > 0.6f ? 0.9f : 0.6f) * w, body);
                        else if (k > 0.3f)
                            p.Px(x, y, PxColor.White);
                    }
                    if (pass == 0 && i % 3 == 0)
                        p.Glow(ax, ay, 9f * w, glow, 0.45f * k);
                }
            }
        }
    }

    /// <summary>
    /// 确定性循环粒子容器（上游 _lib.js 的 Ghosts）：每条粒子的位置都是寿命的闭式函数，
    /// 任意时刻 t 重算即可，不依赖逐帧状态；循环播放时周期内没有接缝。
    /// </summary>
    public sealed class PxGhosts
    {
        private const float Step = 1f / 240f;

        private sealed class Spec
        {
            public PxKind Kind;
            public float Born;
            public float X, Y, VX, VY;
            public float Life;
            public uint Col;
            public float Size;
            public float Seed;
            public PxFlag Flag;
            public int Hops;
        }

        private readonly float _D;
        private readonly Func<float, float> _ground;
        private readonly Func<float, float, bool> _box;
        private readonly List<Spec> _specs = new List<Spec>();
        private readonly PxParticles _ps;

        public PxGhosts(float period, Func<float, float> ground = null,
            Func<float, float, bool> box = null, uint[] sparks = null, uint haze = 0u)
        {
            _D = period;
            _ground = ground ?? (x => 1e4f);
            _box = box;
            _ps = new PxParticles(0, _ground, sparks, haze);
        }

        /// <summary>
        /// 登记一条粒子（上游 add(born, k, x, y, vx, vy, life, col, size, flag)）。
        /// </summary>
        public void Add(float born, PxKind kind, float x, float y, float vx, float vy, float life,
            uint col = PxColor.White, float size = 1f, PxFlag flag = PxFlag.None)
        {
            int n = _specs.Count;
            float seed = PxMath.Rand(n, 41) * 100f;
            if (kind == PxKind.Star)
            {
                int m = (int)Math.Ceiling(8f * _D / PxMath.TAU);
                float f = (PxMath.TAU * m) / _D - 8f;
                if (f < 5f) seed = f + 5f * (float)Math.Floor(PxMath.Rand(n, 43) * 19);
            }
            _specs.Add(new Spec
            {
                Kind = kind, Born = born, X = x, Y = y, VX = vx, VY = vy,
                Life = life, Col = col, Size = size, Seed = seed, Flag = flag
            });
        }

        /// <summary>登记的粒子条数。</summary>
        public int Count { get { return _specs.Count; } }

        /// <summary>取时刻 t 存活的粒子系统（上游 at(t)），绘制直接用返回值的 Draw(p, layer)。</summary>
        public PxParticles At(float t)
        {
            _ps.List.Clear();
            foreach (Spec s in _specs)
            {
                bool fireSmokes = s.Kind == PxKind.Fire && (s.Flag & PxFlag.Smokes) != 0;
                float span = fireSmokes ? s.Life + 2.4f : s.Life;
                float age = PxMath.Wrap(t - s.Born, _D);
                for (; age < span; age += _D)
                {
                    PxParticle q = State(s, age);
                    if (q != null) _ps.List.Add(q);
                }
            }
            _ps.SetSimTime(t);
            return _ps;
        }

        private PxParticle State(Spec s, float age)
        {
            var q = new PxParticle
            {
                Kind = s.Kind, X = s.X, Y = s.Y, VX = s.VX, VY = s.VY,
                Life = s.Life, Max = s.Life, Col = s.Col, Size = s.Size,
                Seed = s.Seed, Flag = s.Flag
            };
            float a = 0f;
            while (a < age - 1e-9f)
            {
                float dt = Math.Min(Step, age - a);
                Move(q, dt, a, s);
                a += dt;
                q.Life -= dt;
                if (q.Life <= 0f)
                {
                    if (q.Kind != PxKind.Fire || (q.Flag & PxFlag.Smokes) == 0) return null;
                    bool big = (q.Flag & PxFlag.Big) != 0;
                    float L = big ? 1.3f + PxMath.Rand((int)(s.Seed * 7f), 1)
                                  : 0.8f + PxMath.Rand((int)(s.Seed * 7f), 1) * 0.6f;
                    q.Kind = PxKind.Smoke;
                    q.VX *= 0.6f;
                    q.VY = q.VY * 0.6f - 6f;
                    q.Life = L; q.Max = L;
                    q.Col = 0u;
                    q.Size *= big ? 0.85f : 0.7f;
                    q.Flag = big ? PxFlag.Big : PxFlag.None;
                }
            }
            if (_box != null && !_box(q.X, q.Y)) return null;
            return q;
        }

        private void Move(PxParticle q, float dt, float age, Spec s)
        {
            switch (q.Kind)
            {
                case PxKind.Fire:
                    q.VY -= 95f * dt;
                    q.VX += (float)Math.Sin(age * 17f + q.Seed) * 30f * dt;
                    q.VX -= q.VX * 5f * dt;
                    q.VY -= q.VY * 3.2f * dt;
                    break;
                case PxKind.Grit:
                {
                    q.VY += PxParticles.Gravity * dt;
                    q.VX -= q.VX * 0.8f * dt;
                    float g = _ground(q.X), ny = q.Y + q.VY * dt;
                    q.X += q.VX * dt;
                    if (q.VY > 0f && q.Y <= g && ny >= g)
                    {
                        q.Y = g - 0.25f;
                        if (q.VY > 130f && PxMath.Rand((int)(q.Seed * 1000f), s.Hops++) < 0.4f)
                        {
                            q.VY = -q.VY * 0.25f;
                            q.VX *= 0.5f;
                        }
                        else
                        {
                            q.VX = 0; q.VY = 0;
                            q.Life = Math.Min(q.Life, 0.5f);
                        }
                    }
                    else q.Y = ny;
                    return;
                }
                case PxKind.Spark:
                {
                    q.VY += PxParticles.Gravity * 0.45f * dt;
                    q.VX -= q.VX * 2.2f * dt;
                    q.VY -= q.VY * 2.2f * dt;
                    float g = _ground(q.X), ny = q.Y + q.VY * dt;
                    q.X += q.VX * dt;
                    if (q.VY > 0f && q.Y <= g && ny >= g)
                    {
                        q.VY = -q.VY * 0.45f;
                        q.VX *= 0.7f;
                        q.Y = g - 0.25f;
                    }
                    else q.Y = ny;
                    return;
                }
                case PxKind.Streak:
                    q.VX += q.VX * 3f * dt;
                    q.VY += q.VY * 3f * dt;
                    break;
                case PxKind.Flake:
                    q.VX -= q.VX * 2.2f * dt;
                    q.VY -= q.VY * 2.2f * dt - 35f * dt;
                    q.X += (float)Math.Sin(age * 2.5f + q.Seed) * 7f * dt;
                    break;
                case PxKind.Ember:
                    q.VY += (-30f + (float)Math.Sin(age * 3f + q.Seed) * 20f) * dt;
                    q.VX += (float)Math.Cos(age * 2.3f + q.Seed) * 45f * dt;
                    q.VX -= q.VX * 1.6f * dt;
                    q.VY -= q.VY * 1.6f * dt;
                    break;
                case PxKind.Smoke:
                {
                    bool big = (q.Flag & PxFlag.Big) != 0;
                    q.VY -= (big ? 23f : 16f) * dt;
                    q.VX += (float)Math.Sin(age * 1.3f + q.Seed) * 8f * dt;
                    q.VX -= q.VX * 1.6f * dt;
                    q.VY -= q.VY * 1.2f * dt;
                    break;
                }
                case PxKind.Mote:
                    q.VX -= q.VX * 0.6f * dt;
                    q.VY -= q.VY * 0.6f * dt;
                    break;
                default:
                {
                    bool soft = q.Kind == PxKind.Vapour || q.Kind == PxKind.Dust || q.Kind == PxKind.Smoke;
                    float drag = soft ? 4f : 1.6f;
                    q.VX -= q.VX * drag * dt;
                    q.VY -= q.VY * drag * dt + 5f * dt;
                    break;
                }
            }
            q.X += q.VX * dt;
            q.Y += q.VY * dt;
        }
    }
}
