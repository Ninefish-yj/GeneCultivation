using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷主·御雷（tq_lord_command）：sprite_290「雷主」御使技巧。
    /// 母题：电弧雷球——一颗电核被一圈游走的电弧环环抱，弧纹错节、环上缀亮节，不是纯白太阳斑；
    /// 与「听雷」区分：御雷是环护雷球，听雷是向外扩的感知波纹。204×136、原点 (102,112)、3.0s。
    /// </summary>
    public sealed class PxTechLordCommand : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lord_command", "雷主·御雷", 204, 136, 102, 112, 3.0f, 30, "self");

        private const float OrbitR = 18f;

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechLordCommand() : this(12901) { }

        public PxTechLordCommand(int seed = 12901)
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
            if (env > 0.02f) p.Glow(0f, -14f, 22f, PxTechThunder.Volt[3], 0.18f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.15f, 0.40f);
            if (env <= 0.02f) return;

            float cy = -14f;

            // 环护电弧：四段折线拼成游走环，段间错位留缺口
            for (int i = 0; i < 4; i++)
            {
                float a0 = i * ((float)Math.PI / 2f) + _t * 1.2f;
                float a1 = a0 + ((float)Math.PI / 2f) - 0.18f;
                float x0 = (float)Math.Cos(a0) * OrbitR, y0 = cy + (float)Math.Sin(a0) * OrbitR;
                float x1 = (float)Math.Cos(a1) * OrbitR, y1 = cy + (float)Math.Sin(a1) * OrbitR;
                PxTechThunder.Bolt(p, _r, x0, y0, x1, y1, env * 0.85f, 0.3f, 1f, i == 0);
                p.Dot(x1, y1, PxTechThunder.Volt[6], 0.8f * env);
            }

            // 中央电核：紫白叠层，边缘不爆白成盘
            p.Glow(0f, cy, 8f, PxTechThunder.Volt[5], 0.55f * env);
            p.Dot(0f, cy, PxTechThunder.Volt[6], 0.95f * env);
            p.Dot(0f, cy - 1f, PxTechThunder.Volt[7], 0.7f * env);
        }
    }
}
