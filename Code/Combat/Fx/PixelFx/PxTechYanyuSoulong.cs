using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎狱降临·锁困（tq_yanyu_soulong）：sprite_024「炎狱降临」的变化技。
    /// 母题 Cage#4；狱火四下收拢锁成铁笼，困者被钉在炉底脱不开身，灼意遍体漫开，一时再无逃路可寻。
    /// </summary>
    public sealed class PxTechYanyuSoulong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanyu_soulong", "炎狱降临·锁困", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 4, 4296,
            204f, 136f, 102f, 112f, 2.8f,
            0.4f, 50f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFD4C3"), PxColor.Hex("#FFA486"), PxColor.Hex("#FF3A20"), PxColor.Hex("#D03419"), PxColor.Hex("#922412"), PxColor.Hex("#53150B"), PxColor.Hex("#350F08"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD4C3"), PxColor.Hex("#FF8D40"), PxColor.Hex("#FF3A20"), PxColor.Hex("#DA3617") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
