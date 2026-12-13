using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>粒子种类（对应上游 sim.js 的 P 表）。</summary>
    public enum PxKind
    {
        Spark = 0, Mote = 1, Streak = 2, Flake = 3, Vapour = 4, Dust = 5,
        Star = 6, Ember = 7, Smoke = 8, Fire = 9, Brand = 10, Grit = 11
    }

    [Flags]
    public enum PxFlag
    {
        None = 0,
        Smokes = 1,
        Big = 2,
        Back = 4
    }

    public sealed class PxParticle
    {
        public PxKind Kind;
        public float X, Y, VX, VY;
        public float Life, Max;
        public float Size;
        public float Seed;
        public float Delay;
        public uint Col;
        public PxFlag Flag;

        /// <summary>剩下的寿命比例，1 新生、0 消亡。</summary>
        public float K { get { return Max <= 0f ? 0f : Life / Max; } }
    }

    /// <summary>
    /// pixelfx 粒子系统移植：重力/阻力/地面弹跳都是每帧积分，绘制时分「背层」与「前层」。
    /// 火焰色阶由外部传入（特效自己的调色板反转成 hot-first）。
    /// </summary>
    public sealed class PxParticles
    {
        public const float Gravity = 950f;

        public static readonly uint[] FireRamp =
        {
            PxColor.Hex("#ffffff"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"), PxColor.Hex("#ffc23d"),
            PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d"), PxColor.Hex("#c9281f"), PxColor.Hex("#8a1f17"),
            PxColor.Hex("#4a1712")
        };

        public static readonly uint[] SmokeRamp =
        {
            PxColor.Hex("#7b6f72"), PxColor.Hex("#5d5660"), PxColor.Hex("#433d48"),
            PxColor.Hex("#2b2630"), PxColor.Hex("#1a171e")
        };

        private static readonly int[,] CrossOff = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
        private static readonly int[,] DiagOff = { { 1, 1 }, { 1, -1 }, { -1, 1 }, { -1, -1 } };

        private readonly PxMath.Rng _r;
        private readonly List<PxParticle> _list = new List<PxParticle>();
        private readonly uint[] _sparks;
        private readonly uint _haze;
        private readonly bool _hasHaze;
        private readonly Func<float, float> _ground;
        private readonly Action<float, float> _onLand;
        private float _t;

        public PxParticles(int seed, Func<float, float> ground = null, uint[] sparks = null, uint haze = 0u, Action<float, float> onLand = null)
        {
            _r = new PxMath.Rng(seed);
            _ground = ground ?? (x => float.PositiveInfinity);
            _sparks = sparks ?? new[] { PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d") };
            _haze = haze;
            _hasHaze = haze != 0u;
            _onLand = onLand;
        }

        public List<PxParticle> List { get { return _list; } }
        public int Count { get { return _list.Count; } }
        public float Time { get { return _t; } }
        public PxMath.Rng Rng { get { return _r; } }

        /// <summary>供确定性循环粒子（Ghosts 类）回填模拟时钟：上游 createFx 侧直接写 ps.t = t。</summary>
        public void SetSimTime(float t) { _t = t; }

        public PxParticle Spawn(PxKind kind, float x, float y, float vx, float vy, float life,
            uint col = PxColor.White, float size = 1f, float delay = 0f, PxFlag flag = PxFlag.None)
        {
            var p = new PxParticle
            {
                Kind = kind, X = x, Y = y, VX = vx, VY = vy, Life = life, Max = life,
                Col = col, Size = size, Seed = _r.Next() * 100f, Delay = delay, Flag = flag
            };
            _list.Add(p);
            return p;
        }

        public void Update(float dt)
        {
            _t += dt;
            var r = _r;
            float t = _t;
            for (int i = _list.Count - 1; i >= 0; i--)
            {
                var p = _list[i];
                if (p.Delay > 0f) { p.Delay -= dt; continue; }
                p.Life -= dt;
                if (p.Life <= 0f)
                {
                    if (p.Kind == PxKind.Fire && (p.Flag & PxFlag.Smokes) != 0)
                    {
                        bool big = (p.Flag & PxFlag.Big) != 0;
                        Spawn(PxKind.Smoke, p.X, p.Y, p.VX * 0.6f, p.VY * 0.6f - 6f,
                            big ? r.Range(1.3f, 2.3f) : r.Range(0.8f, 1.4f), 0u,
                            p.Size * (big ? 0.85f : 0.7f), 0f, big ? PxFlag.Big : PxFlag.None);
                    }
                    _list.RemoveAt(i);
                    continue;
                }
                switch (p.Kind)
                {
                    case PxKind.Fire:
                        p.VY -= 95f * dt;
                        p.VX += (float)Math.Sin(t * 17f + p.Seed) * 30f * dt;
                        p.VX -= p.VX * 5f * dt;
                        p.VY -= p.VY * 3.2f * dt;
                        break;
                    case PxKind.Grit:
                    {
                        p.VY += Gravity * dt;
                        p.VX -= p.VX * 0.8f * dt;
                        float g = _ground(p.X), ny = p.Y + p.VY * dt;
                        p.X += p.VX * dt;
                        if (p.VY > 0f && p.Y <= g && ny >= g)
                        {
                            p.Y = g - 0.25f;
                            if (p.VY > 130f && r.Chance(0.4f)) { p.VY = -p.VY * 0.25f; p.VX = p.VX * 0.5f + r.Range(-10f, 10f); }
                            else { p.VX = 0f; p.VY = 0f; p.Life = Math.Min(p.Life, 0.5f); }
                        }
                        else p.Y = ny;
                        continue;
                    }
                    case PxKind.Brand:
                    {
                        // 燃烧的碎块：抛弧、拖火，落地时点起一小摊火
                        p.VY += Gravity * 0.8f * dt;
                        p.VX -= p.VX * 0.9f * dt;
                        if (r.Chance(0.9f * Math.Min(1f, dt * 60f)))
                            Spawn(PxKind.Fire, p.X, p.Y, p.VX * 0.1f + r.Range(-7f, 7f), p.VY * 0.1f - 10f,
                                r.Range(0.16f, 0.32f), 0u, r.Range(0.9f, 1.7f) * (0.5f + p.K * 0.6f), 0f,
                                r.Chance(0.4f) ? PxFlag.Smokes : PxFlag.None);
                        float g = _ground(p.X), ny = p.Y + p.VY * dt;
                        p.X += p.VX * dt;
                        if (p.VY > 0f && p.Y <= g && ny >= g)
                        {
                            if (_onLand != null) _onLand(p.X, g);
                            _list.RemoveAt(i);
                        }
                        else p.Y = ny;
                        continue;
                    }
                    case PxKind.Streak:
                        p.VX += p.VX * 3f * dt;
                        p.VY += p.VY * 3f * dt;
                        break;
                    case PxKind.Flake:
                        p.VX -= p.VX * 2.2f * dt;
                        p.VY -= p.VY * 2.2f * dt - 35f * dt;
                        p.X += (float)Math.Sin(_t * 2.5f + p.Seed) * 7f * dt;
                        break;
                    case PxKind.Ember:
                        p.VY += (-30f + (float)Math.Sin(t * 3f + p.Seed) * 20f) * dt;
                        p.VX += (float)Math.Cos(t * 2.3f + p.Seed) * 45f * dt;
                        p.VX -= p.VX * 1.6f * dt;
                        p.VY -= p.VY * 1.6f * dt;
                        break;
                    case PxKind.Smoke:
                    {
                        bool big = (p.Flag & PxFlag.Big) != 0;
                        p.VY -= (big ? 23f : 16f) * dt;
                        p.VX += (float)Math.Sin(t * 1.3f + p.Seed) * 8f * dt;
                        p.VX -= p.VX * 1.6f * dt;
                        p.VY -= p.VY * 1.2f * dt;
                        break;
                    }
                    case PxKind.Mote:
                        p.VX -= p.VX * 0.6f * dt;
                        p.VY -= p.VY * 0.6f * dt;
                        break;
                    default:
                    {
                        float drag = IsSoft(p.Kind) ? 4f : 1.6f;
                        p.VX -= p.VX * drag * dt;
                        p.VY -= p.VY * drag * dt + 5f * dt;
                        break;
                    }
                }
                p.X += p.VX * dt;
                p.Y += p.VY * dt;
            }
        }

        private static bool IsSoft(PxKind k)
        {
            return k == PxKind.Vapour || k == PxKind.Dust || k == PxKind.Smoke;
        }

        /// <summary>layer 传 "back"/"front" 只画对应层，null 全画；skipFire 跳过火团（由特效按自己的色阶重画）；skipGrit 跳过砂砾（由特效当飞土重画）。</summary>
        public void Draw(PxPainter p, string layer = null, bool skipFire = false, bool skipGrit = false)
        {
            foreach (var q in _list)
            {
                if (q.Delay > 0f) continue;
                if (skipFire && q.Kind == PxKind.Fire) continue;
                if (skipGrit && q.Kind == PxKind.Grit) continue;
                string own = IsSoft(q.Kind) || (q.Flag & PxFlag.Back) != 0 ? "back" : "front";
                if (layer != null && own != layer) continue;
                DrawOne(p, q, layer);
            }
        }

        private void DrawOne(PxPainter p, PxParticle q, string layer)
        {
            float k = q.K, x = q.X, y = q.Y;
            float sp = (float)Math.Sqrt(q.VX * q.VX + q.VY * q.VY);
            if (sp <= 0.0001f) sp = 1f;
            float ux = q.VX / sp, uy = q.VY / sp;
            switch (q.Kind)
            {
                case PxKind.Spark:
                {
                    var s = _sparks;
                    uint head = k > 0.6f ? s[0] : k > 0.3f ? s[1] : s[2];
                    float len = Math.Min(9f, 1f + sp * 0.022f);
                    p.Line(x - ux * len, y - uy * len, x - ux * len * 0.4f, y - uy * len * 0.4f,
                        k > 0.5f ? head : s[s.Length - 1]);
                    p.Line(x - ux * len * 0.45f, y - uy * len * 0.45f, x, y, head);
                    p.Glow(x, y, 3f, head, 0.45f * k);
                    break;
                }
                case PxKind.Mote:
                {
                    float len = Math.Min(16f, 0.5f + sp * 0.026f) * q.Size;
                    float a = k < 0.35f ? k / 0.35f : 1f;
                    p.Line(x - ux * len, y - uy * len, x - ux * len * 0.35f, y - uy * len * 0.35f,
                        PxColor.Scale(q.Col, 0.55f), a);
                    p.Line(x - ux * len * 0.4f, y - uy * len * 0.4f, x, y, q.Col, a);
                    p.Glow(x, y, 2.5f + q.Size, q.Col, 0.4f * k);
                    break;
                }
                case PxKind.Streak:
                {
                    float L = PxMath.Clamp(sp / 30f, 1f, 7f);
                    for (float d = L; d >= 0f; d -= 0.5f)
                        p.Dot(x - ux * d, y - uy * d,
                            d < 1f ? PxColor.White : d < L * 0.5f ? q.Col : PxColor.Scale(q.Col, 0.6f),
                            d < L * 0.5f ? 1f : 1.2f - d / L);
                    p.Glow(x, y, 4f, q.Col, 0.4f);
                    break;
                }
                case PxKind.Flake:
                {
                    float a = Math.Min(1f, k * 3f);
                    p.Dot(x, y, q.Col, a);
                    if (q.Size > 1.3f)
                        for (int i = 0; i < 4; i++)
                            p.Dot(x + CrossOff[i, 0], y + CrossOff[i, 1], PxColor.Scale(q.Col, 0.8f), a * 0.8f);
                    break;
                }
                case PxKind.Vapour:
                {
                    float r = q.Size * (0.6f + (1f - k) * 0.9f);
                    p.Disc(x, y, r, q.Col, (float)Math.Pow(k, 1.3) * 0.45f);
                    if (_hasHaze) p.Glow(x, y, r * 1.8f, _haze, 0.16f * k);
                    break;
                }
                case PxKind.Dust:
                    p.Disc(x, y, q.Size * (0.6f + (1f - k) * 0.9f), q.Col, (float)Math.Pow(k, 1.3) * 0.7f);
                    break;
                case PxKind.Smoke:
                {
                    float age = 1f - k;
                    bool big = (q.Flag & PxFlag.Big) != 0;
                    float r = q.Size * (0.65f + Math.Min(1f, age * 2.5f) * 0.45f + age * (big ? 0.5f : 0.4f));
                    float a = Math.Min(1f, age * 12f) * Math.Min(1f, k * 2.4f) * (big ? 0.7f : 0.58f);
                    uint c = q.Col != 0u
                        ? PxColor.Mix(q.Col, RampAt(SmokeRamp, age), age)
                        : RampAt(SmokeRamp, age * 1.05f);
                    p.Disc(x, y, r, c, a * 0.45f);
                    p.Disc(x + r * 0.05f, y + r * 0.06f, r * 0.74f, c, a * 0.62f);
                    if (age < 0.5f) p.Disc(x - r * 0.22f, y - r * 0.3f, r * 0.5f, PxColor.Mix(c, PxColor.White, 0.12f), a * 0.4f * (1f - age * 2f));
                    break;
                }
                case PxKind.Fire:
                {
                    float age = 1f - k;
                    float heat = Math.Min(0.999f, (float)Math.Pow(age, 0.62) + (q.Seed % 1f) * 0.1f);
                    var F = FireRamp;
                    int n = F.Length;
                    int idx = Math.Min(n - 2, (int)Math.Floor(heat * (n - 1)));
                    float r = q.Size * (0.55f + 0.45f * Math.Min(1f, age * 7f)) * (1f - age * 0.55f);
                    uint c = F[idx];
                    if (idx >= n - 2)
                    {
                        p.Disc(x, y, r, c, Math.Min(1f, k * 3f) * 0.85f);
                    }
                    else
                    {
                        p.Circle(x, y, r, F[Math.Min(n - 1, idx + 2)]);
                        p.Circle(x - r * 0.16f, y - r * 0.22f, r * 0.78f, c);
                        if (r > 1.6f) p.Circle(x, y - r * 0.9f, r * 0.42f, c);
                        if (idx <= 3 && r > 1.8f) p.Circle(x - r * 0.28f, y - r * 0.34f, r * 0.36f, F[Math.Max(0, idx - 1)]);
                        if (idx < 6) p.Glow(x, y, r * 2.4f + 2f, c, 0.18f * k);
                    }
                    break;
                }
                case PxKind.Brand:
                {
                    uint[] hot = { PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d") };
                    p.Circle(x, y, 1.6f, hot[3]);
                    p.Px(x, y, Math.Sin(_t * 40f + q.Seed) > 0 ? hot[0] : hot[1]);
                    p.Px(x + 1f, y, hot[1]);
                    p.Glow(x, y, 7f, hot[2], 0.45f);
                    break;
                }
                case PxKind.Grit:
                    if (k > 0.25f || k * 4f > 0.5f)
                    {
                        p.Px(x, y, q.Col);
                        if (q.Size >= 2f) { p.Px(x + 1f, y, q.Col); p.Px(x, y + 1f, PxColor.Scale(q.Col, 0.8f)); p.Px(x + 1f, y + 1f, PxColor.Scale(q.Col, 0.7f)); }
                    }
                    break;
                case PxKind.Ember:
                {
                    uint c = k > 0.6f ? _sparks[0] : k > 0.3f ? _sparks[1] : _sparks[2];
                    if (k < 0.25f && Math.Sin(_t * 40f + q.Seed) < 0f) break;
                    p.Px(x, y, c);
                    if (q.Size > 1.5f) p.Px(x, y + 1f, _sparks[_sparks.Length - 1]);
                    p.Glow(x, y, 3f + q.Size, c, 0.35f * k);
                    break;
                }
                default:
                {
                    float tw = 0.6f + 0.4f * (float)Math.Sin(_t * (8f + (q.Seed % 5f)) + q.Seed);
                    if (q.Size < 1f)
                    {
                        if (tw * k > 0.25f) p.Px(x, y, tw > 0.8f ? PxColor.White : q.Col);
                        p.Glow(x, y, 3f, q.Col, 0.4f * k * tw);
                        break;
                    }
                    PxSim.Sparkle(p, x, y, q.Size * tw * Math.Min(1f, k * 3f), q.Col, PxColor.Scale(q.Col, 0.75f), 0.5f * k * tw);
                    break;
                }
            }
        }

        private static uint RampAt(uint[] r, float t)
        {
            int i = (int)Math.Floor(t * r.Length);
            return r[PxMath.ClampInt(i, 0, r.Length - 1)];
        }
    }

    /// <summary>会衰减的光：起势一记亮，随时间平方收到无。</summary>
    public sealed class PxLights
    {
        private sealed class Light
        {
            public float X, Y, R, K, Life, Max;
            public uint Color;
        }

        private readonly List<Light> _list = new List<Light>();

        public void Add(float x, float y, float r, uint color, float k, float life)
        {
            _list.Add(new Light { X = x, Y = y, R = r, Color = color, K = k, Life = life, Max = life });
        }

        public void Update(float dt)
        {
            for (int i = _list.Count - 1; i >= 0; i--)
            {
                _list[i].Life -= dt;
                if (_list[i].Life <= 0f) _list.RemoveAt(i);
            }
        }

        public void Draw(PxPainter p)
        {
            foreach (var l in _list)
            {
                float k = l.Max <= 0f ? 0f : l.Life / l.Max;
                p.Glow(l.X, l.Y, l.R * (0.55f + 0.45f * k), l.Color, l.K * k * k);
            }
        }
    }

    /// <summary>sim.js 里的公共图元：贴地环带、星芒。</summary>
    public static class PxSim
    {
        private static readonly int[,] CrossOff = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
        private static readonly int[,] DiagOff = { { 1, 1 }, { 1, -1 }, { -1, 1 }, { -1, -1 } };

        /// <summary>倾斜平面上的环：sy 压扁（0.16 贴地），th 向内厚度，keep 选画哪半圈。</summary>
        public static void Band(PxPainter p, float cx, float cy, float r, float sy, float th, float k,
            uint[] ramp, Func<float, bool> keep = null, bool hot = false)
        {
            if (r <= 0f || k <= 0f) return;
            int n = ramp.Length;
            int m = (int)Math.Ceiling(r * PxMath.TAU * 1.2);
            for (int j = 0; j < m; j++)
            {
                float ang = (j / (float)m) * PxMath.TAU;
                float ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang);
                if (keep != null && !keep(ang)) continue;
                for (float o = th; o >= 0f; o -= 0.5f)
                {
                    float u = o / th;
                    uint c = u < 0.15f ? (hot ? PxColor.White : ramp[n - 1])
                        : u < 0.4f ? ramp[n - 2]
                        : u < 0.7f ? ramp[n - 3]
                        : ramp[n - 4];
                    p.Dot(cx + ca * (r - o), cy + sa * (r - o) * sy, c, k * (u < 0.4f ? 1.2f : 1.15f - u));
                }
            }
        }

        /// <summary>英雄帧的星芒：八向光芒，内段白热、外段按 ramp 退色。</summary>
        public static void Flare(PxPainter p, float x, float y, float len, float k, uint[] ramp)
        {
            if (len < 1f) return;
            int n = ramp.Length;
            for (int i = 0; i < 8; i++)
            {
                float an = i * (float)Math.PI / 4f;
                float l = i % 4 == 0 ? len : i % 2 == 0 ? len * 0.6f : len * 0.3f;
                float ca = (float)Math.Cos(an), sa = (float)Math.Sin(an);
                for (float d = 0f; d <= l; d += 0.5f)
                {
                    float u = d / l;
                    uint c = u < 0.35f ? PxColor.White : u < 0.7f ? ramp[n - 2] : ramp[n - 3];
                    p.Dot(x + ca * d, y + sa * d, c, u < 0.6f ? 1f : k * 1.5f * (1f - u) + 0.2f);
                }
            }
        }

        public static void Sparkle(PxPainter p, float x, float y, float arm, uint c, uint tip, float k)
        {
            int n = (int)Math.Round(arm);
            if (n < 1) return;
            int X = (int)Math.Floor(x), Y = (int)Math.Floor(y);
            for (int d = 1; d <= n; d++)
            {
                uint cc = d > n * 0.6f ? tip : c;
                for (int i = 0; i < 4; i++) p.Px(X + CrossOff[i, 0] * d, Y + CrossOff[i, 1] * d, cc);
            }
            if (n >= 3) for (int i = 0; i < 4; i++) p.Px(X + DiagOff[i, 0], Y + DiagOff[i, 1], c);
            if (n >= 6) for (int i = 0; i < 4; i++) p.Px(X + DiagOff[i, 0] * 2, Y + DiagOff[i, 1] * 2, tip);
            p.Px(X, Y, PxColor.White);
            p.Glow(x, y, 4f + n * 2f, c, k);
        }
    }
}

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>刚体碎片种类（对应上游 sim.js 的 B 表）。</summary>
    public enum PxBitKind
    {
        Shard = 0,
        Chunk = 1,
        Drip = 2
    }

    public sealed class PxBit
    {
        public PxBitKind Kind = PxBitKind.Shard;
        public float X, Y, VX, VY, A, VA;
        public float S = 1f;
        public uint Col = PxColor.White;
        public uint[] Ramp;
        /// <summary>碎石的顶点半径（rockShape 生成）。</summary>
        public float[] Pts;
        public float G = 1f, Drag, Bounce;
        public bool Rest;
        public float Life = 1f, Max = 1f;
        /// <summary>上一帧的竖直速度，用来判断「刚砸到地」。</summary>
        public float PrevVy;
        /// <summary>0..1 熔热：透出火色并照亮周围，用来画爆开的炽热碎石。</summary>
        public float Heat;
    }

    /// <summary>会翻滚、落地弹跳、最终停住的碎片：碎石、泥块、血滴。</summary>
    public sealed class PxBits
    {
        private readonly List<PxBit> _list = new List<PxBit>();
        private readonly Func<float, float> _ground;

        public PxBits(Func<float, float> ground = null)
        {
            _ground = ground ?? (x => float.PositiveInfinity);
        }

        public List<PxBit> List { get { return _list; } }
        public int Count { get { return _list.Count; } }

        public PxBit Add(PxBit b)
        {
            b.Max = b.Life;
            _list.Add(b);
            return b;
        }

        public void Update(float dt)
        {
            for (int i = _list.Count - 1; i >= 0; i--)
            {
                var b = _list[i];
                b.Life -= dt;
                if (b.Life <= 0f) { _list.RemoveAt(i); continue; }
                if (b.Rest) continue;
                b.VY += PxParticles.Gravity * b.G * dt;
                b.VX -= b.VX * b.Drag * dt;
                b.VY -= b.VY * b.Drag * dt;
                b.X += b.VX * dt;
                b.Y += b.VY * dt;
                b.A += b.VA * dt;
                float floor = _ground(b.X), sp = b.VY;
                if (b.G <= 0f || b.Y < floor || sp <= 0f) continue;
                b.Y = floor - 0.01f;
                if (b.Kind == PxBitKind.Drip) b.Life = 0f;
                else if (b.Bounce > 0f && sp > 70f) { b.VY = -sp * b.Bounce; b.VX *= 0.7f; b.VA *= 0.6f; }
                else { b.Rest = true; b.VX = 0f; b.VY = 0f; }
            }
        }

        public void Draw(PxPainter p)
        {
            foreach (var b in _list)
            {
                float a = Math.Min(1f, b.Life / 0.4f), ca = (float)Math.Cos(b.A), sa = (float)Math.Sin(b.A);
                if (b.Kind == PxBitKind.Shard)
                {
                    for (float d = -b.S / 2f; d <= b.S / 2f; d += 0.5f)
                        p.Dot(b.X + ca * d, b.Y + sa * d, d > b.S / 2f - 0.6f ? PxColor.White : b.Col, a);
                }
                else if (b.Kind == PxBitKind.Drip)
                {
                    p.Dot(b.X, b.Y, b.Col, a);
                    p.Dot(b.X, b.Y - 1f, b.Col, a * 0.5f);
                }
                else
                {
                    var R = b.Ramp ?? new[]
                    {
                        PxColor.Hex("#1c2030"), PxColor.Hex("#3a4a66"), PxColor.Hex("#6e86a8"),
                        PxColor.Hex("#a8c0dc"), PxColor.Hex("#e8f2ff")
                    };
                    int n = R.Length;
                    int x = (int)Math.Round(b.X), y = (int)Math.Round(b.Y), r = (int)Math.Ceiling(b.S) + 1;
                    for (int py = -r; py <= r; py++)
                        for (int px = -r; px <= r; px++)
                        {
                            float u = (px + 0.5f) * ca + (py + 0.5f) * sa, v = -(px + 0.5f) * sa + (py + 0.5f) * ca;
                            float d = Math.Abs(u) / b.S + Math.Abs(v) / (b.S * 0.62f);
                            if (d > 1.3f) continue;
                            uint c = d > 1f ? R[0] : v < 0f ? (u < 0f ? R[n - 1] : R[n - 2]) : u < 0f ? R[n - 3] : R[Math.Max(1, n - 4)];
                            p.Dot(x + px, y + py, c, a);
                        }
                }
            }
        }
    }
}
