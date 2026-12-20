using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流矢·Warmth Dart（px-tech-liushi）：纯特效形状层。
    /// 突刺水平速度线、蓄力上身亮核、落点命中白闪、径向火星、身后甩下的余烬；
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本层不再绘制自绘单位剪影。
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
            float t = _t;

            PxStick.Shake(t, LandAt, 0.16f, 2.0f, _seed + 21, out float shx, out float shy);

            // 1) 突刺水平速度线：沿 -x 方向拉一束
            if (t > ThrustAt && t < LandAt + 0.05f)
            {
                float k = 1f - PxMath.Seg(t, LandAt - 0.05f, LandAt + 0.12f);
                PxStick.SpeedLines(p, -8f + shx, -8f + shy, -1f, 0f, 34f, 14f, 8,
                    _seed + 31, _hot[3], 0.70f * k);
            }

            // 2) 拉满蓄力时上身一点亮核
            float core = PxMath.Seg(t, FullDraw, ThrustAt) * (1f - PxMath.Seg(t, ThrustAt, ThrustAt + 0.12f));
            if (core > 0.02f)
            {
                p.Glow(-4f, -13f, 6f, _hot[2], 0.40f * core);
                p.Dot(-4f, -13f, _hot[0], core);
            }

            // 3) 落点命中定格白闪
            PxStick.Impact(p, LX + shx, LY + shy, t, LandAt, 12f, 0.95f,
                _hot[0], _hot[2], _hot[1], _seed + 41, 9, 0.22f);

            // 4) 落点径向火星（上扇为主）
            PxStick.Sparks(p, LX, LY, t, LandAt + 0.04f, 0.50f, 20,
                -2.7f, -0.4f, 35f, 110f, 220f, _seed + 51, _spark, 1f, 1.3f, -1f);

            // 5) 冲刺身后甩下的余烬：边冷边坠
            DrawTrailEmbers(p, t);
        }

        /// <summary>冲刺路径上甩下的余烬：从出手点沿轨迹散落，渐冷下坠。</summary>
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
