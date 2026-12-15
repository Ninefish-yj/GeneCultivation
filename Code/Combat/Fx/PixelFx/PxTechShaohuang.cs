using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烧荒·Burn the Field（px-tech-shaohuang）：Field·Dot/Field，燎原律·四阶。
    /// 现象：一片地皮从边缘往里被舔黑，黑过的还在冒细烟，中间的还没烧完。
    /// 造型：一条 8–14px 高的烧过宽带，火锋从左向右扫过；锋后是明暗斑驳的焦黑/暗红余痕，
    ///      偶有复燃亮点；锋前留未烧的原色地皮；扫过的地方冒细烟。
    /// 四拍：起手 0–0.15s 左端边缘先点燃 → 主体 0.15–2.20s 亮火锋横向扫过，宽带一节节
    ///      留下 → 余韵 2.20–3.00s 火锋塌尽，宽带余温与细烟渐冷。
    /// 与延烧区分：延烧是细线 + 节点；烧荒是一条宽 12px 的成片焦带。
    /// 造型全自绘：PxFlameBrush / PxCharBrush / PxBrushWildfire 与 PxPainter 通用手法；
    /// 不借任何上游特效几何与时序。220×110、原点 (110,86)、3.0s、30fps、贴地铺场。
    /// </summary>
    public sealed class PxTechShaohuang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-shaohuang", "烧荒·Burn the Field", 220, 110, 110, 86, 3.0f, 30, "ground");

        private const float Ignite = 0.15f;
        private const float SweepEnd = 2.20f;
        private const float Gone = 3.00f;
        private const float Rx = 88f;
        private const float HB = 8f; // 烧过带半高（整带宽 16px 内，落在 8–14px 可见区间）

        private struct ReSpark
        {
            public float X, B0;
            public int Seed;
        }

        private struct SmokeSpot
        {
            public float X, B0;
            public int Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _charCol, _emberCol, _bed, _smoke;
        private readonly ReSpark[] _resparks;
        private readonly SmokeSpot[] _smokes;
        private float _t;

        public PxTechShaohuang(uint[] palette = null, int seed = 7)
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

            var r = new PxMath.Rng(seed * 29 + 9);

            // 复燃亮点：宽带烧过之后，零星地点一下又灭掉
            _resparks = new ReSpark[6];
            for (int i = 0; i < _resparks.Length; i++)
            {
                _resparks[i] = new ReSpark
                {
                    X = -Rx * 0.8f + 1.6f * Rx * (i / 5f) + r.Range(-4f, 4f),
                    B0 = 0.5f + 1.5f * (i / 5f),
                    Seed = r.Int(0, 9000)
                };
            }

            _smokes = new SmokeSpot[10];
            for (int i = 0; i < _smokes.Length; i++)
            {
                _smokes[i] = new SmokeSpot
                {
                    X = -Rx * 0.85f + 1.7f * Rx * (i / 9f) + r.Range(-3f, 3f),
                    B0 = 0.4f + 1.6f * (i / 9f),
                    Seed = r.Int(0, 9000)
                };
            }
        }

        /// <summary>火锋当前横座标（从左扫到右）。</summary>
        private float FrontX()
        {
            if (_t <= Ignite) return -Rx - 4f;
            float u = PxMath.Clamp((_t - Ignite) / (SweepEnd - Ignite));
            return -Rx + 8f + (2f * Rx - 16f) * PxMath.OutQuad(u);
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：锋后一条成片斑驳焦带（炭/暗床/余温斑），锋前留空。</summary>
        public void DrawBack(PxPainter p)
        {
            float front = FrontX();
            if (front < -Rx) return;
            float settle = 1f - PxMath.Smooth(SweepEnd, Gone, _t) * 0.4f;

            for (float x = -Rx; x <= front; x += 1.5f)
            {
                float near = PxMath.Clamp((front - x) / 10f); // 靠近锋面还热
                float heat = near * settle;
                for (float y = -HB; y <= 1f; y += 1.2f)
                {
                    float h = PxMath.Noise(x * 0.27f + y * 1.3f, 13);
                    // 贴地两排偏暗床色撑起带高，上排斑驳炭/余烬
                    uint c = y > -2.5f ? _bed : h < 0.45f ? _bed : h < 0.78f ? _soot : _charCol;
                    p.Blend(x, y, c, 0.9f);
                    if (h > 0.84f) p.Dot(x, y, _emberCol, 0.55f * heat);
                    else if (y > -2f && heat > 0.5f) p.Dot(x, y, _bed, 0.4f * heat);
                }
            }

            // 复燃亮点：在已烧黑的带上零星点一下
            foreach (var rs in _resparks)
            {
                if (rs.X > front) continue;
                float age = _t - rs.B0;
                if (age < 0f || age > 0.34f) continue;
                float k = PxMath.Bump(age, 0f, 0.34f);
                p.Dot(rs.X, -1f, _emberCol, 0.7f * k);
                p.Dot(rs.X + 1f, -1.5f, _hot[4], 0.45f * k);
            }

            // 烧过的宽带冒细烟
            foreach (var s in _smokes)
            {
                if (s.X > front) continue;
                float age = _t - s.B0;
                if (age < 0f) continue;
                float k = PxMath.Clamp(1f - age / 1.40f) * settle;
                PxBrushWildfire.SmokeWisp(p, s.X, -1f, PxMath.Clamp(age / 1.0f), k, s.Seed, _smoke);
            }
        }

        /// <summary>前层：起手左端点燃、推进亮锋与前倾火舌、收尾余烬。</summary>
        public void Draw(PxPainter p)
        {
            if (_t < Ignite) return;
            float front = FrontX();
            float live = 1f - PxMath.Smooth(SweepEnd, Gone, _t);

            // 起手：左端一点亮边
            if (_t < Ignite + 0.18f)
            {
                float k = PxMath.Clamp(1f - _t / (Ignite + 0.18f));
                p.Glow(-Rx + 8f, -2f, 8f, _hot[3], 0.5f * k);
                p.Dot(-Rx + 8f, -1f, _hot[0], 0.9f * k);
            }

            // 推进亮锋：一条贴地竖亮边 + 3–4 株朝前（右）倾的火舌
            if (_t < SweepEnd + 0.30f)
            {
                float fire = PxMath.Clamp(1f - PxMath.Smooth(SweepEnd, SweepEnd + 0.30f, _t));
                for (float y = -HB; y <= 0f; y += 1.5f)
                    p.Dot(front, y, _hot[2], 0.55f * fire);
                p.Dot(front, -1f, _hot[0], 0.95f * fire);
                p.Glow(front, -3f, 12f, _hot[3], 0.26f * fire);

                const int Tongues = 4;
                for (int i = 0; i < Tongues; i++)
                {
                    float off = (i - (Tongues - 1) * 0.5f) * 2.6f;
                    float h = (5.5f + 5f * PxMath.Rand(31, i, 3))
                        * (0.75f + 0.25f * PxMath.Noise(_t * 6.1f + i * 2.1f, 51 + i)) * live;
                    if (h < 1.8f) continue;
                    PxFlameBrush.Tongue(p, front + off * 0.4f, -0.5f, h, 2.1f, 1.0f,
                        211 + i * 13, _t, _hot, 0.8f);
                }
            }

            // 收尾：焦带上散见暗红余烬点
            if (_t > SweepEnd)
            {
                float k = PxMath.Clamp(1f - (_t - SweepEnd) / 0.60f);
                for (float x = -Rx; x <= Rx; x += 5f)
                {
                    if (PxMath.Rand((int)x, 9, 3) > 0.76f)
                        p.Dot(x, -1f - 2f * PxMath.Rand((int)x, 2, 5), _emberCol, 0.5f * k);
                }
            }
        }
    }
}
