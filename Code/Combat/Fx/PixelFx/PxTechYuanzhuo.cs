using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 渊浊·Abyssal Murk（px-tech-yuanzhuo）：纯特效形状层。
    /// 一团墨蓝浊水附上目标，压在肩背上的分量越来越重，抬手动脚都像在水底；浊膜贴背不散，浑水一丝丝往下沉；单位姿态由 ActorPosture 驱动。
    /// 124×104、原点 (62,74)、1.80s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechYuanzhuo : IPxEffect
    {
        public const int FrameW = 124;
        public const int FrameH = 104;
        public const int FrameOx = 62;
        public const int FrameOy = 74;
        public const float Duration = 1.80f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yuanzhuo", "渊浊·Abyssal Murk",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#050A14"), PxColor.Hex("#0A1528"), PxColor.Hex("#102340"), PxColor.Hex("#18365E"),
            PxColor.Hex("#244E84"), PxColor.Hex("#3B72AC"), PxColor.Hex("#86B4DA"), PxColor.White
        };

        private const float GatherEnd = 0.25f;
        private const float HoldEnd = 1.40f;
        private const float FadeStart = 1.50f;
        private const float BX = 0f, BY = -12f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechYuanzhuo() : this(null, 83) { }

        public PxTechYuanzhuo(uint[] palette = null, int seed = 83)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 13 + 5;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            // 附在背心的一团沉影：暗蓝浊水压住
            p.Disc(BX, BY + 2f, 8f, _c[0], 0.34f * fade);
            p.Ellipse(BX, BY + 3f, 10f, 3f, _c[1], 0.16f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float gather = PxMath.Smooth(0.05f, GatherEnd, t);
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, t);
            if (fade <= 0.02f)
            {
                p.Dot(BX, BY, _c[4], 0.45f);
                return;
            }

            // 浊膜越压越沉：团心往下坠一线，边缘糊成暗蓝一片
            float sag = 1.4f * PxMath.Smooth(0.30f, HoldEnd, t);
            float r = 6f + 3f * gather;

            p.Shade(BX - r, BY - r + sag, BX + r, BY + r + sag, (x, y, o) =>
            {
                float dx = (x - BX) / r, dy = (y - BY - sag) / r;
                float d = dx * dx + dy * dy;
                if (d > 1f) return;
                o.C = d > 0.55f ? _c[1] : _c[0];
                o.A = 0.80f * gather * fade;
            });
            p.Circle(BX, BY + sag, r * 0.82f, _c[1], 0.55f * gather * fade);
            // 浊水深处一点压着的暗蓝光
            p.Dot(BX - 1f, BY + sag - 1.5f, _c[3], 0.50f * gather * fade);
            p.Glow(BX, BY, r * 1.4f, _c[2], 0.16f * gather * fade);

            // 垂落的浑丝：从团底一丝丝往下沉，缓缓打转
            for (int i = 0; i < 4; i++)
            {
                float age = t - (0.30f + i * 0.20f);
                if (age < 0f || age > 1.1f) continue;
                float k = 1f - age / 1.1f;
                float sx = BX + PxStick.HS(_seed, i, 41) * 6f;
                float wob = 2.0f * PxMath.Noise(t * 2.0f + i * 1.7f, _seed + 42);
                p.Line(sx, BY + r + sag - 1f, sx + wob, BY + r + sag + 6f * k, _c[3], 0.42f * k * gather * fade);
            }

            // 下沉的浊泡：团里几粒浑泡贴着膜身慢慢坠下去
            for (int i = 0; i < 5; i++)
            {
                float age = t - (0.25f + i * 0.14f);
                if (age < 0f || age > 0.95f) continue;
                float k = 1f - age / 0.95f;
                float bx = BX + PxStick.HS(_seed, i, 51) * 7f;
                float by = BY - 1f - 5f * age + sag + PxStick.HS(_seed, i, 52) * 1.6f;
                p.Circle(bx, by, 1.1f, _c[4], 0.45f * k * gather * fade);
            }

            // 收尾：背心留一团压着的暗蓝光
            if (fade <= 0.08f)
            {
                p.Dot(BX, BY, _c[4], 0.5f * fade);
            }
        }
    }
}
