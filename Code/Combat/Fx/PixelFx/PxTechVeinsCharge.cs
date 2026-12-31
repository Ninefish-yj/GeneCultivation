using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷躯·聚劲（tq_veins_charge）：sprite_287「雷躯」蓄劲技巧。
    /// 母题：蓄能强弧——电弧在体表越缠越密、越收越亮，外圈一道游走弧，胸口聚起亮白电核；
    /// 与「护脉」区分：聚劲是蓄能强弧，密、亮、半径大。204×136、原点 (102,112)、2.6s。
    /// </summary>
    public sealed class PxTechVeinsCharge : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-veins_charge", "雷躯·聚劲", 204, 136, 102, 112, 2.6f, 30, "self");

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechVeinsCharge() : this(12872) { }

        public PxTechVeinsCharge(int seed = 12872)
        {
            _r = new PxMath.Rng(seed);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.12f, 0.30f);
            if (env > 0.02f) p.Glow(0f, -14f, 18f, PxTechThunder.Volt[3], 0.20f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.12f, 0.30f);
            if (env <= 0.02f) return;

            // 蓄能进度：由疏到密、由弱到亮
            float charge = PxMath.Seg(_t, 0.10f, 0.70f);
            PxTechThunder.BodyArcs(p, _r, _t, 30f, 15f, env * (0.6f + 0.4f * charge), 5, true, 0.3f);

            // 胸口聚起的电核：随蓄能由紫到亮白
            float coreR = 5f + 5f * charge;
            p.Glow(0f, -14f, coreR * 1.6f, PxTechThunder.Volt[5], 0.55f * env);
            p.Dot(0f, -14f, PxColor.Mix(PxTechThunder.Volt[6], PxTechThunder.Volt[7], charge), 0.95f * env);
        }
    }
}
