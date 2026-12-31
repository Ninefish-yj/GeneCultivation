using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 踏雷·残痕（tq_step_afterglow）：sprite_288「踏雷行」余痕技巧。
    /// 母题：脚下电焦痕——踏过之后地面留下分叉电焦纹，几道残弧在焦纹上断续噼啪，随时间渐弱；
    /// 不拿椭圆环 / 光斑撑场面。与「窜步」区分：残痕是脚下余留的焦纹与残弧，不前冲。204×136、原点 (102,112)、2.0s。
    /// </summary>
    public sealed class PxTechStepAfterglow : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-step_afterglow", "踏雷·残痕", 204, 136, 102, 112, 2.0f, 30, "self");

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechStepAfterglow() : this(12882) { }

        public PxTechStepAfterglow(int seed = 12882)
        {
            _r = new PxMath.Rng(seed);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.10f, 0.40f);
            if (env > 0.02f) p.Glow(0f, 0f, 16f, PxTechThunder.Volt[2], 0.12f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.10f, 0.40f);
            if (env <= 0.02f) return;

            // 地面分叉电焦纹（铺开幅面，实机可读）
            PxTechThunder.GroundVeins(p, _r, _t, 25f, env, 7);

            // 焦纹上断续噼啪的残弧
            for (int i = 0; i < 3; i++)
            {
                float flick = 0.5f + 0.5f * (float)Math.Sin(_t * 7f + i * 2.1f);
                if (flick < 0.55f) continue;
                float x0 = -14f + i * 11f;
                PxTechThunder.Bolt(p, _r, x0, -2f, x0 + 8f, -5f, env * (flick - 0.5f) * 1.4f, 0.25f, 1f, false);
            }
        }
    }
}
