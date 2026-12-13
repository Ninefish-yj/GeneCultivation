using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天罚（上游 holy/smite）：地面一记光记，随后光锤如锤砸落——白闪、贴地冲击环、碎石飞溅，裂纹发光再冷却。
    /// 224×176、原点 (112,148)、时长 2.8s 一次性、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSmite : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("smite", "天罚", 224, 176, 112, 148, 2.8f, 30, "ground");

        private const float Top = -148f;
        private const float Sy = 0.38f;
        private const float Mark = 0.42f;
        private const float Hit = 0.54f;
        private const float Len = 44f;

        private static readonly uint Outline = PxColor.Hex("#1a1422");

        private sealed class Crack
        {
            public List<(float X, float Y)> Pts;
            public List<(float X, float Y)> Fork;
            public float L, Cool;
        }

        private readonly uint[] _c;
        private readonly uint[] _st;
        private readonly uint _dust;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _chips;
        private readonly PxLights _lights;
        private readonly List<Crack> _cracks = new List<Crack>();
        private float _t;
        private bool _hit;

        public PxSmite(uint[] palette = null, string stone = "#5a5066", int seed = 9)
        {
            _c = PxColor.Fit(palette ?? PxHolyLib.Gold, 8);
            uint s0 = PxColor.Hex(stone);
            _st = new[]
            {
                PxColor.Scale(s0, 0.5f), PxColor.Scale(s0, 0.75f), s0,
                PxColor.Mix(PxColor.Scale(s0, 1.4f), PxColor.White, 0.1f)
            };
            _dust = PxColor.Mix(s0, PxColor.Hex("#8a8094"), 0.4f);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _c[6], _c[5], _c[3] });
            _chips = new PxBits(x => 0f);
            _lights = new PxLights();

            for (int i = 0; i < 7; i++)
            {
                float a = 0.12f + (i / 6f) * (float)(Math.PI - 0.24) + _r.Range(-0.12f, 0.12f);
                float L = _r.Range(30f, 54f) * (Math.Abs((float)Math.Sin(a)) > 0.7f ? 0.6f : 1f);
                var pts = Bolt(0f, 0f, (float)Math.Cos(a) * L, (float)Math.Sin(a) * L, 0.28f, 4);
                var fork = pts.Count > 6 ? Bolt(pts[pts.Count / 2].X, pts[pts.Count / 2].Y,
                    pts[pts.Count / 2].X + (float)Math.Cos(a + _r.Sign() * 0.7f) * L * 0.35f,
                    pts[pts.Count / 2].Y + (float)Math.Sin(a + _r.Sign() * 0.7f) * L * 0.35f * Sy, 0.3f, 3) : null;
                _cracks.Add(new Crack { Pts = pts, Fork = fork, L = L, Cool = _r.Range(1.6f, 2.1f) });
            }
        }

        // 折线路径（上游 shapes.js bolt）：每深度把每段中点沿法向推偏
        private List<(float X, float Y)> Bolt(float x0, float y0, float x1, float y1, float jag, int depth)
        {
            var pts = new List<(float, float)> { (x0, y0), (x1, y1) };
            for (int d = 0; d < depth; d++)
            {
                var next = new List<(float, float)> { pts[0] };
                for (int i = 1; i < pts.Count; i++)
                {
                    float ax = pts[i - 1].Item1, ay = pts[i - 1].Item2;
                    float bx = pts[i].Item1, by = pts[i].Item2;
                    float dx = bx - ax, dy = by - ay, L = (float)Math.Sqrt(dx * dx + dy * dy);
                    float off = (_r.Next() * 2f - 1f) * jag * L;
                    float l = L == 0f ? 1f : L;
                    next.Add(((ax + bx) / 2f + (-dy / l) * off, (ay + by) / 2f + (dx / l) * off));
                    next.Add(pts[i]);
                }
                pts = next;
            }
            return pts;
        }

        private void Chip(PxPainter p, PxBit b)
        {
            float r = 0.6f + b.S * 0.7f, fade = Math.Min(1f, b.Life / 0.5f);
            float lx = (float)Math.Cos(b.A) * r * 0.4f, ly = (float)Math.Sin(b.A) * r * 0.4f;
            p.Shade(b.X - r - 1f, b.Y - r - 1f, b.X + r + 1f, b.Y + r + 1f, (x, y, o) =>
            {
                float dx = x - b.X, dy = y - b.Y;
                float d = (float)Math.Sqrt(dx * dx * 1.2f + dy * dy);
                if (d > r + 0.9f) return;
                float lit = dx * lx + dy * ly;
                o.C = d > r ? Outline : lit < -0.3f ? _st[3] : lit > 0.5f ? _st[1] : _st[2];
                o.A = fade;
            });
        }

        private float TipY(float tt)
        {
            return PxMath.Lerp(Top - 6f, 0f, PxMath.InCubic(PxMath.Seg(tt, Mark, Hit)));
        }

        // 光锤：越来越快落下的钝重闪电
        private void Hammer(PxPainter p)
        {
            if (_t < Mark || _t >= Hit + 0.06f) return;
            float y1 = _t >= Hit ? 0f : TipY(_t);
            float y0 = Math.Max(Top + 5f, y1 - Len * (_t >= Hit ? 1f - (_t - Hit) / 0.06f : 1f));
            bool white = _t >= Hit;
            if (y1 < Top + 12f) return;
            var speed = new[] { (-5f, 0.6f), (-2f, 0.9f), (2f, 0.8f), (5f, 0.5f) };
            foreach (var sd in speed)
            {
                float dx = sd.Item1, k = sd.Item2;
                if (y0 > Top + 2f)
                    p.Line(dx, Math.Max(Top, y0 - 70f), dx, y0, u => u > 0.7f ? _c[6] : _c[4], u => u * k);
            }
            if (y1 - 3f > y0)
                PxArt.Beam(p, 0f, y0, 0f, y1 - 3f, 9f, (u, v) => white || v < 0.35f ? PxColor.White : v < 0.7f ? _c[6] : _c[5], (u, v) => 1f);
            // 锤头：更宽、白热
            PxArt.Beam(p, 0f, y1 - 6f, 0f, y1 - 1f, 13f, (u, v) => v < 0.6f || white ? PxColor.White : _c[6], (u, v) => 1f);
            p.GlowLine(0f, y0 + 10f, 0f, y1, 16f, _c[5], 0.6f);
            p.Glow(0f, y1 - 4f, Math.Min(22f, y1 - Top - 6f), PxColor.White, 0.5f);
        }

        private void DrawCrack(PxPainter p)
        {
            if (_t < Hit) return;
            float grow = PxMath.OutCubic(PxMath.Seg(_t, Hit, Hit + 0.1f));
            foreach (var c in _cracks)
            {
                var paths = c.Fork != null ? new[] { c.Pts, c.Fork } : new[] { c.Pts };
                foreach (var path in paths)
                {
                    int n = Math.Max(1, (int)Math.Round((path.Count - 1) * grow));
                    for (int i = 0; i < n; i++)
                    {
                        var p0 = path[i]; var p1 = path[i + 1];
                        float d = (float)Math.Sqrt(p0.X * p0.X + (p0.Y / Sy) * (p0.Y / Sy)) / c.L;
                        float heat = PxMath.Clamp(1f - (_t - Hit) / c.Cool - d * 0.5f);
                        if (heat <= 0f) continue;
                        uint col = heat > 0.85f ? PxColor.White : heat > 0.65f ? _c[6] : heat > 0.45f ? _c[5] : heat > 0.3f ? _c[4] : heat > 0.18f ? _c[3] : _c[2];
                        p.Line(p0.X, p0.Y, p1.X, p1.Y, col, heat < 0.12f ? heat / 0.12f : 1f);
                        if (d < 0.45f && ReferenceEquals(path, c.Pts))
                            p.Line(p0.X, p0.Y + 1f, p1.X, p1.Y + 1f, heat > 0.5f ? _c[4] : _c[2], heat < 0.12f ? heat / 0.12f : 1f);
                        if (i % 2 == 0) p.Glow(p0.X, p0.Y, 10f, _c[4], 0.45f * heat);
                    }
                }
            }
            // 坑心发光再冷却
            float h = PxMath.Clamp(1f - (_t - Hit) / 1.6f);
            if (h > 0f)
            {
                PxHolyLib.Oval(p, 0f, 0f, 5f, 1.6f, h > 0.6f ? PxColor.White : h > 0.3f ? _c[5] : _c[3], Math.Min(1f, h * 3f));
                p.Glow(0f, 0f, 18f, _c[4], 0.45f * h);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Mark && _r.Chance(0.25f))
                _ps.Spawn(PxKind.Star, _r.Range(-10f, 10f), -_r.Range(0f, 18f), 0f, -_r.Range(4f, 12f),
                    _r.Range(0.2f, 0.4f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.5f, 1.2f));
            if (_t > Mark && _t < Hit && TipY(_t) > Top + 50f && _r.Chance(0.6f))
                _ps.Spawn(PxKind.Mote, _r.Sign() * _r.Range(4f, 7f), TipY(_t) - _r.Range(4f, 30f),
                    _r.Range(-20f, 20f), -_r.Range(10f, 40f), _r.Range(0.15f, 0.3f), _c[6], 0.7f);
            if (!_hit && _t >= Hit)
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
                        A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-14f, 14f), S = _r.Int(1, 3)
                    });
                }
                for (int i = 0; i < 34; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1f, 1f), sp = _r.Range(60f, 220f);
                    _ps.Spawn(PxKind.Grit, _r.Range(-4f, 4f), -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.9f, 1.5f), _st[1 + _r.Int(0, 2)], _r.Chance(0.4f) ? 2f : 1f);
                }
                for (int i = 0; i < 9; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Smoke, s * _r.Range(2f, 10f), -_r.Range(1f, 4f), s * _r.Range(50f, 130f),
                        -_r.Range(2f, 12f), _r.Range(0.7f, 1.2f), PxColor.Mix(_dust, _c[4], 0.18f),
                        _r.Range(3.5f, 6f), _r.Range(0f, 0.06f), PxFlag.Big);
                }
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Smoke, _r.Range(-4f, 4f), -_r.Range(2f, 8f), _r.Range(-8f, 8f), -_r.Range(20f, 45f),
                        _r.Range(1.2f, 1.8f), PxColor.Mix(_dust, _c[5], 0.25f), _r.Range(4f, 6f), _r.Range(0.05f, 0.3f));
            }
            if (_t > Hit && _t < Hit + 1.3f && _r.Chance(0.5f))
            {
                var c = _cracks[_r.Int(0, _cracks.Count - 1)];
                var q = c.Pts[_r.Int(0, c.Pts.Count - 1)];
                if (_r.Chance(0.75f))
                    _ps.Spawn(PxKind.Ember, q.X, q.Y - 1f, _r.Range(-8f, 8f), -_r.Range(15f, 35f),
                        _r.Range(0.5f, 0.9f), _c[5]);
                else
                    _ps.Spawn(PxKind.Star, q.X, q.Y - 2f, 0f, -_r.Range(4f, 12f), _r.Range(0.3f, 0.6f),
                        _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.8f, 1.8f));
            }
            _chips.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            DrawCrack(p);
            _ps.Draw(p, "back");
            float k = PxMath.Seg(_t, Hit, Hit + 0.42f);
            if (_t >= Hit && k < 1f)
                PxSim.Band(p, 0f, 0f, 6f + 84f * PxMath.OutCubic(k), Sy * 0.8f, Math.Max(1f, 5f * (1f - k)),
                    1.15f - k, Sub(_c, 3), PxHolyLib.Far, k < 0.12f);
        }

        public void Draw(PxPainter p)
        {
            // 光记：地面一记闪光，一圈环收拢
            if (_t < Hit)
            {
                float u = PxMath.Seg(_t, 0f, Mark), ka = PxMath.Smooth(0f, 0.08f, _t), spin = _t * 3f;
                float rr = PxMath.Lerp(26f, 8f, PxHolyLib.InOutCubic(u));
                PxHolyLib.Oval(p, 0f, 0f, rr, rr * Sy, g => Math.Sin(g * 4f + spin) > 0f ? PxColor.White : _c[5],
                    ka * (0.65f + 0.35f * (float)Math.Sin(_t * 40f)));
                PxHolyLib.Oval(p, 0f, 1f, rr, rr * Sy, _c[3], ka * 0.6f, PxHolyLib.Near);
                float L = (3f + 8f * PxMath.OutBack(PxMath.Clamp(_t / 0.2f), 2f)) * (_t > Mark ? 1f + 0.6f * PxMath.Seg(_t, Mark, Hit) : 1f);
                for (int i = 0; i < 4; i++)
                {
                    float a = spin * 0.3f + (i * (float)Math.PI) / 2f, len = i % 2 != 0 ? L * 0.6f : L;
                    p.Line(0f, -2f, (float)Math.Cos(a) * len, -2f + (float)Math.Sin(a) * len,
                        v => v < 0.4f ? PxColor.White : _c[5], v => 1.2f - v);
                }
                p.Px(0f, -2f, PxColor.White);
                p.Glow(0f, -2f, 14f + 10f * u, _c[5], 0.5f * ka);
                p.GlowLine(0f, Top + 6f, 0f, -2f, 5f, _c[4], 0.12f * u);
            }
            Hammer(p);

            // 锤影：一道自天到记的光丝，渐细
            float ai = PxMath.Seg(_t, Hit + 0.04f, Hit + 0.55f);
            if (_t > Hit + 0.04f && ai < 1f)
            {
                float w = 1f + 4f * (float)Math.Pow(1f - ai, 2f);
                PxArt.Beam(p, 0f, Top + 4f, 0f, -4f, w, (u, v) => v < 0.5f ? PxColor.White : _c[5],
                    (u, v) => (0.3f + 0.7f * u) * (1f - ai * 0.5f));
                p.GlowLine(0f, Top + 16f, 0f, -6f, 10f, _c[5], 0.4f * (1f - ai));
            }

            float k = PxMath.Seg(_t, Hit, Hit + 0.42f);
            if (_t >= Hit && k < 1f)
                PxSim.Band(p, 0f, 0f, 6f + 84f * PxMath.OutCubic(k), Sy * 0.8f, Math.Max(1f, 5f * (1f - k)),
                    1.15f - k, Sub(_c, 3), PxHolyLib.Near, k < 0.12f);

            // 冲击气浪：罩在落点上的光穹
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

            foreach (var b in _chips.List) Chip(p, b);
            _ps.Draw(p, "front");
            if (_t >= Hit && _t < Hit + 0.25f)
                PxSim.Sparkle(p, 0f, -8f, 16f * (1f - (_t - Hit) / 0.25f), PxColor.White, _c[5], 0.7f);
            _lights.Draw(p);
        }

        private static uint[] Sub(uint[] src, int start)
        {
            int n = src.Length - start;
            var o = new uint[n];
            Array.Copy(src, start, o, 0, n);
            return o;
        }
    }
}
