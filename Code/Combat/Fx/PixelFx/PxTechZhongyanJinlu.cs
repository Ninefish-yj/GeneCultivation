using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 终炎·尽路（tq_zhongyan_jinlu）：sprite_134「终炎」的特征技。
    /// 母题 Field#2；余白铺成一片尽路之场，三重环光一层层压过，场中可烧之物皆已烧到尽头。
    /// </summary>
    public sealed class PxTechZhongyanJinlu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhongyan_jinlu", "终炎·尽路", 252, 166, 126, 138, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 2, 2620,
            252f, 166f, 126f, 138f, 2.8f,
            0.34f, 60f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FFFAEC"), PxColor.Hex("#FFF3D8"), PxColor.Hex("#FFF8E8"), PxColor.Hex("#D0B19D"), PxColor.Hex("#927062"), PxColor.Hex("#533E37"), PxColor.Hex("#352620"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFFAEC"), PxColor.Hex("#FFECA4"), PxColor.Hex("#FFF8E8"), PxColor.Hex("#DA957B") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
