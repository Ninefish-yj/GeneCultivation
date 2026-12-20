using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 轮焰·轮刃（tq_lunyan_lunren）：sprite_036「轮焰」的普攻起手。
    /// 母题 Slash#4；轮焰顺臂挥成交叉斩，一刃斜上一刃斜下，拦路的都被劈开一道焦口。
    /// </summary>
    public sealed class PxTechLunyanLunren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lunyan_lunren", "轮焰·轮刃", 228, 150, 114, 124, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 4, 5766,
            228f, 150f, 114f, 124f, 1.8f,
            0.38f, 56f, 0.55f, 12f, 7,
            new uint[] { PxColor.Hex("#FFE9D2"), PxColor.Hex("#FFC28F"), PxColor.Hex("#FF6A10"), PxColor.Hex("#D0540F"), PxColor.Hex("#92380B"), PxColor.Hex("#531F07"), PxColor.Hex("#351506"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE9D2"), PxColor.Hex("#FFA538"), PxColor.Hex("#FF6A10"), PxColor.Hex("#DA4E0F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
