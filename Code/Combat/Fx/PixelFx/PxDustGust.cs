using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 热风尘带（dust-gust）：自锚点向右（+x）掀出一道横向尘带/热浪，前缘亮淡橙白、后随灰褐尘土，
    /// 尘带之上压三条自绘上扬气流弧线（风母题笔触，非圆盘拼装），贴地推进并拉长变淡，夹数粒火星。
    /// 160×72、原点 (24,56)、时长 0.9s、定向（运行时按需镜像）。
    /// </summary>
    public sealed class PxDustGust : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("dust-gust", "热风尘带",
            160, 72, 24, 56, 0.9f, 30, "ground");

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#fff3a6"), PxColor.Hex("#ffd28a"), PxColor.Hex("#ff9a3c"), PxColor.Hex("#ff5a2a"),
            PxColor.Hex("#c93416"), PxColor.Hex("#8a1c10"), PxColor.Hex("#4a1712"), PxColor.Hex("#2a0d08")
        };

        private sealed class Clump
        {
            public float X0, Y0, VX, VY, Life, Size, T0;
            public bool Ember;
        }

        private readonly uint[] _c;
        private readonly uint _dustLight, _dustDark;
        private readonly List<Clump> _clumps = new List<Clump>();
        private float _t;

        public PxDustGust() : this(null, 41) { }

        public PxDustGust(uint[] palette = null, int seed = 41)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _dustLight = PxColor.Hex("#6a5a52");
            _dustDark = PxColor.Hex("#3a3236");
            var r = new PxMath.Rng(seed);

            for (int i = 0; i < 20; i++)
            {
                _clumps.Add(new Clump
                {
                    X0 = r.Range(-2f, 6f),
                    Y0 = -r.Range(6f, 26f),
                    VX = r.Range(55f, 110f),
                    VY = r.Range(-8f, 10f),
                    Life = r.Range(0.5f, 0.8f),
                    Size = r.Range(2.5f, 5.5f),
                    T0 = r.Range(0.02f, 0.18f),
                    Ember = false
                });
            }
            int embers = r.Int(4, 8);
            for (int i = 0; i < embers; i++)
            {
                _clumps.Add(new Clump
                {
                    X0 = r.Range(-1f, 5f),
                    Y0 = -r.Range(6f, 20f),
                    VX = r.Range(30f, 60f),
                    VY = -r.Range(10f, 30f),
                    Life = r.Range(0.5f, 0.7f),
                    Size = r.Range(0.8f, 1.4f),
                    T0 = r.Range(0f, 0.22f),
                    Ember = true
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
            float env = PxMath.Smooth(0f, 0.06f, _t) * (1f - PxMath.Smooth(0.55f, 0.9f, _t));
            if (env <= 0.02f) return;

            // 后随尘带：逐团柔盘，越老越暗越淡
            foreach (var cl in _clumps)
            {
                if (cl.Ember) continue;
                float age = _t - cl.T0;
                if (age < 0f || age > cl.Life) continue;
                float k = 1f - age / cl.Life;

                PxFireLib.Drift(cl.X0, cl.Y0, cl.VX, cl.VY, age, 0f, 0f, 1.6f, 1.5f,
                    out float x, out float y, out _, out _);
                if (y > -1f) y = -1f;
                uint col = PxColor.Mix(_dustDark, _dustLight, k);
                p.Disc(x, y, cl.Size * (0.7f + 0.3f * k), col, 0.32f * env * k);
            }
        }

        public void Draw(PxPainter p)
        {
            float env = PxMath.Smooth(0f, 0.06f, _t) * (1f - PxMath.Smooth(0.55f, 0.9f, _t));
            if (env <= 0.02f) return;

            // 前缘：向右推进的亮头（淡橙白），带一团暖光
            float front = 110f * PxMath.Seg(_t, 0f, 0.45f);
            p.Disc(front, -14f, 7f, PxColor.Mix(_c[1], PxColor.White, 0.65f), 0.5f * env);
            p.Glow(front, -14f, 14f, _c[2], 0.24f * env);

            // 三条上扬气流弧线：根部低、前缘抬升，噪声咬边，承担「风」母题笔触
            for (int k = 0; k < 3; k++)
            {
                float baseY = -7f - k * 5f;
                float arch = 4f + k * 2f;
                uint streak = PxColor.Mix(_c[1], PxColor.White, 0.25f);
                for (float u = 0.12f; u <= 1f; u += 0.08f)
                {
                    float x = front * u;
                    float y = baseY - arch * (float)Math.Sin(u * Math.PI * 0.5f)
                              + 1.1f * PxMath.Noise(x * 0.18f + k * 3.7f, 7 + k);
                    if (y > -1f) continue;
                    p.Dot(x, y, streak, 0.5f * env * (1f - 0.25f * k));
                }
            }

            // 夹在尘带里的火星
            foreach (var cl in _clumps)
            {
                if (!cl.Ember) continue;
                float age = _t - cl.T0;
                if (age < 0f || age > cl.Life) continue;
                float k = 1f - age / cl.Life;

                PxFireLib.Drift(cl.X0, cl.Y0, cl.VX, cl.VY, age, 0f, 18f, 1.2f, 1.4f,
                    out float x, out float y, out float vx, out float vy);
                if (y > -1f) y = -1f;
                PxFireLib.Spark(p, x, y, vx, vy, k, new[] { _c[1], _c[2], _c[3], _c[5] });
            }
        }
    }
}
