using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 淬骨·Quenched Bone（px-tech-cuigu）：熔骨律·二阶，Boon·Shield/Buff，自身增益。
    /// 现象：皮肤表面结起一层发亮硬壳，壳面有细密裂纹透出橙光。
    /// 四拍：起手（半椭圆硬壳贴着地面线结起、壳片收拢）→ 主体（硬壳裹住贴体范围，壳面细密裂纹
    ///      网格铺开，缝里透橙光并随呼吸明暗起伏，壳缘留几处翘边碎屑）→ 定帧（裂纹最亮、高光最足）
    ///      → 余韵（壳面由亮转冷，缝里橙光渐退，只剩哑光硬壳）。
    /// 不画人形/头脸（本体已在场，只画贴体壳层）；不画盾牌图标、不画浮空闭合球壳。
    /// 造型全自绘，只用 PxCharBrush / PxPainter 通用手法。104×104、原点 (52,88)、2.4s、30fps、贴地自身。
    /// </summary>
    public sealed class PxTechCuigu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-cuigu", "淬骨·Quenched Bone", 104, 104, 52, 88, 2.4f, 30, "ground");

        private const float Form = 0.30f;
        private const float HoldEnd = 1.85f;
        private const float Gone = 2.40f;

        private const float CX = 0f;
        private const float RX = 13f;
        private const float RY = 20f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char;
        private readonly int _seed;
        private float _t;

        public PxTechCuigu(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#FFC66A"),
                PxColor.Hex("#FF8E2A"), PxColor.Hex("#D24A0E"), PxColor.Hex("#8A2A08"),
                PxColor.Hex("#2B0C05")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFBD6"), PxColor.Hex("#FFDE8E"),
                PxColor.Hex("#FF9E3C"), PxColor.Hex("#C9480E")
            };
            _soot = PxColor.Hex("#3A1E12");
            _char = PxColor.Hex("#2B0C05");
            _seed = seed * 17 + 3;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>壳顶在 x 处的高度（半椭圆上缘）。</summary>
        private float TopAt(float x)
        {
            float q = 1f - (x / RX) * (x / RX);
            return -RY * (float)Math.Sqrt(Math.Max(0f, q));
        }

        /// <summary>背层：壳下贴地暗影。</summary>
        public void DrawBack(PxPainter p)
        {
            p.Ellipse(CX, 1f, RX + 1f, 1.6f, _soot, 0.30f);
        }

        /// <summary>前层：贴地半椭圆硬壳、裂纹网格、透橙光与翘边碎屑。</summary>
        public void Draw(PxPainter p)
        {
            float form = PxMath.Smooth(0f, Form, _t);
            float dim = PxMath.Smooth(HoldEnd, Gone, _t);
            // 裂纹透光呼吸：两拍明暗起伏
            float breath = 0.62f + 0.38f * (float)Math.Sin(_t * 6.283f * 1.4f);
            float crackK = form * (1f - 0.85f * dim) * breath;

            // —— 硬壳本体：贴地半椭圆，底边压在 ground 线，暗暖壳色带噪声起伏 ——
            uint shellCol = PxColor.Mix(_hot[5], _hot[4], 0.35f * (1f - dim));
            p.Shade(CX - RX - 1f, -RY - 1f, CX + RX + 1f, 1f, (x, y, o) =>
            {
                if (y > 0f) return;
                float dx = (x - CX) / RX, dy = y / RY;
                if (dx * dx + dy * dy > 1f) return;
                float n = PxMath.Noise(x * 0.30f + _seed, (int)(y * 0.34f) + _seed);
                o.C = n > 0.5f ? shellCol : PxColor.Mix(shellCol, _char, 0.4f);
                o.A = 0.90f * form;
            });

            // 壳口贴地的一道薄边：明确壳是压在地皮上，不浮空
            if (form > 0.05f)
                p.Line(CX - RX * 0.88f, 0.5f, CX + RX * 0.88f, 0.5f, _char, 0.8f * form);

            // —— 裂纹网格：竖缝 + 横缝交织，网眼 3–5px，中心更密；缝里透橙光 ——
            if (crackK > 0.03f)
            {
                p.Glow(CX, -RY * 0.5f, 13f, _hot[2], 0.16f * crackK);

                // 竖缝
                float[] vx = { -9f, -4.5f, 0f, 4.5f, 9f };
                for (int i = 0; i < vx.Length; i++)
                {
                    float x0 = vx[i];
                    float top = TopAt(x0) + 1f;
                    float prevX = x0, prevY = top;
                    for (float y = top; y <= 0f; y += 0.8f)
                    {
                        float wob = 0.6f * (PxMath.Noise(y * 0.7f + i, _seed) - 0.5f) * 2f;
                        float nx = x0 + wob;
                        p.Line(prevX, prevY, nx, y, _hot[3], 0.8f * crackK);
                        prevX = nx; prevY = y;
                    }
                }
                // 横缝
                float[] hy = { -5f, -10f, -15f };
                for (int j = 0; j < hy.Length; j++)
                {
                    float y0 = hy[j];
                    float xMax = RX * (float)Math.Sqrt(Math.Max(0f, 1f - (y0 / RY) * (y0 / RY)));
                    float prevX = -xMax, prevY = y0;
                    for (float x = -xMax; x <= xMax; x += 0.8f)
                    {
                        float wob = 0.6f * (PxMath.Noise(x * 0.7f + j, _seed + 5) - 0.5f) * 2f;
                        float ny = y0 + wob;
                        p.Line(prevX, prevY, x, ny, _hot[3], 0.7f * crackK);
                        prevX = x; prevY = ny;
                    }
                }
                // 中心短碎缝：越靠中心裂纹越密
                for (int i = 0; i < 3; i++)
                {
                    float sx = CX + (PxMath.Rand(_seed, i, 3) - 0.5f) * 6f;
                    float sy = -8f - 4f * PxMath.Rand(_seed, i, 7);
                    p.Dot(sx, sy, _hot[2], 0.7f * crackK);
                    p.Dot(sx + 0.8f, sy + 0.8f, _hot[3], 0.6f * crackK);
                }
            }

            // —— 壳缘翘边/剥落碎屑：三块小壳片略离壳面，表明结了一层硬壳 ——
            if (form > 0.1f)
            {
                uint chip = PxColor.Mix(_char, _hot[5], 0.3f);
                var chips = new[]
                {
                    new[] { new[] { -RX + 1.5f, -3f }, new[] { -RX + 5f, -4.5f }, new[] { -RX + 4f, -1f } },
                    new[] { new[] { RX - 1.5f, -2f }, new[] { RX - 5f, -3.5f }, new[] { RX - 4.5f, -0.5f } },
                    new[] { new[] { RX - 3f, -8f }, new[] { RX - 6.5f, -9f }, new[] { RX - 5.5f, -6f } }
                };
                for (int i = 0; i < chips.Length; i++)
                {
                    p.Poly(chips[i], chip, 0.85f * form);
                    var pts = chips[i];
                    p.Line(pts[0][0], pts[0][1], pts[1][0], pts[1][1], _hot[4], 0.6f * form * crackK);
                }
            }

            // 收尾：壳面只剩哑光，没有余烬乱飘
            if (dim > 0.5f)
            {
                float k = PxMath.Clamp(1f - dim);
                p.Dot(CX - 3f, -4f, _hot[5], 0.4f * k);
            }
        }
    }
}
