using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚风卷·Blazing Gust（px-tech-fenfeng）：一道灼风在地面横向卷成水平涡盘，旋臂流线绕眼撕扯，
    /// 沿途甩出暖橙风丝与零星火星；不画竖直火柱、不画竖直漏斗。
    /// 128×84、原点 (64,42)、时长 3.0s 循环、30fps、地面底。
    /// 水平俯视螺旋涡盘几何复用 <see cref="PxWhirlpool"/>：旋臂按对数半径缠绕入眼；蓝涡板全换焚风暖橙，
    /// 去掉竖直柱体，另加少量横向风丝碎屑。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechFenfeng : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 84;
        public const int FrameOx = 64;
        public const int FrameOy = 42;
        public const float Duration = 3.0f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fenfeng", "焚风卷·Blazing Gust",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float R = 44f, SY = 0.42f, K = 2.4f, EYE = 0.16f;
        private const float CY = -3f;

        private sealed class Wisp
        {
            public float Born, Rho, A0, Life, Size;
        }

        private readonly uint[] _c;
        private readonly uint[] _emb;
        private readonly int _seed;
        private readonly List<Wisp> _wisps = new List<Wisp>();
        private readonly List<Wisp> _strands = new List<Wisp>();
        private float _t;

        public PxTechFenfeng(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#241A12"), PxColor.Hex("#6B3A18"), PxColor.Hex("#B5652A"),
                PxColor.Hex("#E89A3C"), PxColor.Hex("#F5C06A"), PxColor.Hex("#FBE7C4"),
                PxColor.Hex("#FFE26B"), PxColor.Hex("#FFF3A6"), PxColor.White
            }, 9);
            _emb = new[] { _c[7], _c[6], _c[4], _c[3] };
            _seed = seed;
            var r = new PxMath.Rng(seed);
            for (int i = 0; i < 24; i++)
            {
                _wisps.Add(new Wisp
                {
                    Born = r.Next() * D,
                    Rho = r.Range(0.35f, 0.85f),
                    A0 = r.Range(0f, PxMath.TAU),
                    Life = r.Range(0.9f, 1.8f),
                    Size = r.Range(1f, 2f)
                });
            }
            for (int i = 0; i < 10; i++)
            {
                _strands.Add(new Wisp
                {
                    Born = r.Next() * D,
                    Rho = r.Range(0.6f, 1f),
                    A0 = r.Range(0f, PxMath.TAU),
                    Life = r.Range(0.7f, 1.3f),
                    Size = r.Range(0.8f, 1.4f)
                });
            }
        }

        /// <summary>旋臂缠绕强度：对数半径上多道谐波卷出风臂，越靠眼越密。</summary>
        private float Foam(float rho, float th, float ph)
        {
            float s = (float)Math.Log(Math.Max(rho, 0.02f));
            float a = th + K * s + ph * PxMath.TAU;
            float b = th + K * 1.35f * s + ph * PxMath.TAU * 2f;
            float one = (float)Math.Pow(0.5f + 0.5f * (float)Math.Cos(7f * a + 0.9f * (float)Math.Sin(3f * a + s * 4f)), 26);
            float two = (float)Math.Pow(0.5f + 0.5f * (float)Math.Cos(11f * b + 1.3f), 34) * 0.7f;
            float three = (float)Math.Pow(0.5f + 0.5f * (float)Math.Cos(17f * (th + K * 0.8f * s + ph * PxMath.TAU * 3f)), 30)
                * 0.8f * Math.Max(0f, 1f - (rho - EYE) * 2.2f);
            float dash = 0.55f + 0.45f * (float)Math.Sin(s * 22f - ph * PxMath.TAU * 4f + a * 2f);
            return (one + two + three) * dash;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private void DrawWisps(PxPainter p, bool front)
        {
            float ry = R * SY;
            foreach (var w in _wisps)
            {
                float age = PxMath.Wrap(_t - w.Born, D);
                if (age > w.Life) continue;
                float u = age / w.Life;
                float rho = w.Rho * (1f - 0.62f * u);
                float ang = w.A0 - K * (float)Math.Log(Math.Max(rho, 0.05f)) - age * (1.6f + 2.2f / rho);
                if ((float)Math.Sin(ang) >= 0f != front) continue;
                float x = (float)Math.Cos(ang) * rho * R;
                float y = CY + (float)Math.Sin(ang) * rho * ry;
                float ang2 = ang + 0.12f / rho;
                float x2 = (float)Math.Cos(ang2) * rho * R;
                float y2 = CY + (float)Math.Sin(ang2) * rho * ry;
                float k = 1f - u;
                uint c = u < 0.2f ? _emb[0] : u < 0.55f ? _emb[1] : u < 0.8f ? _emb[2] : _emb[3];
                p.Line(x2, y2, x, y, c, k);
                if (front) p.Glow(x, y, 3f * w.Size, c, 0.3f * k);
            }
        }

        /// <summary>少量横向风丝：从盘的一侧掠到另一侧，贴着地面甩出去的撕扯碎屑。</summary>
        private void DrawStrands(PxPainter p, bool front)
        {
            foreach (var w in _strands)
            {
                float age = PxMath.Wrap(_t - w.Born, D);
                if (age > w.Life) continue;
                float u = age / w.Life;
                float x = -R * w.Rho + 2f * R * w.Rho * u;
                float y = CY + (float)Math.Sin(u * (float)Math.PI) * (2f + 2f * (float)Math.Sin(w.A0))
                    + (float)Math.Sin(age * 3f + w.A0) * 2f;
                if ((y < CY) != front) continue;
                float k = (float)Math.Sin((float)Math.PI * u);
                p.Line(x - 4f, y, x, y, _emb[2], 0.55f * k * w.Size);
                p.Dot(x, y, _emb[1], 0.7f * k * w.Size);
            }
        }

        public void DrawBack(PxPainter p)
        {
            PxFireLib.FloorLight(p, 0f, 0.5f, R * 0.85f, R * SY, _c[3], 0.22f);
            DrawWisps(p, false);
            DrawStrands(p, false);
        }

        public void Draw(PxPainter p)
        {
            float ph = _t / D, ry = R * SY;
            p.Shade(-R - 2f, CY - ry - 2f, R + 2f, CY + ry + 2f, (x, y, o) =>
            {
                float dx = x / R, dy = (y - CY) / ry;
                float rho = (float)Math.Sqrt(dx * dx + dy * dy);
                if (rho > 1f) return;
                float th = (float)Math.Atan2(dy, dx);
                if (rho < EYE)
                {
                    // 涡眼：近半（y<0）灼橙，远半沉进褐底
                    float near = -dy / Math.Max(rho, 0.001f);
                    o.C = near > 0f ? (near > 0.6f ? _c[3] : _c[2]) : _c[0];
                    return;
                }
                float k = (rho - EYE) / (1f - EYE);
                float fade = 1f - PxMath.Smooth(0.62f, 1f, k);
                p.Blend(x, y, k < 0.25f ? _c[0] : _c[1], (0.75f - 0.25f * k) * (1f - PxMath.Smooth(0.8f, 1f, k)));
                if (k > 0.3f && k < 0.8f)
                    p.Blend(x, y, _c[2], 0.18f * (float)Math.Sin((float)Math.PI * (k - 0.3f) / 0.5f));
                if (k < 0.035f)
                {
                    float g = 0.5f + 0.5f * (float)Math.Cos(th * 9f - ph * PxMath.TAU * 6f);
                    o.C = g > 0.7f ? _c[8] : g > 0.3f ? _c[6] : _c[4];
                    return;
                }
                float I = Foam(rho, th, ph) * fade * Math.Min(1f, (k - 0.08f) * 4f)
                    * (0.45f + 0.55f * (float)Math.Sin((float)Math.PI * Math.Min(1f, k * 1.25f)));
                if (I > 0.12f)
                {
                    o.C = I > 0.75f ? _c[8] : I > 0.45f ? _c[7] : I > 0.25f ? _c[6] : _c[5];
                    if (I > 0.25f) { o.L = _c[5]; o.K = 0.08f + 0.14f * Math.Min(1f, I); }
                }
            });

            DrawWisps(p, true);
            DrawStrands(p, true);

            p.Glow(0f, CY, R * 0.7f, _c[3], 0.18f);
            p.Glow(0f, CY, R * EYE * 1.6f + 6f, _c[6], 0.3f);
            p.Glow(0f, CY - ry * EYE * 0.8f, 12f, _c[6], 0.3f);
        }
    }
}
