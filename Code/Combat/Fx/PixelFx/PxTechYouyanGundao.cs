using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 游焰·轨道（tq_youyan_gundao）：sprite_026「游焰」的特征技。
    /// 母题 Vortex#2；游焰沿着人身外的轨道绕走一圈，掠过之处留下一路细烫的痕，火不落地，始终贴着人转。
    /// </summary>
    public sealed class PxTechYouyanGundao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-youyan_gundao", "游焰·轨道", 228, 150, 114, 124, 2.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Vortex, 2, 4520,
            228f, 150f, 114f, 124f, 2.5f,
            0.4f, 44f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFECCC"), PxColor.Hex("#FFD798"), PxColor.Hex("#FFB44A"), PxColor.Hex("#D08435"), PxColor.Hex("#925522"), PxColor.Hex("#532F14"), PxColor.Hex("#351E0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFECCC"), PxColor.Hex("#FFCA55"), PxColor.Hex("#FFB44A"), PxColor.Hex("#DA732C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
