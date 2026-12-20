using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉喉·吸力（tq_luhou_xili）：sprite_040「炉喉」的控制技。
    /// 母题 Vortex#3；喉口吸力一转，把近处的人朝里扯，脚底下像被热流拽住。
    /// </summary>
    public sealed class PxTechLuhouXili : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luhou_xili", "炉喉·吸力", 252, 166, 126, 138, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Vortex, 3, 6396,
            252f, 166f, 126f, 138f, 2.2f,
            0.44f, 54f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFEED3"), PxColor.Hex("#FFDCA8"), PxColor.Hex("#FFC070"), PxColor.Hex("#D08C4E"), PxColor.Hex("#925A32"), PxColor.Hex("#53321D"), PxColor.Hex("#351F12"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEED3"), PxColor.Hex("#FFD068"), PxColor.Hex("#FFC070"), PxColor.Hex("#DA793F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
