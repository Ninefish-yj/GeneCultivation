using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷主·听雷（tq_lord_summon）：sprite_290「雷主」感知技巧。
    /// 母题：外扩感知波纹——自中心一圈圈外扩的弧纹波纹，四向布下电弧符号，像在感知周遭；
    /// 与「御雷」区分：听雷是向外扩散的波纹与符记，不环护雷球。204×136、原点 (102,112)、3.2s。
    /// </summary>
    public sealed class PxTechLordSummon : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lord_summon", "雷主·听雷", 204, 136, 102, 112, 3.2f, 30, "target");

        private const float Cy = -14f;

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechLordSummon() : this(12902) { }

        public PxTechLordSummon(int seed = 12902)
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
            if (env > 0.02f) p.Glow(0f, Cy, 18f, PxTechThunder.Volt[3], 0.15f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.15f, 0.40f);
            if (env <= 0.02f) return;

            // 三圈外扩波纹：半径由小到大、渐淡
            for (int i = 0; i < 3; i++)
            {
                float u = PxMath.Seg(_t, 0.10f + i * 0.22f, 0.65f + i * 0.22f);
                if (u <= 0f) continue;
                float r = 10f + 24f * u;
                float a = env * (1f - u * 0.55f) * 0.85f;
                PxLightningLib.Ring(p, 0f, Cy, r, 1.5f,
                    (v, ang) => PxTechThunder.Volt[5], (v, ang) => a);
            }

            // 四向电弧符号：方向短弧外指
            for (int i = 0; i < 4; i++)
            {
                float a = i * ((float)Math.PI / 2f) + 0.6f;
                float x0 = (float)Math.Cos(a) * 12f, y0 = Cy + (float)Math.Sin(a) * 8f;
                float x1 = (float)Math.Cos(a) * 22f, y1 = Cy + (float)Math.Sin(a) * 13f;
                PxTechThunder.Bolt(p, _r, x0, y0, x1, y1, env * 0.85f, 0.25f, 1f, false);
            }

            // 中心一点电核
            p.Dot(0f, Cy, PxTechThunder.Volt[7], 0.85f * env);
        }
    }
}
