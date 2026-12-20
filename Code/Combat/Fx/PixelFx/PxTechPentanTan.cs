using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 盆炭·踏炭（tq_pentan_tan）：sprite_074「盆炭」的特征技。
    /// 母题 Field#0；炭块一颗颗埋进土里暗烧，每一步落下都烫得缩脚，踩灭了也就那一阵。
    /// </summary>
    public sealed class PxTechPentanTan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-pentan_tan", "盆炭·踏炭", 180, 124, 90, 102, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 0, 2824,
            180f, 124f, 90f, 102f, 3f,
            0.4f, 54f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FAE0C5"), PxColor.Hex("#F5BD8A"), PxColor.Hex("#E8762A"), PxColor.Hex("#C15B20"), PxColor.Hex("#893C16"), PxColor.Hex("#4E220D"), PxColor.Hex("#331609"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE0C5"), PxColor.Hex("#F4AB45"), PxColor.Hex("#E8762A"), PxColor.Hex("#CE541C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
