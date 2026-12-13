using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火焰通用画法（上游 src/fx/fire/_lib.js 的移植）：火舌、火刃、火团、火苗屑、烟团、余烬、火星，
    /// 以及把粒子系统按特效自己的色阶重绘。所有几何都是在特效局部坐标里，跟着画笔镜像/旋转。
    /// </summary>
    public static class PxFireLib
    {
        /// <summary>火舌分层：[半宽占比, 高度占比, hot-first 色阶档位]，外圈暗红到白心。</summary>
        public static readonly float[][] Layers =
        {
            new[] { 1f, 1f, 6f }, new[] { 0.76f, 0.86f, 4f },
            new[] { 0.54f, 0.68f, 2f }, new[] { 0.3f, 0.42f, 0f }
        };

        /// <summary>大火舌：多两层橙、白心更小，免得光把形状洗白。</summary>
        public static readonly float[][] BigLayers =
        {
            new[] { 1f, 1f, 6f }, new[] { 0.8f, 0.9f, 5f }, new[] { 0.62f, 0.78f, 4f },
            new[] { 0.44f, 0.6f, 3f }, new[] { 0.26f, 0.4f, 1f }, new[] { 0.12f, 0.22f, 0f }
        };

        /// <summary>远侧火焰：整体再冷一档，暗红、深橙、金、黄。</summary>
        public static readonly float[][] BackLayers =
        {
            new[] { 1f, 1f, 7f }, new[] { 0.76f, 0.86f, 5f },
            new[] { 0.54f, 0.68f, 3f }, new[] { 0.3f, 0.42f, 2f }
        };

        public delegate float NoiseFn(float rate, float seed, float off);

        /// <summary>把「当前帧时间」固定进去的噪声：N(rate, seed, off) = noise(t*rate+off, seed)。</summary>
        public static NoiseFn NoiseAt(float t)
        {
            return (rate, seed, off) => PxMath.Noise(t * rate + off, (int)seed);
        }

        /// <summary>
        /// 循环特效的噪声（上游 noiseFor(D)）：整周期 D 秒首尾相接——把相位换成一个整数周期的重复噪声，
        /// D ≤ 0 时退化成普通噪声（一次性特效）。
        /// </summary>
        public static NoiseFn LoopNoiseAt(float t, float d)
        {
            if (d <= 0f) return NoiseAt(t);
            return (rate, seed, off) =>
            {
                int period = Math.Max(1, (int)Math.Round(rate * d));
                return PxMath.Pnoise((t / d) * period + off, period, (int)seed);
            };
        }

        /// <summary>
        /// 带加速度与线性阻力的抛体在 t 秒后的位置与速度（上游 drift）：加速度 (ax, ay) px/s²，
        /// 阻力 (kx, ky) 1/s。结果是 (x, y, vx, vy)。
        /// </summary>
        public static void Drift(float x, float y, float vx, float vy, float t, float ax, float ay, float kx, float ky,
            out float ox, out float oy, out float ovx, out float ovy)
        {
            Along(x, vx, ax, kx, t, out ox, out ovx);
            Along(y, vy, ay, ky, t, out oy, out ovy);
        }

        private static void Along(float x, float v, float a, float k, float t, out float px, out float pv)
        {
            if (k <= 0f)
            {
                px = x + v * t + 0.5f * a * t * t;
                pv = v + a * t;
                return;
            }
            float e = (float)Math.Exp(-k * t), vt = a / k;
            px = x + vt * t + ((v - vt) * (1f - e)) / k;
            pv = vt + (v - vt) * e;
        }

        /// <summary>地上一摊光（上游 floorLight）：以 (x, y) 为心的椭圆，中心 k 到边缘衰减到 0。</summary>
        public static void FloorLight(PxPainter p, float x, float y, float rx, float ry, uint c, float k)
        {
            if (k <= 0.004f || rx < 1f || ry < 0.5f) return;
            p.Shade(x - rx, y - ry, x + rx, y + ry, (px, py, o) =>
            {
                float dx = (px - x) / rx, dy = (py - y) / ry, d = dx * dx + dy * dy;
                if (d >= 1f) return;
                float f = 1f - (float)Math.Sqrt(d);
                o.L = c;
                o.K = f * f * k;
            });
        }

        /// <summary>火苗的呼吸：慢晃加快速爆闪，0.74~1。</summary>
        public static float Flicker(NoiseFn n, int s = 0)
        {
            return 0.74f + 0.16f * n(7.3f, 1 + s, 0f) + 0.1f * n(19f, 2 + s, 0f);
        }

        /// <summary>把暗→亮的色阶反转成 hot-first。</summary>
        public static uint[] HotFirst(uint[] f)
        {
            var h = new uint[f.Length];
            for (int i = 0; i < f.Length; i++) h[i] = f[f.Length - 1 - i];
            return h;
        }

        /// <summary>
        /// 一簇立在 (x, y) 的火舌：高 h、根部半宽 w、尖端横向偏 sx。
        /// 每一行的宽度与中心被噪声抖动，边缘才会跳；layers 决定内外几层。
        /// </summary>
        public static void FlameTongue(PxPainter p, float x, float y, float h, float w, float sx, NoiseFn n, int seed,
            uint[] hot, float[][] layers = null, float jit = 0.5f, float wob = 1.1f)
        {
            if (h < 1f) return;
            var ls = layers ?? Layers;
            for (int li = 0; li < ls.Length; li++)
            {
                float lw = ls[li][0], lh = ls[li][1];
                uint c = hot[(int)ls[li][2]];
                float L = h * lh;
                for (float r = 0f; r <= L; r += 1f)
                {
                    float u = r / Math.Max(1f, L);
                    float half = w * lw * (float)Math.Pow(1f - u, 0.85) * Math.Min(1f, (r + 1.5f) / 3.5f)
                                 + n(9f, seed, r * 0.45f) * jit;
                    if (half < 0.3f) continue;
                    float cx = x + sx * u * u * lh + n(4f, seed + 7, r * 0.2f) * u * wob;
                    int Y = (int)Math.Round(y - r);
                    int px0 = (int)Math.Round(cx - half), px1 = (int)Math.Round(cx + half);
                    for (int px = px0; px <= px1; px++) p.Px(px, Y, c);
                }
            }
        }

        /// <summary>沿任意方向 (ux, uy) 烧过去的火舌（喷射、吐息、彗尾），bend 是尖端侧偏像素。</summary>
        public static void FlameBlade(PxPainter p, float x, float y, float ux, float uy, float len, float w, float bend,
            NoiseFn n, int seed, uint[] hot, float[][] layers = null, float jit = 0.5f, float wob = 1.1f)
        {
            if (len < 1f) return;
            var ls = layers ?? Layers;
            float nx = -uy, ny = ux;
            for (int li = 0; li < ls.Length; li++)
            {
                float lw = ls[li][0], lh = ls[li][1];
                uint c = hot[(int)ls[li][2]];
                float L = len * lh;
                for (float r = 0f; r <= L; r += 0.5f)
                {
                    float u = r / Math.Max(1f, L);
                    float half = w * lw * (float)Math.Pow(1f - u, 0.85) * Math.Min(1f, (r + 1.5f) / 3.5f)
                                 + n(9f, seed, r * 0.45f) * jit;
                    if (half < 0.3f) continue;
                    float off = bend * u * u * lh + n(4f, seed + 7, r * 0.2f) * u * wob;
                    float cx = x + ux * r + nx * off, cy = y + uy * r + ny * off;
                    for (float q = -half; q <= half; q += 0.5f) p.Px(cx + nx * q, cy + ny * q, c);
                }
            }
        }

        /// <summary>
        /// 一颗火团（k=1 新生）：越老越往色阶冷端走，暗边、偏左上亮心、顶上一小簇舌、年轻时还有白心，带光。
        /// </summary>
        public static void FirePuff(PxPainter p, float x, float y, float k, float size, float frac, uint[] hot,
            float glowK = 0.18f, float tx = 0f, float ty = -1f)
        {
            float age = 1f - k;
            int n = hot.Length;
            float heat = Math.Min(0.999f, (float)Math.Pow(age, 0.62) + frac * 0.1f);
            int idx = Math.Min(n - 2, (int)Math.Floor(heat * (n - 1)));
            float r = size * (0.55f + 0.45f * Math.Min(1f, age * 7f)) * (1f - age * 0.55f);
            uint c = hot[idx];
            if (idx >= n - 2)
            {
                p.Disc(x, y, r, c, Math.Min(1f, k * 3f) * 0.85f);
                return;
            }
            p.Solid(x, y, r, hot[Math.Min(n - 1, idx + 2)]);
            if (r > 1.6f && ty > -0.99f) p.Solid(x + tx * r * 1.5f, y + ty * r * 1.5f, r * 0.3f, hot[Math.Min(n - 1, idx + 1)]);
            p.Solid(x - r * 0.16f, y - r * 0.22f, r * 0.78f, c);
            if (r > 1.6f) p.Solid(x + tx * r * 0.9f, y + ty * r * 0.9f, r * 0.42f, c);
            if (idx <= 3 && r > 1.8f) p.Solid(x - r * 0.28f, y - r * 0.34f, r * 0.36f, hot[Math.Max(0, idx - 1)]);
            if (idx < 6) p.Glow(x, y, r * 2.4f + 2f, c, glowK * k);
        }

        /// <summary>从火舌尖上撕下来的一小口火：红边黄心，边升边缩。</summary>
        public static void Lick(PxPainter p, float x, float y, float k, float s, uint[] hot)
        {
            float r = s * (0.4f + 0.6f * k);
            p.Solid(x, y, r + 0.6f, k > 0.5f ? hot[5] : hot[6]);
            if (k > 0.35f) p.Solid(x, y - 0.3f, r * 0.6f, k > 0.7f ? hot[2] : hot[4]);
        }

        private static uint RampAt(uint[] r, float t)
        {
            int i = (int)Math.Floor(t * r.Length);
            return r[PxMath.ClampInt(i, 0, r.Length - 1)];
        }

        /// <summary>一团烟（k=1 刚冒出来）：三个柔盘——本体、偏低偏实的核、年轻时顶部的受光面。</summary>
        public static void SmokePuff(PxPainter p, float x, float y, float k, float size, uint col = 0u, bool big = false, float aMul = 1f)
        {
            float age = 1f - k;
            float r = size * (0.65f + Math.Min(1f, age * 2.5f) * 0.45f + age * (big ? 0.5f : 0.4f));
            float a = Math.Min(1f, age * 12f) * Math.Min(1f, k * 2.4f) * (big ? 0.7f : 0.58f) * aMul;
            uint c = col != 0u
                ? PxColor.Mix(col, RampAt(PxParticles.SmokeRamp, age), age)
                : RampAt(PxParticles.SmokeRamp, age * 1.05f);
            p.Disc(x, y, r, c, a * 0.45f);
            p.Disc(x + r * 0.05f, y + r * 0.06f, r * 0.74f, c, a * 0.62f);
            if (age < 0.5f) p.Disc(x - r * 0.22f, y - r * 0.3f, r * 0.5f, PxColor.Mix(c, PxColor.White, 0.12f), a * 0.4f * (1f - age * 2f));
        }

        /// <summary>一颗余烬（k=1 刚飞出来）：按 cols [hot, warm, cool, rim] 降温，末期闪灭，自带光。</summary>
        public static void Ember(PxPainter p, float x, float y, float k, float size, uint[] cols, float phase)
        {
            if (k < 0.25f && Math.Sin(phase) < 0f) return;
            uint c = k > 0.6f ? cols[0] : k > 0.3f ? cols[1] : cols[2];
            if (size >= 2f)
            {
                uint rim = k > 0.45f ? cols[2] : cols[3];
                p.Px(x - 1f, y, rim); p.Px(x + 1f, y, rim); p.Px(x, y - 1f, rim); p.Px(x, y + 1f, rim);
                p.Px(x, y, c);
                p.Glow(x, y, 8f, c, 0.4f * k);
                return;
            }
            p.Px(x, y, c);
            if (size > 1.4f) p.Px(x, y + 1f, cols[3]);
            p.Glow(x, y, 3f + size, c, 0.35f * k);
        }

        /// <summary>一颗火星：沿速度方向拉长的拖尾，亮头冷尾，再点一团光。</summary>
        public static void Spark(PxPainter p, float x, float y, float vx, float vy, float k, uint[] cols)
        {
            float sp = (float)Math.Sqrt(vx * vx + vy * vy);
            if (sp <= 0.0001f) sp = 1f;
            float ux = vx / sp, uy = vy / sp, len = Math.Min(9f, 1f + sp * 0.022f);
            uint head = k > 0.6f ? cols[0] : k > 0.3f ? cols[1] : cols[2];
            p.Line(x - ux * len, y - uy * len, x - ux * len * 0.4f, y - uy * len * 0.4f, k > 0.5f ? head : cols[cols.Length - 1]);
            p.Line(x - ux * len * 0.45f, y - uy * len * 0.45f, x, y, head);
            p.Glow(x, y, 3f, head, 0.45f * k);
        }

        /// <summary>
        /// 用特效自己的 hot-first 色阶重绘粒子系统：先烟与背层，再火团，最后火星等前层。
        /// 火团不走粒子系统自带的色阶，改由 hot 重画，其它种类照旧。
        /// </summary>
        public static void SimDraw(PxPainter p, PxParticles ps, uint[] hot, string layer)
        {
            if (layer != "front") ps.Draw(p, "back", true);
            if (layer != "back") ps.Draw(p, "front", true);
            bool back = layer != "front";
            bool front = layer != "back";
            foreach (var q in ps.List)
            {
                if (q.Kind != PxKind.Fire || q.Delay > 0f) continue;
                bool isBack = (q.Flag & PxFlag.Back) != 0;
                if (isBack ? back : front) Puff(p, q, hot);
            }
        }

        private static void Puff(PxPainter p, PxParticle q, uint[] hot)
        {
            FirePuff(p, q.X, q.Y, q.K, q.Size, q.Seed % 1f, hot);
        }
    }
}
