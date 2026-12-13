using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 落叶风暴（上游 nature/leaf-storm.js 的移植）：落叶沿上升螺旋绕卷，前后交错、翻转，裹在明亮风带里；脚边碎叶尘土旋卷。
    /// 112×104、原点 (56, 92)、时长 2.4s 循环。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层，含 UP/lean/crouch 姿态），此为无 actor 的纯特效版本。
    /// 落叶翻转改编自 Sprite Fusion 的开源落叶（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxLeafStorm : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("leaf-storm", "落叶风暴",
            112, 104, 56, 92, 2.4f, 30, "ground");

        private const float SY = 0.3f, TOP = 64f;

        private readonly uint[] _c, _l;
        private float _t;

        public PxLeafStorm() : this(null, null, 5) { }

        public PxLeafStorm(uint[] palette, uint[] leaves, int seed)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1a2420"), PxColor.Hex("#2e4038"), PxColor.Hex("#4a6656"), PxColor.Hex("#7a9a84"),
                PxColor.Hex("#b4d0b8"), PxColor.Hex("#eef8e8")
            }, 6);
            _l = PxColor.Fit(leaves ?? new[]
            {
                PxColor.Hex("#123818"), PxColor.Hex("#2f7a2a"), PxColor.Hex("#6cb83a"), PxColor.Hex("#c8f070"),
                PxColor.Hex("#4a2a08"), PxColor.Hex("#a8701c"), PxColor.Hex("#e8b42e"), PxColor.Hex("#fff09a"),
                PxColor.Hex("#3a1010"), PxColor.Hex("#9a2e1c"), PxColor.Hex("#e0642a"), PxColor.Hex("#ffb070")
            }, 12);
            _ = seed;
        }

        private static float RingR(float y) => 15f + 9f * PxMath.Clamp(-y / TOP);

        private void Cycle(int count, int seed, Func<PxMath.Rng, float> len, Action<float, float, PxMath.Rng> cb)
        {
            for (int i = 0; i < count; i++)
            {
                var R = new PxMath.Rng(seed + i * 131);
                float L = len(R);
                float ph = PxMath.Fract((_t / Meta.Duration) * count + i / (float)count);
                cb(ph * L, L, R);
            }
        }

        private void Leaves(PxPainter p, int seed, bool back)
        {
            Cycle(28, seed, g => g.Range(1.5f, 2.3f), (age, life, R) =>
            {
                float k = age / life, turns = R.Range(1.4f, 2.2f), th = R.Range(0f, PxMath.TAU) + turns * PxMath.TAU * k;
                float sn = (float)Math.Sin(th);
                if ((sn > 0f) == back) return;
                float y = -PxMath.Lerp(1f, TOP, (float)Math.Pow(k, 0.9f)) - R.Range(0f, 6f);
                float fling = PxMath.Smooth(0.75f, 1f, k), rr = RingR(y) * R.Range(0.85f, 1.15f) + fling * 22f;
                float x = (float)Math.Cos(th) * rr, yy = y + sn * rr * SY;
                float a = Math.Min(1f, k * 7f) * (1f - PxMath.Smooth(0.85f, 1f, k));
                float spin = R.Range(-9f, 9f) * age + th, fl = age * R.Range(5f, 11f);
                int o = R.Int(0, 2) * 4;
                var pal = back ? new[] { _l[o], _l[o], _l[o + 1], _l[o + 2] } : new[] { _l[o], _l[o + 1], _l[o + 2], _l[o + 3] };
                PxNatureLib.DrawLeaf(p, x, yy, R.Range(6.5f, 9f), R.Range(2.4f, 3.3f), spin, fl, pal, a);
                if (!back && Math.Abs((float)Math.Cos(fl)) > 0.97f)
                {
                    p.Px(x, yy, PxColor.White);
                    p.Glow(x, yy, 5f, _l[o + 3], 0.35f * a);
                }
            });
        }

        private void Wind(PxPainter p, int seed, bool back)
        {
            for (int j = 0; j < 16; j++)
            {
                var R = new PxMath.Rng(seed + j * 17);
                float y0 = -R.Range(4f, TOP - 4f), r = RingR(y0) * R.Range(1.0f, 1.25f), K = R.Int(2, 3), span = R.Range(1.1f, 2.4f);
                float head = R.Range(0f, PxMath.TAU) + (PxMath.TAU * K * _t) / Meta.Duration, rise = R.Range(-0.18f, 0.18f);
                for (float s = 0f; s <= span; s += 0.45f / r)
                {
                    float th = head - s, sn = (float)Math.Sin(th);
                    if ((sn > 0f) == back) continue;
                    float k = s / span, x = (float)Math.Cos(th) * r, y = y0 + sn * r * SY + (th - head) * rise * 4f;
                    uint cc = back ? (k < 0.3f ? _c[3] : _c[2]) : k < 0.06f && R.Next() < 0.5f ? PxColor.White : k < 0.15f ? _c[5] : k < 0.4f ? _c[4] : _c[3];
                    if (k < 0.45f) p.Dot(x, y, cc);
                    else p.Blend(x, y, cc, 1.6f * (1f - k));
                }
                if (!back && (float)Math.Sin(head) > 0f) p.Glow((float)Math.Cos(head) * r, y0 + (float)Math.Sin(head) * r * SY, 5f, _c[4], 0.25f);
            }
        }

        private void Swirl(PxPainter p, int seed, bool back)
        {
            Cycle(14, seed, g => g.Range(0.6f, 1.1f), (age, life, R) =>
            {
                float k = age / life, th = R.Range(0f, PxMath.TAU) + R.Range(6f, 9f) * age, sn = (float)Math.Sin(th);
                if ((sn > 0f) == back) return;
                float rr = R.Range(10f, 22f) + k * 8f, x = (float)Math.Cos(th) * rr, y = -1f - k * R.Range(2f, 8f) + sn * rr * 0.25f;
                float s = R.Range(2f, 3.5f) * (0.6f + k);
                p.Disc(x, y, s, back ? _c[2] : _c[3], (1f - k) * Math.Min(1f, k * 6f) * 0.3f);
            });
            for (int j = 0; j < 6; j++)
            {
                var R = new PxMath.Rng(seed + 9 + j * 23);
                float rr = R.Range(12f, 24f), th0 = R.Range(0f, PxMath.TAU) + (PxMath.TAU * 3f * _t) / Meta.Duration, span = R.Range(0.5f, 1f);
                for (float s = 0f; s < span; s += 0.6f / rr)
                {
                    float th = th0 - s;
                    if ((float)Math.Sin(th) > 0f == back) continue;
                    p.Dot((float)Math.Cos(th) * rr, 0.5f + rr * 0.2f * (float)Math.Sin(th), s < span * 0.4f ? _c[3] : _c[2], 1f - s / span);
                }
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            p.Glow(0f, -30f, 46f, _c[4], 0.12f);
            p.Glow(0f, -2f, 26f, _l[2], 0.12f);
            Swirl(p, 5 * 3 + 1, true);
            Wind(p, 5 * 5 + 2, true);
            Leaves(p, 5 * 7 + 3, true);
        }

        public void Draw(PxPainter p)
        {
            Swirl(p, 5 * 3 + 1, false);
            Wind(p, 5 * 5 + 2, false);
            Leaves(p, 5 * 7 + 3, false);
        }
    }
}
