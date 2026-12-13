using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 日轮（上游 holy/sunburst）：白热核心裹在金冠里，长短光芒缓缓围转、呼吸起伏，高光沿长芒跑出、在芒尖眨灭。
    /// 128×128、原点 (64,64)、时长 4s 循环、暗色背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSunburst : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("sunburst", "日轮", 128, 128, 64, 64, 4f, 30, "dark");

        private const float Core = 4.5f;
        private const float Ring = 7.5f;
        private const float R0 = 9f;
        private const float T = 4f;

        private readonly uint[] _c;
        private readonly int _rays;
        private readonly int _seed;
        private float _t;

        public PxSunburst(uint[] palette = null, int rays = 8, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? PxHolyLib.Gold, 8);
            _rays = rays;
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        // 一根锥形芒：自半径 R0 伸到 R0+L，根白、渐到金，收成光
        private void Ray(PxPainter p, float a, float L, float w0, float k)
        {
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            float x1 = ca * (R0 + L), y1 = sa * (R0 + L);
            float pad = w0 + 1f;
            p.Shade(Math.Min(0f, x1) - pad, Math.Min(0f, y1) - pad, Math.Max(0f, x1) + pad, Math.Max(0f, y1) + pad,
                (x, y, o) =>
                {
                    float along = x * ca + y * sa - R0;
                    float u = along / L;
                    if (u < 0f || u > 1f) return;
                    float across = Math.Abs(-x * sa + y * ca);
                    float w = (w0 / 2f) * (1f - u * 0.85f) + 0.25f;
                    if (across > w) return;
                    bool spine = across < 0.5f;
                    bool rim = across > w - 0.6f && w > 0.9f;
                    o.C = spine ? (u < 0.4f ? PxColor.White : u < 0.75f ? _c[6] : _c[5])
                        : rim && u > 0.15f ? _c[3] : u < 0.3f ? _c[6] : u < 0.62f ? _c[5] : _c[4];
                    o.A = u < 0.72f ? k : k * (1f - (u - 0.72f) / 0.28f) * 1.2f;
                });
            p.GlowLine(ca * R0, sa * R0, ca * (R0 + L * 0.8f), sa * (R0 + L * 0.8f), 5f, _c[5], 0.16f * k);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int N = _rays * 2;
            float rot = (t / T) * ((2f * PxMath.TAU) / N);
            p.Glow(0f, 0f, 62f, _c[4], 0.3f + 0.06f * (float)Math.Sin((t / T) * PxMath.TAU * 2f));

            // 芒间的细光线
            for (int i = 0; i < N; i++)
            {
                float a = rot + ((i + 0.5f) * PxMath.TAU) / N;
                float L = 14f + 6f * (float)Math.Sin(a * 3f + (t / T) * PxMath.TAU);
                p.Line((float)Math.Cos(a) * (R0 + 1f), (float)Math.Sin(a) * (R0 + 1f),
                    (float)Math.Cos(a) * (R0 + L), (float)Math.Sin(a) * (R0 + L),
                    u => u < 0.3f ? _c[6] : _c[5], u => 0.7f - u * 0.8f);
            }

            // 长短相间的芒，呼吸起伏
            for (int i = 0; i < N; i++)
            {
                float a = rot + (i * PxMath.TAU) / N;
                bool longRay = i % 2 == 0;
                float breathe = 0.86f + 0.14f * (float)Math.Sin(a * 3f - (t / T) * PxMath.TAU * 2f);
                float L = (longRay ? 36f : 21f) * breathe;
                Ray(p, a, L, longRay ? 4f : 2.6f, 1f);
                if (longRay)
                {
                    float g = PxMath.Fract((t / T) * 2f + (a * 3f) / PxMath.TAU);
                    float r = R0 + g * L;
                    if (g < 0.9f)
                    {
                        p.Px((float)Math.Cos(a) * r, (float)Math.Sin(a) * r, PxColor.White);
                        p.Glow((float)Math.Cos(a) * r, (float)Math.Sin(a) * r, 5f, _c[6], 0.45f * (1f - g));
                    }
                    else PxSim.Sparkle(p, (float)Math.Cos(a) * (R0 + L), (float)Math.Sin(a) * (R0 + L),
                        1f + 3f * (float)Math.Sin(((g - 0.9f) / 0.1f) * (float)Math.PI), PxColor.White, _c[6], 0.5f);
                }
            }

            // 冠环与核心
            p.Shade(-Ring - 2f, -Ring - 2f, Ring + 2f, Ring + 2f, (x, y, o) =>
            {
                float d = (float)Math.Sqrt(x * x + y * y);
                if (d > Ring) return;
                float flick = 0.5f + 0.5f * (float)Math.Sin((float)Math.Atan2(y, x) * 5f + (t / T) * PxMath.TAU * 3f);
                o.C = d < Core ? PxColor.White : d < Core + 1.5f ? (flick > 0.6f ? PxColor.White : _c[6])
                    : flick > 0.5f ? _c[5] : _c[4];
            });
            p.Glow(0f, 0f, 16f, PxColor.White, 0.28f);

            // 周围明灭的星点
            PxPickupLib.Cycle(t, T, 10, _seed, g => g.Range(0.35f, 0.7f), (age, life, R, i) =>
            {
                float a = R.Range(0f, PxMath.TAU), d = R.Range(16f, 44f);
                float k = (float)Math.Sin((age / life) * (float)Math.PI);
                PxSim.Sparkle(p, (float)Math.Cos(a) * d, (float)Math.Sin(a) * d,
                    1f + 2.4f * k * R.Range(0.5f, 1f), PxColor.White, _c[5], 0.4f * k);
            });
        }
    }
}
