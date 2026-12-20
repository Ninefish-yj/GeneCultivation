using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 尽燃·一怒成灰（tq_jinran_yunuchenghui）：sprite_037「尽燃」的终结技。
    /// 母题 Corona#3；白亮天光压顶一坠，一怒成灰，余波落处再无半寸未燃之物。
    /// </summary>
    public sealed class PxTechJinranYunuchenghui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jinran_yunuchenghui", "尽燃·一怒成灰", 228, 150, 114, 124, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 3, 5995,
            228f, 150f, 114f, 124f, 3.2f,
            0.48f, 50.877f, 1f, 0f, 12,
            new uint[] { PxColor.Hex("#FFE9D5"), PxColor.Hex("#FFC49A"), PxColor.Hex("#FF7030"), PxColor.Hex("#D05824"), PxColor.Hex("#923A18"), PxColor.Hex("#53200E"), PxColor.Hex("#35150A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE9D5"), PxColor.Hex("#FFA848"), PxColor.Hex("#FF7030"), PxColor.Hex("#DA511F") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
