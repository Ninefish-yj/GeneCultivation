using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心口火核（heart-core）：目标胸口一簇火芯亮起。0–0.2s 自一点亮起（白黄芯 #fff0c8、外圈橙红 #ff7a2a、
    /// 外缘暗红 #7a1418 晕）；0.2–0.7s 稳定燃烧（芯内 2–3 个跳动亮点、核缘两枚外倾短焰舌、外圈轻微呼吸）；
    /// 0.7–1.0s 内收熄灭。小而深：可见范围 <22px，焰舌压在核缘不遮单位。56×56、原点 (28,28)、时长 1.0s 一次性、地面背景；无方向。
    /// </summary>
    public sealed class PxHeartCore : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "heart-core", "心口火核", 56, 56, 28, 28, 1.0f, 30, "ground");

        private const int Spots = 3;

        // 色阶：暗红晕 #7a1418 → 深红 → 橙红 → #ff7a2a → 橙 → #ffd28a → #fff0c8 → 白热
        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#7a1418"), PxColor.Hex("#a01820"), PxColor.Hex("#d2301c"),
            PxColor.Hex("#ff7a2a"), PxColor.Hex("#ffa04a"), PxColor.Hex("#ffd28a"),
            PxColor.Hex("#fff0c8"), PxColor.Hex("#fffbe8")
        };

        private readonly uint[] _c;
        private readonly float[] _spotAng;
        private readonly float[] _spotR;
        private float _t;

        public PxHeartCore() : this(null, 51) { }

        public PxHeartCore(uint[] palette = null, int seed = 51)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            var r = new PxMath.Rng(seed);
            _spotAng = new float[Spots];
            _spotR = new float[Spots];
            for (int i = 0; i < Spots; i++)
            {
                _spotAng[i] = (i / (float)Spots) * PxMath.TAU + r.Range(-0.3f, 0.3f);
                _spotR[i] = r.Range(1.2f, 1.9f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t >= Meta.Duration) _t = Meta.Duration;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float grow = PxMath.Seg(t, 0f, 0.20f);
            float retract = 1f - PxMath.Seg(t, 0.70f, 1.00f);
            float k = grow * retract;
            if (k <= 0.01f) return;

            // 外缘暗红晕（整体可见范围压在 <22px）
            p.Disc(0f, 0f, 7f * k, _c[0], 0.30f * k);
            // 外圈轻微呼吸
            float breath = 1f + 0.08f * (float)Math.Sin(PxMath.TAU * 1.2f * t);
            p.Circle(0f, 0f, 4.5f * k * breath, _c[3], k);
            p.Circle(0f, 0f, 2.6f * k, _c[4], k);

            // 芯内跳动亮点：慢轨道，确定性摆动
            for (int i = 0; i < Spots; i++)
            {
                float ang = _spotAng[i] + t * 0.8f;
                float x = (float)Math.Cos(ang) * _spotR[i] * k;
                float y = (float)Math.Sin(ang) * _spotR[i] * k;
                p.Dot(x, y, _c[6], k);
                p.Px(x, y, _c[7]);
            }

            // 核缘两枚外倾短焰舌（hot-first 色阶），随呼吸脉动；起势/内收段随 k 压下
            if (k > 0.15f)
            {
                var hot = PxFireLib.HotFirst(_c);
                var n = PxFireLib.NoiseAt(t);
                float flick = PxFireLib.Flicker(n, 1);
                PxFireLib.FlameTongue(p, -1.7f, 0f, 3.4f * k * flick, 1.1f, -0.5f, n, 51, hot,
                    PxFireLib.Layers, 0.45f, 1f);
                PxFireLib.FlameTongue(p, 1.7f, 0f, 3.0f * k * flick, 1.1f, 0.5f, n, 67, hot,
                    PxFireLib.Layers, 0.45f, 1f);
            }

            p.Glow(0f, 0f, 9f, _c[3], 0.18f * k);
        }
    }
}
