using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灰步·Ash Step（px-tech-huibu）：WorldBox 单位逐帧动作重做。
    /// 现象母题：塌灰窜位聚形——原地身形塌成一蓬灰，灰团低弧窜到另一处，重新聚回人形。
    /// 关键姿态链：站立（预备）→ 蹲身收臂、身形压扁内收成灰蓬（塌缩 squash 0.70）→
    /// 灰团/碎灰点沿低弧窜向落点（拖一道贴地灰痕 + 姿态残影消散）→ 落点灰烬从地面重新立起
    /// （OutCubic 回弹成形，hold 2~4 帧 + 轻冲击帧 + 小震屏）→ 余灰落定、身形淡出（余韵）。
    /// 136×96、原点 (68,80)、1.6s 单发、30fps、贴地。
    /// </summary>
    public sealed class PxTechHuibu : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 96;
        public const int FrameOx = 68;
        public const int FrameOy = 80;
        public const float Duration = 1.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-huibu", "灰步·Ash Step",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float CollapseEnd = 0.25f;
        private const float TravelEnd = 0.62f;
        private const float ReformEnd = 1.08f;
        private const float CY = -17f;
        private const float LX = 34f;   // 落点水平距离

        // 原地塌缩姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseCollapse =
        {
            0.000f, 0f, -14f,  0f, -12f,  0f,  12f,  0f, -10f,  0f, 10f,  0f, 0.90f, // 站立
            0.400f, 0f, -11f,  6f, -40f, -50f, 40f, 50f, -18f, 20f, 18f,-20f, 0.84f, // 蹲身收臂
            1.000f, 0f,  -8f,  4f, -30f, -70f, 30f, 70f, -14f, 26f, 14f,-26f, 0.70f, // 压扁成灰蓬
        };

        // 落点回聚姿态（层内坐标，绘制时平移 +LX）
        private static readonly float[] PoseReform =
        {
            0.000f, 0f,  -8f,  8f, -30f, -60f, 30f, 60f, -14f, 24f, 14f,-24f, 0.60f, // 灰堆里塌坐
            0.300f, 0f, -11f,  4f, -34f, -30f, 34f, 30f, -16f, 14f, 16f,-14f, 0.80f, // 撑地起势
            0.650f, 0f, -14f,  0f, -14f,  0f, 14f,  0f, -10f,  0f, 10f,  0f, 0.92f, // 立起成形
            1.000f, 0f, -14f,  0f, -12f,  0f, 12f,  0f, -10f,  0f, 10f,  0f, 0.90f, // 定格
        };

        private readonly uint[] _ash;
        private readonly uint[] _cols;
        private readonly int _seed;
        private float _t;

        public PxTechHuibu() : this(null, 11) { }

        public PxTechHuibu(uint[] palette = null, int seed = 11)
        {
            _ash = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1A120E"), PxColor.Hex("#3E2E24"), PxColor.Hex("#6B5244"),
                PxColor.Hex("#96725A"), PxColor.Hex("#C29872")
            }, 5);
            _cols = new[]
            {
                PxColor.Hex("#FF8A3A"), PxColor.Hex("#C83E12"),
                PxColor.Hex("#6B5244"), PxColor.Hex("#3E2E24")
            };
            _seed = seed * 17 + 3;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>原地人形透明度：0.16s 后随塌缩散尽。</summary>
        private float OrigAlpha() { return 1f - PxMath.Seg(_t, 0.16f, CollapseEnd); }

        /// <summary>落点人形透明度：0.56s 起聚，1.08s 成形。</summary>
        private float RefAlpha() { return PxMath.Seg(_t, TravelEnd - 0.06f, ReformEnd); }

        public void DrawBack(PxPainter p)
        {
            // 贴地灰痕：从原地拖向落点，近处深、远处淡
            if (_t > CollapseEnd)
            {
                float trail = 1f - PxMath.Seg(_t, ReformEnd, Duration);
                for (float x = 0f; x <= LX; x += 1.5f)
                {
                    float q = x / LX;
                    float wob = 1f + 0.3f * (PxStick.H(_seed, (int)Math.Round(x), 4) - 0.5f) * 2f;
                    p.Blend(x, 0.1f, _ash[3], 0.12f * (1f - q) * wob * trail);
                    p.Blend(x, -0.6f, _ash[1], 0.30f * (1f - q) * wob * trail);
                }
            }

            // 落点脚下淡影
            p.Ellipse(LX, 0.6f, 7f, 1.6f, _ash[1], 0.30f * RefAlpha());
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            PxStick.Shake(t, ReformEnd, 0.18f, 1.6f, _seed + 21, out float shx, out float shy);

            // 1) 原地塌缩人形
            float ao = OrigAlpha();
            if (ao > 0.02f)
            {
                float uO = PxMath.Seg(t, 0f, CollapseEnd);
                PxStick.Figure pose = PxStick.SamplePose(uO, PoseCollapse);
                pose.Hx += shx;
                pose.Hy += shy;
                uint body = PxColor.Mix(_ash[2], _ash[3], uO * 0.6f);
                PxStick.DrawFigure(p, pose, body, 0u, ao, 2);
            }

            // 2) 窜位途中的姿态残影：原地人形塌散前的 2 道淡影
            float sm = PxMath.Seg(t, 0.12f, 0.20f) * (1f - PxMath.Seg(t, 0.26f, 0.36f));
            if (sm > 0.01f)
                PxStick.Smear(p, t / Duration, 0.08f, 2, 0.50f, uu => DrawCollapseGhost(p, uu, 0.8f * sm));

            // 3) 飞行碎灰团
            DrawTravelAsh(p, t);

            // 4) 落点回聚人形
            float ar = RefAlpha();
            if (ar > 0.02f)
            {
                float uR = PxMath.Seg(t, TravelEnd, ReformEnd);
                PxStick.Figure pose = PxStick.SamplePose(uR, PoseReform);
                pose.Hx += LX + shx;
                pose.Hy += shy;
                uint body = PxColor.Mix(_ash[2], _ash[3], 0.35f + 0.35f * uR);
                uint core = uR > 0.55f ? _cols[0] : 0u;
                PxStick.DrawFigure(p, pose, body, core, ar, 2);
                if (uR > 0.30f)
                    p.Glow(LX, CY, 8f * uR, _cols[1], 0.16f * ar);
            }

            // 5) 成形轻冲击帧（暖灰，不做硬白爆）
            PxStick.Impact(p, LX + shx, CY + shy, t, ReformEnd, 11f, 0.90f,
                _ash[4], _cols[0], _cols[1], _seed + 31, 8, 0.20f);

            // 6) 原地冒烟灰堆 + 上浮烟点
            if (t > CollapseEnd)
            {
                float settle = 1f - PxMath.Smooth(TravelEnd, Duration, t);
                GroundAsh(p, 0f, settle);
                for (int i = 0; i < 3; i++)
                {
                    float age = PxMath.Wrap(t * 0.8f + i * 0.33f, 1f);
                    float sx = (i - 1f) * 1.5f + (float)Math.Sin(age * 4f) * 1.1f;
                    float sy = -1.5f - age * 7f;
                    p.Blend(sx, sy, _ash[2], 0.24f * (1f - age) * settle);
                }
            }

            // 7) 落点聚起时甩出的几粒暖灰渣
            PxStick.Shards(p, LX, -10f, t - ReformEnd, 7, -2.6f, -0.5f, 30f, 80f, 160f,
                _seed + 41, 1.8f, _ash[3], _ash[0], 1f, 1f, -1f, 0.40f);
        }

        private void DrawCollapseGhost(PxPainter p, float u, float alpha)
        {
            float uO = PxMath.Seg(u, 0f, CollapseEnd);
            PxStick.Figure pose = PxStick.SamplePose(uO, PoseCollapse);
            PxStick.DrawFigure(p, pose, _ash[2], 0u, alpha, 2);
        }

        /// <summary>碎灰团：从原地脱开，沿低弧窜向落点，路上留灰。</summary>
        private void DrawTravelAsh(PxPainter p, float t)
        {
            const int N = 26;
            for (int i = 0; i < N; i++)
            {
                float b0 = 0.10f + 0.45f * PxStick.H(_seed, i, 11);
                float life = 0.35f + 0.20f * PxStick.H(_seed, i, 12);
                float age = t - b0;
                if (age <= 0f || age > life) continue;
                float q = age / life;
                float jx = PxStick.HS(_seed, i, 13) * 3f;
                float jy = PxStick.HS(_seed, i, 14) * 3f;
                float x = LX * q + jx * (1f - q);
                float y = -12f - 9f * (float)Math.Sin(Math.PI * q) + jy;
                float k = 1f - q;
                uint c = k > 0.55f ? _ash[4] : k > 0.30f ? _ash[3] : _ash[2];
                p.Dot(x, y, c, 0.85f * k);
                if (k > 0.5f) p.Glow(x, y, 1.6f, _cols[0], 0.12f * k);
            }
        }

        /// <summary>原地一摊冒烟的灰：压扁椭圆混合点。</summary>
        private void GroundAsh(PxPainter p, float cx, float settle)
        {
            const float rx = 6f, ry = 1.4f;
            for (int gy = -(int)Math.Ceiling(ry); gy <= (int)Math.Ceiling(ry); gy++)
                for (int gx = -(int)Math.Ceiling(rx); gx <= (int)Math.Ceiling(rx); gx++)
                {
                    float dx = gx / rx, dy = gy / Math.Max(0.7f, ry);
                    if (dx * dx + dy * dy > 1f) continue;
                    p.Blend(cx + gx, gy, PxColor.Mix(_ash[0], _ash[1], 0.5f), (0.16f + 0.16f * settle));
                }
        }
    }
}
