using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 治愈（上游 holy/heal）：足边光莲绽放，一圈光 hoop 沿身体上掠；微粒螺旋上升，末尾爆开成小爱心或星芒。
    /// 80×104、原点 (40,92)、时长 1.9s 一次性、地面背景。
    /// 上游此处含 actor 骨骼、身体去色/回色与轮廓受光层；本移植仅画特效层（莲瓣、光环、螺旋微粒、爱心星芒），人物层未移植。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHeal : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("heal", "治愈", 80, 104, 40, 92, 1.9f, 30, "ground");

        private const float Sy = 0.3f;
        private const int Np = 8;
        private const float Pr = 16f;
        private const float Lift0 = 0.16f;
        private const float Lift1 = 0.74f;
        private const float Topy = -43f;

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#3d2027"), PxColor.Hex("#7d3f35"), PxColor.Hex("#c97a4a"), PxColor.Hex("#f2b46a"),
            PxColor.Hex("#ffd994"), PxColor.Hex("#fff0cf"), PxColor.Hex("#fffaf2"), PxColor.White
        };

        private sealed class Petal
        {
            public float A, T0, W;
        }

        private sealed class Mote
        {
            public float T0, Th0, R0, Y0, W, V, Life;
            public int Kind;
        }

        private static readonly string[] Heart = { ".#.#.", "#####", ".###.", "..#.." };

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<Petal> _petals = new List<Petal>();
        private readonly List<Mote> _motes = new List<Mote>();
        private float _t;
        private bool _burst;

        public PxHeal(uint[] palette = null, int seed = 2)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _c[6], _c[5], _c[4] });
            _lights = new PxLights();

            for (int k = 0; k < Np; k++)
                _petals.Add(new Petal
                {
                    A = (k / (float)Np) * PxMath.TAU + 0.2f,
                    T0 = 0.02f + ((k * 3) % Np) * 0.035f,
                    W = _r.Range(4.2f, 5.2f)
                });

            for (int k = 0; k < Np; k++)
                _motes.Add(new Mote
                {
                    T0 = 0.2f + k * 0.05f, Th0 = _petals[k].A, R0 = Pr * 0.9f, Y0 = -1f,
                    W = 4.2f * (k % 2 != 0 ? 1f : -1f), V = _r.Range(46f, 58f),
                    Life = _r.Range(0.75f, 0.95f), Kind = k % 2
                });
            for (int k = 0; k < 8; k++)
                _motes.Add(new Mote
                {
                    T0 = Lift1 + _r.Range(0f, 0.06f), Th0 = (k / 8f) * PxMath.TAU, R0 = _r.Range(12f, 18f),
                    Y0 = Topy + _r.Range(-2f, 4f), W = 3.6f * (k % 2 != 0 ? 1f : -1f),
                    V = _r.Range(14f, 34f), Life = _r.Range(0.35f, 0.6f), Kind = (k + 1) % 2
                });
        }

        private static float HoopY(float tt)
        {
            return PxMath.Lerp(0f, Topy, PxHolyLib.InOutSine(PxMath.Seg(tt, Lift0, Lift1)));
        }

        private static float HoopR(float tt)
        {
            return PxMath.Lerp(Pr, 12f, PxMath.Seg(tt, Lift0, Lift1));
        }

        private float Bloom(int k, float tt)
        {
            var pe = _petals[k];
            return PxMath.OutBack(PxMath.Seg(tt, pe.T0, pe.T0 + 0.3f), 1.8f)
                * (1f - PxMath.InBack(PxMath.Seg(tt, 1.25f + k * 0.02f, 1.6f + k * 0.02f), 1.4f));
        }

        // 一朵光莲瓣：根在地面环上，绽开时外倾，转背时缩短；亮棱、白筋、暖透身体、白尖
        private void DrawPetal(PxPainter p, int k, bool back)
        {
            var pe = _petals[k];
            float g = pe.A + _t * 0.4f;
            bool near = Math.Sin(g) >= 0f;
            float b = Bloom(k, _t);
            if (near == back || b <= 0.02f) return;
            float ca = (float)Math.Cos(g), sa = (float)Math.Sin(g), rb = 6f;
            float rt = rb + 9f * Math.Min(1.2f, b);
            float h = (k % 2 != 0 ? 7f : 9f) * b;
            float bx = ca * rb, by = sa * rb * Sy;
            float tx = ca * rt, ty = sa * rt * Sy - h;
            float L = (float)Math.Sqrt((tx - bx) * (tx - bx) + (ty - by) * (ty - by));
            if (L < 1.5f) return;
            float ux = (tx - bx) / L, uy = (ty - by) / L;
            float W = pe.W * Math.Min(1f, b) * (0.35f + 0.65f * Math.Abs(sa));
            float pad = W + 1f;
            p.Each(Math.Min(bx, tx) - pad, Math.Min(by, ty) - pad, Math.Max(bx, tx) + pad, Math.Max(by, ty) + pad,
                (x, y, sx, sy) =>
                {
                    float dx = x - bx, dy = y - by;
                    float u = (dx * ux + dy * uy) / L;
                    if (u < 0f || u > 1f) return;
                    float hw = W * (float)Math.Pow(Math.Sin(Math.PI * (float)Math.Pow(u, 0.6f)), 0.7f) + 0.2f;
                    float v = Math.Abs(-dx * uy + dy * ux) / hw;
                    if (v > 1f) return;
                    if (u > 0.9f) { p.Put(sx, sy, PxColor.White, 1f); return; }
                    if (v > 0.7f) { p.Put(sx, sy, u < 0.3f ? _c[3] : u < 0.7f ? _c[5] : _c[6], 1f); return; }
                    if (v < 0.2f && u > 0.15f && u < 0.85f)
                    { p.Put(sx, sy, u < 0.55f ? _c[5] : _c[6], back ? 0.75f : 0.85f); return; }
                    p.BlendPx(sx, sy, u < 0.45f ? _c[3] : _c[4], back ? 0.6f : 0.45f);
                });
            p.Glow(tx, ty, 5f, _c[5], 0.35f * Math.Min(1f, b));
        }

        // 上掠的光环：远半在后、近半在前，一圈柔光
        private void Hoop(PxPainter p, bool back)
        {
            if (_t < Lift0 || _t > Lift1 + 0.12f) return;
            float y = HoopY(_t), r = HoopR(_t) * (_t > Lift1 ? 1f - (_t - Lift1) / 0.12f : 1f);
            Func<float, bool> keep = back ? (Func<float, bool>)PxHolyLib.Far : PxHolyLib.Near;
            PxHolyLib.Oval(p, 0f, y, r, r * Sy, g => Math.Sin(g) > 0.5f ? PxColor.White : _c[6], back ? 0.8f : 1f, keep);
            if (!back)
            {
                PxHolyLib.Oval(p, 0f, y + 1f, r - 0.5f, r * Sy, _c[4], 1f, keep);
                for (int i = -2; i <= 2; i++) p.Glow(i * r * 0.45f, y, 8f, _c[5], 0.32f);
            }
        }

        private void DrawHeart(PxPainter p, float x, float y, float a)
        {
            int X = (int)Math.Round(x) - 2, Y = (int)Math.Round(y) - 2;
            bool At(int i, int j) => j >= 0 && j < 4 && i >= 0 && i < 5 && Heart[j][i] == '#';
            for (int j = -1; j <= 4; j++)
                for (int i = -1; i <= 5; i++)
                {
                    if (At(i, j)) p.Dot(X + i, Y + j, i == 1 && j == 1 ? PxColor.White : j >= 2 ? _c[5] : _c[6], a);
                    else if (At(i - 1, j) || At(i + 1, j) || At(i, j - 1) || At(i, j + 1)) p.Dot(X + i, Y + j, _c[3], a * 0.9f);
                }
            p.Glow(x, y, 6f, _c[5], 0.4f * a);
        }

        // 螺旋微粒： Ride 结束爆开成爱心或星芒
        private void Riders(PxPainter p, bool back)
        {
            foreach (var m in _motes)
            {
                float a = _t - m.T0;
                if (a < 0f) continue;
                void At(float aa, out float x, out float y, out float z)
                {
                    float th = m.Th0 + m.W * aa, r = m.R0 * (1f - 0.45f * (aa / m.Life));
                    x = (float)Math.Cos(th) * r;
                    y = m.Y0 - m.V * aa;
                    z = (float)Math.Sin(th);
                }
                if (a < m.Life)
                {
                    At(a, out float x, out float y, out float z);
                    if ((z < 0f) != back) continue;
                    for (int j = 0; j < 7; j++)
                    {
                        float aj = a - j * 0.03f;
                        if (aj < 0f) break;
                        At(aj, out float tx, out float ty, out float tz);
                        if ((tz < 0f) != back) continue;
                        p.Dot(tx, ty, j == 0 ? PxColor.White : j < 3 ? _c[6] : _c[5], (1f - j / 7f) * (back ? 0.6f : 1f));
                    }
                    p.Glow(x, y, 4f, _c[5], back ? 0.2f : 0.4f);
                    continue;
                }
                // 爆开：先一记星芒，再浮起爱心（或星芒）渐淡
                float u = (a - m.Life) / 0.36f;
                if (u >= 1f || back) continue;
                At(m.Life, out float hx, out float hy, out _);
                float k = 1f - PxMath.Smooth(0.5f, 1f, u);
                if (u < 0.12f) PxSim.Sparkle(p, hx, hy, 3f, PxColor.White, _c[6], 0.5f);
                else if (m.Kind != 0) DrawHeart(p, hx, hy - u * 6f, k);
                else PxSim.Sparkle(p, hx, hy - u * 5f, 1f + 2f * k * (0.7f + 0.3f * (float)Math.Sin(a * 30f)),
                    PxColor.White, _c[5], 0.45f * k);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_burst && _t >= Lift1)
            {
                _burst = true;
                _lights.Add(0f, Topy, 26f, _c[5], 0.55f, 0.3f);
                _lights.Add(0f, Topy, 10f, PxColor.White, 0.45f, 0.08f);
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float pool = PxMath.Smooth(0f, 0.2f, _t) * (1f - PxMath.Smooth(1.3f, 1.75f, _t));
            if (pool > 0f) p.Glow(0f, -2f, 30f, _c[4], 0.3f * pool);
            for (int k = 0; k < Np; k++) DrawPetal(p, k, true);
            Hoop(p, true);
            _ps.Draw(p, "back");
            Riders(p, true);
        }

        public void Draw(PxPainter p)
        {
            for (int k = 0; k < Np; k++) DrawPetal(p, k, false);
            Hoop(p, false);
            if (_t >= Lift1 && _t < Lift1 + 0.25f)
                PxSim.Sparkle(p, 0f, Topy, 8f * (1f - (_t - Lift1) / 0.25f), PxColor.White, _c[5], 0.6f);
            Riders(p, false);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
