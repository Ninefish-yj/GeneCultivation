using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 落点火爆（fire-burst）：起手一团白热核（约 14px 半径，非整屏闪）+ 向四周放射的 8–12 条火瓣，
    /// 根部亮白→尖部橙红；随后火瓣外扩开裂成火星，末段余烬与一缕淡烟上飘散尽。
    /// 144×120、原点 (72,88)、时长 0.9s、无方向。
    /// </summary>
    public sealed class PxFireBurst : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("fire-burst", "落点火爆",
            144, 120, 72, 88, 0.9f, 30, "ground");

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#ffffff"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffd28a"), PxColor.Hex("#ff9a3c"),
            PxColor.Hex("#ff5a2a"), PxColor.Hex("#c93416"), PxColor.Hex("#8a1c10"), PxColor.Hex("#4a1712")
        };

        private sealed class Petal
        {
            public float Angle, Len, W, Bend, Phase;
            public int Seed;
        }

        private sealed class Ember
        {
            public float Angle, Spd, T0, Life, Size, Wob;
        }

        private sealed class Wisp
        {
            public float X0, Y0, VX, T0, Life, Size;
        }

        private readonly uint[] _c;
        private readonly List<Petal> _petals = new List<Petal>();
        private readonly List<Ember> _embers = new List<Ember>();
        private readonly List<Wisp> _wisps = new List<Wisp>();
        private readonly uint _smoke;
        private float _t;

        public PxFireBurst() : this(null, 67) { }

        public PxFireBurst(uint[] palette = null, int seed = 67)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _smoke = PxColor.Hex("#3a3438");
            var r = new PxMath.Rng(seed);

            int petals = r.Int(8, 12);
            for (int i = 0; i < petals; i++)
            {
                // 上半球放射：地面线以下不画（阴影除外）
                float ang = PxMath.PI + (i / (float)Math.Max(1, petals - 1)) * PxMath.PI + r.Range(-0.18f, 0.18f);
                _petals.Add(new Petal
                {
                    Angle = ang,
                    Len = r.Range(18f, 42f),
                    W = r.Range(2.6f, 4.2f),
                    Bend = r.Range(-3f, 3f),
                    Phase = r.Range(0f, PxMath.TAU),
                    Seed = seed * 17 + i * 11
                });
            }
            for (int i = 0; i < 14; i++)
            {
                _embers.Add(new Ember
                {
                    Angle = r.Range(0f, PxMath.TAU),
                    Spd = r.Range(40f, 90f),
                    T0 = r.Range(0.25f, 0.4f),
                    Life = r.Range(0.3f, 0.42f),
                    Size = r.Range(0.8f, 1.5f),
                    Wob = r.Range(0f, PxMath.TAU)
                });
            }
            for (int i = 0; i < 4; i++)
            {
                _wisps.Add(new Wisp
                {
                    X0 = r.Range(-6f, 6f),
                    Y0 = -r.Range(2f, 8f),
                    VX = r.Range(-6f, 6f),
                    T0 = r.Range(0.45f, 0.55f),
                    Life = r.Range(0.25f, 0.32f),
                    Size = r.Range(4f, 7f)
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
            // 末段淡烟：先升后散，留在后层
            foreach (var w in _wisps)
            {
                float age = _t - w.T0;
                if (age < 0f || age > w.Life) continue;
                float k = 1f - age / w.Life;
                float x = w.X0 + w.VX * age;
                float y = w.Y0 - 20f * age;
                PxFireLib.SmokePuff(p, x, y, k, w.Size, _smoke, false, 0.8f);
            }
        }

        public void Draw(PxPainter p)
        {
            var n = PxFireLib.NoiseAt(_t);

            // 白热核：短时间、小半径，光团克制不洗白整屏
            if (_t < 0.16f)
            {
                float k = 1f - PxMath.Smooth(0.06f, 0.16f, _t);
                float cr = 10f * k + 2f;
                p.Solid(0f, 0f, cr, _c[2]);
                p.Solid(-1f, -1f, cr * 0.55f, _c[1]);
                p.Solid(-2f, -2f, cr * 0.28f, PxColor.White);
                p.Glow(0f, 0f, 16f, _c[3], 0.26f * k);
            }

            // 放射火瓣：0.02→0.15 张开，0.35→0.55 开裂成烬
            float pk = PxMath.Seg(_t, 0.02f, 0.15f) * (1f - PxMath.Seg(_t, 0.35f, 0.55f));
            if (pk > 0.02f)
            {
                foreach (var pt in _petals)
                {
                    float ux = (float)Math.Cos(pt.Angle), uy = (float)Math.Sin(pt.Angle);
                    PxFireLib.FlameBlade(p, 0f, 0f, ux, uy, pt.Len * pk, pt.W, pt.Bend,
                        n, pt.Seed, _c, PxFireLib.BigLayers, 0.4f, 0.8f);
                }
            }

            // 开裂甩出的余烬：外飞、冷却、微微下沉
            foreach (var em in _embers)
            {
                float age = _t - em.T0;
                if (age < 0f || age > em.Life) continue;
                float k = 1f - age / em.Life;
                float vx = (float)Math.Cos(em.Angle) * em.Spd;
                float vy = (float)Math.Sin(em.Angle) * em.Spd;
                PxFireLib.Drift(0f, 0f, vx, vy, age, 0f, 30f, 1.6f, 1.4f,
                    out float x, out float y, out float ovx, out float ovy);
                x += (float)Math.Sin(age * 5f + em.Wob) * 1.2f;
                if (y > -1f) y = -1f;
                uint head = k > 0.6f ? _c[1] : k > 0.3f ? _c[3] : _c[5];
                PxFireLib.Ember(p, x, y, k, em.Size, new[] { _c[1], _c[3], _c[5], _c[6] }, age * 40f + em.Wob);
            }

            // 收尾一团迅速压掉的暖光
            float after = 1f - PxMath.Smooth(0.55f, 0.9f, _t);
            if (after > 0.02f) p.Glow(0f, -4f, 16f, _c[4], 0.16f * after);
        }
    }
}
