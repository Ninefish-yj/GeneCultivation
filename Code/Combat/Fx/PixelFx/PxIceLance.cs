using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 冰矛（上游 src/fx/ice/ice-lance.js 的移植）：一支朝右飞的多面冰矛——芯里跑一道光脉冲，
    /// 刀尖削下冷气环，霜皮剥落成尾迹，晶刺一路脱落。176×64、原点 (146, 32)、时长 0.8s 循环。
    /// 弹道配方改编自 Sprite Fusion 开源能量弹（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxIceLance : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 64;
        public const int FrameOx = 146;
        public const int FrameOy = 32;
        public const float Duration = 0.8f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("ice-lance", "冰矛",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;

        private readonly uint[] _C;
        private readonly float _L;
        private readonly int _s;
        private float _t;

        public PxIceLance() : this(null, 40f, 13) { }

        public PxIceLance(uint[] palette, float length, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _L = length;
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p) { }

        /// <summary>矛身：六边形截面侧视，顶缘白、上 facet 亮、脊亮、下 facet 冷、龙骨深、暗边。</summary>
        private void Spear(PxPainter p, float pulse, float glint)
        {
            const float T = 16f, H = 3.5f;
            float L = _L;
            float Half(float x) => x > -T ? H * (-x / T) + 0.3f
                : x < -L + 3f ? H * (0.7f + 0.3f * ((x + L) / 3f)) : H;

            p.Shade(-L - 1f, -H - 2f, 1f, H + 2f, (x, y, o) =>
            {
                if (x > 0 || x < -L) return;
                float h = Half(x);
                if (Math.Abs(y) > h + 0.5f)
                {
                    if (Math.Abs(y) < h + 1.5f) o.C = _C[1];
                    return;
                }
                float v = y / Math.Max(0.5f, h);
                if (x > -1.5f) { o.C = PxColor.White; return; }
                if (v > -0.3f && v < 0.35f && Math.Abs(x - pulse) < 2.5f) { o.C = PxColor.White; return; }
                if (v < -0.3f && Math.Abs(x - glint) < 1f) { o.C = PxColor.White; return; }
                o.C = v < -0.72f ? PxColor.White : v < -0.36f ? _C[6] : v < -0.18f ? _C[7]
                    : v < 0.38f ? _C[4] : v < 0.78f ? _C[2] : _C[1];
            });
        }

        public void Draw(PxPainter p)
        {
            float t = _t, L = _L, ph = t / D;
            var C = _C;

            // 尾迹：矛后收窄的霜带，里面积着冷光
            p.Each(-L - 100f, -12f, -L + 4f, 12f, (x, y, sx, sy) =>
            {
                float u = (-L + 4f - x) / 104f;
                float w = 4.5f * (float)Math.Pow(1f - u, 0.7f) + 0.5f
                    + 1.5f * (float)Math.Sin(u * 9f - ph * PxMath.TAU * 2f) * u;
                float v = Math.Abs(y) / w;
                if (v >= 1f) return;
                float a = (1f - v * v) * (float)Math.Pow(1f - u, 1.4f);
                if (a < 0.04f) return;
                p.BlendPx(sx, sy, v < 0.25f && u < 0.4f ? C[6] : v < 0.6f ? C[5] : C[4], a * 0.7f);
                if (a > 0.3f) p.Add(sx, sy, C[5], 0.12f * a);
            });
            p.GlowLine(-L - 60f, 0f, 0f, 0f, 14f, C[4], 0.22f);

            // 霜皮从矛身剥落成软团，留在身后
            PxIceLib.Cycle(t, D, 14, _s, g => g.Range(0.35f, 0.55f), (age, life, r, i) =>
            {
                float x0 = r.Range(-L + 2f, -8f);
                PxIceLib.Fly(x0, r.Range(-2.5f, 2.5f), -r.Range(150f, 230f), r.Sign() * r.Range(8f, 30f),
                    age, 0f, 2.2f, out float x, out float y);
                float k = age / life, rad = 1.2f + 5.5f * k, a = 0.5f * (float)Math.Pow(1f - k, 1.3f);
                p.Disc(x, y, rad, k < 0.3f ? C[6] : C[5], d => a * (1f - d * d));
                p.Glow(x, y, rad * 1.6f, C[4], 0.1f * (1f - k));
            });

            // 脱落的晶刺：短碎、翻卷、白边、闪一下、往后掉
            PxIceLib.Cycle(t, D, 9, _s + 1, g => g.Range(0.4f, 0.6f), (age, life, r, i) =>
            {
                PxIceLib.Fly(r.Range(-L, -6f), r.Range(-3f, 3f), -r.Range(170f, 260f), r.Range(-35f, 35f),
                    age, 60f, 1.2f, out float x, out float y);
                float k = age / life;
                float a = r.Range(0f, PxMath.TAU) + age * r.Range(10f, 18f) * r.Sign();
                float l = r.Range(1.2f, 2.2f), ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                if (k > 0.85f && (age * 30f) % 2f < 1f) return;
                p.Line(x - ca * l, y - sa * l, x + ca * l, y + sa * l, C[5]);
                p.Px(x + ca * l, y + sa * l, PxColor.White);
                if ((float)Math.Cos(a * 2f) > 0.9f)
                {
                    p.Px(x + 1f, y, C[6]); p.Px(x - 1f, y, C[6]); p.Px(x, y + 1f, C[6]); p.Px(x, y - 1f, C[6]);
                    p.Glow(x, y, 6f, C[5], 0.45f);
                }
            });

            // 速度线：上下掠过的气流
            PxIceLib.Cycle(t, D, 12, _s + 2, g => g.Range(0.16f, 0.26f), (age, life, r, i) =>
            {
                float y = r.Sign() * r.Range(4f, 13f);
                float x = r.Range(-20f, 0f) - age * r.Range(280f, 380f);
                float l = r.Range(6f, 16f), k = age / life;
                p.Line(x, y, x + l, y, u => u > 0.7f ? C[6] : C[4], u => u * (1f - k) * 1.4f);
            });

            // 冷气环从刀尖削下、沿矛身滑回：近弧亮、远弧暗
            for (int i = 0; i < 3; i++)
            {
                float q = (ph * 3f + i / 3f) % 1f;
                float x = -4f - q * (L + 20f), ry = 4.5f + q * 8f, rx = 1.2f + q * 2.6f;
                if (q > 0.8f) continue;
                for (int k = 0; k < 40; k++)
                {
                    float an = (k / 40f) * PxMath.TAU;
                    float px = x + (float)Math.Cos(an) * rx, py = (float)Math.Sin(an) * ry;
                    if (Math.Abs(py) < 4.6f && px > -L - 2f) continue;
                    p.Px(px, py, (float)Math.Cos(an) > 0 ? (q < 0.35f ? PxColor.White : C[6])
                        : q < 0.4f ? C[5] : C[4]);
                }
                p.GlowRing(x, 0f, ry * 0.75f, 3f, C[5], 0.14f * (1f - q));
            }

            // 矛尾冰羽：三片向后张开的碎刃
            var fletch = new[] { new[] { -1f, 10f, 4f }, new[] { 1f, 9f, 4f }, new[] { -0.2f, 6f, 3f } };
            foreach (var f in fletch)
                PxIceLib.Blade(p, -L + 3f, f[0] * 1.5f, -L + 3f - f[1], f[0] * (2f + f[1] * 0.5f), f[2], C);

            // 矛身：光脉冲穿脊到尖，高光沿顶滑回
            float pulse = -L + ((ph * 2f) % 1f) * (L + 6f);
            float glint = -((ph * 2f + 0.5f) % 1f) * L * 1.2f;
            Spear(p, pulse, glint);
            p.GlowLine(-L, 0f, 0f, 0f, 10f, C[4], 0.1f);
            p.Glow(pulse, 0f, 8f, C[6], 0.3f);
            p.Glow(0f, 0f, 8f, PxColor.White, 0.4f);
            p.Glow(-L * 0.4f, 0f, 30f, C[3], 0.16f);
        }
    }
}
