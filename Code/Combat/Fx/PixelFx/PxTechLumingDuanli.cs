using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉鸣·断力（tq_luming_duanli）：sprite_043「炉鸣」的控制技。
    /// 母题 Roar#3；一声沉钟荡开，近处的人被震得弯下腰，一时定神不得。
    /// </summary>
    public sealed class PxTechLumingDuanli : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luming_duanli", "炉鸣·断力", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 3, 6733,
            252f, 166f, 126f, 138f, 2.4f,
            0.4f, 54f, 0.6f, 0f, 5,
            new uint[] { PxColor.Hex("#FFEFD6"), PxColor.Hex("#FFD59C"), PxColor.Hex("#FFA038"), PxColor.Hex("#D07729"), PxColor.Hex("#924D1B"), PxColor.Hex("#532B10"), PxColor.Hex("#351B0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEFD6"), PxColor.Hex("#FFC04C"), PxColor.Hex("#FFA038"), PxColor.Hex("#DA6923") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
