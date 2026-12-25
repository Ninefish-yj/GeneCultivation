using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 回澜·Returning Wave（px-tech-huilan）：纯特效形状层。
    /// 退出去的浪势从身外两侧卷回自身，两道回卷水弧在体表收拢成护壳，壳缘涟漪轻晃；单位姿态由 ActorPosture 驱动。
    /// 112×96、原点 (56,76)、2.4s、30fps、施法者自身锚点。
    /// </summary>
    public sealed class PxTechHuilan : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 96;
        public const int FrameOx = 56;
        public const int FrameOy = 76;
        public const float Duration = 2.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-huilan", "回澜·Returning Wave",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float PullEnd = 1.20f;
        private const float FadeStart = 1.80f;
        private const float CX = 0f, CY = -18f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechHuilan() : this(null, 41) { }

        public PxTechHuilan(uint[] palette = null, int seed = 41)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            p.Ellipse(CX, 1.2f, 12f, 2.6f, _c[0], 0.30f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float pull = PxMath.Smooth(0.20f, PullEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);

            // 1) 两道回卷浪弧：先在外围，随回澜向内收
            float r = 21f - 8f * pull;
            float wrap = 0.55f + 0.45f * pull;
            // 左弧：从左上卷到左下；右弧镜像
            PxStick.Arc(p, CX, CY, r, (float)Math.PI * (1.05f - 0.20f * wrap),
                (float)Math.PI * (1.95f + 0.20f * wrap), _c[5], 0.85f * fade, 0.8f, 2f);
            PxStick.Arc(p, CX, CY, r, (float)Math.PI * (0.05f - 0.20f * wrap),
                (float)Math.PI * (0.95f + 0.20f * wrap), _c[5], 0.85f * fade, 0.8f, 2f);
            // 弧缘白浪峰
            PxStick.Arc(p, CX, CY, r - 1.6f, (float)Math.PI * (1.12f - 0.16f * wrap),
                (float)Math.PI * (1.88f + 0.16f * wrap), _c[7], 0.65f * fade, 0.8f, 1f);
            PxStick.Arc(p, CX, CY, r - 1.6f, (float)Math.PI * (0.12f - 0.16f * wrap),
                (float)Math.PI * (0.88f + 0.16f * wrap), _c[7], 0.65f * fade, 0.8f, 1f);

            // 2) 收拢成壳：弧贴到体表后，整圈护壳成型
            if (pull > 0.6f)
            {
                float k = (pull - 0.6f) / 0.4f;
                float breath = 0.4f + 0.6f * (float)Math.Sin(t * 2.3f);
                float rx = 13f + 1.0f * breath * k;
                float ry = 20f + 0.9f * breath * k;
                PxStick.Ring(p, CX, CY, rx - 1.6f, ry - 1.4f, 1.6f,
                    _c[2], 0.30f * k * fade, 0.16f, t * 0.5f, 0);
                PxStick.Ring(p, CX, CY, rx, ry, 2.2f, _c[5], 0.80f * k * fade, 0.10f, t * 0.8f, 0);
            }

            // 3) 回卷途中甩出的水珠
            for (int i = 0; i < 6; i++)
            {
                float age = t - (0.25f + i * 0.10f);
                if (age < 0f || age > 0.8f) continue;
                float k = 1f - age / 0.8f;
                float side = i % 2 == 0 ? -1f : 1f;
                float bx = side * (16f - 9f * pull) + PxStick.HS(_seed, i, 61) * 2f;
                float by = CY - 4f - 8f * age + PxStick.HS(_seed, i, 62) * 2f;
                p.Dot(bx, by, _c[6], 0.55f * k * fade);
            }

            // 4) 收尾：壳缘留一点冷光
            if (fade <= 0.05f)
            {
                p.Dot(CX, CY, _c[5], 0.5f);
            }
        }
    }
}
