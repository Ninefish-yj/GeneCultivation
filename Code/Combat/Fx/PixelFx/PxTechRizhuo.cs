using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 日灼·Sun Scorch（px-tech-rizhuo）：Ranged·直线光束，火之焚天·五阶。
    /// 现象：空中聚起一个白亮点，一线光直直压下来，落点瞬间发白冒烟。
    /// 四拍：起手（空中高处聚成白亮点）→ 主体（光柱竖直下压、自上而下贯通到落点）
    ///      → 命中（落点白芯爆一下，暖灰烟从落点翻起）→ 余韵（光柱收回高处，落点留炭痕与余烬）。
    /// 造型全自绘：只用 PxPainter 通用手法与本律色板；光柱竖直，不画斜劈、不做横扫弧。
    /// 120×140、原点 (60,118)、1.2s、30fps、贴地。
    /// </summary>
    public sealed class PxTechRizhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rizhuo", "日灼·Sun Scorch", 120, 140, 60, 118, 1.2f, 30, "ground");

        private const float Charge = 0.18f;   // 空中聚亮点
        private const float Land = 0.50f;     // 光柱压到落点
        private const float FlashEnd = 0.72f; // 落点发白冒烟
        private const float RecedeEnd = 1.00f;
        private const float Gone = 1.20f;

        private const float Sy = -104f;       // 空中亮点高度（局部 y，向上为负）
        private const float Gy = 0f;

        private struct Puff
        {
            public float X0, B0, Life, Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _smoke;
        private readonly Puff[] _puffs;
        private readonly float[] _sparkDx;
        private float _t;

        public PxTechRizhuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFFBE0"), PxColor.Hex("#FFE8A0"),
                PxColor.Hex("#FFC070"), PxColor.Hex("#FF8A38"), PxColor.Hex("#C04010"),
                PxColor.Hex("#3A0F06")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFECC0"),
                PxColor.Hex("#FFC070"), PxColor.Hex("#E06A18")
            };
            _soot = PxColor.Hex("#3E2118");
            _char = PxColor.Hex("#1E0D06");
            _ember = PxColor.Hex("#B03A10");
            _smoke = PxColor.Hex("#6B5A50");

            var r = new PxMath.Rng(seed * 17 + 3);

            // 落点翻起的烟团：错开起手，往上飘
            _puffs = new Puff[4];
            for (int i = 0; i < _puffs.Length; i++)
            {
                _puffs[i] = new Puff
                {
                    X0 = r.Range(-3.5f, 3.5f),
                    B0 = Land + 0.03f + 0.07f * i,
                    Life = r.Range(0.55f, 0.85f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 命中溅出的火星：沿地皮两侧散
            _sparkDx = new float[6];
            for (int i = 0; i < _sparkDx.Length; i++)
                _sparkDx[i] = (i - 2.5f) * r.Range(3.5f, 5.5f);
        }

        /// <summary>光柱下端当前高度：下压 → 贴地 → 收回高处。</summary>
        private float BeamBottom()
        {
            if (_t < Charge) return Sy;
            if (_t < Land)
            {
                float u = PxMath.Clamp((_t - Charge) / (Land - Charge));
                return Sy + (Gy - Sy) * PxMath.OutQuad(u);
            }
            if (_t < FlashEnd) return Gy;
            if (_t < RecedeEnd)
            {
                float u = PxMath.Clamp((_t - FlashEnd) / (RecedeEnd - FlashEnd));
                return Gy + (Sy - Gy) * PxMath.InQuad(u);
            }
            return Sy;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：落点炭痕（命中后铺）与地上暗影。</summary>
        public void DrawBack(PxPainter p)
        {
            p.Ellipse(0f, 1f, 8f, 1.8f, _soot, 0.28f);

            if (_t > Land)
            {
                float age = _t - Land;
                float grow = PxMath.Clamp(age / 0.25f);
                float heat = PxMath.Clamp(1f - age / 0.70f);
                PxCharBrush.Patch(p, 0f, 0.5f, 6f + 4f * PxMath.OutQuad(grow), 2.1f, 913,
                    _soot, _char, _ember, heat);
            }
        }

        /// <summary>前层：空中亮点、下压光柱、落点白芯与环扫、烟团、溅出火星、余烬。</summary>
        public void Draw(PxPainter p)
        {
            float yB = BeamBottom();
            bool beamAlive = _t > Charge && _t < RecedeEnd;

            // —— 起手：空中聚起白亮点，外圈由散到收 ——
            if (_t <= Charge + 0.04f)
            {
                float u = PxMath.Clamp(_t / Charge);
                float rad = 7f - 4.5f * PxMath.InQuad(u);
                float k = 0.35f + 0.65f * u;
                p.Glow(0f, Sy, rad * 2.2f, _hot[3], 0.34f * k);
                p.Circle(0f, Sy, rad, _hot[4], 0.5f * k);
                p.Dot(0f, Sy, _hot[0], 0.95f * k);
            }

            // —— 主体：竖直光柱，核心 1px 白热，两侧一圈暖光晕 ——
            if (beamAlive)
            {
                // 光柱本体：从亮点到当前下端
                int yTop = (int)Math.Ceiling(Sy);
                int yBot = (int)Math.Floor(yB);
                for (int y = yTop; y <= yBot; y++)
                {
                    float u = (y - Sy) / (Gy - Sy);              // 0 高处 → 1 落点
                    uint core = u > 0.12f ? _hot[0] : _hot[1];
                    p.Px(0f, y, core);
                    // 两侧光晕只在峰值段铺，避免把光柱糊成宽柱
                    float haloK = 0.42f * (1f - 0.30f * u);
                    p.Dot(-1f, y, _hot[3], haloK);
                    p.Dot(1f, y, _hot[3], haloK);
                    if (u < 0.25f) p.Dot(-2f, y, _hot[4], 0.20f);
                    if (u < 0.25f) p.Dot(2f, y, _hot[4], 0.20f);
                }

                // 下压的端头：一颗亮芯压在最下端
                p.Glow(0f, yB, 4.5f, _hot[2], 0.40f);
                p.Dot(0f, yB, _hot[0], 0.95f);

                // 高处亮点的光始终托着光柱
                p.Glow(0f, Sy, 7f, _hot[1], 0.30f);
            }
            else if (_t > RecedeEnd)
            {
                // 收尾：高处亮点暗下去，只剩落点余温
                float k = PxMath.Clamp(1f - (_t - RecedeEnd) / 0.20f);
                p.Dot(0f, Sy, _hot[2], 0.4f * k);
            }

            // —— 命中：落点白芯爆一下，一圈贴地环扫，火星沿地皮散 ——
            if (_t >= Land - 0.02f && _t < FlashEnd + 0.06f)
            {
                float age = _t - Land;
                float k = PxMath.Clamp(1f - age / 0.22f);

                p.Glow(0f, 0.5f, 4f + 11f * PxMath.OutQuad(PxMath.Clamp(age / 0.10f)),
                    _hot[1], 0.55f * k);
                p.Dot(0f, 0.5f, _hot[0], k);
                p.Dot(-1f, 1.2f, _hot[0], 0.7f * k);

                float rr = 3f + 13f * PxMath.OutQuad(PxMath.Clamp(age / 0.18f));
                p.Ellipse(0f, 0.5f, rr, rr * 0.32f, _hot[2], 0.50f * k);
                p.Ellipse(0f, 0.5f, rr * 0.6f, rr * 0.19f, _hot[4], 0.28f * k);

                for (int i = 0; i < _sparkDx.Length; i++)
                {
                    float sx = _sparkDx[i];
                    float vx = Math.Sign(sx) * (20f + 10f * PxMath.Rand(51, i, 3));
                    float lx, ly;
                    PxEmberBrush.Fly(sx * 0.2f, 0.5f, vx, -6f, Math.Max(0f, age - 0.02f), 0f, 16f,
                        out lx, out ly);
                    PxEmberBrush.Spark(p, lx, ly, vx, -6f, k, _spark);
                }
            }

            // —— 烟团：落点翻起的暖灰烟，往上飘、左右摆，不发青 ——
            for (int i = 0; i < _puffs.Length; i++)
            {
                Puff pf = _puffs[i];
                float age = _t - pf.B0;
                if (age < 0f || age > pf.Life) continue;
                float k = 1f - age / pf.Life;
                float rise = 9f * age;
                float sway = 1.4f * (float)Math.Sin(age * 4.6f + pf.Seed);
                float px = pf.X0 + sway;
                float py = 1.5f - rise;
                float a = 0.30f * k;
                p.Blend(px, py, _smoke, a);
                p.Blend(px + 0.8f, py - 1.4f, _smoke, a * 0.7f);
                if (k > 0.45f) p.Blend(px - 0.8f, py - 2.4f, _smoke, a * 0.55f);
            }

            // —— 余韵：落点几点暗红余烬，随时间暗下去 ——
            if (_t > FlashEnd)
            {
                float k = PxMath.Clamp(1f - (_t - FlashEnd) / 0.40f);
                p.Dot(-3f, 0.5f, _ember, 0.50f * k);
                p.Dot(3.5f, 0.5f, _hot[5], 0.42f * k);
                p.Dot(1.5f, 1.2f, _ember, 0.35f * k);
            }
        }
    }
}
