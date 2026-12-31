using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 电弧指·弹指（tq_arc_shot）：sprite_282「电弧指」远射技巧。
    /// 母题：点射短弧——指缝一弹，一小团电芒脱手朝目标点射，短弧带拖尾电芒，落点炸开麻意；
    /// 与「触筋」区分：弹指是出手的短程点射，不贴身缠绕。204×136、原点 (102,112)、1.6s。
    /// </summary>
    public sealed class PxTechArcShot : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-arc_shot", "电弧指·弹指", 204, 136, 102, 112, 1.6f, 30, "target");

        private const float HitU = 0.45f;

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechArcShot() : this(12822) { }

        public PxTechArcShot(int seed = 12822)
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
            if (env > 0.02f) p.Glow(-12f, -14f, 9f, PxTechThunder.Volt[3], 0.16f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.10f, 0.30f);
            if (env <= 0.02f) return;

            // 飞行段：自手位点射出一道短弧，朝 +x 目标（窄直弹体 + 拖尾电芒）
            float u = PxMath.Seg(_t, 0.08f, HitU);
            if (u > 0f)
            {
                float hx = -16f + 38f * u;
                float hy = -18f + 7f * u;
                PxTechThunder.Bolt(p, _r, -16f, -18f, hx, hy, env, 0.25f, 1f, true);
                // 拖尾电芒点
                for (int i = 1; i <= 3; i++)
                {
                    float q = Math.Max(0f, u - i * 0.12f);
                    p.Dot(-16f + 38f * q, -18f + 7f * q, PxTechThunder.Volt[5], 0.7f * env);
                }
                p.Glow(hx, hy, 6f, PxTechThunder.Volt[6], 0.5f * env);
            }

            // 落点爆裂
            PxTechThunder.HitBurst(p, _r, _t, 22f, -11f, 15f, env, 0.8f);
        }
    }
}
