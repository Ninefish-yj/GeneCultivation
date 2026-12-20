using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔滴·蚀甲（tq_rongdi_ruanjia）：sprite_016「熔滴」的变化技。
    /// 母题 Chain#2；暗红熔滴反复蚀过甲面，护具被泡得发软变薄，对手抬臂格挡时，一身甲已不像从前那般硬。
    /// </summary>
    public sealed class PxTechRongdiRuanjia : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rongdi_ruanjia", "熔滴·蚀甲", 204, 136, 102, 112, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 3199,
            204f, 136f, 102f, 112f, 2.4f,
            0.42f, 40f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE0C9"), PxColor.Hex("#FFBE93"), PxColor.Hex("#FF7A3F"), PxColor.Hex("#D05E2E"), PxColor.Hex("#923E1E"), PxColor.Hex("#532312"), PxColor.Hex("#35170C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C9"), PxColor.Hex("#FFAD50"), PxColor.Hex("#FF7A3F"), PxColor.Hex("#DA5626") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
