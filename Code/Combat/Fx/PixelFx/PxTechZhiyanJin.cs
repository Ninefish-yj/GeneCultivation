using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 织焰·织韧（tq_zhiyan_jin）：sprite_092「织焰」的变化技。
    /// 母题 Chain#2；焰丝缠到敌手衣料间交扣收紧，织得越久越韧，被缠住的人一时挣不脱。
    /// </summary>
    public sealed class PxTechZhiyanJin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhiyan_jin", "织焰·织韧", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 5218,
            204f, 136f, 102f, 112f, 2.6f,
            0.4f, 50f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FCDDC3"), PxColor.Hex("#F8B886"), PxColor.Hex("#EE6A20"), PxColor.Hex("#C55419"), PxColor.Hex("#8C3812"), PxColor.Hex("#4F1F0B"), PxColor.Hex("#331508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCDDC3"), PxColor.Hex("#F6A540"), PxColor.Hex("#EE6A20"), PxColor.Hex("#D14E17") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
