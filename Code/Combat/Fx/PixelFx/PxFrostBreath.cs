using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 霜息（上游 src/fx/ice/frost-breath.js 的移植）：朝右喷出的冰风锥——霜团翻涌膨胀下沉，
    /// 风 streak 穿流，冰晶翻落，嘴口白热。184×104、原点 (12, 50)、时长 1.2s 循环。
    /// 气团与 streak 配方改编自 Sprite Fusion 开源像素 VFX（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFrostBreath : IPxEffect
    {
        public const int FrameW = 184;
        public const int FrameH = 104;
        public const int FrameOx = 12;
        public const int FrameOy = 50;
        public const float Duration = 1.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("frost-breath", "霜息",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;
        private const float Sink = 9f;

        private readonly uint[] _C;
        private readonly float _spread;
        private readonly float _power;
        private readonly int _s;
        private float _t;

        public PxFrostBreath() : this(null, 0.21f, 1f, 11) { }

        public PxFrostBreath(uint[] palette, float spread, float power, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _spread = spread;
            _power = power;
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private void Puff(PxPainter p, float x, float y, float r, float a, float k, bool front)
        {
            var C = _C;
            uint body = front ? C[5] : C[4], cap = front ? C[7] : C[6];
            Func<float, float> Soft(float q) => d => q * (1f - d * d);
            p.Disc(x, y, r, body, Soft(a * 0.6f));
            p.Disc(x + r * 0.06f, y + r * 0.12f, r * 0.68f, PxColor.Mix(body, C[3], 0.3f), Soft(a * 0.5f));
            if (k < 0.55f) p.Disc(x - r * 0.25f, y - r * 0.3f, r * 0.5f, cap, Soft(a * 0.7f * (1f - k / 0.55f)));
            p.Glow(x, y, r * 1.7f, C[4], 0.1f * a);
        }

        /// <summary>风锥本体：湍流半透明冷空气，心口最亮；噪声每循环整滚一 tile，不接缝。</summary>
        private void Gust(PxPainter p)
        {
            var C = _C;
            float ph = _t / D, sp = (float)Math.Tan(_spread) * 1.08f; int S = _s;
            p.Each(2f, -46f, 170f, 46f, (x, y, sx, sy) =>
            {
                float u = x / 170f, hw = 2.5f + x * sp, yc = 7f * u * u, v = (y - yc) / hw;
                if (v * v >= 1f || u >= 1f) return;
                float n = PxIceLib.TileFbm(x * 0.055f - ph * 10f, (y - yc) * 0.15f + 7f, 10, 0, S, 2);
                float edge = (1f - v * v) * (u < 0.08f ? u / 0.08f : 1f) * (float)Math.Pow(1f - u, 0.8f);
                float d = PxMath.Clamp(0.5f + n * 1.3f + (1f - Math.Abs(v)) * 0.35f * (float)Math.Pow(1f - u, 1.5f)) * edge;
                if (d < 0.08f) return;
                p.BlendPx(sx, sy, d > 0.72f ? C[7] : d > 0.52f ? C[6] : d > 0.32f ? C[5] : C[4],
                    Math.Min(0.78f, d * 0.95f) * PxMath.Clamp((d - 0.08f) / 0.3f));
                if (d > 0.3f) p.Add(sx, sy, d > 0.6f ? C[6] : C[5], 0.2f * d);
            });
        }

        public void DrawBack(PxPainter p)
        {
            var C = _C;
            Gust(p);
            float sp = _spread;
            PxIceLib.Cycle(_t, D, 12, _s, g => g.Range(1f, 1.25f), (age, life, r, i) =>
            {
                float th = r.Range(-sp, sp), v = r.Range(170f, 230f) * _power;
                PxIceLib.Fly(3f, r.Range(-1f, 1f), v * (float)Math.Cos(th), v * (float)Math.Sin(th),
                    age, Sink, 1.4f, out float x, out float y);
                float k = age / life, rad = 2f + 12f * (float)Math.Pow(k, 0.75f);
                Puff(p, x, Math.Min(y, 40f - rad), rad,
                    0.75f * (float)Math.Pow(1f - k, 1.2f) * Math.Min(1f, age / 0.08f), k, false);
            });
        }

        public void Draw(PxPainter p)
        {
            var C = _C;
            float sp = _spread, ph = _t / D;
            p.GlowLine(4f, 0f, 120f, 6f, 24f, C[4], 0.26f);
            p.GlowLine(2f, 0f, 50f, 1f, 9f, C[6], 0.3f);
            p.Glow(60f, 4f, 44f, C[3], 0.16f);

            // 前排更亮的霜团，更小更快
            PxIceLib.Cycle(_t, D, 10, _s + 1, g => g.Range(0.7f, 0.95f), (age, life, r, i) =>
            {
                float th = r.Range(-sp * 0.8f, sp * 0.8f), v = r.Range(190f, 260f) * _power;
                PxIceLib.Fly(3f, r.Range(-1f, 1f), v * (float)Math.Cos(th), v * (float)Math.Sin(th),
                    age, Sink, 1.6f, out float x, out float y);
                float k = age / life, rad = 1.5f + 8f * (float)Math.Pow(k, 0.7f);
                Puff(p, x, Math.Min(y, 40f - rad), rad,
                    0.85f * (float)Math.Pow(1f - k, 1.3f) * Math.Min(1f, age / 0.06f), k, true);
            });

            // 裹挟的雪，摇曳
            PxIceLib.Cycle(_t, D, 18, _s + 2, g => g.Range(0.8f, 1.1f), (age, life, r, i) =>
            {
                float th = r.Range(-sp * 1.1f, sp * 1.1f), v = r.Range(120f, 190f);
                PxIceLib.Fly(4f, 0f, v * (float)Math.Cos(th), v * (float)Math.Sin(th),
                    age, Sink * 1.4f, 1.5f, out float x, out float y);
                float k = age / life, sw = (float)Math.Sin(age * 9f + r.Range(0f, PxMath.TAU)) * 1.5f;
                if (k < 0.85f || (age * 30f) % 2f < 1f)
                    p.Px(x, y + sw, r.Chance(0.5f) ? PxColor.White : C[6]);
            });

            // 风 streak：白头、浅身、冷尾
            PxIceLib.Cycle(_t, D, 26, _s + 3, g => g.Range(0.22f, 0.36f), (age, life, r, i) =>
            {
                float th = r.Range(-sp * 0.9f, sp * 0.9f), v = r.Range(280f, 380f);
                PxIceLib.Fly(6f, r.Range(-2f, 2f), v * (float)Math.Cos(th), v * (float)Math.Sin(th),
                    age, 0f, 0.9f, out float x, out float y);
                PxIceLib.FlyV(v * (float)Math.Cos(th), v * (float)Math.Sin(th), age, 0f, 0.9f, out float vx, out float vy);
                float s = (float)Math.Sqrt(vx * vx + vy * vy); if (s < 1e-6f) s = 1f; float L = 4f + s * 0.03f;
                float ux = vx / s, uy = vy / s, k = age / life;
                p.Line(x - ux * L, y - uy * L, x, y,
                    u => u > 0.8f ? PxColor.White : u > 0.4f ? C[6] : C[4],
                    u => (u > 0.35f ? 1f : u / 0.35f) * (k < 0.75f ? 1f : (1f - k) / 0.25f));
                p.Glow(x, y, 3f, C[5], 0.3f * (1f - k));
            });

            // 翻落的冰晶：短碎、白边、转身闪光
            PxIceLib.Cycle(_t, D, 9, _s + 4, g => g.Range(0.65f, 0.9f), (age, life, r, i) =>
            {
                float th = r.Range(-sp, sp), v = r.Range(150f, 230f);
                PxIceLib.Fly(5f, 0f, v * (float)Math.Cos(th), v * (float)Math.Sin(th),
                    age, Sink, 1.1f, out float x, out float y);
                float k = age / life;
                float a = r.Range(0f, PxMath.TAU) + age * r.Range(9f, 15f) * r.Sign();
                float L = r.Range(1.5f, 2.6f), ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                if (k > 0.85f && (age * 30f) % 2f < 1f) return;
                p.Line(x - ca * L, y - sa * L, x + ca * L, y + sa * L, C[5]);
                p.Px(x + ca * L, y + sa * L, PxColor.White);
                if ((float)Math.Cos(a * 2f) > 0.92f)
                {
                    p.Px(x + 1f, y, C[6]); p.Px(x - 1f, y, C[6]); p.Px(x, y + 1f, C[6]); p.Px(x, y - 1f, C[6]);
                    p.Px(x, y, PxColor.White);
                    p.Glow(x, y, 6f, C[5], 0.5f);
                }
                else p.Glow(x, y, 3f, C[5], 0.2f);
            });

            // 嘴口：白热心核，一口翻涌的冷流
            for (int i = 0; i < 3; i++)
            {
                float L = 9f + 6f * PxIceLib.LoopNoise(ph, 1.2f, _s + i * 7);
                float dy = (i - 1) * 1.4f;
                p.Line(2f, dy * 0.5f, 2f + L, dy,
                    u => u < 0.5f ? PxColor.White : C[6],
                    u => u < 0.6f ? 1f : 1f - (u - 0.6f) / 0.4f);
            }
            p.Ellipse(2.5f, 0f, 4.6f, 3f, C[6]);
            p.Ellipse(2f, 0f, 3f, 1.8f, PxColor.White);
            float fl = 0.85f + 0.15f * (float)Math.Sin(ph * PxMath.TAU * 3f);
            p.Glow(2f, 0f, 24f, C[5], 0.7f * fl);
            p.Glow(2f, 0f, 9f, PxColor.White, 0.5f * fl);
        }
    }
}
