using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃骨·逼指（tq_rangu_bizhi）：sprite_100「燃骨」的普攻起手。
    /// 母题 Thrust#1；骨缝里逼出一股烫意，一指按向对方关节，皮肉未必见伤，骨节里却先烧得发响。
    /// </summary>
    public sealed class PxTechRanguBizhi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rangu_bizhi", "燃骨·逼指", 204, 136, 102, 112, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Thrust, 1, 6153,
            204f, 136f, 102f, 112f, 1.7f,
            0.38f, 40f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFDAC2"), PxColor.Hex("#FFB184"), PxColor.Hex("#FF5A1C"), PxColor.Hex("#D04917"), PxColor.Hex("#923110"), PxColor.Hex("#531C0A"), PxColor.Hex("#351308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDAC2"), PxColor.Hex("#FF9D3E"), PxColor.Hex("#FF5A1C"), PxColor.Hex("#DA4615") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
