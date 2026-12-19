using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流矢·Warmth Dart（px-tech-liushi）：WorldBox 单位逐帧动作重做。
    /// 关键姿态链：站立（预备）→ 左腿前跨、后手后拉如拉弓、躯干后坐（蓄势 squash）→
    /// 弓拉满、双臂绷紧（蓄势到顶）→ 突刺：身形水平拉长冲出、前手直刺向左（stretch 1.1 +
    /// 水平速度线 + 3 道姿态错位残影）→ 落点撞击（白闪冲击帧 + 震屏 + 径向火星）→
    /// 冲势收住、身形回稳，余烬坠散（余韵）。
    /// 136×56、原点 (112,28)、1.2s 单发、30fps。
    /// </summary>
    public sealed class PxTechLiushi : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 56;
        public const int FrameOx = 112;
        public const int FrameOy = 28;
        public const float Duration = 1.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-liushi", "流矢·Warmth Dart",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float FullDraw = 0.30f;
        private const float ThrustAt = 0.50f;
        private const float LandAt = 0.68f;
        private const float LX = -34f, LY = -6f;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,   0f,  -7f,  0f, -8f,  0f,  8f,  0f, -10f, 0f, 10f,  0f, 0.76f, // 站立
            0.160f,   0f,  -7f, 10f, -50f, 0f, 40f,-35f, -20f,14f, 12f,  0f, 0.88f, // 拉弓后坐
            0.380f,   0f,  -7f, 14f, -62f,-10f, 48f,-42f, -22f,16f, 14f,  0f, 0.84f, // 弓拉满
            0.520f, -14f,  -7f,-18f, -72f, 0f, 10f,-15f, -26f, 6f, 16f,  0f, 1.00f, // 突刺冲出（stretch）
            0.620f, -18f,  -7f,-14f, -70f, 0f,  8f,-10f, -24f, 6f, 15f,  0f, 0.98f, // 冲刺保持
            0.800f, -14f,  -7f,  2f, -20f, 0f, 12f,  0f, -12f, 0f, 12f,  0f, 0.90f, // 收势回稳
            1.000f, -12f,  -7f,  0f, -16f, 0f, 10f,  0f, -12f, 0f, 12f,  0f, 0.88f,
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.12f, 0.160f, 0.35f, 0.380f, 0.55f, 0.520f, 1.00f,
            0.620f, 0.75f, 0.800f, 0.30f, 1.000f, 0.08f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.85f, 0.620f, 0.95f, 0.850f, 0.80f, 0.950f, 0.35f, 1.000f, 0.05f
        };

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        public PxTechLiushi() : this(null, 5) { }

        public PxTechLiushi(uint[] palette = null, int seed = 5)
        {
            _hot = palette ?? new[]
            {
                PxColor.Hex("#FFF3D8"), PxColor.Hex("#FFE8B8"), PxColor.Hex("#FFC06A"),
                PxColor.Hex("#FF8A3A"), PxColor.Hex("#E85A1A"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _spark = new[] { _hot[0], _hot[2], _hot[3], _hot[5] };
            _seed = seed * 29 + 11;
        }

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
            // 落点将燃未燃的一点余光，飞行段就有，不黑屏
            if (_t < LandAt)
            {
                float k = 1f - PxMath.Smooth(FullDraw, LandAt, _t);
                p.Glow(LX, LY, 5f, _hot[3], 0.12f * k);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Duration;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, LandAt, 0.16f, 2.0f, _seed + 21, out float shx, out float shy);

            // 1) 突刺途中的姿态错位残影（3 道淡影，拖在身后右侧）
            float sm = PxMath.Seg(u, 0.430f, 0.500f) * (1f - PxMath.Seg(u, 0.580f, 0.680f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 2) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 3) 突刺水平速度线：沿 -x 方向拉一束
            if (t > ThrustAt && t < LandAt + 0.05f)
            {
                float k = 1f - PxMath.Seg(t, LandAt - 0.05f, LandAt + 0.12f);
                PxStick.SpeedLines(p, -8f + shx, -8f + shy, -1f, 0f, 34f, 14f, 8,
                    _seed + 31, _hot[3], 0.70f * k);
            }

            // 4) 拉满蓄力时胸口一点亮核
            float core = PxMath.Seg(t, FullDraw, ThrustAt) * (1f - PxMath.Seg(t, ThrustAt, ThrustAt + 0.12f));
            if (core > 0.02f)
            {
                p.Glow(-4f, -13f, 6f, _hot[2], 0.40f * core);
                p.Dot(-4f, -13f, _hot[0], core);
            }

            // 5) 落点命中定格白闪
            PxStick.Impact(p, LX + shx, LY + shy, t, LandAt, 12f, 0.95f,
                _hot[0], _hot[2], _hot[1], _seed + 41, 9, 0.22f);

            // 6) 落点径向火星（上扇为主）
            PxStick.Sparks(p, LX, LY, t, LandAt + 0.04f, 0.50f, 20,
                -2.7f, -0.4f, 35f, 110f, 220f, _seed + 51, _spark, 1f, 1.3f, -1f);

            // 7) 冲刺身后甩下的余烬：边冷边坠
            DrawTrailEmbers(p, t);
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
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 7f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>冲刺路径上甩下的余烬：从后手位置沿轨迹散落，渐冷下坠。</summary>
        private void DrawTrailEmbers(PxPainter p, float t)
        {
            const int N = 12;
            for (int i = 0; i < N; i++)
            {
                float delay = 0.10f + 0.42f * PxStick.H(_seed, i, 71);
                float life = 0.45f + 0.30f * PxStick.H(_seed, i, 72);
                float age = t - delay;
                if (age <= 0f || age > life) continue;
                float k = 1f - age / life;
                float x = -PxStick.H(_seed, i, 73) * 26f - 6f + PxStick.HS(_seed, i, 74) * 3f;
                float y = LY + PxStick.HS(_seed, i, 75) * 3f + 12f * age;
                PxEmberBrush.Ember(p, x, y, k, 0.9f, _spark, -0.4f);
            }
        }
    }
}
