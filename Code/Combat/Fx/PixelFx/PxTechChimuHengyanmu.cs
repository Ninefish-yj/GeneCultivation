using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽幕·横焰幕（tq_chimu_hengyanmu）：sprite_029「炽幕」的特征技。
    /// 母题 Wall#0；一幕炽焰自地升起横在敌我之间，穿幕者先被燎一层皮，进退两难。
    /// </summary>
    public sealed class PxTechChimuHengyanmu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chimu_hengyanmu", "炽幕·横焰幕", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 0, 4897,
            228f, 150f, 114f, 124f, 2.8f,
            0.38f, 58f, 0.6f, 0f, 10,
            new uint[] { PxColor.Hex("#FFDCBD"), PxColor.Hex("#FFB679"), PxColor.Hex("#FF6600"), PxColor.Hex("#D05104"), PxColor.Hex("#923605"), PxColor.Hex("#531E04"), PxColor.Hex("#351404"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDCBD"), PxColor.Hex("#FFA330"), PxColor.Hex("#FF6600"), PxColor.Hex("#DA4C07") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
