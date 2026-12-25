using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 潮起·Rising Tide（px-tech-chaoqi）：纯特效形状层。
    /// 地面先渗出薄薄一层水，随后水线一层层往上垫，浅滩里的水一叠高过一叠；单位姿态由 ActorPosture 驱动。
    /// 176×120、原点 (88,86)、2.40s、30fps、贴地铺场锚点。
    /// </summary>
    public sealed class PxTechChaoqi : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 120;
        public const int FrameOx = 88;
        public const int FrameOy = 86;
        public const float Duration = 2.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-chaoqi", "潮起·Rising Tide",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#041019"), PxColor.Hex("#082436"), PxColor.Hex("#0E3C58"), PxColor.Hex("#18587E"),
            PxColor.Hex("#297FA8"), PxColor.Hex("#4FAACD"), PxColor.Hex("#9ED9EC"), PxColor.White
        };

        private const float SeepEnd = 0.30f;
        private const float StackEnd = 1.50f;
        private const float FadeStart = 1.90f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechChaoqi() : this(null, 61) { }

        public PxTechChaoqi(uint[] palette = null, int seed = 61)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 19 + 7;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float spread = PxMath.Smooth(0.10f, SeepEnd, _t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);

            // 渗出的浅水床：外沿随潮势慢慢加宽
            float bedR = 7f + 17f * spread;
            p.Disc(0f, 1.4f, bedR, _c[1], 0.30f * fade);
            p.Ellipse(0f, 0.8f, bedR, bedR * 0.24f, _c[2], 0.14f * fade);

            // 层层上垫的水架：每一叠后脚垫高，压出一圈暗蓝水面
            for (int i = 0; i < 3; i++)
            {
                float age = _t - (0.25f + i * 0.30f);
                if (age < 0f || age > 1.10f) continue;
                float k = PxMath.Smooth(0f, 0.18f, age) * (1f - PxMath.Smooth(0.70f, 1.10f, age));
                if (k <= 0.02f) continue;
                float r = 9f + 5f * i + 8f * age;
                float y = -(i + 1) * 2.4f;
                p.Ellipse(0f, y, r, r * 0.24f, _c[1], 0.22f * k * fade);
                p.Ellipse(0f, y - 0.4f, r * 0.92f, r * 0.20f, _c[2], 0.12f * k * fade);
            }
        }

        public void Draw(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(0f, 0f, _c[6], 0.45f);
                return;
            }

            // 每叠水架前沿一道浪线，浪峰带白沫
            for (int i = 0; i < 3; i++)
            {
                float age = _t - (0.25f + i * 0.30f);
                if (age < 0f || age > 1.10f) continue;
                float k = PxMath.Smooth(0f, 0.18f, age) * (1f - PxMath.Smooth(0.70f, 1.10f, age));
                if (k <= 0.02f) continue;
                float r = 9f + 5f * i + 8f * age;
                float y = -(i + 1) * 2.4f;
                PxWaterLib.Ring(p, 0f, y, r, 0.24f, 0.50f * k * fade, _c,
                    new PxWaterLib.RingOpts { N = 1, Hot = true, Seed = _seed + i, Wob = 0.5f });
            }

            // 浅水中心一片蕾丝泡沫，随水垫高慢慢铺开
            PxWaterLib.Lace(p, 0f, 0.4f, 7f + 9f * spread01(), 2.6f + 3.0f * spread01(),
                0.70f * fade, _c, _t, _seed + 81);

            // 上浮细泡：一波叠一波顶上来
            for (int i = 0; i < 7; i++)
            {
                float age = _t - (0.35f + i * 0.12f);
                if (age < 0f || age > 0.9f) continue;
                float k = 1f - age / 0.9f;
                float bx = PxStick.HS(_seed, i, 91) * (10f + 10f * age);
                float by = 1.5f - 5f * age + PxStick.HS(_seed, i, 92) * 1.6f;
                p.Circle(bx, by, 1.0f + 0.5f * age, _c[5], 0.50f * k * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.50f * k * fade);
            }

            // 收尾：滩心留一点未退的水光
            if (fade <= 0.08f)
            {
                p.Dot(0f, 0f, _c[6], 0.5f * fade);
            }
        }

        private float spread01() => PxMath.Smooth(0.10f, StackEnd, _t);
    }
}
