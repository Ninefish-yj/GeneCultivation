using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 淤泥漫开（mud-tide，九律被动「三拍演出」水系特效之一）：落点泥滩自半径 8px 贴地（sy≈0.3）
    /// 蠕动漫开到 ~68px，泥色斑驳 + 浅水高光条 + 边缘浮沫气泡；中段稳定反光，收尾留淡泥痕渐灭。
    /// 160×84、原点 (80,50)、时长 1.6s 一次性；领域圈半径 72px。纯确定性随机（PxMath.Rng / 噪声）。
    /// </summary>
    public sealed class PxMudTide : IPxEffect, IPxDomainFieldEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("mud-tide", "淤泥漫开",
            160, 84, 80, 50, 1.6f, 30, "ground");

        /// <summary>领域圈（边界环）在画布上的水平半径 px：72。</summary>
        public float DiskRadiusPx { get { return 72f; } }

        private const float SY = 0.30f, R0 = 8f, R1 = 68f;
        private const float T_SPREAD = 0.8f, T_HOLD = 1.2f;

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxMath.Rng _r;
        private float _t;

        public PxMudTide() : this(null, 11) { }

        public PxMudTide(uint[] palette = null, int seed = 11)
        {
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _c = PxColor.Fit(palette ?? DefaultMud(), 8);
        }

        private static uint[] DefaultMud() => new[]
        {
            PxColor.Hex("#1c1810"), PxColor.Hex("#2a2418"), PxColor.Hex("#3e3626"), PxColor.Hex("#4a3c24"),
            PxColor.Hex("#5a4a30"), PxColor.Hex("#6a8a6a"), PxColor.Hex("#6fc4ee"), PxColor.Hex("#eefbff")
        };

        private float Radius()
        {
            if (_t < T_SPREAD) return R0 + (R1 - R0) * PxMath.OutCubic(_t / T_SPREAD);
            return R1;
        }

        /// <summary>前沿径向扰动：噪声分段让泥滩外缘呈蠕动轮廓。</summary>
        private float Edge(float theta)
        {
            return 1f + 0.16f * PxMath.Noise(theta * 3.1f + _seed * 0.7f, _seed)
                + 0.08f * PxMath.Noise(theta * 6.7f, _seed + 5);
        }

        private float Fade()
        {
            float inK = PxMath.Smooth(0f, 0.12f, _t);
            float outK = 1f - PxMath.Smooth(Meta.Duration - 0.35f, Meta.Duration - 0.05f, _t);
            return inK * outK;
        }

        /// <summary>泥面保留强度：淡出段仍留一层淡泥痕到结束。</summary>
        private float MudKeep()
        {
            return 1f - 0.55f * PxMath.Smooth(T_HOLD, Meta.Duration, _t);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        private void Body(PxPainter p, float fade, float keep)
        {
            float R = Radius();
            if (R < 3f) return;
            float rx = R, ry = R * SY;
            p.Shade(-rx - 1f, -ry - 1f, rx + 1f, 1f, (x, y, o) =>
            {
                if (y > 0f) return; // 地面线：线以下不画
                float dx = x / rx, dy = y / ry;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d <= 0f) { o.C = _c[2]; o.A = 0.85f * fade * keep; return; }
                float theta = (float)Math.Atan2(dy, dx);
                float e = d * Edge(theta);
                if (e > 1f) return;

                float n = PxMath.Noise2(x * 0.16f, y * 0.16f + _t * 0.25f, _seed + 2);
                // 泥色斑驳：深泥 → 中泥 → 浅泥，局部干斑
                uint col;
                if (n < -0.3f) col = _c[1];
                else if (n < 0.2f) col = _c[2];
                else if (n < 0.55f) col = _c[3];
                else col = _c[4];

                float a = 0.85f * fade * keep;
                // 浅水高光条：随时间缓慢流动的青白细弧
                if (e < 0.75f)
                {
                    float u = x * 0.07f + y * 0.04f - _t * 0.3f;
                    float s = (float)Math.Sin(u * 2.4f);
                    if (s > 0.93f && n > -0.1f) { col = _c[7]; a = 0.35f * fade * keep; }
                    else if (s > 0.78f && n > -0.1f) { col = _c[6]; a = 0.3f * fade * keep; }
                }
                // 前沿水光：外缘一圈偏亮的青绿湿边
                if (e > 0.94f) { col = _c[6]; a = 0.8f * fade * keep; }
                else if (e > 0.86f) { col = _c[5]; a = 0.75f * fade * keep; }

                o.C = col;
                o.A = a;
            });
        }

        private void Foam(PxPainter p, float fade, float keep)
        {
            float R = Radius();
            if (R < 10f || fade * keep < 0.04f) return;
            for (int k = 0; k < 4; k++)
            {
                float ph = PxMath.Fract(_t / Meta.Duration * 1.4f + k * 0.27f);
                float ang = PxMath.Rand(k, _seed) * PxMath.TAU;
                float rf = 0.55f + 0.35f * PxMath.Rand(k, _seed + 1);
                float bx = (float)Math.Cos(ang) * R * rf;
                float by = (float)Math.Sin(ang) * R * rf * SY;
                if (by > 0f) by = -by;

                if (ph < 0.6f)
                {
                    float sw = ph / 0.6f;
                    float rr = 1f + 1.6f * PxMath.OutCubic(sw);
                    PxWaterLib.Billow(p, bx, by, rr, _c, fade * keep * (1f - sw * 0.25f));
                }
                else
                {
                    float q = (ph - 0.6f) / 0.4f;
                    float ringR = 2f + 6f * q;
                    float a = (1f - q) * 0.7f * fade * keep;
                    for (int i = 0; i < 10; i++)
                    {
                        float a2 = i / 10f * PxMath.TAU;
                        p.Dot(bx + (float)Math.Cos(a2) * ringR, by + (float)Math.Sin(a2) * ringR * SY, _c[6], a);
                    }
                }
            }
        }

        public void DrawBack(PxPainter p)
        {
            float fade = Fade();
            if (fade <= 0.01f) return;
            float R = Radius();
            p.Glow(0f, 0f, R * 1.15f, _c[6], 0.10f * fade);
        }

        public void Draw(PxPainter p)
        {
            float fade = Fade();
            if (fade <= 0.01f) return;
            float keep = MudKeep();
            Body(p, fade, keep);
            Foam(p, fade, keep);

            // 滩面两条缓慢漂动的浅青反光弧
            float drift = (float)Math.Sin(_t * 0.8f) * 3f;
            p.Line(-18f + drift, -2.5f, 12f + drift, -3.5f, _c[6], 0.14f * fade * keep);
            p.Line(-8f - drift, -1f, 18f - drift, -2f, _c[7], 0.08f * fade * keep);
        }
    }
}
