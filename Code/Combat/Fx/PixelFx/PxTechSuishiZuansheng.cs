using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燧石·钻缝（tq_suishi_zuansheng）：sprite_013「燧石」的特征技。
    /// 母题 Chain#0；火星顺着衣甲缝隙一路钻进去，所过之处缝口先冒烟，藏在甲里的伤被一并挑出来。
    /// </summary>
    public sealed class PxTechSuishiZuansheng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-suishi_zuansheng", "燧石·钻缝", 180, 124, 90, 102, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 0, 2833,
            180f, 124f, 90f, 102f, 2.2f,
            0.4f, 40f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFEFC8"), PxColor.Hex("#FFDD91"), PxColor.Hex("#FFC23A"), PxColor.Hex("#D08E2A"), PxColor.Hex("#925B1C"), PxColor.Hex("#533211"), PxColor.Hex("#351F0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEFC8"), PxColor.Hex("#FFD14D"), PxColor.Hex("#FFC23A"), PxColor.Hex("#DA7A24") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
