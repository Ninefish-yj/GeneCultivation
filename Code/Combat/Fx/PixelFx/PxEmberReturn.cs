using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余温回卷（ember-return）：右侧锚点的火星朝 −x（攻击者方向）缓慢回收飘走，带轻微上飘与尾迹，
    /// 逐渐变小变暗。8–14 粒。96×56、原点 (68,40)、时长 1.0s、定向（运行时镜像后朝 +x）。
    /// </summary>
    public sealed class PxEmberReturn : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("ember-return", "余温回卷",
            96, 56, 68, 40, 1.0f, 30, "ground");

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#fff3a6"), PxColor.Hex("#ffd28a"), PxColor.Hex("#ff9a3c"), PxColor.Hex("#ff7a2a"),
            PxColor.Hex("#c93416"), PxColor.Hex("#8a1c10"), PxColor.Hex("#4a1712"), PxColor.Hex("#2a0d08")
        };

        private sealed class Mote
        {
            public float X0, Y0, VX, VY, Life, T0, Size, Wob;
        }

        private readonly uint[] _c;
        private readonly List<Mote> _motes = new List<Mote>();
        private float _t;

        public PxEmberReturn() : this(null, 37) { }

        public PxEmberReturn(uint[] palette = null, int seed = 37)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            var r = new PxMath.Rng(seed);
            int n = r.Int(8, 14);
            for (int i = 0; i < n; i++)
            {
                _motes.Add(new Mote
                {
                    T0 = r.Range(0f, 0.22f),
                    X0 = r.Range(-2f, 4f),
                    Y0 = r.Range(-6f, -1f),
                    VX = -r.Range(14f, 34f),
                    VY = -r.Range(4f, 12f),
                    Life = r.Range(0.6f, 0.9f),
                    Size = r.Range(0.8f, 1.5f),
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
            foreach (var m in _motes)
            {
                float age = _t - m.T0;
                if (age < 0f || age > m.Life) continue;
                float k = 1f - age / m.Life;

                PxFireLib.Drift(m.X0, m.Y0, m.VX, m.VY, age, 0f, -8f, 1.4f, 1.2f,
                    out float x, out float y, out float vx, out float vy);
                x += (float)Math.Sin(age * 4f + m.Wob) * 1.2f * k;
                if (y > -1f) y = -1f;

                float size = m.Size * (0.5f + 0.5f * k);
                uint head = k > 0.6f ? _c[1] : k > 0.3f ? _c[2] : _c[3];

                // 朝 −x 的尾迹：前两个时刻位置各点一颗暗火星
                if (age > 0.06f)
                {
                    PxFireLib.Drift(m.X0, m.Y0, m.VX, m.VY, age - 0.06f, 0f, -8f, 1.4f, 1.2f,
                        out float px, out float py, out _, out _);
                    p.Dot(px, py, _c[4], 0.45f * k);
                }
                if (age > 0.12f)
                {
                    PxFireLib.Drift(m.X0, m.Y0, m.VX, m.VY, age - 0.12f, 0f, -8f, 1.4f, 1.2f,
                        out float qx, out float qy, out _, out _);
                    p.Dot(qx, qy, _c[5], 0.3f * k);
                }

                p.Dot(x, y, head, k);
                if (size > 1.2f) p.Dot(x + 1f, y, _c[3], 0.6f * k);
                p.Glow(x, y, 2.5f + size, head, 0.28f * k);
            }
        }
    }
}
