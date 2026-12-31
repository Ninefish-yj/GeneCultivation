using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 电弧指·触筋（tq_arc_slash）：sprite_282「电弧指」贴身技巧。
    /// 母题：贴体短弧——一指点出，一道分叉折线电弧贴着对方手臂/躯干麻上去，分叉细脉贴体游走；
    /// 与「弹指」区分：触筋是贴身缠绕的短弧，不出手远射。204×136、原点 (102,112)、1.6s。
    /// </summary>
    public sealed class PxTechArcSlash : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-arc_slash", "电弧指·触筋", 204, 136, 102, 112, 1.6f, 30, "target");

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechArcSlash() : this(12821) { }

        public PxTechArcSlash(int seed = 12821)
        {
            _r = new PxMath.Rng(seed);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            // 贴身触点一小团贴地余光（不画椭圆地台片）
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.10f, 0.30f);
            if (env > 0.02f) p.Glow(2f, -4f, 12f, PxTechThunder.Volt[3], 0.16f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.10f, 0.30f);
            if (env <= 0.02f) return;

            // 主弧：自手位斜贴躯干麻上去，折线分叉（贴体纵贯，幅面放到实机可读）
            PxTechThunder.Bolt(p, _r, -19f, -27f, 13f, -6f, env, 0.4f, 1f, true);
            // 贴体游走的细脉：两道短叉弧贴在躯干侧边
            PxTechThunder.Bolt(p, _r, -9f, -21f, 15f, -11f, env * 0.7f, 0.3f, 1f, false);
            PxTechThunder.Bolt(p, _r, -5f, -11f, 15f, -18f, env * 0.6f, 0.3f, 1f, false);

            // 触点轻爆：白芯小闪 + 几粒电火星
            PxTechThunder.HitBurst(p, _r, _t, 7f, -5f, 14f, env, 0.8f);
        }
    }
}
