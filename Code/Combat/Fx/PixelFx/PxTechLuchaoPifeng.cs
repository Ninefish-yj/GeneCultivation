using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉潮·披风（tq_luchao_pifeng）：sprite_041「炉潮」的护体技。
    /// 母题 Shield#2；热浪在身侧卷成一件回旋披风，把扑面的潮头挡在外面。
    /// </summary>
    public sealed class PxTechLuchaoPifeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luchao_pifeng", "炉潮·披风", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 2, 6492,
            252f, 166f, 126f, 138f, 2.6f,
            0.36f, 52f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE0C2"), PxColor.Hex("#FFBE83"), PxColor.Hex("#FF7A18"), PxColor.Hex("#D05E14"), PxColor.Hex("#923E0E"), PxColor.Hex("#532309"), PxColor.Hex("#351707"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C2"), PxColor.Hex("#FFAD3C"), PxColor.Hex("#FF7A18"), PxColor.Hex("#DA5613") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
