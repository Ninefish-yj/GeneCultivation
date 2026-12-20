using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 销骨·Bone Melt（px-tech-xiaogu）：点按熔线淌下特效。
    /// 母题：触点白热一烫，一道熔橙亮线从触点渗出慢慢往下淌，线尖坠下液滴落地散尽；触点发白发软，
    /// 随后亮线冷却结渣，触点留一块暗痂，余温散尽。
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画触点压核、软化斑、熔线液滴、冲击帧、烬屑、暗痂等纯特效形状。
    /// 112×96、原点 (56,78)、1.6s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechXiaogu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaogu", "销骨·Bone Melt", 112, 96, 56, 78, 1.6f, 30, "ground");

        private const float Dur = 1.60f;
        private const float Windup = 0.20f;    // 抬指压核
        private const float TapAt = 0.32f;     // 触指白闪
        private const float TrickEnd = 1.15f;  // 亮线下淌结束
        private const float Gone = 1.60f;

        private const float CX = 4f;
        private const float CY = -26f;         // 触点（指尖）

        private struct Seam
        {
            public float RootX, RootY, OutX, OutY, Reach, Delay;
            public int Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember;
        private readonly Seam[] _seams;
        private readonly int _seed;
        private float _t;

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.40f, 0.120f, 0.70f, 0.280f, 1.00f, 0.620f, 0.85f,
            0.900f, 0.35f, 1.000f, 0.05f
        };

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
            _seed = seed * 17 + 3;

            // 熔线六根：根绕触点外缘，方向以向下、略向外为主，长短错开
            _seams = new Seam[6];
            for (int i = 0; i < _seams.Length; i++)
            {
                float side = i < 3 ? -1f : 1f;
                float u = (i % 3) / 2f;
                _seams[i] = new Seam
                {
                    RootX = CX + side * (3.5f + 2.5f * u),
                    RootY = CY + 4f * u,
                    OutX = side * (0.25f + 0.2f * u),
                    OutY = 1f,
                    Reach = 11f + 7f * u + PxStick.HS(_seed, i, 4) * 1.5f,
                    Delay = 0.18f + 0.10f * u + 0.05f * (i % 2),
                    Seed = _seed * 10 + i
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        // ======================= 背层：脚边暗影、收尾暗痂 =======================

        public void DrawBack(PxPainter p)
        {
            p.Ellipse(CX - 4f, 1f, 9.5f, 1.6f, _soot, 0.30f);

            // 余韵：触点结一块暗痂，熔渣沿体侧下缘留几点
            if (_t > TrickEnd - 0.1f)
            {
                float heat = PxMath.Clamp(1f - (_t - TrickEnd) / (Gone - TrickEnd));
                PxBrushSlag.Scab(p, CX, CY, 7.5f, 8.5f, 301, _char, _ember, heat);
                if (heat > 0.1f)
                {
                    p.Dot(CX - 5f, -14f, _hot[5], 0.5f * heat);
                    p.Dot(CX + 5f, -13f, _hot[5], 0.5f * heat);
                }
            }
        }

        // ======================= 前层：点按、淌线、滴落 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            float alpha = PxStick.Key(t / Dur, PxStick.Ease.InOut, AlphaKeys);
            if (alpha <= 0.01f) return;

            PxStick.Shake(t, TapAt, 0.18f, 1.6f, _seed + 21, out float shx, out float shy);

            // 1) 触点白热压核：起手一圈收进来，触指瞬间最亮
            if (t <= TapAt + 0.04f)
            {
                float rad = 6.5f - 4.6f * PxMath.InQuad(PxMath.Clamp(t / Windup));
                float k = 0.35f + 0.65f * PxMath.Clamp(t / Windup);
                p.Glow(CX, CY, rad * 2.1f, _hot[3], 0.34f * k);
                p.Circle(CX, CY, rad, _hot[4], 0.5f * k);
                p.Dot(CX, CY, _hot[0], 0.9f * k);
            }

            // 2) 触点发白软化：内白外淡的软斑
            if (t > Windup && t < TrickEnd)
            {
                float softK = PxMath.Smooth(Windup, 0.55f, t);
                float cool = PxMath.Clamp((t - TrickEnd + 0.35f) / 0.35f);
                softK *= 1f - 0.55f * cool;
                p.Ellipse(CX, CY, 7.5f, 8f, _hot[1], 0.55f * softK);
                p.Ellipse(CX, CY, 4.2f, 4.6f, _hot[0], 0.70f * softK);
                p.Glow(CX, CY, 10f, _hot[2], 0.22f * softK);
            }

            // 3) 六根熔线：从触点慢慢往下淌，根亮尖凉；线尖坠液滴
            DrawSeams(p, t, alpha);

            // 4) 触点白闪冲击定格
            PxStick.Impact(p, CX + shx, CY + shy, t, TapAt, 11f, 0.95f, PxColor.White, _hot[2], _hot[1],
                _seed + 31, 8, 0.18f);

            // 5) 触点偶发溅出的烬屑，量小
            if (t > Windup && t < 0.75f)
            {
                for (int i = 0; i < 2; i++)
                {
                    float b0 = 0.10f + 0.16f * i;
                    float ea = t - b0;
                    if (ea < 0f) continue;
                    float ex = CX + (i == 0 ? -1f : 1f) * 4f;
                    float ey = CY - 2f - ea * 22f;
                    PxEmberBrush.Ember(p, ex, ey, PxMath.Clamp(1f - ea / 0.4f), 1.1f, _spark, 0f);
                }
            }

            // 6) 余韵：触点最后一点暗红余温，随冷却退掉
            if (t > TrickEnd)
            {
                float k = PxMath.Clamp(1f - (t - TrickEnd) / (Gone - TrickEnd));
                p.Dot(CX - 2f, CY + 2f, _ember, 0.5f * k);
                p.Dot(CX + 3f, CY + 3f, _hot[5], 0.4f * k);
            }
        }

        /// <summary>熔线：六根自触点渗出下淌，错拍延迟；满长后线尖坠液滴。</summary>
        private void DrawSeams(PxPainter p, float t, float alpha)
        {
            if (t < Windup) return;
            float softK = PxMath.Smooth(Windup, 0.55f, t);
            float cool = PxMath.Clamp((t - TrickEnd + 0.35f) / 0.35f);
            softK *= 1f - 0.55f * cool;
            if (softK <= 0.02f) return;

            for (int i = 0; i < _seams.Length; i++)
            {
                Seam s = _seams[i];
                float a = t - s.Delay;
                if (a < 0f) continue;
                float L = s.Reach * PxMath.OutQuad(PxMath.Clamp(a / 0.45f));
                if (L < 0.5f) continue;

                float dl = (float)Math.Sqrt(s.OutX * s.OutX + s.OutY * s.OutY);
                float dx = s.OutX / dl, dy = s.OutY / dl;
                float px = -dy, py = dx;

                float prevX = s.RootX, prevY = s.RootY;
                for (float q = 0.12f; q <= 1f; q += 0.12f)
                {
                    float wob = 0.7f * (PxMath.Noise(q * 5f + i, s.Seed) - 0.5f) * 2f;
                    float lx = s.RootX + dx * L * q + px * wob;
                    float ly = s.RootY + dy * L * q + py * wob;
                    uint c = q < 0.3f ? _hot[2] : q < 0.65f ? _hot[4] : _hot[5];
                    p.Line(prevX, prevY, lx, ly, c, (1f - 0.4f * q) * softK * alpha);
                    prevX = lx; prevY = ly;
                }

                // 线尖液滴：满长后慢慢坠下
                float dripAge = a - 0.28f;
                if (dripAge > 0f)
                {
                    float fall = 0.5f * 55f * dripAge * dripAge;
                    float tipX = s.RootX + dx * L;
                    float tipY = s.RootY + dy * L;
                    float dk = PxMath.Clamp(1f - dripAge / 0.34f);
                    p.Dot(tipX, tipY + fall, _hot[3], dk * softK * alpha);
                    p.Dot(tipX, tipY + fall - 0.6f, _hot[1], 0.7f * dk * softK * alpha);
                }
            }
        }
    }
}
