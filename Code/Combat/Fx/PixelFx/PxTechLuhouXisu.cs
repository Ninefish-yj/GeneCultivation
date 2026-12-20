using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉喉·细吐（tq_luhou_xisu）：sprite_040「炉喉」的普攻起手。
    /// 母题 Beam#0；喉口一开，一道细白光直吐出去，快而短，沾着就带起一线烫意。
    /// </summary>
    public sealed class PxTechLuhouXisu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luhou_xisu", "炉喉·细吐", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 6260,
            252f, 166f, 126f, 138f, 1.6f,
            0.36f, 52f, 0.3f, 0f, 4,
            new uint[] { PxColor.Hex("#FFEBCD"), PxColor.Hex("#FFD49B"), PxColor.Hex("#FFAE52"), PxColor.Hex("#D0803A"), PxColor.Hex("#925326"), PxColor.Hex("#532E16"), PxColor.Hex("#351D0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEBCD"), PxColor.Hex("#FFC759"), PxColor.Hex("#FFAE52"), PxColor.Hex("#DA7030") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
