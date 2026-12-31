using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 点燃之身（ember-flick，九律被动「三拍演出」火系 001 引火落点母题）：
    /// 火苗贴着目标身体两侧窜起——三股靠左、三股靠右贴体回卷，躯干正中留空以透出单位剪影；
    /// 两侧火舌沿身形边缘回卷，火舌下部橙红、尖部亮白，零星火星自身上迸出；火舌贴合目标体，不贴地堆成一团。
    /// 遮挡口径：火舌不压躯干主体——中段三股错位到左右两侧、收窄舌宽，中央不铺火舌，辉光压在胸侧不盖身。64×72、原点 (32,56)、0.9s。
    /// </summary>
    public sealed class PxEmberFlick : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("ember-flick", "点燃之身",
            64, 72, 32, 56, 0.9f, 30, "ground");

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#ffffff"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffd28a"), PxColor.Hex("#ff9a3c"),
            PxColor.Hex("#ff5a2a"), PxColor.Hex("#c93416"), PxColor.Hex("#8a1c10"), PxColor.Hex("#4a1712")
        };

        private sealed class Tongue
        {
            public float X0, H, W, Sway, Phase;
            public int Seed;
        }

        private readonly uint[] _c;
        private readonly List<Tongue> _tongues = new List<Tongue>();
        private readonly List<Tongue> _licks = new List<Tongue>();
        private readonly PxMath.Rng _r;
        private float _t;

        public PxEmberFlick() : this(null, 23) { }

        public PxEmberFlick(uint[] palette = null, int seed = 23)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _r = new PxMath.Rng(seed);
            // 六股主火舌分挂躯干左右两侧：左侧 -9..-4.2、右侧 4.2..9，正中 x∈[-4,4] 留空透身
            for (int i = 0; i < 6; i++)
            {
                float side = i < 3 ? -1f : 1f;
                int idx = i < 3 ? i : i - 3;
                _tongues.Add(new Tongue
                {
                    X0 = side * (4.2f + idx * 2.4f) + _r.Range(-1.0f, 1.0f),
                    H = _r.Range(14f, 26f),
                    W = _r.Range(1.8f, 2.8f),
                    Sway = side * _r.Range(1.5f, 2.5f),
                    Phase = _r.Range(0f, PxMath.TAU),
                    Seed = seed * 13 + i * 7
                });
            }
            // 两侧贴身回卷的火舌
            for (int s = -1; s <= 1; s += 2)
            {
                _licks.Add(new Tongue
                {
                    X0 = s * 7.5f, H = _r.Range(12f, 20f), W = 2.0f,
                    Sway = -s * 3f, Phase = _r.Range(0f, PxMath.TAU), Seed = seed * 17 + (s > 0 ? 1 : 2)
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
            // 起势 → 中段最旺 → 尾段缩熄
            float env = PxMath.Smooth(0f, 0.18f, _t) * (1f - PxMath.Smooth(0.55f, 0.9f, _t));
            if (env <= 0.02f)
            {
                // 末尾留一两颗将灭的余点
                if (_t > 0.6f)
                {
                    float k = 1f - PxMath.Smooth(0.6f, 0.9f, _t);
                    foreach (var tg in _tongues)
                        if (k > 0.02f) p.Dot(tg.X0, -1f, _c[3], k);
                }
                return;
            }

            var n = PxFireLib.NoiseAt(_t);
            float flick = PxFireLib.Flicker(n, 0);

            // 躯干上窜的主火舌
            foreach (var tg in _tongues)
            {
                float h = tg.H * env * flick;
                if (h < 1.5f) continue;
                float sway = tg.Sway * env + (float)Math.Sin(_t * 5f + tg.Phase) * 1.2f * env;
                PxFireLib.FlameTongue(p, tg.X0, 0f, h, tg.W, sway, n, tg.Seed, _c,
                    PxFireLib.Layers, 0.45f, 1.0f);
            }
            // 两侧贴身回卷火舌
            foreach (var tg in _licks)
            {
                float h = tg.H * env * flick;
                if (h < 1.5f) continue;
                PxFireLib.FlameTongue(p, tg.X0, -2f, h, tg.W, tg.Sway, n, tg.Seed, _c,
                    PxFireLib.Layers, 0.45f, 0.95f);
            }

            // 自身上迸出的火星
            for (int i = 0; i < 6; i++)
            {
                float age = _t - 0.05f - i * 0.07f;
                if (age < 0f || age > 0.5f) continue;
                float k = 1f - age / 0.5f;
                float sx = _r.Range(-7f, 7f);
                PxFireLib.Ember(p, sx, -8f - _r.Range(0f, 10f), k, 1.5f, _c, i * 0.7f);
            }

            // 胸侧底光：压在左右两侧，不铺躯干正中以透出单位剪影
            float glowK = 0.20f * env;
            if (glowK > 0.02f)
            {
                p.Glow(-6f, -12f, 12f, _c[3], glowK);
                p.Glow(6f, -12f, 12f, _c[3], glowK);
            }
        }
    }
}
