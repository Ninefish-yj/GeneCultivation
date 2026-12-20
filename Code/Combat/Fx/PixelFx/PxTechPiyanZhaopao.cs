using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 披炎·着袍（tq_piyan_zhaopao）：sprite_093「披炎」的特征技。
    /// 母题 BuffAura#1；血一热，整件烧红的炎色袍子披上身来，出手比平日更重，周身像隔着一层温烫。
    /// </summary>
    public sealed class PxTechPiyanZhaopao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-piyan_zhaopao", "披炎·着袍", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 1, 5294,
            204f, 136f, 102f, 112f, 2.6f,
            0.4f, 52f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FCDDC4"), PxColor.Hex("#FAB888"), PxColor.Hex("#F26A24"), PxColor.Hex("#C7541C"), PxColor.Hex("#8D3813"), PxColor.Hex("#501F0C"), PxColor.Hex("#341509"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCDDC4"), PxColor.Hex("#F8A542"), PxColor.Hex("#F26A24"), PxColor.Hex("#D34E19") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
