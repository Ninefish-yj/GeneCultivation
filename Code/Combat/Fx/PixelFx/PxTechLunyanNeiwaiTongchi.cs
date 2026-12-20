using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 轮焰·内外同炽（tq_lunyan_neiwai_tongchi）：sprite_036「轮焰」的终结技。
    /// 母题 Corona#4；内外两层火同时挤向一处，三重晕光压下，进退之间皆是炽焰。
    /// </summary>
    public sealed class PxTechLunyanNeiwaiTongchi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lunyan_neiwai_tongchi", "轮焰·内外同炽", 228, 150, 114, 124, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 4, 5898,
            228f, 150f, 114f, 124f, 3.2f,
            0.46f, 50.877f, 0.9f, 0f, 12,
            new uint[] { PxColor.Hex("#FFEBD4"), PxColor.Hex("#FFC894"), PxColor.Hex("#FF7A20"), PxColor.Hex("#D05E19"), PxColor.Hex("#923E12"), PxColor.Hex("#53230B"), PxColor.Hex("#351708"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEBD4"), PxColor.Hex("#FFAD40"), PxColor.Hex("#FF7A20"), PxColor.Hex("#DA5617") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
