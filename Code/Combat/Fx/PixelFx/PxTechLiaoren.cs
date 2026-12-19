using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎刃·Blazing Slash（px-tech-liaoren）：WorldBox 单位逐帧动作重做。
    /// 关键姿态链：站立（预备）→ 侧身举臂过顶、上身后仰压腿（蓄势 squash）→
    /// 一记斜下劈斩：右臂由右上扫向左下、身形前压 stretch（2~3 帧大姿态变化 + 3 道姿态错位残影 +
    /// 月牙弧刃贴目标划下 + 平行速度线）→ 命中定格（白闪冲击帧 + 震屏 + 冲击环/火星）→
    /// 缓冲回弹：手臂收半、身形回正 → 刃路残迹冷却变暗，身上焦线留到收尾（余韵）。
    /// 136×104、原点 (44,92)、0.75s 一次性、30fps、贴地。
    /// </summary>
    public sealed class PxTechLiaoren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-liaoren", "燎刃·Blazing Slash",
            136, 104, 44, 92, 0.75f, 30, "ground");

        private const float Windup = 0.08f;   // 起手压刃
        private const float Sweep = 0.16f;    // 挥出
        private const float Hold = 0.06f;      // 刃头停住一瞬
        private const float Trail = 0.24f;     // 残迹火线冷却时长
        private const float HitAt = Windup + Sweep * 0.65f;

        // 月牙弧刃几何：圆心 (6,-26)，从右上 -0.85rad 扫到左下 2.45rad
        private const float ArcCx = 6f, ArcCy = -26f, ArcR = 25f;
        private const float ArcA0 = -0.85f, ArcA1 = 2.45f;

        // 身上焦线两端（斜下斩留下的割痕）
        private const float ScX0 = -4f, ScY0 = -40f, ScX1 = 18f, ScY1 = -14f;

        private readonly uint[] _hot;
        private readonly uint _char;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        public PxTechLiaoren() : this(null, 3) { }

        public PxTechLiaoren(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _char = PxColor.Hex("#33160A");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _seed = seed * 17 + 5;
        }

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -16f,  0f, -8f,  0f, 10f,  0f, -10f, 0f, 10f,  0f, 1.00f, // 站立
            0.100f, 0f, -16f,-10f, -10f, 0f,132f, 12f, -12f, 2f, 14f, -2f, 0.92f, // 举臂过顶后仰
            0.220f, 0f, -15f, 16f, -14f, 0f, 52f, 42f, -16f, 6f, 16f, -6f, 1.08f, // 斜下劈斩（stretch）
            0.320f, 0f, -15f, 10f, -12f, 0f, 34f, 20f, -14f, 4f, 14f, -4f, 1.00f, // 斩定格
            0.600f, 0f, -15f,  2f, -8f,  0f, 14f,  0f, -10f, 0f, 10f,  0f, 0.97f, // 回弹回正
            1.000f, 0f, -16f,  0f, -8f,  0f, 10f,  0f, -10f, 0f, 10f,  0f, 1.00f,
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.15f, 0.100f, 0.30f, 0.220f, 1.00f, 0.320f, 0.80f,
            0.600f, 0.35f, 1.000f, 0.10f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.90f, 0.320f, 0.95f, 0.700f, 0.80f, 0.950f, 0.30f, 1.000f, 0.05f
        };

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        public void DrawBack(PxPainter p)
        {
            // 脚下影子
            p.Ellipse(0f, 1.2f, 9f, 2.0f, _hot[6], 0.30f);
        }

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / 0.75f;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, HitAt, 0.18f, 2.2f, _seed + 21, out float shx, out float shy);

            // 1) 挥斩途中的姿态错位残影（3 道淡影）
            float sm = PxMath.Seg(u, 0.130f, 0.180f) * (1f - PxMath.Seg(u, 0.260f, 0.360f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.065f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 2) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 3) 月牙弧刃：起手后由右上扫向左下，刃头白热、刃尾橙红收边，带 2 道拖影
            DrawCrescent(p, t, shx, shy);

            // 4) 挥斩方向的平行速度线（右上 → 左下）
            if (t > Windup && t < Windup + Sweep + Hold)
            {
                float k = 1f - PxMath.Seg(t, Windup + Sweep, Windup + Sweep + Hold + 0.10f);
                PxStick.SpeedLines(p, 8f + shx, -24f + shy, -0.70f, 0.71f, 22f, 16f, 7,
                    _seed + 31, _hot[3], 0.70f * k);
            }

            // 5) 命中定格白闪
            PxStick.Impact(p, 10f + shx, -24f + shy, t, HitAt, 18f, 0.92f,
                _hot[0], _hot[2], _hot[1], _seed + 41, 9, 0.20f);

            // 6) 命中火星：沿斩出方向扇出
            PxStick.Sparks(p, 10f, -24f, t, HitAt, 0.55f, 16,
                1.5f, 3.7f, 40f, 140f, 260f, _seed + 51, _spark, 1f, 1.3f, -1f);

            // 7) 身上焦黑割线：命中后保留到残迹冷却，两侧余热红边
            DrawScorch(p, t);
        }

        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>月牙弧刃：扫动进度 head 从 ArcA0 推到 ArcA1；起手短痕预热。</summary>
        private void DrawCrescent(PxPainter p, float t, float shx, float shy)
        {
            if (t < Windup - 0.03f) return;
            float fade = 1f - PxMath.Seg(t, Windup + Sweep + Hold, Windup + Sweep + Hold + Trail);
            if (fade <= 0.01f) return;

            float sweep = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t - Windup, 0f, Sweep));
            float head = PxMath.Lerp(ArcA0, ArcA1, sweep);
            float w = 10f * (0.35f + 0.65f * sweep);
            PxStick.Crescent(p, ArcCx + shx, ArcCy + shy, ArcR, ArcA0, head, w, 1f,
                _hot[0], _hot[2], _hot[5], fade, 2, 0.11f, 0.52f);
        }

        /// <summary>斜下斩留下的焦黑割线：暗底中线 + 两侧余热红边，随残迹冷却变暗。</summary>
        private void DrawScorch(PxPainter p, float t)
        {
            if (t < HitAt) return;
            float age = t - HitAt;
            float emberK = PxMath.Clamp(1f - age / 0.45f);
            const int N = 10;
            for (int i = 0; i <= N; i++)
            {
                float q = i / (float)N;
                float x = PxMath.Lerp(ScX0, ScX1, q);
                float y = PxMath.Lerp(ScY0, ScY1, q);
                p.Dot(x, y, _char, 0.95f);
                p.Dot(x + 0.6f, y + 0.5f, _char, 0.80f);
                p.Dot(x - 0.6f, y - 0.5f, _char, 0.75f);
                p.Dot(x, y - 1f, _hot[5], 0.80f);
                p.Dot(x, y + 1f, _hot[5], 0.80f);
                p.Dot(x, y - 1f, _hot[4], 0.40f + 0.35f * emberK);
                p.Dot(x, y + 1f, _hot[4], 0.40f + 0.35f * emberK);
                if (PxMath.Rand(i, 77, 5) > 0.45f)
                    p.Dot(x, y, _hot[4], 0.40f + 0.25f * emberK);
            }
        }
    }
}
