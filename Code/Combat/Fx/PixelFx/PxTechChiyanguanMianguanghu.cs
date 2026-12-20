using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽焰冠·冕光护（tq_chiyanguan_mianguanghu）：sprite_030「炽焰冠」的护体技。
    /// 母题 Corona#1；冠冕浮光收成一圈护冕，贴在身外替人承住周遭尚未散尽的热浪。
    /// </summary>
    public sealed class PxTechChiyanguanMianguanghu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chiyanguan_mianguanghu", "炽焰冠·冕光护", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 1, 5070,
            228f, 150f, 114f, 124f, 2.6f,
            0.38f, 50.877f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFF8E2"), PxColor.Hex("#FFEDBE"), PxColor.Hex("#FFE89A"), PxColor.Hex("#D0A76A"), PxColor.Hex("#926A42"), PxColor.Hex("#533B26"), PxColor.Hex("#352417"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF8E2"), PxColor.Hex("#FFE47D"), PxColor.Hex("#FFE89A"), PxColor.Hex("#DA8D54") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
