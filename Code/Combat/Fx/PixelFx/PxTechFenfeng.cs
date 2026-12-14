using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚风卷·Blazing Gust（px-tech-fenfeng）：涌浪滚入变陡、浪唇前抛卷过暗桶、拍碎成亮沫与热风，
    /// 亮沫涌向前方再散成蕾丝。几何/浪高/推进时序/粒子数与速度/帧结构/时长逐字复用
    /// <see cref="PxWaveCrash"/>，只把水冷板换成暖橙风带、浪唇与闪点保留白色。无自绘图元逻辑。
    /// 224×104、原点 (112,86)、时长 3.2s 一次性、地面背景。
    /// 浪唇（厚弧、外缘泛白、向下渐深、沿弧受光）改编自 Sprite Fusion
    /// 开源挥砍特效（MIT，© 2026 Hugo Duprez）。移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechFenfeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fenfeng", "焚风卷·Blazing Gust",
            224, 104, 112, 86, 3.2f, 30, "ground");

        private const float SY = 0.22f, G = 820f, CRASH = 1.2f, LIP0 = 0.62f, EDGE = 110f;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxWaterLib.Mist _mist;
        private readonly PxLights _lights;
        private readonly PxWaterLib.Ripples _rings;
        private readonly PxWaterLib.Drops _drops;
        private readonly List<Puff> _puffs = new List<Puff>();
        private readonly List<Plink> _plinks = new List<Plink>();
        private readonly int _seed;
        private float _t;
        private bool _crashed;

        private sealed class Puff { public float X, Y, VX, VY, R0, R1, Life, Max, Delay; }
        private sealed class Plink { public float X, Y, Age; }

        public PxTechFenfeng() : this(null, 6) { }

        public PxTechFenfeng(uint[] palette, int seed)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#241A12"), PxColor.Hex("#6B3A18"), PxColor.Hex("#B5652A"), PxColor.Hex("#E89A3C"),
                PxColor.Hex("#F5C06A"), PxColor.Hex("#FBE7C4"), PxColor.Hex("#FFD89A"), PxColor.White
            }, 8);
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, null);
            _mist = new PxWaterLib.Mist();
            _lights = new PxLights();
            _rings = new PxWaterLib.Ripples { Sy = SY };
            _drops = new PxWaterLib.Drops { Sy = SY, G = G };
            _drops.OnLand = OnLand;
        }

        private static float InOutSine(float t) => -(float)Math.Cos(t * (float)Math.PI) * 0.5f + 0.5f;

        private float CrestX(float tt)
        {
            if (tt < CRASH) return -80f + 72f * InOutSine(tt / CRASH);
            return -8f + 30f * PxMath.OutCubic(PxMath.Clamp((tt - CRASH) / 1.4f));
        }
        private float CrestH(float tt)
        {
            if (tt < CRASH) return 5f + 33f * InOutSine(PxMath.Clamp(tt / (CRASH * 0.92f)));
            return 38f * (1f - PxMath.OutCubic(PxMath.Clamp((tt - CRASH) / 0.45f)))
                + 5f * (1f - PxMath.Smooth(CRASH, CRASH + 1.6f, tt));
        }
        private float FaceW(float tt)
        {
            if (tt < CRASH) return 24f - 16f * PxMath.Smooth(0.3f, CRASH, tt);
            return 8f + 14f * PxMath.Smooth(CRASH, CRASH + 0.6f, tt);
        }
        private float LipK(float tt) => PxMath.Clamp((tt - LIP0) / (CRASH - LIP0));

        private float HeightAt(float x, float tt)
        {
            float xc = CrestX(tt), A = CrestH(tt), dx = x - xc;
            float w = dx < 0f ? 30f : FaceW(tt);
            return A * (float)Math.Exp(-(dx / w) * (dx / w));
        }

        private float[] Lip(float s, float tt)
        {
            float k = LipK(tt), xc = CrestX(tt), A = CrestH(tt);
            float x = xc + 1f + s * 30f * (float)Math.Pow(k, 0.8f);
            float y = -A - 4f * s * (1f - s) * (1f + 4f * k) + s * s * A * PxMath.InQuad(k) * 0.98f;
            float w = (11f - 8.5f * s) * (0.5f + 0.5f * k);
            return new[] { x, y, w };
        }

        private void OnLand(PxWaterLib.Drop d)
        {
            _rings.Add(d.X, d.Z, 0.6f, 2f + d.S * 1.8f, 0.3f + d.S * 0.1f, n: 1, k: 0.9f, hot: 0.05f);
            _plinks.Add(new Plink { X = d.X, Y = d.Z * SY, Age = 0f });
        }

        private void Body(PxPainter p, float fade)
        {
            float xc = CrestX(_t), A = CrestH(_t);
            for (int X = (int)-EDGE; X < EDGE; X++)
            {
                float x = X + 0.5f, h = HeightAt(x, _t), edge = 1f - PxMath.Smooth(EDGE - 24f, EDGE, Math.Abs(x));
                if (h < 0.6f || edge <= 0f) continue;
                bool face = x > xc;
                float near = (float)Math.Exp(-((x - xc) / 9f) * ((x - xc) / 9f));
                float a = fade * edge * 1.4f;
                for (int Y = (int)Math.Floor(-h); Y < 0; Y++)
                {
                    float y = Y + 0.5f, u = (y + h) / h, depth = y + h;
                    uint c;
                    if (depth < 1f) c = near > 0.5f && A > 14f && PxMath.Noise(x * 0.6f + _t * 9f, _seed) > -0.35f ? PxColor.White : face ? _c[5] : _c[6];
                    else if (depth < 2.4f && near > 0.35f && A > 14f) c = PxMath.Noise2(x * 0.5f, y * 0.5f + _t * 6f, _seed + 1) > -0.1f ? PxColor.White : _c[6];
                    else
                    {
                        float win = near * (1f - u) * 1.6f;
                        float up = PxMath.Noise2((x * 0.9f - y * 0.35f) * 0.8f, y * 0.12f + _t * 5f, _seed + 2);
                        float wind = PxMath.Noise2(x * 0.18f - _t * 2f, y * 0.9f, _seed + 3);
                        int fi = up > 0.55f && u < 0.85f ? 6 : win > 0.8f ? 5 : win > 0.45f || up > 0.3f ? 4 : win > 0.2f || up > 0.05f ? 3 : u < 0.6f ? 2 : 1;
                        int bi = u < 0.14f ? 4 : wind > 0.55f ? 4 : wind > 0.25f || u < 0.32f ? 3 : u < 0.7f ? 2 : 1;
                        c = _c[(int)Math.Round(bi + (fi - bi) * PxMath.Smooth(xc - 5f, xc + 5f, x))];
                    }
                    p.Dot(X, Y, c, a);
                }
            }
        }

        private void Curl(PxPainter p)
        {
            float k = LipK(_t);
            if (k <= 0f || _t >= CRASH) return;
            var cells = new Dictionary<long, Cell>();
            for (float s = 0f; s <= 1f; s += 0.012f)
            {
                var l = Lip(s, _t);
                var l2 = Lip(Math.Min(1f, s + 0.012f), _t);
                float tx = l2[0] - l[0], ty = l2[1] - l[1], ll = Math.Max(1f, (float)Math.Sqrt(tx * tx + ty * ty));
                float nx = ty / ll, ny = -tx / ll;
                for (float q = 0f; q <= 1f; q += 0.5f / Math.Max(1f, l[2]))
                {
                    float px = l[0] + nx * (q - 0.5f) * l[2], py = l[1] + ny * (q - 0.5f) * l[2];
                    long key = (long)Math.Floor(py) * 1024L + (long)Math.Floor(px);
                    uint col = q < 0.18f ? PxColor.White : q < 0.36f ? (s > 0.8f ? PxColor.White : _c[6]) : q < 0.56f ? _c[5] : q < 0.76f ? _c[4] : _c[3];
                    Cell cur;
                    if (!cells.TryGetValue(key, out cur) || q < cur.Q) cells[key] = new Cell { X = px, Y = py, C = col, Q = q };
                }
            }
            foreach (var cl in cells.Values) p.Px(cl.X, cl.Y, cl.C);
            for (float s = 0f; s <= 1f; s += 0.125f)
            {
                var l = Lip(s, _t);
                p.Glow(l[0], l[1], 6f + l[2], _c[5], 0.24f * k);
            }
            var tip = Lip(1f, _t);
            float g = (float)Math.Sin((float)Math.PI * PxMath.Clamp((k - 0.55f) / 0.45f));
            if (g > 0.05f) PxSim.Sparkle(p, tip[0], tip[1], 6f * g, _c[6], _c[5], 0.5f * g);
            var bx = Lip(0.6f, _t);
            p.Glow(bx[0] - 3f, bx[1] + 8f, 16f, _c[4], 0.25f * k);
        }

        private void Sea(PxPainter p, float fade)
        {
            for (int X = (int)-EDGE; X < EDGE; X++)
            {
                float x = X + 0.5f, edge = 1f - PxMath.Smooth(EDGE - 30f, EDGE, Math.Abs(x)), a = fade * edge;
                if (a <= 0.02f) continue;
                float g = PxMath.Noise(x * 0.3f - _t * 3f, _seed + 4);
                p.Dot(X, 0, g > 0.55f ? _c[6] : _c[4], a * 1.2f);
                p.Blend(x, 1.5f, _c[2], 0.6f * a);
                p.Blend(x, 2.5f, _c[1], 0.45f * a);
            }
        }

        private sealed class Cell { public float X, Y, Q; public uint C; }

        public void Update(float dt)
        {
            _t += dt;
            float k = LipK(_t);
            if (_t < CRASH && CrestH(_t) > 14f && _r.Chance(0.5f))
            {
                float xc = CrestX(_t), A = CrestH(_t);
                _ps.Spawn(PxKind.Flake, xc + _r.Range(-4f, 3f), -A - _r.Range(0f, 2f),
                    -_r.Range(20f, 60f), -_r.Range(10f, 40f), _r.Range(0.5f, 0.9f),
                    _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.6f, 1.3f));
            }
            if (k > 0.3f && _t < CRASH && _r.Chance(0.35f))
            {
                var l = Lip(1f, _t);
                _drops.Add(new PxWaterLib.Drop
                {
                    X = l[0], Z = _r.Range(-3f, 3f), H = -l[1], VX = _r.Range(30f, 90f),
                    VZ = _r.Range(-10f, 10f), VH = _r.Range(-20f, 40f), S = _r.Chance(0.3f) ? 2 : 1
                });
            }
            if (!_crashed && _t >= CRASH)
            {
                _crashed = true;
                var l0 = Lip(1f, CRASH - 1e-3f);
                float X0 = l0[0];
                _lights.Add(X0, -20, 56f, _c[5], 0.8f, 0.55f);
                _lights.Add(X0, -4, 22f, PxColor.White, 0.6f, 0.1f);
                for (int i = 0; i < 46; i++)
                {
                    float a = _r.Range(-0.9f, 0.6f) * (float)Math.PI, v = _r.Range(30f, 120f);
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = X0 + _r.Range(-6f, 6f), Z = _r.Range(-4f, 4f), H = _r.Range(2f, 8f),
                        VX = (float)Math.Cos(a) * v * 0.85f + 18f, VZ = (float)Math.Sin(a) * v * 0.5f,
                        VH = _r.Range(120f, 320f), S = _r.Chance(0.15f) ? 3 : _r.Chance(0.35f) ? 2 : 1, Delay = _r.Range(0f, 0.1f)
                    });
                }
                for (int i = 0; i < 14; i++)
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = X0 + _r.Range(-3f, 3f), Z = _r.Range(-2f, 2f), H = _r.Range(2f, 6f),
                        VX = _r.Range(-15f, 25f), VZ = _r.Range(-8f, 8f), VH = _r.Range(220f, 300f),
                        S = _r.Chance(0.3f) ? 2 : 1, Delay = _r.Range(0.04f, 0.16f)
                    });
                for (int i = 0; i < 34; i++)
                {
                    float life = _r.Range(0.4f, 0.95f);
                    _puffs.Add(new Puff
                    {
                        X = X0 + _r.Range(-12f, 10f), Y = -_r.Range(2f, 12f), VX = _r.Range(-40f, 130f), VY = -_r.Range(30f, 150f),
                        R0 = _r.Range(1f, 2f), R1 = _r.Range(1.8f, 4.2f), Life = life, Max = life, Delay = _r.Range(0f, 0.14f)
                    });
                }
                for (int i = 0; i < 34; i++)
                {
                    float a = _r.Range(-(float)Math.PI * 0.95f, -(float)Math.PI * 0.05f), v = _r.Range(40f, 160f);
                    _ps.Spawn(PxKind.Flake, X0 + _r.Range(-8f, 8f), -_r.Range(4f, 14f),
                        (float)Math.Cos(a) * v + 25f, (float)Math.Sin(a) * v, _r.Range(0.6f, 1.3f),
                        _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.6f, 1.4f), _r.Range(0f, 0.1f));
                }
                for (int i = 0; i < 12; i++)
                    _mist.Add(X0 + _r.Range(-10f, 14f), -_r.Range(3f, 16f), _r.Range(-20f, 70f), -_r.Range(6f, 24f),
                        3f, _r.Range(9f, 15f), _r.Range(1.1f, 1.7f), _r.Chance(0.5f) ? _c[6] : PxColor.White, 0.26f, _r.Range(0f, 0.2f));
                for (int i = 0; i < 10; i++)
                    _ps.Spawn(PxKind.Star, X0 + _r.Range(-20f, 24f), -_r.Range(6f, 40f), 0f, -5f,
                        _r.Range(0.3f, 0.6f), _c[6], _r.Range(1f, 2.4f), _r.Range(0.05f, 0.4f));
                _rings.Add(X0, 0, 6f, 40f, 1.2f, n: 2, gap: 3f, k: 1.1f, hot: 0.12f);
            }
            if (_crashed && _t < CRASH + 1.1f && _r.Chance(0.45f * (1f - (_t - CRASH) / 1.1f)))
            {
                float x = CrestX(_t) + _r.Range(-6f, 14f);
                float life2 = _r.Range(0.4f, 0.8f);
                _puffs.Add(new Puff
                {
                    X = x, Y = -_r.Range(1f, 4f), VX = _r.Range(10f, 40f), VY = -_r.Range(10f, 40f),
                    R0 = _r.Range(0.9f, 1.8f), R1 = _r.Range(1.8f, 3.6f), Life = life2, Max = life2
                });
            }
            if (_crashed && _t < CRASH + 0.8f && _r.Chance(0.12f))
                _mist.Add(CrestX(_t) + _r.Range(-8f, 8f), -_r.Range(2f, 6f), _r.Range(10f, 40f), -_r.Range(3f, 10f),
                    3f, _r.Range(7f, 11f), _r.Range(0.8f, 1.1f), _c[6], 0.2f);

            for (int i = _puffs.Count - 1; i >= 0; i--)
            {
                var f = _puffs[i];
                if (f.Delay > 0f) { f.Delay -= dt; continue; }
                if ((f.Life -= dt) <= 0f) { _puffs.RemoveAt(i); continue; }
                f.VX -= f.VX * 2.5f * dt;
                f.VY += (160f - f.VY * 2.5f) * dt;
                f.X += f.VX * dt;
                f.Y = Math.Min(f.Y + f.VY * dt, -1f);
            }
            for (int i = _plinks.Count - 1; i >= 0; i--) if ((_plinks[i].Age += dt) > 0.12f) _plinks.RemoveAt(i);
            _drops.Update(dt);
            _rings.Update(dt);
            _mist.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float fade = PxMath.Smooth(0f, 0.25f, _t) * (1f - PxMath.Smooth(Meta.Duration - 0.7f, Meta.Duration - 0.1f, _t));
            Sea(p, fade);
            _rings.Draw(p, _c, -1);
            _drops.Draw(p, _c, "back");
        }

        public void Draw(PxPainter p)
        {
            float fade = PxMath.Smooth(0f, 0.25f, _t) * (1f - PxMath.Smooth(Meta.Duration - 0.7f, Meta.Duration - 0.1f, _t));
            Body(p, fade);
            Curl(p);
            _rings.Draw(p, _c, 1);

            if (_crashed)
            {
                float k = 1f - PxMath.Smooth(CRASH + 0.4f, Meta.Duration - 0.15f, _t);
                float x0 = -20f, x1 = CrestX(_t) + 10f;
                for (int X = (int)Math.Floor(x0); X < x1; X++)
                {
                    float x = X + 0.5f, n = 1f - Math.Abs(PxMath.Noise2(x * 0.35f, _t * 0.8f, _seed + 7)) * 4f;
                    if (n > 1.15f - k * 1.1f) p.Px(X, 0, n > 1.4f - k ? PxColor.White : _c[6]);
                    if (n > 1.4f - k * 0.9f) p.Px(X, 1, _c[5]);
                }
            }
            foreach (var puff in _puffs)
            {
                if (puff.Delay > 0f) continue;
                float g = 1f - puff.Life / puff.Max;
                float r = (puff.R0 + (puff.R1 - puff.R0) * PxMath.OutCubic(g)) * (1f - PxMath.Smooth(0.7f, 1f, g));
                if (r > 0.6f) PxWaterLib.Billow(p, puff.X, puff.Y, r, _c);
            }
            foreach (var q in _plinks)
            {
                if (q.Age < 0.06f) p.Px(q.X, q.Y, PxColor.White);
                p.Glow(q.X, q.Y, 4f, _c[5], 0.25f * (1f - q.Age / 0.12f));
            }
            _drops.Draw(p, _c, "front");

            float f = (_t - CRASH) / 0.08f;
            if (f >= 0f && f < 1f)
            {
                var l0 = Lip(1f, CRASH - 1e-3f);
                p.Circle(l0[0], -3, 8f * (1f - f * 0.4f), PxColor.White);
                p.Ellipse(l0[0], 0, 14f, 2.6f, d => d < 0.6f ? PxColor.White : _c[6]);
            }
            _ps.Draw(p);
            _mist.Draw(p, _c[5]);
            _lights.Draw(p);

            if (_t < CRASH)
            {
                p.Glow(CrestX(_t) + 4f, -CrestH(_t) + 2f, 26f, _c[4], 0.22f * PxMath.Smooth(0.2f, CRASH, _t));
                p.GlowLine(CrestX(_t) - 26f, -CrestH(_t) * 0.45f, CrestX(_t), -CrestH(_t), 10f, _c[5], 0.14f * PxMath.Smooth(0.2f, CRASH, _t));
            }
            else p.Glow(CrestX(_t), -10f, 34f, _c[4], 0.26f * (1f - PxMath.Smooth(CRASH, Meta.Duration - 0.3f, _t)));
        }
    }
}
