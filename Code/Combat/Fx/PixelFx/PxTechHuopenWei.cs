using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火盆·围暖（tq_huopen_wei）：sprite_073「火盆」的特征技。
    /// 母题 Wall#4；红炭在盆里沉沉烧着，一圈热意拢在身周，圈外的人便只管站着看。
    /// </summary>
    public sealed class PxTechHuopenWei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huopen_wei", "火盆·围暖", 180, 124, 90, 102, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 4, 2662,
            180f, 124f, 90f, 102f, 2.8f,
            0.4f, 50f, 0.5f, 0f, 8,
            new uint[] { PxColor.Hex("#F9E2C8"), PxColor.Hex("#F2C18F"), PxColor.Hex("#E08036"), PxColor.Hex("#BB6228"), PxColor.Hex("#86401A"), PxColor.Hex("#4C2410"), PxColor.Hex("#32170B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9E2C8"), PxColor.Hex("#F0B04B"), PxColor.Hex("#E08036"), PxColor.Hex("#CA5922") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
