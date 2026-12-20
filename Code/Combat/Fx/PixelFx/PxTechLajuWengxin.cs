using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蜡炬·稳心（tq_laju_wengxin）：sprite_064「蜡炬」的特征技。
    /// 母题 Field#4；短炬火光铺成三层暖场，光里的人多一分胆气也多一分安稳，离炬太远便守不住。
    /// </summary>
    public sealed class PxTechLajuWengxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-laju_wengxin", "蜡炬·稳心", 180, 124, 90, 102, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 4, 1512,
            180f, 124f, 90f, 102f, 2.8f,
            0.34f, 46f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFF2D6"), PxColor.Hex("#FFE3AE"), PxColor.Hex("#FFD080"), PxColor.Hex("#D09759"), PxColor.Hex("#926038"), PxColor.Hex("#533620"), PxColor.Hex("#352114"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF2D6"), PxColor.Hex("#FFD870"), PxColor.Hex("#FFD080"), PxColor.Hex("#DA8147") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
