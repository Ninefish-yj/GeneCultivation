using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷躯·护脉（tq_veins_guard）：sprite_287「雷躯」守势技巧。
    /// 母题：体表护脉电弧——浅淡电弧贴着体表绕体游走，护住脉络，弧稀而弱、半径小；
    /// 与「聚劲」区分：护脉是守势薄弧，聚劲是蓄能强弧。204×136、原点 (102,112)、3.0s。
    /// </summary>
    public sealed class PxTechVeinsGuard : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-veins_guard", "雷躯·护脉", 204, 136, 102, 112, 3.0f, 30, "self");

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechVeinsGuard() : this(12871) { }

        public PxTechVeinsGuard(int seed = 12871)
        {
            _r = new PxMath.Rng(seed);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.15f, 0.35f);
            if (env > 0.02f) p.Glow(0f, -14f, 14f, PxTechThunder.Volt[2], 0.14f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.15f, 0.35f);
            if (env <= 0.02f) return;

            PxTechThunder.BodyArcs(p, _r, _t, 30f, 16f, env * 0.9f, 4, false, 1.2f);
            // 体表一两条贴着走的细脉
            PxTechThunder.Bolt(p, _r, -3f, -26f, 4f, -6f, env * 0.7f, 0.25f, 1f, false);
            PxTechThunder.Bolt(p, _r, 3f, -24f, -4f, -8f, env * 0.6f, 0.25f, 1f, false);
        }
    }
}
