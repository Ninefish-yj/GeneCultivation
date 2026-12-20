using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃躯·逼退（tq_ranqu_bitui）：sprite_101「燃躯」的变化技。
    /// 母题 Wave#4；周身焦热猛地一荡，近旁的人被热浪逼得连连后退，脚步迟滞，衣角先一步卷曲发软。
    /// </summary>
    public sealed class PxTechRanquBitui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ranqu_bitui", "燃躯·逼退", 204, 136, 102, 112, 2.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 4, 6341,
            204f, 136f, 102f, 112f, 2.5f,
            0.44f, 52f, 0.7f, 0f, 9,
            new uint[] { PxColor.Hex("#FAD4BE"), PxColor.Hex("#F5A47C"), PxColor.Hex("#E83A08"), PxColor.Hex("#C13409"), PxColor.Hex("#892408"), PxColor.Hex("#4E1506"), PxColor.Hex("#330F05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD4BE"), PxColor.Hex("#F48D34"), PxColor.Hex("#E83A08"), PxColor.Hex("#CE360B") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
