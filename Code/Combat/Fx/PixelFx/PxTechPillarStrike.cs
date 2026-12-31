using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷柱·贯顶（tq_pillar_strike）：sprite_289「雷柱镇」贯顶技巧。
    /// 母题：天降雷柱——一道粗竖直光柱自顶部贯砸到地面，柱身白芯紫晕、两侧叠紫边，顶部落雷点先炸；
    /// 与「镇场」区分：贯顶是自上而下的光柱贯穿，镇场是地上的电阵。204×136、原点 (102,112)、2.6s。
    /// </summary>
    public sealed class PxTechPillarStrike : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-pillar_strike", "雷柱·贯顶", 204, 136, 102, 112, 2.6f, 30, "target");

        private const float StrikeU = 0.30f;

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechPillarStrike() : this(12891) { }

        public PxTechPillarStrike(int seed = 12891)
        {
            _r = new PxMath.Rng(seed);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.10f, 0.35f);
            if (env > 0.02f) p.Glow(0f, -20f, 18f, PxTechThunder.Volt[3], 0.16f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.10f, 0.35f);
            if (env <= 0.02f) return;

            // 柱身逐段下放
            float u = PxMath.Seg(_t, 0.06f, StrikeU);
            float bot = -96f + 96f * u;
            // 柱身：中央主线 + 两侧紫边
            PxTechThunder.Bolt(p, _r, 0f, -96f, 0f, bot, env, 0.3f, 1f, true);
            PxTechThunder.Bolt(p, _r, -5f, -96f, -5f, bot, env * 0.55f, 0.2f, 1f, false);
            PxTechThunder.Bolt(p, _r, 5f, -96f, 5f, bot, env * 0.55f, 0.2f, 1f, false);

            // 顶部落雷点白闪
            PxTechThunder.HitBurst(p, _r, _t, 0f, -92f, 12f, env, 0.6f);

            if (u >= 1f) PxTechThunder.HitBurst(p, _r, _t, 0f, 0f, 18f, env, 0.7f);
        }
    }
}
