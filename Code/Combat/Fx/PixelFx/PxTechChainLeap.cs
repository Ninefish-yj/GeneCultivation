using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 连锁闪·串跳（tq_chain_leap）：sprite_284「连锁闪」远距跳串技巧。
    /// 母题：多节点串联——三个以上目标节点，节点间以折线电弧一跳一跳串起，每节点缀电火星；
    /// 与「窜身」区分：串跳是跨目标的跳串，节点在外不绕身。204×136、原点 (102,112)、2.4s。
    /// </summary>
    public sealed class PxTechChainLeap : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chain_leap", "连锁闪·串跳", 204, 136, 102, 112, 2.4f, 30, "target");

        private static readonly float[][] Nodes =
        {
            new[] { -32f, -10f }, new[] { 0f, -20f }, new[] { 32f, -10f }, new[] { 8f, -2f }
        };

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechChainLeap() : this(12841) { }

        public PxTechChainLeap(int seed = 12841)
        {
            _r = new PxMath.Rng(seed);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.12f, 0.35f);
            if (env > 0.02f) p.Glow(0f, -8f, 18f, PxTechThunder.Volt[3], 0.14f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.12f, 0.35f);
            if (env <= 0.02f) return;

            // 节点间折线串联：相邻节点逐段接通并保持通电（首段起手即亮，保证首帧有冷色）
            for (int i = 0; i < Nodes.Length - 1; i++)
            {
                float on = PxMath.Smooth(0.02f * i, 0.10f + i * 0.12f, _t) * env;
                if (on <= 0.02f) continue;
                PxTechThunder.Bolt(p, _r, Nodes[i][0], Nodes[i][1], Nodes[i + 1][0], Nodes[i + 1][1],
                    on, 0.35f, 1f, i == 0);
            }

            // 节点电芒
            for (int i = 0; i < Nodes.Length; i++)
            {
                float nx = Nodes[i][0], ny = Nodes[i][1];
                p.Glow(nx, ny, 5f, PxTechThunder.Volt[4], 0.5f * env);
                p.Dot(nx, ny, PxTechThunder.Volt[5], 0.9f * env);
                PxStick.Sparks(p, nx, ny, _t, 0.10f + i * 0.16f, 0.45f, 4,
                    -2.6f, 0.6f, 12f, 40f, 120f, _r.Int(1, 99), PxTechThunder.Plasma, 0.8f, 1.4f);
            }
        }
    }
}
