using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉心·安炉（tq_luxin_anlu）：sprite_042「炉心」的特征技。
    /// 母题 BuffAura#1；胸口安一颗小小炉心，外面风再大，内里那团火也不见散。
    /// </summary>
    public sealed class PxTechLuxinAnlu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxin_anlu", "炉心·安炉", 252, 166, 126, 138, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 1, 6581,
            252f, 166f, 126f, 138f, 3f,
            0.4f, 54f, 0.5f, 0f, 7,
            new uint[] { PxColor.Hex("#FFF1CD"), PxColor.Hex("#FFE29A"), PxColor.Hex("#FFCE50"), PxColor.Hex("#D09639"), PxColor.Hex("#926025"), PxColor.Hex("#533516"), PxColor.Hex("#35210E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF1CD"), PxColor.Hex("#FFD758"), PxColor.Hex("#FFCE50"), PxColor.Hex("#DA802F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
