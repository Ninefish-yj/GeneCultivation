using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷柱·镇场（tq_pillar_pin）：sprite_289「雷柱镇」镇场技巧。
    /// 母题：地上雷纹电阵——地面铺开分叉电焦纹，阵环一圈节点缀短弧与直立小电芒，压住一片场域；
    /// 盘底是雷纹阵，不拿纯椭圆盘 / 尖刺堆撑场面。与「贯顶」区分：镇场是地上电阵，不下光柱。204×136、原点 (102,112)、3.0s。
    /// </summary>
    public sealed class PxTechPillarPin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-pillar_pin", "雷柱·镇场", 204, 136, 102, 112, 3.0f, 30, "ground");

        private static readonly int Nodes = 6;

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechPillarPin() : this(12892) { }

        public PxTechPillarPin(int seed = 12892)
        {
            _r = new PxMath.Rng(seed);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.15f, 0.40f);
            if (env > 0.02f) p.Glow(0f, 0f, 24f, PxTechThunder.Volt[2], 0.12f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.15f, 0.40f);
            if (env <= 0.02f) return;

            // 地面放射状电焦纹（铺开阵面，实机可读）
            PxTechThunder.GroundVeins(p, _r, _t, 30f, env, 8);

            // 阵环节点：一圈短弧 + 直立小电芒
            for (int i = 0; i < Nodes; i++)
            {
                float a = i * ((float)Math.PI * 2f / Nodes) + 0.3f;
                float nx = (float)Math.Cos(a) * 28f;
                float ny = (float)Math.Sin(a) * 10f;
                // 节点短弧（切线方向）
                PxTechThunder.Bolt(p, _r, nx - 5f, ny, nx + 5f, ny, env * 0.7f, 0.2f, 1f, false);
                // 直立小电芒
                p.Line(nx, ny, nx, ny - 8f, PxTechThunder.Volt[5], 0.6f * env);
                p.Dot(nx, ny - 8f, PxTechThunder.Volt[7], 0.8f * env);
            }
        }
    }
}
