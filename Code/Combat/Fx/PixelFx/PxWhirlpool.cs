using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 漩涡（上游 water/whirlpool.js 的移植）：俯视暗水旋入涡心，泡沫臂螺旋内收，
    /// 渐暗坠入深眼，远沿受光，泡沫碎点绕臂追入。128×84、原点 (64,42)、时长 3s 循环。
    /// 纯特效版本：无角色锚定层。旋流纹理（沿差动卷绕流线布丝、最亮点受光）改编自
    /// Sprite Fusion 开源黑洞特效（MIT，© 2026 Hugo Duprez）。移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxWhirlpool : IPxEffect, IPxDomainFieldEffect
    {
        /// <summary>漩涡半径（px）：按格拟合以本值为准。</summary>
        public float DiskRadiusPx { get { return R; } }

        public static readonly PxEffectMeta Meta = new PxEffectMeta("whirlpool", "漩涡",
            128, 84, 64, 42, 3f, 30, "dark");

        private const float R = 60f, SY = 0.6f, K = 2.4f, EYE = 0.16f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxWhirlpool() : this(null, 5) { }

        public PxWhirlpool(uint[] palette, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed;
        }

        private float Foam(float rho, float th, float ph)
        {
            float s = (float)Math.Log(Math.Max(rho, 0.02f));
            float a = th + K * s + ph * (float)Math.PI * 2f;
            float b = th + K * 1.35f * s + ph * (float)Math.PI * 2f * 2f;
            float one = (float)Math.Pow(0.5f + 0.5f * (float)Math.Cos(7f * a + 0.9f * (float)Math.Sin(3f * a + s * 4f)), 26);
            float two = (float)Math.Pow(0.5f + 0.5f * (float)Math.Cos(11f * b + 1.3f), 34) * 0.7f;
            float three = (float)Math.Pow(0.5f + 0.5f * (float)Math.Cos(17f * (th + K * 0.8f * s + ph * (float)Math.PI * 2f * 3f)), 30)
                * 0.8f * Math.Max(0f, 1f - (rho - EYE) * 2.2f);
            float dash = 0.55f + 0.45f * (float)Math.Sin(s * 22f - ph * (float)Math.PI * 2f * 4f + a * 2f);
            return (one + two + three) * dash;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float ph = _t / Meta.Duration, ry = R * SY;
            p.Shade(-R, -ry, R, ry, (x, y, o) =>
            {
                float dx = x / R, dy = y / ry, rho = (float)Math.Sqrt(dx * dx + dy * dy);
                if (rho > 1f) return;
                float th = (float)Math.Atan2(dy, dx);
                if (rho < EYE)
                {
                    float far = -dy / rho;
                    float wall = (rho / EYE - 0.35f) / 0.65f;
                    if (far > 0f) o.C = wall > 0.8f ? (far > 0.6f ? _c[5] : _c[4])
                        : wall > 0.45f ? _c[3] : wall > 0.15f ? _c[2] : _c[0];
                    else o.C = wall > 0.85f && far > -0.5f ? _c[2] : _c[0];
                    return;
                }
                float k = (rho - EYE) / (1f - EYE), fade = 1f - PxMath.Smooth(0.62f, 1f, k);
                p.Blend(x, y, k < 0.25f ? _c[0] : _c[1], (0.75f - 0.25f * k) * (1f - PxMath.Smooth(0.8f, 1f, k)));
                if (k > 0.3f && k < 0.8f)
                    p.Blend(x, y, _c[2], 0.18f * (float)Math.Sin((float)Math.PI * (k - 0.3f) / 0.5f));
                if (k < 0.035f)
                {
                    float g = 0.5f + 0.5f * (float)Math.Cos(th * 9f - ph * (float)Math.PI * 2f * 6f);
                    o.C = g > 0.7f ? PxColor.White : g > 0.3f ? _c[6] : _c[4];
                    return;
                }
                float I = Foam(rho, th, ph) * fade * Math.Min(1f, (k - 0.08f) * 4f)
                    * (0.45f + 0.55f * (float)Math.Sin((float)Math.PI * Math.Min(1f, k * 1.25f)));
                if (I > 0.12f)
                {
                    o.C = I > 0.75f ? PxColor.White : I > 0.45f ? _c[6] : I > 0.25f ? _c[5] : _c[4];
                    if (I > 0.25f) { o.L = _c[5]; o.K = 0.08f + 0.14f * Math.Min(1f, I); }
                }
            });

            PxScifiLib.Cycle(_t, Meta.Duration, 30, _seed, g => g.Range(1.2f, 2.2f), (age, life, r, i) =>
            {
                float u = age / life, rho = 0.8f - 0.62f * u * u;
                float a0 = r.Range(0f, (float)Math.PI * 2f), th = a0 - K * (float)Math.Log(rho);
                float ang = th - age * (1.5f + 2.2f / rho);
                float x = (float)Math.Cos(ang) * rho * R, y = (float)Math.Sin(ang) * rho * ry;
                float ang2 = ang + 0.12f / rho;
                float x2 = (float)Math.Cos(ang2) * rho * R, y2 = (float)Math.Sin(ang2) * rho * ry;
                if (u > 0.85f && r.Next() < (u - 0.85f) * 6f) return;
                p.Line(x2, y2, x, y, u < 0.2f ? _c[5] : u < 0.6f ? PxColor.White : _c[6]);
            });

            PxScifiLib.Cycle(_t, Meta.Duration, 8, _seed + 3, g => g.Range(0.25f, 0.45f), (age, life, r, i) =>
            {
                float rho = r.Range(0.35f, 0.8f), th = r.Range(0f, (float)Math.PI * 2f) - age * 2.5f;
                float k = (float)Math.Sin((float)Math.PI * age / life);
                float x = (float)Math.Cos(th) * rho * R, y = (float)Math.Sin(th) * rho * ry;
                if (Foam(rho, th, ph) < 0.35f) return;
                p.Px(x, y, PxColor.White);
                if (k > 0.55f)
                    foreach (var off in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                        p.Px(x + off.Item1, y + off.Item2, _c[6]);
                p.Glow(x, y, 5f, _c[5], 0.4f * k);
            });

            p.Glow(0, 0, R * 0.9f, _c[4], 0.2f);
            p.Glow(0, 0, R * EYE * 1.6f + 6f, _c[5], 0.28f);
            p.Glow(0, -ry * EYE * 0.8f, 14f, _c[5], 0.32f);
        }
    }
}
