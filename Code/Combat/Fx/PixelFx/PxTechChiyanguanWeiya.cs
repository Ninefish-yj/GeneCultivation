using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽焰冠·威压（tq_chiyanguan_weiya）：sprite_030「炽焰冠」的控制技。
    /// 母题 Mark#1；冠火压出一道目形印落在对面，气势先泄，力道也跟着弱了一截。
    /// </summary>
    public sealed class PxTechChiyanguanWeiya : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chiyanguan_weiya", "炽焰冠·威压", 228, 150, 114, 124, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 1, 5059,
            228f, 150f, 114f, 124f, 2f,
            0.38f, 44f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF5D7"), PxColor.Hex("#FFE49F"), PxColor.Hex("#FFCE40"), PxColor.Hex("#D0962E"), PxColor.Hex("#92601E"), PxColor.Hex("#533512"), PxColor.Hex("#35210C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF5D7"), PxColor.Hex("#FFD750"), PxColor.Hex("#FFCE40"), PxColor.Hex("#DA8027") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
