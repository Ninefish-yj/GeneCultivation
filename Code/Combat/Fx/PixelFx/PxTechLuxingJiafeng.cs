using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉星·钻缝（tq_luxing_jiafeng）：sprite_038「炉星」的特征技。
    /// 母题 Mark#3；火星不急于烧，先钻进甲缝衣褶里找能点着的东西，粘着擦不掉。
    /// </summary>
    public sealed class PxTechLuxingJiafeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxing_jiafeng", "炉星·钻缝", 252, 166, 126, 138, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 3, 6044,
            252f, 166f, 126f, 138f, 2.2f,
            0.44f, 44f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FFF1D8"), PxColor.Hex("#FFE2B3"), PxColor.Hex("#FFCF8A"), PxColor.Hex("#D0965F"), PxColor.Hex("#92603C"), PxColor.Hex("#533522"), PxColor.Hex("#352115"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF1D8"), PxColor.Hex("#FFD875"), PxColor.Hex("#FFCF8A"), PxColor.Hex("#DA804C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
