using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷云·压顶（tq_cloud_veil）：sprite_286「雷云覆顶」压场技巧。
    /// 母题：压顶雷云——一团翻滚积云悬在头顶，缓缓下沉压顶，云内断续电光闪动；
    /// 与「雨点」区分：压顶只压云不下雨。204×136、原点 (102,112)、3.0s。
    /// </summary>
    public sealed class PxTechCloudVeil : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-cloud_veil", "雷云·压顶", 204, 136, 102, 112, 3.0f, 30, "ground");

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechCloudVeil() : this(12861) { }

        public PxTechCloudVeil(int seed = 12861)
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
            if (env > 0.02f) p.Glow(0f, -40f, 22f, PxTechThunder.Volt[2], 0.12f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.15f, 0.40f);
            if (env <= 0.02f) return;

            // 云团下沉：顶缘自 -82 压到 -56
            float sink = PxMath.Seg(_t, 0.10f, 0.70f);
            float topY = -82f + 26f * sink;
            PxTechThunder.Cloud(p, _r, _t, 0f, topY, 34f, env, false);
        }
    }
}
