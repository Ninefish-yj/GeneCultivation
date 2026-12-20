using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 淬火·迸星（tq_cuihuo_bengxing）：sprite_096「淬火」的特征技。
    /// 母题 Burst#1；白汽腾起的瞬间火星四散迸出，专往甲缝衣褶里钻，像铁入水那一声轻响。
    /// </summary>
    public sealed class PxTechCuihuoBengxing : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-cuihuo_bengxing", "淬火·迸星", 204, 136, 102, 112, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 1, 5621,
            204f, 136f, 102f, 112f, 2.4f,
            0.42f, 42f, 0.7f, 0f, 9,
            new uint[] { PxColor.Hex("#FFDCC5"), PxColor.Hex("#FFB68A"), PxColor.Hex("#FF662A"), PxColor.Hex("#D05120"), PxColor.Hex("#923616"), PxColor.Hex("#531E0D"), PxColor.Hex("#351409"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDCC5"), PxColor.Hex("#FFA345"), PxColor.Hex("#FF662A"), PxColor.Hex("#DA4C1C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
