using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎原·Prairie Wildfire（px-tech-liaoyuan）：贴地宽幅铺开轮廓、漂浮亮点/火舌几何、节拍与帧结构、
    /// 4.0s 时长逐字复用 <see cref="PxPoisonCloud"/>，只把毒绿紫板换成赤橙板。无自绘图元逻辑。
    /// 贴地野火漫卷，地舌前卷、羽带盘旋上升、亮点漂浮。
    /// 256×100、原点 (128, 86)、时长 4s 循环、地面背景。
    /// 上游此处含 actor 骨骼与受光层；本移植仅画特效层。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechLiaoyuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-liaoyuan", "燎原·Prairie Wildfire",
            256, 100, 128, 86, 4.0f, 30, "ground");

        private sealed class Sheet
        {
            public float H, E, A, Dim, Flow;
            public int N;
            public bool Back;
        }
        private sealed class Tongue { public float S, Q, X, Ht; }

        private readonly uint[] _c;
        private readonly float _e;
        private readonly List<Sheet> _sheets = new List<Sheet>();
        private float _t;

        public PxTechLiaoyuan() : this(null, 1f, 3) { }

        public PxTechLiaoyuan(uint[] palette, float spread, int seed)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#331006"), PxColor.Hex("#7A2410"), PxColor.Hex("#C24A16"), PxColor.Hex("#FF7A26"),
                PxColor.Hex("#FFA846"), PxColor.Hex("#FFD29A"), PxColor.Hex("#FFF2D8"), PxColor.Hex("#FFFFFF")
            }, 8);
            _e = 96f * spread;
            _sheets.Add(new Sheet { H = 36f, E = 0.84f, A = 0.46f, Dim = 2, Flow = 4f, N = 2, Back = true });
            _sheets.Add(new Sheet { H = 26f, E = 0.96f, A = 0.5f, Dim = 1, Flow = 8f, N = 2, Back = true });
            _sheets.Add(new Sheet { H = 16f, E = 1.04f, A = 0.56f, Dim = 0, Flow = 8f, N = 3, Back = false });
            _ = seed;
        }

        private List<Tongue> Tongues(Sheet sh, float si, float ph)
        {
            var outp = new List<Tongue>();
            foreach (var s in new[] { -1f, 1f })
                for (int i = 0; i < sh.N; i++)
                {
                    float q = (ph + i / (float)sh.N + si * 0.17f + (s > 0 ? 0.5f / sh.N : 0f)) % 1f;
                    outp.Add(new Tongue { S = s, Q = q, X = s * _e * (0.3f + 0.82f * q), Ht = sh.H * (0.75f - 0.45f * q) });
                }
            return outp;
        }

        private float Height(Sheet sh, float si, float x, float ph, List<Tongue> T, int seed)
        {
            float ax = Math.Abs(x), env = 1f - PxMath.Smooth(0.5f, 1f, ax / (_e * sh.E));
            float r = PxNatureLib.TileNoise(ax * 0.07f - ph * sh.Flow, si * 3.7f, seed + (int)si);
            float h = sh.H * env * (0.55f + 0.45f * r);
            foreach (var g in T)
            {
                float behind = g.S * (g.X - x);
                if (behind < -1.5f || behind > 30f) continue;
                h = Math.Max(h, g.Ht * (float)Math.Sqrt(Math.Max(0f, 1f - behind / 30f)) * PxMath.Smooth(-1.5f, 1.5f, behind) * (1f - PxMath.Smooth(0.75f, 1f, g.Q)));
            }
            return h;
        }

        private void DrawSheet(PxPainter p, Sheet sh, float si, float t, int seed)
        {
            float ph = t / Meta.Duration;
            var T = Tongues(sh, si, ph);
            int d = (int)sh.Dim;
            int X = (int)Math.Ceiling(_e * 1.25f);
            for (int x = -X; x <= X; x++)
            {
                float H = Height(sh, si, x + 0.5f, ph, T, seed);
                if (H < 0.6f) continue;
                int top = -(int)Math.Round(H);
                for (int y = top; y <= 1; y++)
                {
                    float v = PxMath.Clamp(-y / H);
                    float streak = 0.7f + 0.3f * PxNatureLib.TileNoise(x * 0.05f - ph * sh.Flow * Math.Sign(x == 0 ? 1 : x), y * 0.55f, seed + 9 + (int)si);
                    float lv = v - (streak - 0.7f) * 0.6f;
                    uint c = y == top ? _c[Math.Max(1, 4 - d)] : lv < 0.16f ? _c[6 - d] : lv < 0.42f ? _c[5 - d] : lv < 0.68f ? _c[4 - d] : _c[Math.Max(1, 3 - d)];
                    p.Blend(x, y, c, sh.A * (y == top ? 0.65f : (0.6f + 0.4f * (1f - v)) * streak));
                }
            }
            foreach (var g in T)
            {
                float k = (float)Math.Sin(PxMath.PI * g.Q);
                if (k < 0.15f || g.Ht < 4f) continue;
                float r = 1.8f + g.Ht * 0.22f, cx = g.X - g.S * r * 0.6f, cy = -g.Ht * 0.72f;
                float spin = -g.S * g.Q * PxMath.TAU * 2.2f;
                for (float a = 0f; a < 4.6f; a += 0.1f)
                {
                    float rr = r * (1f - a * 0.12f), px = cx + g.S * (float)Math.Cos(spin + a) * rr, py = cy + (float)Math.Sin(spin + a) * rr, w = 1.6f * (1f - a / 6f);
                    for (float o = -w; o <= w; o += 0.8f)
                    {
                        float qx = px + g.S * (float)Math.Cos(spin + a) * o, qy = py + (float)Math.Sin(spin + a) * o;
                        p.Blend(qx, qy, o > w * 0.4f ? _c[5 - d] : _c[4 - d], sh.A * 0.75f * k * (1f - a / 5.5f));
                    }
                }
            }
        }

        private void Cycle(int count, int seed, Func<PxMath.Rng, float> len, Action<float, float, PxMath.Rng> cb)
        {
            for (int i = 0; i < count; i++)
            {
                var R = new PxMath.Rng(seed + i * 131);
                float L = len(R);
                float ph = PxMath.Fract((_t / Meta.Duration) * count + i / (float)count);
                float age = ph * L;
                cb(age, L, R);
            }
        }

        private void Plumes(PxPainter p, int seed)
        {
            Cycle(5, seed, R => R.Range(2.4f, 3.2f), (age, L, R) =>
            {
                float u = age / L;
                float x0 = R.Range(-0.55f, 0.55f) * _e, rise = R.Range(13f, 19f), len = R.Range(34f, 48f), ph = R.Range(0f, PxMath.TAU), amp = R.Range(3f, 5f);
                float head = 14f + rise * age, tail = Math.Max(10f, head - len), fade = PxMath.Smooth(0f, 0.15f, u) * (1f - PxMath.Smooth(0.5f, 1f, u));
                for (float h = tail; h <= head; h += 0.7f)
                {
                    float s = (h - tail) / Math.Max(1f, head - tail), tw = (float)Math.Cos(h * 0.22f + age * 2.4f + ph);
                    float w = 0.6f + 2.2f * Math.Abs(tw) * (1f - s * 0.5f);
                    float x = x0 + amp * (float)Math.Sin(h * 0.12f + age + ph) * (0.4f + s);
                    float a = fade * (float)Math.Sin(PxMath.PI * Math.Min(1f, s * 1.2f)) * 0.32f;
                    for (float o = -w; o <= w; o += 1f)
                        p.Blend(x + o, -h, tw > 0 ? (Math.Abs(o) < w * 0.5f ? _c[6] : _c[5]) : Math.Abs(o) < w * 0.5f ? _c[3] : _c[2], a);
                }
            });
        }

        private void Specks(PxPainter p, int seed)
        {
            Cycle(30, seed, R => R.Range(1.5f, 2.6f), (age, L, R) =>
            {
                float u = age / L, s = R.Sign();
                float x = s * (R.Range(0.05f, 0.7f) * _e + age * R.Range(6f, 14f));
                float y = -R.Range(2f, 20f) - (float)Math.Sin(age * R.Range(1.5f, 3f) + R.Next() * PxMath.TAU) * 2f;
                float a = Math.Min(1f, u * 5f) * Math.Min(1f, (1f - u) * 3f) * (0.6f + 0.4f * (float)Math.Sin(age * R.Range(6f, 10f) + R.Next() * PxMath.TAU));
                if (a < 0.1f) return;
                p.Dot(x, y, a > 0.7f ? _c[7] : _c[6], a * 1.3f);
                p.Glow(x, y, 4f, _c[6], 0.3f * a);
            });
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float pulse = 0.85f + 0.15f * (float)Math.Sin((PxMath.TAU * _t * 2f) / Meta.Duration);
            for (float x = -_e; x <= _e; x += 22f) p.Glow(x, -3f, 30f, _c[5], 0.14f * pulse * (1f - Math.Abs(x) / (_e * 1.3f)));
            for (int i = 0; i < 6; i++)
            {
                var R = new PxMath.Rng(3 + i * 7);
                float x = (float)Math.Sin((PxMath.TAU * _t) / Meta.Duration + R.Range(0f, PxMath.TAU)) * _e * R.Range(0.2f, 0.7f) + R.Range(-0.3f, 0.3f) * _e;
                float k = 0.6f + 0.4f * (float)Math.Sin((PxMath.TAU * _t * 3f) / Meta.Duration + i);
                p.Glow(x, -R.Range(4f, 10f), R.Range(14f, 22f), _c[6], 0.2f * k);
            }
            int si = 0;
            foreach (var sh in _sheets) if (sh.Back) { DrawSheet(p, sh, si, _t, 3); si++; }
        }

        public void Draw(PxPainter p)
        {
            Plumes(p, 3 * 7 + 2);
            int si = 0;
            foreach (var sh in _sheets) if (!sh.Back) { DrawSheet(p, sh, si, _t, 3); si++; }
            Specks(p, 3 * 11 + 5);
            p.Glow(0f, -6f, _e * 0.9f, _c[5], 0.1f);
        }
    }
}
