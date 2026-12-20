using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰啸·缠脚（tq_yanshao_chanjiao）：sprite_107「焰啸」的变化技。
    /// 母题 Chain#2；啸声贴着地面缠上脚腕，热气一截一截收紧，脚下发沉挪不动步子，耳里还嗡嗡作响。
    /// </summary>
    public sealed class PxTechYanshaoChanjiao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanshao_chanjiao", "焰啸·缠脚", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 7147,
            204f, 136f, 102f, 112f, 2.2f,
            0.4f, 50f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDCC2"), PxColor.Hex("#FFB483"), PxColor.Hex("#FF6218"), PxColor.Hex("#D04E14"), PxColor.Hex("#92340E"), PxColor.Hex("#531D09"), PxColor.Hex("#351407"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDCC2"), PxColor.Hex("#FFA13C"), PxColor.Hex("#FF6218"), PxColor.Hex("#DA4A13") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
