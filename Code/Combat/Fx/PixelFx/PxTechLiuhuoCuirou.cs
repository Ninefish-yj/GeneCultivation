using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流火·催软（tq_liuhuo_cuirou）：sprite_017「流火」的变化技。
    /// 母题 Chain#1；流火贴着皮肉催过，浑身护具被烘得发软，气力跟着一滞，抬手动步都比先前慢了半分。
    /// </summary>
    public sealed class PxTechLiuhuoCuirou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liuhuo_cuirou", "流火·催软", 204, 136, 102, 112, 2.3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 1, 3384,
            204f, 136f, 102f, 112f, 2.3f,
            0.4f, 40f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDDC6"), PxColor.Hex("#FFB88D"), PxColor.Hex("#FF6A30"), PxColor.Hex("#D05424"), PxColor.Hex("#923818"), PxColor.Hex("#531F0E"), PxColor.Hex("#35150A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDDC6"), PxColor.Hex("#FFA548"), PxColor.Hex("#FF6A30"), PxColor.Hex("#DA4E1F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
