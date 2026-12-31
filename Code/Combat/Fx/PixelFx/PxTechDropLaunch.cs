using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 落雷·坠下（tq_drop_launch）：sprite_283「落雷」坠落技巧。
    /// 母题：天降雷柱——一道自画面上方竖直下劈的分叉雷柱砸向目标，落点炸开白芯爆与放射电火星；
    /// 与「贯殛」区分：坠下是自上而下的雷柱砸落，落点在地面炸开。204×136、原点 (102,112)、2.0s。
    /// </summary>
    public sealed class PxTechDropLaunch : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-drop_launch", "落雷·坠下", 204, 136, 102, 112, 2.0f, 30, "target");

        private const float StrikeU = 0.35f;

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechDropLaunch() : this(12831) { }

        public PxTechDropLaunch(int seed = 12831)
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
            if (env > 0.02f) p.Glow(0f, 0f, 16f, PxTechThunder.Volt[3], 0.18f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.10f, 0.35f);
            if (env <= 0.02f) return;

            // 雷柱自顶部竖直砸下；落雷时刻前柱身逐段下放
            float u = PxMath.Seg(_t, 0.06f, StrikeU);
            float top = -96f;
            float bot = -96f + 96f * u;
            PxTechThunder.Bolt(p, _r, 0f, top, 0f, bot, env, 0.45f, 1f, true);

            // 落点炸开：白芯锯齿爆 + 贴地放射火星
            if (u >= 1f) PxTechThunder.HitBurst(p, _r, _t, 0f, 0f, 20f, env, 0.7f);
        }
    }
}
