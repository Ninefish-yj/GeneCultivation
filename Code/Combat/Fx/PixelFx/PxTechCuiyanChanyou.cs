using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 淬焰·缠游（tq_cuiyan_chanyou）：sprite_097「淬焰」的特征技。
    /// 母题 Chain#1；淬过的火凝成一线缠着硬甲游走，把硬物淬得更硬更脆，余温久久附在甲面不散。
    /// </summary>
    public sealed class PxTechCuiyanChanyou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-cuiyan_chanyou", "淬焰·缠游", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 1, 5819,
            204f, 136f, 102f, 112f, 2.8f,
            0.42f, 46f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFDAC3"), PxColor.Hex("#FFB186"), PxColor.Hex("#FF5A20"), PxColor.Hex("#D04919"), PxColor.Hex("#923112"), PxColor.Hex("#531C0B"), PxColor.Hex("#351308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDAC3"), PxColor.Hex("#FF9D40"), PxColor.Hex("#FF5A20"), PxColor.Hex("#DA4617") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
