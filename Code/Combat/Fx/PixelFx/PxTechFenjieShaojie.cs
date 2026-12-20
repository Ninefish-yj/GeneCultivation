using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚界·烧界（tq_fenjie_shaojie）：sprite_131「焚界」的终结技。
    /// 母题 Corona#4；整片火界同时一亮，三重光晕压落下来，界内天地一齐被烧透烧白。
    /// </summary>
    public sealed class PxTechFenjieShaojie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenjie_shaojie", "焚界·烧界", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 4, 2316,
            252f, 166f, 126f, 138f, 3.2f,
            0.42f, 57.018f, 1f, 0f, 12,
            new uint[] { PxColor.Hex("#FFF4DF"), PxColor.Hex("#FFE2B5"), PxColor.Hex("#FFC880"), PxColor.Hex("#D09259"), PxColor.Hex("#925D38"), PxColor.Hex("#533420"), PxColor.Hex("#352014"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF4DF"), PxColor.Hex("#FFD470"), PxColor.Hex("#FFC880"), PxColor.Hex("#DA7D47") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
