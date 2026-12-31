using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火星迸散（ember-motes）：锚点一簇细小火星向右上方迸散、飘移，亮→暗陆续熄灭；
    /// 前 0.25s 爆发，后半散尽。96×56、原点 (20,40)、时长 1.0s、定向（运行时按需镜像）。
    /// </summary>
    public sealed class PxEmberMotes : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("ember-motes", "火星迸散",
            96, 56, 20, 40, 1.0f, 30, "ground");

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#fff3a6"), PxColor.Hex("#ffd28a"), PxColor.Hex("#ff9a3c"), PxColor.Hex("#ff5a2a"),
            PxColor.Hex("#c93416"), PxColor.Hex("#8a1c10"), PxColor.Hex("#4a1712"), PxColor.Hex("#2a0d08")
        };

        private sealed class Mote
        {
            public float X0, Y0, VX, VY, Life, T0, Size, Wob;
        }

        private readonly uint[] _c;
        private readonly List<Mote> _motes = new List<Mote>();
        private float _t;

        public PxEmberMotes() : this(null, 11) { }

        public PxEmberMotes(uint[] palette = null, int seed = 11)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            var r = new PxMath.Rng(seed);
            int n = r.Int(10, 18);
            for (int i = 0; i < n; i++)
            {
                _motes.Add(new Mote
                {
                    T0 = r.Range(0f, 0.18f),
                    X0 = r.Range(-2f, 3f),
                    Y0 = r.Range(-4f, 0f),
                    VX = r.Range(34f, 72f),
                    VY = -r.Range(18f, 52f),
                    Life = r.Range(0.55f, 0.85f),
                    Size = r.Range(0.8f, 1.6f),
                    Wob = r.Range(0f, PxMath.TAU)
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Meta.Duration) _t = Meta.Duration;
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            // 起手锚点一小团暖光，很快收掉
            float flash = 1f - PxMath.Smooth(0f, 0.15f, _t);
            if (flash > 0.02f)
            {
                p.Glow(0f, -2f, 12f, _c[2], 0.3f * flash);
                p.Dot(0f, -1f, _c[1], flash);
            }

            foreach (var m in _motes)
            {
                float age = _t - m.T0;
                if (age < 0f || age > m.Life) continue;
                float k = 1f - age / m.Life;

                PxFireLib.Drift(m.X0, m.Y0, m.VX, m.VY, age, 0f, 18f, 1.1f, 1.4f,
                    out float x, out float y, out float vx, out float vy);
                // 轻微横向摆动，避免直线飞出
                x += (float)Math.Sin(age * 6f + m.Wob) * 1.5f * k;

                uint head = k > 0.6f ? _c[1] : k > 0.3f ? _c[2] : _c[3];
                // 短拖尾：上一帧位置一颗暗一点的火星
                if (age > 0.04f)
                {
                    PxFireLib.Drift(m.X0, m.Y0, m.VX, m.VY, age - 0.04f, 0f, 18f, 1.1f, 1.4f,
                        out float px, out float py, out _, out _);
                    p.Dot(px, py, _c[4], 0.5f * k);
                }
                p.Dot(x, y, head, k);
                if (m.Size > 1.2f)
                {
                    p.Dot(x + 1f, y, _c[3], 0.7f * k);
                    p.Dot(x - 1f, y, _c[3], 0.7f * k);
                }
                p.Glow(x, y, 3f + m.Size, head, 0.32f * k);
            }
        }
    }
}
