using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 涟漪（上游 water/ripples.js 的移植）：一滴落进静水，低视角波纹逐道扩散，波峰迎光泛白、
    /// 近侧高光闪烁，渐渐归入平静。136×52、原点 (68,30)、时长 2s 循环。
    /// 纯特效版本：无角色锚定层。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxRipples : IPxEffect, IPxDomainFieldEffect
    {
        /// <summary>涟漪最大半径（px）：按格拟合以本值为准。</summary>
        public float DiskRadiusPx { get { return RMAX; } }

        public static readonly PxEffectMeta Meta = new PxEffectMeta("ripples", "涟漪",
            136, 52, 68, 30, 2f, 30, "ground");

        private const float SY = 0.26f, EVERY = 0.5f, LIFE = 2f, RMAX = 60f, PATCH = 64f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxRipples() : this(null, 2) { }

        public PxRipples(uint[] palette, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed;
        }

        private static float Radius(float a) => 2f + (RMAX - 2f) * PxMath.OutCubic(a / LIFE);

        private static float Power(float a) => (float)Math.Pow(1f - a / LIFE, 1.5f) * Math.Min(1f, a / 0.08f);

        private List<(float Age, int Index)> Alive()
        {
            var outp = new List<(float, int)>();
            for (int k = 0; k * EVERY < LIFE; k++)
            {
                float a = PxMath.Wrap(_t - k * EVERY, Meta.Duration);
                if (a < LIFE)
                {
                    int idx = (int)Math.Round(PxMath.Wrap(_t - a, Meta.Duration) / EVERY);
                    outp.Add((a, idx));
                }
            }
            return outp;
        }

        private void Surface(PxPainter p)
        {
            var rs = new List<(float R, float K, float W)>();
            foreach (var (a, _) in Alive()) rs.Add((Radius(a), Power(a), 3f + a * 2.2f));

            for (int Y = (int)Math.Floor(-PATCH * SY); Y < PATCH * SY; Y++)
            {
                float y = Y + 0.5f, z = y / SY;
                for (int X = (int)-PATCH; X < PATCH; X++)
                {
                    float x = X + 0.5f, r = (float)Math.Sqrt(x * x + z * z), e = r / PATCH;
                    if (e > 1f) continue;
                    float edge = 1f - PxMath.Smooth(0.6f, 1f, e);
                    p.Blend(x, y, _c[1], 0.55f * edge);
                    float slope = 0f;
                    foreach (var (R, k, w) in rs)
                    {
                        float d = r - R;
                        if (d > 2.2f * w || d < -2.2f * w) continue;
                        slope += k * (float)Math.Exp(-(d / w) * (d / w)) * -(float)Math.Sin(d * 1.15f) * 1.15f;
                    }
                    if (slope == 0f) continue;
                    float face = slope * (-(x * -0.55f + z * -0.84f) / Math.Max(1f, r));
                    if (face > 0.18f)
                        p.Blend(x, y, face > 0.6f ? _c[5] : _c[4], Math.Min(0.9f, (face - 0.18f) * 2.2f) * edge);
                    else if (face < -0.25f)
                        p.Blend(x, y, _c[0], Math.Min(0.8f, (-face - 0.25f) * 2f) * edge);
                }
            }
        }

        private void Rings(PxPainter p, int half)
        {
            foreach (var (a, i) in Alive())
            {
                float R = Radius(a), k = Power(a);
                PxWaterLib.Ring(p, 0, 0, R, SY, 0.85f * k, _c, new PxWaterLib.RingOpts
                {
                    N = 2, Gap = 3f + a * 1.4f, Half = half, Hot = a < 0.14f,
                    Glint = half > 0 && a > 0.1f ? k : 0f, Seed = i + 1, Wob = 0.4f + a * 1.1f
                });
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            Surface(p);
            Rings(p, -1);
        }

        public void Draw(PxPainter p)
        {
            Rings(p, 1);
            foreach (var (a, _) in Alive())
            {
                if (a < 0.08f)
                {
                    p.Px(0, 0, PxColor.White);
                    p.Px(-1, 0, _c[6]);
                    p.Px(1, 0, _c[6]);
                    p.Glow(0, 0, 8f, _c[5], 0.5f * (1f - a / 0.08f));
                }
                float b = a - 0.04f, h = 90f * b - 0.5f * 700f * b * b;
                if (b > 0f && h > 0f)
                {
                    p.Px(0, -h, PxColor.White);
                    p.Px(0, -h + 1, _c[5]);
                }
            }
            PxScifiLib.Cycle(_t, Meta.Duration, 10, _seed + 5, g => g.Range(0.25f, 0.45f), (age, life, r, i) =>
            {
                var all = Alive();
                float a = all.Count > 0 ? all[(int)Math.Floor(r.Next() * all.Count)].Age : 0f;
                float ang = r.Range(0.3f, (float)Math.PI - 0.3f);
                float R = Radius(a), k = (float)Math.Sin((Math.PI * age) / life) * Power(a);
                if (k < 0.15f || R < 6f) return;
                float x = (float)Math.Cos(ang) * R, y = (float)Math.Sin(ang) * R * SY;
                p.Px(x, y, PxColor.White);
                if (k > 0.5f)
                    foreach (var off in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                        p.Px(x + off.Item1, y + off.Item2, _c[6]);
                p.Glow(x, y, 5f, _c[5], 0.4f * k);
            });
            p.Glow(0, 0, 40f, _c[4], 0.14f);
            p.Glow(0, 0, 14f, _c[5], 0.12f);
        }
    }
}
