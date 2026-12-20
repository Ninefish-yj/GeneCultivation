using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 销骨熔流·穿骨（tq_xiaogu_guanchuan）：sprite_019「销骨熔流」的特征技。
    /// 母题 Thrust#3；熔束穿透甲胄与骨节，身后才重新铺开，穿过的地方留下一道烫穿的红痕，骨血俱伤。
    /// </summary>
    public sealed class PxTechXiaoguGuanchuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaogu_guanchuan", "销骨熔流·穿骨", 204, 136, 102, 112, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Thrust, 3, 3586,
            204f, 136f, 102f, 112f, 2.4f,
            0.46f, 42f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFD4C0"), PxColor.Hex("#FFA57F"), PxColor.Hex("#FF3E10"), PxColor.Hex("#D0370F"), PxColor.Hex("#92260B"), PxColor.Hex("#531507"), PxColor.Hex("#350F06"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD4C0"), PxColor.Hex("#FF8F38"), PxColor.Hex("#FF3E10"), PxColor.Hex("#DA380F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
