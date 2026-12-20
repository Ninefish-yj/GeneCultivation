using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灯花·贴眉（tq_denghua_tiemei）：sprite_052「灯花」的特征技。
    /// 母题 BuffAura#1；接住毕剥一响的灯花按在眉心，冠形光环拢住一身，亮到极处便是这朵花的末路。
    /// </summary>
    public sealed class PxTechDenghuaTiemei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-denghua_tiemei", "灯花·贴眉", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 1, 7889,
            180f, 124f, 90f, 102f, 2.6f,
            0.38f, 52f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF2D3"), PxColor.Hex("#FFE3A8"), PxColor.Hex("#FFD070"), PxColor.Hex("#D0974E"), PxColor.Hex("#926032"), PxColor.Hex("#53361D"), PxColor.Hex("#352112"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF2D3"), PxColor.Hex("#FFD868"), PxColor.Hex("#FFD070"), PxColor.Hex("#DA813F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
