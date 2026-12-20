using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 淬焰·爬缝（tq_cuiyan_pafeng）：sprite_097「淬焰」的普攻起手。
    /// 母题 Beam#0；一道白亮的焰线从甲沿爬进去，贴住缝口慢慢游走，甲面先起一层细细的裂纹。
    /// </summary>
    public sealed class PxTechCuiyanPafeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-cuiyan_pafeng", "淬焰·爬缝", 204, 136, 102, 112, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 5717,
            204f, 136f, 102f, 112f, 1.8f,
            0.36f, 40f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFD7C1"), PxColor.Hex("#FFAA81"), PxColor.Hex("#FF4A14"), PxColor.Hex("#D03E11"), PxColor.Hex("#922B0D"), PxColor.Hex("#531808"), PxColor.Hex("#351107"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD7C1"), PxColor.Hex("#FF953A"), PxColor.Hex("#FF4A14"), PxColor.Hex("#DA3E11") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
