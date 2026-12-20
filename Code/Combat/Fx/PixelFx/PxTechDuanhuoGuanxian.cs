using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 锻火·贯线（tq_duanhuo_guanxian）：sprite_095「锻火」的特征技。
    /// 母题 Beam#0；硬热压成一线递出，沿指节传到对方面前，余热贴着铁器慢慢熏出一层暗红。
    /// </summary>
    public sealed class PxTechDuanhuoGuanxian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-duanhuo_guanxian", "锻火·贯线", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 5566,
            204f, 136f, 102f, 112f, 2.2f,
            0.38f, 38f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFE0C8"), PxColor.Hex("#FFBE91"), PxColor.Hex("#FF7A3A"), PxColor.Hex("#D05E2A"), PxColor.Hex("#923E1C"), PxColor.Hex("#532311"), PxColor.Hex("#35170B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C8"), PxColor.Hex("#FFAD4D"), PxColor.Hex("#FF7A3A"), PxColor.Hex("#DA5624") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
