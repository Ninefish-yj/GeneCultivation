using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰河·月牙（tq_yanhe_yueya）：sprite_129「焰河」的普攻起手。
    /// 母题 Wave#0；火河自经脉漫出，一道月牙般的火浪推向前方，温火过处旧伤被一层层换去。
    /// </summary>
    public sealed class PxTechYanheYueya : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhe_yueya", "焰河·月牙", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 1958,
            252f, 166f, 126f, 138f, 1.8f,
            0.34f, 50f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE9C9"), PxColor.Hex("#FFD193"), PxColor.Hex("#FFA63E"), PxColor.Hex("#D07B2D"), PxColor.Hex("#92501E"), PxColor.Hex("#532C12"), PxColor.Hex("#351C0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE9C9"), PxColor.Hex("#FFC34F"), PxColor.Hex("#FFA63E"), PxColor.Hex("#DA6C26") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
