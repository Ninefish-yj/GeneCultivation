using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟罗·缠网（tq_yanluo_shou）：sprite_080「烟罗」的特征技。
    /// 母题 Chain#2；烟丝顺着身缠一圈圈收紧，火屑磨出满身红痕，人一挣便烫得更深。
    /// </summary>
    public sealed class PxTechYanluoShou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanluo_shou", "烟罗·缠网", 180, 124, 90, 102, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 3608,
            180f, 124f, 90f, 102f, 2.8f,
            0.42f, 52f, 0.55f, 0f, 9,
            new uint[] { PxColor.Hex("#E5DDCE"), PxColor.Hex("#C9B89C"), PxColor.Hex("#7E6A54"), PxColor.Hex("#7B543C"), PxColor.Hex("#5F3826"), PxColor.Hex("#361F16"), PxColor.Hex("#26150E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#E5DDCE"), PxColor.Hex("#BEA55A"), PxColor.Hex("#7E6A54"), PxColor.Hex("#994E31") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
