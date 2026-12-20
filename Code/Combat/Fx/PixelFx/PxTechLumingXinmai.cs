using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉鸣·心脉（tq_luming_xinmai）：sprite_043「炉鸣」的护体技。
    /// 母题 BuffAura#2；鸣音在身侧化成双拍心脉的热层，护住心口不受回音所伤。
    /// </summary>
    public sealed class PxTechLumingXinmai : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luming_xinmai", "炉鸣·心脉", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 2, 6760,
            252f, 166f, 126f, 138f, 2.6f,
            0.36f, 50f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE9D0"), PxColor.Hex("#FFC489"), PxColor.Hex("#FF6E00"), PxColor.Hex("#D05604"), PxColor.Hex("#923905"), PxColor.Hex("#532004"), PxColor.Hex("#351504"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE9D0"), PxColor.Hex("#FFA730"), PxColor.Hex("#FF6E00"), PxColor.Hex("#DA5007") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
