using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 销骨·Bone Melt（px-tech-xiaogu）：熔骨律·三阶，Hex·Dot/Burst，单点命中。
    /// 现象：接触处骨节发白发软，从骨缝里渗出熔橙的亮线，亮线慢慢往下淌。
    /// 四拍：起手（接触点压成一点白热）→ 主体（接触处发白发软，骨缝里渗出熔橙亮线，沿体侧慢慢下淌）
    ///      → 定帧（接触处最亮、亮线全线透出）→ 余韵（亮线冷却结渣，淌下的液滴落地散尽，接触处留暗痂）。
    /// 不画骨头形状、不画靶心/圆环星芒；造型全自绘，只用 PxCharBrush / PxEmberBrush / PxBrushSlag
    /// 与 PxPainter 通用手法。112×96、原点 (56,78)、1.6s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechXiaogu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaogu", "销骨·Bone Melt", 112, 96, 56, 78, 1.6f, 30, "ground");

        private const float Windup = 0.16f;   // 接触点压核
        private const float Bloom = 0.55f;    // 发白软化、缝里渗线
        private const float TrickEnd = 1.15f;  // 亮线下淌结束
        private const float Gone = 1.60f;

        private const float CX = 0f;
        private const float CY = -34f;        // 接触点（胸口）

        private struct Seam
        {
            public float RootX, RootY;   // 缝根（接触点外缘）
            public float OutX, OutY;     // 下淌方向
            public float Reach;          // 满长度
            public float Delay;          // 开缝延迟
            public int Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _smoke;
        private readonly Seam[] _seams;
        private float _t;

        public PxTechXiaogu(uint[] palette = null, int seed = 7)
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
            _ember = PxColor.Hex("#8A2A08");
            _smoke = PxColor.Hex("#6B5A50");

            var r = new PxMath.Rng(seed * 17 + 3);

            // 骨缝亮线：六根，根绕接触点外缘，方向以向下、略向外为主，长短错开
            _seams = new Seam[6];
            for (int i = 0; i < _seams.Length; i++)
            {
                float side = i < 3 ? -1f : 1f;
                float u = (i % 3) / 2f;
                _seams[i] = new Seam
                {
                    RootX = side * (3.5f + 2.5f * u),
                    RootY = -30f + 4f * u,
                    OutX = side * (0.25f + 0.2f * u),
                    OutY = 1f,
                    Reach = 11f + 7f * u + r.Range(-1.5f, 1.5f),
                    Delay = 0.18f + 0.10f * u + 0.05f * (i % 2),
                    Seed = r.Int(0, 9000)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：贴地影子、收尾接触处的暗痂与渣痕。</summary>
        public void DrawBack(PxPainter p)
        {
            // 身下一小片暗影，读成有一具躯体立在这
            p.Ellipse(CX, 1f, 9.5f, 1.6f, _soot, 0.30f);

            // 余韵：接触处结一块暗痂，熔渣顺着体侧下缘留几点
            if (_t > TrickEnd - 0.1f)
            {
                float heat = PxMath.Clamp(1f - (_t - TrickEnd) / (Gone - TrickEnd));
                PxBrushSlag.Scab(p, CX, CY, 7.5f, 8.5f, 301, _char, _ember, heat);
                if (heat > 0.1f)
                {
                    p.Dot(-5f, -14f, _hot[5], 0.5f * heat);
                    p.Dot(5f, -13f, _hot[5], 0.5f * heat);
                }
            }
        }

        /// <summary>前层：接触点发白软化、缝里渗线、亮线下淌、液滴坠落。</summary>
        public void Draw(PxPainter p)
        {
            // —— 躯体暗暖剪影：竖直躯干 + 圆头块，无五官 ——
            uint bodyCol = PxColor.Mix(_char, _hot[5], 0.55f);
            p.Ellipse(CX, -24f, 10.5f, 13f, bodyCol, 0.88f);
            p.Circle(CX, -43f, 6.2f, bodyCol, 0.88f);

            // —— 起手：接触点压成一点白热，外圈收进来 ——
            if (_t <= Windup + 0.04f)
            {
                float u = PxMath.Clamp(_t / Windup);
                float rad = 6.5f - 4.6f * PxMath.InQuad(u);
                float k = 0.35f + 0.65f * u;
                p.Glow(CX, CY, rad * 2.1f, _hot[3], 0.34f * k);
                p.Circle(CX, CY, rad, _hot[4], 0.5f * k);
                p.Dot(CX, CY, _hot[0], 0.9f * k);
            }

            // —— 主体：接触处发白发软，一圈淡白软斑；缝里渗出熔橙亮线 ——
            if (_t > Windup && _t < TrickEnd)
            {
                float softK = PxMath.Smooth(Windup, Bloom, _t);
                float cool = PxMath.Clamp((_t - TrickEnd + 0.35f) / 0.35f);
                softK *= 1f - 0.55f * cool;

                // 发白软化的接触斑：内白外淡，压在胸口
                p.Ellipse(CX, CY, 7.5f, 8f, _hot[1], 0.55f * softK);
                p.Ellipse(CX, CY, 4.2f, 4.6f, _hot[0], 0.7f * softK);
                p.Glow(CX, CY, 10f, _hot[2], 0.22f * softK);

                // 六根亮线：从缝根慢慢往下淌，根亮尖凉
                for (int i = 0; i < _seams.Length; i++)
                {
                    Seam s = _seams[i];
                    float a = _t - s.Delay;
                    if (a < 0f) continue;
                    float L = s.Reach * PxMath.OutQuad(PxMath.Clamp(a / 0.45f));
                    if (L < 0.5f) continue;

                    float dl = (float)Math.Sqrt(s.OutX * s.OutX + s.OutY * s.OutY);
                    float dx = s.OutX / dl, dy = s.OutY / dl;
                    float px = -dy, py = dx; // 垂直抖动方向

                    float prevX = s.RootX, prevY = s.RootY;
                    for (float q = 0.12f; q <= 1f; q += 0.12f)
                    {
                        float wob = 0.7f * (PxMath.Noise(q * 5f + i, s.Seed) - 0.5f) * 2f;
                        float lx = s.RootX + dx * L * q + px * wob;
                        float ly = s.RootY + dy * L * q + py * wob;
                        uint c = q < 0.3f ? _hot[2] : q < 0.65f ? _hot[4] : _hot[5];
                        p.Line(prevX, prevY, lx, ly, c, (1f - 0.4f * q) * softK);
                        prevX = lx; prevY = ly;
                    }

                    // 线尖的液滴：满长之后慢慢坠下，读成亮线往下淌
                    float dripAge = a - 0.28f;
                    if (dripAge > 0f)
                    {
                        float fall = 0.5f * 55f * dripAge * dripAge;
                        float tipX = s.RootX + dx * L;
                        float tipY = s.RootY + dy * L;
                        float dk = PxMath.Clamp(1f - dripAge / 0.34f);
                        p.Dot(tipX, tipY + fall, _hot[3], dk * softK);
                        p.Dot(tipX, tipY + fall - 0.6f, _hot[1], 0.7f * dk * softK);
                    }
                }

                // 接触处偶发一粒溅出的烬屑，量小
                if (_t > Windup && _t < Bloom + 0.2f)
                {
                    float e = (_t - Windup) / (Bloom - Windup);
                    for (int i = 0; i < 2; i++)
                    {
                        float b0 = 0.10f + 0.16f * i;
                        float ea = _t - b0;
                        if (ea < 0f) continue;
                        float ex = CX + (i == 0 ? -1f : 1f) * 4f;
                        float ey = CY - 2f - ea * 22f;
                        PxEmberBrush.Ember(p, ex, ey, PxMath.Clamp(1f - ea / 0.4f), 1.1f, _spark, 0f);
                    }
                }
            }

            // 余韵：接触处最后一点暗红余温，随冷却退掉
            if (_t > TrickEnd)
            {
                float k = PxMath.Clamp(1f - (_t - TrickEnd) / (Gone - TrickEnd));
                p.Dot(CX - 2f, CY + 2f, _ember, 0.5f * k);
                p.Dot(CX + 3f, CY + 3f, _hot[5], 0.4f * k);
            }
        }
    }
}
