using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流矢·余温矢（px-tech-liushi）：几何、火团/烟/火星配方、粒子数与速度、帧结构、时长逐字复用
    /// <see cref="PxFireball"/>，只把主色板换成火色、烟底换成暖灰。无自绘图元逻辑。
    /// 翻滚的白热头部拖着一条由火团冷却成烟的长尾，侧面撕出火焰冠、身后甩下余烬。
    /// 136×56、原点 (112, 28)、时长 1.2s 循环。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechLiushi : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 56;
        public const int FrameOx = 112;
        public const int FrameOy = 28;
        public const float Duration = 1.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-liushi", "流矢·余温矢",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;
        private const float Tau = (float)(Math.PI * 2.0);

        /// <summary>彗体：从头部往后扎的火舌 [长度, 半宽, y 偏移]。</summary>
        private static readonly float[][] Body =
        {
            new[] { 30f, 4.2f, 0f }, new[] { 23f, 4.4f, -1.6f },
            new[] { 22f, 4.4f, 1.6f }, new[] { 15f, 4.6f, 0f }
        };

        /// <summary>火焰冠：从头部往回剥的细火苗 [在头上的角度(0 是鼻尖), 长度, 半宽]。</summary>
        private static readonly float[][] Corona =
        {
            new[] { -1.3f, 6f, 1.1f }, new[] { -1.8f, 8f, 1.2f }, new[] { -2.3f, 7f, 1.1f },
            new[] { 1.3f, 6f, 1.1f }, new[] { 1.8f, 8f, 1.2f }, new[] { 2.3f, 7f, 1.1f }
        };

        private struct Puff
        {
            public float X0, Y, V, Vy, Fl, Sl, S, F;
            public bool Sm;
        }

        private readonly uint[] _hot;
        private readonly uint _glow;
        private readonly uint _smoke;
        private readonly uint[] _sparks;
        private readonly uint[] _emb;
        private readonly int _s;
        private readonly float _r0;
        private readonly float _v;
        private float _t;

        public PxTechLiushi() : this(null, 5f, 120f, 5) { }

        public PxTechLiushi(uint[] palette = null, float radius = 5f, float speed = 120f, int seed = 5)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#3A1008"), PxColor.Hex("#8F2B10"), PxColor.Hex("#C83E12"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#FFB05A"), PxColor.Hex("#FFE8C0"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#FFFFFF")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 9));
            _glow = PxColor.Mix(PxColor.Mix(_hot[3], _hot[4], 0.5f), PxColor.White, 0.25f);
            _smoke = PxColor.Mix(PxColor.Hex("#4A3A30"), _hot[6], 0.3f);
            _sparks = new[] { _hot[1], _hot[2], _hot[4], _hot[5] };
            _emb = new[] { _hot[1], _hot[2], _hot[4], _hot[6] };
            _s = seed;
            _r0 = radius;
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

        /// <summary>头部：轮廓翻滚、热量打旋的球，白心、被气流往后捋。</summary>
        private void Head(PxPainter p, float t, float hx, float hy)
        {
            uint[] h = _hot;
            int s = _s;
            float r0 = _r0, ph = t / D;
            p.Shade(hx - r0 * 2.4f, hy - r0 * 1.7f, hx + r0 * 1.5f, hy + r0 * 1.7f, (x, y, o) =>
            {
                x -= hx;
                y -= hy;
                float d = (float)Math.Sqrt(x * x + y * y), th = (float)Math.Atan2(y, x);
                float back = Math.Max(0f, -(float)Math.Cos(th)), a = th / Tau;
                float bump = 0.55f * PxMath.Pnoise(a * 9f + ph * 9f, 9, s)
                             + 0.35f * PxMath.Pnoise(a * 5f - ph * 10f, 5, s + 1);
                float rim = r0 * (1f + 0.55f * back * back) + bump;
                if (d > rim) return;
                float swirl = PxMath.Pnoise(a * 5f - ph * 10f + d * 0.45f, 5, s + 2);
                float heat = 1f - d / rim + 0.26f * swirl + 0.1f * (1f - back);
                // 迎风前沿：切过空气的一圈锋利热边
                if (rim - d < 1f && back < 0.3f)
                {
                    o.C = heat > 0.3f ? h[3] : h[5];
                    return;
                }
                o.C = heat > 0.74f ? h[0] : heat > 0.58f ? h[1] : heat > 0.42f ? h[2]
                    : heat > 0.27f ? h[4] : heat > 0.13f ? h[5] : h[6];
            });
        }

        public void Draw(PxPainter p)
        {
            float t = _t, s = _s, r0 = _r0, v = _v;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);
            float hx = n(3f, s + 50, 0f) * 0.5f, hy = n(2.5f, s + 51, 0f) * 0.7f;

            // 尾迹：从脑后甩出去、被头超过的火团；它们冷却、鼓胀、上浮，一部分烧成烟
            var fire = new List<float[]>();   // [age, x, y, 索引]
            var smoke = new List<float[]>();
            var puffs = new List<Puff>();
            for (int i = 0; i < 130; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash((int)s + 100, i)));
                float born = r.Next() * D;
                float fl = r.Range(0.22f, 0.55f);
                bool sm = r.Chance(0.55f);
                float x = -r.Range(2f, 24f);
                Puff q;
                q.X0 = x;
                q.Y = r.Range(-1f, 1f) * (r0 - 0.1f * -x);
                q.V = v * r.Range(0.3f, 0.6f);
                q.Vy = r.Range(-16f, 16f);
                q.Fl = fl;
                q.Sm = sm;
                q.Sl = r.Range(0.25f, 0.45f);
                q.S = r.Range(1.3f, 2.9f);
                q.F = r.Next() * 0.5f + 0.5f * (-x / 24f);
                float life = fl + (sm ? 0.45f : 0f);
                int idx = puffs.Count;
                puffs.Add(q);
                for (float age = PxMath.Wrap(t - born, D); age < life; age += D)
                {
                    float ta = Math.Min(age, fl), wx, yy, wvx, vyy;
                    PxFireLib.Drift(0f, q.Y, q.V, q.Vy, ta, 0f, -70f, 4.5f, 3f, out wx, out yy, out wvx, out vyy);
                    float px = x + wx - v * ta;
                    if (age < fl)
                    {
                        fire.Add(new[] { age, px, yy, idx });
                        continue;
                    }
                    if (!sm || age - fl > q.Sl) continue;
                    float sa = age - fl, sx, sy, svx, svy;
                    PxFireLib.Drift(px, yy, wvx - v, vyy * 0.6f - 6f, sa, v * 2f, -30f, 2f, 1.2f,
                        out sx, out sy, out svx, out svy);
                    smoke.Add(new[] { sa, sx, sy, idx });
                }
            }
            foreach (var q in smoke)
            {
                var pt = puffs[(int)q[3]];
                PxFireLib.SmokePuff(p, q[1], q[2], 1f - q[0] / pt.Sl, pt.S * 0.9f, _smoke);
            }
            fire.Sort((a, b) => b[0].CompareTo(a[0]));
            foreach (var f in fire)
            {
                var q = puffs[(int)f[3]];
                float u = f[0] / q.Fl;
                PxFireLib.FirePuff(p, f[1], f[2], 1f - u, q.S * (1f + 1.3f * u), q.F, _hot, 0.07f, -0.86f, -0.5f);
            }

            // 彗体：扎根在头里的火舌往后流；火焰冠在球面上舔
            for (int i = 0; i < Body.Length; i++)
            {
                float len = Body[i][0], w = Body[i][1], dy = Body[i][2];
                int nb = ((int)s * 5 + i) * 17;
                float L = len * (0.82f + 0.25f * n(4f, nb, 0f)) * (1f + 0.3f * Math.Max(0f, n(2.4f, nb + 3, 0f)));
                PxFireLib.FlameBlade(p, hx + 1f, hy + dy * 0.5f, -1f, dy * 0.02f, L, w * r0 / 5f,
                    n(3f, nb + 5, 0f) * 3f + dy, n, nb, _hot, PxFireLib.Layers, 0.5f, 1.1f + L * 0.05f);
            }
            for (int i = 0; i < Corona.Length; i++)
            {
                float a = Corona[i][0], len = Corona[i][1], w = Corona[i][2];
                int nb = ((int)s * 5 + i + 20) * 17;
                float L = len * (0.7f + 0.4f * (0.5f + 0.5f * n(6f, nb, 0f)));
                float ox = (float)Math.Cos(a) * r0 * 0.85f, oy = (float)Math.Sin(a) * r0 * 0.85f;
                float dx = (float)Math.Cos(a) * 0.55f - 1f, dy = (float)Math.Sin(a) * 0.55f;
                float l = (float)Math.Sqrt(dx * dx + dy * dy);
                PxFireLib.FlameBlade(p, hx + ox, hy + oy, dx / l, dy / l, L, w,
                    -Math.Sign(a) * 1.5f, n, nb, _hot, PxFireLib.Layers);
            }
            Head(p, t, hx, hy);

            // 从头部表皮蹭出的火星：一瞬即逝的炽亮短线
            for (int i = 0; i < 26; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash((int)s + 200, i)));
                float born = r.Next() * D;
                float a = r.Range(-2.4f, 2.4f), vv = r.Range(30f, 70f), life = r.Range(0.08f, 0.18f);
                for (float age = PxMath.Wrap(t - born, D); age < life; age += D)
                {
                    float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a), d = r0 * 0.9f + vv * age;
                    float x = hx + ca * d - v * 0.4f * age, y = hy + sa * d;
                    float k = 1f - age / life, L = 1f + 2f * k;
                    p.Line(x - ca * L + v * 0.02f, y - sa * L, x, y, k > 0.5f ? _hot[1] : _hot[3]);
                    p.Glow(x, y, 3f, _hot[2], 0.4f * k);
                }
            }
            // 甩在身后的余烬：头飞过去就落在后面，边冷边坠
            for (int i = 0; i < 30; i++)
            {
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash((int)s + 300, i)));
                float born = r.Next() * D;
                float x0 = -r.Range(2f, 16f), y0 = r.Range(-3f, 3f), vv = v * r.Range(0.3f, 0.8f);
                float vy0 = r.Range(-20f, 20f), life = r.Range(0.25f, 0.55f);
                bool big = r.Chance(0.25f);
                float ph = r.Range(0f, 6.3f);
                for (float age = PxMath.Wrap(t - born, D); age < life; age += D)
                {
                    float wx, y, wvx, vy;
                    PxFireLib.Drift(0f, y0, vv, vy0, age, 0f, 50f, 3f, 2f, out wx, out y, out wvx, out vy);
                    float x = x0 + wx - v * age, k = 1f - age / life;
                    if (big) PxFireLib.Ember(p, x, y, k, 2f, _emb, age * 40f + ph);
                    else PxFireLib.Spark(p, x, y, wvx - v, vy, k, _sparks);
                }
            }

            // 光：白热的心、暖晕、顺着尾迹流下去的光
            float fl2 = 0.85f + 0.15f * n(9f, s + 7, 0f);
            p.GlowLine(hx - 6f, hy, -50f, -2f, 12f, _glow, 0.2f * fl2);
            p.Glow(hx - 2f, hy, 42f, _glow, 0.42f * fl2);
            p.Glow(hx, hy, 13f, _hot[1], 0.3f * fl2);
        }
    }
}
