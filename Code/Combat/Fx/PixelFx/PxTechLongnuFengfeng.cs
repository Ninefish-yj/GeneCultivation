using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙怒·封锋（tq_longnu_fengfeng）：sprite_121「龙怒」的控制技。
    /// 母题 Cage#4；怒火收拢成一道火墙把敌手圈在当中，封住前后进退，逼得人退无可退，只能硬扛。
    /// </summary>
    public sealed class PxTechLongnuFengfeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longnu_fengfeng", "龙怒·封锋", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 4, 1019,
            228f, 150f, 114f, 124f, 2.6f,
            0.42f, 56f, 0.65f, 0f, 8,
            new uint[] { PxColor.Hex("#FCE1D0"), PxColor.Hex("#F7AD89"), PxColor.Hex("#E82A00"), PxColor.Hex("#C12904"), PxColor.Hex("#891E05"), PxColor.Hex("#4E1104"), PxColor.Hex("#330D04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCE1D0"), PxColor.Hex("#F48530"), PxColor.Hex("#E82A00"), PxColor.Hex("#CE2E07") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
