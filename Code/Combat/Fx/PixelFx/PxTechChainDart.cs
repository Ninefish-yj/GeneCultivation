using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 连锁闪·窜身（tq_chain_dart）：sprite_284「连锁闪」贴身游走技巧。
    /// 母题：绕身电弧——贴身电意顺着甲缝沿躯干游走一圈，数道短弧绕体交错；
    /// 与「串跳」区分：窜身是弧绕在自己身上游走，不跨目标跳串。204×136、原点 (102,112)、2.0s。
    /// </summary>
    public sealed class PxTechChainDart : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chain_dart", "连锁闪·窜身", 204, 136, 102, 112, 2.0f, 30, "target");

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechChainDart() : this(12842) { }

        public PxTechChainDart(int seed = 12842)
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
            if (env > 0.02f) p.Glow(0f, -14f, 15f, PxTechThunder.Volt[3], 0.15f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.12f, 0.30f);
            if (env <= 0.02f) return;

            PxTechThunder.BodyArcs(p, _r, _t, 32f, 15f, env, 4, false, 0.6f);
            // 躯干正中一道游走细弧
            PxTechThunder.Bolt(p, _r, -5f, -28f, 6f, -6f, env * 0.7f, 0.3f, 1f, false);
        }
    }
}
