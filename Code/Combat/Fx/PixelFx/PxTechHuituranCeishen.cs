using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 回燃·侧身回火（tq_huituran_ceishen）：sprite_033「回燃」的身法技。
    /// 母题 Dash#2；侧身贴着火线滑开半步，回火只烧在残影上，人已换到火隙之间。
    /// </summary>
    public sealed class PxTechHuituranCeishen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huituran_ceishen", "回燃·侧身回火", 228, 150, 114, 124, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 2, 5483,
            228f, 150f, 114f, 124f, 1.5f,
            0.32f, 46f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FFE7C6"), PxColor.Hex("#FFCC8D"), PxColor.Hex("#FF9A30"), PxColor.Hex("#D07324"), PxColor.Hex("#924B18"), PxColor.Hex("#532A0E"), PxColor.Hex("#351A0A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7C6"), PxColor.Hex("#FFBD48"), PxColor.Hex("#FF9A30"), PxColor.Hex("#DA661F") },
            1, true);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
