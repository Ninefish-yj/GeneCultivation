using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃骨·酸软（tq_rangu_suanruan）：sprite_100「燃骨」的变化技。
    /// 母题 Mark#2；烧过的骨节酸软发胀，腿脚使不上力，旁人看去气色如常，只步子比先前慢了半拍。
    /// </summary>
    public sealed class PxTechRanguSuanruan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rangu_suanruan", "燃骨·酸软", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 2, 6229,
            204f, 136f, 102f, 112f, 2.2f,
            0.42f, 38f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FAD8C1"), PxColor.Hex("#F5AC81"), PxColor.Hex("#E84E14"), PxColor.Hex("#C14111"), PxColor.Hex("#892C0D"), PxColor.Hex("#4E1908"), PxColor.Hex("#331107"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD8C1"), PxColor.Hex("#F4973A"), PxColor.Hex("#E84E14"), PxColor.Hex("#CE4011") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
