using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火衣·浮膜（tq_huoyi_mo）：sprite_091「火衣」的普攻起手。
    /// 母题 Shield#0；颈侧浮起一层极淡的暗红热膜，贴身的冷气被隔在外头，膜薄得只护得住皮。
    /// </summary>
    public sealed class PxTechHuoyiMo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoyi_mo", "火衣·浮膜", 204, 136, 102, 112, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 0, 4971,
            204f, 136f, 102f, 112f, 2f,
            0.36f, 46f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FAE0C6"), PxColor.Hex("#F5BD8C"), PxColor.Hex("#E8762E"), PxColor.Hex("#C15B22"), PxColor.Hex("#893C17"), PxColor.Hex("#4E220E"), PxColor.Hex("#33160A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE0C6"), PxColor.Hex("#F4AB47"), PxColor.Hex("#E8762E"), PxColor.Hex("#CE541E") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
