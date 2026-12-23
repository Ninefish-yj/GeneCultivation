using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灰步·Ash Step（px-tech-huibu）：塌灰窜位聚形特效。
    /// 现象母题：原地塌成一蓬灰，灰团低弧窜到另一处聚起——路上拖一道贴地灰痕，落点灰烬回聚成光晕，
    /// 成形时一记轻冲击帧 + 小震屏，收尾余灰落定、灰痕淡出。
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画窜位碎灰团、贴地灰痕、落点光晕、冲击帧、灰渣等纯特效形状。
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

        /// <summary>落点成形透明度：0.56s 起聚，1.08s 成形。</summary>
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

            // 起手灰堆 + 全程贴地灰床（实心暗阶：保证首帧非空、中段覆盖托底）
            float bedK = 1f - 0.40f * PxMath.Seg(_t, ReformEnd, Duration);
            float op = 1f - PxMath.Seg(_t, CollapseEnd, TravelEnd);
            p.Ellipse(0f, 0.4f, 7.6f, 2.2f, _ash[1], 1f);
            p.Ellipse(LX, 0.5f, 7.4f, 2.2f, _ash[1], 1f);
            p.Ellipse(0f, 0.3f, 4.8f, 1.4f, _ash[2], 1f);
            p.Ellipse(LX, 0.4f, 4.6f, 1.4f, _ash[2], 1f);
            if (op > 0f)
            {
                p.Ellipse(0f, 0.3f, 4.2f * (0.55f + 0.45f * op), 1.3f, _ash[2], 1f);
                p.Ellipse(0f, 0.1f, 2.4f * (0.55f + 0.45f * op), 0.9f, _ash[3], 1f);
            }
            // 落点脚下实心暗影（随回聚增强）
            p.Ellipse(LX, 0.6f, 7f, 1.6f, _ash[1], Math.Max(0.30f * RefAlpha(), 0f) > 0f ? 1f : 0f);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            PxStick.Shake(t, ReformEnd, 0.18f, 1.6f, _seed + 21, out float shx, out float shy);

            // 0) 起手塌灰：原地灰堆上聚拢的碎灰粒（t=0 即非空）
            DrawOpening(p, t);

            // 1) 飞行碎灰团
            DrawTravelAsh(p, t);

            // 2) 落点回聚光晕
            float ar = RefAlpha();
            if (ar > 0.02f)
            {
                float uR = PxMath.Seg(t, TravelEnd, ReformEnd);
                if (uR > 0.30f)
                    p.Glow(LX, CY, 8f * uR, _cols[1], 0.16f * ar);
            }

            // 3) 成形轻冲击帧（暖灰，不做硬白爆）
            PxStick.Impact(p, LX + shx, CY + shy, t, ReformEnd, 11f, 0.90f,
                _ash[4], _cols[0], _cols[1], _seed + 31, 8, 0.20f);

            // 4) 原地冒烟灰堆 + 上浮烟点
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

            // 5) 落点聚起时甩出的几粒暖灰渣
            PxStick.Shards(p, LX, -10f, t - ReformEnd, 7, -2.6f, -0.5f, 30f, 80f, 160f,
                _seed + 41, 1.8f, _ash[3], _ash[0], 1f, 1f, -1f, 0.40f);
        }

        /// <summary>起手塌灰：原地向内塌缩的一圈碎灰粒（实心，不产出网点）。</summary>
        private void DrawOpening(PxPainter p, float t)
        {
            if (t >= CollapseEnd) return;
            float u = PxMath.Seg(t, 0f, CollapseEnd);
            for (int i = 0; i < 9; i++)
            {
                float ang = PxStick.Tau * i / 9f + 0.4f * PxStick.H(_seed, i, 51);
                float rr = 6.5f * (1f - 0.72f * u) + 0.6f * PxStick.H(_seed, i, 52);
                float x = (float)Math.Cos(ang) * rr;
                float y = -1.2f - 3.6f * (0.30f + 0.70f * PxStick.H(_seed, i, 53)) * (1f - 0.35f * u)
                    - Math.Abs((float)Math.Sin(ang)) * 1.0f;
                p.Circle(x, y, 1.6f - 0.6f * u, i % 3 == 0 ? _ash[4] : _ash[3], 1f);
            }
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
