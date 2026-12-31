using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火种（fire-seed）：指尖凝出一枚深红火种。0–0.15s 小亮点自暗红聚拢成 #ff5a2a→#ffd28a 核心；
    /// 0.15–0.3s 稳定微脉动，核上挑出 1 主 1 次两撮自绘小火舌（非圆盘拼装），周围 1px 暗红晕；
    /// 0.3–0.5s 火舌收回、收成 1–2 个亮点熄灭；尺寸克制（可见范围 <18px）。
    /// 48×48、原点 (24,24)、时长 0.5s 一次性、地面背景；无方向。
    /// </summary>
    public sealed class PxFireSeed : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "fire-seed", "火种", 48, 48, 24, 24, 0.5f, 30, "ground");

        // 色阶：暗红 → 深红 → 红 → #ff5a2a → 橙 → #ffd28a → 浅黄 → 白热
        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#3a0a0c"), PxColor.Hex("#7a1410"), PxColor.Hex("#c02818"),
            PxColor.Hex("#ff5a2a"), PxColor.Hex("#ff8a3a"), PxColor.Hex("#ffd28a"),
            PxColor.Hex("#ffe9b8"), PxColor.Hex("#fff8ec")
        };

        private readonly uint[] _c;
        private float _t;

        public PxFireSeed() : this(null, 41) { }

        public PxFireSeed(uint[] palette = null, int seed = 41)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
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
            float R;
            if (t < 0.15f)
            {
                R = 2f + 2f * PxMath.Seg(t, 0f, 0.15f);
            }
            else if (t < 0.30f)
            {
                R = 3.6f + 0.3f * (float)Math.Sin(PxMath.TAU * 4f * t);
            }
            else
            {
                float u = PxMath.Seg(t, 0.30f, 0.50f);
                R = 3.5f * (1f - u) + 0.6f * u;
            }

            float a = PxMath.Seg(t, 0f, 0.05f) * (1f - PxMath.Seg(t, 0.30f, 0.50f));
            if (a <= 0.01f) return;

            // 外圈暗红晕（1px 级弥散）
            p.Disc(0f, 0f, R + 2.5f, _c[0], 0.22f * a);
            // 中层橙
            p.Circle(0f, 0f, R * 0.7f, _c[3], a);
            // 核心黄白
            if (t < 0.30f)
            {
                p.Circle(0f, 0f, R * 0.4f, _c[5], a);
                p.Px(0f, 0f, _c[7]);
            }
            else
            {
                // 收尾：收成左右两个亮点
                p.Dot(-1.5f, 0f, _c[5], a);
                p.Dot(1.5f, 0f, _c[5], a);
                p.Px(-1.5f, 0f, _c[7]);
                p.Px(1.5f, 0f, _c[7]);
            }

            // 稳定段核上挑两撮自绘小火舌（hot-first 色阶）；起势/收尾段随 env 收回
            float tongueEnv = PxMath.Seg(t, 0.10f, 0.18f) * (1f - PxMath.Seg(t, 0.30f, 0.42f));
            if (tongueEnv > 0.15f)
            {
                var hot = PxFireLib.HotFirst(_c);
                var n = PxFireLib.NoiseAt(t);
                float flick = PxFireLib.Flicker(n, 0);
                float sway = 0.5f * (float)Math.Sin(t * 6f);
                PxFireLib.FlameTongue(p, 0f, 0f, 4.2f * tongueEnv * flick, 1.3f, sway, n, 41, hot,
                    PxFireLib.Layers, 0.45f, 1f);
                PxFireLib.FlameTongue(p, -1.6f, 0f, 2.4f * tongueEnv * flick, 1.0f, -0.4f, n, 57, hot,
                    PxFireLib.Layers, 0.45f, 1f);
            }
            p.Glow(0f, 0f, 6f, _c[4], 0.25f * a);
        }
    }
}
