using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雏羽·绒光（tq_chuyu_rongguang）：sprite_111「雏羽」的特征技。
    /// 母题 BuffAura#0；肩后透出绒羽般的暖光，遇冷便亮，一寸寸把寒风挡在体外，像雏鸟张开羽翼前的那层绒毛。
    /// </summary>
    public sealed class PxTechChuyuRongguang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyu_rongguang", "雏羽·绒光", 228, 150, 114, 124, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 0, 7674,
            228f, 150f, 114f, 124f, 2.4f,
            0.34f, 46f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF4D8"), PxColor.Hex("#FFE7B3"), PxColor.Hex("#FFDA8A"), PxColor.Hex("#D09D5F"), PxColor.Hex("#92643C"), PxColor.Hex("#533822"), PxColor.Hex("#352215"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF4D8"), PxColor.Hex("#FFDD75"), PxColor.Hex("#FFDA8A"), PxColor.Hex("#DA864C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
