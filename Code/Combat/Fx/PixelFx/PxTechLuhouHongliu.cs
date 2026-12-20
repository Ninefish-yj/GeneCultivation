using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉喉·洪流（tq_luhou_hongliu）：sprite_040「炉喉」的终结技。
    /// 母题 Beam#4；炉喉彻底张开，粗重热潮成束压出，来得慢，落得快。
    /// </summary>
    public sealed class PxTechLuhouHongliu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luhou_hongliu", "炉喉·洪流", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 4, 6408,
            252f, 166f, 126f, 138f, 3.2f,
            0.5f, 60f, 0.9f, 0f, 8,
            new uint[] { PxColor.Hex("#FFF2D8"), PxColor.Hex("#FFE3B3"), PxColor.Hex("#FFD08A"), PxColor.Hex("#D0975F"), PxColor.Hex("#92603C"), PxColor.Hex("#533622"), PxColor.Hex("#352115"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF2D8"), PxColor.Hex("#FFD875"), PxColor.Hex("#FFD08A"), PxColor.Hex("#DA814C") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
