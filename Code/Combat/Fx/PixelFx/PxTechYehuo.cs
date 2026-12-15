using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 野火·Wildfire（px-tech-yehuo）：Field·Dot/Field，燎原律·四阶。
    /// 现象：落点地面成片暗红发亮，火从地皮缝里一簇簇冒出来又塌下去。
    /// 四拍：起手 0–0.18s 落点一点燃 → 主体 0.18–1.80s 火向左右两片各自长出成片火体，
    ///      每片 5–6 条高低不齐的火舌并在一起，两片之间留一道暗缝 →
    ///      末段 1.80–2.60s 火体整体到顶，内部陆续出现暗红冷却斑，火舌参差塌下。
    /// 与延烧区分：不向前推进，两片火体在原地往横向铺开；与烧荒区分：没有扫过的宽焦带。
    /// 造型全自绘：PxFlameBrush / PxCharBrush / PxEmberBrush / PxBrushWildfire 与
    /// PxPainter 通用手法；不借任何上游特效几何与时序。220×104、原点 (110,84)、2.6s、30fps。
    /// </summary>
    public sealed class PxTechYehuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yehuo", "野火·Wildfire", 220, 104, 110, 84, 2.6f, 30, "ground");

        private const float Ignite = 0.18f;
        private const float GrowEnd = 1.80f;
        private const float Gone = 2.60f;
        private const float Rx = 27f;
        private const float Ry = 8.5f;
        private const float Gap = 9f; // 两片之间的暗缝半宽

        private struct Tongue
        {
            public int Patch;
            public float Ox, Oy, W, H, Delay, Lean;
            public int Seed;
        }

        private struct Ember
        {
            public float X0, Y0, Vx, Vy, B0, Life;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _charCol, _emberCol, _bed, _smoke;
        private readonly Tongue[] _tongues;
        private readonly Ember[] _embers;
        private float _t;

        public PxTechYehuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF6D0"), PxColor.Hex("#FFDE96"), PxColor.Hex("#FFAE4E"),
                PxColor.Hex("#FF7A22"), PxColor.Hex("#C93C0C"), PxColor.Hex("#8A2808"),
                PxColor.Hex("#341007")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF8C8"), PxColor.Hex("#FFDC7E"),
                PxColor.Hex("#FFA040"), PxColor.Hex("#E2560F")
            };
            _soot = PxColor.Hex("#3A2418");
            _charCol = PxColor.Hex("#170B06");
            _emberCol = PxColor.Hex("#B03A10");
            _bed = PxColor.Hex("#4A1809");
            _smoke = PxColor.Hex("#6B5A50");

            var r = new PxMath.Rng(seed * 23 + 7);

            // 左右两片，每片 6 条火舌；锚点在片内椭圆中错开，靠外的晚起、偏矮
            _tongues = new Tongue[12];
            for (int i = 0; i < _tongues.Length; i++)
            {
                int patch = i < 6 ? -1 : 1;
                int k = i % 6;
                float u = (k + 0.5f) / 6f;
                _tongues[i] = new Tongue
                {
                    Patch = patch,
                    Ox = (u - 0.5f) * Rx * 1.5f + r.Range(-1.5f, 1.5f),
                    Oy = r.Range(-Ry * 0.6f, Ry * 0.5f),
                    W = 1.9f + 1.1f * r.Next(),
                    H = 5.5f + 7f * r.Next(),
                    Delay = 0.25f + 0.55f * Math.Abs(u - 0.5f) + r.Range(-0.05f, 0.08f),
                    Lean = (r.Next() - 0.5f) * 0.6f,
                    Seed = r.Int(0, 90000)
                };
            }

            _embers = new Ember[10];
            for (int i = 0; i < _embers.Length; i++)
            {
                var rr = new PxMath.Rng(seed * 41 + i * 11);
                _embers[i] = new Ember
                {
                    X0 = rr.Range(-Rx * 1.4f, Rx * 1.4f),
                    Y0 = -rr.Range(0f, 3f),
                    Vx = rr.Range(-6f, 6f),
                    Vy = -rr.Range(14f, 30f),
                    B0 = Ignite + 0.30f + 1.3f * (i / 9f),
                    Life = rr.Range(0.40f, 0.70f)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>某片中心横座标；s 为当前生长尺度。</summary>
        private static float PatchCenter(int patch, float s)
        {
            return patch * (Gap + Rx * 0.55f * s);
        }

        /// <summary>背层：左右两片暗红床面，中间留暗缝；末段床内压出冷却黑斑。</summary>
        public void DrawBack(PxPainter p)
        {
            if (_t < Ignite) return;
            float s = 0.30f + 0.70f * PxMath.Smooth(Ignite, GrowEnd, _t);
            float cool = PxMath.Smooth(GrowEnd, Gone, _t);

            for (int patch = -1; patch <= 1; patch += 2)
            {
                float cx = PatchCenter(patch, s);
                for (float y = -Ry; y <= Ry; y += 1.6f)
                {
                    for (float x = -Rx; x <= Rx; x += 2f)
                    {
                        float dx = x * patch;
                        if (Math.Abs(cx + dx) < Gap) continue; // 中间暗缝
                        float d = (dx / Rx) * (dx / Rx) + (y / Ry) * (y / Ry);
                        if (d > s * s) continue;
                        float h = PxMath.Noise((cx + x) * 0.23f + 3, (int)(y * 0.33f) + 11);
                        uint c = h < 0.45f ? _bed : h < 0.78f ? _soot : _charCol;
                        if (cool > 0.1f && h > 0.6f) c = _charCol;
                        p.Blend(cx + dx, y, c, 0.85f);
                        if (h > 0.88f) p.Px(cx + dx, y, _emberCol);
                    }
                }
            }
        }

        /// <summary>前层：起手燃点、两片并簇火舌、参差塌落的烬屑与收尾细烟。</summary>
        public void Draw(PxPainter p)
        {
            if (_t < Ignite + 0.14f)
            {
                float k = PxMath.Clamp(1f - _t / (Ignite + 0.14f));
                p.Glow(0f, -1f, 8f + 8f * (1f - k), _hot[3], 0.5f * k);
                p.Dot(0f, -1f, _hot[0], 0.9f * k);
            }

            float s = 0.30f + 0.70f * PxMath.Smooth(Ignite, GrowEnd, _t);
            float cool = PxMath.Smooth(GrowEnd, Gone, _t);

            foreach (var t in _tongues)
            {
                float age = _t - t.Delay;
                if (age < 0f) continue;
                float cx = PatchCenter(t.Patch, s);
                // 片内锚点随生长尺度外扩
                float ax = cx + t.Ox * s;
                float ay = t.Oy * s;
                float rise = PxMath.Clamp(age / 0.12f);
                // 末段参差冷却：每条按自身种子先后塌下
                float fall = PxMath.Clamp(1f - cool * (0.55f + 0.45f * PxMath.Rand(t.Seed, 4, 9)));
                float h = t.H * rise * fall;
                if (h < 1.6f)
                {
                    if (age > 0.4f) p.Dot(ax, ay, _emberCol, 0.4f * fall);
                    continue;
                }
                PxFlameBrush.Tongue(p, ax, ay, h, t.W, t.Lean, t.Seed, _t, _hot, 0.8f);
                if (t.H > 9f)
                    PxFlameBrush.Tongue(p, ax + t.W * 0.7f, ay, h * 0.55f, t.W * 0.6f, -t.Lean,
                        t.Seed + 31, _t, _hot, 0f);
            }

            foreach (var e in _embers)
            {
                float age = _t - e.B0;
                if (age < 0f || age > e.Life) continue;
                float k = 1f - age / e.Life;
                float x, y;
                PxEmberBrush.Fly(e.X0, e.Y0, e.Vx, e.Vy, age, 6f, -8f, out x, out y);
                PxEmberBrush.Ember(p, x, y, k, 1f + 0.5f * k, _spark, 2.5f);
            }

            if (_t > GrowEnd - 0.20f)
            {
                float k = PxMath.Clamp(1f - (_t - GrowEnd + 0.20f) / 0.60f);
                for (float x = -Rx * 1.3f; x <= Rx * 1.3f; x += 18f)
                {
                    if (PxMath.Rand((int)x, 5, 2) > 0.55f)
                        PxBrushWildfire.SmokeWisp(p, x, -1f, PxMath.Clamp((_t - GrowEnd + 0.20f) / 0.5f),
                            k * 0.7f, 401 + (int)x, _smoke);
                }
            }
        }
    }
}
