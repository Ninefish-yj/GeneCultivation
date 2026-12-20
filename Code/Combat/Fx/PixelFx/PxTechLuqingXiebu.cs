using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉倾·斜步（tq_luqing_xiebu）：sprite_044「炉倾」的身法技。
    /// 母题 Dash#1；随炉倾之势斜步错身，贴着热浪边缘掠开，残影留在原处。
    /// </summary>
    public sealed class PxTechLuqingXiebu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luqing_xiebu", "炉倾·斜步", 252, 166, 126, 138, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 1, 6917,
            252f, 166f, 126f, 138f, 1.5f,
            0.32f, 48f, 0.5f, 12f, 5,
            new uint[] { PxColor.Hex("#FFE6D0"), PxColor.Hex("#FFBC89"), PxColor.Hex("#FF5600"), PxColor.Hex("#D04604"), PxColor.Hex("#923005"), PxColor.Hex("#531B04"), PxColor.Hex("#351204"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE6D0"), PxColor.Hex("#FF9B30"), PxColor.Hex("#FF5600"), PxColor.Hex("#DA4407") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
