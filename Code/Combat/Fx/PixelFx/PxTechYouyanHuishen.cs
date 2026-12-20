using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 游焰·护身（tq_youyan_huishen）：sprite_026「游焰」的护体技。
    /// 母题 BuffAura#0；游焰绕到自身身侧盘旋护主，火光把近身的灼气隔开，人在焰圈里走动时身形更为活络。
    /// </summary>
    public sealed class PxTechYouyanHuishen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-youyan_huishen", "游焰·护身", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 0, 4600,
            228f, 150f, 114f, 124f, 2.6f,
            0.36f, 40f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF2D5"), PxColor.Hex("#FFE4AC"), PxColor.Hex("#FFD47A"), PxColor.Hex("#D09A55"), PxColor.Hex("#926236"), PxColor.Hex("#53361F"), PxColor.Hex("#352113"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF2D5"), PxColor.Hex("#FFDA6D"), PxColor.Hex("#FFD47A"), PxColor.Hex("#DA8344") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
