using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉渣·撒渣（tq_luzha_sazha）：sprite_056「炉渣」的普攻起手。
    /// 母题 Wave#2；抬脚把烧剩的炉渣扫成一片地面波纹，热灰贴脚，踩上去的人步子先慢半拍。
    /// </summary>
    public sealed class PxTechLuzhaSazha : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luzha_sazha", "炉渣·撒渣", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 2, 8373,
            180f, 124f, 90f, 102f, 1.6f,
            0.34f, 50f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#EFE0CC"), PxColor.Hex("#DEBE98"), PxColor.Hex("#B07A4A"), PxColor.Hex("#9C5E35"), PxColor.Hex("#733E22"), PxColor.Hex("#412314"), PxColor.Hex("#2C170D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#EFE0CC"), PxColor.Hex("#D8AD55"), PxColor.Hex("#B07A4A"), PxColor.Hex("#B2562C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
