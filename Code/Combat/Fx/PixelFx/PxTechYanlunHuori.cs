using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎轮·火日（tq_yanlun_huori）：sprite_130「炎轮」的终结技。
    /// 母题 Corona#0；身后赤轮抬到半空压成一轮火日，烈日盘照着整片地界，光落之处一切都被暑气烘透。
    /// </summary>
    public sealed class PxTechYanlunHuori : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlun_huori", "炎轮·火日", 252, 166, 126, 138, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 0, 2191,
            252f, 166f, 126f, 138f, 3f,
            0.42f, 57.018f, 1f, 0f, 12,
            new uint[] { PxColor.Hex("#FFF2D8"), PxColor.Hex("#FFE3B3"), PxColor.Hex("#FFD08A"), PxColor.Hex("#D0975F"), PxColor.Hex("#92603C"), PxColor.Hex("#533622"), PxColor.Hex("#352115"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF2D8"), PxColor.Hex("#FFD875"), PxColor.Hex("#FFD08A"), PxColor.Hex("#DA814C") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
