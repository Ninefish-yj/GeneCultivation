using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫焰·披风（tq_jieyan_pifeng）：sprite_124「劫焰」的护体技。
    /// 母题 Shield#2；焰气翻成披风回旋护住周身，白焰余韵裹住自身，焰里褪色的冲势一时侵不进来。
    /// </summary>
    public sealed class PxTechJieyanPifeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyan_pifeng", "劫焰·披风", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 2, 1389,
            252f, 166f, 126f, 138f, 2.6f,
            0.38f, 50f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FDEBD7"), PxColor.Hex("#F9C89D"), PxColor.Hex("#EE7A3A"), PxColor.Hex("#C55E2A"), PxColor.Hex("#8C3E1C"), PxColor.Hex("#4F2311"), PxColor.Hex("#33170B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FDEBD7"), PxColor.Hex("#F6AD4D"), PxColor.Hex("#EE7A3A"), PxColor.Hex("#D15624") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
