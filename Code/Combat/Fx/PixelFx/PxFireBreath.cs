using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火焰吐息（上游 src/fx/fire/fire-breath.js 的移植）：从嘴边朝右喷出的锥形火流——
    /// 唇边白热，往外翻卷、变红、边缘烧成烟，前头甩出火星。160×116、原点 (12, 72)、时长 1.5s 循环。
    /// 火团/烟/火星配方改编自 Sprite Fusion 的开源爆炸（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFireBreath : IPxEffect
    {
        public const int FrameW = 160;
        public const int FrameH = 116;
        public const int FrameOx = 12;
        public const int FrameOy = 72;
        public const float Duration = 1.5f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fire-breath", "火焰吐息",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;

        /// <summary>将熄的火苗：红与深橙，没有白心。</summary>
        private static readonly float[][] CoolLayers =
        {
            new[] { 1f, 1f, 7f }, new[] { 0.72f, 0.82f, 6f }, new[] { 0.44f, 0.58f, 5f }
        };

        /// <summary>唇边的喷射：[长度, 半宽, 角度]。</summary>
        private static readonly float[][] Jet =
        {
            new[] { 42f, 4.2f, 0f }, new[] { 32f, 3.8f, -0.08f },
            new[] { 30f, 3.8f, 0.08f }, new[] { 20f, 4.6f, 0f }
        };

        private struct Puff
        {
            public float E, Sp, Fl, Sl, S, F, Ox;
            public bool Sm;
        }

        private readonly uint[] _hot;
        private readonly uint _glow;
        private readonly uint _smoke;
        private readonly uint[] _sparks;
        private readonly uint[] _emb;
        private readonly int _s;
        private readonly float _a;
        private readonly float _v;
        private float _t;

        public PxFireBreath(uint[] palette = null, float spread = 0.24f, float speed = 320f, int seed = 6)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"),
                PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 9));
            _glow = PxColor.Mix(PxColor.Mix(_hot[3], _hot[4], 0.5f), PxColor.White, 0.25f);
            _smoke = PxColor.Mix(PxColor.Hex("#5b5566"), _hot[6], 0.3f);
            _sparks = new[] { _hot[1], _hot[2], _hot[4], _hot[5] };
            _emb = new[] { _hot[1], _hot[2], _hot[4], _hot[6] };
            _s = seed;
            _a = spread;
            _v = speed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p)
        {
        }

        /// <summary>咆哮：火流一阵阵涌，锥体微微摇。</summary>
        private float Roar(float tt)
        {
            return 0.85f + 0.15f * PxFireLib.LoopNoiseAt(tt, D)(3f, _s + 1, 0f);
        }

        private float Sway(float tt)
        {
            return PxFireLib.LoopNoiseAt(tt, D)(1.3f, _s + 2, 0f) * 0.05f;
        }

        public void Draw(PxPainter p)
        {
            float t = _t, s = _s, a0 = _a, v0 = _v;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);

            // 锥体：从嘴里吹出去的火团，减速、鼓大、上浮、变冷；靠边的先冷，很多烧成翻滚的烟
            var fire = new List<float[]>();
            var smoke = new List<float[]>();
            var puffs = new List<Puff>();
            for (int i = 0; i < 260; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash((int)s + 100, i)));
                float born = r.Next() * D;
                float e = r.Range(-1f, 1f);
                float fl = r.Range(0.42f, 0.8f) * (1f - 0.3f * Math.Abs(e));
                bool sm = r.Chance(0.2f + 0.4f * Math.Abs(e));
                Puff q;
                q.E = e;
                q.Sp = r.Range(0.75f, 1.1f);
                q.Fl = fl;
                q.Sm = sm;
                q.Sl = r.Range(0.5f, 0.85f);
                q.S = r.Range(3f, 5.2f);
                q.F = r.Next();
                q.Ox = r.Range(4f, 10f);
                float life = fl + (sm ? 0.85f : 0f);
                int idx = puffs.Count;
                puffs.Add(q);
                for (float age = PxMath.Wrap(t - born, D); age < life; age += D)
                {
                    float tb = t - age, ang = q.E * a0 + Sway(tb) - 0.04f, v = v0 * q.Sp * Roar(tb);
                    float ta = Math.Min(age, q.Fl), x, y, vx, vy;
                    PxFireLib.Drift(q.Ox, q.E * 1.5f, (float)Math.Cos(ang) * v, (float)Math.Sin(ang) * v,
                        ta, 0f, -100f, 2f, 2.4f, out x, out y, out vx, out vy);
                    if (age < q.Fl)
                    {
                        fire.Add(new[] { age, x, y, idx });
                        continue;
                    }
                    if (!sm || age - q.Fl > q.Sl) continue;
                    float sa = age - q.Fl, sx, sy, svx, svy;
                    PxFireLib.Drift(x, y, vx * 0.5f, vy * 0.6f - 8f, sa, 0f, -26f, 1.8f, 1.2f,
                        out sx, out sy, out svx, out svy);
                    smoke.Add(new[] { sa, sx, sy, idx });
                }
            }
            foreach (var q in smoke)
            {
                var pt = puffs[(int)q[3]];
                PxFireLib.SmokePuff(p, q[1], q[2], 1f - q[0] / pt.Sl, pt.S * 1.1f, _smoke, true, 0.7f);
            }
            fire.Sort((a, b) => b[0].CompareTo(a[0]));
            foreach (var f in fire)
            {
                var q = puffs[(int)f[3]];
                float u = f[0] / q.Fl, edge = Math.Abs(q.E), size = q.S * (0.75f + 1.6f * u);
                // 火流的心比边缘更耐烧
                float heat = Math.Min(0.999f, (float)Math.Pow(u, 1.5) * (0.85f + 0.2f * edge) + 0.3f * edge * edge);
                // 近口处火团滚圆；再往外每一团撕成往上、往后舔的火舌，冷下来就只剩一口火，然后交给烟
                float tear = PxMath.Clamp((u - 0.32f) / 0.2f);
                PxFireLib.FirePuff(p, f[1], f[2], 1f - heat, size * (1f - 0.55f * tear), q.F, _hot, 0.1f, -0.5f, -0.86f);
                if (tear > 0f)
                {
                    int nb = (int)(q.F * 1e5f);
                    float h = size * (1.5f + 0.5f * n(4f, nb, 0f)) * (1.2f - heat * 0.6f) * tear;
                    PxFireLib.FlameTongue(p, f[1], f[2] + size * 0.3f, h, size * 0.5f * (1.1f - heat * 0.5f),
                        -h * 0.4f + n(2.5f, nb + 1, 0f) * 2f, n, nb, _hot,
                        heat < 0.45f ? PxFireLib.Layers : heat < 0.72f ? PxFireLib.BackLayers : CoolLayers);
                }
            }

            // 从锥体边缘卷出来的火苗
            for (int i = 0; i < 6; i++)
            {
                int nb = ((int)s * 3 + i) * 19;
                float side = i % 2 != 0 ? 1f : -1f;
                float d = 18f + (i >> 1) * 16f + n(2f, nb, 0f) * 4f;
                float L = (9f + 5f * (0.5f + 0.5f * n(5f, nb + 1, 0f))) * (1f - d / 120f);
                float ex = d, ey = side * d * a0 * 0.85f - d * 0.06f;
                PxFireLib.FlameBlade(p, ex, ey, 0.75f, side * 0.45f - 0.48f, L, 1.6f + L * 0.08f,
                    -side * 3f, n, nb, _hot, PxFireLib.Layers);
            }

            // 咆哮：明亮的气流从锥心冲出去
            for (int i = 0; i < 70; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash((int)s + 250, i)));
                float born = r.Next() * D, e = r.Range(-0.6f, 0.6f), v = r.Range(330f, 470f);
                float life = r.Range(0.12f, 0.26f), l = r.Range(4f, 9f);
                for (float age = PxMath.Wrap(t - born, D); age < life; age += D)
                {
                    float ang = e * a0 - 0.03f, x, y, vx, vy;
                    PxFireLib.Drift(6f, e * 2f, (float)Math.Cos(ang) * v, (float)Math.Sin(ang) * v,
                        age, 0f, -60f, 2f, 2f, out x, out y, out vx, out vy);
                    float sp = (float)Math.Sqrt(vx * vx + vy * vy);
                    if (sp <= 0.0001f) sp = 1f;
                    float k = 1f - age / life, L = l * (sp / 400f);
                    float ux = vx / sp, uy = vy / sp;
                    p.Line(x - ux * L, y - uy * L, x, y,
                        u => u > 0.6f ? (k > 0.5f ? _hot[0] : _hot[1]) : k > 0.5f ? _hot[2] : _hot[3]);
                }
            }

            // 唇边的喷射：白热、互相叠着的火舌，随咆哮抖动
            for (int i = 0; i < Jet.Length; i++)
            {
                int nb = ((int)s * 5 + i) * 17;
                float L = Jet[i][0] * Roar(t) * (0.85f + 0.2f * n(5f, nb, 0f)), aa = Jet[i][2] + Sway(t);
                PxFireLib.FlameBlade(p, 0f, 0f, (float)Math.Cos(aa), (float)Math.Sin(aa), L, Jet[i][1],
                    n(3f, nb + 3, 0f) * 3f, n, nb, _hot, PxFireLib.Layers, 0.5f, 1.5f);
            }

            // 前甩的火星边飞边落；远端腾起的余烬
            for (int i = 0; i < 40; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash((int)s + 300, i)));
                float born = r.Next() * D, d = r.Range(4f, 60f), e = r.Range(-1f, 1f);
                float v = r.Range(140f, 280f), life = r.Range(0.25f, 0.55f);
                for (float age = PxMath.Wrap(t - born, D); age < life; age += D)
                {
                    float ang = e * a0 * 1.8f - 0.12f, x, y, vx, vy;
                    PxFireLib.Drift(d, e * d * a0, (float)Math.Cos(ang) * v, (float)Math.Sin(ang) * v - 30f,
                        age, 0f, 190f, 2f, 2f, out x, out y, out vx, out vy);
                    PxFireLib.Spark(p, x, y, vx, vy, 1f - age / life, _sparks);
                }
            }
            for (int i = 0; i < 18; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash((int)s + 400, i)));
                float born = r.Next() * D, x0 = r.Range(50f, 100f), y0 = r.Range(-14f, 6f);
                float vx0 = r.Range(10f, 40f), vy0 = -r.Range(20f, 50f), life = r.Range(0.8f, 1.4f);
                float sz = r.Chance(0.2f) ? 2f : 1f, ph = r.Range(0f, 6.3f);
                for (float age = PxMath.Wrap(t - born, D); age < life; age += D)
                {
                    float x, y, vx, vy;
                    PxFireLib.Drift(x0, y0, vx0, vy0, age, 0f, -30f, 1.6f, 1.6f, out x, out y, out vx, out vy);
                    PxFireLib.Ember(p, x + 5f * ((float)Math.Sin(age * 2.3f + ph) - (float)Math.Sin(ph)), y,
                        1f - age / life, sz, _emb, age * 40f + ph);
                }
            }

            // 光：唇边一团爆闪，光顺锥体一路铺开，外圈一大片晕
            float kk = Roar(t);
            p.Glow(3f, 0f, 34f * kk, _glow, 0.75f * kk);
            p.Glow(3f, 0f, 10f, _hot[0], 0.55f);
            for (int d = 10; d < 126; d += 8) p.Glow(d, -d * 0.1f, 10f + d * 0.2f, _glow, 0.32f * kk * (1f - d / 150f));
            p.Glow(64f, -12f, 96f, _glow, 0.16f * kk);
        }
    }
}
