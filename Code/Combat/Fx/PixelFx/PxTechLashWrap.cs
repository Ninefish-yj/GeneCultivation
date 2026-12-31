using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 麻索·缠筋（tq_lash_wrap）：sprite_285「麻索」缠体技巧。
    /// 母题：索链缠筋——一道电弧软索像链子般螺旋缠上对方躯干，链节一圈圈收束，弧索贴身绷紧；
    /// 与「绊足」区分：缠筋索缠在躯干中段，绊足只绕脚踝。204×136、原点 (102,112)、2.2s。
    /// </summary>
    public sealed class PxTechLashWrap : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lash_wrap", "麻索·缠筋", 204, 136, 102, 112, 2.2f, 30, "target");

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechLashWrap() : this(12851) { }

        public PxTechLashWrap(int seed = 12851)
        {
            _r = new PxMath.Rng(seed);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.12f, 0.32f);
            if (env > 0.02f) p.Glow(0f, -14f, 12f, PxTechThunder.Volt[3], 0.08f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.12f, 0.32f);
            if (env <= 0.02f) return;

            // 螺旋电索三匝斜缠躯干：左上→右下往复交错，索与索之间留出空隙
            var coils = new[]
            {
                new[] { -17f, -30f, 17f, -19f },
                new[] { 17f, -19f, -17f, -9f },
                new[] { -17f, -9f, 17f, -2f }
            };
            for (int i = 0; i < coils.Length; i++)
            {
                var c = coils[i];
                PxTechThunder.Bolt(p, _r, c[0], c[1], c[2], c[3],
                    env * 0.6f, 0.25f, 1f, i == 1);
                // 链节：每匝缀两个亮节
                for (int j = 1; j <= 2; j++)
                {
                    float q = j / 3f;
                    p.Dot(c[0] + (c[2] - c[0]) * q, c[1] + (c[3] - c[1]) * q,
                        PxTechThunder.Volt[5], 0.7f * env);
                }
            }

            // 收紧后躯干正中一道绷直电索
            PxTechThunder.Bolt(p, _r, -14f, -19f, 14f, -11f, env * 0.6f, 0.2f, 1f, false);
        }
    }
}
