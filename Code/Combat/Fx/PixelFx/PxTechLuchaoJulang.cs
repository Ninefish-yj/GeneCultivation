using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉潮·巨浪（tq_luchao_julang）：sprite_041「炉潮」的终结技。
    /// 母题 Wave#5；整炉热潮翻成一道巨浪压境，排开处地面都跟着发软下陷。
    /// </summary>
    public sealed class PxTechLuchaoJulang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luchao_julang", "炉潮·巨浪", 252, 166, 126, 138, 3.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 5, 6608,
            252f, 166f, 126f, 138f, 3.4f,
            0.5f, 55f, 1.1f, 0f, 12,
            new uint[] { PxColor.Hex("#FFEDCE"), PxColor.Hex("#FFD89E"), PxColor.Hex("#FFB858"), PxColor.Hex("#D0873E"), PxColor.Hex("#925728"), PxColor.Hex("#533017"), PxColor.Hex("#351E0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEDCE"), PxColor.Hex("#FFCC5C"), PxColor.Hex("#FFB858"), PxColor.Hex("#DA7533") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
