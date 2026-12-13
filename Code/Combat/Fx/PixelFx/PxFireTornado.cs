using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火焰旋风（上游 src/fx/fire/fire-tornado.js 的移植）：脚细顶阔的火焰漏斗，表面有螺旋亮带往上转，
    /// 边缘甩出火苗，脚下有一圈火舌旋着烧，余烬绕着柱子进出视线。120×152、原点 (60, 136)、时长 2s 循环。
    /// 火团/烟/余烬配方改编自 Sprite Fusion 的开源火焰（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFireTornado : IPxEffect
    {
        public const int FrameW = 120;
        public const int FrameH = 152;
        public const int FrameOx = 60;
        public const int FrameOy = 136;
        public const float Duration = 2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fire-tornado", "火焰旋风",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Tau = (float)(Math.PI * 2.0);
        private const float Spin = 3f;   // 一个循环里表面转几圈

        private struct Orbit
        {
            public float X, Y, Z, K, Vx, Vy;
            public bool Big;
        }

        private readonly uint[] _hot;
        private readonly uint _glow;
        private readonly uint _smoke;
        private readonly uint[] _emb;
        private readonly int _s;
        private readonly float _ht;
        private float _t;

        public PxFireTornado(uint[] palette = null, float height = 80f, int seed = 4)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"),
                PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 9));
            _glow = PxColor.Mix(PxColor.Mix(_hot[3], _hot[4], 0.5f), PxColor.White, 0.25f);
            _smoke = PxColor.Mix(PxColor.Hex("#5b5566"), _hot[6], 0.25f);
            _emb = new[] { _hot[1], _hot[2], _hot[4], _hot[6] };
            _s = seed;
            _ht = height;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        /// <summary>柱子中轴：脚细、越高摆得越开，随转动的相位扭。</summary>
        private float Cx(float v, float tt)
        {
            float ph = tt / D * Tau;
            return 3.2f * (float)Math.Sin(v * 4.2f - ph * 2f) * v + 2f * (float)Math.Sin(ph) * v;
        }

        /// <summary>柱子在高度 v（0 脚、1 顶）处的半宽。</summary>
        private float Rad(float v)
        {
            return 3.5f + 15f * (float)Math.Pow(v, 1.35f);
        }

        /// <summary>表面绕柱转的相位，越往上越拧。</summary>
        private float SpinAt(float v, float tt)
        {
            return tt / D * Tau * Spin + v * 5.5f;
        }

        private List<Orbit> Orbits(float t)
        {
            var list = new List<Orbit>();
            float s = _s, ht = _ht;
            for (int i = 0; i < 30; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash((int)s + 500, i)));
                float born = r.Next() * D;
                float v0 = r.Range(0.02f, 0.7f), rise = r.Range(0.12f, 0.3f), a0 = r.Range(0f, Tau);
                float w = r.Range(4f, 7f), outR = r.Range(4f, 12f), life = r.Range(1.2f, 2.4f);
                bool big = r.Chance(0.2f);
                for (float age = PxMath.Wrap(t - born, D); age < life; age += D)
                {
                    float v = v0 + rise * age;
                    float rr = Rad(Math.Min(1f, v)) + outR + age * 4f, a = a0 + w * age, k = 1f - age / life;
                    float vv = Math.Min(1f, v);
                    float x = Cx(vv, t) + (float)Math.Cos(a) * rr;
                    float y = -v * ht + (float)Math.Sin(a) * rr * 0.28f;
                    list.Add(new Orbit
                    {
                        X = x, Y = y, Z = (float)Math.Sin(a), K = k,
                        Vx = -(float)Math.Sin(a) * rr * w,
                        Vy = (float)Math.Cos(a) * rr * w * 0.28f,
                        Big = big
                    });
                }
            }
            return list;
        }

        private void DrawEmbers(PxPainter p, List<Orbit> orbit, bool front)
        {
            for (int i = 0; i < orbit.Count; i++)
            {
                var e = orbit[i];
                if ((e.Z >= 0f) != front || e.K <= 0f) continue;
                float sp = (float)Math.Sqrt(e.Vx * e.Vx + e.Vy * e.Vy);
                if (sp <= 0.0001f) sp = 1f;
                float L = Math.Min(5f, 1f + sp * 0.025f);
                uint c = e.K > 0.6f ? _emb[0] : e.K > 0.3f ? _emb[1] : _emb[2];
                p.Line(e.X - (e.Vx / sp) * L, e.Y - (e.Vy / sp) * L, e.X, e.Y,
                    u => u > 0.6f ? c : front ? _emb[3] : _hot[7]);
                if (front) p.Glow(e.X, e.Y, 4f, c, 0.4f * e.K);
                else p.Glow(e.X, e.Y, 3f, c, 0.15f * e.K);
            }
        }

        /// <summary>脚下旋烧的一圈火舌：围着椭圆转，远半圈更暗。</summary>
        private void DrawRing(PxPainter p, float t, bool front)
        {
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);
            for (int i = 0; i < 12; i++)
            {
                float a = (i / 12f) * Tau + (t / D) * Tau * 2f, z = (float)Math.Sin(a);
                if ((z >= 0f) != front) continue;
                int nb = (_s * 3 + i) * 19;
                float r = 12f + 2f * n(2f, nb, 0f);
                float x = (float)Math.Cos(a) * r, y = z * r * 0.25f;
                float h = (5f + 5f * (0.5f + 0.5f * n(5f, nb + 1, 0f))) * (front ? 1f : 0.8f);
                PxFireLib.FlameTongue(p, x, y, h, 1.6f, -(float)Math.Cos(a + Math.PI / 2.0) * 3f, n, nb, _hot,
                    front ? PxFireLib.Layers : PxFireLib.BackLayers);
            }
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);
            PxFireLib.FloorLight(p, 0f, 0.5f, 40f, 8f, _glow, 0.4f);
            var orbit = Orbits(t);
            DrawEmbers(p, orbit, false);
            DrawRing(p, t, false);
        }

        public void Draw(PxPainter p)
        {
            float t = _t, s = _s, ht = _ht, ph = t / D;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);
            float fl = 0.85f + 0.15f * n(7f, s + 1, 0f);

            // 柱体：每个像素在漏斗上的方位决定热度；螺旋亮带往上转；边缘的火苗
            for (int y = 0; y >= -ht * 1.2f; y--)
            {
                float v = -y / ht, vv = Math.Min(1f, v);
                float c = Cx(vv, t), r = Rad(vv) * (1f + 0.08f * n(3f, s + 2, y * 0.1f)), sp = SpinAt(v, t);
                // 靠顶部，漏斗散成往上爬过柱口的螺旋火丝
                float cut = PxMath.Clamp((v - 0.72f) / 0.42f);
                float lickL = 0.3f * Math.Max(0f, PxMath.Pnoise(-y * 0.22f + ph * 18f, 18, (int)s + 3));
                float lickR = 0.3f * Math.Max(0f, PxMath.Pnoise(-y * 0.22f + ph * 18f + 9f, 18, (int)s + 4));
                for (int x = (int)Math.Floor(c - r * 1.35f); x <= (int)Math.Ceiling(c + r * 1.35f); x++)
                {
                    float dx = (x + 0.5f - c) / r, edge = 1f + (dx < 0f ? lickL : lickR);
                    if (Math.Abs(dx) > edge) continue;
                    float th = (float)Math.Asin(PxMath.Clamp(dx, -1f, 1f)), depth = (float)Math.Cos(th);
                    float tear = 0.18f * PxMath.Pnoise(y * 0.45f + dx * 2f - ph * 30f, 30, (int)s + 6);
                    float band = 0.5f + 0.5f * (float)Math.Sin((th + sp + tear) * 3f);
                    float streak = band * band * band;
                    if (cut > 0f && band < 0.35f + cut * 0.6f + 0.1f * PxMath.Pnoise(x * 0.7f + ph * 20f, 20, (int)s + 5)) continue;
                    // 暗色柱身 + 细亮带螺旋上爬，正对我们的地方最热，越往上越冷
                    float heat = 0.22f + 0.36f * depth + 0.5f * streak - 0.22f * vv + 0.1f * (1f - vv) - 0.25f * cut;
                    if (Math.Abs(dx) > 1f) heat = 0.3f - (Math.Abs(dx) - 1f) * 1.5f;
                    heat *= fl;
                    uint col = heat > 0.95f ? _hot[0] : heat > 0.82f ? _hot[1] : heat > 0.7f ? _hot[2]
                        : heat > 0.58f ? _hot[3] : heat > 0.46f ? _hot[4] : heat > 0.34f ? _hot[5]
                        : heat > 0.2f ? _hot[6] : _hot[7];
                    p.Px(x, y, col);
                }
                if (y % 10 == 0 && v <= 1f) p.Glow(c, y, r * 2f + 8f, _glow, 0.22f * fl);
            }

            // 顶部旋出去的烟
            for (int i = 0; i < 20; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash((int)s + 300, i)));
                float born = r.Next() * D, a0 = r.Range(0f, Tau), life = r.Range(1.2f, 2f);
                float size = r.Range(2.5f, 4f), vy = -r.Range(12f, 22f);
                for (float age = PxMath.Wrap(t - born, D); age < life; age += D)
                {
                    float rr = Rad(1f) * (0.8f + age * 0.5f), a = a0 + age * 3f;
                    float x = Cx(1f, t - age) + (float)Math.Cos(a) * rr;
                    float y = -ht - 2f + vy * age + (float)Math.Sin(a) * rr * 0.25f;
                    PxFireLib.SmokePuff(p, x, y, 1f - age / life, size, _smoke);
                }
            }

            // 从旋转柱侧甩出去的火，边飞边冷，一部分成烟
            for (int i = 0; i < 70; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash((int)s + 200, i)));
                float born = r.Next() * D;
                float v = r.Range(0.05f, 0.95f), side = r.Sign(), sp0 = r.Range(20f, 50f);
                float life = r.Range(0.25f, 0.5f), size = r.Range(1.4f, 2.8f), frac = r.Next();
                for (float age = PxMath.Wrap(t - born, D); age < life; age += D)
                {
                    float tb = t - age, x0 = Cx(v, tb) + side * Rad(v), y0 = -v * ht;
                    float x, y, vx, vy;
                    PxFireLib.Drift(x0, y0, side * sp0, -sp0 * 0.6f, age, 0f, -60f, 3f, 3f, out x, out y, out vx, out vy);
                    PxFireLib.FirePuff(p, x, y, 1f - age / life, size, frac, _hot, 0.1f, -side * 0.6f, -0.8f);
                }
            }

            var orbit = Orbits(t);
            DrawRing(p, t, true);
            DrawEmbers(p, orbit, true);
            // 光：柱子自己的辉光与外圈的一片暖光
            p.Glow(0f, -ht * 0.5f, 80f, _glow, 0.28f * fl);
            p.Glow(0f, -6f, 18f, _hot[2], 0.3f * fl);
        }
    }
}
