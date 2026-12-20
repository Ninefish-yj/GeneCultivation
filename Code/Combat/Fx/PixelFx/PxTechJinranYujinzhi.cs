using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 尽燃·余烬掷（tq_jinran_yujinzhi）：sprite_037「尽燃」的普攻起手。
    /// 母题 Projectile#5；把身上将熄的余烬一把掷出，火雨自天而落，近处先被点着。
    /// </summary>
    public sealed class PxTechJinranYujinzhi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jinran_yujinzhi", "尽燃·余烬掷", 228, 150, 114, 124, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 5, 5874,
            228f, 150f, 114f, 124f, 1.8f,
            0.38f, 56f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE7D2"), PxColor.Hex("#FFBD8F"), PxColor.Hex("#FF5A10"), PxColor.Hex("#D0490F"), PxColor.Hex("#92310B"), PxColor.Hex("#531C07"), PxColor.Hex("#351306"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7D2"), PxColor.Hex("#FF9D38"), PxColor.Hex("#FF5A10"), PxColor.Hex("#DA460F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
