using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火种·燎原一点（tq_huozhong_liaanyidian）：sprite_031「火种」的终结技。
    /// 母题 Burst#0；灰中一点红被彻底引燃，轰然炸开一小片，来日之焰皆自此而起。
    /// </summary>
    public sealed class PxTechHuozhongLiaanyidian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huozhong_liaanyidian", "火种·燎原一点", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 0, 5199,
            228f, 150f, 114f, 124f, 2.6f,
            0.42f, 52f, 0.7f, 0f, 9,
            new uint[] { PxColor.Hex("#FFEED0"), PxColor.Hex("#FFDCA1"), PxColor.Hex("#FFC060"), PxColor.Hex("#D08C43"), PxColor.Hex("#925A2B"), PxColor.Hex("#533219"), PxColor.Hex("#351F10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEED0"), PxColor.Hex("#FFD060"), PxColor.Hex("#FFC060"), PxColor.Hex("#DA7937") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
