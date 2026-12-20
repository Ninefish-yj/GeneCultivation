using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚界·火界（tq_fenjie_huojie）：sprite_131「焚界」的特征技。
    /// 母题 Field#4；火意铺开成一片火界，目光所及皆在燃烧之内，地界一层层烘烫，远山轮廓都在火里轻晃。
    /// </summary>
    public sealed class PxTechFenjieHuojie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenjie_huojie", "焚界·火界", 252, 166, 126, 138, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 4, 2286,
            252f, 166f, 126f, 138f, 2.8f,
            0.34f, 60f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FFEBD5"), PxColor.Hex("#FFC999"), PxColor.Hex("#FF7E2E"), PxColor.Hex("#D06122"), PxColor.Hex("#924017"), PxColor.Hex("#53240E"), PxColor.Hex("#35170A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEBD5"), PxColor.Hex("#FFAF47"), PxColor.Hex("#FF7E2E"), PxColor.Hex("#DA581E") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
