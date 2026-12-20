using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炉降世·为薪（tq_tianlujiangshi_weiwei）：sprite_045「天炉降世」的终结技。
    /// 母题 Corona#4；炉内炉火齐燃，天炉压到最底，围在炉中的人只能等火慢下来。
    /// </summary>
    public sealed class PxTechTianlujiangshiWeiwei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianlujiangshi_weiwei", "天炉降世·为薪", 252, 166, 126, 138, 3.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 4, 7047,
            252f, 166f, 126f, 138f, 3.4f,
            0.48f, 57.018f, 1.1f, 0f, 14,
            new uint[] { PxColor.Hex("#FFEBD5"), PxColor.Hex("#FFC899"), PxColor.Hex("#FF7A2E"), PxColor.Hex("#D05E22"), PxColor.Hex("#923E17"), PxColor.Hex("#53230E"), PxColor.Hex("#35170A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEBD5"), PxColor.Hex("#FFAD47"), PxColor.Hex("#FF7A2E"), PxColor.Hex("#DA561E") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
