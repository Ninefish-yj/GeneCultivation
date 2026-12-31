using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 汇流水线（flow-line，领域场）：贴地自原点向左右各淌出数条蜿蜒细水线，水头亮点沿线流到外缘，
    /// 随后线身变淡、水头缩成涟漪点消失。128×64、原点 (64,40)、时长 1.0s，对称无方向。
    /// 不填成一片水面。纯特效版本：无角色锚定层。
    /// </summary>
    public sealed class PxFlowLine : IPxEffect, IPxDomainFieldEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("flow-line", "汇流水线",
            128, 64, 64, 40, 1.0f, 30, "ground");

        public float DiskRadiusPx => 54f;

        private const int N = 6;
        private const float SY = 0.3f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        private readonly int[] _side;
        private readonly float[] _L, _delay;
        private readonly float[][] _wy;

        public PxFlowLine() : this(null, 31) { }

        public PxFlowLine(uint[] palette = null, int seed = 31)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed;

            _side = new int[N];
            _L = new float[N];
            _delay = new float[N];
            _wy = new float[N][];

            var rng = new PxMath.Rng(seed);
            for (int i = 0; i < N; i++)
            {
                _side[i] = i < 3 ? -1 : 1;
                _L[i] = rng.Range(40f, 52f);
                _delay[i] = i * 0.07f;
                _wy[i] = new float[4];
                for (int j = 0; j < 4; j++)
                    _wy[i][j] = rng.Range(-4.5f, 4.5f) * (0.4f + 0.6f * j / 3f);
            }
        }

        private void PointAt(int i, float f, out float x, out float y)
        {
            f = PxMath.Clamp(f);
            int seg = Math.Min(2, (int)Math.Floor(f * 3f));
            float uf = f * 3f - seg;
            float x0 = _side[i] * _L[i] * (seg / 3f);
            float x1 = _side[i] * _L[i] * ((seg + 1) / 3f);
            x = PxMath.Lerp(x0, x1, uf);
            y = PxMath.Lerp(_wy[i][seg], _wy[i][seg + 1], uf) * SY;
        }

        public void Update(float dt)
        {
            if (_t < Meta.Duration) _t += dt;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float overall = 1f - PxMath.Smooth(0.6f, 0.95f, _t);
            for (int i = 0; i < N; i++)
            {
                float e = _t - _delay[i];
                if (e < 0f) continue;
                float k = PxMath.Smooth(0f, 0.06f, e) * overall;
                if (k < 0.02f) continue;

                float grow = PxMath.Smooth(0f, 0.18f, e);
                float headFrac = PxMath.Smooth(0.05f, 0.33f, e);

                float pf = 0f;
                PointAt(i, 0f, out float px, out float py);
                for (float f = 0.08f; f <= grow + 0.001f; f += 0.08f)
                {
                    PointAt(i, f, out float x, out float y);
                    float fm = (pf + f) * 0.5f;
                    uint col = fm < 0.25f ? _c[2] : fm < 0.7f ? _c[4] : _c[6];
                    p.Line(px, py, x, y, col, k * 0.9f);
                    px = x; py = y; pf = f;
                }

                PointAt(i, headFrac, out float hx, out float hy);
                if (headFrac < 1f)
                {
                    p.Dot(hx, hy, PxColor.White, k);
                    p.Glow(hx, hy, 4f, _c[6], 0.35f * k);
                }
                else
                {
                    float tip = PxMath.Smooth(0.33f, 0.5f, e);
                    PxWaterLib.Ring(p, hx, 0.5f, 1.5f + 2.5f * tip, SY, 0.7f * k * (1f - tip), _c,
                        new PxWaterLib.RingOpts { N = 1, Seed = _seed + i });
                }
            }
        }
    }
}
