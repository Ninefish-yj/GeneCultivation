using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 引薪·连烧（tq_yinxin_lianchuan）：sprite_014「引薪」的特征技。
    /// 母题 Field#5；火星贴着草茎与枯枝连成一线，风一吹，沿路的干物次第起火，火势顺着铺出的路往前延。
    /// </summary>
    public sealed class PxTechYinxinLianchuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yinxin_lianchuan", "引薪·连烧", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 5, 2962,
            180f, 124f, 90f, 102f, 2.6f,
            0.34f, 50f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FFE7C8"), PxColor.Hex("#FFCC91"), PxColor.Hex("#FF9A3A"), PxColor.Hex("#D0732A"), PxColor.Hex("#924B1C"), PxColor.Hex("#532A11"), PxColor.Hex("#351A0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7C8"), PxColor.Hex("#FFBD4D"), PxColor.Hex("#FF9A3A"), PxColor.Hex("#DA6624") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
