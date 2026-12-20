using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 狼烟·卷地（tq_langyan_juan）：sprite_076「狼烟」的普攻起手。
    /// 母题 Wall#2；烟加了油渣压得很低，贴着地皮一卷，迎面扑来裹住下盘，叫人脚步发沉。
    /// </summary>
    public sealed class PxTechLangyanJuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-langyan_juan", "狼烟·卷地", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 2, 2991,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 50f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#EBDFCB"), PxColor.Hex("#D5BB97"), PxColor.Hex("#9C7248"), PxColor.Hex("#8E5934"), PxColor.Hex("#6B3B22"), PxColor.Hex("#3D2114"), PxColor.Hex("#2A160D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#EBDFCB"), PxColor.Hex("#CEA954"), PxColor.Hex("#9C7248"), PxColor.Hex("#A8522B") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
