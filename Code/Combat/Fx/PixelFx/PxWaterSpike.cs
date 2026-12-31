using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 潜针水刺（water-spike，领域场）：地面下斜刺出数根细长针状水柱，错峰冒出、保持微颤，
    /// 随后从尖端向根部碎成水珠落下；根部留一圈压扁小水纹。120×104、原点 (60,90)、时长 0.9s，可镜像。
    /// 纯特效版本：无角色锚定层。
    /// </summary>
    public sealed class PxWaterSpike : IPxEffect, IPxDomainFieldEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("water-spike", "潜针水刺",
            120, 104, 60, 90, 0.9f, 30, "ground");

        public float DiskRadiusPx => 52f;

        private const int N = 5;
        private const float G = 300f;
        private const float DEG = (float)(Math.PI / 180.0);

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        private readonly float[] _rootX, _len, _ang, _w0, _delay;
        private readonly float[] _dX, _dY, _dT0, _dVX;

        public PxWaterSpike() : this(null, 47) { }

        public PxWaterSpike(uint[] palette = null, int seed = 47)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed;

            _rootX = new float[N];
            _len = new float[N];
            _ang = new float[N];
            _w0 = new float[N];
            _delay = new float[N];

            var rng = new PxMath.Rng(seed);
            var dropsX = new System.Collections.Generic.List<float>();
            var dropsY = new System.Collections.Generic.List<float>();
            var dropsT = new System.Collections.Generic.List<float>();
            var dropsVX = new System.Collections.Generic.List<float>();

            for (int i = 0; i < N; i++)
            {
                _rootX[i] = rng.Range(-32f, 32f);
                _ang[i] = rng.Range(58f, 70f) * DEG;
                _len[i] = rng.Range(24f, 52f);
                _w0[i] = rng.Range(3f, 6f);
                _delay[i] = i * 0.07f;

                float[] fracs = { 0.25f, 0.55f, 0.85f };
                foreach (float f in fracs)
                {
                    dropsX.Add(_rootX[i] + (float)Math.Cos(_ang[i]) * _len[i] * f);
                    dropsY.Add(-(float)Math.Sin(_ang[i]) * _len[i] * f);
                    dropsT.Add(0.6f + f * 0.1f);
                    dropsVX.Add(rng.Range(-10f, 10f));
                }
            }

            _dX = dropsX.ToArray();
            _dY = dropsY.ToArray();
            _dT0 = dropsT.ToArray();
            _dVX = dropsVX.ToArray();
        }

        public void Update(float dt)
        {
            if (_t < Meta.Duration) _t += dt;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            for (int i = 0; i < N; i++)
            {
                float e = _t - _delay[i];
                if (e < 0f) continue;
                float grow = PxMath.OutCubic(PxMath.Clamp(e / 0.12f));
                float shatter = PxMath.Smooth(0.6f, 0.9f, _t);
                float Lv = _len[i] * grow * (1f - shatter);
                if (Lv < 1f) continue;

                float th = _ang[i];
                float dx = (float)Math.Cos(th) * Lv;
                float dy = -(float)Math.Sin(th) * Lv;
                float trem = (_t > 0.25f && _t < 0.6f) ? PxMath.Noise(_t * 18f, _seed + i) * 1.2f : 0f;
                float rx = _rootX[i];
                float tipX = rx + dx + trem;
                float tipY = dy;

                float vx = tipX - rx, vy = tipY;
                float vlen = (float)Math.Sqrt(vx * vx + vy * vy);
                float w0 = _w0[i];

                p.Shade(Math.Min(rx, tipX) - 1f, tipY - 1f, Math.Max(rx, tipX) + 1f, 1f, (x, y, o) =>
                {
                    float f = ((x - rx) * vx + y * vy) / (vlen * vlen);
                    if (f < 0f || f > 1f) return;
                    float px = rx + vx * f, py = vy * f;
                    float lat = Math.Abs((x - px) * (-vy / vlen) + (y - py) * (vx / vlen));
                    float w = w0 * (1f - 0.8f * f);
                    if (lat > w * 0.5f) return;
                    o.C = f < 0.25f ? _c[2] : f < 0.7f ? _c[4] : _c[7];
                    o.A = 0.95f;
                });

                PxWaterLib.Ring(p, rx, 0.5f, 3f + 2f * grow, 0.3f, 0.7f * (1f - shatter), _c,
                    new PxWaterLib.RingOpts { N = 1, Seed = _seed + i });
            }

            // 碎落水珠：尖端向根部依次掉落，末尾随淡出归零
            float da = 1f - PxMath.Smooth(0.8f, 0.9f, _t);
            for (int d = 0; d < _dX.Length; d++)
            {
                float age = _t - _dT0[d];
                if (age < 0f) continue;
                float x = _dX[d] + _dVX[d] * age;
                float y = _dY[d] + 0.5f * G * age * age;
                if (y > 0f) continue;
                PxWaterLib.Bead(p, x, y, _dVX[d], G * age, 1, _c, 0.85f * da);
            }
        }
    }
}
