using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// moves 分类共用件（上游 fx/moves/chain.js 的逐段移植）：把一条 move 拆成若干子特效「cue」，
    /// 每个 cue 记子特效实例、起始时刻、截止时刻、随 move 时间求值的位置；本类还集中存放本机缺失的
    /// 子特效自包含实现（聚灵法球、圣光锤击、冰矛、雪片迸发），以及 moves 专用调色板。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// </summary>
    public static class PxMovesShotLib
    {
        // ---- 上游 PAL 调色板（暗 → 亮，8 级）----

        public static uint[] FirePal()
        {
            return PxColor.Fit(new[]
            {
                PxColor.Hex("#1f0b10"), PxColor.Hex("#4a1118"), PxColor.Hex("#8c1d1c"), PxColor.Hex("#cc3a1a"),
                PxColor.Hex("#f2701f"), PxColor.Hex("#ffae35"), PxColor.Hex("#ffe27a"), PxColor.Hex("#fff8d6")
            }, 8);
        }

        public static uint[] IcePal()
        {
            return PxColor.Fit(new[]
            {
                PxColor.Hex("#0c1430"), PxColor.Hex("#162c5c"), PxColor.Hex("#1f4f94"), PxColor.Hex("#2f7fcc"),
                PxColor.Hex("#58b4ec"), PxColor.Hex("#9bdcff"), PxColor.Hex("#d8f4ff"), PxColor.White
            }, 8);
        }

        public static uint[] HolyGold()
        {
            return PxColor.Fit(new[]
            {
                PxColor.Hex("#3b1d2a"), PxColor.Hex("#7a3a2c"), PxColor.Hex("#c4652e"), PxColor.Hex("#f0a040"),
                PxColor.Hex("#ffd25e"), PxColor.Hex("#fff0a0"), PxColor.Hex("#fffbe0"), PxColor.White
            }, 8);
        }

        public static uint[] IceLancePal()
        {
            return PxColor.Fit(new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.White
            }, 8);
        }

        /// <summary>一条子特效 cue：到点创建实例，截止或播完即收起；x/y 由 move 当前时间求值。</summary>
        public sealed class PxMoveCue
        {
            public IPxEffect Inst;
            public Func<PxMoveCue, IPxEffect> Factory;
            public float T;
            public float Until = float.PositiveInfinity;
            public Func<float, float> X;
            public Func<float, float> Y;
            public bool Over;
        }

        /// <summary>在 move 时间 t 上推进所有 cue 的子特效实例。</summary>
        public static void UpdateCues(List<PxMoveCue> cues, float t, float dt, Func<PxMoveCue, IPxEffect> create)
        {
            foreach (var c in cues)
            {
                if (c.Over || t < c.T) continue;
                if (c.Inst == null)
                {
                    c.Inst = c.Factory != null ? c.Factory(c) : create(c);
                }
                else
                {
                    c.Inst.Update(dt);
                }
                if (t >= c.Until) c.Over = true;
            }
        }

        /// <summary>背层：逐个 cue 相对 move 原点定位后调子特效 DrawBack，画完恢复 move 原点。</summary>
        public static void DrawCuesBack(PxPainter p, List<PxMoveCue> cues, float t, float baseX, float baseY)
        {
            foreach (var c in cues)
            {
                if (c.Over || c.Inst == null) continue;
                float x = c.X == null ? 0f : c.X(t);
                float y = c.Y == null ? 0f : c.Y(t);
                p.Place(baseX + x, baseY + y);
                c.Inst.DrawBack(p);
                p.Place(baseX, baseY);
            }
        }

        /// <summary>前层：逐个 cue 相对 move 原点定位后调子特效 Draw，画完恢复 move 原点。</summary>
        public static void DrawCuesFront(PxPainter p, List<PxMoveCue> cues, float t, float baseX, float baseY)
        {
            foreach (var c in cues)
            {
                if (c.Over || c.Inst == null) continue;
                float x = c.X == null ? 0f : c.X(t);
                float y = c.Y == null ? 0f : c.Y(t);
                p.Place(baseX + x, baseY + y);
                c.Inst.Draw(p);
                p.Place(baseX, baseY);
            }
        }

        // ---- 本地小工具 ----

        /// <summary>两点之间的一段折线（jag 抖动幅度），返回逐点坐标。</summary>
        public static List<float[]> Jag(PxMath.Rng r, float x0, float y0, float x1, float y1, float jag, int steps)
        {
            var pts = new List<float[]> { new[] { x0, y0 } };
            for (int i = 1; i < steps; i++)
            {
                float q = i / (float)steps;
                pts.Add(new[]
                {
                    PxMath.Lerp(x0, x1, q) + r.Range(-jag, jag),
                    PxMath.Lerp(y0, y1, q) + r.Range(-jag, jag)
                });
            }
            pts.Add(new[] { x1, y1 });
            return pts;
        }

        /// <summary>折线描边：u 沿线进度取色。</summary>
        public static void PolyLine(PxPainter p, List<float[]> pts, Func<float, uint> c, Func<float, float> a = null)
        {
            for (int i = 0; i < pts.Count - 1; i++)
            {
                var a0 = pts[i]; var a1 = pts[i + 1];
                p.Line(a0[0], a0[1], a1[0], a1[1], c, a ?? (u => 1f));
            }
        }
    }

    /// <summary>
    /// 聚灵法球（上游 arcane/spell-charge.js 的移植，本机无对应 C# 类，自包含实现）：
    /// 魔素碎片旋回掌心，四环依次塌缩成一颗脉动法球，球身绕出电弧、四周星粒明灭。
    /// 循环 1.6s；调色板随招式取 fire / ice。上游此处含 actor 姿势层，本移植只画特效层。
    /// </summary>
    internal sealed class PxChargeOrb : IPxEffect
    {
        private const float D = 1.6f;
        private const float HX = 15f, HY = -22f;
        private const int Rings = 4;
        private const float Rt = 0.5f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxChargeOrb(uint[] palette = null, int seed = 5)
        {
            _c = PxColor.Fit(palette ?? PxMovesShotLib.FirePal(), 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }
        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t % D, ph = t / D;
            int S = _seed;
            // 各环落地时刻（包进循环），取距上一次落地的时间
            float since = float.MaxValue;
            for (int k = 0; k < Rings; k++)
            {
                float l = k * D / Rings + Rt;
                since = Math.Min(since, PxMath.Wrap(t - l, D));
            }
            float swell = (float)Math.Exp(-(since / 0.07f) * (since / 0.07f))
                + 0.5f * (float)Math.Exp(-(since / 0.18f) * (since / 0.18f));
            float r = 6.1f + 0.5f * (float)Math.Sin(ph * PxMath.TAU * 4f) + 1.4f * swell;
            int jit = swell > 0.4f ? ((int)Math.Floor(t * 30f) & 1) == 0 ? 1 : -1 : 0;
            float x = HX + jit, y = HY;

            // 旋回的细光迹
            PxProjectileLib.Beat(t, D, 110, S * 3 + 1, rng => rng.Range(0.2f, 0.34f), (age, life, rng, idx) =>
            {
                float a0 = rng.Range(2.8f, 5.75f), d0 = rng.Range(20f, 52f), spin = rng.Range(0.6f, 1.3f);
                float q = age / life;
                float a = a0 + spin * q * q, d = d0 * (1f - q * q) + r;
                float px = HX + (float)Math.Cos(a) * d, py = HY + (float)Math.Sin(a) * d * 0.92f;
                float a2 = a0 + spin * (q + 0.02f) * (q + 0.02f), d2 = d0 * (1f - (q + 0.02f) * (q + 0.02f)) + r;
                float qx = HX + (float)Math.Cos(a2) * d2, qy = HY + (float)Math.Sin(a2) * d2 * 0.92f;
                uint col = rng.Chance(0.55f) ? _c[6] : _c[5];
                float alpha = Math.Min(1f, q * 4f) * (1f - PxMath.Smooth(0.9f, 1f, q));
                p.Line(px, py, qx, qy, col, alpha * (1f - PxMath.Smooth(0.6f, 0.9f, q)));
            });

            // 慢一步飘进来的魔素尘粒
            PxProjectileLib.Beat(t, D, 56, S * 3 + 2, rng => rng.Range(0.4f, 0.7f), (age, life, rng, idx) =>
            {
                float a0 = rng.Range(2.6f, 5.2f), d0 = rng.Range(12f, 32f), spin = rng.Range(1f, 2.2f);
                float q = age / life;
                float a = a0 + spin * q, d = d0 * (1f - PxMath.InQuad(q)) + r;
                float px = HX + (float)Math.Cos(a) * d, py = HY + (float)Math.Sin(a) * d;
                uint col = rng.Pick(new[] { _c[5], _c[6], _c[6], PxColor.White });
                float alpha = Math.Min(1f, q * 3f) * (q > 0.9f ? (1f - q) / 0.1f : 1f);
                p.Dot(px, py, col, alpha);
                p.Glow(px, py, 2.5f, col, 0.3f * (1f - PxMath.Smooth(0.55f, 0.85f, q)));
            });

            // 塌缩到法球的四环，各带自己的倾角
            for (int k = 0; k < Rings; k++)
            {
                for (int off = -1; off <= 0; off++)
                {
                    float q = (t - k * D / Rings - off * D) / Rt;
                    if (q < 0f || q >= 1f) continue;
                    float rr = r + 1.5f + 22f * (1f - PxMath.InQuad(q));
                    float[] shape = { 1f, 0.38f, 1f, 0.42f };
                    float sy = shape[k % shape.Length], rot = shape[1 + (k % 3)];
                    int rn = (int)Math.Ceiling(rr * PxMath.TAU * 1.4);
                    float cs = (float)Math.Cos(rot), sn = (float)Math.Sin(rot);
                    uint col = q > 0.85f ? PxColor.White : q > 0.55f ? _c[6] : _c[5];
                    float alpha = Math.Min(1f, q * 3f);
                    for (int j = 0; j < rn; j++)
                    {
                        float g = j / (float)rn * PxMath.TAU;
                        float lx = (float)Math.Cos(g) * rr, ly = (float)Math.Sin(g) * rr * sy;
                        float px = x + lx * cs - ly * sn, py = y + lx * sn + ly * cs;
                        if (py > -0.5f) continue;
                        p.Dot(px, py, col, alpha);
                        if (j % 10 == 0) p.Glow(px, py, 5f, _c[5], 0.12f * alpha);
                    }
                }
            }

            DrawOrb(p, x, y, r, ph);

            // 法球外噼啪的电弧
            int f = (int)Math.Floor(t * 30f);
            var rw = new PxMath.Rng(S * 31 + f / 2);
            int n = (rw.Next() < 0.6f ? 1 : 0) + (swell > 0.3f ? 1 : 0);
            for (int i = 0; i < n; i++)
            {
                float a = rw.Range(0f, PxMath.TAU), L = rw.Range(5f, 10f) * (1f + swell * 0.4f);
                float a1 = a + rw.Range(-0.5f, 0.5f);
                float x0 = x + (float)Math.Cos(a) * (r + 0.5f), y0 = y + (float)Math.Sin(a) * (r + 0.5f);
                float x1 = x0 + (float)Math.Cos(a1) * L, y1 = Math.Min(-2f, y0 + (float)Math.Sin(a1) * L);
                var pts = PxMovesShotLib.Jag(rw, x0, y0, x1, y1, 1.4f, 4);
                PxMovesShotLib.PolyLine(p, pts, u => u < 0.6f ? PxColor.White : _c[6]);
            }

            // 四周明灭的星粒
            PxProjectileLib.Beat(t, D, 7, S * 3 + 4, 0.22f, (age, life, rng, idx) =>
            {
                float a = rng.Range(0f, PxMath.TAU), d = rng.Range(r + 5f, r + 15f);
                float k = (float)Math.Sin(age / life * Math.PI);
                PxSim.Sparkle(p, x + (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d * 0.9f,
                    1f + 2.5f * k, _c[6], _c[4], 0.4f * k);
            });
            if (since < 0.07f)
                PxSim.Sparkle(p, x, y, 4f + 6f * (1f - since / 0.07f), _c[6], _c[5], 0.5f);

            // 光：照向施法者的宽池、热核、脚下一抹
            float pulse = 0.85f + 0.15f * (float)Math.Sin(ph * PxMath.TAU * 4f) + 0.2f * swell;
            p.Glow(x, y, 46f, _c[4], 0.26f * pulse);
            p.GlowRing(x, y, r + 3f, 8f, _c[5], 0.3f * pulse);
            p.Glow(x, y, r, _c[6], 0.12f);
            p.Glow(HX, -1f, 22f, _c[5], 0.16f * pulse);
        }

        private void DrawOrb(PxPainter p, float x, float y, float rad, float ph)
        {
            // 绕球颤动的光刺
            for (int i = 0; i < 8; i++)
            {
                float a = i / 8f * PxMath.TAU + ph * (PxMath.TAU / 8f) * 3f;
                float l = (1.5f + 4.5f * Math.Abs(PxMath.Pnoise(ph * 3f, 3, i * 7 + 1))) * (i % 2 != 0 ? 0.7f : 1f);
                float x0 = x + (float)Math.Cos(a) * (rad + 1.2f), y0 = y + (float)Math.Sin(a) * (rad + 1.2f);
                p.Line(x0, y0, x0 + (float)Math.Cos(a) * l, y0 + (float)Math.Sin(a) * l,
                    u => u < 0.4f ? _c[6] : i % 2 != 0 ? _c[4] : _c[5],
                    u => u < 0.6f ? 1f : 1.6f - u);
            }
            // 球身：紫边、亮面、白心
            p.Circle(x, y, rad + 1.3f, _c[4]);
            p.Circle(x, y, rad + 0.3f, _c[5]);
            p.Circle(x - rad * 0.12f, y - rad * 0.12f, rad * 0.8f, _c[6]);
            p.Circle(x, y, rad * 0.5f, PxColor.White);
            // 由心穿出的细电弧
            var rnd = new PxMath.Rng((int)Math.Floor(_t * 15f) * 77);
            for (int i = 0; i < 3; i++)
            {
                float a = rnd.Range(0f, PxMath.TAU);
                var pts = PxMovesShotLib.Jag(rnd,
                    x + (float)Math.Cos(a) * rad * 0.4f, y + (float)Math.Sin(a) * rad * 0.4f,
                    x + (float)Math.Cos(a + rnd.Range(-0.6f, 0.6f)) * (rad + 0.6f),
                    y + (float)Math.Sin(a + rnd.Range(-0.6f, 0.6f)) * (rad + 0.6f), 0.45f, 3);
                PxMovesShotLib.PolyLine(p, pts, u => u < 0.6f ? PxColor.White : _c[6]);
            }
            p.Px(x - rad * 0.5f, y - rad * 0.62f, PxColor.White);
        }
    }

    /// <summary>圣光锤击（上游 holy/smite.js 的移植，本机无对应 C# 类，自包含实现）：
    /// 地上先亮一道标记，光锤自天而落砸下——白闪、贴地冲击波、石屑飞迸、地面裂纹由热转凉。
    /// 一次性 2.8s。上游此处含 actor 姿势层，本移植只画特效层。</summary>
    internal sealed class PxSmiteCue : IPxEffect
    {
        private const float Top = -148f, Sy = 0.38f, Mark = 0.42f, Hit = 0.54f, Len = 44f;

        private sealed class Crack
        {
            public List<float[]> Pts;
            public List<float[]> Fork;
            public float L;
            public float Cool;
        }

        private readonly uint[] _c;
        private readonly uint[] _st;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _chips;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Crack> _cracks = new List<Crack>();
        private float _t;
        private bool _hit;

        public PxSmiteCue(int seed = 9)
        {
            _c = PxMovesShotLib.HolyGold();
            _r = new PxMath.Rng(seed);
            uint s0 = PxColor.Hex("#5a5066");
            _st = new[]
            {
                PxColor.Scale(s0, 0.5f), PxColor.Scale(s0, 0.75f), s0,
                PxColor.Mix(PxColor.Scale(s0, 1.4f), PxColor.White, 0.1f)
            };
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _c[6], _c[5], _c[3] });
            _chips = new PxBits(x => 0f);
            MakeCracks();
        }

        private static float InOutCubic(float t)
        {
            return t < 0.5f ? 4f * t * t * t : 1f - (float)Math.Pow(-2f * t + 2f, 3f) / 2f;
        }

        private static List<float[]> Bolt(PxMath.Rng r, float x0, float y0, float x1, float y1, float jag, int depth)
        {
            var pts = new List<float[]> { new[] { x0, y0 } };
            for (int d = 0; d < depth; d++)
            {
                var next = new List<float[]> { pts[0] };
                for (int i = 0; i < pts.Count - 1; i++)
                {
                    var a = pts[i]; var b = pts[i + 1];
                    float mx = (a[0] + b[0]) / 2f, my = (a[1] + b[1]) / 2f;
                    next.Add(new[] { mx + r.Range(-jag, jag), my + r.Range(-jag, jag) });
                    next.Add(b);
                }
                pts = next;
            }
            return pts;
        }

        private void MakeCracks()
        {
            for (int i = 0; i < 7; i++)
            {
                float a = 0.12f + i / 6f * (float)(Math.PI - 0.24f) + _r.Range(-0.12f, 0.12f);
                float L = _r.Range(30f, 54f) * (Math.Abs(Math.Sin(a)) > 0.7 ? 0.6f : 1f);
                var raw = Bolt(_r, 0, 0, (float)Math.Cos(a) * L, (float)Math.Sin(a) * L, 0.28f, 4);
                var pts = new List<float[]>();
                foreach (var q in raw) pts.Add(new[] { q[0], q[1] * Sy });
                List<float[]> fork = null;
                if (pts.Count > 6)
                {
                    var mid = pts[pts.Count / 2];
                    var fr = Bolt(_r, mid[0], mid[1],
                        mid[0] + (float)Math.Cos(a + _r.Sign() * 0.7f) * L * 0.35f,
                        mid[1] + (float)Math.Sin(a + _r.Sign() * 0.7f) * L * 0.35f * Sy, 0.3f, 3);
                    fork = new List<float[]>();
                    foreach (var q in fr) fork.Add(new[] { q[0], q[1] * Sy });
                }
                _cracks.Add(new Crack { Pts = pts, Fork = fork, L = L, Cool = _r.Range(1.6f, 2.1f) });
            }
        }

        private float TipY(float tt)
        {
            return PxMath.Lerp(Top - 6f, 0f, PxMath.InCubic(PxMath.Seg(tt, Mark, Hit)));
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            if (t < Mark && _r.Chance(0.25f))
                _ps.Spawn(PxKind.Star, _r.Range(-10f, 10f), -_r.Range(0f, 18f), 0f, -_r.Range(4f, 12f),
                    _r.Range(0.2f, 0.4f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.5f, 1.2f));
            if (t > Mark && t < Hit && TipY(t) > Top + 50f && _r.Chance(0.6f))
                _ps.Spawn(PxKind.Mote, _r.Sign() * _r.Range(4f, 7f), TipY(t) - _r.Range(4f, 30f),
                    _r.Range(-20f, 20f), -_r.Range(10f, 40f), _r.Range(0.15f, 0.3f), _c[6], 0.7f);

            if (!_hit && t >= Hit)
            {
                _hit = true;
                _lights.Add(0f, -24f, 92f, _c[5], 1f, 0.6f);
                _lights.Add(0f, -8f, 40f, PxColor.White, 0.9f, 0.12f);
                for (int i = 0; i < 60; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.25f, 1.25f), sp = _r.Range(110f, 280f);
                    _ps.Spawn(PxKind.Spark, _r.Range(-3f, 3f), -2f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.25f, 0.75f));
                }
                for (int i = 0; i < 16; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1f, 1f), sp = _r.Range(60f, 160f);
                    _ps.Spawn(PxKind.Star, _r.Range(-4f, 4f), -4f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.4f, 0.9f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.8f, 2.4f));
                }
                for (int i = 0; i < 14; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.2f, 1.2f), sp = _r.Range(90f, 230f);
                    _chips.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk, X = _r.Range(-5f, 5f), Y = -2f,
                        VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp,
                        G = 1f, Drag = 0.4f, Bounce = 0.35f, Life = _r.Range(1.2f, 1.8f),
                        A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-14f, 14f), S = _r.Int(1, 3),
                        Ramp = new[] { _st[0], _st[1], _st[2], _st[3], PxColor.White }
                    });
                }
                for (int i = 0; i < 34; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1f, 1f), sp = _r.Range(60f, 220f);
                    _ps.Spawn(PxKind.Grit, _r.Range(-4f, 4f), -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.9f, 1.5f), _r.Pick(new[] { _st[1], _st[2], _st[2], _st[3] }), _r.Chance(0.4f) ? 2f : 1f);
                }
                for (int i = 0; i < 9; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Smoke, s * _r.Range(2f, 10f), -_r.Range(1f, 4f),
                        s * _r.Range(50f, 130f), -_r.Range(2f, 12f), _r.Range(0.7f, 1.2f),
                        PxColor.Mix(_st[2], _c[4], 0.18f), _r.Range(3.5f, 6f), _r.Range(0f, 0.06f), PxFlag.Big);
                }
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Smoke, _r.Range(-4f, 4f), -_r.Range(2f, 8f), _r.Range(-8f, 8f),
                        -_r.Range(20f, 45f), _r.Range(1.2f, 1.8f), PxColor.Mix(_st[2], _c[5], 0.25f),
                        _r.Range(4f, 6f), _r.Range(0.05f, 0.3f));
            }
            if (t > Hit && t < Hit + 1.3f && _r.Chance(0.5f))
            {
                Crack c = _r.Pick(_cracks.ToArray());
                var q = _r.Pick(c.Pts.ToArray());
                if (_r.Chance(0.75f))
                    _ps.Spawn(PxKind.Ember, q[0], q[1] - 1f, _r.Range(-8f, 8f), -_r.Range(15f, 35f),
                        _r.Range(0.5f, 0.9f), _c[5]);
                else
                    _ps.Spawn(PxKind.Star, q[0], q[1] - 2f, 0f, -_r.Range(4f, 12f), _r.Range(0.3f, 0.6f),
                        _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.8f, 1.8f));
            }
            _chips.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            DrawCracks(p);
            _ps.Draw(p, "back");
            float k = PxMath.Seg(_t, Hit, Hit + 0.42f);
            if (_t >= Hit && k < 1f)
                PxSim.Band(p, 0f, 0f, 6f + 84f * PxMath.OutCubic(k), Sy * 0.8f, Math.Max(1f, 5f * (1f - k)),
                    1.15f - k, new[] { _c[3], _c[4], _c[5], _c[6], _c[7] }, g => Math.Sin(g) < 0f, k < 0.12f);
        }

        public void Draw(PxPainter p)
        {
            DrawMark(p);
            DrawHammer(p);
            // 锤影残光：一道从天落到标记的细线，渐细
            float ai = PxMath.Seg(_t, Hit + 0.04f, Hit + 0.55f);
            if (_t > Hit + 0.04f && ai < 1f)
            {
                float w = 1f + 4f * (float)Math.Pow(1f - ai, 2f);
                PxArt.Beam(p, 0f, Top + 4f, 0f, -4f, w,
                    (u, v) => v < 0.5f ? PxColor.White : _c[5],
                    (u, v) => (0.3f + 0.7f * u) * (1f - ai * 0.5f));
                p.GlowLine(0f, Top + 16f, 0f, -6f, 10f, _c[5], 0.4f * (1f - ai));
            }
            float k = PxMath.Seg(_t, Hit, Hit + 0.42f);
            if (_t >= Hit && k < 1f)
                PxSim.Band(p, 0f, 0f, 6f + 84f * PxMath.OutCubic(k), Sy * 0.8f, Math.Max(1f, 5f * (1f - k)),
                    1.15f - k, new[] { _c[3], _c[4], _c[5], _c[6], _c[7] }, g => Math.Sin(g) >= 0f, k < 0.12f);
            // 空气冲击波：一顶光罩掀过命中点
            float d = PxMath.Seg(_t, Hit, Hit + 0.28f);
            if (_t >= Hit && d < 1f)
            {
                float r = 8f + 40f * PxMath.OutCubic(d);
                PxArt.Arc(p, 0f, 0f, r, Math.Max(1f, 3f * (1f - d)), (float)Math.PI, PxMath.TAU,
                    (u, v) => d < 0.2f || v > 0.6f ? PxColor.White : _c[5], (u, v) => 1.1f - d);
                for (float g = (float)Math.PI * 1.1f; g < PxMath.TAU - 0.2f; g += 0.5f)
                    p.Glow((float)Math.Cos(g) * r, (float)Math.Sin(g) * r, 8f, _c[5], 0.3f * (1f - d));
            }
            // 白闪英雄帧
            if (_t >= Hit && _t < Hit + 0.07f)
            {
                p.Circle(0f, -6f, 16f, PxColor.White);
                p.Circle(0f, -6f, 19f, _c[6], 0.6f);
            }
            _chips.Draw(p);
            _ps.Draw(p, "front");
            if (_t >= Hit && _t < Hit + 0.25f)
                PxSim.Sparkle(p, 0f, -8f, 16f * (1f - (_t - Hit) / 0.25f), PxColor.White, _c[5], 0.7f);
            _lights.Draw(p);
        }

        private void DrawMark(PxPainter p)
        {
            if (_t >= Hit) return;
            float u = PxMath.Seg(_t, 0f, Mark), k = PxMath.Smooth(0f, 0.08f, _t), spin = _t * 3f;
            float rr = PxMath.Lerp(26f, 8f, InOutCubic(u));
            Oval(p, 0f, 0f, rr, rr * Sy, g => (float)Math.Sin(g * 4f + spin) > 0f ? PxColor.White : _c[5],
                k * (0.65f + 0.35f * (float)Math.Sin(_t * 40f)));
            Oval(p, 0f, 1f, rr, rr * Sy, _c[3], k * 0.6f, g => Math.Sin(g) > 0f);
            float L = (3f + 8f * PxMath.OutBack(PxMath.Clamp(_t / 0.2f), 2f)) * (Mark < _t ? 1f + 0.6f * PxMath.Seg(_t, Mark, Hit) : 1f);
            for (int i = 0; i < 4; i++)
            {
                float a = spin * 0.3f + i * (float)Math.PI / 2f, len = i % 2 != 0 ? L * 0.6f : L;
                p.Line(0f, -2f, (float)Math.Cos(a) * len, -2f + (float)Math.Sin(a) * len,
                    v => v < 0.4f ? PxColor.White : _c[5], v => 1.2f - v);
            }
            p.Px(0f, -2f, PxColor.White);
            p.Glow(0f, -2f, 14f + 10f * u, _c[5], 0.5f * k);
            p.GlowLine(0f, Top + 6f, 0f, -2f, 5f, _c[4], 0.12f * u);
        }

        private void DrawHammer(PxPainter p)
        {
            if (_t < Mark || _t >= Hit + 0.06f) return;
            float y1 = _t >= Hit ? 0f : TipY(_t);
            float y0 = Math.Max(Top + 5f, y1 - Len * (_t >= Hit ? 1f - (_t - Hit) / 0.06f : 1f));
            bool white = _t >= Hit;
            if (y1 < Top + 12f) return;
            var dl = new[,] { { -5f, 0.6f }, { -2f, 0.9f }, { 2f, 0.8f }, { 5f, 0.5f } };
            for (int i = 0; i < 4; i++)
            {
                float dx = dl[i, 0], k = dl[i, 1];
                p.Line(dx, Math.Max(Top, y0 - 70f), dx, y0, u => u > 0.7f ? _c[6] : _c[4], u => u * k);
            }
            PxArt.Beam(p, 0f, y0, 0f, y1 - 3f, 9f,
                (u, v) => white || v < 0.35f ? PxColor.White : v < 0.7f ? _c[6] : _c[5], (u, v) => 1f);
            PxArt.Beam(p, 0f, y1 - 6f, 0f, y1 - 1f, 13f,
                (u, v) => v < 0.6f || white ? PxColor.White : _c[6], (u, v) => 1f);
            p.GlowLine(0f, y0 + 10f, 0f, y1, 16f, _c[5], 0.6f);
            p.Glow(0f, y1 - 4f, Math.Min(22f, y1 - Top - 6f), PxColor.White, 0.5f);
        }

        private void DrawCracks(PxPainter p)
        {
            if (_t < Hit) return;
            float grow = PxMath.OutCubic(PxMath.Seg(_t, Hit, Hit + 0.1f));
            foreach (var c in _cracks)
            {
                DrawPath(p, c, c.Pts, c.Pts);
                if (c.Fork != null) DrawPath(p, c, c.Fork, c.Pts);
            }
            float h = PxMath.Clamp(1f - (_t - Hit) / 1.6f);
            if (h > 0f)
            {
                Oval(p, 0f, 0f, 5f, 1.6f, h > 0.6f ? PxColor.White : h > 0.3f ? _c[5] : _c[3], Math.Min(1f, h * 3f));
                p.Glow(0f, 0f, 18f, _c[4], 0.45f * h);
            }
        }

        private void DrawPath(PxPainter p, Crack c, List<float[]> path, List<float[]> main)
        {
            float grow = PxMath.OutCubic(PxMath.Seg(_t, Hit, Hit + 0.1f));
            int n = Math.Max(1, (int)Math.Round((path.Count - 1) * grow));
            n = Math.Min(n, path.Count - 1);
            for (int i = 0; i < n; i++)
            {
                var a = path[i]; var b = path[i + 1];
                float d = (float)Math.Sqrt(a[0] * a[0] + (a[1] / Sy) * (a[1] / Sy)) / c.L;
                float heat = PxMath.Clamp(1f - (_t - Hit) / c.Cool - d * 0.5f);
                if (heat <= 0f) continue;
                uint col = heat > 0.85f ? PxColor.White : heat > 0.65f ? _c[6] : heat > 0.45f ? _c[5]
                    : heat > 0.3f ? _c[4] : heat > 0.18f ? _c[3] : _c[2];
                p.Line(a[0], a[1], b[0], b[1], col, heat < 0.12f ? heat / 0.12f : 1f);
                if (d < 0.45f && ReferenceEquals(path, main))
                    p.Line(a[0], a[1] + 1f, b[0], b[1] + 1f, heat > 0.5f ? _c[4] : _c[2],
                        heat < 0.12f ? heat / 0.12f : 1f);
                if (i % 2 == 0) p.Glow(a[0], a[1], 10f, _c[4], 0.45f * heat);
            }
        }

        private static void Oval(PxPainter p, float cx, float cy, float rx, float ry, uint c, float a,
            Func<float, bool> keep = null)
        {
            Oval(p, cx, cy, rx, ry, g => c, a, keep);
        }

        private static void Oval(PxPainter p, float cx, float cy, float rx, float ry, Func<float, uint> c, float a,
            Func<float, bool> keep = null)
        {
            if (rx < 0.5f) return;
            int n = (int)Math.Ceiling(Math.Max(rx, ry) * PxMath.TAU * 1.5f) + 6;
            for (int j = 0; j < n; j++)
            {
                float g = j / (float)n * PxMath.TAU;
                if (keep != null && !keep(g)) continue;
                p.Dot(cx + (float)Math.Cos(g) * rx, cy + (float)Math.Sin(g) * ry, c(g), a);
            }
        }
    }

    /// <summary>冰矛（上游 ice/ice-lance.js 的移植，本机无 ice 分类，自包含实现）：
    /// 一根冰矛带霜雾与冰晶尾迹斜飞，三圈冰环箍住矛尾，尾羽三片冰晶。循环 0.8s。</summary>
    internal sealed class PxIceLanceCue : IPxEffect
    {
        private const float D = 0.8f, L = 40f, T = 16f, H = 3.5f;

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private float _t;

        public PxIceLanceCue(int seed = 13)
        {
            _c = PxMovesShotLib.IceLancePal();
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _c[6], _c[5], _c[3] });
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            PxProjectileLib.Beat(t, D, 14, _seed, rng => rng.Range(0.35f, 0.55f), (age, life, rng, idx) =>
            {
                _ps.Spawn(PxKind.Mote, -L + rng.Range(0f, 10f), rng.Range(-H * 2f, H * 2f),
                    rng.Range(-12f, 4f), rng.Range(-22f, -4f), life,
                    rng.Pick(new[] { _c[5], _c[6], PxColor.White }), rng.Range(0.7f, 1f));
            });
            PxProjectileLib.Beat(t, D, 9, _seed + 1, rng => rng.Range(0.3f, 0.5f), (age, life, rng, idx) =>
            {
                _ps.Spawn(PxKind.Star, -L + rng.Range(0f, 8f), rng.Range(-H * 1.5f, H * 1.5f),
                    rng.Range(-20f, 0f), rng.Range(-14f, 14f), life,
                    rng.Chance(0.5f) ? PxColor.White : _c[6], rng.Range(0.5f, 1.2f));
            });
            PxProjectileLib.Beat(t, D, 12, _seed + 2, rng => rng.Range(0.16f, 0.26f), (age, life, rng, idx) =>
            {
                _ps.Spawn(PxKind.Streak, -L - rng.Range(20f, 90f), rng.Range(-H * 3f, H * 3f),
                    rng.Range(-160f, -110f), rng.Range(-10f, 10f), life, _c[3], 0.5f);
            });
            _ps.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            // 尾迹霜雾：拖在矛身后的扭结光带
            p.Shade(-L - 100f, -H * 2f - 6f, -12f, H * 2f + 6f, (x, y, o) =>
            {
                if (x > -L + 12f && y > -1.2f && y < 1.2f) return;
                float g = x + L - 12f, ry = H * (float)Math.Sin(g / T);
                if (Math.Abs(ry) < 1e-4f) ry = 0.1f;
                float v = Math.Abs(y) / ry, lx = x + 100f, vx = PxMath.Clamp(lx / 360f);
                bool edge = v > 0.7f;
                float alpha = (edge ? 0.45f : 0.28f) * (1f - PxMath.InCubic(vx)) * 0.5f;
                o.C = edge ? _c[4] : _c[3];
                o.A = alpha;
            });
            p.GlowLine(-L, 0f, 2f, 0f, 8f, _c[4], 0.35f);

            // 三圈冰环箍住矛尾
            var ringShape = new[] { 1f, 0.38f, 1f, 0.42f };
            for (int k = 0; k < 3; k++)
            {
                float rr = 5.5f - k * 1.2f, sy = ringShape[k], rot = ringShape[1 + k];
                int n = (int)Math.Ceiling(rr * PxMath.TAU * 1.4);
                float cs = (float)Math.Cos(rot), sn = (float)Math.Sin(rot);
                uint col = k == 0 ? PxColor.White : k == 1 ? _c[6] : _c[5];
                for (int j = 0; j < n; j++)
                {
                    float g = j / (float)n * PxMath.TAU;
                    float lx = (float)Math.Cos(g) * rr, ly = (float)Math.Sin(g) * rr * sy;
                    p.Dot(-L - 8f + lx * cs - ly * sn, lx * sn + ly * cs, col, 0.9f);
                }
            }

            // 矛尾三片冰晶尾羽
            for (int k = -1; k <= 1; k++)
            {
                float a = k * 0.7f;
                p.Line(-L, 0f, -L - 8f, k * 4f,
                    u => u < 0.5f ? _c[6] : _c[4], u => 1.2f - u);
            }

            // 矛身：冰棱渐变，暗面压冷蓝，裂纹随帧闪烁
            p.Shade(-L, -H, 2f, H, (x, y, o) =>
            {
                float g = -x / L, v = Math.Abs(y) / H;
                bool px = v < 0.5f, core = v < 0.3f, edge = v > 0.8f;
                uint c = edge ? _c[2] : core ? _c[7] : px ? _c[5] : _c[4];
                if (y < 0.75f) c = PxColor.Mix(c, _c[3], 0.5f);
                o.C = c;
                o.A = 1f;
            });
            var crng = new PxMath.Rng((int)Math.Floor(t * 30f) * 77);
            for (int i = 0; i < 3; i++)
                p.Dot(-L + crng.Range(2f, L * 0.6f), crng.Range(-H * 0.5f, H * 0.5f),
                    crng.Chance(0.5f) ? PxColor.White : _c[6], 0.8f);

            p.Glow(0f, 0f, 18f, _c[4], 0.35f);
            p.Glow(0f, 0f, 6f, _c[6], 0.2f);
            _ps.Draw(p);
        }
    }

    /// <summary>雪片迸发（上游 ice/snowflake-burst.js 的移植，本机无 ice 分类，自包含实现）：
    /// 命中点先聚成一团雪光，炸开后九片六瓣雪片散飞、落地后轻颤。一次性 3.2s。</summary>
    internal sealed class PxSnowBurst : IPxEffect
    {
        private sealed class Flake
        {
            public float X, Y, Vx, Vy, R, Rot, RotV, W0, W1, Life, Age, Ph, Tw, Tw0;
            public bool Rest, Popped;
            public int Seed;
        }

        private const float Pop = 0.16f, Cy = -48f;

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Flake> _flakes = new List<Flake>();
        private float _t;
        private bool _popped;

        public PxSnowBurst(int count = 9, int seed = 8)
        {
            _c = PxMovesShotLib.IcePal();
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _c[6], _c[5], _c[3] });
            for (int i = 0; i < count; i++)
                _flakes.Add(MakeFlake());
        }

        private Flake MakeFlake()
        {
            var f = new Flake
            {
                Seed = _seed * 31 + _flakes.Count * 13,
                W0 = _r.Range(1.2f, 2.6f),
                W1 = _r.Range(0.4f, 0.8f),
                Ph = _r.Range(0f, PxMath.TAU),
                Tw0 = _r.Range(2.5f, 5f),
                Life = _r.Range(1.8f, 2.6f),
                Rest = false, Popped = false,
                R = _r.Range(1.4f, 2.6f),
                Rot = _r.Range(0f, PxMath.TAU),
                RotV = _r.Range(-1.6f, 1.6f),
                Age = 0f
            };
            return f;
        }

        private void PopFlake(Flake f)
        {
            f.Popped = true;
            f.X = 0f;
            f.Y = Cy;
            f.Vx = _r.Range(-36f, 36f);
            f.Vy = _r.Range(-60f, -18f);
            f.Tw = 0.7f;
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            if (!_popped)
            {
                if (t < Pop)
                {
                    if (_r.Chance(0.7f))
                        _ps.Spawn(PxKind.Streak, _r.Range(-10f, 10f), -_r.Range(0f, 18f),
                            0f, -_r.Range(4f, 12f), _r.Range(0.15f, 0.3f), _c[5], 1f);
                }
                else
                {
                    _popped = true;
                    _lights.Add(0f, Cy, 70f, _c[5], 0.9f, 0.5f);
                    _lights.Add(0f, Cy, 26f, PxColor.White, 0.8f, 0.1f);
                    for (int i = 0; i < 9; i++)
                    {
                        float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(30f, 80f);
                        _ps.Spawn(PxKind.Mote, 0f, Cy, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                            _r.Range(0.3f, 0.6f), _r.Pick(new[] { _c[5], _c[6], PxColor.White }), 0.9f);
                    }
                    for (int i = 0; i < 18; i++)
                    {
                        float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(60f, 140f);
                        _ps.Spawn(PxKind.Star, 0f, Cy, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                            _r.Range(0.3f, 0.7f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.8f, 2f));
                    }
                    foreach (var f in _flakes) PopFlake(f);
                }
            }
            else
            {
                foreach (var f in _flakes)
                {
                    f.Age += dt;
                    if (!f.Rest)
                    {
                        f.Vy = _r.Range(-24f, -12f);
                        f.Vx *= 0.96f;
                        f.X += f.Vx * dt;
                        f.Y += f.Vy * dt;
                        f.Rot += f.RotV * dt;
                        if (f.Y >= 0f)
                        {
                            f.Rest = true;
                            f.Y = 0f;
                            f.Vy = 0f;
                            f.Vx = 0f;
                        }
                    }
                    else
                    {
                        f.Life -= dt;
                        f.Rot += (float)Math.Sin(f.Age * f.Tw0 + f.Ph) * 0.4f * dt;
                    }
                    if (f.Age > f.Life) f.Popped = false;
                }
                if (_r.Chance(0.35f))
                {
                    var f = _r.Pick(_flakes.ToArray());
                    if (f != null && f.Popped)
                        _ps.Spawn(PxKind.Streak, f.X, f.Y, _r.Range(-8f, 8f), -_r.Range(4f, 14f),
                            _r.Range(0.2f, 0.4f), _c[5], 0.7f);
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            if (!_popped)
            {
                // 聚光中的小雪片
                foreach (var f in _flakes)
                    DrawFlake(p, f, 0f, Cy, f.R * 0.6f, f.Ph, 0.5f);
                p.Glow(0f, Cy, 14f, _c[5], 0.4f);
            }
            else
            {
                float q = _t - Pop;
                if (q < 0.18f)
                {
                    p.Circle(0f, Cy, 8f * (1f - q / 0.18f) + 1f, PxColor.White);
                    PxSim.Flare(p, 0f, Cy, 26f * (float)Math.Pow(1f - q / 0.18f, 1.2), 1f - q / 0.18f, _c);
                    PxArt.Ring(p, 0f, Cy, 4f + 18f * PxMath.OutCubic(q / 0.18f),
                        Math.Max(1f, 2.5f * (1f - q / 0.18f)), q < 0.3f ? _c[6] : _c[5], Math.Min(1f, (1f - q / 0.18f) * 1.5f));
                    p.Glow(0f, Cy, 24f, _c[5], 0.5f * (1f - q / 0.18f));
                }
                foreach (var f in _flakes)
                {
                    if (!f.Popped) continue;
                    float tw = f.Tw * (f.Rest ? 0.6f + 0.4f * (float)Math.Sin(f.Age * f.Tw0 + f.Ph) : 1f);
                    DrawFlake(p, f, f.X, f.Y, f.R, f.Rot, tw);
                }
            }
            _ps.Draw(p);
            _lights.Draw(p);
        }

        private void DrawFlake(PxPainter p, Flake f, float x, float y, float r, float rot, float tw)
        {
            var design = new PxMath.Rng(f.Seed);
            int arms = design.Int(4, 7);
            for (int i = 0; i < arms; i++)
            {
                float a = i / (float)arms * PxMath.TAU + rot;
                float lx = (float)Math.Cos(a), ly = (float)Math.Sin(a);
                float len = r * f.W0;
                p.Line(x, y, x + lx * len, y + ly * len, v => v < 0.4f ? PxColor.White : _c[4], v => tw);
                float fork = r * f.W1;
                for (int s = -1; s <= 1; s += 2)
                {
                    float ba = a + s * 0.6f;
                    p.Line(x + lx * len * 0.55f, y + ly * len * 0.55f,
                        x + lx * len * 0.55f + (float)Math.Cos(ba) * fork,
                        y + ly * len * 0.55f + (float)Math.Sin(ba) * fork, _c[5], tw * 0.8f);
                }
            }
            p.Px(x, y, PxColor.White);
        }
    }
}
