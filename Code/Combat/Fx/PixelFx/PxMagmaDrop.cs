using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔滴（magma-drop）：指尖（锚点=手）凝出一颗熔滴，亮黄白核心 + 橙红边 + 暗红拖尾，
    /// 0.1–0.4s 坠落到手下方约 1 格处，落地溅成数粒小熔渣并暗淡熄灭；手部位置保留一小段辉光。
    /// 48×56、原点 (24,14)、时长 0.8s 一次性、地面背景；无方向。
    /// </summary>
    public sealed class PxMagmaDrop : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "magma-drop", "熔滴", 48, 56, 24, 14, 0.8f, 30, "ground");

        private const float FallT0 = 0.10f;
        private const float FallT1 = 0.40f;
        private const float LandY = 36f;
        private const float HandGlowOut = 0.25f;

        // 色阶：暗红 → 红 → 橙红 → 橙 → 金橙 → 亮黄白（下标 0 暗、7 白热）
        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#3a0a0c"), PxColor.Hex("#6a1014"), PxColor.Hex("#a01824"),
            PxColor.Hex("#d2301c"), PxColor.Hex("#ff7a2a"), PxColor.Hex("#ffa84e"),
            PxColor.Hex("#ffe0a0"), PxColor.Hex("#fff6e8")
        };

        private sealed class Ember
        {
            public float VX, VY, Life, Max, Size, X0, Y0;
            public int Tier;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly List<Ember> _embers = new List<Ember>();
        private float _t;

        public PxMagmaDrop() : this(null, 11) { }

        public PxMagmaDrop(uint[] palette = null, int seed = 11)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _r = new PxMath.Rng(seed);
            int n = _r.Int(3, 5);
            for (int i = 0; i < n; i++)
            {
                _embers.Add(new Ember
                {
                    VX = _r.Range(-26f, 26f),
                    VY = -_r.Range(18f, 52f),
                    Max = _r.Range(0.26f, 0.38f),
                    Life = 0f,
                    Size = _r.Range(0.8f, 1.4f),
                    X0 = _r.Range(-2f, 2f),
                    Y0 = LandY,
                    Tier = _r.Int(0, 2)
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t >= Meta.Duration) _t = Meta.Duration;
            foreach (var e in _embers) e.Life += dt;
        }

        private void DropPos(out float x, out float y, out float r, out float k)
        {
            if (_t < FallT0)
            {
                float u = PxMath.Seg(_t, 0f, FallT0);
                x = 0f; y = 0f;
                r = 1.2f + 1.0f * u;
                k = u;
                return;
            }
            if (_t < FallT1)
            {
                float u = PxMath.OutCubic(PxMath.Seg(_t, FallT0, FallT1));
                y = LandY * u;
                x = 1.2f * PxMath.Noise(_t * 9f, 7);
                r = 2.2f;
                k = 1f;
                return;
            }
            x = 0f; y = LandY; r = 0f; k = 0f;
        }

        public void DrawBack(PxPainter p)
        {
            // 落地暗红斑：贴地一小摊，随时间冷却淡出
            float stain = (1f - PxMath.Seg(_t, FallT1, 0.70f)) * PxMath.Seg(_t, FallT1, FallT1 + 0.05f);
            if (stain > 0.01f)
                p.Ellipse(0f, LandY, 5f, 1.6f, d => d < 0.6f ? _c[1] : _c[0], 0.35f * stain);
        }

        public void Draw(PxPainter p)
        {
            DropPos(out float dx, out float dy, out float dr, out float dk);

            // 拖尾：主滴上方一串暗红→红的短痕
            if (dk > 0.05f)
            {
                for (int j = 1; j <= 4; j++)
                {
                    float ty = dy - j * 1.4f;
                    if (ty < -12f) break;
                    uint tc = j < 2 ? _c[1] : _c[2];
                    p.Dot(dx, ty, tc, dk * (1f - j / 5f) * 0.8f);
                }
                p.Circle(dx, dy, dr, _c[3], dk);
                p.Circle(dx, dy, dr * 0.6f, _c[4], dk);
                p.Circle(dx, dy, dr * 0.35f, _c[6], dk);
                p.Px(dx, dy, _c[7]);
                p.Glow(dx, dy, 5f, _c[4], 0.35f * dk);
            }

            // 落地溅起的熔渣：上抛后回落，越烧越暗
            foreach (var e in _embers)
            {
                if (e.Life <= 0f || e.Life >= e.Max) continue;
                float a = e.Life / e.Max;
                float x = e.X0 + e.VX * e.Life;
                float y = e.Y0 + e.VY * e.Life + 0.5f * 320f * e.Life * e.Life;
                if (y > 38f) y = 38f;
                uint col = a > 0.6f ? _c[6] : a > 0.3f ? _c[4] : _c[2];
                p.Dot(x, y, col, 1f - a);
                if (e.Size > 1f) p.Dot(x + 1f, y, _c[3], (1f - a) * 0.7f);
                p.Glow(x, y, 3f, _c[4], 0.3f * (1f - a));
            }

            // 落地瞬间的一记小闪光
            if (_t >= FallT1 && _t < FallT1 + 0.12f)
                p.Glow(0f, LandY, 8f, _c[5], 0.5f * (1f - (_t - FallT1) / 0.12f));

            // 手部残留辉光：起手亮，0.15s 后收掉
            float hk = (1f - PxMath.Seg(_t, 0.15f, HandGlowOut)) * PxMath.Seg(_t, 0f, 0.05f);
            if (hk > 0.01f) p.Glow(0f, 0f, 6f, _c[5], 0.45f * hk);
        }
    }
}
