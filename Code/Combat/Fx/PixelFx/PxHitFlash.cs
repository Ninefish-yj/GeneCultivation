using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 受击闪光（上游 impacts/hit-flash）：一记白帧后自身配色泛红、眨眼褪热，漫画冲击线扎向身体。
    /// 上游此处含 actor 骨骼姿势与角色像素重着色层（白帧/泛红/描边冷却），本移植只画特效层——
    /// 落点热爆发、四周扎入的漫画冲击线、随时间衰减的周身辉光；actor 剪影层按规范不做。
    /// 80×64、原点 (40,54)、时长 0.5s 一次性、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHitFlash : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("hit-flash", "受击闪光", 80, 64, 40, 54, 0.5f, 30, "ground");

        private readonly uint[] _c;
        private readonly int _lines;
        private readonly float _side;
        private readonly PxMath.Rng _r;
        private readonly float[] _la, _ld, _ll, _lt0;
        private float _t;

        public PxHitFlash(uint[] palette = null, int lines = 7, int side = 1, int seed = 17)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#14040a"), PxColor.Hex("#3a0a14"), PxColor.Hex("#6a101c"), PxColor.Hex("#a01824"),
                PxColor.Hex("#d42a30"), PxColor.Hex("#ff5a50"), PxColor.Hex("#ff9a8a")
            }, 7);
            _lines = lines;
            _side = side;
            _r = new PxMath.Rng(seed);
            _la = new float[lines]; _ld = new float[lines]; _ll = new float[lines]; _lt0 = new float[lines];
            for (int i = 0; i < lines; i++)
            {
                _la[i] = -(float)Math.PI - 0.3f + ((i + _r.Range(0.25f, 0.75f)) / lines) * ((float)Math.PI + 0.6f);
                _ld[i] = _r.Range(15f, 19f);
                _ll[i] = _r.Range(6f, 9f);
                _lt0[i] = _r.Range(0f, 0.04f);
            }
        }

        public void Update(float dt) { _t += dt; }

        public void Draw(PxPainter p)
        {
            // 身体锚点：无 actor 版本取胸口局部坐标；落点在胸口偏受力侧、略高
            float cx = 0f, cy = -16f;
            float hx = cx + _side * 12f, hy = cy - 5f;

            // 落点：一小团热爆发，先全白再拉出长短交错的尖刺
            if (_t < 0.07f)
            {
                float big = _t < 0.035f ? 1f : 1.3f;
                float cold = _t < 0.035f ? 0f : 1f;
                for (int i = 0; i < 8; i++)
                {
                    float a = (i / 8f) * PxMath.TAU + 0.2f;
                    float L = (i % 2 != 0 ? 4f : 9f) * big;
                    p.Line(hx + (float)Math.Cos(a) * L * 0.45f * cold, hy + (float)Math.Sin(a) * L * 0.45f * cold,
                        hx + (float)Math.Cos(a) * L, hy + (float)Math.Sin(a) * L,
                        u => (u < 0.45f && cold == 0f) ? PxColor.White : u < 0.75f ? _c[6] : _c[4]);
                }
                if (cold == 0f)
                    foreach (var d in new[] { new[] { 0, 0 }, new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } })
                        p.Px(hx + d[0], hy + d[1], PxColor.White);
                p.Glow(hx, hy, 14f, _c[6], 0.5f * (1f - _t / 0.07f));
            }

            // 漫画冲击线：扎向身体后消失，根部在身侧、外端粗，白芯红边
            for (int i = 0; i < _lines; i++)
            {
                float u = (_t - _lt0[i]) / 0.16f;
                if (u < 0f || u >= 1f) continue;
                float d0 = _ld[i] - 6f * PxMath.OutCubic(u);
                float L = _ll[i] * (1f - u);
                if (L < 1f) continue;
                float ca = (float)Math.Cos(_la[i]), sa = (float)Math.Sin(_la[i]) * 1.15f;
                float w = (2.8f - 1.6f * u) / 2f;
                float nx = -sa * w, ny = ca * w;
                float ex = cx + ca * (d0 + L), ey = cy + sa * (d0 + L);
                float px0 = cx + ca * d0, py0 = cy + sa * d0;
                PxCritterLib.Poly(p, new[]
                {
                    new[] { px0 - ca, py0 - sa },
                    new[] { ex + nx * 1.5f + ca, ey + ny * 1.5f + sa },
                    new[] { ex - nx * 1.5f + ca, ey - ny * 1.5f + sa }
                }, (x, y) => _c[3]);
                PxCritterLib.Poly(p, new[]
                {
                    new[] { px0, py0 },
                    new[] { ex + nx, ey + ny },
                    new[] { ex - nx, ey - ny }
                }, (x, y) => u < 0.5f ? PxColor.White : _c[6]);
            }

            // 周身辉光：开头白热，随后泛红，按指数冷却
            float k = (float)Math.Exp(-_t / 0.08f);
            if (k > 0.02f)
                p.Glow(cx, cy, 26f, _t < 0.058f ? PxColor.White : _c[5], 0.35f * k);
        }

        public void DrawBack(PxPainter p) { }
    }
}
