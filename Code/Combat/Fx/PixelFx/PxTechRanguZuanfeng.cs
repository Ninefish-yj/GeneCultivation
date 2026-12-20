using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃骨·钻缝（tq_rangu_zuanfeng）：sprite_100「燃骨」的特征技。
    /// 母题 Chain#2；热意顺着骨缝往里钻，贴着骨骼游走，膝盖骨里像揣了一块炭，走两步便轻轻作响。
    /// </summary>
    public sealed class PxTechRanguZuanfeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rangu_zuanfeng", "燃骨·钻缝", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 6191,
            204f, 136f, 102f, 112f, 2.8f,
            0.42f, 46f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFDCC5"), PxColor.Hex("#FFB68A"), PxColor.Hex("#FF662A"), PxColor.Hex("#D05120"), PxColor.Hex("#923616"), PxColor.Hex("#531E0D"), PxColor.Hex("#351409"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDCC5"), PxColor.Hex("#FFA345"), PxColor.Hex("#FF662A"), PxColor.Hex("#DA4C1C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
