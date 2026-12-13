using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙卷风（上游 nature/tornado.js 的移植）：蛇形风漏斗绕转，顶部云盖翻滚、闪电明灭，落叶碎屑前后盘旋，脚边尘土翻涌。
    /// 196×168、原点 (98, 152)、时长 2s 循环。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 风带与落叶改编自 Sprite Fusion 的开源风暴（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTornado : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("tornado", "龙卷风",
            196, 168, 98, 152, 2f, 30, "ground");

        private const float SY = 0.28f;

        private readonly uint[] _c, _d, _l;
        private readonly float _fh;
        private float _t;

        public PxTornado() : this(null, null, null, 112f, 4) { }

        public PxTornado(uint[] palette, uint[] dust, uint[] leaves, float height, int seed)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#141221"), PxColor.Hex("#231f33"), PxColor.Hex("#36314a"), PxColor.Hex("#4d4762"),
                PxColor.Hex("#68617d"), PxColor.Hex("#8a839e"), PxColor.Hex("#b3adc4"), PxColor.Hex("#e2def0")
            }, 8);
            _d = PxColor.Fit(dust ?? new[]
            {
                PxColor.Hex("#2a2018"), PxColor.Hex("#4e3e2e"), PxColor.Hex("#76624a"), PxColor.Hex("#a08a6a"), PxColor.Hex("#cbb894")
            }, 5);
            _l = PxColor.Fit(leaves ?? new[]
            {
                PxColor.Hex("#4a200c"), PxColor.Hex("#a8541c"), PxColor.Hex("#e8962e"), PxColor.Hex("#ffd27a"),
                PxColor.Hex("#123818"), PxColor.Hex("#2f7a2a"), PxColor.Hex("#6cb83a"), PxColor.Hex("#c8f070")
            }, 8);
            _fh = height;
            _ = seed;
        }

        private float Ax(float u)
        {
            float ph = (PxMath.TAU * _t) / Meta.Duration;
            return 8.5f * (float)Math.Sin(ph - 2.6f * u) * (0.2f + 0.8f * u) + 3f * (float)Math.Sin(2f * ph + 1.3f - 4.5f * u) * u;
        }
        private float Rad(float u)
        {
            return 3f + 20f * (float)Math.Pow(u, 1.5f) + 17f * (float)Math.Pow(PxMath.Smooth(0.78f, 1f, u), 2f);
        }

        private void Cycle(int count, int seed, Func<PxMath.Rng, float> len, Action<float, float, PxMath.Rng, int> cb)
        {
            for (int i = 0; i < count; i++)
            {
                var R = new PxMath.Rng(seed + i * 131);
                float L = len(R);
                float ph = PxMath.Fract((_t / Meta.Duration) * count + i / (float)count);
                cb(ph * L, L, R, i);
            }
        }

        private void Body(PxPainter p, int seed)
        {
            for (int y = -(int)Math.Ceiling(_fh) + 2; y <= 0; y++)
            {
                float u = -y / _fh, cx = Ax(u), r = Rad(u);
                int K = 2 + (PxMath.Rand(y, seed) < 0.35f ? 1 : 0);
                float rot = (PxMath.TAU * K * _t) / Meta.Duration;
                float fade = Math.Min(1f, u * 8f + 0.25f) * (1f - PxMath.Smooth(0.9f, 1.02f, u));
                for (int x = (int)Math.Floor(cx - r); x <= (int)Math.Ceiling(cx + r); x++)
                {
                    float cc = (x + 0.5f - cx) / r;
                    if (Math.Abs(cc) > 1f) continue;
                    float n = PxNatureLib.TileNoise(((float)Math.Acos(cc) + rot) * 6f / PxMath.TAU, y * 0.34f, seed);
                    float v = -cc * 0.55f + 0.15f + n * 0.55f;
                    uint col = v > 0.6f ? _c[6] : v > 0.28f ? _c[5] : v > -0.05f ? _c[4] : v > -0.4f ? _c[3] : _c[2];
                    if (u < 0.3f) col = PxColor.Mix(col, _d[v > 0.3f ? 3 : v > -0.2f ? 2 : 1], 0.7f * (1f - u / 0.3f));
                    p.Blend(x, y, col, (0.14f + 0.36f * (float)Math.Sqrt(1f - cc * cc)) * fade);
                }
            }
        }

        private void Bands(PxPainter p, int seed, bool back)
        {
            for (int j = 0; j < 58; j++)
            {
                var R = new PxMath.Rng(seed + j * 17);
                float u = (j + R.Range(0.1f, 0.9f)) / 58f, K = R.Int(2, 4), span = R.Range(0.7f, 2.1f), lvl = R.Next();
                float cx = Ax(u), r = Rad(u) * R.Range(1.0f, 1.1f), y0 = -u * _fh, head = R.Range(0f, PxMath.TAU) + (PxMath.TAU * K * _t) / Meta.Duration;
                if (u > 0.97f) continue;
                for (float s = 0f; s <= span; s += 0.5f / Math.Max(2f, r))
                {
                    float th = head - s, sn = (float)Math.Sin(th);
                    if ((sn > 0f) == back) continue;
                    float k = s / span, x = cx + r * (float)Math.Cos(th), y = y0 + r * SY * sn;
                    bool lit = (float)Math.Cos(th) < 0.2f;
                    int i = lvl < 0.18f ? 2 : k < 0.15f && lvl > 0.55f ? 7 : k < 0.45f ? (lit ? 6 : 5) : lit ? 5 : 4;
                    if (back) i = Math.Max(1, i - 2);
                    if (k < 0.5f) p.Dot(x, y, _c[i]);
                    else p.Blend(x, y, _c[i], 2f * (1f - k));
                }
                if (!back && lvl > 0.6f && (float)Math.Sin(head) > 0f)
                {
                    float hx = cx + r * (float)Math.Cos(head), hy = y0 + r * SY * (float)Math.Sin(head);
                    p.Dot(hx, hy, PxColor.White);
                    p.Glow(hx, hy, 5f, _c[6], 0.3f);
                }
            }
        }

        private void Blob(PxPainter p, float cx, float cy, float rx, float ry, uint c, float a)
        {
            for (int y = (int)Math.Floor(cy - ry); y <= (int)Math.Ceiling(cy + ry); y++)
                for (int x = (int)Math.Floor(cx - rx); x <= (int)Math.Ceiling(cx + rx); x++)
                {
                    float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                    if (dx * dx + dy * dy <= 1f) p.Blend(x, y, c, a);
                }
        }

        private void Crown(PxPainter p, int seed, bool back, float flash)
        {
            float cx = Ax(1f), r = Rad(1f);
            Func<uint, uint> L = c => PxColor.Mix(c, _c[7], flash * 0.6f);
            float y0 = -_fh - 3f;
            if (back)
            {
                Blob(p, cx, y0 + 1f, r * 0.85f, 6f, _c[1], 0.6f);
                Blob(p, cx - 4f, y0 - 3f, r * 0.6f, 3.5f, L(_c[3]), 0.45f);
            }
            for (int j = 0; j < 16; j++)
            {
                var R = new PxMath.Rng(seed + j * 29);
                float rr = r * R.Range(0.4f, 1.15f), K = R.Int(1, 2), span = R.Range(1.4f, 2.8f);
                float head = R.Range(0f, PxMath.TAU) + (PxMath.TAU * K * _t) / Meta.Duration;
                float th0 = R.Range(3.2f, 6f), lift = R.Range(-4f, 3f) - (1f - rr / (r * 1.15f)) * 5f;
                for (float s2 = 0f; s2 <= span; s2 += 0.6f / rr)
                {
                    float th = head - s2, sn = (float)Math.Sin(th);
                    if ((sn > 0f) == back) continue;
                    float k = s2 / span, th2 = th0 * (float)Math.Sin(PxMath.PI * (float)Math.Pow(1f - k, 0.7f));
                    float x = cx + rr * (float)Math.Cos(th), y = y0 + lift + rr * SY * sn;
                    int T = Math.Max(1, (int)Math.Round(th2)), d = back ? 1 : 0;
                    bool lit = (float)Math.Cos(th) < 0.3f;
                    for (int i = 0; i < T; i++)
                    {
                        uint cc = i == 0 ? L(_c[(lit ? 6 : 5) - d]) : i == T - 1 && T > 2 ? _c[1] : L(_c[(i == 1 ? 4 : 3) - d]);
                        p.Blend(x, y - T / 2f + i, cc, (0.55f + 0.35f * (1f - k)) * (back ? 0.75f : 1f));
                    }
                }
            }
        }

        private void Debris(PxPainter p, int seed, bool back)
        {
            Cycle(24, seed, R => R.Range(1.3f, 1.95f), (age, life, R, i) =>
            {
                float k = age / life, sk = R.Range(0.15f, 0.3f), q = PxMath.Clamp((k - sk) / (1f - sk)), u = PxMath.Lerp(0.03f, 0.98f, (float)Math.Pow(q, 0.85f));
                float th = R.Range(0f, PxMath.TAU) + R.Range(2f, 3.2f) * PxMath.TAU * k, sn = (float)Math.Sin(th);
                if ((sn > 0f) == back) return;
                float fling = PxMath.Smooth(0.78f, 1f, q), inward = 1f - PxMath.Smooth(0f, sk, k), far = R.Range(26f, 44f);
                float rr = PxMath.Lerp(Math.Min(68f, Rad(u) * (1.12f + fling * 1.1f) + R.Range(2f, 7f)), far, inward);
                float x = Ax(u) + rr * (float)Math.Cos(th), y = Math.Min(-1f, -u * _fh + rr * SY * sn - fling * 8f);
                float a = Math.Min(1f, k * 8f) * (1f - PxMath.Smooth(0.85f, 1f, k));
                float kind = R.Next(), spin = R.Range(-14f, 14f) * age;
                int dk = back ? 1 : 0;
                if (kind < 0.62f)
                {
                    int o = R.Next() < 0.5f ? 0 : 4;
                    var pal = new[] { _l[o], _l[o + 1], _l[o + 2 - dk], _l[o + 3 - dk] };
                    PxNatureLib.DrawLeaf(p, x, y, R.Range(6f, 9f), R.Range(1.8f, 2.6f), spin, age * R.Range(5f, 10f), pal, a);
                }
                else if (kind < 0.8f)
                {
                    float ca = (float)Math.Cos(spin) * 2.5f, sa = (float)Math.Sin(spin) * 2.5f;
                    p.Line(x - ca, y - sa, x + ca, y + sa, back ? _l[0] : _l[1], a);
                    p.Dot(x + ca, y + sa, _l[2], a);
                }
                else
                    PxNatureLib.DrawRock(p, x, y, R.Range(1.6f, 2.6f), spin, PxNatureLib.StoneShape(R, 5), _c, a);
            });
        }

        private void Skirt(PxPainter p, int seed, bool back)
        {
            float cx0 = Ax(0f);
            Cycle(40, seed, R => R.Range(0.7f, 1.3f), (age, life, R, i) =>
            {
                float k = age / life, th = R.Range(0f, PxMath.TAU) + R.Range(5f, 9f) * age, sn = (float)Math.Sin(th);
                if ((sn > 0f) == back) return;
                float rr = 4f + k * R.Range(14f, 28f), x = cx0 + rr * (float)Math.Cos(th), y = -1.5f - k * R.Range(4f, 16f) + rr * 0.3f * sn;
                float s = R.Range(3f, 6f) * (0.6f + 0.8f * k);
                float a = Math.Min(1f, k * 6f) * (1f - k) * 0.6f;
                p.Disc(x, y + s * 0.2f, s, _d[back ? 1 : 2], a);
                p.Disc(x - s * 0.2f, y - s * 0.3f, s * 0.55f, _d[back ? 2 : 3], a * 0.8f);
            });
            if (back) return;
            Cycle(16, seed + 7, R => R.Range(0.35f, 0.6f), (age, life, R, i) =>
            {
                float th = R.Range(0f, PxMath.TAU), v = R.Range(25f, 55f), x = cx0 + (float)Math.Cos(th) * (4f + v * age);
                float y = (float)Math.Sin(th) * 2f - R.Range(40f, 80f) * age + 260f * age * age;
                if (y < 0.5f) p.Dot(x, Math.Min(0f, y), R.Next() < 0.5f ? _d[3] : _d[4], 1f - age / life);
            });
            for (int j = 0; j < 7; j++)
            {
                var R = new PxMath.Rng(seed + 3 + j * 31);
                float rr = R.Range(12f, 28f), th0 = R.Range(0f, PxMath.TAU) + (PxMath.TAU * 3f * _t) / Meta.Duration, span = R.Range(0.5f, 1.1f);
                for (float s = 0f; s < span; s += 0.6f / rr)
                {
                    float th = th0 - s;
                    p.Dot(cx0 + rr * (float)Math.Cos(th), 0.5f + rr * 0.18f * (float)Math.Sin(th), _d[s < span * 0.4f ? 3 : 2], 1f - s / span);
                }
            }
        }

        private float FlashAt()
        {
            float q = _t / Meta.Duration;
            return Math.Max(0f, 1f - Math.Abs(q - 0.62f) / 0.025f) + 0.6f * Math.Max(0f, 1f - Math.Abs(q - 0.69f) / 0.015f);
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float f = FlashAt();
            Skirt(p, 4 * 5 + 1, true);
            Crown(p, 4 * 7 + 2, true, f);
            Bands(p, 4 * 3 + 5, true);
            Debris(p, 4 * 11 + 3, true);
            Body(p, 4);
        }

        public void Draw(PxPainter p)
        {
            float f = FlashAt(), cx = Ax(1f);
            Bands(p, 4 * 3 + 5, false);
            Crown(p, 4 * 7 + 2, false, f);
            Skirt(p, 4 * 5 + 1, false);
            Debris(p, 4 * 11 + 3, false);
            p.GlowLine(Ax(0.1f), -_fh * 0.1f, cx, -_fh * 0.9f, 26f, _c[5], 0.08f);
            p.Glow(Ax(0f), -2f, 30f, _d[3], 0.12f);
            if (f > 0.05f)
            {
                var R = new PxMath.Rng(4 * 99 + (int)Math.Floor(_t / Meta.Duration * 7));
                var path = PxArc.Bolt(R, cx - 18f, -_fh - 6f, cx + 16f, -_fh + 2f, 0.3f, 3).ToArray();
                PxNatureLib.Polyline(p, path, f > 0.6f ? PxColor.White : _c[7], Math.Min(1f, f * 1.5f));
                p.Glow(cx, -_fh - 2f, 70f, _c[7], 0.45f * f);
            }
        }
    }
}
