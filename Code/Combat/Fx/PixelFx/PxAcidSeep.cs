using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 酸雾渗开（acid-seep，领域场）：黄绿酸性雾自落点贴地缓慢外渗，地表陆续冒出酸气泡后破开，
    /// 边缘数缕酸雾向上升起，最后整团雾散淡出。160×88、原点 (80,56)、时长 1.6s，无方向。
    /// 纯特效版本：无角色锚定层。
    /// </summary>
    public sealed class PxAcidSeep : IPxEffect, IPxDomainFieldEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("acid-seep", "酸雾渗开",
            160, 88, 80, 56, 1.6f, 30, "ground");

        public float DiskRadiusPx => 70f;

        private const int BUBBLE_N = 11;
        private const int WISP_N = 3;
        private const float SY = 0.3f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        private readonly float[] _bx, _bdelay, _br;
        private readonly float[] _wx, _wdelay, _wrise, _wlife;

        private static uint[] AcidPalette() => new[]
        {
            PxColor.Hex("#2a3a1c"), PxColor.Hex("#33481e"), PxColor.Hex("#405c22"),
            PxColor.Hex("#6a8a2a"), PxColor.Hex("#8aa838"), PxColor.Hex("#b8d45a"),
            PxColor.Hex("#d4e878"), PxColor.Hex("#eef8b0")
        };

        public PxAcidSeep() : this(null, 41) { }

        public PxAcidSeep(uint[] palette = null, int seed = 41)
        {
            _c = PxColor.Fit(palette ?? AcidPalette(), 8);
            _seed = seed;

            _bx = new float[BUBBLE_N];
            _bdelay = new float[BUBBLE_N];
            _br = new float[BUBBLE_N];
            _wx = new float[WISP_N];
            _wdelay = new float[WISP_N];
            _wrise = new float[WISP_N];
            _wlife = new float[WISP_N];

            var rng = new PxMath.Rng(seed);
            for (int i = 0; i < BUBBLE_N; i++)
            {
                _bx[i] = rng.Range(-0.8f, 0.8f) * 40f;
                _bdelay[i] = rng.Range(0.2f, 0.8f);
                _br[i] = rng.Range(2f, 6f);
            }
            for (int i = 0; i < WISP_N; i++)
            {
                _wx[i] = (i % 2 == 0 ? -1f : 1f) * rng.Range(28f, 46f);
                _wdelay[i] = rng.Range(0.3f, 0.7f);
                _wrise[i] = rng.Range(10f, 20f);
                _wlife[i] = rng.Range(0.5f, 0.7f);
            }
        }

        public void Update(float dt)
        {
            if (_t < Meta.Duration) _t += dt;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float k = PxMath.Smooth(0f, 0.15f, _t) * (1f - PxMath.Smooth(1.2f, 1.6f, _t));
            if (k < 0.02f) return;

            float R = 10f + 54f * PxMath.OutCubic(PxMath.Smooth(0f, 0.6f, _t));

            // 外层酸雾：噪声驱动的不规则外缘
            p.Shade(-R, -R * SY, R, 0f, (x, y, o) =>
            {
                float dx = x / R, dy = y / (R * SY);
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                float n = PxMath.Noise2(x * 0.07f, y * 0.07f, _seed) * 0.22f;
                if (d > 1f + n) return;
                float edge = 1f - PxMath.Smooth(0.7f, 1f, d);
                o.C = d < 0.45f ? _c[5] : _c[3];
                o.A = k * 0.16f * edge;
            });
            // 内层亮雾
            p.Ellipse(0f, -R * 0.15f, R * 0.55f, R * 0.55f * SY, d => _c[6], k * 0.12f);

            // 酸气泡：冒出 → 鼓起 → 破开成环
            for (int i = 0; i < BUBBLE_N; i++)
            {
                float age = _t - _bdelay[i];
                if (age < 0f) continue;
                float sw = PxMath.OutCubic(Math.Min(1f, age / 0.18f));
                float pop = PxMath.Smooth(0.3f, 0.5f, age);
                float r = _br[i] * sw * (1f - 0.15f * pop);
                if (r < 0.5f) continue;
                float ba = k * (1f - pop);
                if (ba < 0.02f) continue;
                float by = -r * 0.4f;
                p.Circle(_bx[i], by, r, _c[5], 0.35f * ba);
                p.Dot(_bx[i] - r * 0.35f, by - r * 0.3f, PxColor.White, 0.8f * ba);
                p.Dot(_bx[i] - r * 0.1f, by - r * 0.45f, _c[7], 0.7f * ba);
                if (pop > 0f && pop < 1f)
                    PxWaterLib.Ring(p, _bx[i], 0.4f, r * (1f + pop), SY, 0.7f * (1f - pop) * k, _c,
                        new PxWaterLib.RingOpts { N = 1, Seed = _seed + i });
            }

            // 边缘上升的酸雾缕
            for (int i = 0; i < WISP_N; i++)
            {
                float age = _t - _wdelay[i];
                if (age < 0f || age > _wlife[i]) continue;
                float wu = age / _wlife[i];
                float h = _wrise[i] * PxMath.OutSine(wu);
                float wa = 0.35f * (float)Math.Sin(Math.PI * wu) * k;
                if (wa < 0.02f) continue;
                for (float v = 0f; v <= h; v += 1f)
                {
                    float f = h > 0f ? v / h : 0f;
                    float x = _wx[i] + (float)Math.Sin(v * 0.3f + age * 2f + i) * 1.5f * f;
                    p.Blend(x, -v, _c[5], wa);
                }
            }
        }
    }
}
