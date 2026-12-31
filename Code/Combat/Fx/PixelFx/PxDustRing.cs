using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 尘环（dust-ring）：贴地椭圆（sy≈0.32）尘环自中心向外掀起扩大（半径 8→44px），
    /// 右半弧更厚更亮（被推方向 +x 的偏置），环前缘带尘土与火星，外圈渐淡；中空不填。
    /// 112×72、原点 (56,44)、时长 1.2s、领域场（DiskRadiusPx=46）、定向（运行时按需镜像）。
    /// </summary>
    public sealed class PxDustRing : IPxEffect, IPxDomainFieldEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("dust-ring", "尘环",
            112, 72, 56, 44, 1.2f, 30, "ground");

        public float DiskRadiusPx { get { return 46f; } }

        private const float Sy = 0.32f;

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#fff3a6"), PxColor.Hex("#ffd28a"), PxColor.Hex("#ff9a3c"), PxColor.Hex("#ff5a2a"),
            PxColor.Hex("#c93416"), PxColor.Hex("#8a1c10"), PxColor.Hex("#4a1712"), PxColor.Hex("#2a0d08")
        };

        private sealed class Spark
        {
            public float Angle, Rad, T0, Size, Wob;
        }

        private readonly uint[] _c;
        private readonly uint _dust, _dustLit;
        private readonly List<Spark> _sparks = new List<Spark>();
        private readonly float _ph;
        private float _t;

        public PxDustRing() : this(null, 53) { }

        public PxDustRing(uint[] palette = null, int seed = 53)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _dust = PxColor.Hex("#6a5a52");
            _dustLit = PxColor.Mix(_dust, PxColor.White, 0.35f);
            _ph = seed * 0.7f;
            var r = new PxMath.Rng(seed);
            for (int i = 0; i < 8; i++)
            {
                _sparks.Add(new Spark
                {
                    Angle = (i / 8f) * PxMath.TAU + r.Range(-0.2f, 0.2f),
                    Rad = r.Range(0.85f, 1.05f),
                    T0 = r.Range(0.05f, 0.3f),
                    Size = r.Range(0.8f, 1.4f),
                    Wob = r.Range(0f, PxMath.TAU)
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Meta.Duration) _t = Meta.Duration;
        }

        private float RingRadius()
        {
            return 8f + 36f * PxMath.OutCubic(PxMath.Seg(_t, 0.05f, 0.75f));
        }

        private float RingPower()
        {
            return PxMath.Smooth(0f, 0.08f, _t) * (1f - PxMath.Smooth(0.7f, 1.1f, _t));
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            float power = RingPower();
            if (power <= 0.02f) return;
            float r = RingRadius();
            float w = 4.5f * (0.7f + 0.3f * PxMath.Seg(_t, 0.05f, 0.5f));

            p.Shade(-r - w, -r * Sy - w, r + w, r * Sy + w, (x, y, o) =>
            {
                if (y > 0f) return; // 贴地：只画地面以上
                float dy = y / Sy;
                float d = (float)Math.Sqrt(x * x + dy * dy);
                float g = (float)Math.Atan2(dy, x);
                float right = Math.Max(0f, (float)Math.Cos(g));
                float lumpy = 0.6f + 0.3f * (float)Math.Sin(5f * g + _ph)
                             + 0.18f * (float)Math.Sin(11f * g + _ph * 2.1f);
                float wt = w * lumpy * (0.7f + 0.6f * right);
                float off = Math.Abs(d - r);
                if (off > wt) return;
                float alpha = power * (0.5f + 0.5f * right) * (1f - (off / wt) * (off / wt));
                if (alpha <= 0.02f) return;
                o.C = right > 0.3f ? _dustLit : _dust;
                o.A = alpha;
            });

            // 环前缘夹带的火星，随环外扩、逐渐暗灭
            foreach (var sp in _sparks)
            {
                float age = _t - sp.T0;
                if (age < 0f || age > 0.6f) continue;
                float k = 1f - age / 0.6f;
                float rr = r * sp.Rad + age * 10f;
                float x = (float)Math.Cos(sp.Angle) * rr;
                float y = (float)Math.Sin(sp.Angle) * rr * Sy;
                if (y > -1f) y = -1f;
                uint head = k > 0.6f ? _c[1] : k > 0.3f ? _c[2] : _c[3];
                p.Dot(x, y, head, k);
                p.Glow(x, y, 3f, head, 0.3f * k);
            }
        }
    }
}
