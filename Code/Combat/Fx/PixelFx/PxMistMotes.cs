using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水汽（mist-motes）：自锚点向右上方散出一小团低亮度水珠/雾点，缓缓飘散并在半秒内淡尽；
    /// 64×48、原点 (12,32)、时长 0.6s，可镜像。体量克制，不画成水柱。
    /// 纯特效版本：无角色锚定层。
    /// </summary>
    public sealed class PxMistMotes : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("mist-motes", "水汽",
            64, 48, 12, 32, 0.6f, 30, "ground");

        private const int COUNT = 9;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        private readonly float[] _x0, _y0, _vx, _vy, _life, _delay, _alpha;
        private readonly int[] _size;

        public PxMistMotes() : this(null, 11) { }

        public PxMistMotes(uint[] palette = null, int seed = 11)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed;

            _x0 = new float[COUNT];
            _y0 = new float[COUNT];
            _vx = new float[COUNT];
            _vy = new float[COUNT];
            _life = new float[COUNT];
            _delay = new float[COUNT];
            _alpha = new float[COUNT];
            _size = new int[COUNT];

            var rng = new PxMath.Rng(seed);
            for (int i = 0; i < COUNT; i++)
            {
                _delay[i] = rng.Range(0f, 0.08f);
                _life[i] = rng.Range(0.4f, 0.55f);
                _vx[i] = rng.Range(18f, 44f);
                _vy[i] = rng.Range(-26f, -6f);
                _x0[i] = rng.Range(-2f, 3f);
                _y0[i] = rng.Range(-3f, 0f);
                _size[i] = rng.Chance(0.5f) ? 1 : 2;
                _alpha[i] = rng.Range(0.45f, 0.8f);
            }
        }

        public void Update(float dt)
        {
            if (_t < Meta.Duration) _t += dt;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            for (int i = 0; i < COUNT; i++)
            {
                float age = _t - _delay[i];
                if (age < 0f || age > _life[i]) continue;
                float u = age / _life[i];
                float fade = PxMath.Smooth(0f, 0.12f, u) * (1f - PxMath.Smooth(0.55f, 1f, u));
                if (fade < 0.02f) continue;

                float x = _x0[i] + _vx[i] * age;
                float y = _y0[i] + _vy[i] * age * 0.85f;
                if (y > 0f) continue;

                uint col = i % 3 == 0 ? _c[6] : i % 3 == 1 ? _c[5] : _c[3];
                float a = _alpha[i] * fade;
                p.Disc(x, y, _size[i] == 1 ? 1.1f : 1.8f, col, a * 0.3f);
                p.Blend(x, y, col, a * 0.9f);
                if (_size[i] >= 2) p.Dot(x - 0.6f, y - 0.6f, PxColor.White, a * 0.6f);
                p.Glow(x, y, 3.5f, _c[5], 0.1f * a);
            }
        }
    }
}
