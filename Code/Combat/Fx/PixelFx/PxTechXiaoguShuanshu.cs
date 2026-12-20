using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 销骨熔流·贯束（tq_xiaogu_shuanshu）：sprite_019「销骨熔流」的普攻起手。
    /// 母题 Beam#4；整条熔河骤然收成一束，贯入目标身上，连骨带甲一并烫过，发则必中，中则必缺。
    /// </summary>
    public sealed class PxTechXiaoguShuanshu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaogu_shuanshu", "销骨熔流·贯束", 204, 136, 102, 112, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 4, 3518,
            204f, 136f, 102f, 112f, 1.8f,
            0.4f, 40f, 0.45f, 0f, 6,
            new uint[] { PxColor.Hex("#FFD1BD"), PxColor.Hex("#FF9F79"), PxColor.Hex("#FF2E00"), PxColor.Hex("#D02C04"), PxColor.Hex("#922005"), PxColor.Hex("#531204"), PxColor.Hex("#350D04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD1BD"), PxColor.Hex("#FF8730"), PxColor.Hex("#FF2E00"), PxColor.Hex("#DA3007") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
