using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 埋炭·烫脚（tq_maitan_tangjiao）：sprite_065「埋炭」的特征技。
    /// 母题 Field#1；红炭埋进灰中摊成一片温火池，灰薄的地方一脚踩进去就陷住，烫得人缩脚。
    /// </summary>
    public sealed class PxTechMaitanTangjiao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-maitan_tangjiao", "埋炭·烫脚", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 1612,
            180f, 124f, 90f, 102f, 2.6f,
            0.34f, 49f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#F7E4CB"), PxColor.Hex("#EFC597"), PxColor.Hex("#D98A48"), PxColor.Hex("#B76934"), PxColor.Hex("#834422"), PxColor.Hex("#4A2614"), PxColor.Hex("#31180D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F7E4CB"), PxColor.Hex("#ECB554"), PxColor.Hex("#D98A48"), PxColor.Hex("#C65E2B") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
