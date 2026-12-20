using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉潮·三涌（tq_luchao_sanyong）：sprite_041「炉潮」的特征技。
    /// 母题 Wave#1；热潮一波接一波往外涌，推得人站不稳，潮过处衣甲都发软。
    /// </summary>
    public sealed class PxTechLuchaoSanyong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luchao_sanyong", "炉潮·三涌", 252, 166, 126, 138, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 1, 6489,
            252f, 166f, 126f, 138f, 3f,
            0.42f, 58f, 0.7f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE4C4"), PxColor.Hex("#FFC587"), PxColor.Hex("#FF8A22"), PxColor.Hex("#D0691B"), PxColor.Hex("#924412"), PxColor.Hex("#53260B"), PxColor.Hex("#351808"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4C4"), PxColor.Hex("#FFB541"), PxColor.Hex("#FF8A22"), PxColor.Hex("#DA5E18") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
