using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 枷焰·滞步（tq_jiaxian_manbu）：sprite_021「枷焰」的变化技。
    /// 母题 Chain#2；焰枷缠住下盘，脚步被拖得迟滞，想抽身换位时，腿上像坠了烧红的铁，半步都迈不快。
    /// </summary>
    public sealed class PxTechJiaxianManbu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiaxian_manbu", "枷焰·滞步", 204, 136, 102, 112, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 3838,
            204f, 136f, 102f, 112f, 2.4f,
            0.42f, 42f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDEC8"), PxColor.Hex("#FFBA91"), PxColor.Hex("#FF6F3A"), PxColor.Hex("#D0572A"), PxColor.Hex("#923A1C"), PxColor.Hex("#532011"), PxColor.Hex("#35150B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDEC8"), PxColor.Hex("#FFA84D"), PxColor.Hex("#FF6F3A"), PxColor.Hex("#DA5024") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
