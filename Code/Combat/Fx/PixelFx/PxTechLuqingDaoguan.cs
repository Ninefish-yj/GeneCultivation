using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉倾·倒灌（tq_luqing_daoguan）：sprite_044「炉倾」的终结技。
    /// 母题 Rain#4；天炉彻底倾覆，满天火光朝同一个方向倒灌，地上无处可站。
    /// </summary>
    public sealed class PxTechLuqingDaoguan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luqing_daoguan", "炉倾·倒灌", 252, 166, 126, 138, 3.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 4, 6992,
            252f, 166f, 126f, 138f, 3.4f,
            0.48f, 62f, 1f, 0f, 12,
            new uint[] { PxColor.Hex("#FFEED7"), PxColor.Hex("#FFD29F"), PxColor.Hex("#FF9840"), PxColor.Hex("#D0722E"), PxColor.Hex("#924A1E"), PxColor.Hex("#532912"), PxColor.Hex("#351A0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEED7"), PxColor.Hex("#FFBC50"), PxColor.Hex("#FF9840"), PxColor.Hex("#DA6527") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
