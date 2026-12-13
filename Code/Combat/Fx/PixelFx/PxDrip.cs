using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 滴水（上游 water/drip.js 的移植）：水滴在湿石尖端肿胀、晃动吸光，缩颈脱落，被速度拉长
    /// 坠进水洼，啪地溅起白星、小三叶冠与回弹珠，留下双环。72×88、原点 (36,78)、时长 1.6s 循环。
    /// 纯特效版本：无角色锚定层。水滴精灵改编自 Sprite Fusion 开源血液（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDrip : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("drip", "滴水",
            72, 88, 36, 78, 1.6f, 30, "ground");

        private const float SY = 0.28f, G = 760f, LET = 0.78f, PRX = 20f;
        private const float REBOUND = 0.06f, BACK = 0.2f;

        private readonly uint[] _c;
        private readonly uint[] _st;
        private readonly uint[] _wet;
        private readonly float _h;
        private readonly bool _source;
        private readonly int _seed;
        private float _t;

        public PxDrip() : this(null, 62f, true, 1) { }

        public PxDrip(uint[] palette, float height, bool source, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _st = PxWaterLib.RockRamp();
            _wet = new[] { PxColor.Hex("#5d6a86"), PxColor.Hex("#9fb6d6") };
            _h = height;
            _source = source;
            _seed = seed;
        }

        private float LandAt(float H) => LET + (float)Math.Sqrt(2f * H / G);

        private void Dripstone(PxPainter p)
        {
            float H = _h, top = -H - 14f;
            p.Shade(-24f, top, 22f, -H + 0.5f, (x, y, o) =>
            {
                float under = top + 7f + (float)Math.Sin(x * 0.45f) * 1.2f
                    + (float)Math.Sin(x * 1.3f + 1f) * 0.6f - Math.Abs(x + 4f) * 0.12f;
                float cone = -H - Math.Abs(x) * 1.25f;
                float bottom = Math.Max(under, Math.Min(cone, -H));
                float span = x < 0 ? 24f : 22f;
                if (y > bottom || Math.Abs(x) > span - Math.Max(0f, top + 3f - y) * 4f) return;
                bool rim = y > bottom - 1f || Math.Abs(x) > span - 1f;
                float lx = (x + 24f) / 46f, v = (y - top) / 14f;
                o.C = rim ? _st[0]
                    : v < 0.25f ? _st[1]
                    : y > under && Math.Abs(x) < 6f ? (x < 0 ? _st[4] : _st[2])
                    : lx < 0.3f ? _st[4] : lx < 0.62f ? _st[3] : _st[2];
                if (!rim && Math.Abs(x - 9f - (y - top) * 0.4f) < 0.5f && v > 0.3f && v < 0.7f) o.C = _st[0];
            });
            for (int y = (int)(-H - 7f); y < (int)-H; y++)
                p.Px(-1, y, y > -H - 3f ? _wet[1] : _wet[0]);
            p.Px(-1, -H - 2, PxColor.White);
        }

        private void Puddle(PxPainter p)
        {
            float ry = PRX * SY;
            for (int Y = (int)Math.Floor(-ry); Y < ry; Y++)
            {
                float y = Y + 0.5f;
                for (int X = (int)-PRX; X < PRX; X++)
                {
                    float x = X + 0.5f, d = (x / PRX) * (x / PRX) + (y / ry) * (y / ry);
                    if (d > 1f) continue;
                    p.Blend(x, y, _c[1], 0.72f * Math.Min(1f, (1f - d) * 5f));
                }
            }
            for (int X = (int)-PRX + 3; X < (int)PRX - 3; X++)
            {
                float x = X + 0.5f, y = -(float)Math.Sqrt(Math.Max(0f, 1f - (x / PRX) * (x / PRX))) * ry;
                p.Dot(x, y + 0.5f, Math.Abs(x) < PRX * 0.5f ? _c[4] : _c[3], 0.95f);
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            Puddle(p);
            float land = LandAt(_h);
            float u = _t - land;
            if (u >= 0f)
                PxWaterLib.Ring(p, 0, 0, 2f + 17f * PxMath.OutCubic(u / 0.75f), SY, 1.1f * (1f - u / 0.75f), _c,
                    new PxWaterLib.RingOpts { N = 2, Gap = 2.5f, Half = -1, Seed = 1, Wob = 0.4f });
            float v = _t - land - REBOUND - BACK;
            if (v >= 0f)
                PxWaterLib.Ring(p, 0, 0, 1.5f + 9f * PxMath.OutCubic(v / 0.5f), SY, 0.9f * (1f - v / 0.5f), _c,
                    new PxWaterLib.RingOpts { N = 1, Half = -1, Seed = 2 });
        }

        public void Draw(PxPainter p)
        {
            if (_source) Dripstone(p);
            float H = _h, land = LandAt(H);
            if (_t < LET)
            {
                float k = _t / LET, r = 0.7f + 2.3f * PxMath.InQuad(k);
                float wob = 0.15f * (float)Math.Sin(_t * 26f) * k;
                float neck = PxMath.Smooth(0.82f, 1f, k) * 2.5f;
                float cy = -H + r + neck;
                if (neck > 0.2f) p.Line(0, -H, 0, cy - r, _c[5]);
                p.Ellipse(0, cy, r * (1f - wob), r * (1f + wob) + 0.3f * k, (d, a) =>
                    d > 0.72f ? ((float)Math.Cos(a) < 0 && (float)Math.Sin(a) < 0.3f ? _c[5] : _c[3])
                    : d < 0.35f && (float)Math.Cos(a) > 0 ? _c[6] : _c[4]);
                if (r > 1f) p.Px(-r * 0.4f, cy - r * 0.45f, PxColor.White);
                p.Glow(0, cy, 4f + r * 2f, _c[5], 0.14f + 0.14f * k);
            }
            else
            {
                float s = (_t - LET) / 0.15f;
                if (s < 1f)
                    p.Ellipse(0, -H + 0.8f, 1.2f * (1f - s * 0.6f), 1f + (float)Math.Sin(s * (float)Math.PI) * 0.8f, _c[4]);
            }
            float f = _t - LET;
            if (f > 0f && _t < land)
            {
                float y = -H + 3f + 0.5f * G * f * f, vy = G * f;
                PxWaterLib.Bead(p, 0, y, 0, vy, 3, _c);
                p.Glow(0, y, 6f, _c[5], 0.2f);
            }
            float u = _t - land;
            if (u >= 0f)
            {
                PxWaterLib.Ring(p, 0, 0, 2f + 17f * PxMath.OutCubic(u / 0.75f), SY, 1.1f * (1f - u / 0.75f), _c,
                    new PxWaterLib.RingOpts
                    { N = 2, Gap = 2.5f, Half = 1, Hot = u < 0.08f, Glint = u < 0.5f ? 1f - u * 2f : 0f, Seed = 1, Wob = 0.4f });
                if (u < 0.06f)
                {
                    p.Px(0, 0, PxColor.White);
                    p.Px(-1, 0, _c[6]);
                    p.Px(1, 0, _c[6]);
                    p.Glow(0, -1, 10f, _c[5], 0.5f * (1f - u / 0.06f));
                }
                foreach (var (vx, vh) in new[] { (-26f, 70f), (24f, 64f), (-6f, 90f) })
                {
                    float h = vh * u - 0.5f * G * u * u;
                    if (h > 0f && u < 0.3f) p.Px(vx * u, -h, u < 0.1f ? PxColor.White : _c[6]);
                }
                float r = u - REBOUND, hh = 52f * r - 0.5f * G * 0.5f * r * r * 2f;
                if (r > 0f && hh > 0f)
                {
                    p.Line(0, -1, 0, -hh + 1, _c[5]);
                    p.Circle(0, -hh, 1.1f, _c[6]);
                    p.Px(0, -hh - 1, PxColor.White);
                }
                float v = u - REBOUND - BACK;
                if (v >= 0f)
                    PxWaterLib.Ring(p, 0, 0, 1.5f + 9f * PxMath.OutCubic(v / 0.5f), SY, 0.9f * (1f - v / 0.5f), _c,
                        new PxWaterLib.RingOpts { N = 1, Half = 1, Seed = 2, Hot = v < 0.06f });
                p.Glow(0, 0, 18f, _c[4], 0.22f * (1f - PxMath.Clamp(u / 0.6f)));
            }
            float sh = (float)Math.Sin(_t * 20f) > 0f ? 0f : 1f;
            p.Px(-1 + sh, 2, _c[4]);
            if (f > 0f && _t < land)
            {
                float ry = 2f + 0.5f * G * f * f * 0.04f;
                p.Px(sh, Math.Min(4f, ry), _c[5]);
            }
            p.Glow(0, -H + 2, 8f, _c[5], 0.16f);
            p.Glow(0, 0, 26f, _c[3], 0.14f);
        }
    }
}
