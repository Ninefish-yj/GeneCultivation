using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 披炎·挑袍（tq_piyan_tiaopao）：sprite_093「披炎」的普攻起手。
    /// 母题 Slash#1；肩背炎袍一振，贴身一记带焰的挑击，袍沿燎出的热气先扑到对方面门。
    /// </summary>
    public sealed class PxTechPiyanTiaopao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-piyan_tiaopao", "披炎·挑袍", 204, 136, 102, 112, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 1, 5259,
            204f, 136f, 102f, 112f, 1.7f,
            0.36f, 38f, 0.55f, 12f, 6,
            new uint[] { PxColor.Hex("#FCDAC1"), PxColor.Hex("#FAB181"), PxColor.Hex("#F25A14"), PxColor.Hex("#C74911"), PxColor.Hex("#8D310D"), PxColor.Hex("#501C08"), PxColor.Hex("#341307"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCDAC1"), PxColor.Hex("#F89D3A"), PxColor.Hex("#F25A14"), PxColor.Hex("#D34611") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
