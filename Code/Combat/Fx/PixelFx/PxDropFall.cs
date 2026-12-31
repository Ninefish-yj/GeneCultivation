using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水珠滴落（drop-fall）：一颗水珠自锚点上方约 3 格处拉长下落，落地溅起数粒小水花后落尽；
    /// 32×112、原点 (16,100)、时长 0.8s，无方向。落地处留一点白色高光与一圈极小涟漪。
    /// 纯特效版本：无角色锚定层。
    /// </summary>
    public sealed class PxDropFall : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("drop-fall", "水珠滴落",
            32, 112, 16, 100, 0.8f, 30, "ground");

        private const float G = 320f;
        private const float FALL_T = 0.4f;
        private const int SPLASH_N = 4;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        private readonly float[] _svx, _svy;
        private readonly int[] _ssize;

        public PxDropFall() : this(null, 23) { }

        public PxDropFall(uint[] palette = null, int seed = 23)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed;

            _svx = new float[SPLASH_N];
            _svy = new float[SPLASH_N];
            _ssize = new int[SPLASH_N];

            var rng = new PxMath.Rng(seed);
            for (int i = 0; i < SPLASH_N; i++)
            {
                _svx[i] = (i % 2 == 0 ? -1f : 1f) * rng.Range(16f, 36f);
                _svy[i] = rng.Range(35f, 60f);
                _ssize[i] = rng.Chance(0.4f) ? 2 : 1;
            }
        }

        public void Update(float dt)
        {
            if (_t < Meta.Duration) _t += dt;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            if (_t < FALL_T)
            {
                float u = _t / FALL_T;
                float y = -90f + 90f * PxMath.InQuad(u);
                float h = 5f + 3f * u;
                float w = 2f - u; // 泪滴 2px 宽拉长到 1px
                for (float yy = y - h; yy <= y; yy += 1f)
                {
                    float v = (yy - (y - h)) / h; // 0 尖端、1 底端
                    p.Blend(0f, yy, v < 0.3f ? _c[6] : _c[3], 0.95f);
                    if (w > 1.5f) p.Blend(w * 0.5f, yy, _c[4], 0.9f);
                }
                p.Dot(-0.4f, y - h * 0.5f, PxColor.White, 0.8f);
                p.Glow(0f, y, 6f, _c[5], 0.18f);
                return;
            }

            // 落地高光
            float la = (_t - FALL_T) / 0.15f;
            if (la < 1f)
            {
                p.Dot(0f, 0f, PxColor.White, 1f - la);
                p.Glow(0f, 0f, 5f, _c[6], 0.4f * (1f - la));
                PxWaterLib.Ring(p, 0f, 0.5f, 2f + 3f * la, 0.3f, 0.8f * (1f - la), _c,
                    new PxWaterLib.RingOpts { N = 1, Seed = _seed });
            }

            // 溅起的小水花：上抛后落回地面
            float a = _t - FALL_T;
            for (int i = 0; i < SPLASH_N; i++)
            {
                float h = _svy[i] * a - 0.5f * G * a * a;
                if (h <= 0f) continue;
                float x = _svx[i] * a;
                PxWaterLib.Bead(p, x, -h, _svx[i], -_svy[i] + G * a, _ssize[i], _c, 0.9f);
            }
        }
    }
}
