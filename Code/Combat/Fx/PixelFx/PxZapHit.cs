using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    // 电弧的晕-体-芯着墨、闪动与熄灭时的频闪灯光改编自 Sprite Fusion 开源闪电
    // (https://www.spritefusion.com/pixel-art-vfx/lightning)，MIT License, Copyright (c) 2026 Hugo Duprez。

    /// <summary>
    /// 电击命中（上游 lightning/zap-hit）：电弧自左方 snapped 而入，命中点过载成一团噼啪小折线，
    /// 电流留下向外放射的利希滕贝格灼伤，火花踉跄四散、臭氧烟飘起。0.9s 单次，144×112，原点 (76,56)。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxZapHit : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "zap-hit", "电击命中", 144, 112, 76, 56, 0.9f, 30, "dark");

        private const float SNAP = 0.05f;
        private static readonly uint Ash = PxColor.Hex("#6a6680");

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Frond> _tree = new List<Frond>();
        private readonly List<Kink> _kinked = new List<Kink>();
        private readonly float _y0;
        private bool _hit;
        private float _t;

        private sealed class Frond
        {
            public List<float[]> Pts = new List<float[]>(); // [x,y,d]
            public float W;
        }

        private sealed class Kink
        {
            public float X, Y, VX, VY, Life, Age, Next;
            public List<float[]> Trail = new List<float[]>();
        }

        public PxZapHit() : this(null, 3) { }

        public PxZapHit(uint[] palette = null, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? PxLightningLib.Volt, 8);
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed);
            BuildFern(_r);
            _y0 = _r.Range(-14f, 6f);
            for (int i = 0; i < 16; i++)
            {
                float a = _r.Range(-1.2f, 1.2f) + (_r.Chance(0.7f) ? 0f : (float)Math.PI);
                float sp = _r.Range(130f, 250f);
                _kinked.Add(new Kink
                {
                    VX = (float)Math.Cos(a) * sp,
                    VY = (float)Math.Sin(a) * sp - 40f,
                    Life = _r.Range(0.2f, 0.36f),
                    Age = -SNAP,
                    Next = _r.Range(0.02f, 0.05f)
                });
            }
        }

        private void BuildFern(PxMath.Rng R)
        {
            Action<float, float, float, float, float, int> grow = null;
            grow = (x, y, a, len, w, depth) =>
            {
                var pts = new List<float[]> { new[] { x, y, 0f } };
                float side = R.Sign();
                for (float s = 0; s < len; s += 1.4f)
                {
                    a += R.Range(-0.3f, 0.3f);
                    x += (float)Math.Cos(a) * 1.4f;
                    y += (float)Math.Sin(a) * 1.4f;
                    float d = pts[pts.Count - 1][2] + 1.4f;
                    pts.Add(new[] { x, y, d });
                    if (depth < 2 && s > 2 && R.Chance(0.24f))
                    {
                        side = -side;
                        grow(x, y, a + side * R.Range(0.55f, 1.05f),
                            (len - s) * R.Range(0.3f, 0.55f), w * 0.6f, depth + 1);
                    }
                }
                _tree.Add(new Frond { Pts = pts, W = w });
            };
            for (int i = 0; i < 6; i++)
                grow(0, 0, (i / 6f) * PxMath.TAU + R.Range(-0.35f, 0.35f),
                    R.Range(18f, 32f), 1f, 0);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_hit && _t >= SNAP)
            {
                _hit = true;
                _lights.Add(0, 0, 60f, _c[4], 0.7f, 0.3f);
                _lights.Add(0, 0, 14f, PxColor.White, 0.5f, 0.07f);
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Smoke, _ps.Rng.Range(-3f, 5f), _ps.Rng.Range(-4f, 2f),
                        _ps.Rng.Range(-5f, 8f), -_ps.Rng.Range(8f, 16f),
                        _ps.Rng.Range(0.55f, 0.75f), PxColor.Mix(Ash, _c[4], 0.3f),
                        _ps.Rng.Range(2.5f, 3.8f), _ps.Rng.Range(0.08f, 0.16f));
            }
            foreach (var s in _kinked)
            {
                if ((s.Age += dt) < 0 || s.Age >= s.Life) continue;
                if ((s.Next -= dt) <= 0)
                {
                    s.Next = _r.Range(0.025f, 0.055f);
                    float sp = (float)Math.Sqrt(s.VX * s.VX + s.VY * s.VY);
                    float a = (float)Math.Atan2(s.VY, s.VX) + _r.Sign() * _r.Range(0.6f, 1.3f);
                    s.VX = (float)Math.Cos(a) * sp;
                    s.VY = (float)Math.Sin(a) * sp;
                    s.Trail.Add(new[] { s.X, s.Y });
                    if (s.Trail.Count > 4) s.Trail.RemoveAt(0);
                }
                s.VX -= s.VX * 3f * dt;
                s.VY -= s.VY * 3f * dt - 140f * dt;
                s.X += s.VX * dt;
                s.Y += s.VY * dt;
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            if (_t < SNAP) { _ps.Draw(p, "back"); return; }
            float cool = PxMath.Smooth(0.45f, 0.85f, _t);
            float fade = 1f - PxMath.Smooth(0.78f, 0.88f, _t);
            foreach (var br in _tree)
            {
                for (int i = 1; i < br.Pts.Count; i++)
                {
                    float[] p0 = br.Pts[i - 1];
                    float[] pt = br.Pts[i];
                    float x = pt[0], y = pt[1], d = pt[2];
                    float age = _t - SNAP - d / 260f;
                    if (age < 0) break;
                    float k = (float)Math.Exp(-age / 0.22f) - cool * 0.3f;
                    uint c = k > 0.75f ? PxColor.White : k > 0.45f ? _c[6] : k > 0.25f ? _c[5]
                        : k > 0.1f ? _c[4] : k > -0.05f ? _c[2] : _c[1];
                    p.Line(p0[0], p0[1], x, y, c, fade);
                    if (br.W >= 1 && d < 9)
                        p.Line(p0[0] + 1, p0[1], x + 1, y, k > 0.45f ? _c[5] : _c[2], fade);
                    if ((i & 3) == 0 && k > 0)
                        p.Glow(x, y, 5f, _c[5], 0.35f * k * fade);
                }
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int f = (int)Math.Floor(t * 30 + 1e-4f);

            // 电弧自左方两帧内 snapped 而入，保持闪动后松开
            if (t < 0.32f)
            {
                var r = PxLightningLib.RngOf(_seed, 2, f);
                var b = PxLightningLib.Zigzag(r, -66f, _y0, 0, 0, 0.22f, 0.35f);
                float u = PxMath.Clamp(t / SNAP);
                float k = t < SNAP ? 1f : t < 0.2f ? (f % 2 == 1 ? 0.7f : 1f) : 0.55f * (1f - (t - 0.2f) / 0.12f);
                var draw = u < 1f
                    ? new PxBolt { Paths = new List<PxBoltPath> { b.Paths[0] } }
                    : b;
                PxLightningLib.Stroke(p, draw, k, _c, t < SNAP + 0.034f ? 0.95f : 0.7f,
                    new PxStrokeOpts { UpTo = u, Hero = t >= SNAP && t < SNAP + 0.034f });
                if (u < 1f)
                {
                    var tp = b.Paths[0].Pts;
                    var hp = tp[(int)Math.Floor(u * (tp.Count - 1))];
                    p.Circle(hp[0], hp[1], 2f, PxColor.White);
                    p.Glow(hp[0], hp[1], 14f, _c[5], 0.6f);
                }
            }

            // 命中点过载：绕白芯每帧重打的一团小折线
            if (t >= SNAP && t < 0.45f)
            {
                float a = (t - SNAP) / 0.4f;
                var r = PxLightningLib.RngOf(_seed, 5, f);
                float R0 = 8f * (1f - a * 0.6f);
                int m = (int)Math.Round(11f * (1f - a * 0.5f));
                for (int i = 0; i < m; i++)
                {
                    float ang = r.Range(0f, PxMath.TAU);
                    float d0 = r.Range(0.5f, R0 * 0.5f);
                    float ang2 = ang + r.Range(-1.2f, 1.2f);
                    float d1 = r.Range(R0 * 0.55f, R0);
                    var knot = PxLightningLib.Zigzag(r, (float)Math.Cos(ang) * d0, (float)Math.Sin(ang) * d0,
                        (float)Math.Cos(ang2) * d1, (float)Math.Sin(ang2) * d1, 0.5f, 0f);
                    PxLightningLib.Crackle(p, knot, 0.75f * (1f - a) + 0.25f, _c, 0.25f);
                }
                p.Circle(0, 0, 3f * (1f - a) + 1f, _c[5]);
                p.Circle(0, 0, 2f * (1f - a) + 0.5f, PxColor.White);
                p.Glow(0, 0, 20f, _c[4], 0.55f * (1f - a));
                if (t < SNAP + 0.07f) p.Glow(0, 0, 9f, PxColor.White, 0.4f);
            }

            // 踉跄火花：亮头，身后折线渐冷
            foreach (var s in _kinked)
            {
                if (s.Age < 0 || s.Age >= s.Life) continue;
                float k = 1f - s.Age / s.Life;
                var path = new List<float[]>(s.Trail) { new[] { s.X, s.Y } };
                for (int i = 0; i < path.Count - 1; i++)
                {
                    var a0 = path[i]; var a1 = path[i + 1];
                    uint cc = i == path.Count - 2 ? (k > 0.5f ? PxColor.White : _c[6]) : k > 0.5f ? _c[5] : _c[4];
                    p.Line(a0[0], a0[1], a1[0], a1[1], cc, 0.6f + 0.4f * (i / (float)path.Count));
                }
                p.Px(s.X, s.Y, k > 0.4f ? PxColor.White : _c[5]);
                p.Glow(s.X, s.Y, 4f, _c[5], 0.4f * k);
            }

            // 熄灭时灯光频闪
            if (t >= SNAP)
                p.Glow(0, 0, 40f * Math.Max(0f, 1f - t / 0.85f), _c[3],
                    0.45f * (float)Math.Exp(-(t - SNAP) * 5f) * (f % 2 == 1 ? 0.7f : 1f));

            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
