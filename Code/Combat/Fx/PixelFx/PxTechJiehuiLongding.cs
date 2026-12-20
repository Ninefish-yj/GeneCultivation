using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫灰·笼顶（tq_jiehui_longding）：sprite_123「劫灰」的控制技。
    /// 母题 Cage#1；劫灰收拢成穹顶网格罩住敌手，灰屑黏身，步子沉得迈不动，像被岁月慢慢压住。
    /// </summary>
    public sealed class PxTechJiehuiLongding : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiehui_longding", "劫灰·笼顶", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 1, 1281,
            252f, 166f, 126f, 138f, 2.4f,
            0.42f, 54f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#F6EBDB"), PxColor.Hex("#E4C8A9"), PxColor.Hex("#B07A5C"), PxColor.Hex("#9C5E41"), PxColor.Hex("#733E2A"), PxColor.Hex("#412318"), PxColor.Hex("#2C170F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F6EBDB"), PxColor.Hex("#D8AD5E"), PxColor.Hex("#B07A5C"), PxColor.Hex("#B25635") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
