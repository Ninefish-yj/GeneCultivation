using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷云·雨点（tq_cloud_drizzle）：sprite_286「雷云覆顶」落雨技巧。
    /// 母题：云下阵雨——同团积云悬在上方，云腹甩落错落雨丝，尾端缀小电点，零星电芒下坠；
    /// 与「压顶」区分：雨点带雨丝与落电，不压身。204×136、原点 (102,112)、2.4s。
    /// </summary>
    public sealed class PxTechCloudDrizzle : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-cloud_drizzle", "雷云·雨点", 204, 136, 102, 112, 2.4f, 30, "target");

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechCloudDrizzle() : this(12862) { }

        public PxTechCloudDrizzle(int seed = 12862)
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
            if (env > 0.02f) p.Glow(0f, -40f, 20f, PxTechThunder.Volt[2], 0.12f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.15f, 0.35f);
            if (env <= 0.02f) return;

            PxTechThunder.Cloud(p, _r, _t, 0f, -74f, 30f, env, true);

            // 零星下坠电芒：自云腹落向目标
            for (int i = 0; i < 3; i++)
            {
                float u = PxMath.Seg(_t, 0.15f + i * 0.18f, 0.55f + i * 0.18f);
                if (u <= 0f) continue;
                float sx = _r.Range(-16f, 16f);
                float sy = -52f + 48f * u;
                p.Dot(sx, sy, PxTechThunder.Volt[6], 0.8f * env);
                p.Line(sx, sy - 5f, sx, sy, PxTechThunder.Volt[5], 0.5f * env);
            }
        }
    }
}
