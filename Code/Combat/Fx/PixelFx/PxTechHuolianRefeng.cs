using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火镰·热锋（tq_huolian_refeng）：sprite_049「火镰」的特征技。
    /// 母题 Slash#4；双镰交错成一道交叉热弧，白痕叠着白痕，人还没看清，手背先红了一线。
    /// </summary>
    public sealed class PxTechHuolianRefeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huolian_refeng", "火镰·热锋", 180, 124, 90, 102, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 4, 7528,
            180f, 124f, 90f, 102f, 2.2f,
            0.4f, 52f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFEBD0"), PxColor.Hex("#FFD5A1"), PxColor.Hex("#FFB060"), PxColor.Hex("#D08243"), PxColor.Hex("#92542B"), PxColor.Hex("#532F19"), PxColor.Hex("#351D10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEBD0"), PxColor.Hex("#FFC860"), PxColor.Hex("#FFB060"), PxColor.Hex("#DA7137") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
