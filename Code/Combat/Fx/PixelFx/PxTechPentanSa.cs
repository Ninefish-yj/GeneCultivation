using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 盆炭·撒炭（tq_pentan_sa）：sprite_074「盆炭」的普攻起手。
    /// 母题 Field#5；一盆红炭拨散着泼出去，地上星星点点全是烫人的红点，踩上去就得跳。
    /// </summary>
    public sealed class PxTechPentanSa : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-pentan_sa", "盆炭·撒炭", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 5, 2694,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 48f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FAE0C5"), PxColor.Hex("#F5BD8A"), PxColor.Hex("#E8762A"), PxColor.Hex("#C15B20"), PxColor.Hex("#893C16"), PxColor.Hex("#4E220D"), PxColor.Hex("#331609"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE0C5"), PxColor.Hex("#F4AB45"), PxColor.Hex("#E8762A"), PxColor.Hex("#CE541C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
