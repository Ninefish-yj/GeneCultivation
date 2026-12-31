using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 踏雷·窜步（tq_step_dash）：sprite_288「踏雷行」突进技巧。
    /// 母题：踏雷迈步——一道雷意裹着身形朝前方跨步，平行速度线拉出迈步轨迹，前端电芒领头；
    /// 与「残痕」区分：窜步是向前的运动轨迹，残痕是留在脚下的余痕。204×136、原点 (102,112)、1.6s。
    /// </summary>
    public sealed class PxTechStepDash : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-step_dash", "踏雷·窜步", 204, 136, 102, 112, 1.6f, 30, "self");

        private const float DashU = 0.45f;

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechStepDash() : this(12881) { }

        public PxTechStepDash(int seed = 12881)
        {
            _r = new PxMath.Rng(seed);
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.08f, 0.30f);
            if (env > 0.02f) p.Glow(0f, -6f, 15f, PxTechThunder.Volt[3], 0.15f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.08f, 0.30f);
            if (env <= 0.02f) return;

            // 迈步轨迹：平行速度线自后向前拖出
            float u = PxMath.Seg(_t, 0.06f, DashU);
            PxStick.SpeedLines(p, 0f, -10f, 1f, -0.12f, 42f, 18f, 6, _r.Int(1, 99),
                PxTechThunder.Volt[4], 0.7f * env);

            // 轨迹上的折线电弧
            float hx = -26f + 52f * u;
            PxTechThunder.Bolt(p, _r, -26f, -12f, hx, -10f, env, 0.3f, 1f, true);

            // 前端领头电芒
            p.Glow(hx, -10f, 6f, PxTechThunder.Volt[6], 0.55f * env);
            p.Dot(hx, -10f, PxTechThunder.Volt[7], 0.9f * env);
        }
    }
}
