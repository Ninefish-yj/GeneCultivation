using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烈阳·日盘（tq_lieyang_ripan）：sprite_110「烈阳」的特征技。
    /// 母题 Corona#0；一轮小烈阳悬在身后铺开烈日盘，光落之处衣甲发软发热，光散之后人也像被抽空了几分。
    /// </summary>
    public sealed class PxTechLieyangRipan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lieyang_ripan", "烈阳·日盘", 204, 136, 102, 112, 2.9f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 0, 7482,
            204f, 136f, 102f, 112f, 2.9f,
            0.38f, 45.614f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FFD4BF"), PxColor.Hex("#FFA47E"), PxColor.Hex("#FF3C0C"), PxColor.Hex("#D0350C"), PxColor.Hex("#92250A"), PxColor.Hex("#531507"), PxColor.Hex("#350F06"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD4BF"), PxColor.Hex("#FF8E36"), PxColor.Hex("#FF3C0C"), PxColor.Hex("#DA370D") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
