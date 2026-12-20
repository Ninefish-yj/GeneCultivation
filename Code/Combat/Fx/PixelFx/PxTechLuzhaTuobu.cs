using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉渣·拖步（tq_luzha_tuobu）：sprite_056「炉渣」的特征技。
    /// 母题 Field#2；炉渣在脚下铺成三重热环，灰屑黏着鞋底，拖得了脚步，却拦不住去路。
    /// </summary>
    public sealed class PxTechLuzhaTuobu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luzha_tuobu", "炉渣·拖步", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 2, 8373,
            180f, 124f, 90f, 102f, 2.4f,
            0.34f, 50f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#F2E3CE"), PxColor.Hex("#E4C49D"), PxColor.Hex("#BE8856"), PxColor.Hex("#A5673D"), PxColor.Hex("#784427"), PxColor.Hex("#442617"), PxColor.Hex("#2E180F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F2E3CE"), PxColor.Hex("#DEB45B"), PxColor.Hex("#BE8856"), PxColor.Hex("#B95D32") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
