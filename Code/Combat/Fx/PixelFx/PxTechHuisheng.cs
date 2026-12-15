using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灰生·Ash Born（px-tech-huisheng）：涅槃律·三阶，Boon·Heal/Buff，自身增益。
    /// 现象：伤口边缘先焦结成痂，痂下透出橙光，慢慢长合。
    /// 四拍：起手（一片不规则焦黑痂面在创口处结起，边缘锯齿、局部翘起）→ 主体（痂下橙光从四周
    ///      往中心渗，五六点亮橙粒陆续聚向中心）→ 定帧（中心将合、聚成一小点亮斑）→ 余韵
    ///      （亮斑冷成暗红，痂面转哑光）。
    /// 不画人形/头脸（本体已在场，只画创口那片痂与光边）；不画十字/心形等医疗符号，不用绿/蓝
    /// 治愈光。造型全自绘，只用 PxCharBrush / PxPainter 通用手法。104×104、原点 (52,88)、2.2s、30fps、贴地自身。
    /// </summary>
    public sealed class PxTechHuisheng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huisheng", "灰生·Ash Born", 104, 104, 52, 88, 2.2f, 30, "ground");

        private const float Char = 0.35f;
        private const float CloseEnd = 1.55f;
        private const float Gone = 2.20f;

        private const float CX = 0f;
        private const float CY = -18f;
        private const float RX = 18f;
        private const float RY = 8f;

        private struct Grain
        {
            public float Ang, R0;
            public int Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _char, _soot, _ember;
        private readonly Grain[] _grains;
        private readonly int _seed;
        private float _t;

        public PxTechHuisheng(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFF4D0"), PxColor.Hex("#FFD98A"),
                PxColor.Hex("#FFB04A"), PxColor.Hex("#F07418"), PxColor.Hex("#A83A0C"),
                PxColor.Hex("#320C05")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFE9A8"),
                PxColor.Hex("#FFB868"), PxColor.Hex("#D0641A")
            };
            _char = PxColor.Hex("#320C05");
            _soot = PxColor.Hex("#3A1E12");
            _ember = PxColor.Hex("#A83A0C");
            _seed = seed * 17 + 3;

            var r = new PxMath.Rng(_seed);
            // 聚心亮粒：六颗，沿各自角度从痂缘往中心收
            _grains = new Grain[6];
            for (int i = 0; i < _grains.Length; i++)
            {
                _grains[i] = new Grain
                {
                    Ang = (i / 6f) * PxMath.TAU + r.Range(-0.25f, 0.25f),
                    R0 = RX * r.Range(0.70f, 0.88f),
                    Seed = r.Int(0, 9000)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：身下贴地暗影。</summary>
        public void DrawBack(PxPainter p)
        {
            p.Ellipse(CX, 1f, 10f, 1.6f, _soot, 0.30f);
        }

        /// <summary>前层：焦黑痂面、四周向中心渗光、亮粒聚心与合拢亮斑。</summary>
        public void Draw(PxPainter p)
        {
            float form = PxMath.Smooth(0f, Char, _t);
            float close = PxMath.Smooth(Char, CloseEnd, _t);
            float dim = PxMath.Smooth(CloseEnd, Gone, _t);
            float glowK = (1f - dim) * (0.35f + 0.65f * close);

            // —— 不规则焦黑痂面：边缘锯齿、局部翘起，占画布约 37% 宽 ——
            p.Shade(CX - RX - 1f, CY - RY - 1f, CX + RX + 1f, CY + RY + 1f, (x, y, o) =>
            {
                float dx = (x - CX) / RX, dy = (y - CY) / RY;
                float ang = (float)Math.Atan2(dy, dx);
                float edge = 1f + 0.20f * (PxMath.Noise(ang * 2.7f + 2.7f, _seed) - 0.5f) * 2f;
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / edge;
                if (d > 1f) return;
                float n = PxMath.Noise(x * 0.30f + _seed, (int)(y * 0.34f) + _seed);
                o.C = n > 0.5f ? PxColor.Mix(_soot, _ember, 0.18f) : _soot;
                o.A = 0.80f * form * (1f - 0.55f * dim);
            });

            // 痂缘翘起的小壳片
            if (form > 0.1f)
            {
                var chips = new[]
                {
                    new[] { new[] { -RX + 1f, -2f }, new[] { -RX + 4.5f, -3f }, new[] { -RX + 3.5f, 0.5f } },
                    new[] { new[] { RX - 1f, -1.5f }, new[] { RX - 4.5f, -2.5f }, new[] { RX - 3.5f, 0.5f } }
                };
                for (int i = 0; i < chips.Length; i++)
                    p.Poly(chips[i], _char, 0.85f * form);
            }

            // —— 痂下渗光：一层暖光从四周往中心收，不是竖条纹 ——
            if (glowK > 0.03f)
            {
                float gr = RY * (1f - 0.45f * close);
                p.Glow(CX, CY, gr + 6f, _hot[3], 0.22f * glowK);
                p.Ellipse(CX, CY, RX * (1f - 0.25f * close), gr, _hot[4], 0.22f * glowK);

                // 亮粒沿角度往中心聚
                for (int i = 0; i < _grains.Length; i++)
                {
                    Grain g = _grains[i];
                    float r = g.R0 * (1f - 0.75f * close);
                    float gx = CX + (float)Math.Cos(g.Ang) * r;
                    float gy = CY + (float)Math.Sin(g.Ang) * r * 0.7f;
                    p.Dot(gx, gy, _hot[2], 0.70f * glowK);
                    if (close > 0.4f) p.Dot(gx, gy, _hot[1], 0.4f * glowK);
                }
            }

            // —— 合拢：中心聚成一小点亮斑，末段冷成暗红 ——
            if (close > 0.55f)
            {
                float spotK = PxMath.Clamp((close - 0.55f) / 0.30f) * (1f - dim);
                uint spot = PxColor.Mix(_hot[1], _ember, dim);
                p.Dot(CX, CY, spot, 0.9f * spotK);
                p.Glow(CX, CY, 5f, _hot[3], 0.20f * spotK);
            }

            // 收尾：只剩一道暗痂
            if (dim > 0.5f)
            {
                float k = PxMath.Clamp(1f - dim);
                p.Dot(CX, CY, _hot[5], 0.4f * k);
            }
        }
    }
}
