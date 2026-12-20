using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃符·贴襟（tq_ranfu_tie）：sprite_088「燃符」的特征技。
    /// 母题 Mark#2；符纸贴到人襟上才裂开，这一下比头一张凶，寿火烧尽便再没下笔的力气。
    /// </summary>
    public sealed class PxTechRanfuTie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ranfu_tie", "燃符·贴襟", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 2, 4660,
            180f, 124f, 90f, 102f, 2.6f,
            0.4f, 48f, 0.45f, 0f, 6,
            new uint[] { PxColor.Hex("#FBE9C9"), PxColor.Hex("#F7D092"), PxColor.Hex("#ECA43C"), PxColor.Hex("#C37A2C"), PxColor.Hex("#8B4F1D"), PxColor.Hex("#4E2C11"), PxColor.Hex("#331C0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBE9C9"), PxColor.Hex("#F6C24E"), PxColor.Hex("#ECA43C"), PxColor.Hex("#D06B25") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
