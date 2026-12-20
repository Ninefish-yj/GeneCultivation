using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灯油·走线（tq_dengyou_huoxian）：sprite_071「灯油」的特征技。
    /// 母题 Chain#1；油迹贴着地面蜿蜒爬开，火丝一节节往前烧，只走得出这么一条路。
    /// </summary>
    public sealed class PxTechDengyouHuoxian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dengyou_huoxian", "灯油·走线", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 1, 2407,
            180f, 124f, 90f, 102f, 2.4f,
            0.4f, 50f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FAE9CC"), PxColor.Hex("#F4D098"), PxColor.Hex("#E6A54A"), PxColor.Hex("#BF7A35"), PxColor.Hex("#884F22"), PxColor.Hex("#4D2C14"), PxColor.Hex("#321C0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE9CC"), PxColor.Hex("#F2C255"), PxColor.Hex("#E6A54A"), PxColor.Hex("#CD6C2C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
