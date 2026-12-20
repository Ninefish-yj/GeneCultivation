using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火衣·贴身（tq_huoyi_pi）：sprite_091「火衣」的特征技。
    /// 母题 Shield#1；热膜贴着皮肉慢慢铺开，连成一层暖衣，替人挡住外头的寒凉与轻击。
    /// </summary>
    public sealed class PxTechHuoyiPi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoyi_pi", "火衣·贴身", 204, 136, 102, 112, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 1, 4998,
            204f, 136f, 102f, 112f, 3f,
            0.4f, 50f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FAE0C6"), PxColor.Hex("#F5BD8C"), PxColor.Hex("#E8762E"), PxColor.Hex("#C15B22"), PxColor.Hex("#893C17"), PxColor.Hex("#4E220E"), PxColor.Hex("#33160A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE0C6"), PxColor.Hex("#F4AB47"), PxColor.Hex("#E8762E"), PxColor.Hex("#CE541E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
