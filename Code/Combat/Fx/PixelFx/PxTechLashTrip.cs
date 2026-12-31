using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 麻索·绊足（tq_lash_trip）：sprite_285「麻索」绊足技巧。
    /// 母题：绊足电链——一道电弧软索低低扫到脚踝，绕脚脖缠两圈，链节贴着地面拖曳；
    /// 与「缠筋」区分：绊足只在脚踝低位缠圈，不上躯干。204×136、原点 (102,112)、2.0s。
    /// </summary>
    public sealed class PxTechLashTrip : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lash_trip", "麻索·绊足", 204, 136, 102, 112, 2.0f, 30, "ground");

        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechLashTrip() : this(12852) { }

        public PxTechLashTrip(int seed = 12852)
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
            if (env > 0.02f) p.Glow(0f, -4f, 12f, PxTechThunder.Volt[3], 0.08f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = PxTechThunder.Env(_t, Meta.Duration, 0.12f, 0.30f);
            if (env <= 0.02f) return;

            // 脚踝两圈低链弧：前后错开、半径收窄，避免叠成一团
            for (int i = 0; i < 2; i++)
            {
                float y = -3f - i * 3f;
                float cx = i == 0 ? -5f : 6f;
                float rx = 14f - i;
                float ry = 5f - i * 0.5f;
                // 由六段短折线拼成绕脚脖的链环，留一处缺口避免成规整椭圆
                for (int s = 0; s < 6; s++)
                {
                    float a0 = s * ((float)Math.PI / 3f) + 0.4f;
                    float a1 = (s + 1) * ((float)Math.PI / 3f) + 0.4f;
                    float x0 = cx + (float)Math.Cos(a0) * rx, y0 = y + (float)Math.Sin(a0) * ry;
                    float x1 = cx + (float)Math.Cos(a1) * rx, y1 = y + (float)Math.Sin(a1) * ry;
                    PxTechThunder.Bolt(p, _r, x0, y0, x1, y1, env * 0.55f, 0.2f, 1f, s == 0 && i == 0);
                }
                // 链节亮珠
                for (int j = 0; j < 3; j++)
                {
                    float a = j * 2.0f + 0.4f;
                    p.Dot(cx + (float)Math.Cos(a) * rx, y + (float)Math.Sin(a) * ry,
                        PxTechThunder.Volt[5], 0.65f * env);
                }
            }

            // 地面拖曳的短电索
            PxTechThunder.Bolt(p, _r, -20f, -1f, -6f, -2f, env * 0.6f, 0.25f, 1f, false);
        }
    }
}
