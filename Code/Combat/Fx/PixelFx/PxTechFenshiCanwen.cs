using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚世·残温护世（tq_fenshi_canwen）：sprite_135「焚世」的护体技。
    /// 母题 Shield#4；把剩下的余温收拢成两层薄壳，贴在身外替人挡住还没散尽的火。
    /// </summary>
    public sealed class PxTechFenshiCanwen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenshi_canwen", "焚世·残温护世", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 4, 2796,
            252f, 166f, 126f, 138f, 2.4f,
            0.36f, 52f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF8E7"), PxColor.Hex("#FFEDCB"), PxColor.Hex("#FFE8C0"), PxColor.Hex("#D0A783"), PxColor.Hex("#926A52"), PxColor.Hex("#533B2E"), PxColor.Hex("#35241B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF8E7"), PxColor.Hex("#FFE490"), PxColor.Hex("#FFE8C0"), PxColor.Hex("#DA8D67") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
