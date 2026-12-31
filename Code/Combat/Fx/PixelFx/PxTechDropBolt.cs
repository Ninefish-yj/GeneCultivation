using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 落雷·贯殛（tq_drop_beam）：sprite_283「落雷」贯穿技巧。
    /// 母题：雷矛贯击——雷意拉成一道窄而直的斜向雷矛贯向目标，矛锋亮白、矛身叠紫晕，撞击碎电斜向迸散；
    /// 与「坠下」区分：贯殛是斜贯的雷矛穿透，不是自上而下砸落的雷柱。204×136、原点 (102,112)、1.8s。
    /// </summary>
    public sealed class PxTechDropBolt : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-drop_bolt", "落雷·贯殛", 204, 136, 102, 112, 1.8f, 30, "target");

        private const float HitU = 0.30f;

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechDropBolt() : this(12832) { }

        public PxTechDropBolt(int seed = 12832)
        {
            _r = new PxMath.Rng(seed);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.10f, 0.30f);
            if (env > 0.02f) p.Glow(10f, -8f, 13f, PxTechThunder.Volt[3], 0.16f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.10f, 0.30f);
            if (env <= 0.02f) return;

            // 雷矛：斜向贯穿的窄直主线，叠一条细叉脉
            float u = PxMath.Seg(_t, 0.06f, HitU);
            float hx = -18f + 30f * u;
            float hy = -26f + 20f * u;
            PxTechThunder.Bolt(p, _r, -18f, -26f, hx, hy, env, 0.2f, 1f, true);
            PxTechThunder.Bolt(p, _r, -10f, -20f, hx - 4f, hy - 3f, env * 0.6f, 0.2f, 1f, false);

            if (u >= 1f)
            {
                // 贯击碎电：穿过目标的放射碎电 + 小爆
                PxStick.Rays(p, 12f, -8f, 6f, 22f, 9, -0.9f, 0.9f, _r.Int(1, 99),
                    PxTechThunder.Volt[5], 0.8f * env, 0.7f, 0.4f);
                PxTechThunder.HitBurst(p, _r, _t, 12f, -8f, 14f, env, 0.7f);
            }
        }
    }
}
