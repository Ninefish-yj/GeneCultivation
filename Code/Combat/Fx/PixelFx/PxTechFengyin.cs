using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 风引·Wind Draw（px-tech-fengyin）：WorldBox 单位逐帧动作重做。
    /// 动作母题：万线归一——起手四周散着方向不一的短乱流线、WorldBox 单位张臂拢势 → 风线被拉向中心加速收拢，
    /// 双手收至胸前压成一团亮核 → 归一冲击定格（白闪爆点 + 外扩环 + 放射线）→ 松手回弹、风线散成短纹余韵。
    /// 220×80、原点 (24,44)、1.0s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechFengyin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengyin", "风引·Wind Draw", 220, 80, 24, 44, 1.0f, 30, "ground");

        private const float StrayEnd = 0.18f;
        private const float MergeAt = 0.54f;
        private const float ReleaseEnd = 0.80f;
        private const float TailEnd = 0.88f;

        // 归一核心（局部坐标）
        private const float Cx = 10f, Cy = -16f;
        private const int N = 26;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 10f, -14f,  0f, -38f, -20f,  38f,  20f, -16f, 12f,  16f, -12f, 1.00f, // 张臂拢势
            0.180f, 10f, -12f, -2f, -26f, -68f,  26f, -68f, -20f, 30f,  20f, -30f, 0.93f, // 收臂向内
            0.360f, 10f, -11f,  0f, -22f, -76f,  22f, -76f, -22f, 34f,  22f, -34f, 0.90f, // 压紧蓄势（squash）
            0.520f, 10f, -13f,  2f, -18f, -70f,  18f, -70f, -16f, 20f,  16f, -20f, 1.04f, // 抱核归一
            0.640f, 10f, -13f,  2f, -16f, -66f,  16f, -66f, -16f, 18f,  16f, -18f, 1.02f, // 归一 hold
            0.800f, 10f, -13f,  0f, -24f, -20f,  24f,  20f, -14f, 10f,  14f, -10f, 1.00f, // 松手回弹
            1.000f, 10f, -13f,  1f, -16f, -10f,  16f,  10f, -14f,  8f,  14f,  -8f, 1.00f,
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.15f, 0.180f, 0.35f, 0.360f, 0.70f, 0.520f, 1.00f,
            0.640f, 0.80f, 0.800f, 0.30f, 1.000f, 0.05f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.30f, 0.180f, 0.60f, 0.520f, 1.00f, 0.640f, 0.90f,
            0.800f, 0.40f, 0.950f, 0.12f, 1.000f, 0.00f
        };

        public PxTechFengyin(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFEBC8"), PxColor.Hex("#FFC078"),
                PxColor.Hex("#FF8A38"), PxColor.Hex("#C24E16"), PxColor.Hex("#7A2C0E"),
                PxColor.Hex("#2E1209")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _seed = seed * 29 + 13;
        }

        public void Update(float dt) { _t += dt; }

        private uint HeatColor(float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(_hot[6], _hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(_hot[5], _hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(_hot[4], _hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(_hot[2], _hot[0], (heat - 0.86f) / 0.14f);
        }

        public void DrawBack(PxPainter p)
        {
            // 背层留空：风线与骨架全在前层表达
        }

        public void Draw(PxPainter p)
        {
            float t = _t, u = t;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, MergeAt, 0.20f, 2.2f, _seed + 21, out float shx, out float shy);

            // 1) 万线收拢：四散风线加速归向核心
            DrawConvergeLines(p, t, shx, shy);

            // 2) 收拢残影（smear）：压核前后 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.340f, 0.380f) * (1f - PxMath.Seg(u, 0.540f, 0.660f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 3) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 4) 核心亮核（收拢渐热，归一后冷却）
            float core = PxMath.Seg(t, 0.20f, 0.50f) * (1f - PxMath.Seg(t, 0.70f, 0.85f));
            if (core > 0.02f)
            {
                p.Glow(Cx + shx, Cy + shy, 7f + 8f * core, _hot[2], 0.42f * core);
                p.Dot(Cx + shx, Cy + shy, _hot[0], Math.Min(1f, 0.85f * core));
            }

            // 5) 归一冲击定格：白闪爆点 + 外扩环 + 放射线
            PxStick.Impact(p, Cx + shx, Cy + shy, t, MergeAt, 16f, 0.75f, _hot[0], _hot[2],
                _hot[1], _seed + 31, 9, 0.20f);
            DrawMergeRing(p, t, shx, shy);

            // 6) 归一火星：向外一散即收
            PxStick.Sparks(p, Cx, Cy, t, MergeAt, 0.50f, 14, -3.14f, 3.14f, 26f, 60f, 100f,
                _seed + 41, _spark, 0.55f, 1.3f, 30f);

            // 7) 收尾残留烬点，不出现全空帧
            if (t > TailEnd - 0.08f)
                p.Dot(Cx + 4f, Cy + 6f, _hot[3], 0.60f);
        }

        /// <summary>画一层骨架（heat 定色：炭灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>
        /// 万线归一：每条风线按固定方向从外圈加速收向核心；归一后收成绕核短条纹再散掉。
        /// </summary>
        private void DrawConvergeLines(PxPainter p, float t, float shx, float shy)
        {
            for (int i = 0; i < N; i++)
            {
                float ang = PxStick.H(_seed, i, 1) * PxStick.Tau;
                float r0 = 22f + 30f * PxStick.H(_seed, i, 2);
                float delay = 0.05f * PxStick.H(_seed, i, 3);
                float q = PxMath.Seg(t, 0.14f + delay, 0.50f + delay);

                // 归一后：线条收拢成短纹绕核，再随回弹散掉
                float ret = 1f - PxMath.Seg(t, 0.58f, ReleaseEnd);
                float rad = r0 * (1f - q) * (1f - q) * (0.30f + 0.70f * ret);

                float q2 = Math.Max(0f, q - 0.10f);
                // 起手未收拢时，尾段收成外圈短乱流线，避免零长度点
                float rad2 = q < 0.01f ? rad * 0.75f
                    : r0 * (1f - q2) * (1f - q2) * (0.30f + 0.70f * ret);

                float wob = 0.12f * (float)Math.Sin(t * 8f + i * 1.7f);
                float ca = (float)Math.Cos(ang + wob), sa = (float)Math.Sin(ang + wob);
                const float sy = 0.40f;

                // 安全边距：全部收在画布内，不触裁切
                float hx = Math.Max(-16f, Math.Min(84f, Cx + shx + ca * rad));
                float hy = Math.Max(-36f, Math.Min(28f, Cy + shy + sa * rad * sy));
                float tx = Math.Max(-16f, Math.Min(84f, Cx + shx + ca * rad2));
                float ty = Math.Max(-36f, Math.Min(28f, Cy + shy + sa * rad2 * sy));

                uint col = q > 0.70f ? _hot[1] : q > 0.40f ? _hot[2] : _hot[3];
                float a = 0.85f * (0.35f + 0.65f * q) * (0.30f + 0.70f * ret);
                p.Line(tx, ty, hx, hy, col, a);
                if (q > 0.60f) p.Dot(hx, hy, _hot[1], a * 0.8f);
            }
        }

        /// <summary>归一冲击波：贴地椭圆环 OutCubic 外扩 + 贴地放射短丝。</summary>
        private void DrawMergeRing(PxPainter p, float t, float shx, float shy)
        {
            float age = t - MergeAt;
            if (age < 0f) return;
            float q = PxMath.Seg(age, 0f, 0.30f);
            if (q >= 1f) return;
            float e = PxMath.OutCubic(q);
            float rx = 8f + 22f * e;
            float ry = rx * 0.34f;
            float a = (float)Math.Pow(1f - q, 1.25f);
            float cx = Cx + shx, cy = Cy + shy;

            uint c1 = q < 0.35f ? _hot[0] : _hot[1];
            PxStick.Ring(p, cx, cy, rx, ry, 3.5f - 2.0f * q, c1, a, 0.16f, 0f, 0);

            if (q < 0.5f)
                PxStick.Rays(p, cx, cy, rx * 0.90f, rx * 1.05f + 6f, 12, 0f, PxStick.Tau,
                    _seed + 5, _hot[2], 0.75f * (1f - q * 2f), 0.34f, 0.35f);
        }
    }
}
