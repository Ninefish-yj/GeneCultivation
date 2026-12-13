using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暴风雪涡旋（上游 src/fx/ice/blizzard-vortex.js 的移植）：卷雪的风柱——风带绕漏斗爬升，
    /// 雪片与冰晶前后环绕，脚底翻雪，喉腔灌满冷光。128×116、原点 (64, 102)、时长 2s 循环。
    /// 前后分层配方改编自 Sprite Fusion 开源黑洞（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBlizzardVortex : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 116;
        public const int FrameOx = 64;
        public const int FrameOy = 102;
        public const float Duration = 2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("blizzard-vortex", "暴风雪涡旋",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Tilt = 0.24f;

        private readonly uint[] _C;
        private readonly float _H;
        private readonly int _s;
        private float _t;

        public PxBlizzardVortex() : this(null, 80f, 17) { }

        public PxBlizzardVortex(uint[] palette, float height, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _H = height;
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private float Radius(float h, float H) => 4f + 28f * (float)Math.Pow(PxMath.Clamp(h / H), 1.35f);

        private float Axis(float h, float H, float ph)
        {
            float k = h / H;
            return (5f * (float)Math.Sin(PxMath.TAU * ph + h * 0.05f)
                + 1.5f * (float)Math.Sin(PxMath.TAU * ph * 2f - h * 0.11f)) * k - 2f * k;
        }

        private void Streaks(PxPainter p, bool front)
        {
            var C = _C;
            float H = _H, ph = _t / D;
            PxIceLib.Cycle(_t, D, 58, _s + 9, g => g.Range(0.5f, 0.9f), (age, life, r, i) =>
            {
                float h0 = r.Range(2f, H), w = r.Range(8f, 12f) * (1.45f - h0 / H);
                float th = r.Range(0f, PxMath.TAU) + age * w, k = age / life;
                float fade = Math.Min(1f, age / 0.08f) * (k > 0.7f ? (1f - k) / 0.3f : 1f);
                float L = r.Range(0.7f, 1.5f), m = (float)Math.Ceiling(L / 0.07f);
                for (int j = 0; j <= m; j++)
                {
                    float a = th - j * 0.07f, s = (float)Math.Sin(a);
                    if (s >= 0 != front) continue;
                    float h = Math.Min(H + 4f, h0 + age * 16f - j * 0.25f);
                    float R = Radius(Math.Min(h, H), H) * (1f + Math.Min(0.3f, Math.Max(0f, h - H * 0.84f) * 0.03f));
                    float u = j / m;
                    float x = Axis(Math.Min(h, H), H, ph) + (float)Math.Cos(a) * R;
                    float y = -h + s * R * Tilt;
                    uint c = front ? (u < 0.15f ? PxColor.White : u < 0.5f ? C[6] : C[5])
                        : u < 0.3f ? C[5] : u < 0.6f ? C[4] : C[3];
                    p.Dot(x, y, c, fade * (u < 0.6f ? 1f : 1.5f - u * 1.2f) * (front ? 1f : 0.85f));
                }
            });
        }

        private void Body(PxPainter p, float ph)
        {
            var C = _C;
            float H = _H;
            p.Each(-44f, -H - 6f, 44f, 2f, (x, y, sx, sy) =>
            {
                float h = -y;
                if (h < 0 || h > H + 4) return;
                float R = Radius(h, H), dx = x - Axis(h, H, ph), u = dx / R;
                if (u * u >= 1f) return;
                float k = h / H, rim = (float)Math.Pow(Math.Abs(u), 3);
                float swirl = (float)Math.Sin((float)Math.Asin(u) * 3f - PxMath.TAU * ph * 2f + h * 0.2f) * 0.5f + 0.5f;
                float a = (0.07f + 0.24f * rim + 0.12f * swirl) * PxMath.Clamp((1f - Math.Abs(u)) / 0.18f)
                    * (k > 0.7f ? Math.Max(0f, (1f - k) / 0.3f) : 1f) * (h < 4 ? h / 4f : 1f);
                if (a < 0.03f) return;
                p.BlendPx(sx, sy, rim > 0.5f ? C[6] : swirl > 0.6f ? C[5] : C[4], a);
                if (rim > 0.3f || swirl > 0.75f)
                    p.Add(sx, sy, C[5], 0.16f * Math.Max(rim, swirl - 0.5f) * (1f - k * 0.5f));
            });
        }

        private void Orbiters(PxPainter p, bool front)
        {
            var C = _C;
            float H = _H, ph = _t / D;
            PxIceLib.Cycle(_t, D, 76, _s, g => g.Range(0.9f, 1.6f), (age, life, r, i) =>
            {
                float h0 = r.Range(0f, H * 0.6f), h = h0 + age * r.Range(14f, 30f), k = age / life;
                if (h > H + 8f) return;
                float w = r.Range(7f, 11f) * (1.5f - h / H);
                float th = r.Range(0f, PxMath.TAU) + age * w;
                float out_ = 1f + r.Range(0.05f, 0.3f) + Math.Min(0.35f, Math.Max(0f, h - H * 0.82f) * 0.04f);
                float R = Radius(Math.Min(h, H), H) * out_, s = (float)Math.Sin(th);
                if (s >= 0 != front) return;
                float x = Axis(Math.Min(h, H), H, ph) + (float)Math.Cos(th) * R;
                float y = -h + s * R * Tilt;
                bool big = i % 5 == 0;
                float fade = Math.Min(1f, age / 0.1f) * (k > 0.8f ? (1f - k) / 0.2f : 1f);
                if (fade <= 0f) return;
                float th2 = th - 0.25f;
                float x2 = Axis(Math.Min(h, H), H, ph) + (float)Math.Cos(th2) * R;
                float y2 = -h + 2f + (float)Math.Sin(th2) * R * Tilt;
                if (front)
                {
                    p.Line(x2, y2, x, y, u => u > 0.6f ? C[6] : C[4], u => u * fade);
                    p.Dot(x, y, big ? PxColor.White : r.Chance(0.5f) ? PxColor.White : C[6], fade);
                    if (big)
                    {
                        p.Dot(x + 1f, y, C[6], fade); p.Dot(x - 1f, y, C[6], fade);
                        p.Dot(x, y + 1f, C[6], fade); p.Dot(x, y - 1f, C[6], fade);
                        p.Glow(x, y, 5f, C[5], 0.35f * fade);
                    }
                }
                else
                {
                    p.Line(x2, y2, x, y, u => C[3], u => u * fade * 0.8f);
                    p.Dot(x, y, big ? C[5] : C[4], fade);
                }
            });
        }

        private void Foot(PxPainter p, bool front)
        {
            var C = _C;
            float ph = _t / D;
            PxIceLib.Cycle(_t, D, 12, _s + 5, g => g.Range(0.8f, 1.2f), (age, life, r, i) =>
            {
                float th = r.Range(0f, PxMath.TAU) + age * r.Range(4f, 6f);
                float R = 9f + age * r.Range(8f, 16f), s = (float)Math.Sin(th), k = age / life;
                if (s >= 0 != front) return;
                float x = Axis(0f, 1f, ph) + (float)Math.Cos(th) * R;
                float y = -2f - age * r.Range(4f, 10f) + s * R * 0.2f;
                float rad = 2f + 4f * k, a = 0.5f * (float)Math.Pow(1f - k, 1.2f) * Math.Min(1f, age / 0.1f);
                p.Disc(x, y, rad, front ? C[6] : C[5], d => a * (1f - d * d));
                p.Disc(x - rad * 0.25f, y - rad * 0.3f, rad * 0.5f, PxColor.White, d => a * 0.5f * (1f - d * d) * (1f - k));
            });
        }

        public void DrawBack(PxPainter p)
        {
            var C = _C;
            float ph = _t / D;
            for (int x = -30; x <= 30; x++)
            {
                float d = Math.Abs(x) / 30f;
                int hgt = (int)Math.Round((1f - d * d) * (1.5f + PxMath.Rand(x, 3) * 1.5f));
                for (int j = 0; j < hgt; j++) p.Px(x, -j, j == hgt - 1 ? PxColor.White : C[5]);
                p.Dot(x, 0f, C[6], 1f - d * 0.5f);
                p.Dot(x, 1f, C[4], 0.8f - d * 0.6f);
            }
            p.Glow(0f, -2f, 40f, C[4], 0.22f);
            Foot(p, false);
            Streaks(p, false);
            Orbiters(p, false);
        }

        public void Draw(PxPainter p)
        {
            var C = _C;
            float H = _H, ph = _t / D;
            Body(p, ph);
            p.Glow(Axis(H * 0.45f, H, ph), -H * 0.45f, 40f, C[4], 0.3f);
            p.Glow(Axis(H * 0.15f, H, ph), -H * 0.15f, 18f, C[5], 0.4f + 0.1f * (float)Math.Sin(PxMath.TAU * ph * 4f));
            p.Glow(Axis(H * 0.05f, H, ph), -3f, 10f, PxColor.White, 0.3f);
            Streaks(p, true);
            Orbiters(p, true);
            Foot(p, true);

            // 头顶甩出的雪，散成薄云
            PxIceLib.Cycle(_t, D, 10, _s + 3, g => g.Range(0.9f, 1.3f), (age, life, r, i) =>
            {
                float th = r.Range(0f, PxMath.TAU);
                float R = Radius(H, H) * (0.6f + age * 0.9f), k = age / life, rad = 3f + 6f * k;
                float Rc = Math.Min(R, 36f);
                float x = Axis(H, H, ph) + (float)Math.Cos(th) * Rc;
                float y = -H - 2f - age * 4f + (float)Math.Sin(th) * Rc * Tilt;
                float a = 0.24f * (1f - k) * Math.Min(1f, age / 0.15f);
                p.Disc(x, y, rad * 0.8f, C[6], d => a * (1f - d * d));
                p.Glow(x, y, rad * 1.5f, C[4], 0.08f * (1f - k));
            });
        }
    }
}
