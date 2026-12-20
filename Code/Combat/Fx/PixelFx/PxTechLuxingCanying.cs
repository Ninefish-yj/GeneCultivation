using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉星·残影（tq_luxing_canying）：sprite_038「炉星」的身法技。
    /// 母题 Dash#0；借一点火星的劲道贴地掠出，残影落在身后，位置已经换了。
    /// </summary>
    public sealed class PxTechLuxingCanying : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxing_canying", "炉星·残影", 252, 166, 126, 138, 1.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 0, 6156,
            252f, 166f, 126f, 138f, 1.4f,
            0.32f, 48f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF6E2"), PxColor.Hex("#FFECC8"), PxColor.Hex("#FFE6BC"), PxColor.Hex("#D0A580"), PxColor.Hex("#926950"), PxColor.Hex("#533A2D"), PxColor.Hex("#35241B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF6E2"), PxColor.Hex("#FFE38E"), PxColor.Hex("#FFE6BC"), PxColor.Hex("#DA8C65") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
