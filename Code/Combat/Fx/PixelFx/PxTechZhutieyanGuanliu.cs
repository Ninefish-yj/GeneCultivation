using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 铸铁焰·贯流（tq_zhutieyan_guanliu）：sprite_098「铸铁焰」的特征技。
    /// 母题 Beam#4；一截铁一样沉的焰段掷出，粗束压着空气推进，铁甲连着人被一路顶得退无可退。
    /// </summary>
    public sealed class PxTechZhutieyanGuanliu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhutieyan_guanliu", "铸铁焰·贯流", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 4, 5915,
            204f, 136f, 102f, 112f, 2.8f,
            0.44f, 52f, 0.5f, 0f, 8,
            new uint[] { PxColor.Hex("#FFD7C1"), PxColor.Hex("#FFAA81"), PxColor.Hex("#FF4A14"), PxColor.Hex("#D03E11"), PxColor.Hex("#922B0D"), PxColor.Hex("#531808"), PxColor.Hex("#351107"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD7C1"), PxColor.Hex("#FF953A"), PxColor.Hex("#FF4A14"), PxColor.Hex("#DA3E11") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
